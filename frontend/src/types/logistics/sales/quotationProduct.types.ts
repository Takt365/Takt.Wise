// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：quotationItem.types.ts
// 创建时间：2026-09-04
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/sales 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt销售报价明细实体
 * 对应前端 TaktSalesQuotationProductDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SalesQuotationProduct
 * @description 对应后端 TaktSalesQuotationProductDto
 */
export interface SalesQuotationProduct extends CompanyDtoBase {
  /**
   * SalesQuotationProductID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesQuotationProductId: string;

  /**
   * 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
   */
  salesQuotationHeaderId: string;

  /**
   * 销售报价编码（冗余：按对应 Id 取主数据名称联动）
   */
  salesQuotationCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 机种（按物料编码取 TaktModelDestination.ModelCode）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 海关编码（HS Code；报关必填）
   */
  hsCode: string;

  /**
   * 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  salesUnit: string;

  /**
   * 报价数量（基本单位数量）
   */
  quotationQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  salesPerUnit: number;

  /**
   * 报价单价（取移动价建议单价）
   */
  quotationUnitPrice: number;

  /** 移动报价单价 */
  quotationUnitPriceMoving: number;

  /** 标准报价单价 */
  quotationUnitPriceStandard: number;

  /** 采购报价单价 */
  quotationUnitPricePurchase: number;

  /** 标准工时合计（分钟） */
  stdMinutes: number;

  /** 标准点数合计 */
  stdShorts: number;

  /** 移动材料费 */
  materialCostMoving: number;

  /** 标准材料费 */
  materialCostStandard: number;

  /** 采购材料费 */
  materialCostPurchase: number;

  /** 人工费（单件） */
  laborCost: number;

  /** 制造费（单件） */
  manufacturingCost: number;

  /** 包装费（单件） */
  packagingCost: number;

  /** 运输费（单件） */
  transportationCost: number;

  /** 报关费（单件） */
  customsCost: number;

  /** 模具费（单件） */
  moldCost: number;

  /** 开发费（单件） */
  developmentCost: number;

  /** 管理费（单件） */
  managementCost: number;

  /** 风险费（单件） */
  riskCost: number;

  /** 移动单件成本 */
  unitCostMoving: number;

  /** 标准单件成本 */
  unitCostStandard: number;

  /** 采购单件成本 */
  unitCostPurchase: number;

  /** 利润率（0-100） */
  profitRate: number;

  /** 移动利润额 */
  profitAmountMoving: number;

  /** 标准利润额 */
  profitAmountStandard: number;

  /** 采购利润额 */
  profitAmountPurchase: number;

  /** 移动建议单价 */
  suggestedUnitPriceMoving: number;

  /** 标准建议单价 */
  suggestedUnitPriceStandard: number;

  /** 采购建议单价 */
  suggestedUnitPricePurchase: number;

  /** 核算日期 */
  costingDate?: string;

  /** 是否手工覆盖单价 */
  isPriceOverridden: number;

  /**
   * 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
   */
  discountRate: number;

  /**
   * 折扣金额
   */
  discountAmount: number;

  /**
   * 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 含税金额
   */
  taxIncludedAmount: number;

  /**
   * 未税金额
   */
  untaxedAmount: number;

  /**
   * 税费
   */
  taxAmount: number;

  /** 移动报价金额 */
  quotationAmountMoving: number;

  /** 标准报价金额 */
  quotationAmountStandard: number;

  /** 采购报价金额 */
  quotationAmountPurchase: number;

  /**
   * 价格日期
   */
  pricingDate?: string;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 净重
   */
  netWeight?: number;

  /**
   * 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
   */
  weightUnit?: string;

  /**
   * 体积
   */
  volume?: number;

  /**
   * 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
   */
  volumeUnit?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 销售报价主表 （主表：TaktSalesQuotationHeader）
   */
  salesQuotationHeader?: SalesQuotationHeader;

}


/**
 * SalesQuotationProduct 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesQuotationProductQuery
 * @description 对应后端 TaktSalesQuotationProductQueryDto
 */
export interface SalesQuotationProductQuery extends TaktPagedQuery {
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
   * 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
   */
  salesQuotationHeaderId?: string;

  /**
   * 销售报价编码（冗余：按对应 Id 取主数据名称联动）
   */
  salesQuotationCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 机种（按物料编码取 TaktModelDestination.ModelCode）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 海关编码（HS Code；报关必填）
   */
  hsCode?: string;

  /**
   * 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  salesUnit?: string;

  /**
   * 报价数量（基本单位数量）
   */
  quotationQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  salesPerUnit?: number;

  /**
   * 报价单价
   */
  quotationUnitPrice?: number;

  /**
   * 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
   */
  discountRate?: number;

  /**
   * 折扣金额
   */
  discountAmount?: number;

  /**
   * 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 含税金额
   */
  taxIncludedAmount?: number;

  /**
   * 未税金额
   */
  untaxedAmount?: number;

  /**
   * 税费
   */
  taxAmount?: number;

  /** 移动报价金额 */
  quotationAmountMoving?: number;

  /** 标准报价金额 */
  quotationAmountStandard?: number;

  /** 采购报价金额 */
  quotationAmountPurchase?: number;

  /**
   * 价格日期（范围查询-开始）
   */
  pricingDateStart?: string;

  /**
   * 价格日期（范围查询-结束）
   */
  pricingDateEnd?: string;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 净重
   */
  netWeight?: number;

  /**
   * 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
   */
  weightUnit?: string;

  /**
   * 体积
   */
  volume?: number;

  /**
   * 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
   */
  volumeUnit?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * 创建SalesQuotationProduct DTO
 * 对应前端 SalesQuotationProductCreate
 * @description 对应后端 TaktSalesQuotationProductCreateDto
 */
export interface SalesQuotationProductCreate {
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
   * 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
   */
  salesQuotationHeaderId: string;

  /**
   * 销售报价编码（冗余：按对应 Id 取主数据名称联动）
   */
  salesQuotationCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 机种（按物料编码取 TaktModelDestination.ModelCode）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 海关编码（HS Code；报关必填）
   */
  hsCode: string;

  /**
   * 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  salesUnit: string;

  /**
   * 报价数量（基本单位数量）
   */
  quotationQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  salesPerUnit: number;

  /**
   * 报价单价（取移动价建议单价）
   */
  quotationUnitPrice: number;

  /** 移动报价单价 */
  quotationUnitPriceMoving: number;

  /** 标准报价单价 */
  quotationUnitPriceStandard: number;

  /** 采购报价单价 */
  quotationUnitPricePurchase: number;

  /** 标准工时合计（分钟） */
  stdMinutes: number;

  /** 标准点数合计 */
  stdShorts: number;

  /** 移动材料费 */
  materialCostMoving: number;

  /** 标准材料费 */
  materialCostStandard: number;

  /** 采购材料费 */
  materialCostPurchase: number;

  /** 人工费（单件） */
  laborCost: number;

  /** 制造费（单件） */
  manufacturingCost: number;

  /** 包装费（单件） */
  packagingCost: number;

  /** 运输费（单件） */
  transportationCost: number;

  /** 报关费（单件） */
  customsCost: number;

  /** 模具费（单件） */
  moldCost: number;

  /** 开发费（单件） */
  developmentCost: number;

  /** 管理费（单件） */
  managementCost: number;

  /** 风险费（单件） */
  riskCost: number;

  /** 移动单件成本 */
  unitCostMoving: number;

  /** 标准单件成本 */
  unitCostStandard: number;

  /** 采购单件成本 */
  unitCostPurchase: number;

  /** 利润率（0-100） */
  profitRate: number;

  /** 移动利润额 */
  profitAmountMoving: number;

  /** 标准利润额 */
  profitAmountStandard: number;

  /** 采购利润额 */
  profitAmountPurchase: number;

  /** 移动建议单价 */
  suggestedUnitPriceMoving: number;

  /** 标准建议单价 */
  suggestedUnitPriceStandard: number;

  /** 采购建议单价 */
  suggestedUnitPricePurchase: number;

  /** 核算日期 */
  costingDate?: string;

  /** 是否手工覆盖单价 */
  isPriceOverridden: number;

  /**
   * 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
   */
  discountRate: number;

  /**
   * 折扣金额
   */
  discountAmount: number;

  /**
   * 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 含税金额
   */
  taxIncludedAmount: number;

  /**
   * 未税金额
   */
  untaxedAmount: number;

  /**
   * 税费
   */
  taxAmount: number;

  /** 移动报价金额 */
  quotationAmountMoving: number;

  /** 标准报价金额 */
  quotationAmountStandard: number;

  /** 采购报价金额 */
  quotationAmountPurchase: number;

  /**
   * 价格日期
   */
  pricingDate?: string;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 净重
   */
  netWeight?: number;

  /**
   * 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
   */
  weightUnit?: string;

  /**
   * 体积
   */
  volume?: number;

  /**
   * 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
   */
  volumeUnit?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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
 * 更新SalesQuotationProduct DTO
 * 继承 TaktSalesQuotationProductCreateDto，添加 SalesQuotationProductId 字段
 * 对应前端 SalesQuotationProductUpdate
 * @description 对应后端 TaktSalesQuotationProductUpdateDto
 */
export interface SalesQuotationProductUpdate extends SalesQuotationProductCreate {
  /**
   * SalesQuotationProductID（标识要更新的实体）
   */
  salesQuotationProductId: string;

}


/**
 * SalesQuotationProduct 作废/撤销作废 DTO
 * 对应前端 SalesQuotationProductObsolete
 * @description 对应后端 TaktSalesQuotationProductObsoleteDto
 */
export interface SalesQuotationProductObsolete {
  /**
   * SalesQuotationProductID
   */
  salesQuotationProductId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * SalesQuotationProduct 导入模板行 DTO
 * 对应前端 SalesQuotationProductTemplate
 * @description 对应后端 TaktSalesQuotationProductTemplateDto
 */
export interface SalesQuotationProductTemplate {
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
   * 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
   */
  salesQuotationHeaderId?: string;

  /**
   * 销售报价编码（冗余：按对应 Id 取主数据名称联动）
   */
  salesQuotationCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 机种（按物料编码取 TaktModelDestination.ModelCode）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 海关编码（HS Code；报关必填）
   */
  hsCode?: string;

  /**
   * 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  salesUnit?: string;

  /**
   * 报价数量（基本单位数量）
   */
  quotationQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  salesPerUnit?: number;

  /**
   * 报价单价
   */
  quotationUnitPrice?: number;

  /**
   * 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
   */
  discountRate?: number;

  /**
   * 折扣金额
   */
  discountAmount?: number;

  /**
   * 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 含税金额
   */
  taxIncludedAmount?: number;

  /**
   * 未税金额
   */
  untaxedAmount?: number;

  /**
   * 税费
   */
  taxAmount?: number;

  /** 移动报价金额 */
  quotationAmountMoving?: number;

  /** 标准报价金额 */
  quotationAmountStandard?: number;

  /** 采购报价金额 */
  quotationAmountPurchase?: number;

  /**
   * 价格日期
   */
  pricingDate?: string;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 净重
   */
  netWeight?: number;

  /**
   * 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
   */
  weightUnit?: string;

  /**
   * 体积
   */
  volume?: number;

  /**
   * 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
   */
  volumeUnit?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * SalesQuotationProduct 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesQuotationProductImport
 * @description 对应后端 TaktSalesQuotationProductImportDto
 */
export interface SalesQuotationProductImport {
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
   * 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
   */
  salesQuotationHeaderId?: string;

  /**
   * 销售报价编码（冗余：按对应 Id 取主数据名称联动）
   */
  salesQuotationCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 机种（按物料编码取 TaktModelDestination.ModelCode）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 海关编码（HS Code；报关必填）
   */
  hsCode?: string;

  /**
   * 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  salesUnit?: string;

  /**
   * 报价数量（基本单位数量）
   */
  quotationQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  salesPerUnit?: number;

  /**
   * 报价单价
   */
  quotationUnitPrice?: number;

  /**
   * 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
   */
  discountRate?: number;

  /**
   * 折扣金额
   */
  discountAmount?: number;

  /**
   * 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 含税金额
   */
  taxIncludedAmount?: number;

  /**
   * 未税金额
   */
  untaxedAmount?: number;

  /**
   * 税费
   */
  taxAmount?: number;

  /** 移动报价金额 */
  quotationAmountMoving?: number;

  /** 标准报价金额 */
  quotationAmountStandard?: number;

  /** 采购报价金额 */
  quotationAmountPurchase?: number;

  /**
   * 价格日期
   */
  pricingDate?: string;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 净重
   */
  netWeight?: number;

  /**
   * 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
   */
  weightUnit?: string;

  /**
   * 体积
   */
  volume?: number;

  /**
   * 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
   */
  volumeUnit?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * SalesQuotationProduct 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesQuotationProductExport
 * @description 对应后端 TaktSalesQuotationProductExportDto
 */
export interface SalesQuotationProductExport {
  /**
   * SalesQuotationProductID
   */
  salesQuotationProductId: string;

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
   * 销售报价（选项 TaktSalesQuotationHeaders/options；DictValue=Id）
   */
  salesQuotationHeaderId: string;

  /**
   * 销售报价编码（冗余：按对应 Id 取主数据名称联动）
   */
  salesQuotationCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 机种（按物料编码取 TaktModelDestination.ModelCode）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 海关编码（HS Code；报关必填）
   */
  hsCode: string;

  /**
   * 销售单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  salesUnit: string;

  /**
   * 报价数量（基本单位数量）
   */
  quotationQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  salesPerUnit: number;

  /**
   * 报价单价（取移动价建议单价）
   */
  quotationUnitPrice: number;

  /** 移动报价单价 */
  quotationUnitPriceMoving: number;

  /** 标准报价单价 */
  quotationUnitPriceStandard: number;

  /** 采购报价单价 */
  quotationUnitPricePurchase: number;

  /** 标准工时合计（分钟） */
  stdMinutes: number;

  /** 标准点数合计 */
  stdShorts: number;

  /** 移动材料费 */
  materialCostMoving: number;

  /** 标准材料费 */
  materialCostStandard: number;

  /** 采购材料费 */
  materialCostPurchase: number;

  /** 人工费（单件） */
  laborCost: number;

  /** 制造费（单件） */
  manufacturingCost: number;

  /** 包装费（单件） */
  packagingCost: number;

  /** 运输费（单件） */
  transportationCost: number;

  /** 报关费（单件） */
  customsCost: number;

  /** 模具费（单件） */
  moldCost: number;

  /** 开发费（单件） */
  developmentCost: number;

  /** 管理费（单件） */
  managementCost: number;

  /** 风险费（单件） */
  riskCost: number;

  /** 移动单件成本 */
  unitCostMoving: number;

  /** 标准单件成本 */
  unitCostStandard: number;

  /** 采购单件成本 */
  unitCostPurchase: number;

  /** 利润率（0-100） */
  profitRate: number;

  /** 移动利润额 */
  profitAmountMoving: number;

  /** 标准利润额 */
  profitAmountStandard: number;

  /** 采购利润额 */
  profitAmountPurchase: number;

  /** 移动建议单价 */
  suggestedUnitPriceMoving: number;

  /** 标准建议单价 */
  suggestedUnitPriceStandard: number;

  /** 采购建议单价 */
  suggestedUnitPricePurchase: number;

  /** 核算日期 */
  costingDate?: string;

  /** 是否手工覆盖单价 */
  isPriceOverridden: number;

  /**
   * 折扣率（字典 logistics_sales_discount_rate_param 预设或手输；0-100，表示折扣百分比）
   */
  discountRate: number;

  /**
   * 折扣金额
   */
  discountAmount: number;

  /**
   * 税码（冗余：按 SalesQuotationHeaderId 取 TaktSalesQuotationHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 含税金额
   */
  taxIncludedAmount: number;

  /**
   * 未税金额
   */
  untaxedAmount: number;

  /**
   * 税费
   */
  taxAmount: number;

  /** 移动报价金额 */
  quotationAmountMoving: number;

  /** 标准报价金额 */
  quotationAmountStandard: number;

  /** 采购报价金额 */
  quotationAmountPurchase: number;

  /**
   * 价格日期
   */
  pricingDate?: string;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 净重
   */
  netWeight?: number;

  /**
   * 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
   */
  weightUnit?: string;

  /**
   * 体积
   */
  volume?: number;

  /**
   * 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
   */
  volumeUnit?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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

