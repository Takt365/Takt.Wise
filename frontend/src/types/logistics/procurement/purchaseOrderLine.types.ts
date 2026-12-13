// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseOrderLine.types.ts
// 创建时间：2026-12-09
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
 * Takt采购订单明细实体
 * 对应前端 TaktPurchaseOrderLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseOrderLine
 * @description 对应后端 TaktPurchaseOrderLineDto
 */
export interface PurchaseOrderLine extends CompanyDtoBase {
  /**
   * PurchaseOrderLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseOrderLineId: string;

  /**
   * 采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）
   */
  purchaseOrderHeaderId: string;

  /**
   * 采购订单 名称（填充字段）
   */
  purchaseOrderHeaderName?: string;

  /**
   * 采购订单编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseOrderCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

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
   * 供应商物料编码
   */
  supplierMaterialCode?: string;

  /**
   * 采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  purchaseUnit: string;

  /**
   * 订购数量（基本单位数量）
   */
  orderQuantity: number;

  /**
   * 定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
   */
  pricingConditionCode?: string;

  /**
   * 定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
   */
  pricingConditionLineNumber?: number;

  /**
   * 来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）
   */
  purchaseRequestCode?: string;

  /**
   * 来源采购申请行号（选项对应该采购申请的行号；对应 TaktPurchaseRequestLine.LineNumber）
   */
  purchaseRequestLineNumber?: number;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 实际到货日期
   */
  actualArrivalDate?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity: number;

  /**
   * 已入库数量（基本单位数量）
   */
  receivedQuantity: number;

  /**
   * 已入库金额（精确到分）
   */
  receivedAmount: number;

  /**
   * 已付款金额（精确到分）
   */
  paidAmount: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 采购单价
   */
  purchaseUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode；字典 accounting_tax_code；必填）
   */
  taxCode: string;

  /**
   * 含税金额（未税金额 + 税费，保存时回填）
   */
  taxIncludedAmount: number;

  /**
   * 未税金额（订购数量 × 采购单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）
   */
  untaxedAmount: number;

  /**
   * 税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）
   */
  taxAmount: number;

  /**
   * 采购金额（等于未税金额，小数 5 位，保存时回填）
   */
  purchaseAmount: number;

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
   * 行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）
   */
  deliveryStatus: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseOrderLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseOrderLineQuery
 * @description 对应后端 TaktPurchaseOrderLineQueryDto
 */
export interface PurchaseOrderLineQuery extends TaktPagedQuery {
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
   * 采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）
   */
  purchaseOrderHeaderId?: string;

  /**
   * 采购订单编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseOrderCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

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
   * 供应商物料编码
   */
  supplierMaterialCode?: string;

  /**
   * 采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  purchaseUnit?: string;

  /**
   * 订购数量（基本单位数量）
   */
  orderQuantity?: number;

  /**
   * 定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
   */
  pricingConditionCode?: string;

  /**
   * 定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
   */
  pricingConditionLineNumber?: number;

  /**
   * 来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）
   */
  purchaseRequestCode?: string;

  /**
   * 来源采购申请行号（选项对应该采购申请的行号；对应 TaktPurchaseRequestLine.LineNumber）
   */
  purchaseRequestLineNumber?: number;

  /**
   * 要求到货日期（范围查询-开始）
   */
  requiredArrivalDateStart?: string;

  /**
   * 要求到货日期（范围查询-结束）
   */
  requiredArrivalDateEnd?: string;

  /**
   * 实际到货日期（范围查询-开始）
   */
  actualArrivalDateStart?: string;

  /**
   * 实际到货日期（范围查询-结束）
   */
  actualArrivalDateEnd?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity?: number;

  /**
   * 已入库数量（基本单位数量）
   */
  receivedQuantity?: number;

  /**
   * 已入库金额（精确到分）
   */
  receivedAmount?: number;

  /**
   * 已付款金额（精确到分）
   */
  paidAmount?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 采购单价
   */
  purchaseUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode；字典 accounting_tax_code；必填）
   */
  taxCode?: string;

  /**
   * 含税金额（未税金额 + 税费，保存时回填）
   */
  taxIncludedAmount?: number;

  /**
   * 未税金额（订购数量 × 采购单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）
   */
  untaxedAmount?: number;

  /**
   * 税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）
   */
  taxAmount?: number;

  /**
   * 采购金额（等于未税金额，小数 5 位，保存时回填）
   */
  purchaseAmount?: number;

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
   * 行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）
   */
  deliveryStatus?: number;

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
 * 创建PurchaseOrderLine DTO
 * 对应前端 PurchaseOrderLineCreate
 * @description 对应后端 TaktPurchaseOrderLineCreateDto
 */
export interface PurchaseOrderLineCreate {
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
   * 采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）
   */
  purchaseOrderHeaderId: string;

  /**
   * 采购订单编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseOrderCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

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
   * 供应商物料编码
   */
  supplierMaterialCode?: string;

  /**
   * 采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  purchaseUnit: string;

  /**
   * 订购数量（基本单位数量）
   */
  orderQuantity: number;

  /**
   * 定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
   */
  pricingConditionCode?: string;

  /**
   * 定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
   */
  pricingConditionLineNumber?: number;

  /**
   * 来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）
   */
  purchaseRequestCode?: string;

  /**
   * 来源采购申请行号（选项对应该采购申请的行号；对应 TaktPurchaseRequestLine.LineNumber）
   */
  purchaseRequestLineNumber?: number;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 实际到货日期
   */
  actualArrivalDate?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity: number;

  /**
   * 已入库数量（基本单位数量）
   */
  receivedQuantity: number;

  /**
   * 已入库金额（精确到分）
   */
  receivedAmount: number;

  /**
   * 已付款金额（精确到分）
   */
  paidAmount: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 采购单价
   */
  purchaseUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode；字典 accounting_tax_code；必填）
   */
  taxCode: string;

  /**
   * 含税金额（未税金额 + 税费，保存时回填）
   */
  taxIncludedAmount: number;

  /**
   * 未税金额（订购数量 × 采购单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）
   */
  untaxedAmount: number;

  /**
   * 税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）
   */
  taxAmount: number;

  /**
   * 采购金额（等于未税金额，小数 5 位，保存时回填）
   */
  purchaseAmount: number;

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
   * 行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）
   */
  deliveryStatus: number;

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
 * 更新PurchaseOrderLine DTO
 * 继承 TaktPurchaseOrderLineCreateDto，添加 PurchaseOrderLineId 字段
 * 对应前端 PurchaseOrderLineUpdate
 * @description 对应后端 TaktPurchaseOrderLineUpdateDto
 */
export interface PurchaseOrderLineUpdate extends PurchaseOrderLineCreate {
  /**
   * PurchaseOrderLineID（标识要更新的实体）
   */
  purchaseOrderLineId: string;

}


/**
 * PurchaseOrderLine 状态更新 DTO
 * 对应前端 PurchaseOrderLineStatus
 * @description 对应后端 TaktPurchaseOrderLineStatusDto
 */
export interface PurchaseOrderLineStatus {
  /**
   * PurchaseOrderLineID
   */
  purchaseOrderLineId: string;

  /**
   * 行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）
   */
  deliveryStatus: number;

}


/**
 * PurchaseOrderLine 作废/撤销作废 DTO
 * 对应前端 PurchaseOrderLineObsolete
 * @description 对应后端 TaktPurchaseOrderLineObsoleteDto
 */
export interface PurchaseOrderLineObsolete {
  /**
   * PurchaseOrderLineID
   */
  purchaseOrderLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseOrderLine 导入模板行 DTO
 * 对应前端 PurchaseOrderLineTemplate
 * @description 对应后端 TaktPurchaseOrderLineTemplateDto
 */
export interface PurchaseOrderLineTemplate {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）
   */
  purchaseOrderHeaderId?: string;

  /**
   * 采购订单编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseOrderCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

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
   * 供应商物料编码
   */
  supplierMaterialCode?: string;

  /**
   * 采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  purchaseUnit?: string;

  /**
   * 订购数量（基本单位数量）
   */
  orderQuantity?: number;

  /**
   * 定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
   */
  pricingConditionCode?: string;

  /**
   * 定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
   */
  pricingConditionLineNumber?: number;

  /**
   * 来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）
   */
  purchaseRequestCode?: string;

  /**
   * 来源采购申请行号（选项对应该采购申请的行号；对应 TaktPurchaseRequestLine.LineNumber）
   */
  purchaseRequestLineNumber?: number;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 实际到货日期
   */
  actualArrivalDate?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity?: number;

  /**
   * 已入库数量（基本单位数量）
   */
  receivedQuantity?: number;

  /**
   * 已入库金额（精确到分）
   */
  receivedAmount?: number;

  /**
   * 已付款金额（精确到分）
   */
  paidAmount?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 采购单价
   */
  purchaseUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode；字典 accounting_tax_code；必填）
   */
  taxCode?: string;

  /**
   * 含税金额（未税金额 + 税费，保存时回填）
   */
  taxIncludedAmount?: number;

  /**
   * 未税金额（订购数量 × 采购单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）
   */
  untaxedAmount?: number;

  /**
   * 税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）
   */
  taxAmount?: number;

  /**
   * 采购金额（等于未税金额，小数 5 位，保存时回填）
   */
  purchaseAmount?: number;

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
   * 行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）
   */
  deliveryStatus?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * PurchaseOrderLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseOrderLineImport
 * @description 对应后端 TaktPurchaseOrderLineImportDto
 */
export interface PurchaseOrderLineImport {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）
   */
  purchaseOrderHeaderId?: string;

  /**
   * 采购订单编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseOrderCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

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
   * 供应商物料编码
   */
  supplierMaterialCode?: string;

  /**
   * 采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  purchaseUnit?: string;

  /**
   * 订购数量（基本单位数量）
   */
  orderQuantity?: number;

  /**
   * 定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
   */
  pricingConditionCode?: string;

  /**
   * 定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
   */
  pricingConditionLineNumber?: number;

  /**
   * 来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）
   */
  purchaseRequestCode?: string;

  /**
   * 来源采购申请行号（选项对应该采购申请的行号；对应 TaktPurchaseRequestLine.LineNumber）
   */
  purchaseRequestLineNumber?: number;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 实际到货日期
   */
  actualArrivalDate?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity?: number;

  /**
   * 已入库数量（基本单位数量）
   */
  receivedQuantity?: number;

  /**
   * 已入库金额（精确到分）
   */
  receivedAmount?: number;

  /**
   * 已付款金额（精确到分）
   */
  paidAmount?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit?: number;

  /**
   * 采购单价
   */
  purchaseUnitPrice?: number;

  /**
   * 税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode；字典 accounting_tax_code；必填）
   */
  taxCode?: string;

  /**
   * 含税金额（未税金额 + 税费，保存时回填）
   */
  taxIncludedAmount?: number;

  /**
   * 未税金额（订购数量 × 采购单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）
   */
  untaxedAmount?: number;

  /**
   * 税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）
   */
  taxAmount?: number;

  /**
   * 采购金额（等于未税金额，小数 5 位，保存时回填）
   */
  purchaseAmount?: number;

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
   * 行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）
   */
  deliveryStatus?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * PurchaseOrderLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseOrderLineExport
 * @description 对应后端 TaktPurchaseOrderLineExportDto
 */
export interface PurchaseOrderLineExport {
  /**
   * PurchaseOrderLineID
   */
  purchaseOrderLineId: string;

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
   * 采购订单 ID（选项 TaktPurchaseOrderHeaders/options；DictValue=Id）
   */
  purchaseOrderHeaderId: string;

  /**
   * 采购订单编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseOrderCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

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
   * 供应商物料编码
   */
  supplierMaterialCode?: string;

  /**
   * 采购单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  purchaseUnit: string;

  /**
   * 订购数量（基本单位数量）
   */
  orderQuantity: number;

  /**
   * 定价条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
   */
  pricingConditionCode?: string;

  /**
   * 定价条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
   */
  pricingConditionLineNumber?: number;

  /**
   * 来源采购申请编码（选项 TaktPurchaseRequestHeaders/options；DictValue=PurchaseRequestCode）
   */
  purchaseRequestCode?: string;

  /**
   * 来源采购申请行号（选项对应该采购申请的行号；对应 TaktPurchaseRequestLine.LineNumber）
   */
  purchaseRequestLineNumber?: number;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 实际到货日期
   */
  actualArrivalDate?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity: number;

  /**
   * 已入库数量（基本单位数量）
   */
  receivedQuantity: number;

  /**
   * 已入库金额（精确到分）
   */
  receivedAmount: number;

  /**
   * 已付款金额（精确到分）
   */
  paidAmount: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
   */
  purchasePerUnit: number;

  /**
   * 采购单价
   */
  purchaseUnitPrice: number;

  /**
   * 税码（冗余：按 PurchaseOrderHeaderId 取 TaktPurchaseOrderHeader.TaxCode；字典 accounting_tax_code；必填）
   */
  taxCode: string;

  /**
   * 含税金额（未税金额 + 税费，保存时回填）
   */
  taxIncludedAmount: number;

  /**
   * 未税金额（订购数量 × 采购单价 / 价格单位，价格单位小于等于 0 时按 1，小数 5 位，保存时回填）
   */
  untaxedAmount: number;

  /**
   * 税费（按主表税码百分比 × 未税金额计算，保存时回填，小数 5 位）
   */
  taxAmount: number;

  /**
   * 采购金额（等于未税金额，小数 5 位，保存时回填）
   */
  purchaseAmount: number;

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
   * 行交货状态（字典 logistics_sales_delivery_status；0=未交货，1=部分交货，2=全部交货）
   */
  deliveryStatus: number;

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

