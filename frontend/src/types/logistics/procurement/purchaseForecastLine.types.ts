// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseForecastLine.types.ts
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
 * Takt采购预测明细（一行 = 主表物料在某财年某月的 001/002 计划量；产品/类别/利润中心/机种/物料在主表）
 * 对应前端 TaktPurchaseForecastLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseForecastLine
 * @description 对应后端 TaktPurchaseForecastLineDto
 */
export interface PurchaseForecastLine extends CompanyDtoBase {
  /**
   * PurchaseForecastLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastLineId: string;

  /**
   * 采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastHeaderId: string;

  /**
   * 采购预测名称（填充字段）
   */
  purchaseForecastHeaderName?: string;

  /**
   * 采购预测编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseForecastCode: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）
   */
  fiscalYear: string;

  /**
   * 计划月份（1～12）
   */
  planMonth: number;

  /**
   * 计划数量版本001
   */
  planQuantity001: number;

  /**
   * 计划数量版本002
   */
  planQuantity002: number;

  /**
   * 计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）
   */
  planQuantityDelta: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 预计单价
   */
  estimatedUnitPrice: number;

  /**
   * 预计金额
   */
  estimatedAmount: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseForecastLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseForecastLineQuery
 * @description 对应后端 TaktPurchaseForecastLineQueryDto
 */
export interface PurchaseForecastLineQuery extends TaktPagedQuery {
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
   * 采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastHeaderId?: string;

  /**
   * 采购预测编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseForecastCode?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）
   */
  fiscalYear?: string;

  /**
   * 计划月份（1～12）
   */
  planMonth?: number;

  /**
   * 计划数量版本001
   */
  planQuantity001?: number;

  /**
   * 计划数量版本002
   */
  planQuantity002?: number;

  /**
   * 计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）
   */
  planQuantityDelta?: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 预计单价
   */
  estimatedUnitPrice?: number;

  /**
   * 预计金额
   */
  estimatedAmount?: number;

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
 * 创建PurchaseForecastLine DTO
 * 对应前端 PurchaseForecastLineCreate
 * @description 对应后端 TaktPurchaseForecastLineCreateDto
 */
export interface PurchaseForecastLineCreate {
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
   * 采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastHeaderId: string;

  /**
   * 采购预测编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseForecastCode: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）
   */
  fiscalYear: string;

  /**
   * 计划月份（1～12）
   */
  planMonth: number;

  /**
   * 计划数量版本001
   */
  planQuantity001: number;

  /**
   * 计划数量版本002
   */
  planQuantity002: number;

  /**
   * 计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）
   */
  planQuantityDelta: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 预计单价
   */
  estimatedUnitPrice: number;

  /**
   * 预计金额
   */
  estimatedAmount: number;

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
 * 更新PurchaseForecastLine DTO
 * 继承 TaktPurchaseForecastLineCreateDto，添加 PurchaseForecastLineId 字段
 * 对应前端 PurchaseForecastLineUpdate
 * @description 对应后端 TaktPurchaseForecastLineUpdateDto
 */
export interface PurchaseForecastLineUpdate extends PurchaseForecastLineCreate {
  /**
   * PurchaseForecastLineID（标识要更新的实体）
   */
  purchaseForecastLineId: string;

}


/**
 * PurchaseForecastLine 作废/撤销作废 DTO
 * 对应前端 PurchaseForecastLineObsolete
 * @description 对应后端 TaktPurchaseForecastLineObsoleteDto
 */
export interface PurchaseForecastLineObsolete {
  /**
   * PurchaseForecastLineID
   */
  purchaseForecastLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseForecastLine 导入模板行 DTO
 * 对应前端 PurchaseForecastLineTemplate
 * @description 对应后端 TaktPurchaseForecastLineTemplateDto
 */
export interface PurchaseForecastLineTemplate {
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
   * 采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastHeaderId?: string;

  /**
   * 采购预测编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseForecastCode?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）
   */
  fiscalYear?: string;

  /**
   * 计划月份（1～12）
   */
  planMonth?: number;

  /**
   * 计划数量版本001
   */
  planQuantity001?: number;

  /**
   * 计划数量版本002
   */
  planQuantity002?: number;

  /**
   * 计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）
   */
  planQuantityDelta?: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 预计单价
   */
  estimatedUnitPrice?: number;

  /**
   * 预计金额
   */
  estimatedAmount?: number;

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
 * PurchaseForecastLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseForecastLineImport
 * @description 对应后端 TaktPurchaseForecastLineImportDto
 */
export interface PurchaseForecastLineImport {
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
   * 采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastHeaderId?: string;

  /**
   * 采购预测编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseForecastCode?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）
   */
  fiscalYear?: string;

  /**
   * 计划月份（1～12）
   */
  planMonth?: number;

  /**
   * 计划数量版本001
   */
  planQuantity001?: number;

  /**
   * 计划数量版本002
   */
  planQuantity002?: number;

  /**
   * 计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）
   */
  planQuantityDelta?: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 预计单价
   */
  estimatedUnitPrice?: number;

  /**
   * 预计金额
   */
  estimatedAmount?: number;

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
 * PurchaseForecastLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseForecastLineExport
 * @description 对应后端 TaktPurchaseForecastLineExportDto
 */
export interface PurchaseForecastLineExport {
  /**
   * PurchaseForecastLineID
   */
  purchaseForecastLineId: string;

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
   * 采购预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastHeaderId: string;

  /**
   * 采购预测编码（冗余：按对应 Id 取主数据名称联动）
   */
  purchaseForecastCode: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 财年（选项 TaktFinancialPeriods/options；DictValue=FinancialYearCode，如 FY2027）
   */
  fiscalYear: string;

  /**
   * 计划月份（1～12）
   */
  planMonth: number;

  /**
   * 计划数量版本001
   */
  planQuantity001: number;

  /**
   * 计划数量版本002
   */
  planQuantity002: number;

  /**
   * 计划增减（版本002 − 版本001；可为负表示减量；服务层写入，禁止手改）
   */
  planQuantityDelta: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 预计单价
   */
  estimatedUnitPrice: number;

  /**
   * 预计金额
   */
  estimatedAmount: number;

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

