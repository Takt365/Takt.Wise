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
DECLARE @apply_chunk INT = 100000;
DECLARE @dml_n INT;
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
-- QT_SYNC_PV_BK：利润中心凭证交易数量、交易金额取绝对值回填
-- 写入：takt_accounting_financial_profit_center_voucher.transaction_quantity / transaction_amount
-- 范围：当前目标库、所选会计期间、未删除、任一列为负数；摘要给出该期间的查询数与更新数
-- 会计期间：ExecuteParams.costingPeriod（yyyy-MM），空则当月
-- ❌ 不读源库；不改 QT_SYNC_PV 的原样同步
-- 建议：QT_SYNC_PV 之后、计算材料费之前
-- =============================================================================

IF OBJECT_ID(N'tempdb..#pv_bk_stat') IS NOT NULL
  DROP TABLE #pv_bk_stat;
CREATE TABLE #pv_bk_stat (
  [period_code] NVARCHAR(7) NOT NULL,
  [queried_count] INT NOT NULL,
  [updated_count] INT NOT NULL
);
INSERT INTO #pv_bk_stat ([period_code], [queried_count], [updated_count])
SELECT
  ISNULL(NULLIF(LEFT(LTRIM(RTRIM(t.[period_code])), 7), N''), N''),
  COUNT(*),
  0
FROM [dbo].[takt_accounting_financial_profit_center_voucher] AS t
WHERE t.[tenant_code] = @tenant_code
  AND t.[company_code] = @company_code
  AND t.[is_deleted] = 0
  AND t.[period_code] = @costing_period
  AND (t.[transaction_quantity] < 0 OR t.[transaction_amount] < 0)
GROUP BY ISNULL(NULLIF(LEFT(LTRIM(RTRIM(t.[period_code])), 7), N''), N'');
DECLARE @pending INT = (SELECT ISNULL(SUM([queried_count]), 0) FROM #pv_bk_stat);
DECLARE @touched TABLE ([period_code] NVARCHAR(7) NOT NULL);

SELECT
  N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
  N'load' AS [phase],
  CAST(1 AS INT) AS [from_rn],
  @pending AS [to_rn],
  @pending AS [max_rn],
  @pending AS [batch_rows];
SET @progress_msg = CONCAT(
  N'QUARTZ_SYNC_PROGRESS|',
  N'load', N'|',
  CAST((CAST(1 AS INT)) AS NVARCHAR(20)), N'|',
  CAST((@pending) AS NVARCHAR(20)), N'|',
  CAST((@pending) AS NVARCHAR(20)), N'|',
  CAST((@pending) AS NVARCHAR(20)), N'|',
  N'');
RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;

SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) t
  SET
    t.[transaction_quantity] = ABS(t.[transaction_quantity]),
    t.[transaction_amount] = ABS(t.[transaction_amount]),
    t.[updated_by] = @sync_user_id,
    t.[updated_at] = @now
  OUTPUT ISNULL(NULLIF(LEFT(LTRIM(RTRIM(inserted.[period_code])), 7), N''), N'')
  INTO @touched ([period_code])
  FROM [dbo].[takt_accounting_financial_profit_center_voucher] AS t
  WHERE t.[tenant_code] = @tenant_code
    AND t.[company_code] = @company_code
    AND t.[is_deleted] = 0
    AND t.[period_code] = @costing_period
    AND (t.[transaction_quantity] < 0 OR t.[transaction_amount] < 0);
  SET @dml_n = @@ROWCOUNT;
  SET @updated = @updated + @dml_n;
  SELECT
    N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
    N'merge' AS [phase],
    CASE WHEN @updated - @dml_n + 1 < 1 THEN 0 ELSE @updated - @dml_n + 1 END AS [from_rn],
    @updated AS [to_rn],
    @pending AS [max_rn],
    @dml_n AS [batch_rows];
  SET @progress_msg = CONCAT(
    N'QUARTZ_SYNC_PROGRESS|',
    N'merge', N'|',
    CAST((CASE WHEN @updated - @dml_n + 1 < 1 THEN 0 ELSE @updated - @dml_n + 1 END) AS NVARCHAR(20)), N'|',
    CAST((@updated) AS NVARCHAR(20)), N'|',
    CAST((@pending) AS NVARCHAR(20)), N'|',
    CAST((@dml_n) AS NVARCHAR(20)), N'|',
    N'');
  RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;
END

UPDATE s
SET s.[updated_count] = c.[cnt]
FROM #pv_bk_stat AS s
INNER JOIN (
  SELECT [period_code], COUNT(*) AS [cnt]
  FROM @touched
  GROUP BY [period_code]
) AS c
  ON c.[period_code] = s.[period_code];
INSERT INTO #pv_bk_stat ([period_code], [queried_count], [updated_count])
SELECT c.[period_code], 0, c.[cnt]
FROM (
  SELECT [period_code], COUNT(*) AS [cnt]
  FROM @touched
  GROUP BY [period_code]
) AS c
WHERE NOT EXISTS (
  SELECT 1
  FROM #pv_bk_stat AS s
  WHERE s.[period_code] = c.[period_code]
);
DECLARE @period_rows INT = (SELECT COUNT(*) FROM #pv_bk_stat);
DECLARE @period_min NVARCHAR(7);
DECLARE @period_max NVARCHAR(7);
DECLARE @queried_total INT = (SELECT ISNULL(SUM([queried_count]), 0) FROM #pv_bk_stat);
DECLARE @updated_total INT = (SELECT ISNULL(SUM([updated_count]), 0) FROM #pv_bk_stat);
IF @period_rows = 0
BEGIN
  SET @period_min = @costing_period;
  SET @period_max = @costing_period;
END
ELSE
BEGIN
  SELECT
    @period_min = MIN(NULLIF([period_code], N'')),
    @period_max = MAX(NULLIF([period_code], N''))
  FROM #pv_bk_stat;
END
DECLARE @period_span NVARCHAR(20) =
  CASE
    WHEN @period_min IS NULL AND @period_max IS NULL THEN N''
    WHEN @period_min IS NULL THEN @period_max
    WHEN @period_max IS NULL THEN @period_min
    WHEN @period_min = @period_max THEN @period_min
    ELSE @period_min + N'～' + @period_max
  END;
SELECT
  N'QUARTZ_SYNC_SUMMARY' AS [summary_tag],
  CAST(N'pv_bk' AS NVARCHAR(40)) AS [scope],
  x.[period_code],
  x.[queried_count],
  x.[update_count]
FROM (
  SELECT
    CAST(0 AS INT) AS [sort_key],
    CAST(@period_span AS NVARCHAR(20)) AS [period_code],
    @queried_total AS [queried_count],
    @updated_total AS [update_count]
  WHERE @period_rows <> 1
  UNION ALL
  SELECT
    CAST(1 AS INT) AS [sort_key],
    s.[period_code],
    s.[queried_count],
    s.[updated_count] AS [update_count]
  FROM #pv_bk_stat AS s
) AS x
ORDER BY x.[sort_key], x.[period_code];
