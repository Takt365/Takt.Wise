// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：billingLine.types.ts
// 创建时间：2026-11-09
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
 * Takt销售开票明细实体（公司级；主子表关系见 SalesBillingHeaderId）
 * 对应前端 TaktSalesBillingLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SalesBillingLine
 * @description 对应后端 TaktSalesBillingLineDto
 */
export interface SalesBillingLine extends CompanyDtoBase {
  /**
   * SalesBillingLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesBillingLineId: string;

  /**
   * 销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）
   */
  salesBillingHeaderId: string;

  /**
   * 销售开票名称（填充字段）
   */
  salesBillingHeaderName?: string;

  /**
   * 开票凭证（冗余：按对应 Id 取主数据名称联动）
   */
  billingDocumentCode: string;

  /**
   * 项目（开票凭证项目；行号步长生成器用 int，固定步长=10）
   */
  lineNumber: number;

  /**
   * 已出发票数量
   */
  billingQuantity?: number;

  /**
   * 销售单位
   */
  salesUnit?: string;

  /**
   * 基本计量单位
   */
  baseUnit?: string;

  /**
   * 等级数量
   */
  scaleQuantity?: number;

  /**
   * 库存单位开票数量
   */
  billingQuantitySku?: number;

  /**
   * 净重量
   */
  netWeight?: number;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 重量单位
   */
  weightUnit?: string;

  /**
   * 业务范围
   */
  businessAreaCode?: string;

  /**
   * 定价日期
   */
  pricingDate?: string;

  /**
   * 提供服务日期
   */
  serviceRenderedDate?: string;

  /**
   * 汇率
   */
  pricingExchangeRate?: number;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 参考凭证
   */
  referenceDocumentCode?: string;

  /**
   * 参考项目
   */
  referenceDocumentItem?: number;

  /**
   * 先前凭证类别
   */
  referenceDocumentCategory?: string;

  /**
   * 销售凭证
   */
  salesDocumentCode?: string;

  /**
   * 销售凭证项目
   */
  salesDocumentItem?: number;

  /**
   * 销售凭证参考
   */
  salesDocumentReferenceFlag?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 定价参考物料
   */
  pricingReferenceMaterialCode?: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料组
   */
  materialGroup?: string;

  /**
   * 项目类别
   */
  salesItemCategory?: string;

  /**
   * 产品层次（最长 18，故 Length=18）
   */
  productHierarchy?: string;

  /**
   * 装运点/接收点
   */
  shippingPoint?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 合作伙伴项目
   */
  partnerItem?: number;

  /**
   * 国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  departureCountry?: string;

  /**
   * 交货工厂地区
   */
  plantRegion?: string;

  /**
   * 定价
   */
  pricingFlag?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 成本
   */
  costAmount?: number;

  /**
   * 小计1
   */
  subtotal1?: number;

  /**
   * 小计2
   */
  subtotal2?: number;

  /**
   * 小计3
   */
  subtotal3?: number;

  /**
   * 小计4
   */
  subtotal4?: number;

  /**
   * 小计5
   */
  subtotal5?: number;

  /**
   * 小计6
   */
  subtotal6?: number;

  /**
   * 汇率统计
   */
  statisticsExchangeRate?: number;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 信贷价格
   */
  creditPrice?: number;

  /**
   * 客户组销售订单
   */
  customerGroupSalesOrder?: string;

  /**
   * 订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  destinationCountryOrder?: string;

  /**
   * 地区订单
   */
  regionOrder?: string;

  /**
   * 订单的销售机构
   */
  salesOrganizationOrder?: string;

  /**
   * 订单分销渠道
   */
  distributionChannelOrder?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 总值
   */
  grossAmount?: number;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 销售开票主表 （主表：TaktSalesBillingHeader）
   */
  salesBillingHeader?: SalesBillingHeader;

}


/**
 * SalesBillingLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesBillingLineQuery
 * @description 对应后端 TaktSalesBillingLineQueryDto
 */
export interface SalesBillingLineQuery extends TaktPagedQuery {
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
   * 销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）
   */
  salesBillingHeaderId?: string;

  /**
   * 开票凭证（冗余：按对应 Id 取主数据名称联动）
   */
  billingDocumentCode?: string;

  /**
   * 项目（开票凭证项目；行号步长生成器用 int，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 已出发票数量
   */
  billingQuantity?: number;

  /**
   * 销售单位
   */
  salesUnit?: string;

  /**
   * 基本计量单位
   */
  baseUnit?: string;

  /**
   * 等级数量
   */
  scaleQuantity?: number;

  /**
   * 库存单位开票数量
   */
  billingQuantitySku?: number;

  /**
   * 净重量
   */
  netWeight?: number;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 重量单位
   */
  weightUnit?: string;

  /**
   * 业务范围
   */
  businessAreaCode?: string;

  /**
   * 定价日期（范围查询-开始）
   */
  pricingDateStart?: string;

  /**
   * 定价日期（范围查询-结束）
   */
  pricingDateEnd?: string;

  /**
   * 提供服务日期（范围查询-开始）
   */
  serviceRenderedDateStart?: string;

  /**
   * 提供服务日期（范围查询-结束）
   */
  serviceRenderedDateEnd?: string;

  /**
   * 汇率
   */
  pricingExchangeRate?: number;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 参考凭证
   */
  referenceDocumentCode?: string;

  /**
   * 参考项目
   */
  referenceDocumentItem?: number;

  /**
   * 先前凭证类别
   */
  referenceDocumentCategory?: string;

  /**
   * 销售凭证
   */
  salesDocumentCode?: string;

  /**
   * 销售凭证项目
   */
  salesDocumentItem?: number;

  /**
   * 销售凭证参考
   */
  salesDocumentReferenceFlag?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 定价参考物料
   */
  pricingReferenceMaterialCode?: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料组
   */
  materialGroup?: string;

  /**
   * 项目类别
   */
  salesItemCategory?: string;

  /**
   * 产品层次（最长 18，故 Length=18）
   */
  productHierarchy?: string;

  /**
   * 装运点/接收点
   */
  shippingPoint?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 合作伙伴项目
   */
  partnerItem?: number;

  /**
   * 国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  departureCountry?: string;

  /**
   * 交货工厂地区
   */
  plantRegion?: string;

  /**
   * 定价
   */
  pricingFlag?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 成本
   */
  costAmount?: number;

  /**
   * 小计1
   */
  subtotal1?: number;

  /**
   * 小计2
   */
  subtotal2?: number;

  /**
   * 小计3
   */
  subtotal3?: number;

  /**
   * 小计4
   */
  subtotal4?: number;

  /**
   * 小计5
   */
  subtotal5?: number;

  /**
   * 小计6
   */
  subtotal6?: number;

  /**
   * 汇率统计
   */
  statisticsExchangeRate?: number;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 信贷价格
   */
  creditPrice?: number;

  /**
   * 客户组销售订单
   */
  customerGroupSalesOrder?: string;

  /**
   * 订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  destinationCountryOrder?: string;

  /**
   * 地区订单
   */
  regionOrder?: string;

  /**
   * 订单的销售机构
   */
  salesOrganizationOrder?: string;

  /**
   * 订单分销渠道
   */
  distributionChannelOrder?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 总值
   */
  grossAmount?: number;

  /**
   * 换算日期（范围查询-开始）
   */
  exchangeRateDateStart?: string;

  /**
   * 换算日期（范围查询-结束）
   */
  exchangeRateDateEnd?: string;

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
 * 创建SalesBillingLine DTO
 * 对应前端 SalesBillingLineCreate
 * @description 对应后端 TaktSalesBillingLineCreateDto
 */
export interface SalesBillingLineCreate {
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
   * 销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）
   */
  salesBillingHeaderId: string;

  /**
   * 开票凭证（冗余：按对应 Id 取主数据名称联动）
   */
  billingDocumentCode: string;

  /**
   * 项目（开票凭证项目；行号步长生成器用 int，固定步长=10）
   */
  lineNumber: number;

  /**
   * 已出发票数量
   */
  billingQuantity?: number;

  /**
   * 销售单位
   */
  salesUnit?: string;

  /**
   * 基本计量单位
   */
  baseUnit?: string;

  /**
   * 等级数量
   */
  scaleQuantity?: number;

  /**
   * 库存单位开票数量
   */
  billingQuantitySku?: number;

  /**
   * 净重量
   */
  netWeight?: number;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 重量单位
   */
  weightUnit?: string;

  /**
   * 业务范围
   */
  businessAreaCode?: string;

  /**
   * 定价日期
   */
  pricingDate?: string;

  /**
   * 提供服务日期
   */
  serviceRenderedDate?: string;

  /**
   * 汇率
   */
  pricingExchangeRate?: number;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 参考凭证
   */
  referenceDocumentCode?: string;

  /**
   * 参考项目
   */
  referenceDocumentItem?: number;

  /**
   * 先前凭证类别
   */
  referenceDocumentCategory?: string;

  /**
   * 销售凭证
   */
  salesDocumentCode?: string;

  /**
   * 销售凭证项目
   */
  salesDocumentItem?: number;

  /**
   * 销售凭证参考
   */
  salesDocumentReferenceFlag?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 定价参考物料
   */
  pricingReferenceMaterialCode?: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料组
   */
  materialGroup?: string;

  /**
   * 项目类别
   */
  salesItemCategory?: string;

  /**
   * 产品层次（最长 18，故 Length=18）
   */
  productHierarchy?: string;

  /**
   * 装运点/接收点
   */
  shippingPoint?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 合作伙伴项目
   */
  partnerItem?: number;

  /**
   * 国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  departureCountry?: string;

  /**
   * 交货工厂地区
   */
  plantRegion?: string;

  /**
   * 定价
   */
  pricingFlag?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 成本
   */
  costAmount?: number;

  /**
   * 小计1
   */
  subtotal1?: number;

  /**
   * 小计2
   */
  subtotal2?: number;

  /**
   * 小计3
   */
  subtotal3?: number;

  /**
   * 小计4
   */
  subtotal4?: number;

  /**
   * 小计5
   */
  subtotal5?: number;

  /**
   * 小计6
   */
  subtotal6?: number;

  /**
   * 汇率统计
   */
  statisticsExchangeRate?: number;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 信贷价格
   */
  creditPrice?: number;

  /**
   * 客户组销售订单
   */
  customerGroupSalesOrder?: string;

  /**
   * 订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  destinationCountryOrder?: string;

  /**
   * 地区订单
   */
  regionOrder?: string;

  /**
   * 订单的销售机构
   */
  salesOrganizationOrder?: string;

  /**
   * 订单分销渠道
   */
  distributionChannelOrder?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 总值
   */
  grossAmount?: number;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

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
 * 更新SalesBillingLine DTO
 * 继承 TaktSalesBillingLineCreateDto，添加 SalesBillingLineId 字段
 * 对应前端 SalesBillingLineUpdate
 * @description 对应后端 TaktSalesBillingLineUpdateDto
 */
export interface SalesBillingLineUpdate extends SalesBillingLineCreate {
  /**
   * SalesBillingLineID（标识要更新的实体）
   */
  salesBillingLineId: string;

}


/**
 * SalesBillingLine 作废/撤销作废 DTO
 * 对应前端 SalesBillingLineObsolete
 * @description 对应后端 TaktSalesBillingLineObsoleteDto
 */
export interface SalesBillingLineObsolete {
  /**
   * SalesBillingLineID
   */
  salesBillingLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * SalesBillingLine 导入模板行 DTO
 * 对应前端 SalesBillingLineTemplate
 * @description 对应后端 TaktSalesBillingLineTemplateDto
 */
export interface SalesBillingLineTemplate {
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
   * 销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）
   */
  salesBillingHeaderId?: string;

  /**
   * 开票凭证（冗余：按对应 Id 取主数据名称联动）
   */
  billingDocumentCode?: string;

  /**
   * 项目（开票凭证项目；行号步长生成器用 int，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 已出发票数量
   */
  billingQuantity?: number;

  /**
   * 销售单位
   */
  salesUnit?: string;

  /**
   * 基本计量单位
   */
  baseUnit?: string;

  /**
   * 等级数量
   */
  scaleQuantity?: number;

  /**
   * 库存单位开票数量
   */
  billingQuantitySku?: number;

  /**
   * 净重量
   */
  netWeight?: number;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 重量单位
   */
  weightUnit?: string;

  /**
   * 业务范围
   */
  businessAreaCode?: string;

  /**
   * 定价日期
   */
  pricingDate?: string;

  /**
   * 提供服务日期
   */
  serviceRenderedDate?: string;

  /**
   * 汇率
   */
  pricingExchangeRate?: number;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 参考凭证
   */
  referenceDocumentCode?: string;

  /**
   * 参考项目
   */
  referenceDocumentItem?: number;

  /**
   * 先前凭证类别
   */
  referenceDocumentCategory?: string;

  /**
   * 销售凭证
   */
  salesDocumentCode?: string;

  /**
   * 销售凭证项目
   */
  salesDocumentItem?: number;

  /**
   * 销售凭证参考
   */
  salesDocumentReferenceFlag?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 定价参考物料
   */
  pricingReferenceMaterialCode?: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料组
   */
  materialGroup?: string;

  /**
   * 项目类别
   */
  salesItemCategory?: string;

  /**
   * 产品层次（最长 18，故 Length=18）
   */
  productHierarchy?: string;

  /**
   * 装运点/接收点
   */
  shippingPoint?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 合作伙伴项目
   */
  partnerItem?: number;

  /**
   * 国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  departureCountry?: string;

  /**
   * 交货工厂地区
   */
  plantRegion?: string;

  /**
   * 定价
   */
  pricingFlag?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 成本
   */
  costAmount?: number;

  /**
   * 小计1
   */
  subtotal1?: number;

  /**
   * 小计2
   */
  subtotal2?: number;

  /**
   * 小计3
   */
  subtotal3?: number;

  /**
   * 小计4
   */
  subtotal4?: number;

  /**
   * 小计5
   */
  subtotal5?: number;

  /**
   * 小计6
   */
  subtotal6?: number;

  /**
   * 汇率统计
   */
  statisticsExchangeRate?: number;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 信贷价格
   */
  creditPrice?: number;

  /**
   * 客户组销售订单
   */
  customerGroupSalesOrder?: string;

  /**
   * 订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  destinationCountryOrder?: string;

  /**
   * 地区订单
   */
  regionOrder?: string;

  /**
   * 订单的销售机构
   */
  salesOrganizationOrder?: string;

  /**
   * 订单分销渠道
   */
  distributionChannelOrder?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 总值
   */
  grossAmount?: number;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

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
 * SalesBillingLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesBillingLineImport
 * @description 对应后端 TaktSalesBillingLineImportDto
 */
export interface SalesBillingLineImport {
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
   * 销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）
   */
  salesBillingHeaderId?: string;

  /**
   * 开票凭证（冗余：按对应 Id 取主数据名称联动）
   */
  billingDocumentCode?: string;

  /**
   * 项目（开票凭证项目；行号步长生成器用 int，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 已出发票数量
   */
  billingQuantity?: number;

  /**
   * 销售单位
   */
  salesUnit?: string;

  /**
   * 基本计量单位
   */
  baseUnit?: string;

  /**
   * 等级数量
   */
  scaleQuantity?: number;

  /**
   * 库存单位开票数量
   */
  billingQuantitySku?: number;

  /**
   * 净重量
   */
  netWeight?: number;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 重量单位
   */
  weightUnit?: string;

  /**
   * 业务范围
   */
  businessAreaCode?: string;

  /**
   * 定价日期
   */
  pricingDate?: string;

  /**
   * 提供服务日期
   */
  serviceRenderedDate?: string;

  /**
   * 汇率
   */
  pricingExchangeRate?: number;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 参考凭证
   */
  referenceDocumentCode?: string;

  /**
   * 参考项目
   */
  referenceDocumentItem?: number;

  /**
   * 先前凭证类别
   */
  referenceDocumentCategory?: string;

  /**
   * 销售凭证
   */
  salesDocumentCode?: string;

  /**
   * 销售凭证项目
   */
  salesDocumentItem?: number;

  /**
   * 销售凭证参考
   */
  salesDocumentReferenceFlag?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 定价参考物料
   */
  pricingReferenceMaterialCode?: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料组
   */
  materialGroup?: string;

  /**
   * 项目类别
   */
  salesItemCategory?: string;

  /**
   * 产品层次（最长 18，故 Length=18）
   */
  productHierarchy?: string;

  /**
   * 装运点/接收点
   */
  shippingPoint?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 合作伙伴项目
   */
  partnerItem?: number;

  /**
   * 国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  departureCountry?: string;

  /**
   * 交货工厂地区
   */
  plantRegion?: string;

  /**
   * 定价
   */
  pricingFlag?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 成本
   */
  costAmount?: number;

  /**
   * 小计1
   */
  subtotal1?: number;

  /**
   * 小计2
   */
  subtotal2?: number;

  /**
   * 小计3
   */
  subtotal3?: number;

  /**
   * 小计4
   */
  subtotal4?: number;

  /**
   * 小计5
   */
  subtotal5?: number;

  /**
   * 小计6
   */
  subtotal6?: number;

  /**
   * 汇率统计
   */
  statisticsExchangeRate?: number;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 信贷价格
   */
  creditPrice?: number;

  /**
   * 客户组销售订单
   */
  customerGroupSalesOrder?: string;

  /**
   * 订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  destinationCountryOrder?: string;

  /**
   * 地区订单
   */
  regionOrder?: string;

  /**
   * 订单的销售机构
   */
  salesOrganizationOrder?: string;

  /**
   * 订单分销渠道
   */
  distributionChannelOrder?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 总值
   */
  grossAmount?: number;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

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
 * SalesBillingLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesBillingLineExport
 * @description 对应后端 TaktSalesBillingLineExportDto
 */
export interface SalesBillingLineExport {
  /**
   * SalesBillingLineID
   */
  salesBillingLineId: string;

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
   * 销售开票ID（选项 TaktSalesBillingHeaders/options；DictValue=Id）
   */
  salesBillingHeaderId: string;

  /**
   * 开票凭证（冗余：按对应 Id 取主数据名称联动）
   */
  billingDocumentCode: string;

  /**
   * 项目（开票凭证项目；行号步长生成器用 int，固定步长=10）
   */
  lineNumber: number;

  /**
   * 已出发票数量
   */
  billingQuantity?: number;

  /**
   * 销售单位
   */
  salesUnit?: string;

  /**
   * 基本计量单位
   */
  baseUnit?: string;

  /**
   * 等级数量
   */
  scaleQuantity?: number;

  /**
   * 库存单位开票数量
   */
  billingQuantitySku?: number;

  /**
   * 净重量
   */
  netWeight?: number;

  /**
   * 毛重
   */
  grossWeight?: number;

  /**
   * 重量单位
   */
  weightUnit?: string;

  /**
   * 业务范围
   */
  businessAreaCode?: string;

  /**
   * 定价日期
   */
  pricingDate?: string;

  /**
   * 提供服务日期
   */
  serviceRenderedDate?: string;

  /**
   * 汇率
   */
  pricingExchangeRate?: number;

  /**
   * 净价值
   */
  netAmount?: number;

  /**
   * 参考凭证
   */
  referenceDocumentCode?: string;

  /**
   * 参考项目
   */
  referenceDocumentItem?: number;

  /**
   * 先前凭证类别
   */
  referenceDocumentCategory?: string;

  /**
   * 销售凭证
   */
  salesDocumentCode?: string;

  /**
   * 销售凭证项目
   */
  salesDocumentItem?: number;

  /**
   * 销售凭证参考
   */
  salesDocumentReferenceFlag?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 定价参考物料
   */
  pricingReferenceMaterialCode?: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料组
   */
  materialGroup?: string;

  /**
   * 项目类别
   */
  salesItemCategory?: string;

  /**
   * 产品层次（最长 18，故 Length=18）
   */
  productHierarchy?: string;

  /**
   * 装运点/接收点
   */
  shippingPoint?: string;

  /**
   * 产品组
   */
  division?: string;

  /**
   * 合作伙伴项目
   */
  partnerItem?: number;

  /**
   * 国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  departureCountry?: string;

  /**
   * 交货工厂地区
   */
  plantRegion?: string;

  /**
   * 定价
   */
  pricingFlag?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 成本
   */
  costAmount?: number;

  /**
   * 小计1
   */
  subtotal1?: number;

  /**
   * 小计2
   */
  subtotal2?: number;

  /**
   * 小计3
   */
  subtotal3?: number;

  /**
   * 小计4
   */
  subtotal4?: number;

  /**
   * 小计5
   */
  subtotal5?: number;

  /**
   * 小计6
   */
  subtotal6?: number;

  /**
   * 汇率统计
   */
  statisticsExchangeRate?: number;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 信贷价格
   */
  creditPrice?: number;

  /**
   * 客户组销售订单
   */
  customerGroupSalesOrder?: string;

  /**
   * 订单目的地国家（字典 sys_country_code；DictValue=ISO alpha-2）
   */
  destinationCountryOrder?: string;

  /**
   * 地区订单
   */
  regionOrder?: string;

  /**
   * 订单的销售机构
   */
  salesOrganizationOrder?: string;

  /**
   * 订单分销渠道
   */
  distributionChannelOrder?: string;

  /**
   * SD 凭证类别
   */
  documentCategory?: string;

  /**
   * 税额
   */
  taxAmount?: number;

  /**
   * 总值
   */
  grossAmount?: number;

  /**
   * 换算日期
   */
  exchangeRateDate?: string;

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

