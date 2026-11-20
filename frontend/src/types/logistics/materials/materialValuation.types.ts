// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/materials
// 文件名称：materialValuation.types.ts
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/materials 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 物料评估实体 <para>业务唯一键（新增/更新匹配）：TenantCode+CompanyCode+PlantCode+MaterialCode+PeriodCode；评估类别为业务字段，不参与唯一匹配。</para>
 * 对应前端 TaktMaterialValuationDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MaterialValuation
 * @description 对应后端 TaktMaterialValuationDto
 */
export interface MaterialValuation extends CompanyDtoBase {
  /**
   * MaterialValuationID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  materialValuationId: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（Length=40）
   */
  materialDescription?: string;

  /**
   * 总库存（基本单位，4 位小数）
   */
  totalStock: number;

  /**
   * 总价值（2 位小数）
   */
  totalValue: number;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl: string;

  /**
   * 移动平均价（decimal，5 位小数；相对价格单位）
   */
  movingAveragePrice: number;

  /**
   * 标准价格（decimal，5 位小数；相对价格单位）
   */
  standardPrice: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  currencyCode: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuationCategory: string;

  /**
   * 前期总库存（基本单位，4 位小数）
   */
  priorPeriodTotalStock: number;

  /**
   * 前期总值（2 位小数）
   */
  priorPeriodTotalValue: number;

  /**
   * 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorPeriodPriceControl?: string;

  /**
   * 前期移动平均价（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodMovingAveragePrice: number;

  /**
   * 前期标准价格（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodStandardPrice: number;

  /**
   * 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorPeriodPriceUnit: number;

  /**
   * 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorPeriodValuationCategory?: string;

  /**
   * 上年总库存（基本单位，4 位小数）
   */
  priorYearTotalStock: number;

  /**
   * 上年总值（2 位小数）
   */
  priorYearTotalValue: number;

  /**
   * 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorYearPriceControl?: string;

  /**
   * 上年移动平均价（decimal，5 位小数；相对上年价格单位）
   */
  priorYearMovingAveragePrice: number;

  /**
   * 上年标准价格（decimal，5 位小数；相对上年价格单位）
   */
  priorYearStandardPrice: number;

  /**
   * 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorYearPriceUnit: number;

  /**
   * 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorYearValuationCategory?: string;

  /**
   * 最近价格更改日期
   */
  lastPriceChangeDate?: string;

  /**
   * 产品成本核算号（Length=40）
   */
  productCostingCode?: string;

  /**
   * 成本估算编号（Length=40）
   */
  costEstimateCode?: string;

}


/**
 * MaterialValuation 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MaterialValuationQuery
 * @description 对应后端 TaktMaterialValuationQueryDto
 */
export interface MaterialValuationQuery extends TaktPagedQuery {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（Length=40）
   */
  materialDescription?: string;

  /**
   * 总库存（基本单位，4 位小数）
   */
  totalStock?: number;

  /**
   * 总价值（2 位小数）
   */
  totalValue?: number;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl?: string;

  /**
   * 移动平均价（decimal，5 位小数；相对价格单位）
   */
  movingAveragePrice?: number;

  /**
   * 标准价格（decimal，5 位小数；相对价格单位）
   */
  standardPrice?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  currencyCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuationCategory?: string;

  /**
   * 前期总库存（基本单位，4 位小数）
   */
  priorPeriodTotalStock?: number;

  /**
   * 前期总值（2 位小数）
   */
  priorPeriodTotalValue?: number;

  /**
   * 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorPeriodPriceControl?: string;

  /**
   * 前期移动平均价（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodMovingAveragePrice?: number;

  /**
   * 前期标准价格（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodStandardPrice?: number;

  /**
   * 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorPeriodPriceUnit?: number;

  /**
   * 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorPeriodValuationCategory?: string;

  /**
   * 上年总库存（基本单位，4 位小数）
   */
  priorYearTotalStock?: number;

  /**
   * 上年总值（2 位小数）
   */
  priorYearTotalValue?: number;

  /**
   * 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorYearPriceControl?: string;

  /**
   * 上年移动平均价（decimal，5 位小数；相对上年价格单位）
   */
  priorYearMovingAveragePrice?: number;

  /**
   * 上年标准价格（decimal，5 位小数；相对上年价格单位）
   */
  priorYearStandardPrice?: number;

  /**
   * 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorYearPriceUnit?: number;

  /**
   * 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorYearValuationCategory?: string;

  /**
   * 最近价格更改日期（范围查询-开始）
   */
  lastPriceChangeDateStart?: string;

  /**
   * 最近价格更改日期（范围查询-结束）
   */
  lastPriceChangeDateEnd?: string;

  /**
   * 产品成本核算号（Length=40）
   */
  productCostingCode?: string;

  /**
   * 成本估算编号（Length=40）
   */
  costEstimateCode?: string;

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
 * 创建MaterialValuation DTO
 * 对应前端 MaterialValuationCreate
 * @description 对应后端 TaktMaterialValuationCreateDto
 */
export interface MaterialValuationCreate {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（Length=40）
   */
  materialDescription?: string;

  /**
   * 总库存（基本单位，4 位小数）
   */
  totalStock: number;

  /**
   * 总价值（2 位小数）
   */
  totalValue: number;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl: string;

  /**
   * 移动平均价（decimal，5 位小数；相对价格单位）
   */
  movingAveragePrice: number;

  /**
   * 标准价格（decimal，5 位小数；相对价格单位）
   */
  standardPrice: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  currencyCode: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuationCategory: string;

  /**
   * 前期总库存（基本单位，4 位小数）
   */
  priorPeriodTotalStock: number;

  /**
   * 前期总值（2 位小数）
   */
  priorPeriodTotalValue: number;

  /**
   * 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorPeriodPriceControl?: string;

  /**
   * 前期移动平均价（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodMovingAveragePrice: number;

  /**
   * 前期标准价格（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodStandardPrice: number;

  /**
   * 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorPeriodPriceUnit: number;

  /**
   * 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorPeriodValuationCategory?: string;

  /**
   * 上年总库存（基本单位，4 位小数）
   */
  priorYearTotalStock: number;

  /**
   * 上年总值（2 位小数）
   */
  priorYearTotalValue: number;

  /**
   * 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorYearPriceControl?: string;

  /**
   * 上年移动平均价（decimal，5 位小数；相对上年价格单位）
   */
  priorYearMovingAveragePrice: number;

  /**
   * 上年标准价格（decimal，5 位小数；相对上年价格单位）
   */
  priorYearStandardPrice: number;

  /**
   * 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorYearPriceUnit: number;

  /**
   * 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorYearValuationCategory?: string;

  /**
   * 最近价格更改日期
   */
  lastPriceChangeDate?: string;

  /**
   * 产品成本核算号（Length=40）
   */
  productCostingCode?: string;

  /**
   * 成本估算编号（Length=40）
   */
  costEstimateCode?: string;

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
 * 更新MaterialValuation DTO
 * 继承 TaktMaterialValuationCreateDto，添加 MaterialValuationId 字段
 * 对应前端 MaterialValuationUpdate
 * @description 对应后端 TaktMaterialValuationUpdateDto
 */
export interface MaterialValuationUpdate extends MaterialValuationCreate {
  /**
   * MaterialValuationID（标识要更新的实体）
   */
  materialValuationId: string;

}


/**
 * MaterialValuation 导入模板行 DTO
 * 对应前端 MaterialValuationTemplate
 * @description 对应后端 TaktMaterialValuationTemplateDto
 */
export interface MaterialValuationTemplate {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（Length=40）
   */
  materialDescription?: string;

  /**
   * 总库存（基本单位，4 位小数）
   */
  totalStock?: number;

  /**
   * 总价值（2 位小数）
   */
  totalValue?: number;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl?: string;

  /**
   * 移动平均价（decimal，5 位小数；相对价格单位）
   */
  movingAveragePrice?: number;

  /**
   * 标准价格（decimal，5 位小数；相对价格单位）
   */
  standardPrice?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  currencyCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuationCategory?: string;

  /**
   * 前期总库存（基本单位，4 位小数）
   */
  priorPeriodTotalStock?: number;

  /**
   * 前期总值（2 位小数）
   */
  priorPeriodTotalValue?: number;

  /**
   * 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorPeriodPriceControl?: string;

  /**
   * 前期移动平均价（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodMovingAveragePrice?: number;

  /**
   * 前期标准价格（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodStandardPrice?: number;

  /**
   * 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorPeriodPriceUnit?: number;

  /**
   * 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorPeriodValuationCategory?: string;

  /**
   * 上年总库存（基本单位，4 位小数）
   */
  priorYearTotalStock?: number;

  /**
   * 上年总值（2 位小数）
   */
  priorYearTotalValue?: number;

  /**
   * 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorYearPriceControl?: string;

  /**
   * 上年移动平均价（decimal，5 位小数；相对上年价格单位）
   */
  priorYearMovingAveragePrice?: number;

  /**
   * 上年标准价格（decimal，5 位小数；相对上年价格单位）
   */
  priorYearStandardPrice?: number;

  /**
   * 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorYearPriceUnit?: number;

  /**
   * 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorYearValuationCategory?: string;

  /**
   * 最近价格更改日期
   */
  lastPriceChangeDate?: string;

  /**
   * 产品成本核算号（Length=40）
   */
  productCostingCode?: string;

  /**
   * 成本估算编号（Length=40）
   */
  costEstimateCode?: string;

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
 * MaterialValuation 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MaterialValuationImport
 * @description 对应后端 TaktMaterialValuationImportDto
 */
export interface MaterialValuationImport {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（Length=40）
   */
  materialDescription?: string;

  /**
   * 总库存（基本单位，4 位小数）
   */
  totalStock?: number;

  /**
   * 总价值（2 位小数）
   */
  totalValue?: number;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl?: string;

  /**
   * 移动平均价（decimal，5 位小数；相对价格单位）
   */
  movingAveragePrice?: number;

  /**
   * 标准价格（decimal，5 位小数；相对价格单位）
   */
  standardPrice?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  currencyCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuationCategory?: string;

  /**
   * 前期总库存（基本单位，4 位小数）
   */
  priorPeriodTotalStock?: number;

  /**
   * 前期总值（2 位小数）
   */
  priorPeriodTotalValue?: number;

  /**
   * 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorPeriodPriceControl?: string;

  /**
   * 前期移动平均价（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodMovingAveragePrice?: number;

  /**
   * 前期标准价格（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodStandardPrice?: number;

  /**
   * 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorPeriodPriceUnit?: number;

  /**
   * 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorPeriodValuationCategory?: string;

  /**
   * 上年总库存（基本单位，4 位小数）
   */
  priorYearTotalStock?: number;

  /**
   * 上年总值（2 位小数）
   */
  priorYearTotalValue?: number;

  /**
   * 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorYearPriceControl?: string;

  /**
   * 上年移动平均价（decimal，5 位小数；相对上年价格单位）
   */
  priorYearMovingAveragePrice?: number;

  /**
   * 上年标准价格（decimal，5 位小数；相对上年价格单位）
   */
  priorYearStandardPrice?: number;

  /**
   * 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorYearPriceUnit?: number;

  /**
   * 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorYearValuationCategory?: string;

  /**
   * 最近价格更改日期
   */
  lastPriceChangeDate?: string;

  /**
   * 产品成本核算号（Length=40）
   */
  productCostingCode?: string;

  /**
   * 成本估算编号（Length=40）
   */
  costEstimateCode?: string;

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
 * MaterialValuation 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MaterialValuationExport
 * @description 对应后端 TaktMaterialValuationExportDto
 */
export interface MaterialValuationExport {
  /**
   * MaterialValuationID
   */
  materialValuationId: string;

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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（Length=40）
   */
  materialDescription?: string;

  /**
   * 总库存（基本单位，4 位小数）
   */
  totalStock: number;

  /**
   * 总价值（2 位小数）
   */
  totalValue: number;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl: string;

  /**
   * 移动平均价（decimal，5 位小数；相对价格单位）
   */
  movingAveragePrice: number;

  /**
   * 标准价格（decimal，5 位小数；相对价格单位）
   */
  standardPrice: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
   */
  currencyCode: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuationCategory: string;

  /**
   * 前期总库存（基本单位，4 位小数）
   */
  priorPeriodTotalStock: number;

  /**
   * 前期总值（2 位小数）
   */
  priorPeriodTotalValue: number;

  /**
   * 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorPeriodPriceControl?: string;

  /**
   * 前期移动平均价（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodMovingAveragePrice: number;

  /**
   * 前期标准价格（decimal，5 位小数；相对前期价格单位）
   */
  priorPeriodStandardPrice: number;

  /**
   * 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorPeriodPriceUnit: number;

  /**
   * 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorPeriodValuationCategory?: string;

  /**
   * 上年总库存（基本单位，4 位小数）
   */
  priorYearTotalStock: number;

  /**
   * 上年总值（2 位小数）
   */
  priorYearTotalValue: number;

  /**
   * 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
   */
  priorYearPriceControl?: string;

  /**
   * 上年移动平均价（decimal，5 位小数；相对上年价格单位）
   */
  priorYearMovingAveragePrice: number;

  /**
   * 上年标准价格（decimal，5 位小数；相对上年价格单位）
   */
  priorYearStandardPrice: number;

  /**
   * 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
   */
  priorYearPriceUnit: number;

  /**
   * 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  priorYearValuationCategory?: string;

  /**
   * 最近价格更改日期
   */
  lastPriceChangeDate?: string;

  /**
   * 产品成本核算号（Length=40）
   */
  productCostingCode?: string;

  /**
   * 成本估算编号（Length=40）
   */
  costEstimateCode?: string;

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

