// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseInquiryLine.types.ts
// 创建时间：2026-11-10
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

/**
 * 采购询价明细实体
 * 对应前端 TaktPurchaseInquiryLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseInquiryLine
 * @description 对应后端 TaktPurchaseInquiryLineDto
 */
export interface PurchaseInquiryLine extends CompanyDtoBase {
  /**
   * PurchaseInquiryLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseInquiryLineId: string;

  /**
   * 采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId: string;

  /**
   * 采购询价 名称（填充字段）
   */
  purchaseInquiryHeaderName?: string;

  /**
   * 采购询价编码（冗余，便于查询）
   */
  purchaseInquiryCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）
   */
  allocationCategory: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  inquiryUnit: string;

  /**
   * 询价数量（基本单位数量，decimal(18,5)）
   */
  inquiryQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 报价单价
   */
  quotedUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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

  /**
   * 询价金额
   */
  inquiryAmount: number;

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

}


/**
 * PurchaseInquiryLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseInquiryLineQuery
 * @description 对应后端 TaktPurchaseInquiryLineQueryDto
 */
export interface PurchaseInquiryLineQuery extends TaktPagedQuery {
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
   * 采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 采购询价编码（冗余，便于查询）
   */
  purchaseInquiryCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）
   */
  allocationCategory?: string;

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
   * 询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  inquiryUnit?: string;

  /**
   * 询价数量（基本单位数量，decimal(18,5)）
   */
  inquiryQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 报价单价
   */
  quotedUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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

  /**
   * 询价金额
   */
  inquiryAmount?: number;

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
 * 创建PurchaseInquiryLine DTO
 * 对应前端 PurchaseInquiryLineCreate
 * @description 对应后端 TaktPurchaseInquiryLineCreateDto
 */
export interface PurchaseInquiryLineCreate {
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
   * 采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId: string;

  /**
   * 采购询价编码（冗余，便于查询）
   */
  purchaseInquiryCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）
   */
  allocationCategory: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  inquiryUnit: string;

  /**
   * 询价数量（基本单位数量，decimal(18,5)）
   */
  inquiryQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 报价单价
   */
  quotedUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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

  /**
   * 询价金额
   */
  inquiryAmount: number;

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
 * 更新PurchaseInquiryLine DTO
 * 继承 TaktPurchaseInquiryLineCreateDto，添加 PurchaseInquiryLineId 字段
 * 对应前端 PurchaseInquiryLineUpdate
 * @description 对应后端 TaktPurchaseInquiryLineUpdateDto
 */
export interface PurchaseInquiryLineUpdate extends PurchaseInquiryLineCreate {
  /**
   * PurchaseInquiryLineID（标识要更新的实体）
   */
  purchaseInquiryLineId: string;

}


/**
 * PurchaseInquiryLine 作废/撤销作废 DTO
 * 对应前端 PurchaseInquiryLineObsolete
 * @description 对应后端 TaktPurchaseInquiryLineObsoleteDto
 */
export interface PurchaseInquiryLineObsolete {
  /**
   * PurchaseInquiryLineID
   */
  purchaseInquiryLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseInquiryLine 导入模板行 DTO
 * 对应前端 PurchaseInquiryLineTemplate
 * @description 对应后端 TaktPurchaseInquiryLineTemplateDto
 */
export interface PurchaseInquiryLineTemplate {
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
   * 采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 采购询价编码（冗余，便于查询）
   */
  purchaseInquiryCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）
   */
  allocationCategory?: string;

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
   * 询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  inquiryUnit?: string;

  /**
   * 询价数量（基本单位数量，decimal(18,5)）
   */
  inquiryQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 报价单价
   */
  quotedUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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

  /**
   * 询价金额
   */
  inquiryAmount?: number;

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
 * PurchaseInquiryLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseInquiryLineImport
 * @description 对应后端 TaktPurchaseInquiryLineImportDto
 */
export interface PurchaseInquiryLineImport {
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
   * 采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId?: string;

  /**
   * 采购询价编码（冗余，便于查询）
   */
  purchaseInquiryCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）
   */
  allocationCategory?: string;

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
   * 询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  inquiryUnit?: string;

  /**
   * 询价数量（基本单位数量，decimal(18,5)）
   */
  inquiryQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 报价单价
   */
  quotedUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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

  /**
   * 询价金额
   */
  inquiryAmount?: number;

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
 * PurchaseInquiryLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseInquiryLineExport
 * @description 对应后端 TaktPurchaseInquiryLineExportDto
 */
export interface PurchaseInquiryLineExport {
  /**
   * PurchaseInquiryLineID
   */
  purchaseInquiryLineId: string;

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
   * 采购询价 ID（选项 TaktPurchaseInquiryHeaders/options；DictValue=Id）
   */
  purchaseInquiryHeaderId: string;

  /**
   * 采购询价编码（冗余，便于查询）
   */
  purchaseInquiryCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category；A=资产，K=成本中心，F=订单）
   */
  allocationCategory: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 询价单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  inquiryUnit: string;

  /**
   * 询价数量（基本单位数量，decimal(18,5)）
   */
  inquiryQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 报价单价
   */
  quotedUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseInquiryHeaderId 取 TaktPurchaseInquiryHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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

  /**
   * 询价金额
   */
  inquiryAmount: number;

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

