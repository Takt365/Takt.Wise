// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseConditionHeader.types.ts
// 创建时间：2026-10-30
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { PurchaseConditionLineUpdate } from '@/types/logistics/procurement/conditionItem.types';

/**
 * Takt采购条件实体（定价记录；条件类型 + 供应商 + 物料 + 有效期；含子表 Items）
 * 对应前端 TaktPurchaseConditionHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseConditionHeader
 * @description 对应后端 TaktPurchaseConditionHeaderDto
 */
export interface PurchaseConditionHeader extends CompanyDtoBase {
  /**
   * PurchaseConditionHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseConditionHeaderId: string;

  /**
   * 定价条件编码（租户+公司+工厂内唯一；长度 20；前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：采购条件）
   */
  purchaseConditionCode: string;

  /**
   * 条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）
   */
  priceType: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 基于收货的发票检验（字典 sys_yes_no；0=否 1=是）
   */
  grBasedInvoiceInspection: number;

  /**
   * 定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）
   */
  pricingDateControl: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo: string;

  /**
   * 来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 来源采购询价 名称（填充字段）
   */
  purchaseInquiryHeaderName?: string;

  /**
   * 来源采购询价编码（冗余）
   */
  purchaseInquiryCode?: string;

  /**
   * 可变关键字
   */
  variableKey?: string;

  /**
   * 定价条件行列表（主子表关系） （子表：TaktPurchaseConditionLine）
   */
  lines?: PurchaseConditionLine[];

}

/**
 * PurchaseConditionHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseConditionHeaderQuery
 * @description 对应后端 TaktPurchaseConditionHeaderQueryDto
 */
export interface PurchaseConditionHeaderQuery extends TaktPagedQuery {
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
   * 定价条件编码（租户+公司+工厂内唯一；长度 20；前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：采购条件）
   */
  purchaseConditionCode?: string;

  /**
   * 条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）
   */
  priceType?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 基于收货的发票检验（字典 sys_yes_no；0=否 1=是）
   */
  grBasedInvoiceInspection?: number;

  /**
   * 定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）
   */
  pricingDateControl?: number;

  /**
   * 有效起始日（范围查询-开始）
   */
  validFromStart?: string;

  /**
   * 有效起始日（范围查询-结束）
   */
  validFromEnd?: string;

  /**
   * 有效截止日（范围查询-开始）
   */
  validToStart?: string;

  /**
   * 有效截止日（范围查询-结束）
   */
  validToEnd?: string;

  /**
   * 来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 来源采购询价编码（冗余）
   */
  purchaseInquiryCode?: string;

  /**
   * 可变关键字
   */
  variableKey?: string;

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
 * 创建PurchaseConditionHeader DTO
 * 对应前端 PurchaseConditionHeaderCreate
 * @description 对应后端 TaktPurchaseConditionHeaderCreateDto
 */
export interface PurchaseConditionHeaderCreate {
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
   * 定价条件编码（租户+公司+工厂内唯一；长度 20；前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：采购条件）
   */
  purchaseConditionCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）
   */
  priceType: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 基于收货的发票检验（字典 sys_yes_no；0=否 1=是）
   */
  grBasedInvoiceInspection: number;

  /**
   * 定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）
   */
  pricingDateControl: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo: string;

  /**
   * 来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 来源采购询价编码（冗余）
   */
  purchaseInquiryCode?: string;

  /**
   * 可变关键字
   */
  variableKey?: string;

  /**
   * 定价条件行列表（主子表关系）（子表，级联保存）
   */
  lines?: PurchaseConditionLineCreate[];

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
 * 更新PurchaseConditionHeader DTO
 * 继承 TaktPurchaseConditionHeaderCreateDto，添加 PurchaseConditionHeaderId 字段
 * 对应前端 PurchaseConditionHeaderUpdate
 * @description 对应后端 TaktPurchaseConditionHeaderUpdateDto
 */
export interface PurchaseConditionHeaderUpdate extends PurchaseConditionHeaderCreate {
  /**
   * PurchaseConditionHeaderID（标识要更新的实体）
   */
  purchaseConditionHeaderId: string;

  /**
   * 定价条件行列表（主子表关系）（子表，级联保存）
   */
  lines?: PurchaseConditionLineUpdate[];

}

/**
 * PurchaseConditionHeader 导入模板行 DTO
 * 对应前端 PurchaseConditionHeaderTemplate
 * @description 对应后端 TaktPurchaseConditionHeaderTemplateDto
 */
export interface PurchaseConditionHeaderTemplate {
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
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 定价条件编码（租户+公司+工厂内唯一；长度 20；前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：采购条件）
   */
  purchaseConditionCode?: string;

  /**
   * 条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）
   */
  priceType?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 基于收货的发票检验（字典 sys_yes_no；0=否 1=是）
   */
  grBasedInvoiceInspection?: number;

  /**
   * 定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）
   */
  pricingDateControl?: number;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日
   */
  validTo?: string;

  /**
   * 来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 来源采购询价编码（冗余）
   */
  purchaseInquiryCode?: string;

  /**
   * 可变关键字
   */
  variableKey?: string;

  /**
   * 定价条件行列表（主子表关系）（子表，级联保存）
   */
  lines?: PurchaseConditionLineCreate[];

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
 * PurchaseConditionHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseConditionHeaderImport
 * @description 对应后端 TaktPurchaseConditionHeaderImportDto
 */
export interface PurchaseConditionHeaderImport {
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
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 定价条件编码（租户+公司+工厂内唯一；长度 20；前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：采购条件）
   */
  purchaseConditionCode?: string;

  /**
   * 条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）
   */
  priceType?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 基于收货的发票检验（字典 sys_yes_no；0=否 1=是）
   */
  grBasedInvoiceInspection?: number;

  /**
   * 定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）
   */
  pricingDateControl?: number;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日
   */
  validTo?: string;

  /**
   * 来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 来源采购询价编码（冗余）
   */
  purchaseInquiryCode?: string;

  /**
   * 可变关键字
   */
  variableKey?: string;

  /**
   * 定价条件行列表（主子表关系）（子表，级联保存）
   */
  lines?: PurchaseConditionLineCreate[];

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
 * PurchaseConditionHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseConditionHeaderExport
 * @description 对应后端 TaktPurchaseConditionHeaderExportDto
 */
export interface PurchaseConditionHeaderExport {
  /**
   * PurchaseConditionHeaderID
   */
  purchaseConditionHeaderId: string;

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
   * 定价条件编码（租户+公司+工厂内唯一；长度 20；前端表单选择编码规则后自动通过 TaktNumbering 定价条件编码规则生成并展示，非手输；单据类型菜单：采购条件）
   */
  purchaseConditionCode: string;

  /**
   * 条件类型（字典 logistics_procurement_price_type；PB00=采购总价 Gross Price，PR00=基本价格 Base Price，MWST=销项税/增值税，MWRK=不可抵扣进项税，NLXV=购置税）
   */
  priceType: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 基于收货的发票检验（字典 sys_yes_no；0=否 1=是）
   */
  grBasedInvoiceInspection: number;

  /**
   * 定价日期控制（字典 logistics_procurement_pricing_date_control；1=订单日期，2=交货日期，3=当前日期，4=手动，5=收货日期；默认 1）
   */
  pricingDateControl: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo: string;

  /**
   * 来源采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 来源采购询价编码（冗余）
   */
  purchaseInquiryCode?: string;

  /**
   * 可变关键字
   */
  variableKey?: string;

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

