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
DECLARE @culture_code NVARCHAR(5) = N'{{CultureCode}}';
DECLARE @plant_code NVARCHAR(4) = N'{{PlantCode}}';
DECLARE @sync_user_id BIGINT = {{SyncUserId}};

DECLARE @batch_size INT = 0;
DECLARE @apply_chunk INT = 100000;
DECLARE @merge_from_rn INT;
DECLARE @merge_to_rn INT;
DECLARE @merge_max_rn INT;
DECLARE @dml_n INT;
DECLARE @now DATETIME = GETDATE();
DECLARE @base_id BIGINT = DATEDIFF_BIG(MICROSECOND, '1970-01-01', @now) * 1000;

-- 源/目标业务列与实体 TaktSalesForecastHeader / TaktSalesForecastLine 一一对应（导航属性不落列）
-- 列名仍为 sales_plan_code / sales_plan_id（属性 SalesForecastCode / SalesForecastHeaderId）
-- {{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header / _line → 当前租户库同名表
-- 主表唯一键：Tenant+Company+Plant+sales_plan_code；版本键：Plant+supplier_code+plan_version_code+fiscal_year+plan_month
-- 明细唯一键：sales_plan_id+material_code
-- 第一步先更新源子表 sales_plan_id（company+plant+编码对应唯一主表），再同步主表，再 SH.id=R.sales_plan_id 装入明细
-- 明细合并前再回填目标库空/错位 sales_plan_id（目标主表工厂+预测编码唯一）
-- 产品类别、利润中心、机种编码、物料描述不在本脚本回填，见 QT_SYNC_SF_BK
-- tenant_code 写入时固定为目标库租户；company/plant/culture 取自各源表本列，空值丢弃

IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'receive_date') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [receive_date] DATETIME NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'receive_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [receive_date] DATETIME NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'fiscal_year') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [fiscal_year] NVARCHAR(6) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'fiscal_year') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [fiscal_year] NVARCHAR(6) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'plan_month') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [plan_month] INT NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'plan_month') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [plan_month] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'currency_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [currency_code] NVARCHAR(3) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'currency_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [currency_code] NVARCHAR(3) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'supplier_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [supplier_code] NVARCHAR(10) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'supplier_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [supplier_code] NVARCHAR(10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'supplier_name1') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [supplier_name1] NVARCHAR(140) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'supplier_name1') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [supplier_name1] NVARCHAR(140) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'plan_version_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [plan_version_code] VARCHAR(3) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'plan_version_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [plan_version_code] VARCHAR(3) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'plan_version_name') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [plan_version_name] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'plan_version_name') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [plan_version_name] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'sales_product') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [sales_product] NVARCHAR(7) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_header', N'sales_product') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] ADD [sales_product] NVARCHAR(7) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'product_category_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [product_category_code] NVARCHAR(4) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'product_category_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [product_category_code] NVARCHAR(4) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'profit_center_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [profit_center_code] NVARCHAR(10) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'profit_center_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [profit_center_code] NVARCHAR(10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'model_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [model_code] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'model_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [model_code] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'material_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [material_code] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'material_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [material_code] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'material_description') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [material_description] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'material_description') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [material_description] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'plan_quantity_delta') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [plan_quantity_delta] DECIMAL(18,4) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'plan_quantity_delta') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [plan_quantity_delta] DECIMAL(18,4) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'is_obsolete') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [is_obsolete] INT NULL');
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_mds_sales_forecast_line', N'is_obsolete') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] ADD [is_obsolete] INT NULL;

IF OBJECT_ID('tempdb..#hdr') IS NOT NULL DROP TABLE #hdr;
IF OBJECT_ID('tempdb..#item') IS NOT NULL DROP TABLE #item;
IF OBJECT_ID('tempdb..#hdr_delta') IS NOT NULL DROP TABLE #hdr_delta;
IF OBJECT_ID('tempdb..#item_delta') IS NOT NULL DROP TABLE #item_delta;
IF OBJECT_ID('tempdb..#hdr_soft') IS NOT NULL DROP TABLE #hdr_soft;
IF OBJECT_ID('tempdb..#item_soft') IS NOT NULL DROP TABLE #item_soft;

CREATE TABLE #hdr (
  [rn] INT, [id] BIGINT,
  [company_code] NVARCHAR(4), [plant_code] NVARCHAR(4), [tenant_code] NVARCHAR(3), [culture_code] NVARCHAR(5),
  [sales_plan_code] NVARCHAR(20),
  [plan_date] DATETIME, [receive_date] DATETIME,
  [fiscal_year] NVARCHAR(6), [plan_month] INT,
  [currency_code] NVARCHAR(3),
  [supplier_code] NVARCHAR(10), [supplier_name1] NVARCHAR(140),
  [plan_version_code] VARCHAR(3), [plan_version_name] NVARCHAR(40),
  [sales_product] NVARCHAR(7), [plan_status] INT, [plan_description] NVARCHAR(1000),
  [approval_status] INT, [flow_instance_id] BIGINT, [initiator_id] BIGINT, [initiated_at] DATETIME,
  [approval_opinion] NVARCHAR(2000), [approved_by] BIGINT, [approved_at] DATETIME,
  [ext_field] NVARCHAR(MAX), [remark] NVARCHAR(500),
  [created_by] BIGINT, [created_at] DATETIME, [updated_by] BIGINT, [updated_at] DATETIME, [deleted_by] BIGINT, [deleted_at] DATETIME,
  [is_deleted] INT);

CREATE TABLE #item (
  [rn] INT, [id] BIGINT, [sales_plan_id] BIGINT,
  [company_code] NVARCHAR(4), [plant_code] NVARCHAR(4), [tenant_code] NVARCHAR(3), [culture_code] NVARCHAR(5),
  [sales_plan_code] NVARCHAR(20), [line_number] INT,
  [product_category_code] NVARCHAR(4), [profit_center_code] NVARCHAR(10), [model_code] NVARCHAR(40),
  [material_code] NVARCHAR(20), [material_description] NVARCHAR(40),
  [plan_quantity] DECIMAL(18,4), [plan_quantity_delta] DECIMAL(18,4),
  [is_obsolete] INT,
  [ext_field] NVARCHAR(MAX), [remark] NVARCHAR(500),
  [created_by] BIGINT, [created_at] DATETIME, [updated_by] BIGINT, [updated_at] DATETIME, [deleted_by] BIGINT, [deleted_at] DATETIME,
  [is_deleted] INT);

CREATE TABLE #hdr_delta (
  rn INT, oper_type NVARCHAR(10), id BIGINT, [plant_code] NVARCHAR(4), [sales_plan_code] NVARCHAR(20)
);
CREATE TABLE #item_delta (
  rn INT, oper_type NVARCHAR(10), id BIGINT, [sales_plan_code] NVARCHAR(20), [material_code] NVARCHAR(20)
);
CREATE TABLE #hdr_soft (
  [id] BIGINT, [plant_code] NVARCHAR(4), [sales_plan_code] NVARCHAR(20)
);
CREATE TABLE #item_soft (
  [id] BIGINT, [sales_plan_code] NVARCHAR(20), [material_code] NVARCHAR(20)
);

-- 第一步：先更新源子表 sales_plan_id（company+plant+编码在源主表唯一）。之后才同步主表、再按该 ID 装入明细
UPDATE I
SET I.[sales_plan_id] = U.[id]
FROM [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] AS I
INNER JOIN (
  SELECT
    LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4) AS [company_code],
    LEFT(LTRIM(RTRIM(ISNULL(H.[plant_code], N''))), 4) AS [plant_code],
    LTRIM(RTRIM(H.[sales_plan_code])) AS [sales_plan_code],
    MIN(H.[id]) AS [id]
  FROM [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] AS H
  WHERE LTRIM(RTRIM(ISNULL(H.[sales_plan_code], N''))) <> N''
    AND LTRIM(RTRIM(ISNULL(H.[plant_code], N''))) <> N''
  GROUP BY
    LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4),
    LEFT(LTRIM(RTRIM(ISNULL(H.[plant_code], N''))), 4),
    LTRIM(RTRIM(H.[sales_plan_code]))
  HAVING COUNT(*) = 1
) AS U
  ON U.[company_code] = LEFT(LTRIM(RTRIM(ISNULL(I.[company_code], N''))), 4)
 AND U.[plant_code] = LEFT(LTRIM(RTRIM(ISNULL(I.[plant_code], N''))), 4)
 AND U.[sales_plan_code] = LTRIM(RTRIM(I.[sales_plan_code]))
WHERE (I.[sales_plan_id] IS NULL OR I.[sales_plan_id] <> U.[id])
  AND NOT EXISTS (
    SELECT 1
    FROM [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] AS X
    WHERE X.[tenant_code] = I.[tenant_code]
      AND X.[company_code] = I.[company_code]
      AND LTRIM(RTRIM(X.[material_code])) = LTRIM(RTRIM(I.[material_code]))
      AND X.[id] <> I.[id]
      AND (
        X.[sales_plan_id] = U.[id]
        OR (X.[id] < I.[id] AND (X.[sales_plan_id] IS NULL OR X.[sales_plan_id] <> U.[id]))
      )
  );

INSERT INTO #hdr
SELECT S.rn, @base_id + S.rn,
  S.[company_code], S.[plant_code], S.[tenant_code], S.[culture_code], S.[sales_plan_code],
  S.[plan_date], S.[receive_date],
  S.[fiscal_year], S.[plan_month],
  S.[currency_code],
  S.[supplier_code], S.[supplier_name1],
  S.[plan_version_code], S.[plan_version_name],
  S.[sales_product], S.[plan_status], S.[plan_description],
  S.[approval_status], S.[flow_instance_id], S.[initiator_id], S.[initiated_at],
  S.[approval_opinion], S.[approved_by], S.[approved_at],
  S.[ext_field], S.[remark],
  S.[created_by], S.[created_at], S.[updated_by], S.[updated_at], S.[deleted_by], S.[deleted_at], S.[is_deleted]
FROM (
  SELECT N.*, ROW_NUMBER() OVER (ORDER BY N.[plant_code], N.[sales_plan_code]) AS rn
  FROM (
    SELECT
      LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4) AS [company_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4) AS [plant_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3) AS [tenant_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[culture_code], N''))), 5) AS [culture_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[sales_plan_code])), 20), N''), N'') AS [sales_plan_code],
      ISNULL(TRY_CAST(R.[plan_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [plan_date],
      ISNULL(TRY_CAST(R.[receive_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [receive_date],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[fiscal_year])), 6), N''), N'') AS [fiscal_year],
      ISNULL(TRY_CAST(R.[plan_month] AS INT), 0) AS [plan_month],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[currency_code])), 3), N''), N'CNY') AS [currency_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[supplier_code])), 10), N''), N'') AS [supplier_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[supplier_name1])), 140), N''), N'') AS [supplier_name1],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[plan_version_code])), 3), N''), N'') AS [plan_version_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[plan_version_name])), 40), N''), N'') AS [plan_version_name],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[sales_product])), 7), N''), N'Product') AS [sales_product],
      COALESCE(TRY_CAST(R.[plan_status] AS INT), 1) AS [plan_status],
      NULLIF(LEFT(LTRIM(RTRIM(R.[plan_description])), 1000), N'') AS [plan_description],
      COALESCE(TRY_CAST(R.[approval_status] AS INT), 0) AS [approval_status],
      TRY_CAST(R.[flow_instance_id] AS BIGINT) AS [flow_instance_id],
      TRY_CAST(R.[initiator_id] AS BIGINT) AS [initiator_id],
      TRY_CAST(R.[initiated_at] AS DATETIME) AS [initiated_at],
      NULLIF(LEFT(LTRIM(RTRIM(R.[approval_opinion])), 2000), N'') AS [approval_opinion],
      TRY_CAST(R.[approved_by] AS BIGINT) AS [approved_by],
      TRY_CAST(R.[approved_at] AS DATETIME) AS [approved_at],
      ISNULL(R.[ext_field], N'{}') AS [ext_field],
      ISNULL(LEFT(LTRIM(RTRIM(ISNULL(R.[remark], N''))), 500), N'') AS [remark],
      COALESCE(TRY_CAST(R.[created_by] AS BIGINT), 0) AS [created_by],
      R.[created_at] AS [created_at],
      TRY_CAST(R.[updated_by] AS BIGINT) AS [updated_by],
      R.[updated_at] AS [updated_at],
      TRY_CAST(R.[deleted_by] AS BIGINT) AS [deleted_by],
      R.[deleted_at] AS [deleted_at],
      CASE WHEN ISNULL(R.[is_deleted], 0) = 0 THEN 0 ELSE 1 END AS [is_deleted],
      ROW_NUMBER() OVER (
        PARTITION BY
          LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3),
          LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4),
          LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4),
          LTRIM(RTRIM(R.[sales_plan_code]))
        ORDER BY ISNULL(R.[is_deleted], 0), ISNULL(R.[updated_at], CAST('1900-01-01' AS DATETIME)) DESC
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] R
    WHERE LTRIM(RTRIM(ISNULL(R.[sales_plan_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[supplier_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[plan_version_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[fiscal_year], N''))) <> N''
      AND ISNULL(TRY_CAST(R.[plan_month] AS INT), 0) BETWEEN 1 AND 12
      AND LTRIM(RTRIM(ISNULL(R.[plant_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[company_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[culture_code], N''))) <> N''
  ) N
  WHERE N.dup_rn = 1
) S
WHERE @batch_size = 0 OR S.rn <= @batch_size;

DECLARE @hdr_source INT = (SELECT COUNT(*) FROM #hdr);
SELECT
  N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
  N'load' AS [phase],
  CAST(1 AS INT) AS [from_rn],
  @hdr_source AS [to_rn],
  @hdr_source AS [max_rn],
  @hdr_source AS [batch_rows];
SET @progress_msg = CONCAT(
  N'QUARTZ_SYNC_PROGRESS|',
  N'load', N'|',
  CAST((CAST(1 AS INT)) AS NVARCHAR(20)), N'|',
  CAST((@hdr_source) AS NVARCHAR(20)), N'|',
  CAST((@hdr_source) AS NVARCHAR(20)), N'|',
  CAST((@hdr_source) AS NVARCHAR(20)), N'|',
  N'');
RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;

IF EXISTS (
  SELECT 1 FROM #hdr
  GROUP BY [tenant_code], [company_code], [plant_code], [sales_plan_code]
  HAVING COUNT(*) > 1
)
BEGIN
  THROW 50001, N'主表业务键重复', 1;
END;

IF EXISTS (
  SELECT 1 FROM #hdr
  GROUP BY [tenant_code], [company_code], [plant_code], [supplier_code], [plan_version_code], [fiscal_year], [plan_month]
  HAVING COUNT(*) > 1
)
BEGIN
  THROW 50001, N'主表版本键重复', 1;
END;

DECLARE @hdr_before INT = (
  SELECT COUNT(*) FROM [takt_logistics_manufacturing_mds_sales_forecast_header] T
  WHERE T.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code])
);

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #hdr), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_logistics_manufacturing_mds_sales_forecast_header] AS T
USING (SELECT * FROM #hdr WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code] = S.[tenant_code] AND T.[company_code] = S.[company_code]
 AND LTRIM(RTRIM(T.[plant_code])) = S.[plant_code]
 AND LTRIM(RTRIM(T.[sales_plan_code])) = S.[sales_plan_code]
WHEN MATCHED AND (
  T.[plan_date] <> S.[plan_date] OR T.[receive_date] <> S.[receive_date]
  OR ISNULL(T.[fiscal_year], N'') <> S.[fiscal_year] OR T.[plan_month] <> S.[plan_month]
  OR ISNULL(T.[currency_code], N'') <> S.[currency_code]
  OR ISNULL(T.[supplier_code], N'') <> S.[supplier_code]
  OR ISNULL(T.[supplier_name1], N'') <> S.[supplier_name1]
  OR ISNULL(T.[plan_version_code], N'') <> S.[plan_version_code]
  OR ISNULL(T.[plan_version_name], N'') <> S.[plan_version_name]
  OR ISNULL(T.[sales_product], N'') <> ISNULL(S.[sales_product], N'')
  OR T.[plan_status] <> S.[plan_status]
  OR ISNULL(T.[plan_description], N'') <> ISNULL(S.[plan_description], N'')
  OR T.[approval_status] <> S.[approval_status]
  OR ISNULL(T.[flow_instance_id], 0) <> ISNULL(S.[flow_instance_id], 0)
  OR ISNULL(T.[initiator_id], 0) <> ISNULL(S.[initiator_id], 0)
  OR ISNULL(T.[initiated_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[initiated_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[approval_opinion], N'') <> ISNULL(S.[approval_opinion], N'')
  OR ISNULL(T.[approved_by], 0) <> ISNULL(S.[approved_by], 0)
  OR ISNULL(T.[approved_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[approved_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[culture_code], N'') <> ISNULL(S.[culture_code], N'') OR T.[is_deleted] <> S.[is_deleted]
  OR ISNULL(T.[ext_field], N'') <> ISNULL(S.[ext_field], N'')
  OR ISNULL(T.[remark], N'') <> ISNULL(S.[remark], N'')
) THEN UPDATE SET
  T.[plan_date] = S.[plan_date],
  T.[receive_date] = S.[receive_date],
  T.[fiscal_year] = S.[fiscal_year],
  T.[plan_month] = S.[plan_month],
  T.[currency_code] = S.[currency_code],
  T.[supplier_code] = S.[supplier_code],
  T.[supplier_name1] = S.[supplier_name1],
  T.[plan_version_code] = S.[plan_version_code],
  T.[plan_version_name] = S.[plan_version_name],
  T.[sales_product] = S.[sales_product],
  T.[plan_status] = S.[plan_status],
  T.[plan_description] = S.[plan_description],
  T.[approval_status] = S.[approval_status],
  T.[flow_instance_id] = S.[flow_instance_id],
  T.[initiator_id] = S.[initiator_id],
  T.[initiated_at] = S.[initiated_at],
  T.[approval_opinion] = S.[approval_opinion],
  T.[approved_by] = S.[approved_by],
  T.[approved_at] = S.[approved_at],
  T.[culture_code] = S.[culture_code],
  T.[ext_field] = S.[ext_field],
  T.[remark] = S.[remark],
  T.[created_by] = S.[created_by],
  T.[created_at] = COALESCE(S.[created_at], T.[created_at], @now),
  T.[updated_by] = S.[updated_by],
  T.[updated_at] = S.[updated_at],
  T.[is_deleted] = S.[is_deleted],
  T.[deleted_by] = S.[deleted_by],
  T.[deleted_at] = S.[deleted_at]
WHEN NOT MATCHED THEN
  INSERT (
    [id],[plant_code],[sales_plan_code],[plan_date],[receive_date],
    [fiscal_year],[plan_month],[currency_code],[supplier_code],[supplier_name1],
    [plan_version_code],[plan_version_name],[sales_product],[plan_status],[plan_description],
    [approval_status],[flow_instance_id],[initiator_id],[initiated_at],[approval_opinion],[approved_by],[approved_at],
    [tenant_code],[company_code],[culture_code],[ext_field],[remark],
    [created_by],[created_at],[updated_by],[updated_at],[is_deleted],[deleted_by],[deleted_at]
  )
  VALUES (
    S.[id],S.[plant_code],S.[sales_plan_code],S.[plan_date],S.[receive_date],
    S.[fiscal_year],S.[plan_month],S.[currency_code],S.[supplier_code],S.[supplier_name1],
    S.[plan_version_code],S.[plan_version_name],S.[sales_product],S.[plan_status],S.[plan_description],
    S.[approval_status],S.[flow_instance_id],S.[initiator_id],S.[initiated_at],S.[approval_opinion],S.[approved_by],S.[approved_at],
    S.[tenant_code],S.[company_code],S.[culture_code],S.[ext_field],S.[remark],
    COALESCE(S.[created_by], @sync_user_id), COALESCE(S.[created_at], @now), S.[updated_by], S.[updated_at],
    S.[is_deleted], S.[deleted_by], S.[deleted_at]
  )
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[plant_code], INSERTED.[sales_plan_code]
INTO #hdr_delta (rn, oper_type, id, [plant_code], [sales_plan_code]);
  SET @dml_n = @@ROWCOUNT;
  SELECT
    N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
    N'merge' AS [phase],
    @merge_from_rn AS [from_rn],
    CASE WHEN @merge_to_rn > @merge_max_rn THEN @merge_max_rn ELSE @merge_to_rn END AS [to_rn],
    @merge_max_rn AS [max_rn],
    @dml_n AS [batch_rows];
  SET @progress_msg = CONCAT(
    N'QUARTZ_SYNC_PROGRESS|',
    N'merge', N'|',
    CAST((@merge_from_rn) AS NVARCHAR(20)), N'|',
    CAST((CASE WHEN @merge_to_rn > @merge_max_rn THEN @merge_max_rn ELSE @merge_to_rn END) AS NVARCHAR(20)), N'|',
    CAST((@merge_max_rn) AS NVARCHAR(20)), N'|',
    CAST((@dml_n) AS NVARCHAR(20)), N'|',
    N'');
  RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;
  SET @merge_from_rn = @merge_to_rn + 1;
END

UPDATE S SET S.[id] = T.[id]
FROM #hdr S
INNER JOIN [takt_logistics_manufacturing_mds_sales_forecast_header] T
  ON T.[tenant_code] = S.[tenant_code] AND T.[company_code] = S.[company_code]
 AND LTRIM(RTRIM(T.[plant_code])) = S.[plant_code]
 AND LTRIM(RTRIM(T.[sales_plan_code])) = S.[sales_plan_code];

UPDATE T SET T.[is_deleted] = 1, T.[deleted_by] = @sync_user_id, T.[deleted_at] = @now, T.[updated_by] = @sync_user_id, T.[updated_at] = @now
OUTPUT INSERTED.[id], INSERTED.[plant_code], INSERTED.[sales_plan_code]
INTO #hdr_soft ([id], [plant_code], [sales_plan_code])
FROM [takt_logistics_manufacturing_mds_sales_forecast_header] T
WHERE T.[is_deleted] = 0
  AND EXISTS (SELECT 1 FROM #hdr S0 WHERE S0.[tenant_code] = T.[tenant_code] AND S0.[company_code] = T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #hdr S WHERE S.[id] = T.[id]);
DECLARE @hdr_delete INT = @@ROWCOUNT;

INSERT INTO #item
SELECT S.rn, @base_id + 1000000000 + S.rn, 0,
  S.[company_code], S.[plant_code], S.[tenant_code], S.[culture_code], S.[sales_plan_code], S.[line_number],
  S.[product_category_code], S.[profit_center_code], S.[model_code],
  S.[material_code], S.[material_description],
  S.[plan_quantity], S.[plan_quantity_delta],
  S.[is_obsolete],
  S.[ext_field], S.[remark],
  S.[created_by], S.[created_at], S.[updated_by], S.[updated_at], S.[deleted_by], S.[deleted_at], S.[is_deleted]
FROM (
  SELECT N.*, ROW_NUMBER() OVER (ORDER BY N.[plant_code], N.[sales_plan_code], N.[material_code]) AS rn
  FROM (
    SELECT
      LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4) AS [company_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4) AS [plant_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3) AS [tenant_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[culture_code], N''))), 5) AS [culture_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(SH.[sales_plan_code])), 20), N''), N'') AS [sales_plan_code],
      COALESCE(TRY_CAST(R.[line_number] AS INT), 0) AS [line_number],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[product_category_code])), 4), N''), N'') AS [product_category_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[profit_center_code])), 10), N''), N'') AS [profit_center_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[model_code])), 40), N''), N'') AS [model_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[material_code])), 20), N''), N'') AS [material_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[material_description])), 40), N''), N'') AS [material_description],
      ROUND(COALESCE(TRY_CAST(R.[plan_quantity] AS DECIMAL(18,8)), 0), 4) AS [plan_quantity],
      ROUND(COALESCE(TRY_CAST(R.[plan_quantity_delta] AS DECIMAL(18,8)), 0), 4) AS [plan_quantity_delta],
      ISNULL(TRY_CAST(R.[is_obsolete] AS INT), 0) AS [is_obsolete],
      ISNULL(R.[ext_field], N'{}') AS [ext_field],
      ISNULL(LEFT(LTRIM(RTRIM(ISNULL(R.[remark], N''))), 500), N'') AS [remark],
      COALESCE(TRY_CAST(R.[created_by] AS BIGINT), 0) AS [created_by],
      R.[created_at] AS [created_at],
      TRY_CAST(R.[updated_by] AS BIGINT) AS [updated_by],
      R.[updated_at] AS [updated_at],
      TRY_CAST(R.[deleted_by] AS BIGINT) AS [deleted_by],
      R.[deleted_at] AS [deleted_at],
      CASE WHEN ISNULL(R.[is_deleted], 0) = 0 THEN 0 ELSE 1 END AS [is_deleted],
      ROW_NUMBER() OVER (
        PARTITION BY
          LEFT(LTRIM(RTRIM(ISNULL(SH.[tenant_code], N''))), 3),
          LEFT(LTRIM(RTRIM(ISNULL(SH.[company_code], N''))), 4),
          LEFT(LTRIM(RTRIM(ISNULL(SH.[plant_code], N''))), 4),
          LTRIM(RTRIM(SH.[sales_plan_code])),
          LTRIM(RTRIM(R.[material_code]))
        ORDER BY ISNULL(R.[is_deleted], 0), ISNULL(R.[updated_at], CAST('1900-01-01' AS DATETIME)) DESC
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line] R
    INNER JOIN [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] SH
      ON SH.[id] = R.[sales_plan_id]
    WHERE LTRIM(RTRIM(ISNULL(R.[material_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[plant_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[company_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[culture_code], N''))) <> N''
  ) N
  WHERE N.dup_rn = 1
) S
WHERE @batch_size = 0 OR S.rn <= @batch_size;

UPDATE I
SET I.[sales_plan_id] = H.[id], I.[id] = COALESCE(T.[id], I.[id]), I.[plant_code] = H.[plant_code], I.[sales_plan_code] = H.[sales_plan_code]
FROM #item I
INNER JOIN #hdr H
  ON H.[tenant_code] = I.[tenant_code] AND H.[company_code] = I.[company_code]
 AND H.[plant_code] = I.[plant_code] AND H.[sales_plan_code] = I.[sales_plan_code]
LEFT JOIN [takt_logistics_manufacturing_mds_sales_forecast_line] T
  ON T.[tenant_code] = I.[tenant_code] AND T.[company_code] = I.[company_code]
 AND T.[sales_plan_id] = H.[id]
 AND LTRIM(RTRIM(T.[material_code])) = I.[material_code];

DECLARE @item_source INT = (SELECT COUNT(*) FROM #item WHERE [sales_plan_id] <> 0);
SELECT
  N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
  N'load' AS [phase],
  CAST(1 AS INT) AS [from_rn],
  @item_source AS [to_rn],
  @item_source AS [max_rn],
  @item_source AS [batch_rows];
SET @progress_msg = CONCAT(
  N'QUARTZ_SYNC_PROGRESS|',
  N'load', N'|',
  CAST((CAST(1 AS INT)) AS NVARCHAR(20)), N'|',
  CAST((@item_source) AS NVARCHAR(20)), N'|',
  CAST((@item_source) AS NVARCHAR(20)), N'|',
  CAST((@item_source) AS NVARCHAR(20)), N'|',
  N'');
RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;
DELETE FROM #item WHERE [sales_plan_id] = 0;

IF EXISTS (
  SELECT 1 FROM #item
  GROUP BY [tenant_code], [company_code], [sales_plan_id], [material_code]
  HAVING COUNT(*) > 1
)
BEGIN
  THROW 50001, N'明细业务键重复', 1;
END;

DECLARE @item_before INT = (
  SELECT COUNT(*) FROM [takt_logistics_manufacturing_mds_sales_forecast_line] T
  WHERE T.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code])
);

-- 先回填目标明细销售预测 ID（工厂+预测编码在主表唯一），再同步
SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) I
  SET I.[sales_plan_id] = U.[id], I.[updated_by] = @sync_user_id, I.[updated_at] = @now
  FROM [takt_logistics_manufacturing_mds_sales_forecast_line] AS I
  INNER JOIN (
    SELECT
      H.[tenant_code], H.[company_code],
      LTRIM(RTRIM(H.[plant_code])) AS [plant_code],
      LTRIM(RTRIM(H.[sales_plan_code])) AS [sales_plan_code],
      MIN(H.[id]) AS [id]
    FROM [takt_logistics_manufacturing_mds_sales_forecast_header] AS H
    WHERE H.[is_deleted] = 0
    GROUP BY H.[tenant_code], H.[company_code], LTRIM(RTRIM(H.[plant_code])), LTRIM(RTRIM(H.[sales_plan_code]))
    HAVING COUNT(*) = 1
  ) AS U
    ON U.[tenant_code] = I.[tenant_code]
   AND U.[company_code] = I.[company_code]
   AND U.[plant_code] = LTRIM(RTRIM(I.[plant_code]))
   AND U.[sales_plan_code] = LTRIM(RTRIM(I.[sales_plan_code]))
  WHERE I.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = I.[tenant_code] AND S.[company_code] = I.[company_code])
    AND (I.[sales_plan_id] IS NULL OR I.[sales_plan_id] = 0 OR I.[sales_plan_id] <> U.[id])
    AND NOT EXISTS (
      SELECT 1
      FROM [takt_logistics_manufacturing_mds_sales_forecast_line] AS X
      WHERE X.[tenant_code] = I.[tenant_code]
        AND X.[company_code] = I.[company_code]
        AND X.[sales_plan_id] = U.[id]
        AND LTRIM(RTRIM(X.[material_code])) = LTRIM(RTRIM(I.[material_code]))
        AND X.[id] <> I.[id]
    );
  SET @dml_n = @@ROWCOUNT;
END

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #item), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_logistics_manufacturing_mds_sales_forecast_line] AS T
USING (SELECT * FROM #item WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code] = S.[tenant_code] AND T.[company_code] = S.[company_code]
 AND T.[sales_plan_id] = S.[sales_plan_id]
 AND LTRIM(RTRIM(T.[material_code])) = S.[material_code]
WHEN MATCHED AND (
  ISNULL(T.[sales_plan_code], N'') <> ISNULL(S.[sales_plan_code], N'')
  OR T.[line_number] <> S.[line_number]
  OR ISNULL(T.[product_category_code], N'') <> S.[product_category_code]
  OR ISNULL(T.[profit_center_code], N'') <> S.[profit_center_code]
  OR ISNULL(T.[model_code], N'') <> S.[model_code]
  OR ISNULL(T.[material_description], N'') <> S.[material_description]
  OR T.[plan_quantity] <> S.[plan_quantity]
  OR T.[plan_quantity_delta] <> S.[plan_quantity_delta]
  OR T.[is_obsolete] <> S.[is_obsolete]
  OR ISNULL(T.[plant_code], N'') <> S.[plant_code]
  OR ISNULL(T.[culture_code], N'') <> ISNULL(S.[culture_code], N'')
  OR T.[is_deleted] <> S.[is_deleted]
  OR ISNULL(T.[ext_field], N'') <> ISNULL(S.[ext_field], N'')
  OR ISNULL(T.[remark], N'') <> ISNULL(S.[remark], N'')
) THEN UPDATE SET
  T.[sales_plan_code] = S.[sales_plan_code],
  T.[line_number] = S.[line_number],
  T.[product_category_code] = S.[product_category_code],
  T.[profit_center_code] = S.[profit_center_code],
  T.[model_code] = S.[model_code],
  T.[material_description] = S.[material_description],
  T.[plan_quantity] = S.[plan_quantity],
  T.[plan_quantity_delta] = S.[plan_quantity_delta],
  T.[is_obsolete] = S.[is_obsolete],
  T.[plant_code] = S.[plant_code],
  T.[culture_code] = S.[culture_code],
  T.[ext_field] = S.[ext_field],
  T.[remark] = S.[remark],
  T.[created_by] = S.[created_by],
  T.[created_at] = COALESCE(S.[created_at], T.[created_at], @now),
  T.[updated_by] = S.[updated_by],
  T.[updated_at] = S.[updated_at],
  T.[is_deleted] = S.[is_deleted],
  T.[deleted_by] = S.[deleted_by],
  T.[deleted_at] = S.[deleted_at]
WHEN NOT MATCHED THEN
  INSERT (
    [id],[sales_plan_id],[plant_code],[sales_plan_code],[line_number],
    [product_category_code],[profit_center_code],[model_code],[material_code],[material_description],
    [plan_quantity],[plan_quantity_delta],[is_obsolete],
    [tenant_code],[company_code],[culture_code],[ext_field],[remark],
    [created_by],[created_at],[updated_by],[updated_at],[is_deleted],[deleted_by],[deleted_at]
  )
  VALUES (
    S.[id],S.[sales_plan_id],S.[plant_code],S.[sales_plan_code],S.[line_number],
    S.[product_category_code],S.[profit_center_code],S.[model_code],S.[material_code],S.[material_description],
    S.[plan_quantity],S.[plan_quantity_delta],S.[is_obsolete],
    S.[tenant_code],S.[company_code],S.[culture_code],S.[ext_field],S.[remark],
    COALESCE(S.[created_by], @sync_user_id), COALESCE(S.[created_at], @now), S.[updated_by], S.[updated_at],
    S.[is_deleted], S.[deleted_by], S.[deleted_at]
  )
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[sales_plan_code], INSERTED.[material_code]
INTO #item_delta (rn, oper_type, id, [sales_plan_code], [material_code]);
  SET @dml_n = @@ROWCOUNT;
  SELECT
    N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
    N'merge' AS [phase],
    @merge_from_rn AS [from_rn],
    CASE WHEN @merge_to_rn > @merge_max_rn THEN @merge_max_rn ELSE @merge_to_rn END AS [to_rn],
    @merge_max_rn AS [max_rn],
    @dml_n AS [batch_rows];
  SET @progress_msg = CONCAT(
    N'QUARTZ_SYNC_PROGRESS|',
    N'merge', N'|',
    CAST((@merge_from_rn) AS NVARCHAR(20)), N'|',
    CAST((CASE WHEN @merge_to_rn > @merge_max_rn THEN @merge_max_rn ELSE @merge_to_rn END) AS NVARCHAR(20)), N'|',
    CAST((@merge_max_rn) AS NVARCHAR(20)), N'|',
    CAST((@dml_n) AS NVARCHAR(20)), N'|',
    N'');
  RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;
  SET @merge_from_rn = @merge_to_rn + 1;
END

UPDATE I SET I.[id] = T.[id]
FROM #item I
INNER JOIN [takt_logistics_manufacturing_mds_sales_forecast_line] T
  ON T.[tenant_code] = I.[tenant_code] AND T.[company_code] = I.[company_code]
 AND T.[sales_plan_id] = I.[sales_plan_id]
 AND LTRIM(RTRIM(T.[material_code])) = I.[material_code];

UPDATE T SET T.[is_deleted] = 1, T.[deleted_by] = @sync_user_id, T.[deleted_at] = @now, T.[updated_by] = @sync_user_id, T.[updated_at] = @now
OUTPUT INSERTED.[id], INSERTED.[sales_plan_code], INSERTED.[material_code]
INTO #item_soft ([id], [sales_plan_code], [material_code])
FROM [takt_logistics_manufacturing_mds_sales_forecast_line] T
WHERE T.[is_deleted] = 0
  AND EXISTS (SELECT 1 FROM #item S0 WHERE S0.[tenant_code] = T.[tenant_code] AND S0.[company_code] = T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #item S WHERE S.[id] = T.[id]);
DECLARE @item_delete INT = @@ROWCOUNT;

DECLARE @hdr_source_active INT = (SELECT COUNT(*) FROM #hdr WHERE [is_deleted] = 0);
DECLARE @item_source_active INT = (SELECT COUNT(*) FROM #item WHERE [is_deleted] = 0);
DECLARE @hdr_after INT = (
  SELECT COUNT(*)
  FROM [takt_logistics_manufacturing_mds_sales_forecast_header] T
  WHERE T.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code])
);
DECLARE @item_after INT = (
  SELECT COUNT(*)
  FROM [takt_logistics_manufacturing_mds_sales_forecast_line] T
  WHERE T.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code])
);
IF @hdr_after <> @hdr_source_active BEGIN DECLARE @hdr_cnt NVARCHAR(200) = CONCAT(N'主表有效行数不一致: source=', @hdr_source_active, N', active=', @hdr_after); THROW 50002, @hdr_cnt, 1; END;
IF @item_after <> @item_source_active BEGIN DECLARE @item_cnt NVARCHAR(200) = CONCAT(N'明细有效行数不一致: source=', @item_source_active, N', active=', @item_after); THROW 50002, @item_cnt, 1; END;

DECLARE @hdr_ins INT = (SELECT COUNT(*) FROM #hdr_delta WHERE oper_type = N'INSERT');
DECLARE @hdr_upd INT = (SELECT COUNT(*) FROM #hdr_delta WHERE oper_type = N'UPDATE');
DECLARE @hdr_unchanged INT = @hdr_source - @hdr_ins - @hdr_upd;
DECLARE @item_ins INT = (SELECT COUNT(*) FROM #item_delta WHERE oper_type = N'INSERT');
DECLARE @item_upd INT = (SELECT COUNT(*) FROM #item_delta WHERE oper_type = N'UPDATE');
DECLARE @item_unchanged INT = @item_source - @item_ins - @item_upd;

DECLARE @hdr_soft_keys NVARCHAR(MAX) = N'';
SELECT @hdr_soft_keys = STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)), N'|', ISNULL([plant_code], N''), N'/', ISNULL([sales_plan_code], N'')) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #hdr_soft ORDER BY [id]) SoftSample;
SET @hdr_soft_keys = ISNULL(@hdr_soft_keys, N'');
IF @hdr_delete > 100 SET @hdr_soft_keys = CONCAT(@hdr_soft_keys, N'; ...(+', CAST(@hdr_delete - 100 AS NVARCHAR(20)), N')');

DECLARE @item_soft_keys NVARCHAR(MAX) = N'';
SELECT @item_soft_keys = STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)), N'|', ISNULL([sales_plan_code], N''), N'/', ISNULL([material_code], N'')) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #item_soft ORDER BY [id]) SoftSample;
SET @item_soft_keys = ISNULL(@item_soft_keys, N'');
IF @item_delete > 100 SET @item_soft_keys = CONCAT(@item_soft_keys, N'; ...(+', CAST(@item_delete - 100 AS NVARCHAR(20)), N')');

DECLARE @hdr_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_header]);
DECLARE @item_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_logistics_manufacturing_mds_sales_forecast_line]);
DECLARE @hdr_physical INT = (SELECT COUNT(*) FROM [takt_logistics_manufacturing_mds_sales_forecast_header] T WHERE EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code]));
DECLARE @item_physical INT = (SELECT COUNT(*) FROM [takt_logistics_manufacturing_mds_sales_forecast_line] T WHERE EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code]));
DECLARE @hdr_soft_total INT = (SELECT COUNT(*) FROM [takt_logistics_manufacturing_mds_sales_forecast_header] T WHERE T.[is_deleted] = 1 AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code]));
DECLARE @item_soft_total INT = (SELECT COUNT(*) FROM [takt_logistics_manufacturing_mds_sales_forecast_line] T WHERE T.[is_deleted] = 1 AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = T.[tenant_code] AND S.[company_code] = T.[company_code]));

SELECT N'QUARTZ_SYNC_SUMMARY' AS [summary_tag], CAST(N'main' AS NVARCHAR(40)) AS [scope],
  @hdr_sap_raw AS [source_raw_count], @hdr_source AS [source_count],
  @hdr_before AS [target_before], @hdr_after AS [target_after],
  @hdr_physical AS [target_physical], @hdr_soft_total AS [soft_deleted],
  @hdr_ins AS [insert_count], @hdr_upd AS [update_count], @hdr_unchanged AS [unchanged_count],
  @hdr_delete AS [delete_count], @hdr_soft_keys AS [soft_deleted_keys]
UNION ALL
SELECT N'QUARTZ_SYNC_SUMMARY', CAST(N'detail' AS NVARCHAR(40)),
  @item_sap_raw, @item_source,
  @item_before, @item_after,
  @item_physical, @item_soft_total,
  @item_ins, @item_upd, @item_unchanged,
  @item_delete, @item_soft_keys;
