-- ========================================
-- 项目名称：节拍智控·TaktWise
-- 文件名称：fix_master_detail_fk_ids.sql
-- 功能描述：按业务编码回填主子表外键 Id（目标租户库内执行）
--   1) SalesConditionHeader → Line → ScaleQuantity / ScaleValue
--   2) SalesBillingHeader → Line
--   3) SalesOrderHeader → Line
--   4) PurchaseConditionHeader → Line → ScaleQuantity / ScaleValue
--   5) PurchaseInvoiceHeader → Line
--   6) PurchaseOrderHeader → Line
--   7) MaterialDocumentHeader → Line
-- 匹配键对齐 sync_sp / sync_pup / sync_sd_billing / sync_so / sync_pur_miro / sync_po / sync_mat_doc
-- 版权信息：Copyright (c) 2026 Takt  All rights reserved.
-- ========================================

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @n INT;

BEGIN TRAN;

-- ----------------------------------------
-- 1. 销售条件：Item.sales_condition_header_id
--    键：tenant + company + plant + sales_condition_code
-- ----------------------------------------
UPDATE I
SET I.[sales_condition_header_id] = H.[id]
FROM [dbo].[takt_logistics_sales_condition_line] AS I
INNER JOIN [dbo].[takt_logistics_sales_condition_header] AS H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND LTRIM(RTRIM(H.[plant_code])) = LTRIM(RTRIM(I.[plant_code]))
 AND LTRIM(RTRIM(H.[sales_condition_code])) = LTRIM(RTRIM(I.[sales_condition_code]))
 AND H.[is_deleted] = 0
WHERE I.[is_deleted] = 0
  AND (I.[sales_condition_header_id] IS NULL OR I.[sales_condition_header_id] <> H.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[SALES_CONDITION] item.sales_condition_header_id updated rows = ', @n);

-- ScaleQuantity.sales_condition_line_id
-- 键：tenant + company + plant + code + seq
UPDATE Q
SET Q.[sales_condition_line_id] = I.[id]
FROM [dbo].[takt_logistics_sales_condition_scale_quantity] AS Q
INNER JOIN [dbo].[takt_logistics_sales_condition_line] AS I
  ON I.[tenant_code] = Q.[tenant_code]
 AND I.[company_code] = Q.[company_code]
 AND LTRIM(RTRIM(I.[plant_code])) = LTRIM(RTRIM(Q.[plant_code]))
 AND LTRIM(RTRIM(I.[sales_condition_code])) = LTRIM(RTRIM(Q.[sales_condition_code]))
 AND I.[sales_condition_seq] = Q.[sales_condition_seq]
 AND I.[is_deleted] = 0
WHERE Q.[is_deleted] = 0
  AND (Q.[sales_condition_line_id] IS NULL OR Q.[sales_condition_line_id] <> I.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[SALES_CONDITION] scale_quantity.sales_condition_line_id updated rows = ', @n);

-- ScaleValue.sales_condition_line_id
UPDATE V
SET V.[sales_condition_line_id] = I.[id]
FROM [dbo].[takt_logistics_sales_condition_scale_value] AS V
INNER JOIN [dbo].[takt_logistics_sales_condition_line] AS I
  ON I.[tenant_code] = V.[tenant_code]
 AND I.[company_code] = V.[company_code]
 AND LTRIM(RTRIM(I.[plant_code])) = LTRIM(RTRIM(V.[plant_code]))
 AND LTRIM(RTRIM(I.[sales_condition_code])) = LTRIM(RTRIM(V.[sales_condition_code]))
 AND I.[sales_condition_seq] = V.[sales_condition_seq]
 AND I.[is_deleted] = 0
WHERE V.[is_deleted] = 0
  AND (V.[sales_condition_line_id] IS NULL OR V.[sales_condition_line_id] <> I.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[SALES_CONDITION] scale_value.sales_condition_line_id updated rows = ', @n);

-- ----------------------------------------
-- 2. 销售发票：Item.sales_billing_header_id
--    键：tenant + company + billing_document_code
-- ----------------------------------------
UPDATE I
SET I.[sales_billing_header_id] = H.[id]
FROM [dbo].[takt_logistics_sales_billing_line] AS I
INNER JOIN [dbo].[takt_logistics_sales_billing_header] AS H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND LTRIM(RTRIM(H.[billing_document_code])) = LTRIM(RTRIM(I.[billing_document_code]))
 AND H.[is_deleted] = 0
WHERE I.[is_deleted] = 0
  AND (I.[sales_billing_header_id] IS NULL OR I.[sales_billing_header_id] <> H.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[SI] item.sales_billing_header_id updated rows = ', @n);

-- ----------------------------------------
-- 3. 销售订单：Item.sales_order_header_id
--    键：tenant + company + plant + sales_order_code
-- ----------------------------------------
UPDATE I
SET I.[sales_order_header_id] = H.[id]
FROM [dbo].[takt_logistics_sales_order_line] AS I
INNER JOIN [dbo].[takt_logistics_sales_order_header] AS H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND LTRIM(RTRIM(H.[plant_code])) = LTRIM(RTRIM(I.[plant_code]))
 AND LTRIM(RTRIM(H.[sales_order_code])) = LTRIM(RTRIM(I.[sales_order_code]))
 AND H.[is_deleted] = 0
WHERE I.[is_deleted] = 0
  AND (I.[sales_order_header_id] IS NULL OR I.[sales_order_header_id] <> H.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[SO] item.sales_order_header_id updated rows = ', @n);

-- ----------------------------------------
-- 4. 采购条件：Item.purchase_condition_header_id
--    键：tenant + company + plant + purchase_condition_code
-- ----------------------------------------
UPDATE I
SET I.[purchase_condition_header_id] = H.[id]
FROM [dbo].[takt_logistics_procurement_purchase_condition_line] AS I
INNER JOIN [dbo].[takt_logistics_procurement_purchase_condition_header] AS H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND LTRIM(RTRIM(H.[plant_code])) = LTRIM(RTRIM(I.[plant_code]))
 AND LTRIM(RTRIM(H.[purchase_condition_code])) = LTRIM(RTRIM(I.[purchase_condition_code]))
 AND H.[is_deleted] = 0
WHERE I.[is_deleted] = 0
  AND (I.[purchase_condition_header_id] IS NULL OR I.[purchase_condition_header_id] <> H.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[PURCHASE_CONDITION] item.purchase_condition_header_id updated rows = ', @n);

UPDATE Q
SET Q.[purchase_condition_line_id] = I.[id]
FROM [dbo].[takt_logistics_procurement_purchase_condition_scale_quantity] AS Q
INNER JOIN [dbo].[takt_logistics_procurement_purchase_condition_line] AS I
  ON I.[tenant_code] = Q.[tenant_code]
 AND I.[company_code] = Q.[company_code]
 AND LTRIM(RTRIM(I.[plant_code])) = LTRIM(RTRIM(Q.[plant_code]))
 AND LTRIM(RTRIM(I.[purchase_condition_code])) = LTRIM(RTRIM(Q.[purchase_condition_code]))
 AND I.[purchase_condition_seq] = Q.[purchase_condition_seq]
 AND I.[is_deleted] = 0
WHERE Q.[is_deleted] = 0
  AND (Q.[purchase_condition_line_id] IS NULL OR Q.[purchase_condition_line_id] <> I.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[PURCHASE_CONDITION] scale_quantity.purchase_condition_line_id updated rows = ', @n);

UPDATE V
SET V.[purchase_condition_line_id] = I.[id]
FROM [dbo].[takt_logistics_procurement_purchase_condition_scale_value] AS V
INNER JOIN [dbo].[takt_logistics_procurement_purchase_condition_line] AS I
  ON I.[tenant_code] = V.[tenant_code]
 AND I.[company_code] = V.[company_code]
 AND LTRIM(RTRIM(I.[plant_code])) = LTRIM(RTRIM(V.[plant_code]))
 AND LTRIM(RTRIM(I.[purchase_condition_code])) = LTRIM(RTRIM(V.[purchase_condition_code]))
 AND I.[purchase_condition_seq] = V.[purchase_condition_seq]
 AND I.[is_deleted] = 0
WHERE V.[is_deleted] = 0
  AND (V.[purchase_condition_line_id] IS NULL OR V.[purchase_condition_line_id] <> I.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[PURCHASE_CONDITION] scale_value.purchase_condition_line_id updated rows = ', @n);

-- ----------------------------------------
-- 5. 采购发票：Item.purchase_invoice_header_id
--    键：tenant + company + purchase_invoice_code
--    说明：明细无 fiscal_year；同码跨年时可能歧义（与 sync_pur_miro 一致）
-- ----------------------------------------
UPDATE I
SET I.[purchase_invoice_header_id] = H.[id]
FROM [dbo].[takt_logistics_procurement_purchase_invoice_line] AS I
INNER JOIN [dbo].[takt_logistics_procurement_purchase_invoice_header] AS H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND LTRIM(RTRIM(H.[purchase_invoice_code])) = LTRIM(RTRIM(I.[purchase_invoice_code]))
 AND H.[is_deleted] = 0
WHERE I.[is_deleted] = 0
  AND (I.[purchase_invoice_header_id] IS NULL OR I.[purchase_invoice_header_id] <> H.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[PI] item.purchase_invoice_header_id updated rows = ', @n);

-- ----------------------------------------
-- 6. 采购订单：Item.purchase_order_header_id
--    键：tenant + company + plant + purchase_order_code
-- ----------------------------------------
UPDATE I
SET I.[purchase_order_header_id] = H.[id]
FROM [dbo].[takt_logistics_procurement_purchase_order_line] AS I
INNER JOIN [dbo].[takt_logistics_procurement_purchase_order_header] AS H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND LTRIM(RTRIM(H.[plant_code])) = LTRIM(RTRIM(I.[plant_code]))
 AND LTRIM(RTRIM(H.[purchase_order_code])) = LTRIM(RTRIM(I.[purchase_order_code]))
 AND H.[is_deleted] = 0
WHERE I.[is_deleted] = 0
  AND (I.[purchase_order_header_id] IS NULL OR I.[purchase_order_header_id] <> H.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[PO] item.purchase_order_header_id updated rows = ', @n);

-- ----------------------------------------
-- 7. 物料凭证：Item.material_document_header_id
--    键：tenant + company + material_document_code
--      + 明细 fiscal_year = 主表 material_document_year（明细年为空时仅按码匹配）
-- ----------------------------------------
UPDATE I
SET I.[material_document_header_id] = H.[id]
FROM [dbo].[takt_logistics_materials_material_document_line] AS I
INNER JOIN [dbo].[takt_logistics_materials_material_document_header] AS H
  ON H.[tenant_code] = I.[tenant_code]
 AND H.[company_code] = I.[company_code]
 AND LTRIM(RTRIM(H.[material_document_code])) = LTRIM(RTRIM(I.[material_document_code]))
 AND (
       NULLIF(LTRIM(RTRIM(ISNULL(I.[fiscal_year], N''))), N'') IS NULL
       OR LTRIM(RTRIM(I.[fiscal_year])) = LTRIM(RTRIM(H.[material_document_year]))
     )
 AND H.[is_deleted] = 0
WHERE I.[is_deleted] = 0
  AND (I.[material_document_header_id] IS NULL OR I.[material_document_header_id] <> H.[id]);
SET @n = @@ROWCOUNT;
PRINT CONCAT(N'[MD] item.material_document_header_id updated rows = ', @n);

COMMIT TRAN;
PRINT N'fix_master_detail_fk_ids.sql completed.';
