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

-- 源表 / 目标表：同名 + 列与 会计凭证 主子表一致
-- {{SourceDatabase}}.dbo.takt_accounting_financial_accounting_voucher_header / takt_accounting_financial_accounting_voucher_line → 当前租户库同名表
-- 主表唯一键：Tenant+Company+accounting_voucher_code
-- 明细唯一键：accounting_voucher_header_id+line_number
-- 源明细 FK：先按 accounting_voucher_code 回填 accounting_voucher_header_id，再 SH.id=R.accounting_voucher_header_id 装入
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
  [accounting_voucher_code] NVARCHAR(40),
  [accounting_voucher_type] NVARCHAR(20),
  [controlling_area_code] NVARCHAR(4),
  [document_date] DATETIME,
  [posting_date] DATETIME,
  [period_code] NVARCHAR(7),
  [voucher_currency_code] NVARCHAR(3),
  [exchange_rate] DECIMAL(18,6),
  [exchange_rate_type] NVARCHAR(1),
  [reference_code] NVARCHAR(40),
  [header_text] NVARCHAR(200),
  [base_currency_code] NVARCHAR(3),
  [is_calculate_tax] INT,
  [is_tax_detail_changed] INT,
  [is_reversal] INT,
  [reversal_reason] NVARCHAR(2),
  [reversal_indicator] NVARCHAR(40),
  [reversal_about] NVARCHAR(40),
  [reference_transaction] NVARCHAR(40),
  [field_reference_key] NVARCHAR(40),
  [transaction_code] NVARCHAR(40),
  [posted_by] NVARCHAR(40),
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
  [accounting_voucher_header_id] BIGINT,
  [plant_code] NVARCHAR(4),
  [accounting_voucher_code] NVARCHAR(40),
  [line_number] INT,
  [clearing_date] DATETIME,
  [clearing_entry_date] DATETIME,
  [clearing_voucher_code] NVARCHAR(40),
  [debit_credit_indicator] NVARCHAR(20),
  [cost_center_code] NVARCHAR(6),
  [profit_center_code] NVARCHAR(4),
  [account_type] NVARCHAR(1),
  [account_title_code] NVARCHAR(40),
  [account_title_name] NVARCHAR(200),
  [general_ledger_amount] DECIMAL(18,2),
  [general_ledger_currency_code] NVARCHAR(3),
  [voucher_amount] DECIMAL(18,2),
  [amount] DECIMAL(18,2),
  [is_bs] INT,
  [is_pl] INT,
  [material_code] NVARCHAR(20),
  [quantity] DECIMAL(18,3),
  [base_unit] NVARCHAR(3),
  [customer_code] NVARCHAR(10),
  [supplier_code] NVARCHAR(10),
  [payment_terms] NVARCHAR(40),
  [payment_method] NVARCHAR(40),
  [line_text] NVARCHAR(200),
  [invoice_reference_code] NVARCHAR(40),
  [tax_code] NVARCHAR(2),
  [net_amount] DECIMAL(18,2),
  [tax_amount] DECIMAL(18,2),
  [cost_element_code] NVARCHAR(4),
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
  [accounting_voucher_code] NVARCHAR(40)
);
CREATE TABLE #item_delta (
  rn INT, oper_type NVARCHAR(10), id BIGINT,
  [accounting_voucher_code] NVARCHAR(40), [line_number] INT
);
CREATE TABLE #hdr_soft (
  [id] BIGINT,
  [accounting_voucher_code] NVARCHAR(40)
);
CREATE TABLE #item_soft (
  [id] BIGINT,
  [accounting_voucher_code] NVARCHAR(40),
  [line_number] INT
);

INSERT INTO #hdr ([rn],[id],[plant_code],[accounting_voucher_code],[accounting_voucher_type],[controlling_area_code],[document_date],[posting_date],[period_code],[voucher_currency_code],[exchange_rate],[exchange_rate_type],[reference_code],[header_text],[base_currency_code],[is_calculate_tax],[is_tax_detail_changed],[is_reversal],[reversal_reason],[reversal_indicator],[reversal_about],[reference_transaction],[field_reference_key],[transaction_code],[posted_by],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
SELECT
  S.rn,
  @base_id + S.rn,
  S.[plant_code],
  S.[accounting_voucher_code],
  S.[accounting_voucher_type],
  S.[controlling_area_code],
  S.[document_date],
  S.[posting_date],
  S.[period_code],
  S.[voucher_currency_code],
  S.[exchange_rate],
  S.[exchange_rate_type],
  S.[reference_code],
  S.[header_text],
  S.[base_currency_code],
  S.[is_calculate_tax],
  S.[is_tax_detail_changed],
  S.[is_reversal],
  S.[reversal_reason],
  S.[reversal_indicator],
  S.[reversal_about],
  S.[reference_transaction],
  S.[field_reference_key],
  S.[transaction_code],
  S.[posted_by],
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
    ROW_NUMBER() OVER (ORDER BY N.[tenant_code], N.[company_code], N.[accounting_voucher_code]) AS rn
  FROM (
    SELECT
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4), N''), @plant_code) AS [plant_code],
      LTRIM(RTRIM(ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[accounting_voucher_code], N''))), 40), N''), N''))) AS [accounting_voucher_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[accounting_voucher_type], N''))), 20), N''), N'') AS [accounting_voucher_type],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[controlling_area_code], N''))), 4), N'') AS [controlling_area_code],
      ISNULL(TRY_CAST(R.[document_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [document_date],
      ISNULL(TRY_CAST(R.[posting_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [posting_date],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[period_code], N''))), 7), N''), N'') AS [period_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[voucher_currency_code], N''))), 3), N''), N'CNY') AS [voucher_currency_code],
      ISNULL(ROUND(TRY_CAST(R.[exchange_rate] AS DECIMAL(18,6)), 6), 1) AS [exchange_rate],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[exchange_rate_type], N''))), 1), N''), N'M') AS [exchange_rate_type],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reference_code], N''))), 40), N'') AS [reference_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[header_text], N''))), 200), N'') AS [header_text],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[base_currency_code], N''))), 3), N''), N'CNY') AS [base_currency_code],
      ISNULL(TRY_CAST(R.[is_calculate_tax] AS INT), 0) AS [is_calculate_tax],
      ISNULL(TRY_CAST(R.[is_tax_detail_changed] AS INT), 0) AS [is_tax_detail_changed],
      ISNULL(TRY_CAST(R.[is_reversal] AS INT), 0) AS [is_reversal],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reversal_reason], N''))), 2), N'') AS [reversal_reason],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reversal_indicator], N''))), 40), N'') AS [reversal_indicator],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reversal_about], N''))), 40), N'') AS [reversal_about],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reference_transaction], N''))), 40), N'') AS [reference_transaction],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[field_reference_key], N''))), 40), N'') AS [field_reference_key],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[transaction_code], N''))), 40), N'') AS [transaction_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[posted_by], N''))), 40), N'') AS [posted_by],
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
          LTRIM(RTRIM(R.[accounting_voucher_code]))
        ORDER BY R.[id]
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_header] R
    WHERE LTRIM(RTRIM(ISNULL(R.[accounting_voucher_code], N''))) <> N''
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
      LTRIM(RTRIM(R.[accounting_voucher_code])) AS [accounting_voucher_code]
    FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_header] R
    WHERE LTRIM(RTRIM(ISNULL(R.[accounting_voucher_code], N''))) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code) <> N''
      AND COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(R.[culture_code], N''))), N''), @culture_code) <> N''
    GROUP BY
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''), @tenant_code),
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4), N''), @company_code),
      LTRIM(RTRIM(R.[accounting_voucher_code]))
  ) K
);
IF @hdr_source <> @hdr_sap_keys
BEGIN
  DECLARE @hdr_src_msg NVARCHAR(200) = CONCAT(N'主表业务键装入不一致: keys=', @hdr_sap_keys, N', loaded=', @hdr_source);
  THROW 50003, @hdr_src_msg, 1;
END;

DECLARE @hdr_before INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_header] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #hdr), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_accounting_financial_accounting_voucher_header] AS T
USING (SELECT * FROM #hdr WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code]=S.[tenant_code] AND T.[company_code]=S.[company_code]
 AND LTRIM(RTRIM(T.[accounting_voucher_code]))=S.[accounting_voucher_code]
WHEN MATCHED AND (
  ISNULL(T.[accounting_voucher_type], N'') <> ISNULL(S.[accounting_voucher_type], N'')
  OR ISNULL(T.[controlling_area_code], N'') <> ISNULL(S.[controlling_area_code], N'')
  OR ISNULL(T.[document_date], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[document_date], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[posting_date], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[posting_date], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[period_code], N'') <> ISNULL(S.[period_code], N'')
  OR ISNULL(T.[voucher_currency_code], N'') <> ISNULL(S.[voucher_currency_code], N'')
  OR ISNULL(T.[exchange_rate], 0) <> ISNULL(S.[exchange_rate], 0)
  OR ISNULL(T.[exchange_rate_type], N'') <> ISNULL(S.[exchange_rate_type], N'')
  OR ISNULL(T.[reference_code], N'') <> ISNULL(S.[reference_code], N'')
  OR ISNULL(T.[header_text], N'') <> ISNULL(S.[header_text], N'')
  OR ISNULL(T.[base_currency_code], N'') <> ISNULL(S.[base_currency_code], N'')
  OR ISNULL(T.[is_calculate_tax], 0) <> ISNULL(S.[is_calculate_tax], 0)
  OR ISNULL(T.[is_tax_detail_changed], 0) <> ISNULL(S.[is_tax_detail_changed], 0)
  OR ISNULL(T.[is_reversal], 0) <> ISNULL(S.[is_reversal], 0)
  OR ISNULL(T.[reversal_reason], N'') <> ISNULL(S.[reversal_reason], N'')
  OR ISNULL(T.[reversal_indicator], N'') <> ISNULL(S.[reversal_indicator], N'')
  OR ISNULL(T.[reversal_about], N'') <> ISNULL(S.[reversal_about], N'')
  OR ISNULL(T.[reference_transaction], N'') <> ISNULL(S.[reference_transaction], N'')
  OR ISNULL(T.[field_reference_key], N'') <> ISNULL(S.[field_reference_key], N'')
  OR ISNULL(T.[transaction_code], N'') <> ISNULL(S.[transaction_code], N'')
  OR ISNULL(T.[posted_by], N'') <> ISNULL(S.[posted_by], N'')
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
  T.[accounting_voucher_type]=S.[accounting_voucher_type],
  T.[controlling_area_code]=S.[controlling_area_code],
  T.[document_date]=S.[document_date],
  T.[posting_date]=S.[posting_date],
  T.[period_code]=S.[period_code],
  T.[voucher_currency_code]=S.[voucher_currency_code],
  T.[exchange_rate]=S.[exchange_rate],
  T.[exchange_rate_type]=S.[exchange_rate_type],
  T.[reference_code]=S.[reference_code],
  T.[header_text]=S.[header_text],
  T.[base_currency_code]=S.[base_currency_code],
  T.[is_calculate_tax]=S.[is_calculate_tax],
  T.[is_tax_detail_changed]=S.[is_tax_detail_changed],
  T.[is_reversal]=S.[is_reversal],
  T.[reversal_reason]=S.[reversal_reason],
  T.[reversal_indicator]=S.[reversal_indicator],
  T.[reversal_about]=S.[reversal_about],
  T.[reference_transaction]=S.[reference_transaction],
  T.[field_reference_key]=S.[field_reference_key],
  T.[transaction_code]=S.[transaction_code],
  T.[posted_by]=S.[posted_by],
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
  INSERT ([id],[plant_code],[accounting_voucher_code],[accounting_voucher_type],[controlling_area_code],[document_date],[posting_date],[period_code],[voucher_currency_code],[exchange_rate],[exchange_rate_type],[reference_code],[header_text],[base_currency_code],[is_calculate_tax],[is_tax_detail_changed],[is_reversal],[reversal_reason],[reversal_indicator],[reversal_about],[reference_transaction],[field_reference_key],[transaction_code],[posted_by],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
  VALUES (S.[id],S.[plant_code],S.[accounting_voucher_code],S.[accounting_voucher_type],S.[controlling_area_code],S.[document_date],S.[posting_date],S.[period_code],S.[voucher_currency_code],S.[exchange_rate],S.[exchange_rate_type],S.[reference_code],S.[header_text],S.[base_currency_code],S.[is_calculate_tax],S.[is_tax_detail_changed],S.[is_reversal],S.[reversal_reason],S.[reversal_indicator],S.[reversal_about],S.[reference_transaction],S.[field_reference_key],S.[transaction_code],S.[posted_by],S.[ext_field],S.[remark],S.[created_by],S.[created_at],S.[updated_by],S.[updated_at],S.[deleted_by],S.[deleted_at],S.[is_deleted],S.[tenant_code],S.[company_code],S.[culture_code])
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[accounting_voucher_code]
INTO #hdr_delta (rn, oper_type, id, [accounting_voucher_code]);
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
INNER JOIN [takt_accounting_financial_accounting_voucher_header] T
  ON T.[tenant_code]=S.[tenant_code] AND T.[company_code]=S.[company_code]
 AND LTRIM(RTRIM(T.[accounting_voucher_code]))=S.[accounting_voucher_code];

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
OUTPUT INSERTED.[id], INSERTED.[accounting_voucher_code]
INTO #hdr_soft ([id], [accounting_voucher_code])
FROM [takt_accounting_financial_accounting_voucher_header] T
WHERE T.[is_deleted] = 0
  AND EXISTS (SELECT 1 FROM #hdr S0 WHERE S0.[tenant_code]=T.[tenant_code] AND S0.[company_code]=T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #hdr S WHERE S.[id] = T.[id]);
  SET @dml_n = @@ROWCOUNT;
  SET @hdr_delete = @hdr_delete + @dml_n;
END

UPDATE I
SET I.[accounting_voucher_header_id] = U.[id]
FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_line] AS I
INNER JOIN (
  SELECT
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[tenant_code], N''))), 3), N''), @tenant_code) AS [tenant_code],
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4), N''), @company_code) AS [company_code],
    LTRIM(RTRIM(H.[accounting_voucher_code])) AS [accounting_voucher_code],
    MIN(H.[id]) AS [id]
  FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_header] AS H
  WHERE LTRIM(RTRIM(ISNULL(H.[accounting_voucher_code], N''))) <> N''
  GROUP BY
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[tenant_code], N''))), 3), N''), @tenant_code),
    COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4), N''), @company_code),
    LTRIM(RTRIM(H.[accounting_voucher_code]))
  HAVING COUNT(*) = 1
) AS U
  ON U.[tenant_code] = COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3), N''), @tenant_code)
 AND U.[company_code] = COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(I.[company_code], N''))), 4), N''), @company_code)
 AND U.[accounting_voucher_code] = LTRIM(RTRIM(I.[accounting_voucher_code]))
WHERE I.[accounting_voucher_header_id] IS NULL OR I.[accounting_voucher_header_id] <> U.[id];

INSERT INTO #item ([rn],[id],[accounting_voucher_header_id],[plant_code],[accounting_voucher_code],[line_number],[clearing_date],[clearing_entry_date],[clearing_voucher_code],[debit_credit_indicator],[cost_center_code],[profit_center_code],[account_type],[account_title_code],[account_title_name],[general_ledger_amount],[general_ledger_currency_code],[voucher_amount],[amount],[is_bs],[is_pl],[material_code],[quantity],[base_unit],[customer_code],[supplier_code],[payment_terms],[payment_method],[line_text],[invoice_reference_code],[tax_code],[net_amount],[tax_amount],[cost_element_code],[is_obsolete],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
SELECT
  S.rn,
  @base_id + 1000000000 + S.rn,
  0,
  S.[plant_code],
  S.[accounting_voucher_code],
  S.[line_number],
  S.[clearing_date],
  S.[clearing_entry_date],
  S.[clearing_voucher_code],
  S.[debit_credit_indicator],
  S.[cost_center_code],
  S.[profit_center_code],
  S.[account_type],
  S.[account_title_code],
  S.[account_title_name],
  S.[general_ledger_amount],
  S.[general_ledger_currency_code],
  S.[voucher_amount],
  S.[amount],
  S.[is_bs],
  S.[is_pl],
  S.[material_code],
  S.[quantity],
  S.[base_unit],
  S.[customer_code],
  S.[supplier_code],
  S.[payment_terms],
  S.[payment_method],
  S.[line_text],
  S.[invoice_reference_code],
  S.[tax_code],
  S.[net_amount],
  S.[tax_amount],
  S.[cost_element_code],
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
    ROW_NUMBER() OVER (ORDER BY N.[tenant_code], N.[company_code], N.[accounting_voucher_code], N.[line_number]) AS rn
  FROM (
    SELECT
      COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4), N''), NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[plant_code], N''))), 4), N''), @plant_code) AS [plant_code],
      LTRIM(RTRIM(ISNULL(NULLIF(ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[accounting_voucher_code], N''))), 40), N''), N''), N''), ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[accounting_voucher_code], N''))), 40), N''), N'')))) AS [accounting_voucher_code],
      ISNULL(TRY_CAST(R.[line_number] AS INT), 0) AS [line_number],
      TRY_CAST(R.[clearing_date] AS DATETIME) AS [clearing_date],
      TRY_CAST(R.[clearing_entry_date] AS DATETIME) AS [clearing_entry_date],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[clearing_voucher_code], N''))), 40), N'') AS [clearing_voucher_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[debit_credit_indicator], N''))), 20), N''), N'') AS [debit_credit_indicator],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[cost_center_code], N''))), 6), N'') AS [cost_center_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[profit_center_code], N''))), 4), N'') AS [profit_center_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[account_type], N''))), 1), N''), N'') AS [account_type],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[account_title_code], N''))), 40), N''), N'') AS [account_title_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[account_title_name], N''))), 200), N'') AS [account_title_name],
      ISNULL(ROUND(TRY_CAST(R.[general_ledger_amount] AS DECIMAL(18,2)), 2), 0) AS [general_ledger_amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[general_ledger_currency_code], N''))), 3), N''), N'CNY') AS [general_ledger_currency_code],
      ISNULL(ROUND(TRY_CAST(R.[voucher_amount] AS DECIMAL(18,2)), 2), 0) AS [voucher_amount],
      ISNULL(ROUND(TRY_CAST(R.[amount] AS DECIMAL(18,2)), 2), 0) AS [amount],
      ISNULL(TRY_CAST(R.[is_bs] AS INT), 0) AS [is_bs],
      ISNULL(TRY_CAST(R.[is_pl] AS INT), 0) AS [is_pl],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[material_code], N''))), 20), N'') AS [material_code],
      ISNULL(ROUND(TRY_CAST(R.[quantity] AS DECIMAL(18,3)), 3), 0) AS [quantity],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[base_unit], N''))), 3), N'') AS [base_unit],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[customer_code], N''))), 10), N'') AS [customer_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[supplier_code], N''))), 10), N'') AS [supplier_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[payment_terms], N''))), 40), N'') AS [payment_terms],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[payment_method], N''))), 40), N'') AS [payment_method],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[line_text], N''))), 200), N'') AS [line_text],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[invoice_reference_code], N''))), 40), N'') AS [invoice_reference_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tax_code], N''))), 2), N'') AS [tax_code],
      ISNULL(ROUND(TRY_CAST(R.[net_amount] AS DECIMAL(18,2)), 2), 0) AS [net_amount],
      ISNULL(ROUND(TRY_CAST(R.[tax_amount] AS DECIMAL(18,2)), 2), 0) AS [tax_amount],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[cost_element_code], N''))), 4), N'') AS [cost_element_code],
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
          LTRIM(RTRIM(ISNULL(NULLIF(SH.[accounting_voucher_code], N''), ISNULL(R.[accounting_voucher_code], N'')))),
          ISNULL(TRY_CAST(R.[line_number] AS INT), 0)
        ORDER BY R.[id]
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_line] R
    INNER JOIN [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_header] SH
      ON SH.[id] = R.[accounting_voucher_header_id]
    WHERE LTRIM(RTRIM(ISNULL(ISNULL(NULLIF(SH.[accounting_voucher_code], N''), R.[accounting_voucher_code]), N''))) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[tenant_code], N''))), 3), N''), @tenant_code) <> N''
      AND COALESCE(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(SH.[company_code], N''))), 4), N''), @company_code) <> N''
      AND COALESCE(NULLIF(LTRIM(RTRIM(ISNULL(SH.[culture_code], N''))), N''), @culture_code) <> N''
  ) N
  WHERE N.dup_rn = 1
) S
WHERE @batch_size = 0 OR S.rn <= @batch_size;

UPDATE I
SET I.[accounting_voucher_header_id] = H.[id],
    I.[id] = COALESCE(T.[id], I.[id])
FROM #item I
INNER JOIN #hdr H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND H.[accounting_voucher_code] = I.[accounting_voucher_code]
LEFT JOIN [takt_accounting_financial_accounting_voucher_line] T
  ON T.[tenant_code]=I.[tenant_code]
 AND T.[company_code]=I.[company_code]
 AND T.[accounting_voucher_header_id] = H.[id]
 AND T.[line_number] = I.[line_number];

DECLARE @item_source INT = (SELECT COUNT(*) FROM #item WHERE [accounting_voucher_header_id] <> 0);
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

DELETE FROM #item WHERE [accounting_voucher_header_id] = 0;

DECLARE @item_before INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_line] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) I
  SET I.[accounting_voucher_header_id] = H.[id], I.[updated_by] = @sync_user_id, I.[updated_at] = @now
  FROM [takt_accounting_financial_accounting_voucher_line] AS I
  INNER JOIN [takt_accounting_financial_accounting_voucher_header] AS H
    ON H.[tenant_code] = I.[tenant_code]
   AND H.[company_code] = I.[company_code]
   AND LTRIM(RTRIM(H.[accounting_voucher_code])) = LTRIM(RTRIM(I.[accounting_voucher_code]))
   AND H.[is_deleted] = 0
  WHERE I.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = I.[tenant_code] AND S.[company_code] = I.[company_code])
    AND (I.[accounting_voucher_header_id] IS NULL OR I.[accounting_voucher_header_id] <> H.[id]);
  SET @dml_n = @@ROWCOUNT;
END

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #item), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_accounting_financial_accounting_voucher_line] AS T
USING (SELECT * FROM #item WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code]=S.[tenant_code]
 AND T.[company_code]=S.[company_code]
 AND T.[accounting_voucher_header_id] = S.[accounting_voucher_header_id]
 AND T.[line_number] = S.[line_number]
WHEN MATCHED AND (
  ISNULL(T.[accounting_voucher_code], N'') <> ISNULL(S.[accounting_voucher_code], N'')
  OR ISNULL(T.[clearing_date], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[clearing_date], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[clearing_entry_date], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[clearing_entry_date], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[clearing_voucher_code], N'') <> ISNULL(S.[clearing_voucher_code], N'')
  OR ISNULL(T.[debit_credit_indicator], N'') <> ISNULL(S.[debit_credit_indicator], N'')
  OR ISNULL(T.[cost_center_code], N'') <> ISNULL(S.[cost_center_code], N'')
  OR ISNULL(T.[profit_center_code], N'') <> ISNULL(S.[profit_center_code], N'')
  OR ISNULL(T.[account_type], N'') <> ISNULL(S.[account_type], N'')
  OR ISNULL(T.[account_title_code], N'') <> ISNULL(S.[account_title_code], N'')
  OR ISNULL(T.[account_title_name], N'') <> ISNULL(S.[account_title_name], N'')
  OR ISNULL(T.[general_ledger_amount], 0) <> ISNULL(S.[general_ledger_amount], 0)
  OR ISNULL(T.[general_ledger_currency_code], N'') <> ISNULL(S.[general_ledger_currency_code], N'')
  OR ISNULL(T.[voucher_amount], 0) <> ISNULL(S.[voucher_amount], 0)
  OR ISNULL(T.[amount], 0) <> ISNULL(S.[amount], 0)
  OR ISNULL(T.[is_bs], 0) <> ISNULL(S.[is_bs], 0)
  OR ISNULL(T.[is_pl], 0) <> ISNULL(S.[is_pl], 0)
  OR ISNULL(T.[material_code], N'') <> ISNULL(S.[material_code], N'')
  OR ISNULL(T.[quantity], 0) <> ISNULL(S.[quantity], 0)
  OR ISNULL(T.[base_unit], N'') <> ISNULL(S.[base_unit], N'')
  OR ISNULL(T.[customer_code], N'') <> ISNULL(S.[customer_code], N'')
  OR ISNULL(T.[supplier_code], N'') <> ISNULL(S.[supplier_code], N'')
  OR ISNULL(T.[payment_terms], N'') <> ISNULL(S.[payment_terms], N'')
  OR ISNULL(T.[payment_method], N'') <> ISNULL(S.[payment_method], N'')
  OR ISNULL(T.[line_text], N'') <> ISNULL(S.[line_text], N'')
  OR ISNULL(T.[invoice_reference_code], N'') <> ISNULL(S.[invoice_reference_code], N'')
  OR ISNULL(T.[tax_code], N'') <> ISNULL(S.[tax_code], N'')
  OR ISNULL(T.[net_amount], 0) <> ISNULL(S.[net_amount], 0)
  OR ISNULL(T.[tax_amount], 0) <> ISNULL(S.[tax_amount], 0)
  OR ISNULL(T.[cost_element_code], N'') <> ISNULL(S.[cost_element_code], N'')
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
  T.[accounting_voucher_code]=S.[accounting_voucher_code],
  T.[clearing_date]=S.[clearing_date],
  T.[clearing_entry_date]=S.[clearing_entry_date],
  T.[clearing_voucher_code]=S.[clearing_voucher_code],
  T.[debit_credit_indicator]=S.[debit_credit_indicator],
  T.[cost_center_code]=S.[cost_center_code],
  T.[profit_center_code]=S.[profit_center_code],
  T.[account_type]=S.[account_type],
  T.[account_title_code]=S.[account_title_code],
  T.[account_title_name]=S.[account_title_name],
  T.[general_ledger_amount]=S.[general_ledger_amount],
  T.[general_ledger_currency_code]=S.[general_ledger_currency_code],
  T.[voucher_amount]=S.[voucher_amount],
  T.[amount]=S.[amount],
  T.[is_bs]=S.[is_bs],
  T.[is_pl]=S.[is_pl],
  T.[material_code]=S.[material_code],
  T.[quantity]=S.[quantity],
  T.[base_unit]=S.[base_unit],
  T.[customer_code]=S.[customer_code],
  T.[supplier_code]=S.[supplier_code],
  T.[payment_terms]=S.[payment_terms],
  T.[payment_method]=S.[payment_method],
  T.[line_text]=S.[line_text],
  T.[invoice_reference_code]=S.[invoice_reference_code],
  T.[tax_code]=S.[tax_code],
  T.[net_amount]=S.[net_amount],
  T.[tax_amount]=S.[tax_amount],
  T.[cost_element_code]=S.[cost_element_code],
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
  INSERT ([id],[accounting_voucher_header_id],[plant_code],[accounting_voucher_code],[line_number],[clearing_date],[clearing_entry_date],[clearing_voucher_code],[debit_credit_indicator],[cost_center_code],[profit_center_code],[account_type],[account_title_code],[account_title_name],[general_ledger_amount],[general_ledger_currency_code],[voucher_amount],[amount],[is_bs],[is_pl],[material_code],[quantity],[base_unit],[customer_code],[supplier_code],[payment_terms],[payment_method],[line_text],[invoice_reference_code],[tax_code],[net_amount],[tax_amount],[cost_element_code],[is_obsolete],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[deleted_by],[deleted_at],[is_deleted],[tenant_code],[company_code],[culture_code])
  VALUES (S.[id],S.[accounting_voucher_header_id],S.[plant_code],S.[accounting_voucher_code],S.[line_number],S.[clearing_date],S.[clearing_entry_date],S.[clearing_voucher_code],S.[debit_credit_indicator],S.[cost_center_code],S.[profit_center_code],S.[account_type],S.[account_title_code],S.[account_title_name],S.[general_ledger_amount],S.[general_ledger_currency_code],S.[voucher_amount],S.[amount],S.[is_bs],S.[is_pl],S.[material_code],S.[quantity],S.[base_unit],S.[customer_code],S.[supplier_code],S.[payment_terms],S.[payment_method],S.[line_text],S.[invoice_reference_code],S.[tax_code],S.[net_amount],S.[tax_amount],S.[cost_element_code],S.[is_obsolete],S.[ext_field],S.[remark],S.[created_by],S.[created_at],S.[updated_by],S.[updated_at],S.[deleted_by],S.[deleted_at],S.[is_deleted],S.[tenant_code],S.[company_code],S.[culture_code])
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[accounting_voucher_code], INSERTED.[line_number]
INTO #item_delta (rn, oper_type, id, [accounting_voucher_code], [line_number]);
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
INNER JOIN [takt_accounting_financial_accounting_voucher_line] T
  ON T.[tenant_code]=I.[tenant_code]
 AND T.[company_code]=I.[company_code]
 AND T.[accounting_voucher_header_id] = I.[accounting_voucher_header_id]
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
OUTPUT INSERTED.[id], INSERTED.[accounting_voucher_code], INSERTED.[line_number]
INTO #item_soft ([id], [accounting_voucher_code], [line_number])
FROM [takt_accounting_financial_accounting_voucher_line] T
WHERE T.[is_deleted] = 0
  AND EXISTS (SELECT 1 FROM #item S0 WHERE S0.[tenant_code]=T.[tenant_code] AND S0.[company_code]=T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #item S WHERE S.[id] = T.[id]);
  SET @dml_n = @@ROWCOUNT;
  SET @item_delete = @item_delete + @dml_n;
END

DECLARE @hdr_source_active INT = (SELECT COUNT(*) FROM #hdr WHERE [is_deleted]=0);
DECLARE @item_source_active INT = (SELECT COUNT(*) FROM #item WHERE [is_deleted]=0);
DECLARE @hdr_after INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_header] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @item_after INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_line] T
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
SELECT @hdr_soft_keys = STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)), N'|', ISNULL([accounting_voucher_code], N'')) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #hdr_soft ORDER BY [id]) SoftSample;
SET @hdr_soft_keys = ISNULL(@hdr_soft_keys, N'');
IF @hdr_delete > 100
  SET @hdr_soft_keys = CONCAT(@hdr_soft_keys, N'; ...(+', CAST(@hdr_delete - 100 AS NVARCHAR(20)), N')');

DECLARE @item_soft_keys NVARCHAR(MAX) = N'';
SELECT @item_soft_keys = STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)), N'|', ISNULL([accounting_voucher_code], N''), N'/', CAST([line_number] AS NVARCHAR(20))) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #item_soft ORDER BY [id]) SoftSample;
SET @item_soft_keys = ISNULL(@item_soft_keys, N'');
IF @item_delete > 100
  SET @item_soft_keys = CONCAT(@item_soft_keys, N'; ...(+', CAST(@item_delete - 100 AS NVARCHAR(20)), N')');

DECLARE @hdr_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_header]);
DECLARE @item_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_accounting_voucher_line]);
DECLARE @hdr_physical INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_header] T
  WHERE EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @item_physical INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_line] T
  WHERE EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @hdr_soft_total INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_header] T
  WHERE T.[is_deleted] = 1
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @item_soft_total INT = (
  SELECT COUNT(*) FROM [takt_accounting_financial_accounting_voucher_line] T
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
