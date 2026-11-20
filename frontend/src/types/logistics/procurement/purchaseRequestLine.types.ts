// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseRequestLine.types.ts
// 创建时间：2026-09-04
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
 * Takt采购申请明细实体
 * 对应前端 TaktPurchaseRequestLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseRequestLine
 * @description 对应后端 TaktPurchaseRequestLineDto
 */
export interface PurchaseRequestLine extends CompanyDtoBase {
  /**
   * PurchaseRequestLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseRequestLineId: string;

  /**
   * 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
   */
  purchaseRequestHeaderId: string;

  /**
   * 采购申请 名称（填充字段）
   */
  purchaseRequestHeaderName?: string;

  /**
   * 采购申请编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseRequestCode: string;



  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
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
   * 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  requestUnit: string;

  /**
   * 申请数量（基本单位数量）
   */
  requestQuantity: number;

  /**
   * 来源采购询价编码
   */
  purchaseInquiryCode?: string;

  /**
   * 来源采购询价行号
   */
  purchaseInquiryLineNumber?: number;

  /**
   * 来源采购条件编码
   */
  purchaseConditionCode?: string;

  /**
   * 来源采购条件行号
   */
  purchaseConditionLineNumber?: number;

  /**
   * 来源采购计划编码
   */
  purchasePlanCode?: string;

  /**
   * 来源采购计划行号
   */
  purchasePlanLineNumber?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 请购单价
   */
  purchaseRequestUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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
   * 请购金额
   */
  requestAmount: number;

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
 * PurchaseRequestLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseRequestLineQuery
 * @description 对应后端 TaktPurchaseRequestLineQueryDto
 */
export interface PurchaseRequestLineQuery extends TaktPagedQuery {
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
   * 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
   */
  purchaseRequestHeaderId?: string;

  /**
   * 采购申请编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseRequestCode?: string;


  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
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
   * 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  requestUnit?: string;

  /**
   * 申请数量（基本单位数量）
   */
  requestQuantity?: number;

  /**
   * 来源采购询价编码
   */
  purchaseInquiryCode?: string;

  /**
   * 来源采购询价行号
   */
  purchaseInquiryLineNumber?: number;

  /**
   * 来源采购条件编码
   */
  purchaseConditionCode?: string;

  /**
   * 来源采购条件行号
   */
  purchaseConditionLineNumber?: number;

  /**
   * 来源采购计划编码
   */
  purchasePlanCode?: string;

  /**
   * 来源采购计划行号
   */
  purchasePlanLineNumber?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 请购单价
   */
  purchaseRequestUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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
   * 请购金额
   */
  requestAmount?: number;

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
 * 创建PurchaseRequestLine DTO
 * 对应前端 PurchaseRequestLineCreate
 * @description 对应后端 TaktPurchaseRequestLineCreateDto
 */
export interface PurchaseRequestLineCreate {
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
   * 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
   */
  purchaseRequestHeaderId: string;

  /**
   * 采购申请编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseRequestCode: string;


  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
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
   * 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  requestUnit: string;

  /**
   * 申请数量（基本单位数量）
   */
  requestQuantity: number;

  /**
   * 来源采购询价编码
   */
  purchaseInquiryCode?: string;

  /**
   * 来源采购询价行号
   */
  purchaseInquiryLineNumber?: number;

  /**
   * 来源采购条件编码
   */
  purchaseConditionCode?: string;

  /**
   * 来源采购条件行号
   */
  purchaseConditionLineNumber?: number;

  /**
   * 来源采购计划编码
   */
  purchasePlanCode?: string;

  /**
   * 来源采购计划行号
   */
  purchasePlanLineNumber?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 请购单价
   */
  purchaseRequestUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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
   * 请购金额
   */
  requestAmount: number;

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
 * 更新PurchaseRequestLine DTO
 * 继承 TaktPurchaseRequestLineCreateDto，添加 PurchaseRequestLineId 字段
 * 对应前端 PurchaseRequestLineUpdate
 * @description 对应后端 TaktPurchaseRequestLineUpdateDto
 */
export interface PurchaseRequestLineUpdate extends PurchaseRequestLineCreate {
  /**
   * PurchaseRequestLineID（标识要更新的实体）
   */
  purchaseRequestLineId: string;

}


/**
 * PurchaseRequestLine 作废/撤销作废 DTO
 * 对应前端 PurchaseRequestLineObsolete
 * @description 对应后端 TaktPurchaseRequestLineObsoleteDto
 */
export interface PurchaseRequestLineObsolete {
  /**
   * PurchaseRequestLineID
   */
  purchaseRequestLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseRequestLine 导入模板行 DTO
 * 对应前端 PurchaseRequestLineTemplate
 * @description 对应后端 TaktPurchaseRequestLineTemplateDto
 */
export interface PurchaseRequestLineTemplate {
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
   * 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
   */
  purchaseRequestHeaderId?: string;

  /**
   * 采购申请编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseRequestCode?: string;


  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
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
   * 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  requestUnit?: string;

  /**
   * 申请数量（基本单位数量）
   */
  requestQuantity?: number;

  /**
   * 来源采购询价编码
   */
  purchaseInquiryCode?: string;

  /**
   * 来源采购询价行号
   */
  purchaseInquiryLineNumber?: number;

  /**
   * 来源采购条件编码
   */
  purchaseConditionCode?: string;

  /**
   * 来源采购条件行号
   */
  purchaseConditionLineNumber?: number;

  /**
   * 来源采购计划编码
   */
  purchasePlanCode?: string;

  /**
   * 来源采购计划行号
   */
  purchasePlanLineNumber?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 请购单价
   */
  purchaseRequestUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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
   * 请购金额
   */
  requestAmount?: number;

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
 * PurchaseRequestLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseRequestLineImport
 * @description 对应后端 TaktPurchaseRequestLineImportDto
 */
export interface PurchaseRequestLineImport {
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
   * 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
   */
  purchaseRequestHeaderId?: string;

  /**
   * 采购申请编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseRequestCode?: string;


  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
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
   * 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  requestUnit?: string;

  /**
   * 申请数量（基本单位数量）
   */
  requestQuantity?: number;

  /**
   * 来源采购询价编码
   */
  purchaseInquiryCode?: string;

  /**
   * 来源采购询价行号
   */
  purchaseInquiryLineNumber?: number;

  /**
   * 来源采购条件编码
   */
  purchaseConditionCode?: string;

  /**
   * 来源采购条件行号
   */
  purchaseConditionLineNumber?: number;

  /**
   * 来源采购计划编码
   */
  purchasePlanCode?: string;

  /**
   * 来源采购计划行号
   */
  purchasePlanLineNumber?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 请购单价
   */
  purchaseRequestUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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
   * 请购金额
   */
  requestAmount?: number;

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
 * PurchaseRequestLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseRequestLineExport
 * @description 对应后端 TaktPurchaseRequestLineExportDto
 */
export interface PurchaseRequestLineExport {
  /**
   * PurchaseRequestLineID
   */
  purchaseRequestLineId: string;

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
   * 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
   */
  purchaseRequestHeaderId: string;

  /**
   * 采购申请编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseRequestCode: string;


  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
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
   * 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  requestUnit: string;

  /**
   * 申请数量（基本单位数量）
   */
  requestQuantity: number;

  /**
   * 来源采购询价编码
   */
  purchaseInquiryCode?: string;

  /**
   * 来源采购询价行号
   */
  purchaseInquiryLineNumber?: number;

  /**
   * 来源采购条件编码
   */
  purchaseConditionCode?: string;

  /**
   * 来源采购条件行号
   */
  purchaseConditionLineNumber?: number;

  /**
   * 来源采购计划编码
   */
  purchasePlanCode?: string;

  /**
   * 来源采购计划行号
   */
  purchasePlanLineNumber?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 请购单价
   */
  purchaseRequestUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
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
   * 请购金额
   */
  requestAmount: number;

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

