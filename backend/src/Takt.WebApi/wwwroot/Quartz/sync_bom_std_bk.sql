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
DECLARE @now DATETIME = GETDATE();
DECLARE @updated INT = 0;
DECLARE @costing_period_raw NVARCHAR(40) = LTRIM(RTRIM(N'{{CostingPeriod}}'));
DECLARE @costing_y INT = TRY_CONVERT(INT, LEFT(@costing_period_raw, 4));
DECLARE @costing_m INT = TRY_CONVERT(INT, SUBSTRING(@costing_period_raw, 6, 2));
IF @costing_period_raw IS NULL
  OR @costing_period_raw = N''
  OR SUBSTRING(@costing_period_raw, 5, 1) <> N'-'
  OR @costing_y IS NULL
  OR @costing_m IS NULL
  OR @costing_m < 1
  OR @costing_m > 12
BEGIN
  SET @costing_y = YEAR(GETDATE());
  SET @costing_m = MONTH(GETDATE());
END
DECLARE @period_start DATE = DATEFROMPARTS(@costing_y, @costing_m, 1);
DECLARE @costing_period NVARCHAR(7) = CONVERT(CHAR(7), @period_start, 23);

-- =============================================================================
-- QT_SYNC_BOM_STD_BK：BOM 物料成本展开行标准价格回填
-- 源：takt_logistics_materials_material_valuation（年分表存在则用 {base}_{yyyy}）
--   standard_price / price_unit / currency_code
-- 目标：takt_logistics_manufacturing_bom_material_cost_line（年分表优先）
--   standard_price / standard_price_unit / standard_currency_code
-- 匹配：租户+公司+工厂+会计期间+组件编码=物料编码
-- 仅回填：批量标识空、生产相关=X、PCB SECT 标识空、采购类型=F
-- 标准价：同工厂、会计期间=核算月、组件编码=物料编码；仅 standard_price=0 且源 standard_price>0
-- 须选业务库；核算月 ExecuteParams.costingPeriod（yyyy-MM），空则当月
-- 建议在 QT_SYNC_MAT_VAL / QT_SYNC_BOM_LINE 之后、成本合计之前
-- =============================================================================

DECLARE @bom SYSNAME = N'takt_logistics_manufacturing_bom_material_cost_line_' + CAST(@costing_y AS NVARCHAR(4));
DECLARE @val SYSNAME = N'takt_logistics_materials_material_valuation_' + CAST(@costing_y AS NVARCHAR(4));
IF OBJECT_ID(N'dbo.' + @bom, N'U') IS NULL
  SET @bom = N'takt_logistics_manufacturing_bom_material_cost_line';
IF OBJECT_ID(N'dbo.' + @val, N'U') IS NULL
  SET @val = N'takt_logistics_materials_material_valuation';

DECLARE @sql NVARCHAR(MAX) = N'
UPDATE t
SET
  t.[standard_price] = ROUND(v.[standard_price], 5),
  t.[standard_price_unit] = CASE WHEN ISNULL(v.[price_unit], 0) <= 0 THEN 1 ELSE v.[price_unit] END,
  t.[standard_currency_code] = COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(v.[currency_code], N''''))), 3), N''''), N''CNY''),
  t.[updated_by] = @sync_user_id,
  t.[updated_at] = @now
FROM [dbo].' + QUOTENAME(@bom) + N' AS t
INNER JOIN [dbo].' + QUOTENAME(@val) + N' AS v
  ON v.[tenant_code] = t.[tenant_code]
 AND v.[company_code] = t.[company_code]
 AND v.[plant_code] = t.[plant_code]
 AND v.[period_code] = t.[period_code]
 AND v.[material_code] = t.[component_code]
 AND v.[is_deleted] = 0
 AND v.[standard_price] > 0
WHERE t.[tenant_code] = @tenant_code
  AND t.[company_code] = @company_code
  AND t.[is_deleted] = 0
  AND t.[period_code] = @costing_period
  AND t.[standard_price] = 0
  AND LTRIM(RTRIM(ISNULL(t.[production_related], N''''))) = N''X''
  AND LTRIM(RTRIM(ISNULL(t.[purchase_type], N''''))) = N''F''
  AND LTRIM(RTRIM(ISNULL(t.[batch_indicator], N''''))) = N''''
  AND LTRIM(RTRIM(ISNULL(t.[pcb_sect_indicator], N''''))) = N'''';
SET @updated = @@ROWCOUNT;
';
EXEC sp_executesql
  @sql,
  N'@tenant_code NVARCHAR(3), @company_code NVARCHAR(4), @costing_period NVARCHAR(7), @sync_user_id BIGINT, @now DATETIME, @updated INT OUTPUT',
  @tenant_code = @tenant_code,
  @company_code = @company_code,
  @costing_period = @costing_period,
  @sync_user_id = @sync_user_id,
  @now = @now,
  @updated = @updated OUTPUT;

SELECT
  N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
  N'merge' AS [phase],
  CAST(1 AS INT) AS [from_rn],
  @updated AS [to_rn],
  @updated AS [max_rn],
  @updated AS [batch_rows];
SET @progress_msg = CONCAT(
  N'QUARTZ_SYNC_PROGRESS|',
  N'merge', N'|',
  N'1', N'|',
  CAST(@updated AS NVARCHAR(20)), N'|',
  CAST(@updated AS NVARCHAR(20)), N'|',
  CAST(@updated AS NVARCHAR(20)), N'|',
  N'');
RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;

SELECT
  N'QUARTZ_SYNC_SUMMARY' AS [summary_tag],
  CAST(N'bc_std_bk' AS NVARCHAR(40)) AS [scope],
  @updated AS [source_count],
  @updated AS [update_count],
  0 AS [insert_count],
  0 AS [delete_count],
  0 AS [target_before],
  0 AS [target_after],
  0 AS [target_physical],
  0 AS [soft_deleted],
  0 AS [unchanged_count];
