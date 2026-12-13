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
DECLARE @updated INT = 0;

-- QT_SYNC_SF_ST：销售预测计划状态
-- 编码前 6 位为自然年+周次（yyyyww）。按该周周一所在自然月分组。
-- 该月最后一天所在周：plan_status=1 启用；同月其余周：plan_status=0 禁用。
-- 锁定（2）与编码不是年周的行不改。只更新所选销售预测编码。须在 QT_SYNC_SF 之后。

IF OBJECT_ID('tempdb..#sf_status') IS NOT NULL DROP TABLE #sf_status;

;WITH parsed AS (
  SELECT
    h.[id],
    h.[plan_status],
    TRY_CAST(LEFT(LTRIM(RTRIM(h.[sales_plan_code])), 4) AS INT) AS [iso_year],
    TRY_CAST(SUBSTRING(LTRIM(RTRIM(h.[sales_plan_code])), 5, 2) AS INT) AS [iso_week]
  FROM [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] AS h
  WHERE h.[tenant_code] = @tenant_code
    AND h.[company_code] = @company_code
    AND h.[is_deleted] = 0
    AND h.[plan_status] <> 2
    AND @sales_forecast_code <> N''
    AND LTRIM(RTRIM(h.[sales_plan_code])) = @sales_forecast_code
    AND LTRIM(RTRIM(h.[sales_plan_code])) LIKE N'[0-9][0-9][0-9][0-9][0-9][0-9]%'
),
weeks AS (
  SELECT
    p.[id],
    p.[plan_status],
    p.[iso_year],
    p.[iso_week],
    DATEADD(DAY, (p.[iso_week] - 1) * 7,
      DATEADD(DAY, -(DATEDIFF(DAY, 0, DATEFROMPARTS(p.[iso_year], 1, 4)) % 7), DATEFROMPARTS(p.[iso_year], 1, 4))
    ) AS [week_monday]
  FROM parsed AS p
  WHERE p.[iso_year] BETWEEN 1900 AND 9998
    AND p.[iso_week] BETWEEN 1 AND 53
),
marked AS (
  SELECT
    w.[id],
    w.[plan_status],
    CASE
      WHEN w.[iso_year] = YEAR(th.[thu])
        AND w.[iso_week] = DATEDIFF(DAY, w1.[week1_monday], mem.[month_end_monday]) / 7 + 1
      THEN 1
      ELSE 0
    END AS [desired_status]
  FROM weeks AS w
  CROSS APPLY (
    SELECT EOMONTH(w.[week_monday]) AS [month_end]
  ) AS me
  CROSS APPLY (
    SELECT DATEADD(DAY, 3 - (DATEDIFF(DAY, 0, me.[month_end]) % 7), me.[month_end]) AS [thu]
  ) AS th
  CROSS APPLY (
    SELECT DATEADD(DAY,
      -(DATEDIFF(DAY, 0, DATEFROMPARTS(YEAR(th.[thu]), 1, 4)) % 7),
      DATEFROMPARTS(YEAR(th.[thu]), 1, 4)) AS [week1_monday]
  ) AS w1
  CROSS APPLY (
    SELECT DATEADD(DAY, -(DATEDIFF(DAY, 0, me.[month_end]) % 7), me.[month_end]) AS [month_end_monday]
  ) AS mem
)
SELECT [id], [desired_status]
INTO #sf_status
FROM marked
WHERE [plan_status] <> [desired_status];

DECLARE @pending INT = (SELECT COUNT(*) FROM #sf_status);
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
  UPDATE TOP (@apply_chunk) h
  SET h.[plan_status] = s.[desired_status],
      h.[updated_by] = @sync_user_id,
      h.[updated_at] = @now
  FROM [dbo].[takt_logistics_manufacturing_mds_sales_forecast_header] AS h
  INNER JOIN #sf_status AS s ON s.[id] = h.[id]
  WHERE h.[tenant_code] = @tenant_code
    AND h.[company_code] = @company_code
    AND h.[is_deleted] = 0
    AND h.[plan_status] <> 2
    AND h.[plan_status] <> s.[desired_status];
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

DECLARE @enabled INT = (SELECT COUNT(*) FROM #sf_status WHERE [desired_status] = 1);
DECLARE @disabled INT = (SELECT COUNT(*) FROM #sf_status WHERE [desired_status] = 0);

DROP TABLE #sf_status;

SELECT
  N'QUARTZ_SYNC_SUMMARY' AS [summary_tag],
  CAST(N'sf_st' AS NVARCHAR(40)) AS [scope],
  @tenant_code AS [tenant_code],
  @company_code AS [company_code],
  @enabled AS [enabled_rows],
  @disabled AS [disabled_rows],
  @updated AS [total_updated_rows];
