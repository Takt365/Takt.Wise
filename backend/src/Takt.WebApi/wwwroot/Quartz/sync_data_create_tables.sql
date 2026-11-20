-- ========================================
-- 暂存表 DDL（手工执行，非 Quartz 任务）
-- 表名与租户库目标表相同（仅库不同：暂存库 vs 租户业务库）
-- 隔离列必须按目标实体继承，禁止四列一套乱加：
--   TaktTenantCoreEntityBase    → tenant_code
--   TaktTenantCultureEntityBase → tenant_code + culture_code
--   TaktTenantPlantEntityBase   → tenant_code + related_plant
--   TaktTenantEntityBase        → tenant_code + culture_code + related_plant
--   TaktCompanyEntityBase       → tenant_code + company_code + culture_code + plant_code
--   TaktApprovalEntityBase      → 同上四列
-- 本文件表：
--   sync_ad      / TaktAdminDivision          → Core（仅 tenant_code）
--   sync_mat_grp  / TaktMaterialGroup           → Core（仅 tenant_code）
--   sync_mfr_mat  / TaktManufacturerMaterial   → Core（仅 tenant_code）
--   sync_dist_mat / TaktSellerMaterial         → Core（仅 tenant_code）
--   sync_mat_pkg  / TaktPackagingMaterial      → Company
--   sync_bom_line/sync_bom_header   / TaktBomMaterialCostItem/Cost → Company
--   sync_pup/sp  / 采购条件 / 销售条件四级 → Company
--   sync_sup/cus / TaktSupplier / TaktCustomer → Company
--   sync_tax_code / TaktTaxCode                 → Company
--   sync_tax_cond / TaktTaxCondition            → Company
--   sync_po      / TaktPurchaseOrderHeader+Line → Company
--   sync_so      / TaktSalesOrderHeader+Line   → Company
--   sync_mat_doc  / TaktMaterialDocument(+Item) → Company
--   sync_pur_miro / TaktPurchaseInvoice(+Item)  → Company
--   sync_sd_billing / TaktSalesInvoice(+Item)     → Company
--   sync_av      / TaktAccountingVoucher(+Line) → Company
--   sync_gl      / TaktGeneralLedgerVoucher(+Line) → Company
--   sync_ap      / TaktPayableVoucher(+Line)    → Company
--   sync_ar      / TaktReceivableVoucher(+Line) → Company
-- 源表列与目标实体隔离列一致；sync 从源表读 tenant/company/culture/plant，禁止用任务占位符回填
-- ========================================
-- 手工执行前请将 USE 改为实际暂存库名（如 zTakt_900_Dev / zTakt_900_Prod）
USE [zTakt_900_Dev];
GO

-- ----------------------------------------
-- 行政区划（sync_ad）
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_foundation_admin_division', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_foundation_admin_division] (
    [id] BIGINT NOT NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [country_code] NVARCHAR(2) NOT NULL,
    [division_code] NVARCHAR(40) NOT NULL,
    [division_name] NVARCHAR(200) NOT NULL,
    [parent_id] BIGINT NOT NULL CONSTRAINT [df_sap_admin_division_parent_id] DEFAULT (0),
    [level] INT NOT NULL CONSTRAINT [df_sap_admin_division_level] DEFAULT (1),
    [division_path] NVARCHAR(500) NOT NULL CONSTRAINT [df_sap_admin_division_path] DEFAULT (N''),
    [is_leaf] INT NOT NULL CONSTRAINT [df_sap_admin_division_is_leaf] DEFAULT (0),
    [postal_code] NVARCHAR(20) NULL,
    [currency_code] VARCHAR(3) NOT NULL CONSTRAINT [df_sap_admin_division_currency] DEFAULT (''),
    [phone_code] VARCHAR(16) NOT NULL CONSTRAINT [df_sap_admin_division_phone] DEFAULT (''),
    [is_built_in] INT NOT NULL CONSTRAINT [df_sap_admin_division_built_in] DEFAULT (0),
    [sort_order] INT NOT NULL CONSTRAINT [df_sap_admin_division_sort] DEFAULT (0),
    [division_status] INT NOT NULL CONSTRAINT [df_sap_admin_division_status] DEFAULT (1),
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_admin_division_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL,
    CONSTRAINT [pk_sap_admin_division] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_admin_division_code]
    ON [dbo].[takt_foundation_admin_division] ([tenant_code], [division_code]);
  CREATE INDEX [ix_sap_admin_division_parent]
    ON [dbo].[takt_foundation_admin_division] ([parent_id]);
  CREATE INDEX [ix_sap_admin_division_country_level]
    ON [dbo].[takt_foundation_admin_division] ([country_code], [level]);
END
GO

-- ----------------------------------------
-- 物料组（sync_mat_grp）
-- TaktMaterialGroup：Core，仅 tenant_code；唯一键 tenant_code + material_group_code
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_materials_material_group', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_materials_material_group] (
    [id] BIGINT NOT NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [material_group_code] VARCHAR(6) NOT NULL,
    [material_group_name] NVARCHAR(80) NOT NULL,
    [sort_order] INT NOT NULL CONSTRAINT [df_sap_material_group_sort] DEFAULT (0),
    [material_group_description] NVARCHAR(2000) NULL,
    [ext_field] NVARCHAR(4000) NULL,
    [remark] NVARCHAR(500) NULL,
    [created_by] BIGINT NOT NULL CONSTRAINT [df_sap_material_group_created_by] DEFAULT (0),
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_material_group_is_deleted] DEFAULT (0),
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_material_group] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_material_group_code]
    ON [dbo].[takt_logistics_materials_material_group] ([tenant_code], [material_group_code]);
END
GO

-- ----------------------------------------
-- 制造商物料 / 销售商物料（sync_mfr_mat / sync_dist_mat）
-- TaktManufacturerMaterial / TaktSellerMaterial：Core，仅 tenant_code
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_procurement_manufacturer_material', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_manufacturer_material] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [vendor_code] NVARCHAR(20) NULL,
    [vendor_short_name] NVARCHAR(40) NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [supplier_short_name] NVARCHAR(40) NULL,
    [material_type] NVARCHAR(4) NOT NULL CONSTRAINT [df_sap_manufacturer_material_type] DEFAULT (N'HERS'),
    [material_group] NVARCHAR(9) NOT NULL CONSTRAINT [df_sap_manufacturer_material_group] DEFAULT (N''),
    [internal_material_code] NVARCHAR(20) NOT NULL,
    [material_code] NVARCHAR(20) NOT NULL,
    [material_description] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_manufacturer_material_desc] DEFAULT (N''),
    [manufacturer_material_code] NVARCHAR(40) NOT NULL,
    [manufacturer_material_description] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_manufacturer_mfr_desc] DEFAULT (N''),
    [manufacturer_material_specification] NVARCHAR(70) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_manufacturer_material_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_manufacturer_material]
    ON [dbo].[takt_logistics_procurement_manufacturer_material]
    ([tenant_code], [internal_material_code], [material_code]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_sales_seller_material', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_seller_material] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [customer_code] NVARCHAR(10) NULL,
    [customer_short_name] NVARCHAR(40) NULL,
    [client_code] NVARCHAR(20) NULL,
    [client_short_name] NVARCHAR(40) NULL,
    [material_type] NVARCHAR(4) NOT NULL CONSTRAINT [df_sap_seller_material_type] DEFAULT (N'HERS'),
    [material_group] NVARCHAR(9) NOT NULL CONSTRAINT [df_sap_seller_material_group] DEFAULT (N''),
    [internal_material_code] NVARCHAR(20) NOT NULL,
    [material_code] NVARCHAR(20) NOT NULL,
    [material_description] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_seller_material_desc] DEFAULT (N''),
    [seller_material_code] NVARCHAR(40) NOT NULL,
    [seller_material_description] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_seller_seller_desc] DEFAULT (N''),
    [seller_material_specification] NVARCHAR(70) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_seller_material_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_seller_material]
    ON [dbo].[takt_logistics_sales_seller_material]
    ([tenant_code], [internal_material_code], [material_code]);
END
GO

-- ----------------------------------------
-- 包装物料（sync_mat_pkg）
-- TaktPackagingMaterial：Company
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_materials_packaging_material', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_materials_packaging_material] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [packaging_material_code] NVARCHAR(20) NOT NULL,
    [material_code] NVARCHAR(20) NOT NULL,
    [material_description] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_packaging_material_desc] DEFAULT (N''),
    [hs_code] NVARCHAR(20) NULL,
    [hs_name] NVARCHAR(500) NULL,
    [additional_code] NVARCHAR(20) NULL,
    [origin_country_region_code] NVARCHAR(2) NULL,
    [origin_country_region_name] NVARCHAR(100) NULL,
    [destination_country_region_code] NVARCHAR(2) NULL,
    [destination_country_region_name] NVARCHAR(100) NULL,
    [regulatory_condition_code] NVARCHAR(40) NULL,
    [tariff_rate_type] NVARCHAR(40) NULL,
    [gross_weight] DECIMAL(18,10) NULL,
    [net_weight] DECIMAL(18,10) NULL,
    [weight_unit] NVARCHAR(10) NOT NULL CONSTRAINT [df_sap_packaging_weight_unit] DEFAULT (N'KG'),
    [business_volume] DECIMAL(18,6) NULL,
    [volume_unit] NVARCHAR(10) NOT NULL CONSTRAINT [df_sap_packaging_volume_unit] DEFAULT (N'M3'),
    [size_dimension] NVARCHAR(40) NULL,
    [packaging_type] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_packaging_type] DEFAULT (N'VERP'),
    [packing_unit] NVARCHAR(20) NOT NULL CONSTRAINT [df_sap_packaging_packing_unit] DEFAULT (N'CAR'),
    [quantity_per_packing] DECIMAL(18,2) NULL,
    [packaging_spec] NVARCHAR(200) NULL,
    [packaging_description] NVARCHAR(500) NULL,
    [sort_order] INT NOT NULL CONSTRAINT [df_sap_packaging_sort] DEFAULT (0),
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_packaging_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_packaging_material]
    ON [dbo].[takt_logistics_materials_packaging_material]
    ([tenant_code], [company_code], [plant_code], [packaging_material_code]);
END
GO

-- ----------------------------------------
-- BOM 物料成本明细 / 汇总（sync_bom_line / sync_bom_header）
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_manufacturing_bom_material_cost_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_manufacturing_bom_material_cost_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [bom_level] NVARCHAR(20) NULL,
    [bom_item_code] NVARCHAR(4) NOT NULL,
    [product_code] NVARCHAR(20) NOT NULL,
    [line_number] INT NOT NULL CONSTRAINT [df_sap_bom_material_cost_item_line_number] DEFAULT (10),
    [product_description] NVARCHAR(40) NULL,
    [component_code] NVARCHAR(20) NOT NULL,
    [component_description] NVARCHAR(40) NULL,
    [component_quantity] DECIMAL(18,2) NULL,
    [batch_indicator] NVARCHAR(1) NULL,
    [production_related] NVARCHAR(1) NULL,
    [pcb_sect_indicator] NVARCHAR(1) NULL,
    [purchase_type] NVARCHAR(1) NULL,
    [special_procurement_type] NVARCHAR(50) NULL,
    [profit_center_code] NVARCHAR(4) NULL,
    [moving_average_price] DECIMAL(18,5) NULL,
    [moving_price_unit] INT NULL,
    [moving_price_currency_code] NVARCHAR(3) NULL,
    [purchase_organization] NVARCHAR(4) NULL,
    [purchase_group] NVARCHAR(3) NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [net_purchase_price] DECIMAL(18,5) NULL,
    [purchase_price_unit] INT NULL,
    [purchase_currency_code] NVARCHAR(3) NULL,
    [period_code] VARCHAR(7) NULL,
    [costing_date] DATETIME NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(MAX) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_bom_material_cost_item_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_bom_material_cost_item]
    ON [dbo].[takt_logistics_manufacturing_bom_material_cost_line]
    ([tenant_code], [company_code], [plant_code], [bom_level], [bom_item_code], [product_code], [line_number], [component_code],
     [component_quantity], [batch_indicator], [production_related], [purchase_type],
     [special_procurement_type], [costing_date]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_manufacturing_bom_material_cost_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_manufacturing_bom_material_cost_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [model_code] NVARCHAR(40) NOT NULL,
    [model_monthly_average_cost] DECIMAL(18,5) NULL,
    [material_type] NVARCHAR(4) NOT NULL CONSTRAINT [df_sap_bom_material_cost_material_type] DEFAULT (N'FERT'),
    [product_code] NVARCHAR(20) NOT NULL,
    [product_description] NVARCHAR(40) NULL,
    [product_monthly_cost] DECIMAL(18,5) NULL,
    [product_monthly_calculation] DECIMAL(18,5) NULL,
    [latest_purchase_cost] DECIMAL(18,5) NULL,
    [currency_code] NVARCHAR(3) NULL,
    [period_code] NVARCHAR(7) NULL,
    [costing_date] DATETIME NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(MAX) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_bom_material_cost_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_bom_material_cost]
    ON [dbo].[takt_logistics_manufacturing_bom_material_cost_header]
    ([tenant_code], [company_code], [plant_code], [model_code], [product_code], [period_code]);
END
GO

-- ----------------------------------------
-- 采购条件四级（sync_pup）
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_condition_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_condition_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_condition_code] NVARCHAR(20) NOT NULL,
    [price_type] NVARCHAR(4) NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [material_code] NVARCHAR(20) NULL,
    [material_description] NVARCHAR(40) NULL,
    [purchase_group] NVARCHAR(3) NULL,
    [tax_code] NVARCHAR(4) NULL,
    [gr_based_invoice_inspection] INT NULL,
    [pricing_date_control] INT NULL,
    [valid_from] DATETIME NULL,
    [valid_to] DATETIME NULL,
    [purchase_inquiry_header_id] BIGINT NULL,
    [purchase_inquiry_code] VARCHAR(20) NULL,
    [variable_key] NVARCHAR(40) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_condition_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_condition]
    ON [dbo].[takt_logistics_procurement_purchase_condition_header] ([tenant_code], [company_code], [plant_code], [purchase_condition_code]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_condition_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_condition_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_condition_code] NVARCHAR(20) NOT NULL,
    [purchase_condition_seq] INT NOT NULL,
    [price_type] NVARCHAR(4) NULL,
    [scale_type] NVARCHAR(1) NULL,
    [scale_basis] NVARCHAR(1) NULL,
    [scale_quantity] DECIMAL(18,4) NULL,
    [scale_unit] NVARCHAR(5) NULL,
    [scale_value] DECIMAL(18,5) NULL,
    [scale_currency_code] NVARCHAR(3) NULL,
    [calculation_type] NVARCHAR(1) NULL,
    [price] DECIMAL(18,5) NULL,
    [untaxed_price] DECIMAL(18,5) NULL,
    [tax_included_price] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [condition_currency_code] NVARCHAR(3) NULL,
    [price_unit] INT NULL,
    [unit_of_measure] NVARCHAR(5) NULL,
    [min_order_quantity] INT NULL,
    [rounding_value] INT NULL,
    [planned_delivery_time_days] INT NULL,
    [is_obsolete] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_condition_item_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_condition_item]
    ON [dbo].[takt_logistics_procurement_purchase_condition_line] ([tenant_code], [company_code], [plant_code], [purchase_condition_code], [purchase_condition_seq]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_condition_scale_quantity', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_condition_scale_quantity] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_condition_code] NVARCHAR(20) NOT NULL,
    [purchase_condition_seq] INT NOT NULL,
    [purchase_scale_seq] INT NOT NULL,
    [scale_quantity] DECIMAL(18,4) NOT NULL,
    [price] DECIMAL(18,5) NULL,
    [untaxed_price] DECIMAL(18,5) NULL,
    [tax_included_price] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [is_obsolete] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_condition_scale_qty_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_condition_scale_qty]
    ON [dbo].[takt_logistics_procurement_purchase_condition_scale_quantity]
    ([tenant_code], [company_code], [plant_code], [purchase_condition_code], [purchase_condition_seq], [purchase_scale_seq], [scale_quantity]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_condition_scale_value', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_condition_scale_value] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_condition_code] NVARCHAR(20) NOT NULL,
    [purchase_condition_seq] INT NOT NULL,
    [purchase_scale_seq] INT NOT NULL,
    [scale_value] DECIMAL(18,5) NOT NULL,
    [price] DECIMAL(18,5) NULL,
    [untaxed_price] DECIMAL(18,5) NULL,
    [tax_included_price] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [is_obsolete] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_condition_scale_val_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_condition_scale_val]
    ON [dbo].[takt_logistics_procurement_purchase_condition_scale_value]
    ([tenant_code], [company_code], [plant_code], [purchase_condition_code], [purchase_condition_seq], [purchase_scale_seq], [scale_value]);
END
GO

-- ----------------------------------------
-- 销售条件四级（sync_sp）
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_sales_condition_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_condition_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [sales_condition_code] NVARCHAR(20) NOT NULL,
    [price_type] NVARCHAR(4) NULL,
    [customer_code] NVARCHAR(10) NULL,
    [material_code] NVARCHAR(20) NULL,
    [material_description] NVARCHAR(40) NULL,
    [sales_group] NVARCHAR(3) NULL,
    [tax_code] NVARCHAR(4) NULL,
    [gr_based_invoice_inspection] INT NULL,
    [pricing_date_control] INT NULL,
    [valid_from] DATETIME NULL,
    [valid_to] DATETIME NULL,
    [sales_quotation_header_id] BIGINT NULL,
    [sales_quotation_code] VARCHAR(20) NULL,
    [variable_key] NVARCHAR(40) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_condition_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_condition]
    ON [dbo].[takt_logistics_sales_condition_header] ([tenant_code], [company_code], [plant_code], [sales_condition_code]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_sales_condition_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_condition_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [sales_condition_code] NVARCHAR(20) NOT NULL,
    [sales_condition_seq] INT NOT NULL,
    [price_type] NVARCHAR(4) NULL,
    [scale_type] NVARCHAR(1) NULL,
    [scale_basis] NVARCHAR(1) NULL,
    [scale_quantity] DECIMAL(18,4) NULL,
    [scale_unit] NVARCHAR(5) NULL,
    [scale_value] DECIMAL(18,5) NULL,
    [scale_currency_code] NVARCHAR(3) NULL,
    [calculation_type] NVARCHAR(1) NULL,
    [price] DECIMAL(18,5) NULL,
    [untaxed_price] DECIMAL(18,5) NULL,
    [tax_included_price] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [condition_currency_code] NVARCHAR(3) NULL,
    [price_unit] INT NULL,
    [unit_of_measure] NVARCHAR(5) NULL,
    [min_order_quantity] INT NULL,
    [rounding_value] INT NULL,
    [planned_delivery_time_days] INT NULL,
    [is_obsolete] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_condition_item_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_condition_item]
    ON [dbo].[takt_logistics_sales_condition_line] ([tenant_code], [company_code], [plant_code], [sales_condition_code], [sales_condition_seq]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_sales_condition_scale_quantity', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_condition_scale_quantity] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [sales_condition_code] NVARCHAR(20) NOT NULL,
    [sales_condition_seq] INT NOT NULL,
    [sales_scale_seq] INT NOT NULL,
    [scale_quantity] DECIMAL(18,4) NOT NULL,
    [price] DECIMAL(18,5) NULL,
    [untaxed_price] DECIMAL(18,5) NULL,
    [tax_included_price] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [is_obsolete] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_condition_scale_qty_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_condition_scale_qty]
    ON [dbo].[takt_logistics_sales_condition_scale_quantity]
    ([tenant_code], [company_code], [plant_code], [sales_condition_code], [sales_condition_seq], [sales_scale_seq], [scale_quantity]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_sales_condition_scale_value', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_condition_scale_value] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [sales_condition_code] NVARCHAR(20) NOT NULL,
    [sales_condition_seq] INT NOT NULL,
    [sales_scale_seq] INT NOT NULL,
    [scale_value] DECIMAL(18,5) NOT NULL,
    [price] DECIMAL(18,5) NULL,
    [untaxed_price] DECIMAL(18,5) NULL,
    [tax_included_price] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [is_obsolete] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_condition_scale_val_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_condition_scale_val]
    ON [dbo].[takt_logistics_sales_condition_scale_value]
    ([tenant_code], [company_code], [plant_code], [sales_condition_code], [sales_condition_seq], [sales_scale_seq], [scale_value]);
END
GO

-- 已有价格表补列 tax_amount（幂等）
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_condition_line', N'tax_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_condition_line] ADD [tax_amount] DECIMAL(18,5) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_condition_scale_quantity', N'tax_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_condition_scale_quantity] ADD [tax_amount] DECIMAL(18,5) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_condition_scale_value', N'tax_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_condition_scale_value] ADD [tax_amount] DECIMAL(18,5) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_condition_line', N'tax_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_condition_line] ADD [tax_amount] DECIMAL(18,5) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_condition_scale_quantity', N'tax_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_condition_scale_quantity] ADD [tax_amount] DECIMAL(18,5) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_condition_scale_value', N'tax_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_condition_scale_value] ADD [tax_amount] DECIMAL(18,5) NULL;
GO

-- ----------------------------------------
-- 供货商 / 客户信息（sync_sup / sync_cus）
-- 与实体 TaktSupplier 同名：takt_logistics_procurement_supplier
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_materials_supplier', N'U') IS NOT NULL
  AND OBJECT_ID(N'dbo.takt_logistics_procurement_supplier', N'U') IS NULL
BEGIN
  EXEC sp_rename N'dbo.takt_logistics_materials_supplier', N'takt_logistics_procurement_supplier';
  IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.takt_logistics_procurement_supplier')
      AND name = N'ux_sap_materials_supplier'
  )
    EXEC sp_rename N'dbo.takt_logistics_procurement_supplier.ux_sap_materials_supplier', N'ux_sap_procurement_supplier', N'INDEX';
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_procurement_supplier', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_supplier] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [supplier_code] NVARCHAR(10) NOT NULL,
    [supplier_name1] NVARCHAR(140) NOT NULL,
    [supplier_name2] NVARCHAR(140) NULL,
    [supplier_short_name] NVARCHAR(40) NULL,
    [supplier_type] INT NULL,
    [enterprise_nature] VARCHAR(4) NULL,
    [industry_attribute] VARCHAR(4) NULL,
    [supplier_tax_number] NVARCHAR(50) NULL,
    [tax_code] NVARCHAR(4) NULL,
    [tax_rate] INT NULL,
    [registration_country] NVARCHAR(2) NULL,
    [registration_province] NVARCHAR(70) NULL,
    [registration_city] NVARCHAR(70) NULL,
    [registration_address1] NVARCHAR(140) NULL,
    [registration_address2] NVARCHAR(140) NULL,
    [supplier_phone] NVARCHAR(50) NULL,
    [supplier_fax] NVARCHAR(50) NULL,
    [supplier_email] NVARCHAR(100) NULL,
    [supplier_website] NVARCHAR(200) NULL,
    [contact_person] NVARCHAR(50) NULL,
    [contact_phone] NVARCHAR(50) NULL,
    [contact_email] NVARCHAR(100) NULL,
    [currency_code] NVARCHAR(3) NULL,
    [reconciliation_account] VARCHAR(40) NULL,
    [customer_code] NVARCHAR(10) NULL,
    [clearing_with_customer] INT NULL,
    [payment_method] INT NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [bank_code] NVARCHAR(15) NULL,
    [bank_account] NVARCHAR(40) NULL,
    [account_holder] NVARCHAR(100) NULL,
    [gr_based_invoice_inspection] INT NULL,
    [incoterms1] VARCHAR(3) NULL,
    [incoterms2] NVARCHAR(40) NULL,
    [automatic_purchase_order] INT NULL,
    [pricing_date_control] INT NULL,
    [purchase_group] NVARCHAR(3) NULL,
    [planned_delivery_time_days] INT NULL,
    [evaluated_receipt_settlement] INT NULL,
    [purchasing_organization] VARCHAR(4) NULL,
    [supplier_level] INT NULL,
    [evaluation_score] DECIMAL(5,2) NULL,
    [sort_order] INT NULL,
    [supplier_status] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_procurement_supplier_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_procurement_supplier]
    ON [dbo].[takt_logistics_procurement_supplier] ([tenant_code], [company_code], [supplier_code]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_sales_customer', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_customer] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [customer_code] NVARCHAR(10) NOT NULL,
    [customer_name1] NVARCHAR(140) NOT NULL,
    [customer_name2] NVARCHAR(140) NULL,
    [customer_short_name] NVARCHAR(40) NULL,
    [customer_type] INT NULL,
    [enterprise_nature] VARCHAR(4) NULL,
    [industry_attribute] VARCHAR(4) NULL,
    [customer_tax_number] NVARCHAR(50) NULL,
    [tax_code] NVARCHAR(4) NULL,
    [tax_rate] INT NULL,
    [registration_country] NVARCHAR(2) NULL,
    [registration_province] NVARCHAR(70) NULL,
    [registration_city] NVARCHAR(70) NULL,
    [registration_address1] NVARCHAR(140) NULL,
    [registration_address2] NVARCHAR(140) NULL,
    [customer_phone] NVARCHAR(50) NULL,
    [customer_fax] NVARCHAR(50) NULL,
    [customer_email] NVARCHAR(100) NULL,
    [customer_website] NVARCHAR(200) NULL,
    [contact_person] NVARCHAR(50) NULL,
    [contact_phone] NVARCHAR(50) NULL,
    [contact_email] NVARCHAR(100) NULL,
    [currency_code] NVARCHAR(3) NULL,
    [sales_organization] VARCHAR(4) NULL,
    [distribution_channel] VARCHAR(2) NULL,
    [product_group] VARCHAR(2) NULL,
    [customer_group] VARCHAR(2) NULL,
    [trading_partner] VARCHAR(4) NULL,
    [account_assignment_group] VARCHAR(2) NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [nielsen_indicator] VARCHAR(2) NULL,
    [central_posting_block] INT NULL,
    [reconciliation_account] VARCHAR(40) NULL,
    [headquarters] NVARCHAR(20) NULL,
    [clearing_with_vendor] INT NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [payment_method] INT NULL,
    [delivering_plant] VARCHAR(4) NULL,
    [incoterms1] VARCHAR(3) NULL,
    [incoterms2] NVARCHAR(40) NULL,
    [shipping_conditions] VARCHAR(2) NULL,
    [customer_pricing_procedure] VARCHAR(2) NULL,
    [credit_level] INT NULL,
    [credit_amount] DECIMAL(18,2) NULL,
    [discount_rate] DECIMAL(5,2) NULL,
    [customer_level] INT NULL,
    [evaluation_score] DECIMAL(5,2) NULL,
    [sort_order] INT NULL,
    [customer_status] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_customer_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_customer]
    ON [dbo].[takt_logistics_sales_customer] ([tenant_code], [company_code], [plant_code], [customer_code]);
END
GO

-- ----------------------------------------
-- 采购订单 / 销售订单（sync_po / sync_so）
-- TaktPurchaseOrderHeader+Line / TaktSalesOrderHeader+Line：Company
-- ----------------------------------------
IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_order_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_order_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_order_code] NVARCHAR(20) NOT NULL,
    [supplier_code] NVARCHAR(10) NOT NULL,
    [supplier_name1] NVARCHAR(140) NOT NULL,
    [order_date] DATETIME NOT NULL,
    [purchase_group] NVARCHAR(3) NULL,
    [purchase_order_type] NVARCHAR(20) NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [pricing_procedure] NVARCHAR(20) NULL,
    [total_quantity] DECIMAL(18,4) NULL,
    [total_amount] DECIMAL(18,2) NULL,
    [discount_amount] DECIMAL(18,2) NULL,
    [currency_code] NVARCHAR(3) NOT NULL CONSTRAINT [df_sap_purchase_order_currency] DEFAULT (N'CNY'),
    [exchange_rate] DECIMAL(18,5) NULL,
    [tax_code] NVARCHAR(4) NULL,
    [tax_rate] INT NULL,
    [tax_amount] DECIMAL(18,2) NULL,
    [actual_amount] DECIMAL(18,2) NULL,
    [payment_method] VARCHAR(40) NULL,
    [delivery_method] INT NULL,
    [delivery_address] NVARCHAR(500) NULL,
    [order_status] INT NULL,
    [delivery_status] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_order_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_order]
    ON [dbo].[takt_logistics_procurement_purchase_order_header]
    ([tenant_code], [company_code], [plant_code], [purchase_order_code], [supplier_code], [order_date]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_order_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_order_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_order_header_id] BIGINT NOT NULL,
    [purchase_order_code] NVARCHAR(20) NOT NULL,
    [line_number] INT NOT NULL,
    [material_code] NVARCHAR(20) NULL,
    [material_description] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_purchase_order_item_desc] DEFAULT (N''),
    [material_specification] NVARCHAR(70) NULL,
    [purchase_condition_code] NVARCHAR(20) NULL,
    [purchase_condition_line_number] INT NULL,
    [supplier_material_code] NVARCHAR(40) NULL,
    [purchase_unit] NVARCHAR(20) NOT NULL CONSTRAINT [df_sap_purchase_order_item_unit] DEFAULT (N'PC'),
    [order_quantity] DECIMAL(18,5) NULL,
    [pricing_condition_code] NVARCHAR(20) NULL,
    [pricing_condition_line_number] INT NULL,
    [purchase_request_code] NVARCHAR(20) NULL,
    [purchase_request_line_number] INT NULL,
    [required_arrival_date] DATETIME NULL,
    [actual_arrival_date] DATETIME NULL,
    [planned_delivery_time] INT NULL,
    [min_order_quantity] INT NULL,
    [received_quantity] DECIMAL(18,5) NULL,
    [received_amount] DECIMAL(18,2) NULL,
    [paid_amount] DECIMAL(18,2) NULL,
    [purchase_per_unit] INT NULL,
    [purchase_unit_price] DECIMAL(18,5) NULL,
    [discount_rate] DECIMAL(5,2) NULL,
    [discount_amount] DECIMAL(18,5) NULL,
    [tax_code] NVARCHAR(4) NULL,
    [tax_included_amount] DECIMAL(18,5) NULL,
    [untaxed_amount] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [purchase_amount] DECIMAL(18,5) NULL,
    [pricing_date] DATETIME NULL,
    [gross_weight] DECIMAL(18,10) NULL,
    [net_weight] DECIMAL(18,10) NULL,
    [weight_unit] NVARCHAR(3) NULL,
    [volume] DECIMAL(18,10) NULL,
    [volume_unit] NVARCHAR(3) NULL,
    [profit_center_code] NVARCHAR(4) NULL,
    [delivery_status] INT NULL,
    [is_obsolete] INT NOT NULL CONSTRAINT [df_sap_purchase_order_item_obsolete] DEFAULT (0),
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_order_item_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_order_item]
    ON [dbo].[takt_logistics_procurement_purchase_order_line]
    ([tenant_code], [company_code], [purchase_order_header_id], [line_number], [material_code]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_sales_order_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_order_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [sales_order_code] NVARCHAR(20) NOT NULL,
    [customer_code] NVARCHAR(10) NOT NULL,
    [customer_name1] NVARCHAR(140) NOT NULL,
    [order_date] DATETIME NOT NULL,
    [sales_group] NVARCHAR(3) NULL,
    [sales_order_type] NVARCHAR(20) NULL,
    [order_reason] NVARCHAR(20) NULL,
    [sales_organization] NVARCHAR(4) NULL,
    [pricing_procedure] NVARCHAR(20) NULL,
    [invoice_type] NVARCHAR(20) NULL,
    [purchase_order_code] NVARCHAR(20) NULL,
    [purchase_order_date] DATETIME NULL,
    [total_quantity] DECIMAL(18,4) NULL,
    [total_amount] DECIMAL(18,2) NULL,
    [discount_amount] DECIMAL(18,2) NULL,
    [currency_code] NVARCHAR(3) NOT NULL CONSTRAINT [df_sap_sales_order_currency] DEFAULT (N'CNY'),
    [exchange_rate] DECIMAL(18,5) NULL,
    [tax_code] NVARCHAR(4) NULL,
    [tax_rate] INT NULL,
    [tax_amount] DECIMAL(18,2) NULL,
    [actual_amount] DECIMAL(18,2) NULL,
    [delivery_method] INT NULL,
    [payment_method] VARCHAR(40) NULL,
    [delivery_address] NVARCHAR(500) NULL,
    [order_status] INT NULL,
    [delivery_status] INT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_order_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_order]
    ON [dbo].[takt_logistics_sales_order_header]
    ([tenant_code], [company_code], [plant_code], [sales_order_code]);
END
GO

IF OBJECT_ID(N'dbo.takt_logistics_sales_order_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_order_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [sales_order_header_id] BIGINT NOT NULL,
    [sales_order_code] NVARCHAR(20) NOT NULL,
    [line_number] INT NOT NULL,
    [material_code] NVARCHAR(20) NOT NULL,
    [material_description] NVARCHAR(40) NOT NULL CONSTRAINT [df_sap_sales_order_item_desc] DEFAULT (N''),
    [material_specification] NVARCHAR(70) NULL,
    [sales_unit] NVARCHAR(5) NOT NULL CONSTRAINT [df_sap_sales_order_item_unit] DEFAULT (N'PC'),
    [order_quantity] DECIMAL(18,5) NULL,
    [pricing_condition_code] NVARCHAR(20) NULL,
    [pricing_condition_line_number] INT NULL,
    [sales_quotation_code] NVARCHAR(20) NULL,
    [sales_quotation_line_number] INT NULL,
    [required_delivery_date] DATETIME NULL,
    [actual_delivery_date] DATETIME NULL,
    [planned_delivery_time] INT NULL,
    [min_order_quantity] INT NULL,
    [target_quantity] DECIMAL(18,5) NULL,
    [shipped_quantity] DECIMAL(18,5) NULL,
    [shipped_amount] DECIMAL(18,2) NULL,
    [received_amount] DECIMAL(18,2) NULL,
    [sales_per_unit] INT NULL,
    [sales_unit_price] DECIMAL(18,5) NULL,
    [discount_rate] DECIMAL(5,2) NULL,
    [discount_amount] DECIMAL(18,5) NULL,
    [tax_included_amount] DECIMAL(18,5) NULL,
    [untaxed_amount] DECIMAL(18,5) NULL,
    [tax_amount] DECIMAL(18,5) NULL,
    [sales_amount] DECIMAL(18,5) NULL,
    [gross_weight] DECIMAL(18,10) NULL,
    [net_weight] DECIMAL(18,10) NULL,
    [weight_unit] NVARCHAR(3) NULL,
    [volume] DECIMAL(18,10) NULL,
    [volume_unit] NVARCHAR(3) NULL,
    [profit_center_code] NVARCHAR(4) NULL,
    [delivery_status] INT NULL,
    [is_obsolete] INT NOT NULL CONSTRAINT [df_sap_sales_order_item_obsolete] DEFAULT (0),
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_order_item_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_order_item]
    ON [dbo].[takt_logistics_sales_order_line]
    ([tenant_code], [company_code], [sales_order_header_id], [line_number]);
END
GO

-- ----------------------------------------
-- 物料凭证 / 采购发票 / 销售发票暂存表
-- 规则：表名与租户库相同；业务列与实体一致；隔离列按 TaktCompanyEntityBase
-- ----------------------------------------
-- 物料凭证主（sync_mat_doc；业务列=TaktMaterialDocument）
IF OBJECT_ID(N'dbo.takt_logistics_materials_material_document_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_materials_material_document_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [material_document_code] NVARCHAR(10) NOT NULL,
    [material_document_year] NVARCHAR(4) NOT NULL,
    [transaction_event_type] NVARCHAR(2) NULL,
    [document_type] NVARCHAR(2) NULL,
    [revaluation_type] NVARCHAR(2) NULL,
    [document_date] DATETIME NOT NULL,
    [posting_date] DATETIME NOT NULL,
    [reference_code] NVARCHAR(16) NULL,
    [header_text] NVARCHAR(25) NULL,
    [transaction_code] NVARCHAR(4) NULL,
    [delivery_code] NVARCHAR(10) NULL,
    [posted_by] NVARCHAR(6) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_material_document_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_material_document]
    ON [dbo].[takt_logistics_materials_material_document_header]
    ([tenant_code], [company_code], [material_document_year], [material_document_code]);
END
GO

-- 物料凭证明细（sync_mat_doc；业务列=TaktMaterialDocumentItem，无 year；关联靠 material_document_header_id）
IF OBJECT_ID(N'dbo.takt_logistics_materials_material_document_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_materials_material_document_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [material_document_header_id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [material_document_code] NVARCHAR(10) NOT NULL,
    [line_number] INT NOT NULL,
    [line_id] NVARCHAR(6) NULL,
    [parent_line_id] NVARCHAR(6) NULL,
    [line_depth] NVARCHAR(2) NULL,
    [account_assignment_original_line] INT NULL,
    [movement_type] NVARCHAR(3) NOT NULL,
    [auto_created_flag] NVARCHAR(1) NULL,
    [material_code] NVARCHAR(20) NOT NULL,
    [warehouse_code] NVARCHAR(4) NULL,
    [prod_batch] NVARCHAR(20) NULL,
    [stock_type] NVARCHAR(1) NULL,
    [batch_status_key] NVARCHAR(1) NULL,
    [restricted_stock_flag] NVARCHAR(1) NULL,
    [special_stock] NVARCHAR(1) NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [customer_code] NVARCHAR(10) NULL,
    [sales_order_code] NVARCHAR(20) NULL,
    [sales_order_item] INT NULL,
    [sales_order_schedule] INT NULL,
    [distribution_code] NVARCHAR(10) NULL,
    [debit_credit_indicator] NVARCHAR(1) NULL,
    [currency_code] NVARCHAR(3) NULL,
    [local_currency_amount] DECIMAL(13,2) NOT NULL,
    [delivery_cost_amount] DECIMAL(13,2) NULL,
    [alternative_amount] DECIMAL(13,2) NULL,
    [revaluation_debit_credit] NVARCHAR(1) NULL,
    [revaluation_amount] DECIMAL(13,2) NULL,
    [valuation_type] NVARCHAR(10) NULL,
    [quantity] DECIMAL(13,3) NOT NULL,
    [base_unit] NVARCHAR(3) NULL,
    [entry_quantity] DECIMAL(13,3) NULL,
    [entry_unit] NVARCHAR(3) NULL,
    [po_price_quantity] DECIMAL(13,3) NULL,
    [po_price_unit] NVARCHAR(3) NULL,
    [purchase_order_code] NVARCHAR(20) NULL,
    [purchase_order_item] INT NULL,
    [reference_document_year] NVARCHAR(4) NULL,
    [reference_document_code] NVARCHAR(10) NULL,
    [reference_document_item] INT NULL,
    [original_material_document_year] NVARCHAR(4) NULL,
    [original_material_document_code] NVARCHAR(10) NULL,
    [original_line_number] INT NULL,
    [delivery_completed_flag] NVARCHAR(1) NULL,
    [item_text] NVARCHAR(50) NULL,
    [equipment_code] NVARCHAR(18) NULL,
    [goods_recipient] NVARCHAR(12) NULL,
    [unloading_point] NVARCHAR(25) NULL,
    [business_area_code] NVARCHAR(4) NULL,
    [controlling_area_code] NVARCHAR(4) NULL,
    [trading_partner_business_area] NVARCHAR(4) NULL,
    [clearing_company_code] NVARCHAR(4) NULL,
    [cost_center_code] NVARCHAR(10) NULL,
    [legacy_project_code] NVARCHAR(16) NULL,
    [production_order_code] NVARCHAR(12) NULL,
    [asset_code] NVARCHAR(12) NULL,
    [asset_sub_code] NVARCHAR(4) NULL,
    [cost_center_stat_flag] NVARCHAR(1) NULL,
    [order_stat_flag] NVARCHAR(1) NULL,
    [project_stat_flag] NVARCHAR(1) NULL,
    [profitability_stat_flag] NVARCHAR(1) NULL,
    [fiscal_year] NVARCHAR(4) NULL,
    [post_to_previous_period_flag] NVARCHAR(1) NULL,
    [post_to_previous_year_flag] NVARCHAR(1) NULL,
    [accounting_document_code] NVARCHAR(10) NULL,
    [accounting_document_item] INT NULL,
    [revaluation_document_code] NVARCHAR(10) NULL,
    [revaluation_document_item] NVARCHAR(3) NULL,
    [reservation_code] NVARCHAR(10) NULL,
    [reservation_item] INT NULL,
    [final_issue_flag] NVARCHAR(1) NULL,
    [reservation_quantity] DECIMAL(13,3) NULL,
    [statistics_relevant_flag] NVARCHAR(1) NULL,
    [receiving_material_code] NVARCHAR(20) NULL,
    [receiving_plant_code] NVARCHAR(4) NULL,
    [receiving_warehouse_code] NVARCHAR(4) NULL,
    [goods_receipt_slip_count] INT NULL,
    [profit_center_code] NVARCHAR(10) NULL,
    [network_code] NVARCHAR(12) NULL,
    [routing_number] NVARCHAR(10) NULL,
    [routing_counter] NVARCHAR(8) NULL,
    [order_item_number] INT NULL,
    [gl_account_code] NVARCHAR(10) NULL,
    [order_unit_quantity] DECIMAL(13,3) NULL,
    [order_unit] NVARCHAR(3) NULL,
    [supplying_vendor_code] NVARCHAR(10) NULL,
    [partner_profit_center_code] NVARCHAR(10) NULL,
    [stock_managed_material_code] NVARCHAR(20) NULL,
    [receiving_stock_material_code] NVARCHAR(20) NULL,
    [quantity_string] NVARCHAR(4) NULL,
    [value_string] NVARCHAR(4) NULL,
    [quantity_update_flag] NVARCHAR(1) NULL,
    [value_update_flag] NVARCHAR(1) NULL,
    [valuated_stock_quantity] DECIMAL(13,3) NULL,
    [total_valuated_stock_value] DECIMAL(13,2) NULL,
    [price_control] NVARCHAR(1) NULL,
    [original_item_line] INT NULL,
    [manufacturer_part_material_code] NVARCHAR(40) NULL,
    [stock_type_modification] NVARCHAR(1) NULL,
    [transaction_event_type] NVARCHAR(2) NULL,
    [mkpf_reference_code] NVARCHAR(32) NULL,
    [mkpf_transaction_code2] NVARCHAR(40) NULL,
    [im_delivery_code] NVARCHAR(20) NULL,
    [im_delivery_item] INT NULL,
    [is_obsolete] INT NOT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_material_document_item_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_material_document_item]
    ON [dbo].[takt_logistics_materials_material_document_line]
    ([tenant_code], [company_code], [material_document_header_id], [line_number]);
END
GO

-- 采购发票主（sync_pur_miro；业务列=TaktPurchaseInvoice）
IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_invoice_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_invoice_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_invoice_code] NVARCHAR(10) NOT NULL,
    [fiscal_year] NVARCHAR(4) NOT NULL,
    [document_type] NVARCHAR(2) NULL,
    [document_date] DATETIME NOT NULL,
    [posting_date] DATETIME NOT NULL,
    [posted_by] NVARCHAR(6) NULL,
    [transaction_code] NVARCHAR(20) NULL,
    [transaction_event_type] NVARCHAR(2) NULL,
    [reference_code] NVARCHAR(16) NULL,
    [supplier_code] NVARCHAR(10) NOT NULL,
    [currency_code] NVARCHAR(3) NOT NULL,
    [exchange_rate] DECIMAL(9,5) NULL,
    [gross_amount] DECIMAL(13,2) NOT NULL,
    [vat_amount] DECIMAL(13,2) NULL,
    [tax_code] NVARCHAR(2) NULL,
    [payment_terms] NVARCHAR(4) NULL,
    [invoice_flag] NVARCHAR(1) NULL,
    [header_text] NVARCHAR(25) NULL,
    [calculate_tax_flag] NVARCHAR(1) NULL,
    [reversal_document_code] NVARCHAR(10) NULL,
    [reversal_fiscal_year] NVARCHAR(4) NULL,
    [invoice_verification_category] NVARCHAR(1) NULL,
    [invoice_verification_type] NVARCHAR(1) NULL,
    [invoice_status] NVARCHAR(1) NULL,
    [supplying_country] NVARCHAR(3) NULL,
    [scb_indicator] NVARCHAR(3) NULL,
    [tax_exchange_rate] DECIMAL(9,5) NULL,
    [payment_method] NVARCHAR(1) NULL,
    [baseline_date] DATETIME NULL,
    [branch_account] NVARCHAR(10) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_invoice_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_invoice]
    ON [dbo].[takt_logistics_procurement_purchase_invoice_header]
    ([tenant_code], [company_code], [fiscal_year], [purchase_invoice_code]);
END
GO

-- 采购发票明细（sync_pur_miro；业务列=TaktPurchaseInvoiceItem + fiscal_year 关联键）
IF OBJECT_ID(N'dbo.takt_logistics_procurement_purchase_invoice_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_procurement_purchase_invoice_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [fiscal_year] NVARCHAR(4) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [purchase_invoice_code] NVARCHAR(10) NOT NULL,
    [line_number] INT NOT NULL,
    [purchase_order_code] NVARCHAR(20) NULL,
    [purchase_order_item] INT NULL,
    [account_assignment_seq] NVARCHAR(2) NULL,
    [material_code] NVARCHAR(20) NULL,
    [valuation_area] NVARCHAR(4) NULL,
    [amount] DECIMAL(13,2) NULL,
    [debit_credit_indicator] NVARCHAR(1) NULL,
    [tax_code] NVARCHAR(2) NULL,
    [quantity] DECIMAL(13,3) NULL,
    [order_unit] NVARCHAR(3) NULL,
    [po_price_quantity] DECIMAL(13,3) NULL,
    [po_price_unit] NVARCHAR(3) NULL,
    [valuated_stock_quantity] DECIMAL(13,3) NULL,
    [previous_period_stock] DECIMAL(13,3) NULL,
    [base_unit] NVARCHAR(3) NULL,
    [item_category] NVARCHAR(1) NULL,
    [account_assignment_category] NVARCHAR(1) NULL,
    [valuation_class] NVARCHAR(4) NULL,
    [final_invoice_flag] NVARCHAR(1) NULL,
    [update_po_history_flag] NVARCHAR(1) NULL,
    [subsequent_debit_credit] NVARCHAR(1) NULL,
    [block_reason_quantity] NVARCHAR(1) NULL,
    [value_string] NVARCHAR(4) NULL,
    [reference_code] NVARCHAR(16) NULL,
    [return_posting_flag] NVARCHAR(1) NULL,
    [delivery_cost_share] DECIMAL(13,2) NULL,
    [total_valuated_stock_value] DECIMAL(13,2) NULL,
    [previous_period_value] DECIMAL(13,2) NULL,
    [reference_document_code] NVARCHAR(10) NULL,
    [reference_document_year] NVARCHAR(4) NULL,
    [reference_document_item] INT NULL,
    [stock_managed_material_code] NVARCHAR(20) NULL,
    [material_document_item] INT NULL,
    [is_obsolete] INT NOT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_purchase_invoice_item_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_purchase_invoice_item]
    ON [dbo].[takt_logistics_procurement_purchase_invoice_line]
    ([tenant_code], [company_code], [fiscal_year], [purchase_invoice_code], [line_number]);
END
GO

-- 销售发票主（sync_sd_billing；业务列=TaktSalesInvoice）
IF OBJECT_ID(N'dbo.takt_logistics_sales_billing_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_billing_header] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [billing_document_code] NVARCHAR(10) NOT NULL,
    [billing_type] NVARCHAR(4) NULL,
    [billing_category] NVARCHAR(1) NULL,
    [document_category] NVARCHAR(1) NULL,
    [currency_code] NVARCHAR(3) NOT NULL,
    [sales_organization] NVARCHAR(4) NULL,
    [distribution_channel] NVARCHAR(2) NULL,
    [pricing_procedure] NVARCHAR(6) NULL,
    [condition_code] NVARCHAR(10) NULL,
    [shipping_conditions] NVARCHAR(2) NULL,
    [billing_date] DATETIME NOT NULL,
    [customer_group] NVARCHAR(2) NULL,
    [price_list_type] NVARCHAR(2) NULL,
    [incoterms1] NVARCHAR(3) NULL,
    [export_flag] NVARCHAR(1) NULL,
    [posting_status] NVARCHAR(1) NULL,
    [accounting_exchange_rate] DECIMAL(9,5) NULL,
    [fixed_exchange_rate_flag] NVARCHAR(1) NULL,
    [payment_terms] NVARCHAR(4) NULL,
    [payment_method] NVARCHAR(1) NULL,
    [account_assignment_group] NVARCHAR(2) NULL,
    [country_code] NVARCHAR(3) NULL,
    [region] NVARCHAR(3) NULL,
    [customer_tax_class1] NVARCHAR(1) NULL,
    [net_amount] DECIMAL(15,2) NOT NULL,
    [combination_criteria] NVARCHAR(40) NULL,
    [posted_by] NVARCHAR(6) NULL,
    [payer_code] NVARCHAR(10) NULL,
    [customer_code] NVARCHAR(10) NOT NULL,
    [dunning_area] NVARCHAR(2) NULL,
    [statistics_currency_code] NVARCHAR(3) NULL,
    [foreign_trade_code] NVARCHAR(10) NULL,
    [cancelled_billing_document] NVARCHAR(10) NULL,
    [agreement_code] NVARCHAR(10) NULL,
    [invoice_list_type] NVARCHAR(4) NULL,
    [invoice_list_date] DATETIME NULL,
    [exchange_rate_type] NVARCHAR(4) NULL,
    [dunning_key] NVARCHAR(1) NULL,
    [dunning_block] NVARCHAR(1) NULL,
    [division] NVARCHAR(2) NULL,
    [credit_control_area] NVARCHAR(4) NULL,
    [credit_account] NVARCHAR(10) NULL,
    [credit_currency_code] NVARCHAR(3) NULL,
    [credit_exchange_rate] DECIMAL(9,5) NULL,
    [pricing_hierarchy_type] NVARCHAR(1) NULL,
    [customer_purchase_order] NVARCHAR(35) NULL,
    [trading_partner] NVARCHAR(6) NULL,
    [tax_departure_country] NVARCHAR(3) NULL,
    [organization_sales_tax_number] NVARCHAR(20) NULL,
    [country_sales_tax_number] NVARCHAR(20) NULL,
    [reference_code] NVARCHAR(16) NULL,
    [assignment] NVARCHAR(18) NULL,
    [tax_amount] DECIMAL(13,2) NULL,
    [logical_system] NVARCHAR(10) NULL,
    [cancelled_flag] NVARCHAR(1) NULL,
    [exchange_rate_date] DATETIME NULL,
    [payment_reference] NVARCHAR(30) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_invoice_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_invoice]
    ON [dbo].[takt_logistics_sales_billing_header]
    ([tenant_code], [company_code], [billing_document_code]);
END
GO

-- 销售发票明细（sync_sd_billing；业务列=TaktSalesInvoiceItem）
IF OBJECT_ID(N'dbo.takt_logistics_sales_billing_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_logistics_sales_billing_line] (
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [billing_document_code] NVARCHAR(10) NOT NULL,
    [line_number] INT NOT NULL,
    [billing_quantity] DECIMAL(13,3) NULL,
    [sales_unit] NVARCHAR(3) NULL,
    [numerator] DECIMAL(5,0) NULL,
    [denominator] DECIMAL(5,0) NULL,
    [base_unit] NVARCHAR(3) NULL,
    [scale_quantity] DECIMAL(13,3) NULL,
    [billing_quantity_sku] DECIMAL(13,3) NULL,
    [required_quantity] DECIMAL(13,3) NULL,
    [net_weight] DECIMAL(15,3) NULL,
    [gross_weight] DECIMAL(15,3) NULL,
    [weight_unit] NVARCHAR(3) NULL,
    [volume] DECIMAL(15,3) NULL,
    [volume_unit] NVARCHAR(3) NULL,
    [business_area_code] NVARCHAR(4) NULL,
    [pricing_date] DATETIME NULL,
    [service_rendered_date] DATETIME NULL,
    [pricing_exchange_rate] DECIMAL(9,5) NULL,
    [net_amount] DECIMAL(15,2) NULL,
    [origin_document_code] NVARCHAR(10) NULL,
    [origin_document_item] INT NULL,
    [reference_document_code] NVARCHAR(10) NULL,
    [reference_document_item] INT NULL,
    [reference_document_category] NVARCHAR(1) NULL,
    [sales_document_code] NVARCHAR(20) NULL,
    [sales_document_item] INT NULL,
    [sales_document_reference_flag] NVARCHAR(1) NULL,
    [material_code] NVARCHAR(20) NOT NULL,
    [material_description] NVARCHAR(40) NULL,
    [material_group] NVARCHAR(9) NULL,
    [sales_item_category] NVARCHAR(4) NULL,
    [item_type] NVARCHAR(1) NULL,
    [product_hierarchy] NVARCHAR(18) NULL,
    [shipping_point] NVARCHAR(4) NULL,
    [replacement_part_flag] NVARCHAR(1) NULL,
    [division] NVARCHAR(2) NULL,
    [partner_item] INT NULL,
    [departure_country] NVARCHAR(3) NULL,
    [plant_region] NVARCHAR(3) NULL,
    [statistical_value_flag] NVARCHAR(1) NULL,
    [pricing_flag] NVARCHAR(1) NULL,
    [cash_discount_flag] NVARCHAR(1) NULL,
    [cash_discount_base] DECIMAL(13,2) NULL,
    [cost_center_code] NVARCHAR(10) NULL,
    [sales_office] NVARCHAR(4) NULL,
    [division_for_order] NVARCHAR(2) NULL,
    [debit_credit_indicator] NVARCHAR(1) NULL,
    [valuation_type] NVARCHAR(10) NULL,
    [warehouse_code] NVARCHAR(4) NULL,
    [cost_amount] DECIMAL(13,2) NULL,
    [subtotal1] DECIMAL(13,2) NULL,
    [subtotal2] DECIMAL(13,2) NULL,
    [subtotal3] DECIMAL(13,2) NULL,
    [subtotal4] DECIMAL(13,2) NULL,
    [subtotal5] DECIMAL(13,2) NULL,
    [subtotal6] DECIMAL(13,2) NULL,
    [statistics_exchange_rate] DECIMAL(9,5) NULL,
    [international_article_number] NVARCHAR(18) NULL,
    [profit_center_code] NVARCHAR(10) NULL,
    [material_group4] NVARCHAR(3) NULL,
    [entered_material_code] NVARCHAR(20) NULL,
    [controlling_area_code] NVARCHAR(4) NULL,
    [profitability_segment] NVARCHAR(10) NULL,
    [credit_price] DECIMAL(11,2) NULL,
    [credit_active_flag] NVARCHAR(1) NULL,
    [customer_group_sales_order] NVARCHAR(2) NULL,
    [destination_country_order] NVARCHAR(3) NULL,
    [manual_pricing_flag] NVARCHAR(1) NULL,
    [price_list_order] NVARCHAR(2) NULL,
    [region_order] NVARCHAR(3) NULL,
    [sales_organization_order] NVARCHAR(4) NULL,
    [distribution_channel_order] NVARCHAR(2) NULL,
    [document_category] NVARCHAR(1) NULL,
    [tax_amount] DECIMAL(13,2) NULL,
    [order_reason] NVARCHAR(3) NULL,
    [payment_guarantee_form] NVARCHAR(2) NULL,
    [gross_amount] DECIMAL(15,2) NULL,
    [exchange_rate_date] DATETIME NULL,
    [is_obsolete] INT NOT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_sales_invoice_item_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL
  );
  CREATE UNIQUE INDEX [ux_sap_sales_invoice_item]
    ON [dbo].[takt_logistics_sales_billing_line]
    ([tenant_code], [company_code], [billing_document_code], [line_number]);
END
GO

-- ----------------------------------------
-- 已有表幂等补齐（ALTER 一律 NULL，避免存量失败）
-- ----------------------------------------
-- Core：仅 tenant_code；禁止 company/plant/culture
DECLARE @core_table SYSNAME;
DECLARE @core_ddl NVARCHAR(400);
DECLARE core_tbl CURSOR LOCAL FAST_FORWARD FOR
SELECT v.n FROM (VALUES
  (N'takt_foundation_admin_division'),
  (N'takt_logistics_procurement_manufacturer_material'),
  (N'takt_logistics_sales_seller_material')
) v(n);
OPEN core_tbl;
FETCH NEXT FROM core_tbl INTO @core_table;
WHILE @@FETCH_STATUS = 0
BEGIN
  IF OBJECT_ID(N'dbo.' + @core_table, N'U') IS NOT NULL
  BEGIN
    IF COL_LENGTH(N'dbo.' + @core_table, N'tenant_code') IS NULL
    BEGIN
      SET @core_ddl = N'ALTER TABLE [dbo].[' + @core_table + N'] ADD [tenant_code] VARCHAR(3) NULL;';
      EXEC sys.sp_executesql @core_ddl;
    END
    IF COL_LENGTH(N'dbo.' + @core_table, N'is_deleted') IS NULL
    BEGIN
      SET @core_ddl = N'ALTER TABLE [dbo].[' + @core_table + N'] ADD [is_deleted] INT NULL;';
      EXEC sys.sp_executesql @core_ddl;
    END
    IF COL_LENGTH(N'dbo.' + @core_table, N'created_at') IS NULL
    BEGIN
      SET @core_ddl = N'ALTER TABLE [dbo].[' + @core_table + N'] ADD [created_at] DATETIME NULL;';
      EXEC sys.sp_executesql @core_ddl;
    END
    IF COL_LENGTH(N'dbo.' + @core_table, N'company_code') IS NOT NULL
    BEGIN
      SET @core_ddl = N'ALTER TABLE [dbo].[' + @core_table + N'] DROP COLUMN [company_code];';
      EXEC sys.sp_executesql @core_ddl;
    END
    IF COL_LENGTH(N'dbo.' + @core_table, N'plant_code') IS NOT NULL
    BEGIN
      SET @core_ddl = N'ALTER TABLE [dbo].[' + @core_table + N'] DROP COLUMN [plant_code];';
      EXEC sys.sp_executesql @core_ddl;
    END
    IF COL_LENGTH(N'dbo.' + @core_table, N'culture_code') IS NOT NULL
    BEGIN
      SET @core_ddl = N'ALTER TABLE [dbo].[' + @core_table + N'] DROP COLUMN [culture_code];';
      EXEC sys.sp_executesql @core_ddl;
    END
  END
  FETCH NEXT FROM core_tbl INTO @core_table;
END
CLOSE core_tbl;
DEALLOCATE core_tbl;
GO

-- Company：TaktCompanyEntityBase → tenant_code + company_code + culture_code + plant_code
DECLARE @company_table SYSNAME;
DECLARE @ddl NVARCHAR(400);
DECLARE company_tbl CURSOR LOCAL FAST_FORWARD FOR
SELECT v.n FROM (VALUES
  (N'takt_logistics_manufacturing_bom_material_cost_line'),
  (N'takt_logistics_manufacturing_bom_material_cost_header'),
  (N'takt_logistics_procurement_purchase_condition_header'),
  (N'takt_logistics_procurement_purchase_condition_line'),
  (N'takt_logistics_procurement_purchase_condition_scale_quantity'),
  (N'takt_logistics_procurement_purchase_condition_scale_value'),
  (N'takt_logistics_sales_condition_header'),
  (N'takt_logistics_sales_condition_line'),
  (N'takt_logistics_sales_condition_scale_quantity'),
  (N'takt_logistics_sales_condition_scale_value'),
  (N'takt_logistics_procurement_supplier'),
  (N'takt_logistics_sales_customer'),
  (N'takt_logistics_procurement_purchase_order_header'),
  (N'takt_logistics_procurement_purchase_order_line'),
  (N'takt_logistics_sales_order_header'),
  (N'takt_logistics_sales_order_line'),
  (N'takt_logistics_materials_packaging_material'),
  (N'takt_logistics_materials_material_document_header'),
  (N'takt_logistics_materials_material_document_line'),
  (N'takt_logistics_procurement_purchase_invoice_header'),
  (N'takt_logistics_procurement_purchase_invoice_line'),
  (N'takt_logistics_sales_billing_header'),
  (N'takt_logistics_sales_billing_line')
) v(n);
OPEN company_tbl;
FETCH NEXT FROM company_tbl INTO @company_table;
WHILE @@FETCH_STATUS = 0
BEGIN
  IF OBJECT_ID(N'dbo.' + @company_table, N'U') IS NOT NULL
  BEGIN
    IF COL_LENGTH(N'dbo.' + @company_table, N'tenant_code') IS NULL
    BEGIN
      SET @ddl = N'ALTER TABLE [dbo].[' + @company_table + N'] ADD [tenant_code] VARCHAR(3) NULL;';
      EXEC sys.sp_executesql @ddl;
    END
    IF COL_LENGTH(N'dbo.' + @company_table, N'company_code') IS NULL
    BEGIN
      SET @ddl = N'ALTER TABLE [dbo].[' + @company_table + N'] ADD [company_code] VARCHAR(4) NULL;';
      EXEC sys.sp_executesql @ddl;
    END
    IF COL_LENGTH(N'dbo.' + @company_table, N'culture_code') IS NULL
    BEGIN
      SET @ddl = N'ALTER TABLE [dbo].[' + @company_table + N'] ADD [culture_code] VARCHAR(5) NULL;';
      EXEC sys.sp_executesql @ddl;
    END
    IF COL_LENGTH(N'dbo.' + @company_table, N'plant_code') IS NULL
    BEGIN
      SET @ddl = N'ALTER TABLE [dbo].[' + @company_table + N'] ADD [plant_code] NVARCHAR(4) NULL;';
      EXEC sys.sp_executesql @ddl;
    END
    IF COL_LENGTH(N'dbo.' + @company_table, N'is_deleted') IS NULL
    BEGIN
      SET @ddl = N'ALTER TABLE [dbo].[' + @company_table + N'] ADD [is_deleted] INT NULL;';
      EXEC sys.sp_executesql @ddl;
    END
    IF COL_LENGTH(N'dbo.' + @company_table, N'created_at') IS NULL
    BEGIN
      SET @ddl = N'ALTER TABLE [dbo].[' + @company_table + N'] ADD [created_at] DATETIME NULL;';
      EXEC sys.sp_executesql @ddl;
    END
  END
  FETCH NEXT FROM company_tbl INTO @company_table;
END
CLOSE company_tbl;
DEALLOCATE company_tbl;
GO

-- 实体有、旧 CREATE 缺的业务列
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_bom_material_cost_header', N'material_type') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_bom_material_cost_header] ADD [material_type] NVARCHAR(4) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_manufacturing_bom_material_cost_header', N'latest_purchase_cost') IS NULL
  ALTER TABLE [dbo].[takt_logistics_manufacturing_bom_material_cost_header] ADD [latest_purchase_cost] DECIMAL(18,5) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_condition_header', N'material_description') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_condition_header] ADD [material_description] NVARCHAR(40) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_condition_header', N'material_description') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_condition_header] ADD [material_description] NVARCHAR(40) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_customer', N'tax_classification') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_customer] ADD [tax_classification] NVARCHAR(4) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_customer', N'sales_organization') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_customer] ADD [sales_organization] VARCHAR(4) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_supplier', N'purchasing_organization') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_supplier] ADD [purchasing_organization] VARCHAR(4) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_supplier', N'withholding_tax_type') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_supplier] ADD [withholding_tax_type] VARCHAR(2) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_supplier', N'withholding_tax_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_supplier] ADD [withholding_tax_code] VARCHAR(2) NULL;
GO

-- posted_by：旧暂存表缺列时补齐（物料凭证主 / 采购发票主 / 销售发票主）
IF COL_LENGTH(N'dbo.takt_logistics_materials_material_document_header', N'posted_by') IS NULL
  ALTER TABLE [dbo].[takt_logistics_materials_material_document_header] ADD [posted_by] NVARCHAR(6) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_invoice_header', N'posted_by') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_invoice_header] ADD [posted_by] NVARCHAR(6) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_billing_header', N'posted_by') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_billing_header] ADD [posted_by] NVARCHAR(6) NULL;
GO

-- sales_by / sales_employee_* → sales_group（对齐 TaktSalesOrder.SalesGroup）
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'sales_group') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [sales_group] NVARCHAR(3) NULL;
GO
IF OBJECT_ID(N'dbo.takt_logistics_sales_order_header', N'U') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'sales_by') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'sales_group') IS NOT NULL
  UPDATE [dbo].[takt_logistics_sales_order_header]
  SET [sales_group] = LEFT(LTRIM(RTRIM([sales_by])), 3)
  WHERE [sales_group] IS NULL AND NULLIF(LTRIM(RTRIM([sales_by])), N'') IS NOT NULL;
GO
IF OBJECT_ID(N'dbo.takt_logistics_sales_order_header', N'U') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'sales_employee_name') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'sales_group') IS NOT NULL
  UPDATE [dbo].[takt_logistics_sales_order_header]
  SET [sales_group] = LEFT(LTRIM(RTRIM([sales_employee_name])), 3)
  WHERE [sales_group] IS NULL AND NULLIF(LTRIM(RTRIM([sales_employee_name])), N'') IS NOT NULL;
GO

-- default_culture 不是实体列；有值则迁到 culture_code 再删
IF OBJECT_ID(N'dbo.takt_logistics_procurement_supplier', N'U') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_procurement_supplier', N'default_culture') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_procurement_supplier', N'culture_code') IS NOT NULL
  UPDATE [dbo].[takt_logistics_procurement_supplier]
  SET [culture_code] = [default_culture]
  WHERE [culture_code] IS NULL AND [default_culture] IS NOT NULL;
GO
IF OBJECT_ID(N'dbo.takt_logistics_procurement_supplier', N'U') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_procurement_supplier', N'default_culture') IS NOT NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_supplier] DROP COLUMN [default_culture];
GO
IF OBJECT_ID(N'dbo.takt_logistics_sales_customer', N'U') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_sales_customer', N'default_culture') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_sales_customer', N'culture_code') IS NOT NULL
  UPDATE [dbo].[takt_logistics_sales_customer]
  SET [culture_code] = [default_culture]
  WHERE [culture_code] IS NULL AND [default_culture] IS NOT NULL;
GO
IF OBJECT_ID(N'dbo.takt_logistics_sales_customer', N'U') IS NOT NULL
  AND COL_LENGTH(N'dbo.takt_logistics_sales_customer', N'default_culture') IS NOT NULL
  ALTER TABLE [dbo].[takt_logistics_sales_customer] DROP COLUMN [default_culture];
GO

-- 销售订单 / 采购订单主表新增列
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'sales_order_type') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [sales_order_type] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'order_reason') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [order_reason] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'sales_organization') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [sales_organization] NVARCHAR(4) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'pricing_procedure') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [pricing_procedure] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'invoice_type') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [invoice_type] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'purchase_order_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [purchase_order_code] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'purchase_order_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [purchase_order_date] DATETIME NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'purchase_order_type') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [purchase_order_type] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'payment_terms') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [payment_terms] NVARCHAR(40) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'pricing_procedure') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [pricing_procedure] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'payment_method') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ADD [payment_method] VARCHAR(40) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_header', N'payment_method') < 40
BEGIN
  DECLARE @so_pay_df SYSNAME = (
    SELECT dc.name
    FROM sys.default_constraints AS dc
    INNER JOIN sys.columns AS c
      ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.takt_logistics_sales_order_header')
      AND c.name = N'payment_method');
  IF @so_pay_df IS NOT NULL
    EXEC(N'ALTER TABLE [dbo].[takt_logistics_sales_order_header] DROP CONSTRAINT [' + @so_pay_df + N']');
  ALTER TABLE [dbo].[takt_logistics_sales_order_header] ALTER COLUMN [payment_method] VARCHAR(40) NULL;
END
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_header', N'payment_method') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_header] ADD [payment_method] VARCHAR(40) NULL;
GO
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
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'pricing_condition_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [pricing_condition_code] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'pricing_condition_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [pricing_condition_line_number] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'sales_quotation_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [sales_quotation_code] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'sales_quotation_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [sales_quotation_line_number] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'required_delivery_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [required_delivery_date] DATETIME NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'actual_delivery_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [actual_delivery_date] DATETIME NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'planned_delivery_time') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [planned_delivery_time] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'min_order_quantity') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [min_order_quantity] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'target_quantity') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [target_quantity] DECIMAL(18,5) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'shipped_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [shipped_amount] DECIMAL(18,2) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'received_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [received_amount] DECIMAL(18,2) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'gross_weight') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [gross_weight] DECIMAL(18,10) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'net_weight') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [net_weight] DECIMAL(18,10) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'weight_unit') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [weight_unit] NVARCHAR(3) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'volume') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [volume] DECIMAL(18,10) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'volume_unit') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [volume_unit] NVARCHAR(3) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_sales_order_line', N'profit_center_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_sales_order_line] ADD [profit_center_code] NVARCHAR(4) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_condition_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_condition_code] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_condition_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_condition_line_number] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'supplier_material_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [supplier_material_code] NVARCHAR(40) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'pricing_condition_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_condition_code] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'pricing_condition_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_condition_line_number] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_request_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_request_code] NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'purchase_request_line_number') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [purchase_request_line_number] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'required_arrival_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [required_arrival_date] DATETIME NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'actual_arrival_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [actual_arrival_date] DATETIME NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'planned_delivery_time') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [planned_delivery_time] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'min_order_quantity') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [min_order_quantity] INT NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'received_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [received_amount] DECIMAL(18,2) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'paid_amount') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [paid_amount] DECIMAL(18,2) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'tax_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [tax_code] NVARCHAR(4) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'pricing_date') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [pricing_date] DATETIME NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'gross_weight') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [gross_weight] DECIMAL(18,10) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'net_weight') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [net_weight] DECIMAL(18,10) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'weight_unit') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [weight_unit] NVARCHAR(3) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'volume') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [volume] DECIMAL(18,10) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'volume_unit') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [volume_unit] NVARCHAR(3) NULL;
GO
IF COL_LENGTH(N'dbo.takt_logistics_procurement_purchase_order_line', N'profit_center_code') IS NULL
  ALTER TABLE [dbo].[takt_logistics_procurement_purchase_order_line] ADD [profit_center_code] NVARCHAR(4) NULL;
GO

-- 税收代码 / 税务条件（sync_tax_code / sync_tax_cond）
IF OBJECT_ID(N'dbo.takt_accounting_financial_tax_code', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_tax_code] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [tax_procedure_code] VARCHAR(6) NOT NULL,
    [tax_code] VARCHAR(2) NOT NULL,
    [tax_category] VARCHAR(1) NOT NULL,
    [description] NVARCHAR(50) NOT NULL,
    [sort_order] INT NOT NULL CONSTRAINT [df_sap_tax_code_sort] DEFAULT (0),
    [tax_code_status] INT NOT NULL CONSTRAINT [df_sap_tax_code_status] DEFAULT (1),
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_tax_code_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL,
    CONSTRAINT [pk_sap_tax_code] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_tax_code]
    ON [dbo].[takt_accounting_financial_tax_code] ([tenant_code], [company_code], [tax_procedure_code], [tax_code], [tax_category]);
END
GO
IF OBJECT_ID(N'dbo.takt_accounting_financial_tax_condition', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_tax_condition] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [application_code] VARCHAR(2) NOT NULL,
    [condition_type] VARCHAR(4) NOT NULL,
    [country_code] NVARCHAR(2) NOT NULL,
    [tax_code] VARCHAR(2) NOT NULL,
    [condition_record_code] NVARCHAR(10) NOT NULL,
    [sort_order] INT NOT NULL CONSTRAINT [df_sap_tax_condition_sort] DEFAULT (0),
    [tax_condition_status] INT NOT NULL CONSTRAINT [df_sap_tax_condition_status] DEFAULT (1),
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_tax_condition_is_deleted] DEFAULT (0),
    [created_at] DATETIME NULL,
    CONSTRAINT [pk_sap_tax_condition] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_tax_condition]
    ON [dbo].[takt_accounting_financial_tax_condition] ([tenant_code], [company_code], [application_code], [country_code], [tax_code], [condition_record_code]);
END
GO

-- 会计凭证 / 总账凭证 / 应付凭证 / 应收凭证（sync_av / sync_gl / sync_ap / sync_ar）

-- 会计凭证主（sync_av）
IF OBJECT_ID(N'dbo.takt_accounting_financial_accounting_voucher_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_accounting_voucher_header] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [accounting_voucher_code] NVARCHAR(40) NOT NULL,
    [accounting_voucher_type] NVARCHAR(20) NOT NULL,
    [controlling_area_code] NVARCHAR(4) NULL,
    [document_date] DATETIME NOT NULL,
    [posting_date] DATETIME NOT NULL,
    [period_code] NVARCHAR(7) NOT NULL,
    [voucher_currency_code] NVARCHAR(3) NOT NULL,
    [exchange_rate] DECIMAL(18,6) NOT NULL,
    [exchange_rate_type] NVARCHAR(1) NOT NULL,
    [reference_code] NVARCHAR(40) NULL,
    [header_text] NVARCHAR(200) NULL,
    [base_currency_code] NVARCHAR(3) NOT NULL,
    [is_calculate_tax] INT NOT NULL,
    [is_tax_detail_changed] INT NOT NULL,
    [is_reversal] INT NOT NULL,
    [reversal_reason] NVARCHAR(2) NULL,
    [reversal_indicator] NVARCHAR(40) NULL,
    [reversal_about] NVARCHAR(40) NULL,
    [reference_transaction] NVARCHAR(40) NULL,
    [field_reference_key] NVARCHAR(40) NULL,
    [transaction_code] NVARCHAR(40) NULL,
    [posted_by] NVARCHAR(40) NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_av_hdr_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_av_hdr] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_av_hdr]
    ON [dbo].[takt_accounting_financial_accounting_voucher_header] ([tenant_code], [company_code], [accounting_voucher_code]);
END
GO

-- 会计凭证明细（sync_av）
IF OBJECT_ID(N'dbo.takt_accounting_financial_accounting_voucher_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_accounting_voucher_line] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [accounting_voucher_header_id] BIGINT NULL,
    [accounting_voucher_code] NVARCHAR(40) NOT NULL,
    [line_number] INT NOT NULL,
    [clearing_date] DATETIME NULL,
    [clearing_entry_date] DATETIME NULL,
    [clearing_voucher_code] NVARCHAR(40) NULL,
    [debit_credit_indicator] NVARCHAR(20) NOT NULL,
    [cost_center_code] NVARCHAR(6) NULL,
    [profit_center_code] NVARCHAR(4) NULL,
    [account_type] NVARCHAR(1) NOT NULL,
    [account_title_code] NVARCHAR(40) NOT NULL,
    [account_title_name] NVARCHAR(200) NULL,
    [general_ledger_amount] DECIMAL(18,2) NOT NULL,
    [general_ledger_currency_code] NVARCHAR(3) NOT NULL,
    [voucher_amount] DECIMAL(18,2) NOT NULL,
    [amount] DECIMAL(18,2) NOT NULL,
    [is_bs] INT NOT NULL,
    [is_pl] INT NOT NULL,
    [material_code] NVARCHAR(20) NULL,
    [quantity] DECIMAL(18,3) NOT NULL,
    [base_unit] NVARCHAR(3) NULL,
    [customer_code] NVARCHAR(10) NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [payment_method] NVARCHAR(40) NULL,
    [line_text] NVARCHAR(200) NULL,
    [invoice_reference_code] NVARCHAR(40) NULL,
    [tax_code] NVARCHAR(2) NULL,
    [net_amount] DECIMAL(18,2) NOT NULL,
    [tax_amount] DECIMAL(18,2) NOT NULL,
    [cost_element_code] NVARCHAR(4) NULL,
    [is_obsolete] INT NOT NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_av_line_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_av_line] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_av_line]
    ON [dbo].[takt_accounting_financial_accounting_voucher_line] ([tenant_code], [company_code], [accounting_voucher_code], [line_number]);
END
GO

-- 总账凭证主（sync_gl）
IF OBJECT_ID(N'dbo.takt_accounting_financial_general_ledger_voucher_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_general_ledger_voucher_header] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [general_ledger_voucher_code] NVARCHAR(40) NOT NULL,
    [line_number] INT NOT NULL,
    [account_title_code] NVARCHAR(40) NULL,
    [period_code] NVARCHAR(7) NOT NULL,
    [posting_date] DATETIME NOT NULL,
    [document_date] DATETIME NOT NULL,
    [assignment] NVARCHAR(40) NULL,
    [reference_code] NVARCHAR(40) NULL,
    [general_ledger_voucher_type] NVARCHAR(20) NOT NULL,
    [controlling_area_code] NVARCHAR(4) NULL,
    [debit_credit_indicator] NVARCHAR(20) NULL,
    [tax_code] NVARCHAR(2) NULL,
    [amount] DECIMAL(18,2) NOT NULL,
    [base_currency_code] NVARCHAR(3) NOT NULL,
    [voucher_amount] DECIMAL(18,2) NOT NULL,
    [general_ledger_amount] DECIMAL(18,2) NOT NULL,
    [general_ledger_currency_code] NVARCHAR(3) NOT NULL,
    [tax_amount] DECIMAL(18,2) NOT NULL,
    [header_text] NVARCHAR(200) NULL,
    [is_reverse_posting] INT NOT NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_gl_hdr_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_gl_hdr] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_gl_hdr]
    ON [dbo].[takt_accounting_financial_general_ledger_voucher_header] ([tenant_code], [company_code], [general_ledger_voucher_code]);
END
GO

-- 总账凭证明细（sync_gl）
IF OBJECT_ID(N'dbo.takt_accounting_financial_general_ledger_voucher_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_general_ledger_voucher_line] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [general_ledger_voucher_header_id] BIGINT NULL,
    [general_ledger_voucher_code] NVARCHAR(40) NOT NULL,
    [line_number] INT NOT NULL,
    [account_title_code] NVARCHAR(40) NOT NULL,
    [clearing_date] DATETIME NULL,
    [clearing_voucher_code] NVARCHAR(40) NULL,
    [assignment] NVARCHAR(40) NULL,
    [reference_code] NVARCHAR(40) NULL,
    [general_ledger_voucher_type] NVARCHAR(20) NOT NULL,
    [debit_credit_indicator] NVARCHAR(20) NOT NULL,
    [tax_code] NVARCHAR(2) NULL,
    [amount] DECIMAL(18,2) NOT NULL,
    [base_currency_code] NVARCHAR(3) NOT NULL,
    [foreign_amount] DECIMAL(18,2) NOT NULL,
    [tax_amount] DECIMAL(18,2) NOT NULL,
    [line_text] NVARCHAR(200) NULL,
    [cost_center_code] NVARCHAR(6) NULL,
    [profit_center_code] NVARCHAR(4) NULL,
    [is_open_item] INT NOT NULL,
    [is_reversal_clearing] INT NOT NULL,
    [is_reversal] INT NOT NULL,
    [is_voucher_archived] INT NOT NULL,
    [general_ledger_amount] DECIMAL(18,2) NOT NULL,
    [general_ledger_currency_code] NVARCHAR(3) NOT NULL,
    [is_reverse_posting] INT NOT NULL,
    [is_obsolete] INT NOT NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_gl_line_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_gl_line] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_gl_line]
    ON [dbo].[takt_accounting_financial_general_ledger_voucher_line] ([tenant_code], [company_code], [general_ledger_voucher_code], [line_number]);
END
GO

-- 应付凭证主（sync_ap）
IF OBJECT_ID(N'dbo.takt_accounting_financial_payable_voucher_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_payable_voucher_header] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [payable_voucher_code] NVARCHAR(40) NOT NULL,
    [line_number] INT NOT NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [period_code] NVARCHAR(7) NOT NULL,
    [posting_date] DATETIME NOT NULL,
    [document_date] DATETIME NOT NULL,
    [reference_code] NVARCHAR(40) NULL,
    [payable_voucher_type] NVARCHAR(20) NOT NULL,
    [controlling_area_code] NVARCHAR(4) NULL,
    [debit_credit_indicator] NVARCHAR(20) NULL,
    [amount] DECIMAL(18,2) NOT NULL,
    [base_currency_code] NVARCHAR(3) NOT NULL,
    [voucher_amount] DECIMAL(18,2) NOT NULL,
    [tax_code] NVARCHAR(2) NULL,
    [tax_amount] DECIMAL(18,2) NOT NULL,
    [header_text] NVARCHAR(200) NULL,
    [account_title_code] NVARCHAR(40) NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [payment_method] NVARCHAR(40) NULL,
    [is_voucher_archived] INT NOT NULL,
    [general_ledger_currency_code] NVARCHAR(3) NOT NULL,
    [general_ledger_amount] DECIMAL(18,2) NOT NULL,
    [is_reverse_posting] INT NOT NULL,
    [assignment] NVARCHAR(40) NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_ap_hdr_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_ap_hdr] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_ap_hdr]
    ON [dbo].[takt_accounting_financial_payable_voucher_header] ([tenant_code], [company_code], [payable_voucher_code]);
END
GO

-- 应付凭证明细（sync_ap）
IF OBJECT_ID(N'dbo.takt_accounting_financial_payable_voucher_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_payable_voucher_line] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [payable_voucher_header_id] BIGINT NULL,
    [payable_voucher_code] NVARCHAR(40) NOT NULL,
    [line_number] INT NOT NULL,
    [supplier_code] NVARCHAR(10) NULL,
    [clearing_date] DATETIME NULL,
    [clearing_voucher_code] NVARCHAR(40) NULL,
    [assignment] NVARCHAR(40) NULL,
    [reference_code] NVARCHAR(40) NULL,
    [payable_voucher_type] NVARCHAR(20) NOT NULL,
    [debit_credit_indicator] NVARCHAR(20) NOT NULL,
    [amount] DECIMAL(18,2) NOT NULL,
    [base_currency_code] NVARCHAR(3) NOT NULL,
    [voucher_amount] DECIMAL(18,2) NOT NULL,
    [tax_code] NVARCHAR(2) NULL,
    [tax_amount] DECIMAL(18,2) NOT NULL,
    [line_text] NVARCHAR(200) NULL,
    [account_title_code] NVARCHAR(40) NOT NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [payment_method] NVARCHAR(40) NULL,
    [invoice_reference_code] NVARCHAR(40) NULL,
    [invoice_reference_line_number] INT NULL,
    [is_voucher_archived] INT NOT NULL,
    [general_ledger_currency_code] NVARCHAR(3) NOT NULL,
    [general_ledger_amount] DECIMAL(18,2) NOT NULL,
    [is_reverse_posting] INT NOT NULL,
    [cost_center_code] NVARCHAR(6) NULL,
    [profit_center_code] NVARCHAR(4) NULL,
    [is_obsolete] INT NOT NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_ap_line_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_ap_line] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_ap_line]
    ON [dbo].[takt_accounting_financial_payable_voucher_line] ([tenant_code], [company_code], [payable_voucher_code], [line_number]);
END
GO

-- 应收凭证主（sync_ar）
IF OBJECT_ID(N'dbo.takt_accounting_financial_receivable_voucher_header', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_receivable_voucher_header] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [receivable_voucher_code] NVARCHAR(40) NOT NULL,
    [line_number] INT NOT NULL,
    [customer_code] NVARCHAR(10) NULL,
    [period_code] NVARCHAR(7) NOT NULL,
    [posting_date] DATETIME NOT NULL,
    [document_date] DATETIME NOT NULL,
    [reference_code] NVARCHAR(40) NULL,
    [receivable_voucher_type] NVARCHAR(20) NOT NULL,
    [controlling_area_code] NVARCHAR(4) NULL,
    [debit_credit_indicator] NVARCHAR(20) NULL,
    [amount] DECIMAL(18,2) NOT NULL,
    [base_currency_code] NVARCHAR(3) NOT NULL,
    [voucher_amount] DECIMAL(18,2) NOT NULL,
    [tax_code] NVARCHAR(2) NULL,
    [tax_amount] DECIMAL(18,2) NOT NULL,
    [valuation_difference] DECIMAL(18,2) NOT NULL,
    [header_text] NVARCHAR(200) NULL,
    [account_title_code] NVARCHAR(40) NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [payment_method] NVARCHAR(40) NULL,
    [invoice_reference_code] NVARCHAR(40) NULL,
    [invoice_reference_line_number] INT NULL,
    [billing_voucher_code] NVARCHAR(40) NULL,
    [general_ledger_currency_code] NVARCHAR(3) NOT NULL,
    [general_ledger_amount] DECIMAL(18,2) NOT NULL,
    [is_reverse_posting] INT NOT NULL,
    [assignment] NVARCHAR(40) NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_ar_hdr_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_ar_hdr] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_ar_hdr]
    ON [dbo].[takt_accounting_financial_receivable_voucher_header] ([tenant_code], [company_code], [receivable_voucher_code]);
END
GO

-- 应收凭证明细（sync_ar）
IF OBJECT_ID(N'dbo.takt_accounting_financial_receivable_voucher_line', N'U') IS NULL
BEGIN
  CREATE TABLE [dbo].[takt_accounting_financial_receivable_voucher_line] (
    [id] BIGINT NOT NULL,
    [plant_code] NVARCHAR(4) NOT NULL,
    [receivable_voucher_header_id] BIGINT NULL,
    [receivable_voucher_code] NVARCHAR(40) NOT NULL,
    [line_number] INT NOT NULL,
    [customer_code] NVARCHAR(10) NULL,
    [clearing_date] DATETIME NULL,
    [clearing_voucher_code] NVARCHAR(40) NULL,
    [assignment] NVARCHAR(40) NULL,
    [reference_code] NVARCHAR(40) NULL,
    [receivable_voucher_type] NVARCHAR(20) NOT NULL,
    [debit_credit_indicator] NVARCHAR(20) NOT NULL,
    [amount] DECIMAL(18,2) NOT NULL,
    [base_currency_code] NVARCHAR(3) NOT NULL,
    [voucher_amount] DECIMAL(18,2) NOT NULL,
    [tax_code] NVARCHAR(2) NULL,
    [tax_amount] DECIMAL(18,2) NOT NULL,
    [line_text] NVARCHAR(200) NULL,
    [account_title_code] NVARCHAR(40) NOT NULL,
    [payment_terms] NVARCHAR(40) NULL,
    [payment_method] NVARCHAR(40) NULL,
    [invoice_reference_code] NVARCHAR(40) NULL,
    [invoice_reference_line_number] INT NULL,
    [billing_voucher_code] NVARCHAR(40) NULL,
    [general_ledger_currency_code] NVARCHAR(3) NOT NULL,
    [general_ledger_amount] DECIMAL(18,2) NOT NULL,
    [is_reverse_posting] INT NOT NULL,
    [cost_center_code] NVARCHAR(6) NULL,
    [profit_center_code] NVARCHAR(4) NULL,
    [is_obsolete] INT NOT NULL,
    [tenant_code] VARCHAR(3) NOT NULL,
    [company_code] VARCHAR(4) NOT NULL,
    [culture_code] VARCHAR(5) NOT NULL,
    [ext_field] NVARCHAR(MAX) NULL,
    [remark] NVARCHAR(500) NULL,
    [is_deleted] INT NOT NULL CONSTRAINT [df_sap_ar_line_is_deleted] DEFAULT (0),
    [created_by] BIGINT NULL,
    [created_at] DATETIME NULL,
    [updated_by] BIGINT NULL,
    [updated_at] DATETIME NULL,
    [deleted_by] BIGINT NULL,
    [deleted_at] DATETIME NULL,
    CONSTRAINT [pk_sap_ar_line] PRIMARY KEY CLUSTERED ([id])
  );
  CREATE UNIQUE INDEX [ux_sap_ar_line]
    ON [dbo].[takt_accounting_financial_receivable_voucher_line] ([tenant_code], [company_code], [receivable_voucher_code], [line_number]);
END
GO
