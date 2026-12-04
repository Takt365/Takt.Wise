// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：grossProfit.types.ts
// 创建时间：2026-12-03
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
 * 销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料。金额由业务计算后写入。
 * 对应前端 TaktSalesGrossProfitDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SalesGrossProfit
 * @description 对应后端 TaktSalesGrossProfitDto
 */
export interface SalesGrossProfit extends CompanyDtoBase {
  /**
   * SalesGrossProfitID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesGrossProfitId: string;

  /**
   * 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
   */
  periodCode: string;

  /**
   * 成品物料（本厂物料编码）
   */
  materialCode: string;

  /**
   * 物料描述
   */
  materialDescription: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
   */
  materialType: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 原币 FOB
   */
  originalFobAmount: number;

  /**
   * 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
   */
  originalCurrencyCode: string;

  /**
   * 本位 FOB
   */
  localFobAmount: number;

  /**
   * 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
   */
  localCurrencyCode: string;

  /**
   * 本位移动价格
   */
  localMovingPrice: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 汇率（1 单位原币 = ExchangeRate 单位本币）
   */
  exchangeRate: number;

  /**
   * 本币毛利额
   */
  localGrossProfitAmount: number;

  /**
   * 本币毛利率（百分数；12.50000 表示 12.5%）
   */
  localGrossProfitRate: number;

  /**
   * 原币 FOB 折本币
   */
  originalFobLocalAmount: number;

  /**
   * 原币毛利额
   */
  originalGrossProfitAmount: number;

  /**
   * 原币毛利率（百分数；12.50000 表示 12.5%）
   */
  originalGrossProfitRate: number;

  /**
   * 本币与原币毛利额合计
   */
  combinedGrossProfitAmount: number;

  /**
   * 本币与原币毛利率（百分数；12.50000 表示 12.5%）
   */
  combinedGrossProfitRate: number;

  /**
   * 前回毛利额
   */
  previousGrossProfitAmount: number;

  /**
   * 环比增减（本币+原币毛利额相对前回毛利额）
   */
  periodChangeAmount: number;

  /**
   * BOM 成本
   */
  bomCost: number;

  /**
   * 本月 FC 台数（预测台数）
   */
  currentMonthFcQuantity: number;

  /**
   * 剩余 FC 台数（预测台数）
   */
  remainingFcQuantity: number;

}

/**
 * SalesGrossProfit 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesGrossProfitQuery
 * @description 对应后端 TaktSalesGrossProfitQueryDto
 */
export interface SalesGrossProfitQuery extends TaktPagedQuery {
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
   * 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
   */
  periodCode?: string;

  /**
   * 成品物料（本厂物料编码）
   */
  materialCode?: string;

  /**
   * 物料描述
   */
  materialDescription?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
   */
  materialType?: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 原币 FOB
   */
  originalFobAmount?: number;

  /**
   * 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
   */
  originalCurrencyCode?: string;

  /**
   * 本位 FOB
   */
  localFobAmount?: number;

  /**
   * 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
   */
  localCurrencyCode?: string;

  /**
   * 本位移动价格
   */
  localMovingPrice?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 汇率（1 单位原币 = ExchangeRate 单位本币）
   */
  exchangeRate?: number;

  /**
   * 本币毛利额
   */
  localGrossProfitAmount?: number;

  /**
   * 本币毛利率（百分数；12.50000 表示 12.5%）
   */
  localGrossProfitRate?: number;

  /**
   * 原币 FOB 折本币
   */
  originalFobLocalAmount?: number;

  /**
   * 原币毛利额
   */
  originalGrossProfitAmount?: number;

  /**
   * 原币毛利率（百分数；12.50000 表示 12.5%）
   */
  originalGrossProfitRate?: number;

  /**
   * 本币与原币毛利额合计
   */
  combinedGrossProfitAmount?: number;

  /**
   * 本币与原币毛利率（百分数；12.50000 表示 12.5%）
   */
  combinedGrossProfitRate?: number;

  /**
   * 前回毛利额
   */
  previousGrossProfitAmount?: number;

  /**
   * 环比增减（本币+原币毛利额相对前回毛利额）
   */
  periodChangeAmount?: number;

  /**
   * BOM 成本
   */
  bomCost?: number;

  /**
   * 本月 FC 台数（预测台数）
   */
  currentMonthFcQuantity?: number;

  /**
   * 剩余 FC 台数（预测台数）
   */
  remainingFcQuantity?: number;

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
 * 创建SalesGrossProfit DTO
 * 对应前端 SalesGrossProfitCreate
 * @description 对应后端 TaktSalesGrossProfitCreateDto
 */
export interface SalesGrossProfitCreate {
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
   * 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
   */
  periodCode: string;

  /**
   * 成品物料（本厂物料编码）
   */
  materialCode: string;

  /**
   * 物料描述
   */
  materialDescription: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
   */
  materialType: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 原币 FOB
   */
  originalFobAmount: number;

  /**
   * 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
   */
  originalCurrencyCode: string;

  /**
   * 本位 FOB
   */
  localFobAmount: number;

  /**
   * 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
   */
  localCurrencyCode: string;

  /**
   * 本位移动价格
   */
  localMovingPrice: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 汇率（1 单位原币 = ExchangeRate 单位本币）
   */
  exchangeRate: number;

  /**
   * 本币毛利额
   */
  localGrossProfitAmount: number;

  /**
   * 本币毛利率（百分数；12.50000 表示 12.5%）
   */
  localGrossProfitRate: number;

  /**
   * 原币 FOB 折本币
   */
  originalFobLocalAmount: number;

  /**
   * 原币毛利额
   */
  originalGrossProfitAmount: number;

  /**
   * 原币毛利率（百分数；12.50000 表示 12.5%）
   */
  originalGrossProfitRate: number;

  /**
   * 本币与原币毛利额合计
   */
  combinedGrossProfitAmount: number;

  /**
   * 本币与原币毛利率（百分数；12.50000 表示 12.5%）
   */
  combinedGrossProfitRate: number;

  /**
   * 前回毛利额
   */
  previousGrossProfitAmount: number;

  /**
   * 环比增减（本币+原币毛利额相对前回毛利额）
   */
  periodChangeAmount: number;

  /**
   * BOM 成本
   */
  bomCost: number;

  /**
   * 本月 FC 台数（预测台数）
   */
  currentMonthFcQuantity: number;

  /**
   * 剩余 FC 台数（预测台数）
   */
  remainingFcQuantity: number;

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
 * 更新SalesGrossProfit DTO
 * 继承 TaktSalesGrossProfitCreateDto，添加 SalesGrossProfitId 字段
 * 对应前端 SalesGrossProfitUpdate
 * @description 对应后端 TaktSalesGrossProfitUpdateDto
 */
export interface SalesGrossProfitUpdate extends SalesGrossProfitCreate {
  /**
   * SalesGrossProfitID（标识要更新的实体）
   */
  salesGrossProfitId: string;

}

/**
 * SalesGrossProfit 状态更新 DTO
 * 对应前端 SalesGrossProfitStatus
 * @description 对应后端 TaktSalesGrossProfitStatusDto
 */
export interface SalesGrossProfitStatus {
  /**
   * SalesGrossProfitID
   */
  salesGrossProfitId: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

}

/**
 * SalesGrossProfit 导入模板行 DTO
 * 对应前端 SalesGrossProfitTemplate
 * @description 对应后端 TaktSalesGrossProfitTemplateDto
 */
export interface SalesGrossProfitTemplate {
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
   * 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
   */
  periodCode?: string;

  /**
   * 成品物料（本厂物料编码）
   */
  materialCode?: string;

  /**
   * 物料描述
   */
  materialDescription?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
   */
  materialType?: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 原币 FOB
   */
  originalFobAmount?: number;

  /**
   * 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
   */
  originalCurrencyCode?: string;

  /**
   * 本位 FOB
   */
  localFobAmount?: number;

  /**
   * 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
   */
  localCurrencyCode?: string;

  /**
   * 本位移动价格
   */
  localMovingPrice?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 汇率（1 单位原币 = ExchangeRate 单位本币）
   */
  exchangeRate?: number;

  /**
   * 本币毛利额
   */
  localGrossProfitAmount?: number;

  /**
   * 本币毛利率（百分数；12.50000 表示 12.5%）
   */
  localGrossProfitRate?: number;

  /**
   * 原币 FOB 折本币
   */
  originalFobLocalAmount?: number;

  /**
   * 原币毛利额
   */
  originalGrossProfitAmount?: number;

  /**
   * 原币毛利率（百分数；12.50000 表示 12.5%）
   */
  originalGrossProfitRate?: number;

  /**
   * 本币与原币毛利额合计
   */
  combinedGrossProfitAmount?: number;

  /**
   * 本币与原币毛利率（百分数；12.50000 表示 12.5%）
   */
  combinedGrossProfitRate?: number;

  /**
   * 前回毛利额
   */
  previousGrossProfitAmount?: number;

  /**
   * 环比增减（本币+原币毛利额相对前回毛利额）
   */
  periodChangeAmount?: number;

  /**
   * BOM 成本
   */
  bomCost?: number;

  /**
   * 本月 FC 台数（预测台数）
   */
  currentMonthFcQuantity?: number;

  /**
   * 剩余 FC 台数（预测台数）
   */
  remainingFcQuantity?: number;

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
 * SalesGrossProfit 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesGrossProfitImport
 * @description 对应后端 TaktSalesGrossProfitImportDto
 */
export interface SalesGrossProfitImport {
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
   * 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
   */
  periodCode?: string;

  /**
   * 成品物料（本厂物料编码）
   */
  materialCode?: string;

  /**
   * 物料描述
   */
  materialDescription?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
   */
  materialType?: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 原币 FOB
   */
  originalFobAmount?: number;

  /**
   * 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
   */
  originalCurrencyCode?: string;

  /**
   * 本位 FOB
   */
  localFobAmount?: number;

  /**
   * 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
   */
  localCurrencyCode?: string;

  /**
   * 本位移动价格
   */
  localMovingPrice?: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 汇率（1 单位原币 = ExchangeRate 单位本币）
   */
  exchangeRate?: number;

  /**
   * 本币毛利额
   */
  localGrossProfitAmount?: number;

  /**
   * 本币毛利率（百分数；12.50000 表示 12.5%）
   */
  localGrossProfitRate?: number;

  /**
   * 原币 FOB 折本币
   */
  originalFobLocalAmount?: number;

  /**
   * 原币毛利额
   */
  originalGrossProfitAmount?: number;

  /**
   * 原币毛利率（百分数；12.50000 表示 12.5%）
   */
  originalGrossProfitRate?: number;

  /**
   * 本币与原币毛利额合计
   */
  combinedGrossProfitAmount?: number;

  /**
   * 本币与原币毛利率（百分数；12.50000 表示 12.5%）
   */
  combinedGrossProfitRate?: number;

  /**
   * 前回毛利额
   */
  previousGrossProfitAmount?: number;

  /**
   * 环比增减（本币+原币毛利额相对前回毛利额）
   */
  periodChangeAmount?: number;

  /**
   * BOM 成本
   */
  bomCost?: number;

  /**
   * 本月 FC 台数（预测台数）
   */
  currentMonthFcQuantity?: number;

  /**
   * 剩余 FC 台数（预测台数）
   */
  remainingFcQuantity?: number;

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
 * SalesGrossProfit 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesGrossProfitExport
 * @description 对应后端 TaktSalesGrossProfitExportDto
 */
export interface SalesGrossProfitExport {
  /**
   * SalesGrossProfitID
   */
  salesGrossProfitId: string;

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
   * 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
   */
  periodCode: string;

  /**
   * 成品物料（本厂物料编码）
   */
  materialCode: string;

  /**
   * 物料描述
   */
  materialDescription: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
   */
  materialType: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 原币 FOB
   */
  originalFobAmount: number;

  /**
   * 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
   */
  originalCurrencyCode: string;

  /**
   * 本位 FOB
   */
  localFobAmount: number;

  /**
   * 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
   */
  localCurrencyCode: string;

  /**
   * 本位移动价格
   */
  localMovingPrice: number;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 汇率（1 单位原币 = ExchangeRate 单位本币）
   */
  exchangeRate: number;

  /**
   * 本币毛利额
   */
  localGrossProfitAmount: number;

  /**
   * 本币毛利率（百分数；12.50000 表示 12.5%）
   */
  localGrossProfitRate: number;

  /**
   * 原币 FOB 折本币
   */
  originalFobLocalAmount: number;

  /**
   * 原币毛利额
   */
  originalGrossProfitAmount: number;

  /**
   * 原币毛利率（百分数；12.50000 表示 12.5%）
   */
  originalGrossProfitRate: number;

  /**
   * 本币与原币毛利额合计
   */
  combinedGrossProfitAmount: number;

  /**
   * 本币与原币毛利率（百分数；12.50000 表示 12.5%）
   */
  combinedGrossProfitRate: number;

  /**
   * 前回毛利额
   */
  previousGrossProfitAmount: number;

  /**
   * 环比增减（本币+原币毛利额相对前回毛利额）
   */
  periodChangeAmount: number;

  /**
   * BOM 成本
   */
  bomCost: number;

  /**
   * 本月 FC 台数（预测台数）
   */
  currentMonthFcQuantity: number;

  /**
   * 剩余 FC 台数（预测台数）
   */
  remainingFcQuantity: number;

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

