// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：profitCenterVoucher.types.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/financial 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 利润中心凭证 一行对应一个工厂、一张凭证的一个序号。名称类字段为冗余快照。
 * 对应前端 TaktProfitCenterVoucherDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ProfitCenterVoucher
 * @description 对应后端 TaktProfitCenterVoucherDto
 */
export interface ProfitCenterVoucher extends CompanyDtoBase {
  /**
   * ProfitCenterVoucherID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  profitCenterVoucherId: string;

  /**
   * 会计期间（YYYY-MM）
   */
  periodCode: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 凭证编号（租户+公司+工厂内与序号共同唯一）
   */
  profitCenterVoucherCode: string;

  /**
   * 序号（凭证行号）
   */
  lineNumber: number;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
   */
  customerName1?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode: string;

  /**
   * 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
   */
  profitCenterName: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 交易数量（基本单位数量）
   */
  transactionQuantity: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit: string;

  /**
   * 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  transactionCurrencyCode: string;

  /**
   * 交易金额
   */
  transactionAmount: number;

  /**
   * 参考凭证
   */
  referenceVoucherCode: string;

  /**
   * 参考序号
   */
  referenceLineNumber: number;

  /**
   * 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
   */
  debitCreditIndicator: string;

  /**
   * 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
   */
  accountTitleCode: string;

  /**
   * 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
   */
  profitCenterVoucherType: string;

  /**
   * 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
   */
  profitCenterVoucherName: string;

  /**
   * 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
   */
  prodOrderType?: string;

  /**
   * 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
   */
  prodOrderCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
   */
  movementType?: string;

  /**
   * 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
   */
  purchaseOrderCode?: string;

  /**
   * 采购订单序号（对应采购订单行 LineNumber）
   */
  purchaseOrderLineNumber?: number;

  /**
   * 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
   */
  salesOrderCode?: string;

  /**
   * 销售订单序号（对应销售订单行 LineNumber）
   */
  salesOrderLineNumber?: number;

  /**
   * 过帐人
   */
  postedBy: string;

}


/**
 * ProfitCenterVoucher 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 ProfitCenterVoucherQuery
 * @description 对应后端 TaktProfitCenterVoucherQueryDto
 */
export interface ProfitCenterVoucherQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 会计期间（YYYY-MM）
   */
  periodCode?: string;

  /**
   * 凭证日期（业务制单日）（范围查询-开始）
   */
  documentDateStart?: string;

  /**
   * 凭证日期（业务制单日）（范围查询-结束）
   */
  documentDateEnd?: string;

  /**
   * 过帐日期（范围查询-开始）
   */
  postingDateStart?: string;

  /**
   * 过帐日期（范围查询-结束）
   */
  postingDateEnd?: string;

  /**
   * 凭证编号（租户+公司+工厂内与序号共同唯一）
   */
  profitCenterVoucherCode?: string;

  /**
   * 序号（凭证行号）
   */
  lineNumber?: number;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
   */
  customerName1?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
   */
  profitCenterName?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 交易数量（基本单位数量）
   */
  transactionQuantity?: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit?: string;

  /**
   * 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  transactionCurrencyCode?: string;

  /**
   * 交易金额
   */
  transactionAmount?: number;

  /**
   * 参考凭证
   */
  referenceVoucherCode?: string;

  /**
   * 参考序号
   */
  referenceLineNumber?: number;

  /**
   * 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
   */
  debitCreditIndicator?: string;

  /**
   * 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
   */
  accountTitleCode?: string;

  /**
   * 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
   */
  profitCenterVoucherType?: string;

  /**
   * 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
   */
  profitCenterVoucherName?: string;

  /**
   * 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
   */
  prodOrderType?: string;

  /**
   * 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
   */
  prodOrderCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
   */
  movementType?: string;

  /**
   * 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
   */
  purchaseOrderCode?: string;

  /**
   * 采购订单序号（对应采购订单行 LineNumber）
   */
  purchaseOrderLineNumber?: number;

  /**
   * 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
   */
  salesOrderCode?: string;

  /**
   * 销售订单序号（对应销售订单行 LineNumber）
   */
  salesOrderLineNumber?: number;

  /**
   * 过帐人
   */
  postedBy?: string;

  /**
   * 创建时间（范围查询-开始）
   */
  createdAtStart?: string;

  /**
   * 创建时间（范围查询-结束）
   */
  createdAtEnd?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注（模糊查询）
   */
  remark?: string;

}


/**
 * 创建ProfitCenterVoucher DTO
 * 对应前端 ProfitCenterVoucherCreate
 * @description 对应后端 TaktProfitCenterVoucherCreateDto
 */
export interface ProfitCenterVoucherCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode: string;

  /**
   * 会计期间（YYYY-MM）
   */
  periodCode: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 凭证编号（租户+公司+工厂内与序号共同唯一）
   */
  profitCenterVoucherCode: string;

  /**
   * 序号（凭证行号）
   */
  lineNumber: number;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
   */
  customerName1?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode: string;

  /**
   * 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
   */
  profitCenterName: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 交易数量（基本单位数量）
   */
  transactionQuantity: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit: string;

  /**
   * 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  transactionCurrencyCode: string;

  /**
   * 交易金额
   */
  transactionAmount: number;

  /**
   * 参考凭证
   */
  referenceVoucherCode: string;

  /**
   * 参考序号
   */
  referenceLineNumber: number;

  /**
   * 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
   */
  debitCreditIndicator: string;

  /**
   * 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
   */
  accountTitleCode: string;

  /**
   * 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
   */
  profitCenterVoucherType: string;

  /**
   * 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
   */
  profitCenterVoucherName: string;

  /**
   * 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
   */
  prodOrderType?: string;

  /**
   * 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
   */
  prodOrderCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
   */
  movementType?: string;

  /**
   * 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
   */
  purchaseOrderCode?: string;

  /**
   * 采购订单序号（对应采购订单行 LineNumber）
   */
  purchaseOrderLineNumber?: number;

  /**
   * 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
   */
  salesOrderCode?: string;

  /**
   * 销售订单序号（对应销售订单行 LineNumber）
   */
  salesOrderLineNumber?: number;

  /**
   * 过帐人
   */
  postedBy: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * 更新ProfitCenterVoucher DTO
 * 继承 TaktProfitCenterVoucherCreateDto，添加 ProfitCenterVoucherId 字段
 * 对应前端 ProfitCenterVoucherUpdate
 * @description 对应后端 TaktProfitCenterVoucherUpdateDto
 */
export interface ProfitCenterVoucherUpdate extends ProfitCenterVoucherCreate {
  /**
   * ProfitCenterVoucherID（标识要更新的实体）
   */
  profitCenterVoucherId: string;

}


/**
 * ProfitCenterVoucher 导入模板行 DTO
 * 对应前端 ProfitCenterVoucherTemplate
 * @description 对应后端 TaktProfitCenterVoucherTemplateDto
 */
export interface ProfitCenterVoucherTemplate {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 会计期间（YYYY-MM）
   */
  periodCode?: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate?: string;

  /**
   * 过帐日期
   */
  postingDate?: string;

  /**
   * 凭证编号（租户+公司+工厂内与序号共同唯一）
   */
  profitCenterVoucherCode?: string;

  /**
   * 序号（凭证行号）
   */
  lineNumber?: number;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
   */
  customerName1?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
   */
  profitCenterName?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 交易数量（基本单位数量）
   */
  transactionQuantity?: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit?: string;

  /**
   * 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  transactionCurrencyCode?: string;

  /**
   * 交易金额
   */
  transactionAmount?: number;

  /**
   * 参考凭证
   */
  referenceVoucherCode?: string;

  /**
   * 参考序号
   */
  referenceLineNumber?: number;

  /**
   * 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
   */
  debitCreditIndicator?: string;

  /**
   * 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
   */
  accountTitleCode?: string;

  /**
   * 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
   */
  profitCenterVoucherType?: string;

  /**
   * 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
   */
  profitCenterVoucherName?: string;

  /**
   * 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
   */
  prodOrderType?: string;

  /**
   * 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
   */
  prodOrderCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
   */
  movementType?: string;

  /**
   * 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
   */
  purchaseOrderCode?: string;

  /**
   * 采购订单序号（对应采购订单行 LineNumber）
   */
  purchaseOrderLineNumber?: number;

  /**
   * 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
   */
  salesOrderCode?: string;

  /**
   * 销售订单序号（对应销售订单行 LineNumber）
   */
  salesOrderLineNumber?: number;

  /**
   * 过帐人
   */
  postedBy?: string;

  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建人ID(非空;无当前用户时仓储填 900001)
   */
  createdBy?: string;

  /**
   * 创建时间(非空)
   */
  createdAt?: string;

}


/**
 * ProfitCenterVoucher 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 ProfitCenterVoucherImport
 * @description 对应后端 TaktProfitCenterVoucherImportDto
 */
export interface ProfitCenterVoucherImport {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 会计期间（YYYY-MM）
   */
  periodCode?: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate?: string;

  /**
   * 过帐日期
   */
  postingDate?: string;

  /**
   * 凭证编号（租户+公司+工厂内与序号共同唯一）
   */
  profitCenterVoucherCode?: string;

  /**
   * 序号（凭证行号）
   */
  lineNumber?: number;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
   */
  customerName1?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
   */
  profitCenterName?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 交易数量（基本单位数量）
   */
  transactionQuantity?: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit?: string;

  /**
   * 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  transactionCurrencyCode?: string;

  /**
   * 交易金额
   */
  transactionAmount?: number;

  /**
   * 参考凭证
   */
  referenceVoucherCode?: string;

  /**
   * 参考序号
   */
  referenceLineNumber?: number;

  /**
   * 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
   */
  debitCreditIndicator?: string;

  /**
   * 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
   */
  accountTitleCode?: string;

  /**
   * 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName?: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
   */
  profitCenterVoucherType?: string;

  /**
   * 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
   */
  profitCenterVoucherName?: string;

  /**
   * 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
   */
  prodOrderType?: string;

  /**
   * 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
   */
  prodOrderCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
   */
  movementType?: string;

  /**
   * 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
   */
  purchaseOrderCode?: string;

  /**
   * 采购订单序号（对应采购订单行 LineNumber）
   */
  purchaseOrderLineNumber?: number;

  /**
   * 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
   */
  salesOrderCode?: string;

  /**
   * 销售订单序号（对应销售订单行 LineNumber）
   */
  salesOrderLineNumber?: number;

  /**
   * 过帐人
   */
  postedBy?: string;

  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建人ID(非空;无当前用户时仓储填 900001)
   */
  createdBy?: string;

  /**
   * 创建时间(非空)
   */
  createdAt?: string;

}


/**
 * ProfitCenterVoucher 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ProfitCenterVoucherExport
 * @description 对应后端 TaktProfitCenterVoucherExportDto
 */
export interface ProfitCenterVoucherExport {
  /**
   * ProfitCenterVoucherID
   */
  profitCenterVoucherId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 会计期间（YYYY-MM）
   */
  periodCode: string;

  /**
   * 凭证日期（业务制单日）
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 凭证编号（租户+公司+工厂内与序号共同唯一）
   */
  profitCenterVoucherCode: string;

  /**
   * 序号（凭证行号）
   */
  lineNumber: number;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
   */
  customerName1?: string;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode: string;

  /**
   * 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
   */
  profitCenterName: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 交易数量（基本单位数量）
   */
  transactionQuantity: number;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit: string;

  /**
   * 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  transactionCurrencyCode: string;

  /**
   * 交易金额
   */
  transactionAmount: number;

  /**
   * 参考凭证
   */
  referenceVoucherCode: string;

  /**
   * 参考序号
   */
  referenceLineNumber: number;

  /**
   * 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
   */
  debitCreditIndicator: string;

  /**
   * 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
   */
  accountTitleCode: string;

  /**
   * 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
   */
  accountTitleName: string;

  /**
   * 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
   */
  profitCenterVoucherType: string;

  /**
   * 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
   */
  profitCenterVoucherName: string;

  /**
   * 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
   */
  prodOrderType?: string;

  /**
   * 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
   */
  prodOrderCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
   */
  movementType?: string;

  /**
   * 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
   */
  purchaseOrderCode?: string;

  /**
   * 采购订单序号（对应采购订单行 LineNumber）
   */
  purchaseOrderLineNumber?: number;

  /**
   * 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
   */
  salesOrderCode?: string;

  /**
   * 销售订单序号（对应销售订单行 LineNumber）
   */
  salesOrderLineNumber?: number;

  /**
   * 过帐人
   */
  postedBy: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建时间
   */
  createdAt: string;

}

