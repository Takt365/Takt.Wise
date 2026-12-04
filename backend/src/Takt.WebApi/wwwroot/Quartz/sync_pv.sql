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

-- 源表 / 目标表：同名 + 列与实体 TaktProfitCenterVoucher 一致
-- {{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher → 当前租户库同名表
-- 业务唯一键：TenantCode + CompanyCode + PlantCode + ProfitCenterVoucherCode + LineNumber
-- tenant_code 写入时固定为目标库租户；company/plant/culture 取自源表本列，空值丢弃

IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'period_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [period_code] VARCHAR(7) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'period_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [period_code] VARCHAR(7) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'document_date') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [document_date] DATETIME NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'document_date') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [document_date] DATETIME NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'posting_date') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [posting_date] DATETIME NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'posting_date') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [posting_date] DATETIME NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_voucher_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_voucher_code] VARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_voucher_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_voucher_code] VARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'line_number') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [line_number] INT NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'line_number') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [line_number] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'customer_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [customer_code] NVARCHAR(10) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'customer_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [customer_code] NVARCHAR(10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'customer_name1') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [customer_name1] NVARCHAR(140) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'customer_name1') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [customer_name1] NVARCHAR(140) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'supplier_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [supplier_code] NVARCHAR(10) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'supplier_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [supplier_code] NVARCHAR(10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'supplier_name1') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [supplier_name1] NVARCHAR(140) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'supplier_name1') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [supplier_name1] NVARCHAR(140) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_code] NVARCHAR(10) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_code] NVARCHAR(10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_name') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_name] NVARCHAR(100) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_name') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_name] NVARCHAR(100) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'model_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [model_code] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'model_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [model_code] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'material_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [material_code] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'material_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [material_code] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'material_description') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [material_description] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'material_description') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [material_description] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'transaction_quantity') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [transaction_quantity] DECIMAL(18,5) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'transaction_quantity') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [transaction_quantity] DECIMAL(18,5) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'base_unit') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [base_unit] NVARCHAR(5) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'base_unit') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [base_unit] NVARCHAR(5) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'transaction_currency_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [transaction_currency_code] NVARCHAR(3) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'transaction_currency_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [transaction_currency_code] NVARCHAR(3) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'transaction_amount') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [transaction_amount] DECIMAL(18,2) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'transaction_amount') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [transaction_amount] DECIMAL(18,2) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'reference_voucher_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [reference_voucher_code] VARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'reference_voucher_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [reference_voucher_code] VARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'reference_line_number') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [reference_line_number] INT NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'reference_line_number') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [reference_line_number] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'debit_credit_indicator') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [debit_credit_indicator] VARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'debit_credit_indicator') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [debit_credit_indicator] VARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'account_title_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [account_title_code] VARCHAR(50) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'account_title_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [account_title_code] VARCHAR(50) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'account_title_name') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [account_title_name] NVARCHAR(200) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'account_title_name') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [account_title_name] NVARCHAR(200) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_voucher_type') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_voucher_type] VARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_voucher_type') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_voucher_type] VARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_voucher_name') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_voucher_name] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'profit_center_voucher_name') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [profit_center_voucher_name] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'prod_order_type') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [prod_order_type] NVARCHAR(4) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'prod_order_type') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [prod_order_type] NVARCHAR(4) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'prod_order_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [prod_order_code] NVARCHAR(12) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'prod_order_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [prod_order_code] NVARCHAR(12) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'material_type') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [material_type] NVARCHAR(4) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'material_type') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [material_type] NVARCHAR(4) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'movement_type') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [movement_type] NVARCHAR(3) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'movement_type') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [movement_type] NVARCHAR(3) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'purchase_order_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [purchase_order_code] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'purchase_order_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [purchase_order_code] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'purchase_order_line_number') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [purchase_order_line_number] INT NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'purchase_order_line_number') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [purchase_order_line_number] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'sales_order_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [sales_order_code] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'sales_order_code') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [sales_order_code] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'sales_order_line_number') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [sales_order_line_number] INT NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'sales_order_line_number') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [sales_order_line_number] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_accounting_financial_profit_center_voucher', N'posted_by') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] ADD [posted_by] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_accounting_financial_profit_center_voucher', N'posted_by') IS NULL
  ALTER TABLE [dbo].[takt_accounting_financial_profit_center_voucher] ADD [posted_by] NVARCHAR(40) NULL;

IF OBJECT_ID('tempdb..#st_source') IS NOT NULL DROP TABLE #st_source;
CREATE TABLE #st_source (
  [rn] INT,
  [id] BIGINT,
  [plant_code] NVARCHAR(4),
  [period_code] VARCHAR(7),
  [document_date] DATETIME,
  [posting_date] DATETIME,
  [profit_center_voucher_code] VARCHAR(40),
  [line_number] INT,
  [customer_code] NVARCHAR(10),
  [customer_name1] NVARCHAR(140),
  [supplier_code] NVARCHAR(10),
  [supplier_name1] NVARCHAR(140),
  [profit_center_code] NVARCHAR(10),
  [profit_center_name] NVARCHAR(100),
  [model_code] NVARCHAR(40),
  [material_code] NVARCHAR(20),
  [material_description] NVARCHAR(40),
  [transaction_quantity] DECIMAL(18,5),
  [base_unit] NVARCHAR(5),
  [transaction_currency_code] NVARCHAR(3),
  [transaction_amount] DECIMAL(18,2),
  [reference_voucher_code] VARCHAR(40),
  [reference_line_number] INT,
  [debit_credit_indicator] VARCHAR(20),
  [account_title_code] VARCHAR(50),
  [account_title_name] NVARCHAR(200),
  [profit_center_voucher_type] VARCHAR(20),
  [profit_center_voucher_name] NVARCHAR(40),
  [prod_order_type] NVARCHAR(4),
  [prod_order_code] NVARCHAR(12),
  [material_type] NVARCHAR(4),
  [movement_type] NVARCHAR(3),
  [purchase_order_code] NVARCHAR(20),
  [purchase_order_line_number] INT,
  [sales_order_code] NVARCHAR(20),
  [sales_order_line_number] INT,
  [posted_by] NVARCHAR(40),
  [tenant_code] NVARCHAR(3),
  [company_code] NVARCHAR(4),
  [culture_code] NVARCHAR(5),
  [ext_field] NVARCHAR(MAX),
  [remark] NVARCHAR(500),
  [created_by] BIGINT, [created_at] DATETIME, [updated_by] BIGINT, [updated_at] DATETIME, [deleted_by] BIGINT, [deleted_at] DATETIME,
  [is_deleted] INT);

INSERT INTO #st_source
SELECT
  S.rn,
  @base_id + S.rn,
  S.[plant_code],
  S.[period_code],
  S.[document_date],
  S.[posting_date],
  S.[profit_center_voucher_code],
  S.[line_number],
  S.[customer_code],
  S.[customer_name1],
  S.[supplier_code],
  S.[supplier_name1],
  S.[profit_center_code],
  S.[profit_center_name],
  S.[model_code],
  S.[material_code],
  S.[material_description],
  S.[transaction_quantity],
  S.[base_unit],
  S.[transaction_currency_code],
  S.[transaction_amount],
  S.[reference_voucher_code],
  S.[reference_line_number],
  S.[debit_credit_indicator],
  S.[account_title_code],
  S.[account_title_name],
  S.[profit_center_voucher_type],
  S.[profit_center_voucher_name],
  S.[prod_order_type],
  S.[prod_order_code],
  S.[material_type],
  S.[movement_type],
  S.[purchase_order_code],
  S.[purchase_order_line_number],
  S.[sales_order_code],
  S.[sales_order_line_number],
  S.[posted_by],
  S.[tenant_code],
  S.[company_code],
  S.[culture_code],
  S.[ext_field],
  S.[remark],
  S.[created_by], S.[created_at], S.[updated_by], S.[updated_at], S.[deleted_by], S.[deleted_at], S.[is_deleted]
FROM (
  SELECT
    N.*,
    ROW_NUMBER() OVER (ORDER BY N.[company_code], N.[plant_code], N.[profit_center_voucher_code], N.[line_number]) AS rn
  FROM (
    SELECT
      LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4) AS [plant_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3) AS [tenant_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4) AS [company_code],
      LTRIM(RTRIM(ISNULL(R.[culture_code], N''))) AS [culture_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[period_code], N''))), 7), N''), N'') AS [period_code],
      ISNULL(TRY_CAST(R.[document_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [document_date],
      ISNULL(TRY_CAST(R.[posting_date] AS DATETIME), CAST('1900-01-01' AS DATETIME)) AS [posting_date],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[profit_center_voucher_code], N''))), 40), N''), N'') AS [profit_center_voucher_code],
      ISNULL(TRY_CAST(R.[line_number] AS INT), 0) AS [line_number],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[customer_code], N''))), 10), N'') AS [customer_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[customer_name1], N''))), 140), N'') AS [customer_name1],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[supplier_code], N''))), 10), N'') AS [supplier_code],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[supplier_name1], N''))), 140), N'') AS [supplier_name1],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[profit_center_code], N''))), 10), N''), N'') AS [profit_center_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[profit_center_name], N''))), 100), N''), N'') AS [profit_center_name],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[model_code], N''))), 40), N''), N'') AS [model_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[material_code], N''))), 20), N''), N'') AS [material_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[material_description], N''))), 40), N''), N'') AS [material_description],
      ISNULL(TRY_CAST(R.[transaction_quantity] AS DECIMAL(18,5)), 0) AS [transaction_quantity],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[base_unit], N''))), 5), N''), N'PC') AS [base_unit],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[transaction_currency_code], N''))), 3), N''), N'CNY') AS [transaction_currency_code],
      ISNULL(TRY_CAST(R.[transaction_amount] AS DECIMAL(18,2)), 0) AS [transaction_amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[reference_voucher_code], N''))), 40), N''), N'') AS [reference_voucher_code],
      ISNULL(TRY_CAST(R.[reference_line_number] AS INT), 0) AS [reference_line_number],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[debit_credit_indicator], N''))), 20), N''), N'') AS [debit_credit_indicator],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[account_title_code], N''))), 50), N''), N'') AS [account_title_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[account_title_name], N''))), 200), N''), N'') AS [account_title_name],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[profit_center_voucher_type], N''))), 20), N''), N'') AS [profit_center_voucher_type],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[profit_center_voucher_name], N''))), 40), N''), N'') AS [profit_center_voucher_name],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[prod_order_type], N''))), 4), N'') AS [prod_order_type],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[prod_order_code], N''))), 12), N'') AS [prod_order_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[material_type], N''))), 4), N''), N'ROH') AS [material_type],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[movement_type], N''))), 3), N'') AS [movement_type],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[purchase_order_code], N''))), 20), N'') AS [purchase_order_code],
      TRY_CAST(R.[purchase_order_line_number] AS INT) AS [purchase_order_line_number],
      NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[sales_order_code], N''))), 20), N'') AS [sales_order_code],
      TRY_CAST(R.[sales_order_line_number] AS INT) AS [sales_order_line_number],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[posted_by], N''))), 40), N''), N'') AS [posted_by],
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
          LTRIM(RTRIM(ISNULL(R.[profit_center_voucher_code], N''))),
          ISNULL(TRY_CAST(R.[line_number] AS INT), 0)
        ORDER BY ISNULL(R.[is_deleted], 0), ISNULL(R.[updated_at], CAST('1900-01-01' AS DATETIME)) DESC
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_accounting_financial_profit_center_voucher] R
    WHERE LTRIM(RTRIM(ISNULL(R.[plant_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[company_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[culture_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[period_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[profit_center_voucher_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[profit_center_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[model_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[material_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[debit_credit_indicator], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[account_title_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[profit_center_voucher_type], N''))) <> N''
  ) N
  WHERE N.dup_rn = 1
) S
WHERE @batch_size = 0 OR S.rn <= @batch_size;

DECLARE @source_count INT = (SELECT COUNT(*) FROM #st_source);
SELECT
  N'QUARTZ_SYNC_PROGRESS' AS [summary_tag],
  N'load' AS [phase],
  CAST(1 AS INT) AS [from_rn],
  @source_count AS [to_rn],
  @source_count AS [max_rn],
  @source_count AS [batch_rows];
SET @progress_msg = CONCAT(
  N'QUARTZ_SYNC_PROGRESS|',
  N'load', N'|',
  CAST((CAST(1 AS INT)) AS NVARCHAR(20)), N'|',
  CAST((@source_count) AS NVARCHAR(20)), N'|',
  CAST((@source_count) AS NVARCHAR(20)), N'|',
  CAST((@source_count) AS NVARCHAR(20)), N'|',
  N'');
RAISERROR(@progress_msg, 10, 1) WITH NOWAIT;

IF EXISTS (
  SELECT 1 FROM #st_source
  GROUP BY [tenant_code], [company_code], [plant_code], [profit_center_voucher_code], [line_number]
  HAVING COUNT(*) > 1
)
BEGIN
  THROW 50001, N'业务键重复', 1;
END;

IF OBJECT_ID('tempdb..#delta') IS NOT NULL DROP TABLE #delta;
CREATE TABLE #delta (
  rn INT,
  oper_type NVARCHAR(10),
  id BIGINT
);

DECLARE @target_before INT = (
  SELECT COUNT(*)
  FROM [takt_accounting_financial_profit_center_voucher] T
  WHERE T.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #st_source S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

UPDATE S
SET S.[id] = COALESCE(T.[id], S.[id])
FROM #st_source S
LEFT JOIN [takt_accounting_financial_profit_center_voucher] T
  ON T.[tenant_code] = S.[tenant_code]
 AND T.[company_code] = S.[company_code]
 AND LTRIM(RTRIM(T.[plant_code])) = S.[plant_code]
 AND LTRIM(RTRIM(T.[profit_center_voucher_code])) = S.[profit_center_voucher_code]
 AND T.[line_number] = S.[line_number];

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #st_source), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE INTO [takt_accounting_financial_profit_center_voucher] AS T
USING (SELECT * FROM #st_source WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code] = S.[tenant_code]
AND T.[company_code] = S.[company_code]
AND LTRIM(RTRIM(T.[plant_code])) = S.[plant_code]
AND LTRIM(RTRIM(T.[profit_center_voucher_code])) = S.[profit_center_voucher_code]
AND T.[line_number] = S.[line_number]
WHEN MATCHED AND (
  LTRIM(RTRIM(ISNULL(T.[period_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[period_code], N'')))
  OR ISNULL(T.[document_date], CAST('1900-01-01' AS DATETIME)) <> S.[document_date]
  OR ISNULL(T.[posting_date], CAST('1900-01-01' AS DATETIME)) <> S.[posting_date]
  OR LTRIM(RTRIM(ISNULL(T.[customer_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[customer_code], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[customer_name1], N''))) <> LTRIM(RTRIM(ISNULL(S.[customer_name1], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[supplier_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[supplier_code], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[supplier_name1], N''))) <> LTRIM(RTRIM(ISNULL(S.[supplier_name1], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[profit_center_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[profit_center_code], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[profit_center_name], N''))) <> LTRIM(RTRIM(ISNULL(S.[profit_center_name], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[model_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[model_code], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[material_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[material_code], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[material_description], N''))) <> LTRIM(RTRIM(ISNULL(S.[material_description], N'')))
  OR T.[transaction_quantity] <> S.[transaction_quantity]
  OR LTRIM(RTRIM(ISNULL(T.[base_unit], N''))) <> LTRIM(RTRIM(ISNULL(S.[base_unit], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[transaction_currency_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[transaction_currency_code], N'')))
  OR T.[transaction_amount] <> S.[transaction_amount]
  OR LTRIM(RTRIM(ISNULL(T.[reference_voucher_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[reference_voucher_code], N'')))
  OR T.[reference_line_number] <> S.[reference_line_number]
  OR LTRIM(RTRIM(ISNULL(T.[debit_credit_indicator], N''))) <> LTRIM(RTRIM(ISNULL(S.[debit_credit_indicator], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[account_title_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[account_title_code], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[account_title_name], N''))) <> LTRIM(RTRIM(ISNULL(S.[account_title_name], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[profit_center_voucher_type], N''))) <> LTRIM(RTRIM(ISNULL(S.[profit_center_voucher_type], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[profit_center_voucher_name], N''))) <> LTRIM(RTRIM(ISNULL(S.[profit_center_voucher_name], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[prod_order_type], N''))) <> LTRIM(RTRIM(ISNULL(S.[prod_order_type], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[prod_order_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[prod_order_code], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[material_type], N''))) <> LTRIM(RTRIM(ISNULL(S.[material_type], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[movement_type], N''))) <> LTRIM(RTRIM(ISNULL(S.[movement_type], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[purchase_order_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[purchase_order_code], N'')))
  OR ISNULL(T.[purchase_order_line_number], -1) <> ISNULL(S.[purchase_order_line_number], -1)
  OR LTRIM(RTRIM(ISNULL(T.[sales_order_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[sales_order_code], N'')))
  OR ISNULL(T.[sales_order_line_number], -1) <> ISNULL(S.[sales_order_line_number], -1)
  OR LTRIM(RTRIM(ISNULL(T.[posted_by], N''))) <> LTRIM(RTRIM(ISNULL(S.[posted_by], N'')))
  OR LTRIM(RTRIM(ISNULL(T.[culture_code], N''))) <> LTRIM(RTRIM(ISNULL(S.[culture_code], N'')))
  OR ISNULL(T.[is_deleted], 0) <> S.[is_deleted]
  OR ISNULL(T.[ext_field], N'') <> ISNULL(S.[ext_field], N'')
  OR ISNULL(T.[remark], N'') <> ISNULL(S.[remark], N'')
) THEN
  UPDATE SET
  T.[plant_code]=S.[plant_code],
  T.[period_code]=S.[period_code],
  T.[document_date]=S.[document_date],
  T.[posting_date]=S.[posting_date],
  T.[profit_center_voucher_code]=S.[profit_center_voucher_code],
  T.[line_number]=S.[line_number],
  T.[customer_code]=S.[customer_code],
  T.[customer_name1]=S.[customer_name1],
  T.[supplier_code]=S.[supplier_code],
  T.[supplier_name1]=S.[supplier_name1],
  T.[profit_center_code]=S.[profit_center_code],
  T.[profit_center_name]=S.[profit_center_name],
  T.[model_code]=S.[model_code],
  T.[material_code]=S.[material_code],
  T.[material_description]=S.[material_description],
  T.[transaction_quantity]=S.[transaction_quantity],
  T.[base_unit]=S.[base_unit],
  T.[transaction_currency_code]=S.[transaction_currency_code],
  T.[transaction_amount]=S.[transaction_amount],
  T.[reference_voucher_code]=S.[reference_voucher_code],
  T.[reference_line_number]=S.[reference_line_number],
  T.[debit_credit_indicator]=S.[debit_credit_indicator],
  T.[account_title_code]=S.[account_title_code],
  T.[account_title_name]=S.[account_title_name],
  T.[profit_center_voucher_type]=S.[profit_center_voucher_type],
  T.[profit_center_voucher_name]=S.[profit_center_voucher_name],
  T.[prod_order_type]=S.[prod_order_type],
  T.[prod_order_code]=S.[prod_order_code],
  T.[material_type]=S.[material_type],
  T.[movement_type]=S.[movement_type],
  T.[purchase_order_code]=S.[purchase_order_code],
  T.[purchase_order_line_number]=S.[purchase_order_line_number],
  T.[sales_order_code]=S.[sales_order_code],
  T.[sales_order_line_number]=S.[sales_order_line_number],
  T.[posted_by]=S.[posted_by],
  T.[culture_code]=S.[culture_code],
  T.[ext_field]=S.[ext_field],
  T.[remark]=S.[remark],
  T.[created_by]=S.[created_by],
  T.[created_at]=COALESCE(S.[created_at], T.[created_at], @now),
  T.[updated_by]=S.[updated_by],
  T.[updated_at]=S.[updated_at],
  T.[is_deleted]=S.[is_deleted],
  T.[deleted_by]=S.[deleted_by],
  T.[deleted_at]=S.[deleted_at]
WHEN NOT MATCHED THEN
  INSERT (
    [id],[plant_code],[period_code],[document_date],[posting_date],[profit_center_voucher_code],[line_number],
    [customer_code],[customer_name1],[supplier_code],[supplier_name1],[profit_center_code],[profit_center_name],
    [model_code],[material_code],[material_description],[transaction_quantity],[base_unit],[transaction_currency_code],[transaction_amount],
    [reference_voucher_code],[reference_line_number],[debit_credit_indicator],[account_title_code],[account_title_name],
    [profit_center_voucher_type],[profit_center_voucher_name],[prod_order_type],[prod_order_code],[material_type],[movement_type],
    [purchase_order_code],[purchase_order_line_number],[sales_order_code],[sales_order_line_number],[posted_by],
    [tenant_code],[company_code],[culture_code],[ext_field],[remark],
    [created_by],[created_at],[updated_by],[updated_at],[is_deleted],[deleted_by],[deleted_at]
  )
  VALUES (
    S.[id],S.[plant_code],S.[period_code],S.[document_date],S.[posting_date],S.[profit_center_voucher_code],S.[line_number],
    S.[customer_code],S.[customer_name1],S.[supplier_code],S.[supplier_name1],S.[profit_center_code],S.[profit_center_name],
    S.[model_code],S.[material_code],S.[material_description],S.[transaction_quantity],S.[base_unit],S.[transaction_currency_code],S.[transaction_amount],
    S.[reference_voucher_code],S.[reference_line_number],S.[debit_credit_indicator],S.[account_title_code],S.[account_title_name],
    S.[profit_center_voucher_type],S.[profit_center_voucher_name],S.[prod_order_type],S.[prod_order_code],S.[material_type],S.[movement_type],
    S.[purchase_order_code],S.[purchase_order_line_number],S.[sales_order_code],S.[sales_order_line_number],S.[posted_by],
    S.[tenant_code],S.[company_code],S.[culture_code],S.[ext_field],S.[remark],
    COALESCE(S.[created_by],@sync_user_id),COALESCE(S.[created_at],@now),S.[updated_by],S.[updated_at],
    S.[is_deleted],S.[deleted_by],S.[deleted_at]
  )
OUTPUT S.rn, $action, INSERTED.[id]
INTO #delta(rn, oper_type, id);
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

DECLARE @delete_count INT = 0;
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
  FROM [takt_accounting_financial_profit_center_voucher] T
  WHERE T.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #st_source S0 WHERE S0.[tenant_code]=T.[tenant_code] AND S0.[company_code]=T.[company_code])
    AND NOT EXISTS (
      SELECT 1 FROM #st_source S
      WHERE S.[tenant_code] = T.[tenant_code]
        AND S.[company_code] = T.[company_code]
        AND S.[plant_code] = LTRIM(RTRIM(T.[plant_code]))
        AND S.[profit_center_voucher_code] = LTRIM(RTRIM(T.[profit_center_voucher_code]))
        AND S.[line_number] = T.[line_number]
    );
  SET @dml_n = @@ROWCOUNT;
  SET @delete_count = @delete_count + @dml_n;
END

DECLARE @target_count INT = (
  SELECT COUNT(*)
  FROM [takt_accounting_financial_profit_center_voucher] T
  WHERE T.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #st_source S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @source_active_count INT = (SELECT COUNT(*) FROM #st_source WHERE [is_deleted] = 0);
IF @target_count <> @source_active_count
BEGIN
  DECLARE @count_msg NVARCHAR(200) = CONCAT(N'有效行数不一致: source=', @source_active_count, N', active=', @target_count);
  THROW 50002, @count_msg, 1;
END;

DECLARE @insert_count INT = (SELECT COUNT(*) FROM #delta WHERE oper_type = 'INSERT');
DECLARE @update_count INT = (SELECT COUNT(*) FROM #delta WHERE oper_type = 'UPDATE');
DECLARE @unchanged_count INT = @source_count - @insert_count - @update_count;
DECLARE @json_result NVARCHAR(MAX) =
  N'{"source":' + CAST(@source_count AS NVARCHAR)
  + N',"target_before":' + CAST(@target_before AS NVARCHAR)
  + N',"target_after":' + CAST(@target_count AS NVARCHAR)
  + N',"insert":' + CAST(@insert_count AS NVARCHAR)
  + N',"update":' + CAST(@update_count AS NVARCHAR)
  + N',"unchanged":' + CAST(@unchanged_count AS NVARCHAR)
  + N',"soft_delete_this_run":' + CAST(@delete_count AS NVARCHAR) + N'}';

INSERT INTO [takt_statistics_logging_delta_log] (
  [id],[oper_type],[table_name],[primary_key_id],
  [before_data],[after_data],[diff_data],[sql_statement],
  [oper_ip],[oper_location],[user_agent],[browser],[os],[device_type],
  [oper_time],[elapsed_time],[tenant_code],[company_code],[plant_code],[culture_code],
  [ext_field],[remark],[created_by],[created_at]
)
VALUES (
  @base_id,
  N'SYNC',
  N'takt_accounting_financial_profit_center_voucher',
  NULL,
  N'{}',
  ISNULL(@json_result, N'{}'),
  N'{}',
  N'MERGE TaktProfitCenterVoucher Sync (summary)',
  N'127.0.0.1',N'Server',N'SQLCMD',N'Server',N'Windows',N'Server',
  @now,0,
  @tenant_code,@company_code,@plant_code,@culture_code,
  N'{}',N'SYNC batch summary',@sync_user_id,@now
);

INSERT INTO [takt_statistics_logging_oper_log] (
  [id],[user_name],[oper_type],[oper_module],[oper_method],
  [request_method],[oper_url],[request_param],[json_result],
  [oper_ip],[oper_location],[user_agent],[browser],[os],[device_type],
  [oper_time],[elapsed_time],[oper_status],[error_msg],
  [tenant_code],[company_code],[plant_code],[culture_code],[created_by],[created_at]
)
VALUES (
  @base_id + 1,
  N'SYSTEM_SYNC',
  N'SYNC',
  N'利润中心凭证',
  N'exec_sql_merge',
  'SQL',
  N'/sync/pv',
  CONCAT('batch_size=', @batch_size),
  @json_result,
  '127.0.0.1','Server','SQLCMD','Server','Windows','Server',
  @now,DATEDIFF(MILLISECOND,@now,GETDATE()),1,'',
  @tenant_code,@company_code,@plant_code,@culture_code,@sync_user_id,@now
);

SELECT
  N'QUARTZ_SYNC_SUMMARY' AS [summary_tag],
  @source_count AS [source_count],
  @target_before AS [target_before],
  @target_count AS [target_after],
  @insert_count AS [insert_count],
  @update_count AS [update_count],
  @unchanged_count AS [unchanged_count],
  @delete_count AS [delete_count];
