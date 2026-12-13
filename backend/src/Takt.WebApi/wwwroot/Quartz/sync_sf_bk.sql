SET NOCOUNT ON;
DECLARE @progress_msg NVARCHAR(400);
SELECT
  N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
  N'start' AS [phase],
  CAST(0 AS INT) AS [from_rn],
  CAST(0 AS INT) AS [to_rn],
  CAST(0 AS INT) AS [max_rn],
  CAST(0 AS INT) AS [batch_rows];
SET @progress_msg = CONCAT(
  N'QUARTZ_SYNC_PROGRESS|',
  N'start', N'|',
  CAST((CAST(0 AS INT)) AS NVARCHAR(20)), N'|',
  CAST((CAST(0 AS INT)) AS NVARCHAR(20)), N'|',
  CAST((CAST(0 AS INT)) AS NVARCHAR(20)), N'|',
  CAST((CAST(0 AS INT)) AS NVARCHAR(20)), N'|',
  N'');
RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;
DECLARE @tenant_code NVARCHAR(3) = N'{{TenantCode}}';
DECLARE @company_code NVARCHAR(4) = N'{{CompanyCode}}';
DECLARE @sync_user_id BIGINT = {{SyncUserId}};
DECLARE @sales_forecast_code NVARCHAR(20) = LEFT(LTRIM(RTRIM(N'{{SalesForecastCode}}')), 20);
DECLARE @now DATETIME = GETDATE();
DECLARE @apply_chunk INT = 100000;
DECLARE @dml_n INT;
DECLARE @category_updated INT = 0;
DECLARE @profit_updated INT = 0;
DECLARE @model_updated INT = 0;
DECLARE @desc_updated INT = 0;
DECLARE @line_matched INT = 0;

-- =============================================================================
-- QT_SYNC_SF_BK：回填销售预测明细空字段（不覆盖已有值，不改 sales_plan_id）
-- 销售预测 ID 由 QT_SYNC_SF 在同步前写入
-- ① 按物料查工厂物料：空利润中心、空物料描述
-- ② 按物料查机种信息（型号目的地）：仅该物料只有一个机种时写空机种
-- ③ 再按利润中心写空产品类别：2U20=CAD 高级音响，4U30=ISD 信息设备，3U10=PAD 专业音响设备，EMS=EMS
-- 须在 QT_SYNC_SF 之后
-- =============================================================================

IF OBJECT_ID('tempdb..#sf_mat') IS NOT NULL DROP TABLE #sf_mat;
IF OBJECT_ID('tempdb..#sf_model') IS NOT NULL DROP TABLE #sf_model;

;WITH src AS (
  SELECT
    -- join_tenant：关联键，不能写成 AS [tenant_code]，否则执行器会改成目标库租户，和行上的租户对不上
    LEFT(LTRIM(RTRIM(ISNULL(p.[tenant_code], N''))), 3) AS [join_tenant],
    LEFT(LTRIM(RTRIM(ISNULL(p.[company_code], N''))), 4) AS [company_code],
    LEFT(LTRIM(RTRIM(ISNULL(p.[plant_code], N''))), 4) AS [plant_code],
    CASE
      WHEN LEN(LTRIM(RTRIM(p.[material_code]))) = 18 AND LTRIM(RTRIM(p.[material_code])) NOT LIKE '%[^0-9]%'
      THEN RIGHT(LTRIM(RTRIM(p.[material_code])), 10)
      ELSE LTRIM(RTRIM(p.[material_code]))
    END AS [mat_key],
    LEFT(LTRIM(RTRIM(ISNULL(p.[profit_center], N''))), 10) AS [profit_center],
    LEFT(LTRIM(RTRIM(ISNULL(p.[material_description], N''))), 40) AS [material_description],
    ROW_NUMBER() OVER (
      PARTITION BY
        LEFT(LTRIM(RTRIM(ISNULL(p.[tenant_code], N''))), 3),
        LEFT(LTRIM(RTRIM(ISNULL(p.[company_code], N''))), 4),
        LEFT(LTRIM(RTRIM(ISNULL(p.[plant_code], N''))), 4),
        CASE
          WHEN LEN(LTRIM(RTRIM(p.[material_code]))) = 18 AND LTRIM(RTRIM(p.[material_code])) NOT LIKE '%[^0-9]%'
          THEN RIGHT(LTRIM(RTRIM(p.[material_code])), 10)
          ELSE LTRIM(RTRIM(p.[material_code]))
        END
      ORDER BY p.[id]
    ) AS rn
  FROM [dbo].[takt_logistics_materials_material_plant] AS p
  WHERE p.[is_deleted] = 0
    AND LTRIM(RTRIM(ISNULL(p.[material_code], N''))) <> N''
)
SELECT [join_tenant], [company_code], [plant_code], [mat_key], [profit_center], [material_description]
INTO #sf_mat
FROM src
WHERE rn = 1 AND [mat_key] <> N'';

;WITH src AS (
  SELECT
    LEFT(LTRIM(RTRIM(ISNULL(d.[tenant_code], N''))), 3) AS [join_tenant],
    CASE
      WHEN LEN(LTRIM(RTRIM(d.[material_code]))) = 18 AND LTRIM(RTRIM(d.[material_code])) NOT LIKE '%[^0-9]%'
      THEN RIGHT(LTRIM(RTRIM(d.[material_code])), 10)
      ELSE LTRIM(RTRIM(d.[material_code]))
    END AS [mat_key],
    LEFT(LTRIM(RTRIM(d.[model_code])), 40) AS [model_code]
  FROM [dbo].[takt_logistics_materials_model_destination] AS d
  WHERE d.[is_deleted] = 0
    AND LTRIM(RTRIM(ISNULL(d.[material_code], N''))) <> N''
    AND LTRIM(RTRIM(ISNULL(d.[model_code], N''))) <> N''
)
SELECT [join_tenant], [mat_key], MIN([model_code]) AS [model_code]
INTO #sf_model
FROM src
WHERE [mat_key] <> N''
GROUP BY [join_tenant], [mat_key]
HAVING COUNT(DISTINCT [model_code]) = 1;

SET @line_matched = (
  SELECT COUNT(*)
  FROM [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] AS I
  WHERE I.[is_deleted] = 0
    AND @sales_forecast_code <> N''
    AND LTRIM(RTRIM(I.[sales_plan_code])) = @sales_forecast_code
);

-- ① 按物料查工厂物料：空利润中心、空物料描述
SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) I
  SET
    I.[profit_center_code] = CASE
      WHEN LTRIM(RTRIM(ISNULL(I.[profit_center_code], N''))) = N'' AND LTRIM(RTRIM(ISNULL(P.[profit_center], N''))) <> N''
      THEN P.[profit_center] ELSE I.[profit_center_code] END,
    I.[material_description] = CASE
      WHEN LTRIM(RTRIM(ISNULL(I.[material_description], N''))) = N'' AND LTRIM(RTRIM(ISNULL(P.[material_description], N''))) <> N''
      THEN P.[material_description] ELSE I.[material_description] END,
    I.[updated_by] = @sync_user_id,
    I.[updated_at] = @now
  FROM [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] AS I
  INNER JOIN #sf_mat AS P
    ON P.[join_tenant] = LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3)
   AND P.[company_code] = I.[company_code]
   AND P.[plant_code] = LEFT(LTRIM(RTRIM(ISNULL(I.[plant_code], N''))), 4)
   AND P.[mat_key] = CASE
      WHEN LEN(LTRIM(RTRIM(I.[material_code]))) = 18 AND LTRIM(RTRIM(I.[material_code])) NOT LIKE '%[^0-9]%'
      THEN RIGHT(LTRIM(RTRIM(I.[material_code])), 10)
      ELSE LTRIM(RTRIM(I.[material_code])) END
  WHERE I.[is_deleted] = 0
    AND @sales_forecast_code <> N''
    AND LTRIM(RTRIM(I.[sales_plan_code])) = @sales_forecast_code
    AND (
      (LTRIM(RTRIM(ISNULL(I.[profit_center_code], N''))) = N'' AND LTRIM(RTRIM(ISNULL(P.[profit_center], N''))) <> N'')
      OR (LTRIM(RTRIM(ISNULL(I.[material_description], N''))) = N'' AND LTRIM(RTRIM(ISNULL(P.[material_description], N''))) <> N'')
    );
  SET @dml_n = @@ROWCOUNT;
  SET @profit_updated = @profit_updated + @dml_n;
  SET @desc_updated = @desc_updated + @dml_n;
END

-- ② 按物料查机种信息：仅该物料只有一个机种时写空机种
SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) I
  SET
    I.[model_code] = M.[model_code],
    I.[updated_by] = @sync_user_id,
    I.[updated_at] = @now
  FROM [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] AS I
  INNER JOIN #sf_model AS M
    ON M.[join_tenant] = LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3)
   AND M.[mat_key] = CASE
      WHEN LEN(LTRIM(RTRIM(I.[material_code]))) = 18 AND LTRIM(RTRIM(I.[material_code])) NOT LIKE '%[^0-9]%'
      THEN RIGHT(LTRIM(RTRIM(I.[material_code])), 10)
      ELSE LTRIM(RTRIM(I.[material_code])) END
  WHERE I.[is_deleted] = 0
    AND @sales_forecast_code <> N''
    AND LTRIM(RTRIM(I.[sales_plan_code])) = @sales_forecast_code
    AND LTRIM(RTRIM(ISNULL(I.[model_code], N''))) = N''
    AND LTRIM(RTRIM(ISNULL(M.[model_code], N''))) <> N'';
  SET @dml_n = @@ROWCOUNT;
  SET @model_updated = @model_updated + @dml_n;
END

-- ③ 再按利润中心回填空产品类别
SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) I
  SET
    I.[product_category_code] = CASE I.[profit_center_code]
      WHEN N'2U20' THEN N'CAD' WHEN N'4U30' THEN N'ISD' WHEN N'3U10' THEN N'PAD' WHEN N'EMS' THEN N'EMS'
      ELSE I.[product_category_code] END,
    I.[updated_by] = @sync_user_id,
    I.[updated_at] = @now
  FROM [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] AS I
  WHERE I.[is_deleted] = 0
    AND @sales_forecast_code <> N''
    AND LTRIM(RTRIM(I.[sales_plan_code])) = @sales_forecast_code
    AND LTRIM(RTRIM(ISNULL(I.[product_category_code], N''))) = N''
    AND I.[profit_center_code] IN (N'2U20', N'4U30', N'3U10', N'EMS');
  SET @dml_n = @@ROWCOUNT;
  SET @category_updated = @category_updated + @dml_n;
END

DROP TABLE #sf_mat;
DROP TABLE #sf_model;

SELECT
  N'QUARTZ_SYNC_SUMMARY' AS [summary_tag],
  CAST(N'sf_bk' AS NVARCHAR(40)) AS [scope],
  @tenant_code AS [tenant_code],
  @company_code AS [company_code],
  @line_matched AS [queried_count],
  (@category_updated + @model_updated + @desc_updated) AS [update_count],
  @model_updated AS [model_backfilled_count],
  @category_updated AS [product_category_updated],
  @profit_updated AS [profit_center_updated],
  @model_updated AS [model_code_updated],
  @desc_updated AS [material_plant_updated],
  (@category_updated + @model_updated + @desc_updated) AS [total_updated_rows];
