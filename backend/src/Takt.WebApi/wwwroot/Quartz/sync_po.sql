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

-- 源/目标业务列与实体 TaktPurchaseOrderHeader / TaktPurchaseOrderLine 一一对应（导航属性不落列）
-- {{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_header / _line → 当前租户库同名表
-- 主表唯一键：Tenant+Company+Plant+purchase_order_code+supplier_code+order_date(日)
-- 明细唯一键：purchase_order_header_id+line_number+material_code
-- 源明细装入：SH.id=R.purchase_order_header_id，并携带 SH.supplier_code+order_date（仅 #item 匹配键，不写入明细表）
-- 目标 FK 回填：#hdr 按 plant+code+supplier+order_date(日) 对齐（与主表唯一键一致；禁止仅 plant+code）
-- tenant/company/plant/culture 取自各源表本列；任一层为空则丢弃，不回退任务参数
-- 主表 tenant_code 为空时，仅当该单明细租户唯一才借用明细租户（源库 4420 张主表为空，明细均为 000）
-- 支付方式：实体 PaymentMethod 为 varchar(40)，字典 accounting_payment_method，空值默认 H

IF OBJECT_ID('tempdb..#hdr') IS NOT NULL DROP TABLE #hdr;
IF OBJECT_ID('tempdb..#item') IS NOT NULL DROP TABLE #item;
IF OBJECT_ID('tempdb..#hdr_delta') IS NOT NULL DROP TABLE #hdr_delta;
IF OBJECT_ID('tempdb..#item_delta') IS NOT NULL DROP TABLE #item_delta;
IF OBJECT_ID('tempdb..#hdr_soft') IS NOT NULL DROP TABLE #hdr_soft;
IF OBJECT_ID('tempdb..#item_soft') IS NOT NULL DROP TABLE #item_soft;

IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_header', N'purchase_order_type') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] ADD [purchase_order_type] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'purchase_order_type') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [purchase_order_type] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_header', N'payment_terms') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] ADD [payment_terms] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'payment_terms') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [payment_terms] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_header', N'pricing_procedure') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] ADD [pricing_procedure] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'pricing_procedure') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [pricing_procedure] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_header', N'payment_method') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] ADD [payment_method] VARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'payment_method') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [payment_method] VARCHAR(40) NULL;
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'payment_method') < 40
BEGIN
  DECLARE @po_pay_df SYSNAME = (
    SELECT dc.name
    FROM sys.default_constraints AS dc
    INNER JOIN sys.columns AS c
      ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_order_header')
      AND c.name = N'payment_method');
  IF @po_pay_df IS NOT NULL
    EXEC(N'ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] DROP CONSTRAINT [' + @po_pay_df + N']');
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ALTER COLUMN [payment_method] VARCHAR(40) NULL;
END
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'purchase_condition_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_condition_code] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_condition_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_condition_code] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'purchase_condition_line_number') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_condition_line_number] INT NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_condition_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_condition_line_number] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'supplier_material_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [supplier_material_code] NVARCHAR(40) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'supplier_material_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [supplier_material_code] NVARCHAR(40) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'pricing_condition_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_condition_code] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'pricing_condition_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_condition_code] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'pricing_condition_line_number') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_condition_line_number] INT NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'pricing_condition_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_condition_line_number] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'purchase_request_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_request_code] NVARCHAR(20) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_request_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_request_code] NVARCHAR(20) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'purchase_request_line_number') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_request_line_number] INT NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_request_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_request_line_number] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'required_arrival_date') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [required_arrival_date] DATETIME NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'required_arrival_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [required_arrival_date] DATETIME NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'actual_arrival_date') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [actual_arrival_date] DATETIME NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'actual_arrival_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [actual_arrival_date] DATETIME NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'planned_delivery_time') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [planned_delivery_time] INT NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'planned_delivery_time') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [planned_delivery_time] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'min_order_quantity') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [min_order_quantity] INT NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'min_order_quantity') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [min_order_quantity] INT NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'received_amount') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [received_amount] DECIMAL(18,2) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'received_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [received_amount] DECIMAL(18,2) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'paid_amount') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [paid_amount] DECIMAL(18,2) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'paid_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [paid_amount] DECIMAL(18,2) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'tax_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [tax_code] NVARCHAR(4) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'tax_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [tax_code] NVARCHAR(4) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'pricing_date') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_date] DATETIME NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'pricing_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_date] DATETIME NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'gross_weight') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [gross_weight] DECIMAL(18,10) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'gross_weight') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [gross_weight] DECIMAL(18,10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'net_weight') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [net_weight] DECIMAL(18,10) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'net_weight') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [net_weight] DECIMAL(18,10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'weight_unit') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [weight_unit] NVARCHAR(3) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'weight_unit') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [weight_unit] NVARCHAR(3) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'volume') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [volume] DECIMAL(18,10) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'volume') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [volume] DECIMAL(18,10) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'volume_unit') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [volume_unit] NVARCHAR(3) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'volume_unit') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [volume_unit] NVARCHAR(3) NULL;
IF COL_LENGTH(N'{{SourceDatabase}}.dbo.takt_logistics_procurement_purchase_order_line', N'profit_center_code') IS NULL
  EXEC(N'ALTER TABLE [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] ADD [profit_center_code] NVARCHAR(4) NULL');
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'profit_center_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [profit_center_code] NVARCHAR(4) NULL;

CREATE TABLE #hdr (
  [rn] INT, [id] BIGINT,
  [company_code] NVARCHAR(4), [plant_code] NVARCHAR(4), [tenant_code] NVARCHAR(3), [culture_code] NVARCHAR(5),
  [purchase_order_code] NVARCHAR(20),
  [supplier_code] NVARCHAR(10), [supplier_name1] NVARCHAR(140),
  [order_date] DATETIME,
  [purchase_group] NVARCHAR(3),
  [purchase_order_type] NVARCHAR(20), [payment_terms] NVARCHAR(40),
  [pricing_procedure] NVARCHAR(20),
  [total_quantity] DECIMAL(18,4), [total_amount] DECIMAL(18,2), [discount_amount] DECIMAL(18,2),
  [currency_code] NVARCHAR(3), [exchange_rate] DECIMAL(18,5),
  [tax_code] NVARCHAR(4), [tax_rate] INT, [tax_amount] DECIMAL(18,2), [actual_amount] DECIMAL(18,2),
  [payment_method] NVARCHAR(40), [delivery_method] INT, [delivery_address] NVARCHAR(500),
  [order_status] INT, [delivery_status] INT,
  [ext_field] NVARCHAR(MAX), [remark] NVARCHAR(MAX),
  [created_by] BIGINT, [created_at] DATETIME, [updated_by] BIGINT, [updated_at] DATETIME, [deleted_by] BIGINT, [deleted_at] DATETIME,
  [is_deleted] INT);

CREATE TABLE #item (
  [rn] INT, [id] BIGINT, [purchase_order_header_id] BIGINT,
  [company_code] NVARCHAR(4), [plant_code] NVARCHAR(4), [tenant_code] NVARCHAR(3), [culture_code] NVARCHAR(5),
  [purchase_order_code] NVARCHAR(20), [supplier_code] NVARCHAR(10), [order_date] DATETIME, [line_number] INT,
  [material_code] NVARCHAR(20), [material_description] NVARCHAR(40), [material_specification] NVARCHAR(70),
  [purchase_condition_code] NVARCHAR(20), [purchase_condition_line_number] INT,
  [supplier_material_code] NVARCHAR(40),
  [purchase_unit] NVARCHAR(20),
  [order_quantity] DECIMAL(18,5),
  [pricing_condition_code] NVARCHAR(20), [pricing_condition_line_number] INT,
  [purchase_request_code] NVARCHAR(20), [purchase_request_line_number] INT,
  [required_arrival_date] DATETIME, [actual_arrival_date] DATETIME,
  [planned_delivery_time] INT, [min_order_quantity] INT,
  [received_quantity] DECIMAL(18,5), [received_amount] DECIMAL(18,2), [paid_amount] DECIMAL(18,2),
  [purchase_per_unit] INT, [purchase_unit_price] DECIMAL(18,5),
  [discount_rate] DECIMAL(5,2), [discount_amount] DECIMAL(18,5),
  [tax_code] NVARCHAR(4),
  [tax_included_amount] DECIMAL(18,5), [untaxed_amount] DECIMAL(18,5), [tax_amount] DECIMAL(18,5),
  [purchase_amount] DECIMAL(18,5),
  [pricing_date] DATETIME,
  [gross_weight] DECIMAL(18,10), [net_weight] DECIMAL(18,10), [weight_unit] NVARCHAR(3),
  [volume] DECIMAL(18,10), [volume_unit] NVARCHAR(3),
  [profit_center_code] NVARCHAR(4),
  [delivery_status] INT, [is_obsolete] INT,
  [ext_field] NVARCHAR(MAX), [remark] NVARCHAR(MAX),
  [created_by] BIGINT, [created_at] DATETIME, [updated_by] BIGINT, [updated_at] DATETIME, [deleted_by] BIGINT, [deleted_at] DATETIME,
  [is_deleted] INT);

CREATE TABLE #hdr_delta (
  rn INT, oper_type NVARCHAR(10), id BIGINT,
  [plant_code] NVARCHAR(4), [purchase_order_code] NVARCHAR(20), [supplier_code] NVARCHAR(10)
);
CREATE TABLE #item_delta (
  rn INT, oper_type NVARCHAR(10), id BIGINT,
  [purchase_order_code] NVARCHAR(20), [line_number] INT
);
CREATE TABLE #hdr_soft (
  [id] BIGINT, [plant_code] NVARCHAR(4), [purchase_order_code] NVARCHAR(20), [supplier_code] NVARCHAR(10)
);
CREATE TABLE #item_soft (
  [id] BIGINT, [purchase_order_code] NVARCHAR(20), [line_number] INT
);

INSERT INTO #hdr
SELECT S.rn, @base_id + S.rn,
  S.[company_code], S.[plant_code], S.[tenant_code], S.[culture_code], S.[purchase_order_code],
  S.[supplier_code], S.[supplier_name1],
  S.[order_date],
  S.[purchase_group],
  S.[purchase_order_type], S.[payment_terms], S.[pricing_procedure],
  S.[total_quantity], S.[total_amount], S.[discount_amount],
  S.[currency_code], S.[exchange_rate],
  S.[tax_code], S.[tax_rate], S.[tax_amount], S.[actual_amount],
  S.[payment_method], S.[delivery_method], S.[delivery_address],
  S.[order_status], S.[delivery_status],
  S.[ext_field], S.[remark],
  S.[created_by], S.[created_at], S.[updated_by], S.[updated_at], S.[deleted_by], S.[deleted_at], S.[is_deleted]
FROM (
  SELECT N.*, ROW_NUMBER() OVER (
    ORDER BY N.[company_code], N.[plant_code], N.[purchase_order_code], N.[supplier_code], N.[order_date]
  ) AS rn
  FROM (
    SELECT
      LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4) AS [company_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4) AS [plant_code],
      COALESCE(
        NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''),
        IT.[tenant_code]
      ) AS [tenant_code],
      LTRIM(RTRIM(ISNULL(R.[culture_code], N''))) AS [culture_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[purchase_order_code])), 20), N''), N'') AS [purchase_order_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[supplier_code])), 10), N''), N'') AS [supplier_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[supplier_name1])), 140), N''), N'') AS [supplier_name1],
      ISNULL(TRY_CAST(R.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS [order_date],
      NULLIF(LEFT(LTRIM(RTRIM(R.[purchase_group])), 3), N'') AS [purchase_group],
      NULLIF(LEFT(LTRIM(RTRIM(R.[purchase_order_type])), 20), N'') AS [purchase_order_type],
      NULLIF(LEFT(LTRIM(RTRIM(R.[payment_terms])), 40), N'') AS [payment_terms],
      NULLIF(LEFT(LTRIM(RTRIM(R.[pricing_procedure])), 20), N'') AS [pricing_procedure],
      ROUND(COALESCE(TRY_CAST(R.[total_quantity] AS DECIMAL(18,8)), 0), 4) AS [total_quantity],
      ROUND(COALESCE(TRY_CAST(R.[total_amount] AS DECIMAL(18,8)), 0), 2) AS [total_amount],
      ROUND(COALESCE(TRY_CAST(R.[discount_amount] AS DECIMAL(18,8)), 0), 2) AS [discount_amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[currency_code])), 3), N''), N'CNY') AS [currency_code],
      ROUND(COALESCE(TRY_CAST(R.[exchange_rate] AS DECIMAL(18,8)), 1), 5) AS [exchange_rate],
      NULLIF(LEFT(LTRIM(RTRIM(R.[tax_code])), 4), N'') AS [tax_code],
      COALESCE(TRY_CAST(R.[tax_rate] AS INT), 13) AS [tax_rate],
      ROUND(COALESCE(TRY_CAST(R.[tax_amount] AS DECIMAL(18,8)), 0), 2) AS [tax_amount],
      ROUND(COALESCE(TRY_CAST(R.[actual_amount] AS DECIMAL(18,8)), 0), 2) AS [actual_amount],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(CONVERT(NVARCHAR(40), R.[payment_method]))), 40), N''), N'H') AS [payment_method],
      COALESCE(TRY_CAST(R.[delivery_method] AS INT), 0) AS [delivery_method],
      NULLIF(LEFT(LTRIM(RTRIM(R.[delivery_address])), 500), N'') AS [delivery_address],
      COALESCE(TRY_CAST(R.[order_status] AS INT), 1) AS [order_status],
      COALESCE(TRY_CAST(R.[delivery_status] AS INT), 0) AS [delivery_status],
      ISNULL(R.[ext_field], N'{}') AS [ext_field],
      ISNULL(R.[remark], N'') AS [remark],
      COALESCE(TRY_CAST(R.[created_by] AS BIGINT), 0) AS [created_by],
      R.[created_at] AS [created_at],
      TRY_CAST(R.[updated_by] AS BIGINT) AS [updated_by],
      R.[updated_at] AS [updated_at],
      TRY_CAST(R.[deleted_by] AS BIGINT) AS [deleted_by],
      R.[deleted_at] AS [deleted_at],
      CASE WHEN ISNULL(R.[is_deleted], 0) = 0 THEN 0 ELSE 1 END AS [is_deleted],
            ROW_NUMBER() OVER (
        PARTITION BY
          LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4),
          LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4),
          LTRIM(RTRIM(R.[purchase_order_code])),
          LTRIM(RTRIM(R.[supplier_code])),
          CAST(ISNULL(TRY_CAST(R.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS DATE)
        ORDER BY R.[id]
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] R
    OUTER APPLY (
      SELECT MIN(LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3)) AS [tenant_code]
      FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] I
      WHERE NULLIF(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), N'') IS NULL
        AND I.[purchase_order_header_id] = R.[id]
        AND LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))) <> N''
      HAVING COUNT(DISTINCT LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3)) = 1
    ) IT
    WHERE LTRIM(RTRIM(ISNULL(R.[purchase_order_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[supplier_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[plant_code], N''))) <> N''
      AND COALESCE(
        NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''),
        IT.[tenant_code]
      ) <> N''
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
DECLARE @hdr_sap_keys INT = (
  SELECT COUNT(*) FROM (
    SELECT
      LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4) AS [company_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4) AS [plant_code],
      LTRIM(RTRIM(R.[purchase_order_code])) AS [purchase_order_code],
      LTRIM(RTRIM(R.[supplier_code])) AS [supplier_code],
      CAST(ISNULL(TRY_CAST(R.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS DATE) AS [order_day]
    FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] R
    OUTER APPLY (
      SELECT MIN(LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3)) AS [tenant_code]
      FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] I
      WHERE NULLIF(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), N'') IS NULL
        AND I.[purchase_order_header_id] = R.[id]
        AND LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))) <> N''
      HAVING COUNT(DISTINCT LEFT(LTRIM(RTRIM(ISNULL(I.[tenant_code], N''))), 3)) = 1
    ) IT
    WHERE LTRIM(RTRIM(ISNULL(R.[purchase_order_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[supplier_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[plant_code], N''))) <> N''
      AND COALESCE(
        NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3), N''),
        IT.[tenant_code]
      ) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[company_code], N''))) <> N''
      AND LTRIM(RTRIM(ISNULL(R.[culture_code], N''))) <> N''
    GROUP BY
      LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4),
      LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4),
      LTRIM(RTRIM(R.[purchase_order_code])),
      LTRIM(RTRIM(R.[supplier_code])),
      CAST(ISNULL(TRY_CAST(R.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS DATE)
  ) K
);
IF @hdr_source <> @hdr_sap_keys
BEGIN
  DECLARE @hdr_src_msg NVARCHAR(200) = CONCAT(N'主表业务键装入不一致: keys=', @hdr_sap_keys, N', loaded=', @hdr_source);
  THROW 50003, @hdr_src_msg, 1;
END;

DECLARE @hdr_before INT = (
  SELECT COUNT(*) FROM [takt_logistics_procurement_purchase_order_header] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #hdr), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_logistics_procurement_purchase_order_header] AS T
USING (SELECT * FROM #hdr WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code]=S.[tenant_code] AND T.[company_code]=S.[company_code]
 AND LTRIM(RTRIM(T.[plant_code]))=S.[plant_code]
 AND LTRIM(RTRIM(T.[purchase_order_code]))=S.[purchase_order_code]
 AND LTRIM(RTRIM(T.[supplier_code]))=S.[supplier_code]
 AND CAST(T.[order_date] AS DATE)=CAST(S.[order_date] AS DATE)
WHEN MATCHED AND (
  ISNULL(T.[supplier_name1],N'')<>S.[supplier_name1]
  OR ISNULL(T.[purchase_group],N'')<>ISNULL(S.[purchase_group],N'')
  OR ISNULL(T.[purchase_order_type],N'')<>ISNULL(S.[purchase_order_type],N'')
  OR ISNULL(T.[payment_terms],N'')<>ISNULL(S.[payment_terms],N'')
  OR ISNULL(T.[pricing_procedure],N'')<>ISNULL(S.[pricing_procedure],N'')
  OR T.[total_quantity]<>S.[total_quantity] OR T.[total_amount]<>S.[total_amount] OR T.[discount_amount]<>S.[discount_amount]
  OR T.[currency_code]<>S.[currency_code] OR T.[exchange_rate]<>S.[exchange_rate]
  OR ISNULL(T.[tax_code],N'')<>ISNULL(S.[tax_code],N'') OR T.[tax_rate]<>S.[tax_rate]
  OR T.[tax_amount]<>S.[tax_amount] OR T.[actual_amount]<>S.[actual_amount]
  OR ISNULL(T.[payment_method],N'')<>ISNULL(S.[payment_method],N'') OR T.[delivery_method]<>S.[delivery_method]
  OR ISNULL(T.[delivery_address],N'')<>ISNULL(S.[delivery_address],N'')
  OR T.[order_status]<>S.[order_status] OR T.[delivery_status]<>S.[delivery_status]
  OR ISNULL(T.[culture_code],N'')<>ISNULL(S.[culture_code],N'') OR T.[is_deleted]<>S.[is_deleted]

  OR ISNULL(T.[ext_field], N'') <> ISNULL(S.[ext_field], N'')
  OR ISNULL(T.[remark], N'') <> ISNULL(S.[remark], N'')

  OR ISNULL(T.[created_by], 0) <> ISNULL(S.[created_by], 0)
  OR ISNULL(T.[updated_by], 0) <> ISNULL(S.[updated_by], 0)
  OR ISNULL(T.[updated_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[updated_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[deleted_by], 0) <> ISNULL(S.[deleted_by], 0)
  OR ISNULL(T.[deleted_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[deleted_at], CAST('1900-01-01' AS DATETIME))
) THEN UPDATE SET
  T.[supplier_name1]=S.[supplier_name1],
  T.[purchase_group]=S.[purchase_group],
  T.[purchase_order_type]=S.[purchase_order_type],
  T.[payment_terms]=S.[payment_terms],
  T.[pricing_procedure]=S.[pricing_procedure],
  T.[total_quantity]=S.[total_quantity],
  T.[total_amount]=S.[total_amount],
  T.[discount_amount]=S.[discount_amount],
  T.[currency_code]=S.[currency_code],
  T.[exchange_rate]=S.[exchange_rate],
  T.[tax_code]=S.[tax_code],
  T.[tax_rate]=S.[tax_rate],
  T.[tax_amount]=S.[tax_amount],
  T.[actual_amount]=S.[actual_amount],
  T.[payment_method]=S.[payment_method],
  T.[delivery_method]=S.[delivery_method],
  T.[delivery_address]=S.[delivery_address],
  T.[order_status]=S.[order_status],
  T.[delivery_status]=S.[delivery_status],
  T.[culture_code]=S.[culture_code],
  T.[ext_field]=S.[ext_field],
  T.[remark]=S.[remark],
  T.[created_by]=S.[created_by],
  T.[created_at]=S.[created_at],
  T.[updated_by]=S.[updated_by],
  T.[updated_at]=S.[updated_at],
  T.[is_deleted]=S.[is_deleted],
  T.[deleted_by]=S.[deleted_by],
  T.[deleted_at]=S.[deleted_at]
WHEN NOT MATCHED THEN
  INSERT ([id],[plant_code],[purchase_order_code],[supplier_code],[supplier_name1],[order_date],[purchase_group],[purchase_order_type],[payment_terms],[pricing_procedure],[total_quantity],[total_amount],[discount_amount],[currency_code],[exchange_rate],[tax_code],[tax_rate],[tax_amount],[actual_amount],[payment_method],[delivery_method],[delivery_address],[order_status],[delivery_status],[tenant_code],[company_code],[culture_code],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[is_deleted],[deleted_by],[deleted_at])
  VALUES (S.[id],S.[plant_code],S.[purchase_order_code],S.[supplier_code],S.[supplier_name1],S.[order_date],S.[purchase_group],S.[purchase_order_type],S.[payment_terms],S.[pricing_procedure],S.[total_quantity],S.[total_amount],S.[discount_amount],S.[currency_code],S.[exchange_rate],S.[tax_code],S.[tax_rate],S.[tax_amount],S.[actual_amount],S.[payment_method],S.[delivery_method],S.[delivery_address],S.[order_status],S.[delivery_status],S.[tenant_code],S.[company_code],S.[culture_code],S.[ext_field],S.[remark],COALESCE(S.[created_by],@sync_user_id),COALESCE(S.[created_at],@now),S.[updated_by],S.[updated_at],S.[is_deleted],S.[deleted_by],S.[deleted_at])
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[plant_code], INSERTED.[purchase_order_code], INSERTED.[supplier_code]
INTO #hdr_delta (rn, oper_type, id, [plant_code], [purchase_order_code], [supplier_code]);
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
INNER JOIN [takt_logistics_procurement_purchase_order_header] T
  ON T.[tenant_code]=S.[tenant_code] AND T.[company_code]=S.[company_code]
 AND LTRIM(RTRIM(T.[plant_code]))=S.[plant_code]
 AND LTRIM(RTRIM(T.[purchase_order_code]))=S.[purchase_order_code]
 AND LTRIM(RTRIM(T.[supplier_code]))=S.[supplier_code]
 AND CAST(T.[order_date] AS DATE)=CAST(S.[order_date] AS DATE);

UPDATE T SET T.[is_deleted]=1, T.[deleted_by]=@sync_user_id, T.[deleted_at]=@now, T.[updated_by]=@sync_user_id, T.[updated_at]=@now
OUTPUT INSERTED.[id], INSERTED.[plant_code], INSERTED.[purchase_order_code], INSERTED.[supplier_code]
INTO #hdr_soft ([id], [plant_code], [purchase_order_code], [supplier_code])
FROM [takt_logistics_procurement_purchase_order_header] T
WHERE T.[is_deleted]=0
  AND EXISTS (SELECT 1 FROM #hdr S0 WHERE S0.[tenant_code]=T.[tenant_code] AND S0.[company_code]=T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #hdr S WHERE S.[id]=T.[id]);
DECLARE @hdr_delete INT = @@ROWCOUNT;

-- 源库回填：仅当 plant+code 在源主表唯一时才写 purchase_order_header_id（避免同码多供应商/多日期误绑）
UPDATE I
SET I.[purchase_order_header_id] = U.[id]
FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] AS I
INNER JOIN (
  SELECT
    LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4) AS [company_code],
    LEFT(LTRIM(RTRIM(ISNULL(H.[plant_code], N''))), 4) AS [plant_code],
    LTRIM(RTRIM(H.[purchase_order_code])) AS [purchase_order_code],
    MIN(H.[id]) AS [id]
  FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] AS H
  WHERE LTRIM(RTRIM(ISNULL(H.[purchase_order_code], N''))) <> N''
    AND LTRIM(RTRIM(ISNULL(H.[plant_code], N''))) <> N''
  GROUP BY
    LEFT(LTRIM(RTRIM(ISNULL(H.[company_code], N''))), 4),
    LEFT(LTRIM(RTRIM(ISNULL(H.[plant_code], N''))), 4),
    LTRIM(RTRIM(H.[purchase_order_code]))
  HAVING COUNT(*) = 1
) AS U
  ON U.[company_code] = LEFT(LTRIM(RTRIM(ISNULL(I.[company_code], N''))), 4)
 AND U.[plant_code] = LEFT(LTRIM(RTRIM(ISNULL(I.[plant_code], N''))), 4)
 AND U.[purchase_order_code] = LTRIM(RTRIM(I.[purchase_order_code]))
WHERE I.[purchase_order_header_id] IS NULL OR I.[purchase_order_header_id] <> U.[id];

INSERT INTO #item
SELECT S.rn, @base_id+1000000000+S.rn, 0,
  S.[company_code], S.[plant_code], S.[tenant_code], S.[culture_code],
  S.[purchase_order_code], S.[supplier_code], S.[order_date], S.[line_number],
  S.[material_code], S.[material_description], S.[material_specification],
  S.[purchase_condition_code], S.[purchase_condition_line_number],
  S.[supplier_material_code],
  S.[purchase_unit], S.[order_quantity],
  S.[pricing_condition_code], S.[pricing_condition_line_number],
  S.[purchase_request_code], S.[purchase_request_line_number],
  S.[required_arrival_date], S.[actual_arrival_date],
  S.[planned_delivery_time], S.[min_order_quantity],
  S.[received_quantity], S.[received_amount], S.[paid_amount],
  S.[purchase_per_unit], S.[purchase_unit_price],
  S.[discount_rate], S.[discount_amount],
  S.[tax_code],
  S.[tax_included_amount], S.[untaxed_amount], S.[tax_amount], S.[purchase_amount],
  S.[pricing_date],
  S.[gross_weight], S.[net_weight], S.[weight_unit],
  S.[volume], S.[volume_unit],
  S.[profit_center_code],
  S.[delivery_status], S.[is_obsolete],
  S.[ext_field], S.[remark],
  S.[created_by], S.[created_at], S.[updated_by], S.[updated_at], S.[deleted_by], S.[deleted_at], S.[is_deleted]
FROM (
  SELECT N.*, ROW_NUMBER() OVER (
    ORDER BY N.[company_code], N.[plant_code], N.[purchase_order_code], N.[supplier_code], N.[order_date], N.[line_number], N.[material_code]
  ) AS rn
  FROM (
    SELECT
      LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4) AS [company_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4) AS [plant_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[tenant_code], N''))), 3) AS [tenant_code],
      LTRIM(RTRIM(ISNULL(R.[culture_code], N''))) AS [culture_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[purchase_order_code])), 20), N''), N'') AS [purchase_order_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(SH.[supplier_code])), 10), N''), N'') AS [supplier_code],
      ISNULL(TRY_CAST(SH.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS [order_date],
      COALESCE(TRY_CAST(R.[line_number] AS INT), 0) AS [line_number],
      CASE
        WHEN LEN(LTRIM(RTRIM(ISNULL(R.[material_code], N''))))=18 AND LTRIM(RTRIM(R.[material_code])) NOT LIKE '%[^0-9]%'
        THEN RIGHT(LTRIM(RTRIM(R.[material_code])), 10)
        ELSE NULLIF(LEFT(LTRIM(RTRIM(R.[material_code])), 20), N'')
      END AS [material_code],
      LEFT(LTRIM(RTRIM(ISNULL(R.[material_description], N''))), 40) AS [material_description],
      NULLIF(LEFT(LTRIM(RTRIM(R.[material_specification])), 70), N'') AS [material_specification],
      NULLIF(LEFT(LTRIM(RTRIM(R.[purchase_condition_code])), 20), N'') AS [purchase_condition_code],
      TRY_CAST(R.[purchase_condition_line_number] AS INT) AS [purchase_condition_line_number],
      NULLIF(LEFT(LTRIM(RTRIM(R.[supplier_material_code])), 40), N'') AS [supplier_material_code],
      ISNULL(NULLIF(LEFT(LTRIM(RTRIM(R.[purchase_unit])), 20), N''), N'PC') AS [purchase_unit],
      ROUND(COALESCE(TRY_CAST(R.[order_quantity] AS DECIMAL(18,8)), 0), 5) AS [order_quantity],
      NULLIF(LEFT(LTRIM(RTRIM(R.[pricing_condition_code])), 20), N'') AS [pricing_condition_code],
      TRY_CAST(R.[pricing_condition_line_number] AS INT) AS [pricing_condition_line_number],
      NULLIF(LEFT(LTRIM(RTRIM(R.[purchase_request_code])), 20), N'') AS [purchase_request_code],
      TRY_CAST(R.[purchase_request_line_number] AS INT) AS [purchase_request_line_number],
      TRY_CAST(R.[required_arrival_date] AS DATETIME) AS [required_arrival_date],
      TRY_CAST(R.[actual_arrival_date] AS DATETIME) AS [actual_arrival_date],
      COALESCE(TRY_CAST(R.[planned_delivery_time] AS INT), 30) AS [planned_delivery_time],
      COALESCE(TRY_CAST(R.[min_order_quantity] AS INT), 0) AS [min_order_quantity],
      ROUND(COALESCE(TRY_CAST(R.[received_quantity] AS DECIMAL(18,8)), 0), 5) AS [received_quantity],
      ROUND(COALESCE(TRY_CAST(R.[received_amount] AS DECIMAL(18,8)), 0), 2) AS [received_amount],
      ROUND(COALESCE(TRY_CAST(R.[paid_amount] AS DECIMAL(18,8)), 0), 2) AS [paid_amount],
      COALESCE(TRY_CAST(R.[purchase_per_unit] AS INT), 1000) AS [purchase_per_unit],
      ROUND(COALESCE(TRY_CAST(R.[purchase_unit_price] AS DECIMAL(18,8)), 0), 5) AS [purchase_unit_price],
      ROUND(COALESCE(TRY_CAST(R.[discount_rate] AS DECIMAL(18,8)), 0), 2) AS [discount_rate],
      ROUND(COALESCE(TRY_CAST(R.[discount_amount] AS DECIMAL(18,8)), 0), 5) AS [discount_amount],
      NULLIF(LEFT(LTRIM(RTRIM(R.[tax_code])), 4), N'') AS [tax_code],
      ROUND(COALESCE(TRY_CAST(R.[tax_included_amount] AS DECIMAL(18,8)), 0), 5) AS [tax_included_amount],
      ROUND(COALESCE(TRY_CAST(R.[untaxed_amount] AS DECIMAL(18,8)), 0), 5) AS [untaxed_amount],
      ROUND(COALESCE(TRY_CAST(R.[tax_amount] AS DECIMAL(18,8)), 0), 5) AS [tax_amount],
      ROUND(COALESCE(TRY_CAST(R.[purchase_amount] AS DECIMAL(18,8)), 0), 5) AS [purchase_amount],
      TRY_CAST(R.[pricing_date] AS DATETIME) AS [pricing_date],
      ROUND(TRY_CAST(R.[gross_weight] AS DECIMAL(18,12)), 10) AS [gross_weight],
      ROUND(TRY_CAST(R.[net_weight] AS DECIMAL(18,12)), 10) AS [net_weight],
      NULLIF(LEFT(LTRIM(RTRIM(R.[weight_unit])), 3), N'') AS [weight_unit],
      ROUND(TRY_CAST(R.[volume] AS DECIMAL(18,12)), 10) AS [volume],
      NULLIF(LEFT(LTRIM(RTRIM(R.[volume_unit])), 3), N'') AS [volume_unit],
      NULLIF(LEFT(LTRIM(RTRIM(R.[profit_center_code])), 4), N'') AS [profit_center_code],
      COALESCE(TRY_CAST(R.[delivery_status] AS INT), 0) AS [delivery_status],
      ISNULL(TRY_CAST(R.[is_obsolete] AS INT), 0) AS [is_obsolete],
      ISNULL(R.[ext_field], N'{}') AS [ext_field],
      ISNULL(R.[remark], N'') AS [remark],
      COALESCE(TRY_CAST(R.[created_by] AS BIGINT), 0) AS [created_by],
      R.[created_at] AS [created_at],
      TRY_CAST(R.[updated_by] AS BIGINT) AS [updated_by],
      R.[updated_at] AS [updated_at],
      TRY_CAST(R.[deleted_by] AS BIGINT) AS [deleted_by],
      R.[deleted_at] AS [deleted_at],
      CASE WHEN ISNULL(R.[is_deleted], 0)=0 THEN 0 ELSE 1 END AS [is_deleted],
      ROW_NUMBER() OVER (
        PARTITION BY
          LEFT(LTRIM(RTRIM(ISNULL(R.[company_code], N''))), 4),
          LEFT(LTRIM(RTRIM(ISNULL(R.[plant_code], N''))), 4),
          LTRIM(RTRIM(R.[purchase_order_code])),
          LTRIM(RTRIM(SH.[supplier_code])),
          CAST(ISNULL(TRY_CAST(SH.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS DATE),
          COALESCE(TRY_CAST(R.[line_number] AS INT), 0),
          CASE
            WHEN LEN(LTRIM(RTRIM(ISNULL(R.[material_code], N''))))=18 AND LTRIM(RTRIM(R.[material_code])) NOT LIKE '%[^0-9]%'
            THEN RIGHT(LTRIM(RTRIM(R.[material_code])), 10)
            ELSE ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[material_code], N''))), 20), N''), N'')
          END
        ORDER BY COALESCE(TRY_CAST(R.[line_number] AS INT), 0)
      ) AS dup_rn
    FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] R
    INNER JOIN [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] SH
      ON SH.[id]=R.[purchase_order_header_id]
    WHERE LTRIM(RTRIM(ISNULL(R.[purchase_order_code], N'')))<>N''
      AND COALESCE(TRY_CAST(R.[line_number] AS INT), 0)>0
      AND LTRIM(RTRIM(ISNULL(R.[plant_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(SH.[supplier_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(R.[tenant_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(R.[company_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(R.[culture_code], N'')))<>N''
  ) N
  WHERE N.dup_rn=1
) S
WHERE @batch_size=0 OR S.rn<=@batch_size;

UPDATE I SET I.[purchase_order_header_id]=H.[id], I.[id]=COALESCE(T.[id], I.[id]), I.[plant_code]=H.[plant_code]
FROM #item I
INNER JOIN #hdr H
  ON H.[company_code]=I.[company_code]
 AND H.[plant_code]=I.[plant_code]
 AND H.[purchase_order_code]=I.[purchase_order_code]
 AND H.[supplier_code]=I.[supplier_code]
 AND CAST(H.[order_date] AS DATE)=CAST(I.[order_date] AS DATE)
LEFT JOIN [takt_logistics_procurement_purchase_order_line] T
  ON T.[tenant_code]=I.[tenant_code] AND T.[company_code]=I.[company_code]
 AND T.[purchase_order_header_id]=H.[id] AND T.[line_number]=I.[line_number]
 AND ISNULL(T.[material_code],N'')=ISNULL(I.[material_code],N'');

DECLARE @item_source INT = (SELECT COUNT(*) FROM #item WHERE [purchase_order_header_id]<>0);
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
DECLARE @item_sap_keys INT = (
  SELECT COUNT(*) FROM (
    SELECT
      LTRIM(RTRIM(R.[purchase_order_code])) AS [purchase_order_code],
      LTRIM(RTRIM(SH.[supplier_code])) AS [supplier_code],
      CAST(ISNULL(TRY_CAST(SH.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS DATE) AS [order_day],
      COALESCE(TRY_CAST(R.[line_number] AS INT),0) AS [line_number],
      CASE
        WHEN LEN(LTRIM(RTRIM(ISNULL(R.[material_code], N''))))=18 AND LTRIM(RTRIM(R.[material_code])) NOT LIKE '%[^0-9]%'
        THEN RIGHT(LTRIM(RTRIM(R.[material_code])), 10)
        ELSE ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[material_code], N''))), 20), N''), N'')
      END AS [material_code]
    FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line] R
    INNER JOIN [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header] SH ON SH.[id]=R.[purchase_order_header_id]
    WHERE LTRIM(RTRIM(ISNULL(R.[purchase_order_code], N'')))<>N''
      AND COALESCE(TRY_CAST(R.[line_number] AS INT),0)>0
      AND LTRIM(RTRIM(ISNULL(R.[plant_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(SH.[supplier_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(R.[tenant_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(R.[company_code], N'')))<>N''
      AND LTRIM(RTRIM(ISNULL(R.[culture_code], N'')))<>N''
    GROUP BY
      LTRIM(RTRIM(R.[purchase_order_code])),
      LTRIM(RTRIM(SH.[supplier_code])),
      CAST(ISNULL(TRY_CAST(SH.[order_date] AS DATETIME), CAST(CONVERT(DATE, @now) AS DATETIME)) AS DATE),
      COALESCE(TRY_CAST(R.[line_number] AS INT),0),
      CASE
        WHEN LEN(LTRIM(RTRIM(ISNULL(R.[material_code], N''))))=18 AND LTRIM(RTRIM(R.[material_code])) NOT LIKE '%[^0-9]%'
        THEN RIGHT(LTRIM(RTRIM(R.[material_code])), 10)
        ELSE ISNULL(NULLIF(LEFT(LTRIM(RTRIM(ISNULL(R.[material_code], N''))), 20), N''), N'')
      END
  ) K
);
IF @item_source <> @item_sap_keys
BEGIN
  DECLARE @item_src_msg NVARCHAR(200) = CONCAT(N'明细业务键装入不一致: keys=', @item_sap_keys, N', loaded=', @item_source);
  THROW 50003, @item_src_msg, 1;
END;
DELETE FROM #item WHERE [purchase_order_header_id]=0;

DECLARE @item_before INT = (
  SELECT COUNT(*) FROM [takt_logistics_procurement_purchase_order_line] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);

-- 先回填目标明细外键（工厂+订单号在主表唯一），再同步
SET @dml_n = 1;
WHILE @dml_n > 0
BEGIN
  UPDATE TOP (@apply_chunk) I
  SET I.[purchase_order_header_id] = U.[id], I.[updated_by] = @sync_user_id, I.[updated_at] = @now
  FROM [takt_logistics_procurement_purchase_order_line] AS I
  INNER JOIN (
    SELECT
      H.[tenant_code], H.[company_code],
      LTRIM(RTRIM(H.[plant_code])) AS [plant_code],
      LTRIM(RTRIM(H.[purchase_order_code])) AS [purchase_order_code],
      MIN(H.[id]) AS [id]
    FROM [takt_logistics_procurement_purchase_order_header] AS H
    WHERE H.[is_deleted] = 0
    GROUP BY H.[tenant_code], H.[company_code], LTRIM(RTRIM(H.[plant_code])), LTRIM(RTRIM(H.[purchase_order_code]))
    HAVING COUNT(*) = 1
  ) AS U
    ON U.[tenant_code] = I.[tenant_code]
   AND U.[company_code] = I.[company_code]
   AND U.[plant_code] = LTRIM(RTRIM(I.[plant_code]))
   AND U.[purchase_order_code] = LTRIM(RTRIM(I.[purchase_order_code]))
  WHERE I.[is_deleted] = 0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code] = I.[tenant_code] AND S.[company_code] = I.[company_code])
    AND (I.[purchase_order_header_id] IS NULL OR I.[purchase_order_header_id] <> U.[id]);
  SET @dml_n = @@ROWCOUNT;
END

SET @merge_from_rn = 1;
SET @merge_max_rn = ISNULL((SELECT MAX([rn]) FROM #item), 0);
WHILE @merge_from_rn <= @merge_max_rn
BEGIN
  SET @merge_to_rn = @merge_from_rn + @apply_chunk - 1;
MERGE [takt_logistics_procurement_purchase_order_line] AS T
USING (SELECT * FROM #item WHERE [rn] >= @merge_from_rn AND [rn] <= @merge_to_rn) AS S
ON T.[tenant_code]=S.[tenant_code] AND T.[company_code]=S.[company_code]
 AND T.[purchase_order_header_id]=S.[purchase_order_header_id] AND T.[line_number]=S.[line_number]
 AND ISNULL(T.[material_code],N'')=ISNULL(S.[material_code],N'')
WHEN MATCHED AND (
  ISNULL(T.[material_description],N'')<>S.[material_description]
  OR ISNULL(T.[material_specification],N'')<>ISNULL(S.[material_specification],N'')
  OR ISNULL(T.[purchase_condition_code],N'')<>ISNULL(S.[purchase_condition_code],N'')
  OR ISNULL(T.[purchase_condition_line_number],-1)<>ISNULL(S.[purchase_condition_line_number],-1)
  OR ISNULL(T.[supplier_material_code],N'')<>ISNULL(S.[supplier_material_code],N'')
  OR T.[purchase_unit]<>S.[purchase_unit]
  OR T.[order_quantity]<>S.[order_quantity]
  OR ISNULL(T.[pricing_condition_code],N'')<>ISNULL(S.[pricing_condition_code],N'')
  OR ISNULL(T.[pricing_condition_line_number],-1)<>ISNULL(S.[pricing_condition_line_number],-1)
  OR ISNULL(T.[purchase_request_code],N'')<>ISNULL(S.[purchase_request_code],N'')
  OR ISNULL(T.[purchase_request_line_number],-1)<>ISNULL(S.[purchase_request_line_number],-1)
  OR ISNULL(T.[required_arrival_date],CAST('1900-01-01' AS DATETIME))<>ISNULL(S.[required_arrival_date],CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[actual_arrival_date],CAST('1900-01-01' AS DATETIME))<>ISNULL(S.[actual_arrival_date],CAST('1900-01-01' AS DATETIME))
  OR T.[planned_delivery_time]<>S.[planned_delivery_time] OR T.[min_order_quantity]<>S.[min_order_quantity]
  OR T.[received_quantity]<>S.[received_quantity] OR T.[received_amount]<>S.[received_amount] OR T.[paid_amount]<>S.[paid_amount]
  OR T.[purchase_per_unit]<>S.[purchase_per_unit] OR T.[purchase_unit_price]<>S.[purchase_unit_price]
  OR T.[discount_rate]<>S.[discount_rate] OR T.[discount_amount]<>S.[discount_amount]
  OR ISNULL(T.[tax_code],N'')<>ISNULL(S.[tax_code],N'')
  OR T.[tax_included_amount]<>S.[tax_included_amount] OR T.[untaxed_amount]<>S.[untaxed_amount]
  OR T.[tax_amount]<>S.[tax_amount] OR T.[purchase_amount]<>S.[purchase_amount]
  OR ISNULL(T.[pricing_date],CAST('1900-01-01' AS DATETIME))<>ISNULL(S.[pricing_date],CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[gross_weight],-1)<>ISNULL(S.[gross_weight],-1)
  OR ISNULL(T.[net_weight],-1)<>ISNULL(S.[net_weight],-1)
  OR ISNULL(T.[weight_unit],N'')<>ISNULL(S.[weight_unit],N'')
  OR ISNULL(T.[volume],-1)<>ISNULL(S.[volume],-1)
  OR ISNULL(T.[volume_unit],N'')<>ISNULL(S.[volume_unit],N'')
  OR ISNULL(T.[profit_center_code],N'')<>ISNULL(S.[profit_center_code],N'')
  OR T.[delivery_status]<>S.[delivery_status] OR T.[is_obsolete]<>S.[is_obsolete]
  OR ISNULL(T.[plant_code],N'')<>S.[plant_code] OR ISNULL(T.[culture_code],N'')<>ISNULL(S.[culture_code],N'')
  OR T.[is_deleted]<>S.[is_deleted]

  OR ISNULL(T.[ext_field], N'') <> ISNULL(S.[ext_field], N'')
  OR ISNULL(T.[remark], N'') <> ISNULL(S.[remark], N'')

  OR ISNULL(T.[created_by], 0) <> ISNULL(S.[created_by], 0)
  OR ISNULL(T.[updated_by], 0) <> ISNULL(S.[updated_by], 0)
  OR ISNULL(T.[updated_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[updated_at], CAST('1900-01-01' AS DATETIME))
  OR ISNULL(T.[deleted_by], 0) <> ISNULL(S.[deleted_by], 0)
  OR ISNULL(T.[deleted_at], CAST('1900-01-01' AS DATETIME)) <> ISNULL(S.[deleted_at], CAST('1900-01-01' AS DATETIME))
) THEN UPDATE SET
  T.[purchase_order_code]=S.[purchase_order_code],
  T.[material_code]=S.[material_code],
  T.[material_description]=S.[material_description],
  T.[material_specification]=S.[material_specification],
  T.[purchase_condition_code]=S.[purchase_condition_code],
  T.[purchase_condition_line_number]=S.[purchase_condition_line_number],
  T.[supplier_material_code]=S.[supplier_material_code],
  T.[purchase_unit]=S.[purchase_unit],
  T.[order_quantity]=S.[order_quantity],
  T.[pricing_condition_code]=S.[pricing_condition_code],
  T.[pricing_condition_line_number]=S.[pricing_condition_line_number],
  T.[purchase_request_code]=S.[purchase_request_code],
  T.[purchase_request_line_number]=S.[purchase_request_line_number],
  T.[required_arrival_date]=S.[required_arrival_date],
  T.[actual_arrival_date]=S.[actual_arrival_date],
  T.[planned_delivery_time]=S.[planned_delivery_time],
  T.[min_order_quantity]=S.[min_order_quantity],
  T.[received_quantity]=S.[received_quantity],
  T.[received_amount]=S.[received_amount],
  T.[paid_amount]=S.[paid_amount],
  T.[purchase_per_unit]=S.[purchase_per_unit],
  T.[purchase_unit_price]=S.[purchase_unit_price],
  T.[discount_rate]=S.[discount_rate],
  T.[discount_amount]=S.[discount_amount],
  T.[tax_code]=S.[tax_code],
  T.[tax_included_amount]=S.[tax_included_amount],
  T.[untaxed_amount]=S.[untaxed_amount],
  T.[tax_amount]=S.[tax_amount],
  T.[purchase_amount]=S.[purchase_amount],
  T.[pricing_date]=S.[pricing_date],
  T.[gross_weight]=S.[gross_weight],
  T.[net_weight]=S.[net_weight],
  T.[weight_unit]=S.[weight_unit],
  T.[volume]=S.[volume],
  T.[volume_unit]=S.[volume_unit],
  T.[profit_center_code]=S.[profit_center_code],
  T.[delivery_status]=S.[delivery_status],
  T.[is_obsolete]=S.[is_obsolete],
  T.[plant_code]=S.[plant_code],
  T.[culture_code]=S.[culture_code],
  T.[ext_field]=S.[ext_field],
  T.[remark]=S.[remark],
  T.[created_by]=S.[created_by],
  T.[created_at]=S.[created_at],
  T.[updated_by]=S.[updated_by],
  T.[updated_at]=S.[updated_at],
  T.[is_deleted]=S.[is_deleted],
  T.[deleted_by]=S.[deleted_by],
  T.[deleted_at]=S.[deleted_at]
WHEN NOT MATCHED THEN
  INSERT ([id],[purchase_order_header_id],[plant_code],[purchase_order_code],[line_number],[material_code],[material_description],[material_specification],[purchase_condition_code],[purchase_condition_line_number],[supplier_material_code],[purchase_unit],[order_quantity],[pricing_condition_code],[pricing_condition_line_number],[purchase_request_code],[purchase_request_line_number],[required_arrival_date],[actual_arrival_date],[planned_delivery_time],[min_order_quantity],[received_quantity],[received_amount],[paid_amount],[purchase_per_unit],[purchase_unit_price],[discount_rate],[discount_amount],[tax_code],[tax_included_amount],[untaxed_amount],[tax_amount],[purchase_amount],[pricing_date],[gross_weight],[net_weight],[weight_unit],[volume],[volume_unit],[profit_center_code],[delivery_status],[is_obsolete],[tenant_code],[company_code],[culture_code],[ext_field],[remark],[created_by],[created_at],[updated_by],[updated_at],[is_deleted],[deleted_by],[deleted_at])
  VALUES (S.[id],S.[purchase_order_header_id],S.[plant_code],S.[purchase_order_code],S.[line_number],S.[material_code],S.[material_description],S.[material_specification],S.[purchase_condition_code],S.[purchase_condition_line_number],S.[supplier_material_code],S.[purchase_unit],S.[order_quantity],S.[pricing_condition_code],S.[pricing_condition_line_number],S.[purchase_request_code],S.[purchase_request_line_number],S.[required_arrival_date],S.[actual_arrival_date],S.[planned_delivery_time],S.[min_order_quantity],S.[received_quantity],S.[received_amount],S.[paid_amount],S.[purchase_per_unit],S.[purchase_unit_price],S.[discount_rate],S.[discount_amount],S.[tax_code],S.[tax_included_amount],S.[untaxed_amount],S.[tax_amount],S.[purchase_amount],S.[pricing_date],S.[gross_weight],S.[net_weight],S.[weight_unit],S.[volume],S.[volume_unit],S.[profit_center_code],S.[delivery_status],S.[is_obsolete],S.[tenant_code],S.[company_code],S.[culture_code],S.[ext_field],S.[remark],COALESCE(S.[created_by],@sync_user_id),COALESCE(S.[created_at],@now),S.[updated_by],S.[updated_at],S.[is_deleted],S.[deleted_by],S.[deleted_at])
OUTPUT S.rn, $action, INSERTED.[id], INSERTED.[purchase_order_code], INSERTED.[line_number]
INTO #item_delta (rn, oper_type, id, [purchase_order_code], [line_number]);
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

UPDATE I SET I.[id]=T.[id]
FROM #item I
INNER JOIN [takt_logistics_procurement_purchase_order_line] T
  ON T.[tenant_code]=I.[tenant_code] AND T.[company_code]=I.[company_code]
 AND T.[purchase_order_header_id]=I.[purchase_order_header_id] AND T.[line_number]=I.[line_number]
 AND ISNULL(T.[material_code],N'')=ISNULL(I.[material_code],N'');

UPDATE T SET T.[is_deleted]=1, T.[deleted_by]=@sync_user_id, T.[deleted_at]=@now, T.[updated_by]=@sync_user_id, T.[updated_at]=@now
OUTPUT INSERTED.[id], INSERTED.[purchase_order_code], INSERTED.[line_number]
INTO #item_soft ([id], [purchase_order_code], [line_number])
FROM [takt_logistics_procurement_purchase_order_line] T
WHERE T.[is_deleted]=0
  AND EXISTS (SELECT 1 FROM #item S0 WHERE S0.[tenant_code]=T.[tenant_code] AND S0.[company_code]=T.[company_code])
  AND NOT EXISTS (SELECT 1 FROM #item S WHERE S.[id]=T.[id]);
DECLARE @item_delete INT = @@ROWCOUNT;

DECLARE @hdr_source_active INT = (SELECT COUNT(*) FROM #hdr WHERE [is_deleted]=0);
DECLARE @item_source_active INT = (SELECT COUNT(*) FROM #item WHERE [is_deleted]=0);
DECLARE @hdr_after INT = (
  SELECT COUNT(*)
  FROM [takt_logistics_procurement_purchase_order_header] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
DECLARE @item_after INT = (
  SELECT COUNT(*)
  FROM [takt_logistics_procurement_purchase_order_line] T
  WHERE T.[is_deleted]=0
    AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code])
);
IF @hdr_after <> @hdr_source_active BEGIN DECLARE @hdr_cnt NVARCHAR(200)=CONCAT(N'主表有效行数不一致: source=',@hdr_source_active,N', active=',@hdr_after); THROW 50002,@hdr_cnt,1; END;
IF @item_after <> @item_source_active BEGIN DECLARE @item_cnt NVARCHAR(200)=CONCAT(N'明细有效行数不一致: source=',@item_source_active,N', active=',@item_after); THROW 50002,@item_cnt,1; END;

DECLARE @hdr_ins INT=(SELECT COUNT(*) FROM #hdr_delta WHERE oper_type=N'INSERT');
DECLARE @hdr_upd INT=(SELECT COUNT(*) FROM #hdr_delta WHERE oper_type=N'UPDATE');
DECLARE @hdr_unchanged INT=@hdr_source-@hdr_ins-@hdr_upd;
DECLARE @item_ins INT=(SELECT COUNT(*) FROM #item_delta WHERE oper_type=N'INSERT');
DECLARE @item_upd INT=(SELECT COUNT(*) FROM #item_delta WHERE oper_type=N'UPDATE');
DECLARE @item_unchanged INT=@item_source-@item_ins-@item_upd;

DECLARE @hdr_soft_keys NVARCHAR(MAX)=N'';
SELECT @hdr_soft_keys=STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)),N'|',ISNULL([plant_code],N''),N'/',ISNULL([purchase_order_code],N''),N'/',ISNULL([supplier_code],N'')) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #hdr_soft ORDER BY [id]) SoftSample;
SET @hdr_soft_keys=ISNULL(@hdr_soft_keys,N'');
IF @hdr_delete>100 SET @hdr_soft_keys=CONCAT(@hdr_soft_keys,N'; ...(+',CAST(@hdr_delete-100 AS NVARCHAR(20)),N')');

DECLARE @item_soft_keys NVARCHAR(MAX)=N'';
SELECT @item_soft_keys=STRING_AGG(CAST(CONCAT(CAST([id] AS NVARCHAR(30)),N'|',ISNULL([purchase_order_code],N''),N'/',CAST([line_number] AS NVARCHAR(20))) AS NVARCHAR(MAX)), N'; ')
FROM (SELECT TOP (100) * FROM #item_soft ORDER BY [id]) SoftSample;
SET @item_soft_keys=ISNULL(@item_soft_keys,N'');
IF @item_delete>100 SET @item_soft_keys=CONCAT(@item_soft_keys,N'; ...(+',CAST(@item_delete-100 AS NVARCHAR(20)),N')');

DECLARE @hdr_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_header]);
DECLARE @item_sap_raw INT = (SELECT COUNT(*) FROM [{{SourceDatabase}}].[dbo].[takt_logistics_procurement_purchase_order_line]);
DECLARE @hdr_physical INT = (SELECT COUNT(*) FROM [takt_logistics_procurement_purchase_order_header] T WHERE EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code]));
DECLARE @item_physical INT = (SELECT COUNT(*) FROM [takt_logistics_procurement_purchase_order_line] T WHERE EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code]));
DECLARE @hdr_soft_total INT = (SELECT COUNT(*) FROM [takt_logistics_procurement_purchase_order_header] T WHERE T.[is_deleted]=1 AND EXISTS (SELECT 1 FROM #hdr S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code]));
DECLARE @item_soft_total INT = (SELECT COUNT(*) FROM [takt_logistics_procurement_purchase_order_line] T WHERE T.[is_deleted]=1 AND EXISTS (SELECT 1 FROM #item S WHERE S.[tenant_code]=T.[tenant_code] AND S.[company_code]=T.[company_code]));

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
