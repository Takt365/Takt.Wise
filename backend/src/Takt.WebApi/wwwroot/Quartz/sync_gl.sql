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

-- 源表 / 目标表：同名 + 列与 总账凭证 主子表一致
-- {{SourceDatabase}}.dbo.takt_accounting_financial_general_ledger_voucher_header / takt_accounting_financial_general_ledger_voucher_line → 当前租户库同名表
-- 主表唯一键：Tenant+Company+general_ledger_voucher_code
-- 明细唯一键：general_ledger_voucher_header_id+line_number
-- 源明细 FK：先按 general_ledger_voucher_code 回填 general_ledger_voucher_header_id，再 SH.id=R.general_ledger_voucher_header_id 装入
-- tenant_code 写入时固定为目标库租户；company/plant/culture 优先源表本列，为空时回退任务参数

IF OBJECT_ID('tempdb..#hdr') IS NOT NULL DROP TABLE #hdr;
IF OBJECT_ID('tempdb..#item') IS NOT NULL DROP TABLE #item;
IF OBJECT_ID('tempdb..#hdr_delta') IS NOT NULL DROP TABLE #hdr_delta;
IF OBJECT_ID('tempdb..#item_delta') IS NOT NULL DROP TABLE #item_delta;
IF OBJECT_ID('tempdb..#hdr_soft') IS NOT NULL DROP TABLE #hdr_soft;
IF OBJECT_ID('tempdb..#item_soft') IS NOT NULL DROP TABLE #item_soft;

CREATE TABLE #hdr (
  [rn] INT,
  [id] BIGINT,
  [plant_code] NVARCHAR(4),
  [general_ledger_voucher_code] NVARCHAR(40),
  [line_number] INT,
  [account_title_code] NVARCHAR(40),
  [period_code] NVARCHAR(7),
  [posting_date] DATETIME,
  [document_date] DATETIME,
  [assignment] NVARCHAR(40),
  [reference_code] NVARCHAR(40),
  [general_ledger_voucher_type] NVARCHAR(20),
  [controlling_area_code] NVARCHAR(4),
  [debit_credit_indicator] NVARCHAR(20),
  [tax_code] NVARCHAR(2),
  [amount] DECIMAL(18,2),
  [base_currency_code] NVARCHAR(3),
  [voucher_amount] DECIMAL(18,2),
  [general_ledger_amount] DECIMAL(18,2),
  [general_ledger_currency_code] NVARCHAR(3),
  [tax_amount] DECIMAL(18,2),
  [header_text] NVARCHAR(200),
  [is_reverse_posting] INT,
  [ext_field] NVARCHAR(MAX),
  [remark] NVARCHAR(MAX),
  [created_by] BIGINT,
  [created_at] DATETIME,
  [updated_by] BIGINT,
  [updated_at] DATETIME,
  [deleted_by] BIGINT,
  [deleted_at] DATETIME,
  [is_deleted] INT,
  [tenant_code] NVARCHAR(3),
  [company_code] NVARCHAR(4),
  [culture_code] NVARCHAR(5));

CREATE TABLE #item (
  [rn] INT,
  [id] BIGINT,
  [general_ledger_voucher_header_id] BIGINT,
  [plant_code] NVARCHAR(4),
  [general_ledger_voucher_code] NVARCHAR(40),
  [line_number] INT,
  [account_title_code] NVARCHAR(40),
  [clearing_date] DATETIME,
  [clearing_voucher_code] NVARCHAR(40),
  [assignment] NVARCHAR(40),
  [reference_code] NVARCHAR(40),
  [general_ledger_voucher_type] NVARCHAR(20),
  [debit_credit_indicator] NVARCHAR(20),
  [tax_code] NVARCHAR(2),
  [amount] DECIMAL(18,2),
  [base_currency_code] NVARCHAR(3),
  [foreign_amount] DECIMAL(18,2),
  [tax_amount] DECIMAL(18,2),
  [line_text] NVARCHAR(200),
  [cost_center_code] NVARCHAR(6),
  [profit_center_code] NVARCHAR(4),
  [is_open_item] INT,
  [is_reversal_clearing] INT,
  [is_reversal] INT,
  [is_voucher_archived] INT,
  [general_ledger_amount] DECIMAL(18,2),
  [general_ledger_currency_code] NVARCHAR(3),
  [is_reverse_posting] INT,
  [is_obsolete] INT,
  [ext_field] NVARCHAR(MAX),
  [remark] NVARCHAR(MAX),
  [created_by] BIGINT,
  [created_at] DATETIME,
  [updated_by] BIGINT,
  [updated_at] DATETIME,
  [deleted_by] BIGINT,
  [deleted_at] DATETIME,
  [is_deleted] INT,
  [tenant_code] NVARCHAR(3),
  [company_code] NVARCHAR(4),
  [culture_code] NVARCHAR(5));

CREATE TABLE #hdr_delta (
  rn INT, oper_type NVARCHAR(10), id BIGINT,
  [general_ledger_voucher_code] NVARCHAR(40)
);
CREATE TABLE #item_delta (
  rn INT, oper_type NVARCHAR(10), id BIGINT,
  [general_ledger_voucher_code] NVARCHAR(40), [line_number] INT
);
CREATE TABLE #hdr_soft (
  [id] BIGINT,
  [general_ledger_voucher_code] NVARCHAR(40)
);
CREATE TABLE #item_soft (
  [id] BIGINT,
  [general_ledger_voucher_code] NVARCHAR(40),
  [line_number] INT
);

INSERT INTO #hdr ([rn],[id],[plant_code],[general_ledger_voucher_code],[line_number],[account_title_code],[period_code],[posting_date],[document_date],[assignment],[reference_code],[general_ledger_voucher_type],[controlling_area_code],[debit_credit_indicator],[tax_code],[amount],[base_currency_code],[voucher_amount],[general_ledger_amount],[general_ledger_currency_code],[tax_amount],[header_text],[is_reverse_posting],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
SELECT
  S.rn,
  @base_id + S.rn,
  S.[plant_code],
  S.[general_ledger_voucher_code],
  S.[line_number],
  S.[account_title_code],
  S.[period_code],
  S.[posting_date],
  S.[document_date],
  S.[assignment],
  S.[reference_code],
  S.[general_ledger_voucher_type],
  S.[controlling_area_code],
  S.[debit_credit_indicator],
  S.[tax_code],
  S.[amount],
  S.[base_currency_code],
  S.[voucher_amount],
  S.[general_ledger_amount],
  S.[general_ledger_currency_code],
  S.[tax_amount],
  S.[header_text],
  S.[is_reverse_posting],
  S.[ext_field],
  S.[remark],
  S.[created_by],
  S.[created_at],
  S.[updated_by],
  S.[updated_at],
  S.[deleted_by],
  S.[deleted_at],
  S.[is_deleted],
  S.[tenant_code],
  S.[company_code],
  S.[culture_code]
FROM (
  SELECT
    N.*,
    ROW_NUMBER() OVER (ORDER BY N.[tenant_code], N.[company_code], N.[general_ledger_voucher_code]) AS rn
  FROM (
    SELECT
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4), N''), @plant_code) AS [plant_code],
      LTRIM(RTRIM(ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[general_ledger_voucher_code], N''))), 40), N''), N''))) AS [general_ledger_voucher_code],
      ISNULL(TRY_CAST(R.[line_number] AS INT), 0) AS [line_number],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[account_title_code], N''))), 40), N'') AS [account_title_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[period_code], N''))), 7), N''), N'') AS [period_code],
      ISNULL(TRY_CAST(R.[posting_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [posting_date],
      ISNULL(TRY_CAST(R.[document_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [document_date],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[assignment], N''))), 40), N'') AS [assignment],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reference_code], N''))), 40), N'') AS [reference_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[general_ledger_voucher_type], N''))), 20), N''), N'') AS [general_ledger_voucher_type],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[controlling_area_code], N''))), 4), N'') AS [controlling_area_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[debit_credit_indicator], N''))), 20), N'') AS [debit_credit_indicator],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tax_code], N''))), 2), N'') AS [tax_code],
      ISNULL(ROUND(TRY_CAST(R.[amount] AS DECIMAL(18,2)), 2), 0) AS [amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[base_currency_code], N''))), 3), N''), N'CNY') AS [base_currency_code],
      ISNULL(ROUND(TRY_CAST(R.[voucher_amount] AS DECIMAL(18,2)), 2), 0) AS [voucher_amount],
      ISNULL(ROUND(TRY_CAST(R.[general_ledger_amount] AS DECIMAL(18,2)), 2), 0) AS [general_ledger_amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[general_ledger_currency_code], N''))), 3), N''), N'CNY') AS [general_ledger_currency_code],
      ISNULL(ROUND(TRY_CAST(R.[tax_amount] AS DECIMAL(18,2)), 2), 0) AS [tax_amount],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[header_text], N''))), 200), N'') AS [header_text],
      ISNULL(TRY_CAST(R.[is_reverse_posting] AS INT), 0) AS [is_reverse_posting],
      ISNULL(R.[ext_field], N'{}') AS [ext_field],
      ISNULL(LEFT(R.[remark], 500), N'') AS [remark],
      COALESCE(TRY_CAST(R.[created_by] AS BIGINT), 0) AS [created_by],
      ISNULL(TRY_CAST(R.[created_at] AS DATETIME), @now) AS [created_at],
      TRY_CAST(R.[updated_by] AS BIGINT) AS [updated_by],
      TRY_CAST(R.[updated_at] AS DATETIME) AS [updated_at],
      TRY_CAST(R.[deleted_by] AS BIGINT) AS [deleted_by],
      TRY_CAST(R.[deleted_at] AS DATETIME) AS [deleted_at],
      CASE WHEN ISNULL(R.[is_deleted], 0) = 0 THEN 0 ELSE 1 END AS [is_deleted],
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code) AS [tenant_code],
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code) AS [company_code],
      COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(R.[culture_code], N''))), N''), @culture_code) AS [culture_code],
      ROW_NUMBER() OVER (
        PARTITION BY
          COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code),
          COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code),
          LTRIM(RTRIM(R.[general_ledger_voucher_code]))
        ORDER BY R.[id]
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_header] R
    WHERE LTRIM(RTRIM(ISNULL(R.[general_ledger_voucher_code], N''))) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code) <> N''
      AND COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(R.[culture_code], N''))), N''), @culture_code) <> N''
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
DECLARE @hdr_sap_keys INT = (
  SELECT COUNT(*) FROM (
    SELECT
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code) AS [tenant_code],
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code) AS [company_code],
      LTRIM(RTRIM(R.[general_ledger_voucher_code])) AS [general_ledger_voucher_code]
    FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_header] R
    WHERE LTRIM(RTRIM(ISNULL(R.[general_ledger_voucher_code], N''))) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code) <> N''
      AND COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(R.[culture_code], N''))), N''), @culture_code) <> N''
    GROUP BY
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code),
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code),
      LTRIM(RTRIM(R.[general_ledger_voucher_code]))
  ) K
);
IF @hdr_source <> @hdr_sap_keys
BEGIN
  DECLARE @hdr_src_msg NVARCHAR(200) = CONCAT(N'主表业务键装入不一致: keys=', @hdr_sap_keys, N', loaded=', @hdr_source);
  THROW 50003, @hdr_src_msg, 1;
END;

DECLARE @hdr_before INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_header] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #hdr), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_accounting_financial_general_ledger_voucher_header] AS T
USING (SELECT * FROM #hdr WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code]=S.[tenant_code] AND T.[company_code]=S.[company_code]
 AND LTRIM(RTRIM(T.[general_ledger_voucher_code]))=S.[general_ledger_voucher_code]
WHEN MATCHED AND (
  ISNULL(T.[line_number], 0) <> ISNULL(S.[line_number], 0)
  OR ISNULL(T.[account_title_code], N'') <> ISNULL(S.[account_title_code], N'')
  OR ISNULL(T.[period_code], N'') <> ISNULL(S.[period_code], N'')
  OR ISNULL(T.[posting_date], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[posting_date], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[document_date], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[document_date], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[assignment], N'') <> ISNULL(S.[assignment], N'')
  OR ISNULL(T.[reference_code], N'') <> ISNULL(S.[reference_code], N'')
  OR ISNULL(T.[general_ledger_voucher_type], N'') <> ISNULL(S.[general_ledger_voucher_type], N'')
  OR ISNULL(T.[controlling_area_code], N'') <> ISNULL(S.[controlling_area_code], N'')
  OR ISNULL(T.[debit_credit_indicator], N'') <> ISNULL(S.[debit_credit_indicator], N'')
  OR ISNULL(T.[tax_code], N'') <> ISNULL(S.[tax_code], N'')
  OR ISNULL(T.[amount], 0) <> ISNULL(S.[amount], 0)
  OR ISNULL(T.[base_currency_code], N'') <> ISNULL(S.[base_currency_code], N'')
  OR ISNULL(T.[voucher_amount], 0) <> ISNULL(S.[voucher_amount], 0)
  OR ISNULL(T.[general_ledger_amount], 0) <> ISNULL(S.[general_ledger_amount], 0)
  OR ISNULL(T.[general_ledger_currency_code], N'') <> ISNULL(S.[general_ledger_currency_code], N'')
  OR ISNULL(T.[tax_amount], 0) <> ISNULL(S.[tax_amount], 0)
  OR ISNULL(T.[header_text], N'') <> ISNULL(S.[header_text], N'')
  OR ISNULL(T.[is_reverse_posting], 0) <> ISNULL(S.[is_reverse_posting], 0)
  OR ISNULL(T.[ext_field], N'') <> ISNULL(S.[ext_field], N'')
  OR ISNULL(T.[remark], N'') <> ISNULL(S.[remark], N'')
  OR ISNULL(T.[created_by], 0) <> ISNULL(S.[created_by], 0)
  OR ISNULL(T.[created_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[created_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[updated_by], 0) <> ISNULL(S.[updated_by], 0)
  OR ISNULL(T.[updated_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[updated_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[deleted_by], 0) <> ISNULL(S.[deleted_by], 0)
  OR ISNULL(T.[deleted_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[deleted_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[is_deleted], 0) <> ISNULL(S.[is_deleted], 0)
) THEN UPDATE SET
  T.[line_number]=S.[line_number],
  T.[account_title_code]=S.[account_title_code],
  T.[period_code]=S.[period_code],
  T.[posting_date]=S.[posting_date],
  T.[document_date]=S.[document_date],
  T.[assignment]=S.[assignment],
  T.[reference_code]=S.[reference_code],
  T.[general_ledger_voucher_type]=S.[general_ledger_voucher_type],
  T.[controlling_area_code]=S.[controlling_area_code],
  T.[debit_credit_indicator]=S.[debit_credit_indicator],
  T.[tax_code]=S.[tax_code],
  T.[amount]=S.[amount],
  T.[base_currency_code]=S.[base_currency_code],
  T.[voucher_amount]=S.[voucher_amount],
  T.[general_ledger_amount]=S.[general_ledger_amount],
  T.[general_ledger_currency_code]=S.[general_ledger_currency_code],
  T.[tax_amount]=S.[tax_amount],
  T.[header_text]=S.[header_text],
  T.[is_reverse_posting]=S.[is_reverse_posting],
  T.[ext_field]=S.[ext_field],
  T.[remark]=S.[remark],
  T.[created_by]=S.[created_by],
  T.[created_at]=S.[created_at],
  T.[updated_by]=S.[updated_by],
  T.[updated_at]=S.[updated_at],
  T.[deleted_by]=S.[deleted_by],
  T.[deleted_at]=S.[deleted_at],
  T.[is_deleted]=S.[is_deleted]
WHEN NOT MATCHED THEN
  INSERT ([id],[plant_code],[general_ledger_voucher_code],[line_number],[account_title_code],[period_code],[posting_date],[document_date],[assignment],[reference_code],[general_ledger_voucher_type],[controlling_area_code],[debit_credit_indicator],[tax_code],[amount],[base_currency_code],[voucher_amount],[general_ledger_amount],[general_ledger_currency_code],[tax_amount],[header_text],[is_reverse_posting],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
  VALUES (S.[id],S.[plant_code],S.[general_ledger_voucher_code],S.[line_number],S.[account_title_code],S.[period_code],S.[posting_date],S.[document_date],S.[assignment],S.[reference_code],S.[general_ledger_voucher_type],S.[controlling_area_code],S.[debit_credit_indicator],S.[tax_code],S.[amount],S.[base_currency_code],S.[voucher_amount],S.[general_ledger_amount],S.[general_ledger_currency_code],S.[tax_amount],S.[header_text],S.[is_reverse_posting],S.[ext_field],S.[remark],S.[created_by],S.[created_at],S.[updated_by],S.[updated_at],S.[deleted_by],S.[deleted_at],S.[is_deleted],S.[tenant_code],S.[company_code],S.[culture_code])
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[general_ledger_voucher_code]
INTO #hdr_delta (rn, oper_type, id, [general_ledger_voucher_code]);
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

UPDATE S SET S.[id]=T.[id]
FROM #hdr S
INNER JOIN [takt_accounting_financial_general_ledger_voucher_header] T
  ON T.[tenant_code]=S.[tenant_code] AND T.[company_code]=S.[company_code]
 AND LTRIM(RTRIM(T.[general_ledger_voucher_code]))=S.[general_ledger_voucher_code];

DECLARE @hdr_delete INT = 0;
SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
UPDATE TOP (@apply_chunk) T
SET
  T.[is_deleted] = 1,
  T.[deleted_by] = @sync_user_id,
  T.[deleted_at] = @now,
  T.[updated_by] = @sync_user_id,
  T.[updated_at] = @now
OUTPUT INSERTED.[id], INSERTED.[general_ledger_voucher_code]
INTO #hdr_soft ([id], [general_ledger_voucher_code])
FROM [takt_accounting_financial_general_ledger_voucher_header] T
WHERE T.[is_deleted] = 0
  AND EXISTS (SELECT 1 FROM #hdr S0 WHERE S0.[tenant_code]=T.[tenant_code] AND S0.[company_code]=T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #hdr S WHERE S.[id] = T.[id]);
  SET @dml_n = @@ROWCOUNT;
  SET @hdr_delete = @hdr_delete + @dml_n;
END

UPDATE I
SET I.[general_ledger_voucher_header_id] = U.[id]
FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_line] AS I
INNER JOIN (
  SELECT
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[tenant_code], N''))), 3), N''), @tenant_code) AS [tenant_code],
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4), N''), @company_code) AS [company_code],
    LTRIM(RTRIM(H.[general_ledger_voucher_code])) AS [general_ledger_voucher_code],
    MIN(H.[id]) AS [id]
  FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_header] AS H
  WHERE LTRIM(RTRIM(ISNULL(H.[general_ledger_voucher_code], N''))) <> N''
  GROUP BY
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[tenant_code], N''))), 3), N''), @tenant_code),
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4), N''), @company_code),
    LTRIM(RTRIM(H.[general_ledger_voucher_code]))
  HAVING COUNT(*) = 1
) AS U
  ON U.[tenant_code] = COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3), N''), @tenant_code)
 AND U.[company_code] = COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(I.[company_code], N''))), 4), N''), @company_code)
 AND U.[general_ledger_voucher_code] = LTRIM(RTRIM(I.[general_ledger_voucher_code]))
WHERE I.[general_ledger_voucher_header_id] IS NULL OR I.[general_ledger_voucher_header_id] <> U.[id];

INSERT INTO #item ([rn],[id],[general_ledger_voucher_header_id],[plant_code],[general_ledger_voucher_code],[line_number],[account_title_code],[clearing_date],[clearing_voucher_code],[assignment],[reference_code],[general_ledger_voucher_type],[debit_credit_indicator],[tax_code],[amount],[base_currency_code],[foreign_amount],[tax_amount],[line_text],[cost_center_code],[profit_center_code],[is_open_item],[is_reversal_clearing],[is_reversal],[is_voucher_archived],[general_ledger_amount],[general_ledger_currency_code],[is_reverse_posting],[is_obsolete],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
SELECT
  S.rn,
  @base_id + 1000000000 + S.rn,
  0,
  S.[plant_code],
  S.[general_ledger_voucher_code],
  S.[line_number],
  S.[account_title_code],
  S.[clearing_date],
  S.[clearing_voucher_code],
  S.[assignment],
  S.[reference_code],
  S.[general_ledger_voucher_type],
  S.[debit_credit_indicator],
  S.[tax_code],
  S.[amount],
  S.[base_currency_code],
  S.[foreign_amount],
  S.[tax_amount],
  S.[line_text],
  S.[cost_center_code],
  S.[profit_center_code],
  S.[is_open_item],
  S.[is_reversal_clearing],
  S.[is_reversal],
  S.[is_voucher_archived],
  S.[general_ledger_amount],
  S.[general_ledger_currency_code],
  S.[is_reverse_posting],
  S.[is_obsolete],
  S.[ext_field],
  S.[remark],
  S.[created_by],
  S.[created_at],
  S.[updated_by],
  S.[updated_at],
  S.[deleted_by],
  S.[deleted_at],
  S.[is_deleted],
  S.[tenant_code],
  S.[company_code],
  S.[culture_code]
FROM (
  SELECT
    N.*,
    ROW_NUMBER() OVER (ORDER BY N.[tenant_code], N.[company_code], N.[general_ledger_voucher_code], N.[line_number]) AS rn
  FROM (
    SELECT
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4), N''), NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[plant_code], N''))), 4), N''), @plant_code) AS [plant_code],
      LTRIM(RTRIM(ISNULL(NULLIF(ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[general_ledger_voucher_code], N''))), 40), N''), N''), N''), ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[general_ledger_voucher_code], N''))), 40), N''), N'')))) AS [general_ledger_voucher_code],
      ISNULL(TRY_CAST(R.[line_number] AS INT), 0) AS [line_number],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[account_title_code], N''))), 40), N''), N'') AS [account_title_code],
      TRY_CAST(R.[clearing_date] AS DATETIME) AS [clearing_date],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[clearing_voucher_code], N''))), 40), N'') AS [clearing_voucher_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[assignment], N''))), 40), N'') AS [assignment],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reference_code], N''))), 40), N'') AS [reference_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[general_ledger_voucher_type], N''))), 20), N''), N'') AS [general_ledger_voucher_type],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[debit_credit_indicator], N''))), 20), N''), N'') AS [debit_credit_indicator],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tax_code], N''))), 2), N'') AS [tax_code],
      ISNULL(ROUND(TRY_CAST(R.[amount] AS DECIMAL(18,2)), 2), 0) AS [amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[base_currency_code], N''))), 3), N''), N'CNY') AS [base_currency_code],
      ISNULL(ROUND(TRY_CAST(R.[foreign_amount] AS DECIMAL(18,2)), 2), 0) AS [foreign_amount],
      ISNULL(ROUND(TRY_CAST(R.[tax_amount] AS DECIMAL(18,2)), 2), 0) AS [tax_amount],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[line_text], N''))), 200), N'') AS [line_text],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[cost_center_code], N''))), 6), N'') AS [cost_center_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[profit_center_code], N''))), 4), N'') AS [profit_center_code],
      ISNULL(TRY_CAST(R.[is_open_item] AS INT), 0) AS [is_open_item],
      ISNULL(TRY_CAST(R.[is_reversal_clearing] AS INT), 0) AS [is_reversal_clearing],
      ISNULL(TRY_CAST(R.[is_reversal] AS INT), 0) AS [is_reversal],
      ISNULL(TRY_CAST(R.[is_voucher_archived] AS INT), 0) AS [is_voucher_archived],
      ISNULL(ROUND(TRY_CAST(R.[general_ledger_amount] AS DECIMAL(18,2)), 2), 0) AS [general_ledger_amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[general_ledger_currency_code], N''))), 3), N''), N'CNY') AS [general_ledger_currency_code],
      ISNULL(TRY_CAST(R.[is_reverse_posting] AS INT), 0) AS [is_reverse_posting],
      ISNULL(TRY_CAST(R.[is_obsolete] AS INT), 0) AS [is_obsolete],
      ISNULL(R.[ext_field], N'{}') AS [ext_field],
      ISNULL(LEFT(R.[remark], 500), N'') AS [remark],
      COALESCE(TRY_CAST(R.[created_by] AS BIGINT), 0) AS [created_by],
      ISNULL(TRY_CAST(R.[created_at] AS DATETIME), @now) AS [created_at],
      TRY_CAST(R.[updated_by] AS BIGINT) AS [updated_by],
      TRY_CAST(R.[updated_at] AS DATETIME) AS [updated_at],
      TRY_CAST(R.[deleted_by] AS BIGINT) AS [deleted_by],
      TRY_CAST(R.[deleted_at] AS DATETIME) AS [deleted_at],
      CASE WHEN ISNULL(R.[is_deleted], 0) = 0 THEN 0 ELSE 1 END AS [is_deleted],
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[tenant_code], N''))), 3), N''), @tenant_code) AS [tenant_code],
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[company_code], N''))), 4), N''), @company_code) AS [company_code],
      COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(SH.[culture_code], N''))), N''), @culture_code) AS [culture_code],
      ROW_NUMBER() OVER (
        PARTITION BY
          COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[tenant_code], N''))), 3), N''), @tenant_code),
          COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[company_code], N''))), 4), N''), @company_code),
          LTRIM(RTRIM(ISNULL(NULLIF(SH.[general_ledger_voucher_code], N''), ISNULL(R.[general_ledger_voucher_code], N'')))),
          ISNULL(TRY_CAST(R.[line_number] AS INT), 0)
        ORDER BY R.[id]
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_line] R
    INNER JOIN [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_header] SH
      ON SH.[id] = R.[general_ledger_voucher_header_id]
    WHERE LTRIM(RTRIM(ISNULL(ISNULL(NULLIF(SH.[general_ledger_voucher_code], N''), R.[general_ledger_voucher_code]), N''))) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[tenant_code], N''))), 3), N''), @tenant_code) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[company_code], N''))), 4), N''), @company_code) <> N''
      AND COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(SH.[culture_code], N''))), N''), @culture_code) <> N''
  ) N
  WHERE N.dup_rn = 1
) S
WHERE @batch_size = 0 OR S.rn <= @batch_size;

UPDATE I
SET I.[general_ledger_voucher_header_id] = H.[id],
    I.[id] = COALESCE(T.[id], I.[id])
FROM #item I
INNER JOIN #hdr H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND H.[general_ledger_voucher_code] = I.[general_ledger_voucher_code]
LEFT JOIN [takt_accounting_financial_general_ledger_voucher_line] T
  ON T.[tenant_code]=I.[tenant_code]
 AND T.[company_code]=I.[company_code]
 AND T.[general_ledger_voucher_header_id] = H.[id]
 AND T.[line_number] = I.[line_number];

DECLARE @item_source INT = (SELECT COUNT(*) FROM #item WHERE [general_ledger_voucher_header_id] <> 0);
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

DELETE FROM #item WHERE [general_ledger_voucher_header_id] = 0;

DECLARE @item_before INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_line] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) I
  SET I.[general_ledger_voucher_header_id] = H.[id], I.[updated_by] = @sync_user_id, I.[updated_at] = @now
  FROM [takt_accounting_financial_general_ledger_voucher_line] AS I
  INNER JOIN [takt_accounting_financial_general_ledger_voucher_header] AS H
    ON H.[tenant_code] = I.[tenant_code]
   AND H.[company_code] = I.[company_code]
   AND LTRIM(RTRIM(H.[general_ledger_voucher_code])) = LTRIM(RTRIM(I.[general_ledger_voucher_code]))
   AND H.[is_deleted] = 0
  WHERE I.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = I.[tenant_code] AND S.[company_code] = I.[company_code])
    AND (I.[general_ledger_voucher_header_id] IS NULL OR I.[general_ledger_voucher_header_id] <> H.[id]);
  SET @dml_n = @@ROWCOUNT;
END

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #item), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_accounting_financial_general_ledger_voucher_line] AS T
USING (SELECT * FROM #item WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code]=S.[tenant_code]
 AND T.[company_code]=S.[company_code]
 AND T.[general_ledger_voucher_header_id] = S.[general_ledger_voucher_header_id]
 AND T.[line_number] = S.[line_number]
WHEN MATCHED AND (
  ISNULL(T.[general_ledger_voucher_code], N'') <> ISNULL(S.[general_ledger_voucher_code], N'')
  OR ISNULL(T.[account_title_code], N'') <> ISNULL(S.[account_title_code], N'')
  OR ISNULL(T.[clearing_date], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[clearing_date], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[clearing_voucher_code], N'') <> ISNULL(S.[clearing_voucher_code], N'')
  OR ISNULL(T.[assignment], N'') <> ISNULL(S.[assignment], N'')
  OR ISNULL(T.[reference_code], N'') <> ISNULL(S.[reference_code], N'')
  OR ISNULL(T.[general_ledger_voucher_type], N'') <> ISNULL(S.[general_ledger_voucher_type], N'')
  OR ISNULL(T.[debit_credit_indicator], N'') <> ISNULL(S.[debit_credit_indicator], N'')
  OR ISNULL(T.[tax_code], N'') <> ISNULL(S.[tax_code], N'')
  OR ISNULL(T.[amount], 0) <> ISNULL(S.[amount], 0)
  OR ISNULL(T.[base_currency_code], N'') <> ISNULL(S.[base_currency_code], N'')
  OR ISNULL(T.[foreign_amount], 0) <> ISNULL(S.[foreign_amount], 0)
  OR ISNULL(T.[tax_amount], 0) <> ISNULL(S.[tax_amount], 0)
  OR ISNULL(T.[line_text], N'') <> ISNULL(S.[line_text], N'')
  OR ISNULL(T.[cost_center_code], N'') <> ISNULL(S.[cost_center_code], N'')
  OR ISNULL(T.[profit_center_code], N'') <> ISNULL(S.[profit_center_code], N'')
  OR ISNULL(T.[is_open_item], 0) <> ISNULL(S.[is_open_item], 0)
  OR ISNULL(T.[is_reversal_clearing], 0) <> ISNULL(S.[is_reversal_clearing], 0)
  OR ISNULL(T.[is_reversal], 0) <> ISNULL(S.[is_reversal], 0)
  OR ISNULL(T.[is_voucher_archived], 0) <> ISNULL(S.[is_voucher_archived], 0)
  OR ISNULL(T.[general_ledger_amount], 0) <> ISNULL(S.[general_ledger_amount], 0)
  OR ISNULL(T.[general_ledger_currency_code], N'') <> ISNULL(S.[general_ledger_currency_code], N'')
  OR ISNULL(T.[is_reverse_posting], 0) <> ISNULL(S.[is_reverse_posting], 0)
  OR ISNULL(T.[is_obsolete], 0) <> ISNULL(S.[is_obsolete], 0)
  OR ISNULL(T.[ext_field], N'') <> ISNULL(S.[ext_field], N'')
  OR ISNULL(T.[remark], N'') <> ISNULL(S.[remark], N'')
  OR ISNULL(T.[created_by], 0) <> ISNULL(S.[created_by], 0)
  OR ISNULL(T.[created_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[created_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[updated_by], 0) <> ISNULL(S.[updated_by], 0)
  OR ISNULL(T.[updated_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[updated_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[deleted_by], 0) <> ISNULL(S.[deleted_by], 0)
  OR ISNULL(T.[deleted_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[deleted_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[is_deleted], 0) <> ISNULL(S.[is_deleted], 0)
) THEN UPDATE SET
  T.[general_ledger_voucher_code]=S.[general_ledger_voucher_code],
  T.[account_title_code]=S.[account_title_code],
  T.[clearing_date]=S.[clearing_date],
  T.[clearing_voucher_code]=S.[clearing_voucher_code],
  T.[assignment]=S.[assignment],
  T.[reference_code]=S.[reference_code],
  T.[general_ledger_voucher_type]=S.[general_ledger_voucher_type],
  T.[debit_credit_indicator]=S.[debit_credit_indicator],
  T.[tax_code]=S.[tax_code],
  T.[amount]=S.[amount],
  T.[base_currency_code]=S.[base_currency_code],
  T.[foreign_amount]=S.[foreign_amount],
  T.[tax_amount]=S.[tax_amount],
  T.[line_text]=S.[line_text],
  T.[cost_center_code]=S.[cost_center_code],
  T.[profit_center_code]=S.[profit_center_code],
  T.[is_open_item]=S.[is_open_item],
  T.[is_reversal_clearing]=S.[is_reversal_clearing],
  T.[is_reversal]=S.[is_reversal],
  T.[is_voucher_archived]=S.[is_voucher_archived],
  T.[general_ledger_amount]=S.[general_ledger_amount],
  T.[general_ledger_currency_code]=S.[general_ledger_currency_code],
  T.[is_reverse_posting]=S.[is_reverse_posting],
  T.[is_obsolete]=S.[is_obsolete],
  T.[ext_field]=S.[ext_field],
  T.[remark]=S.[remark],
  T.[created_by]=S.[created_by],
  T.[created_at]=S.[created_at],
  T.[updated_by]=S.[updated_by],
  T.[updated_at]=S.[updated_at],
  T.[deleted_by]=S.[deleted_by],
  T.[deleted_at]=S.[deleted_at],
  T.[is_deleted]=S.[is_deleted]
WHEN NOT MATCHED THEN
  INSERT ([id],[general_ledger_voucher_header_id],[plant_code],[general_ledger_voucher_code],[line_number],[account_title_code],[clearing_date],[clearing_voucher_code],[assignment],[reference_code],[general_ledger_voucher_type],[debit_credit_indicator],[tax_code],[amount],[base_currency_code],[foreign_amount],[tax_amount],[line_text],[cost_center_code],[profit_center_code],[is_open_item],[is_reversal_clearing],[is_reversal],[is_voucher_archived],[general_ledger_amount],[general_ledger_currency_code],[is_reverse_posting],[is_obsolete],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
  VALUES (S.[id],S.[general_ledger_voucher_header_id],S.[plant_code],S.[general_ledger_voucher_code],S.[line_number],S.[account_title_code],S.[clearing_date],S.[clearing_voucher_code],S.[assignment],S.[reference_code],S.[general_ledger_voucher_type],S.[debit_credit_indicator],S.[tax_code],S.[amount],S.[base_currency_code],S.[foreign_amount],S.[tax_amount],S.[line_text],S.[cost_center_code],S.[profit_center_code],S.[is_open_item],S.[is_reversal_clearing],S.[is_reversal],S.[is_voucher_archived],S.[general_ledger_amount],S.[general_ledger_currency_code],S.[is_reverse_posting],S.[is_obsolete],S.[ext_field],S.[remark],S.[created_by],S.[created_at],S.[updated_by],S.[updated_at],S.[deleted_by],S.[deleted_at],S.[is_deleted],S.[tenant_code],S.[company_code],S.[culture_code])
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[general_ledger_voucher_code], INSERTED.[line_number]
INTO #item_delta (rn, oper_type, id, [general_ledger_voucher_code], [line_number]);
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
INNER JOIN [takt_accounting_financial_general_ledger_voucher_line] T
  ON T.[tenant_code]=I.[tenant_code]
 AND T.[company_code]=I.[company_code]
 AND T.[general_ledger_voucher_header_id] = I.[general_ledger_voucher_header_id]
 AND T.[line_number] = I.[line_number];

DECLARE @item_delete INT = 0;
SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
UPDATE TOP (@apply_chunk) T
SET
  T.[is_deleted] = 1,
  T.[deleted_by] = @sync_user_id,
  T.[deleted_at] = @now,
  T.[updated_by] = @sync_user_id,
  T.[updated_at] = @now
OUTPUT INSERTED.[id], INSERTED.[general_ledger_voucher_code], INSERTED.[line_number]
INTO #item_soft ([id], [general_ledger_voucher_code], [line_number])
FROM [takt_accounting_financial_general_ledger_voucher_line] T
WHERE T.[is_deleted] = 0
  AND EXISTS (SELECT 1 FROM #item S0 WHERE S0.[tenant_code]=T.[tenant_code] AND S0.[company_code]=T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #item S WHERE S.[id] = T.[id]);
  SET @dml_n = @@ROWCOUNT;
  SET @item_delete = @item_delete + @dml_n;
END

DECLARE @hdr_source_active INT = (SELECT COUNT(*) FROM #hdr WHERE [is_deleted]=0);
DECLARE @item_source_active INT = (SELECT COUNT(*) FROM #item WHERE [is_deleted]=0);
DECLARE @hdr_after INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_header] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @item_after INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_line] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
IF @hdr_after <> @hdr_source_active
BEGIN
  DECLARE @hdr_cnt NVARCHAR(200) = CONCAT(N'主表有效行数不一致: source=', @hdr_source_active, N', active=', @hdr_after);
  THROW 50002, @hdr_cnt, 1;
END;
IF @item_after <> @item_source_active
BEGIN
  DECLARE @item_cnt NVARCHAR(200) = CONCAT(N'明细有效行数不一致: source=', @item_source_active, N', active=', @item_after);
  THROW 50002, @item_cnt, 1;
END;

DECLARE @hdr_ins INT = (SELECT COUNT(*) FROM #hdr_delta WHERE oper_type = N'INSERT');
DECLARE @hdr_upd INT = (SELECT COUNT(*) FROM #hdr_delta WHERE oper_type = N'UPDATE');
DECLARE @hdr_unchanged INT = @hdr_source - @hdr_ins - @hdr_upd;
DECLARE @item_ins INT = (SELECT COUNT(*) FROM #item_delta WHERE oper_type = N'INSERT');
DECLARE @item_upd INT = (SELECT COUNT(*) FROM #item_delta WHERE oper_type = N'UPDATE');
DECLARE @item_unchanged INT = @item_source - @item_ins - @item_upd;

DECLARE @hdr_soft_keys NVARCHAR(MAX) = N'';
SELECT @hdr_soft_keys = STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)), N'|', ISNULL([general_ledger_voucher_code], N'')) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #hdr_soft ORDER BY [id]) SoftSample;
SET @hdr_soft_keys = ISNULL(@hdr_soft_keys, N'');
IF @hdr_delete > 100
  SET @hdr_soft_keys = CONCAT(@hdr_soft_keys, N'; ...(+', CAST(@hdr_delete - 100 AS NVARCHAR(20)), N')');

DECLARE @item_soft_keys NVARCHAR(MAX) = N'';
SELECT @item_soft_keys = STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)), N'|', ISNULL([general_ledger_voucher_code], N''), N'/', CAST([line_number] AS NVARCHAR(20))) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #item_soft ORDER BY [id]) SoftSample;
SET @item_soft_keys = ISNULL(@item_soft_keys, N'');
IF @item_delete > 100
  SET @item_soft_keys = CONCAT(@item_soft_keys, N'; ...(+', CAST(@item_delete - 100 AS NVARCHAR(20)), N')');

DECLARE @hdr_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_header]);
DECLARE @item_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_general_ledger_voucher_line]);
DECLARE @hdr_physical INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_header] T
  WHERE EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @item_physical INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_line] T
  WHERE EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @hdr_soft_total INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_header] T
  WHERE T.[is_deleted] = 1
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @item_soft_total INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_general_ledger_voucher_line] T
  WHERE T.[is_deleted] = 1
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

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
