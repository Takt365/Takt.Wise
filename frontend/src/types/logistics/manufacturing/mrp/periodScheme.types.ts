// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mrp
// 文件名称：periodScheme.types.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mrp 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * MRP 周期方案（公司+工厂级）
 * 对应前端 TaktMrpPeriodSchemeDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MrpPeriodScheme
 * @description 对应后端 TaktMrpPeriodSchemeDto
 */
export interface MrpPeriodScheme extends CompanyDtoBase {
  /**
   * MrpPeriodSchemeID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mrpPeriodSchemeId: string;

  /**
   * 周期方案编码（租户+公司+工厂内业务唯一）
   */
  periodSchemeCode: string;

  /**
   * 周期方案名称
   */
  periodSchemeName: string;

  /**
   * 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
   */
  bucketType: number;

  /**
   * 展望期桶数（时间桶个数；默认 12）
   */
  horizonPeriods: number;

  /**
   * 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
   */
  horizonDays?: number;

  /**
   * 锚定方式（0=今天 1=计划周期开始日）
   */
  anchorType: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault: number;

  /**
   * 方案说明
   */
  schemeDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  periodSchemeStatus: number;

}

/**
 * MrpPeriodScheme 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MrpPeriodSchemeQuery
 * @description 对应后端 TaktMrpPeriodSchemeQueryDto
 */
export interface MrpPeriodSchemeQuery extends TaktPagedQuery {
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
   * 周期方案编码（租户+公司+工厂内业务唯一）
   */
  periodSchemeCode?: string;

  /**
   * 周期方案名称
   */
  periodSchemeName?: string;

  /**
   * 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
   */
  bucketType?: number;

  /**
   * 展望期桶数（时间桶个数；默认 12）
   */
  horizonPeriods?: number;

  /**
   * 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
   */
  horizonDays?: number;

  /**
   * 锚定方式（0=今天 1=计划周期开始日）
   */
  anchorType?: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault?: number;

  /**
   * 方案说明
   */
  schemeDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  periodSchemeStatus?: number;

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
 * 创建MrpPeriodScheme DTO
 * 对应前端 MrpPeriodSchemeCreate
 * @description 对应后端 TaktMrpPeriodSchemeCreateDto
 */
export interface MrpPeriodSchemeCreate {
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
   * 周期方案编码（租户+公司+工厂内业务唯一）
   */
  periodSchemeCode: string;

  /**
   * 周期方案名称
   */
  periodSchemeName: string;

  /**
   * 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
   */
  bucketType: number;

  /**
   * 展望期桶数（时间桶个数；默认 12）
   */
  horizonPeriods: number;

  /**
   * 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
   */
  horizonDays?: number;

  /**
   * 锚定方式（0=今天 1=计划周期开始日）
   */
  anchorType: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault: number;

  /**
   * 方案说明
   */
  schemeDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  periodSchemeStatus: number;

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
 * 更新MrpPeriodScheme DTO
 * 继承 TaktMrpPeriodSchemeCreateDto，添加 MrpPeriodSchemeId 字段
 * 对应前端 MrpPeriodSchemeUpdate
 * @description 对应后端 TaktMrpPeriodSchemeUpdateDto
 */
export interface MrpPeriodSchemeUpdate extends MrpPeriodSchemeCreate {
  /**
   * MrpPeriodSchemeID（标识要更新的实体）
   */
  mrpPeriodSchemeId: string;

}

/**
 * MrpPeriodScheme 状态更新 DTO
 * 对应前端 MrpPeriodSchemeStatus
 * @description 对应后端 TaktMrpPeriodSchemeStatusDto
 */
export interface MrpPeriodSchemeStatus {
  /**
   * MrpPeriodSchemeID
   */
  mrpPeriodSchemeId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  periodSchemeStatus: number;

}

/**
 * MrpPeriodScheme 导入模板行 DTO
 * 对应前端 MrpPeriodSchemeTemplate
 * @description 对应后端 TaktMrpPeriodSchemeTemplateDto
 */
export interface MrpPeriodSchemeTemplate {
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
   * 周期方案编码（租户+公司+工厂内业务唯一）
   */
  periodSchemeCode?: string;

  /**
   * 周期方案名称
   */
  periodSchemeName?: string;

  /**
   * 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
   */
  bucketType?: number;

  /**
   * 展望期桶数（时间桶个数；默认 12）
   */
  horizonPeriods?: number;

  /**
   * 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
   */
  horizonDays?: number;

  /**
   * 锚定方式（0=今天 1=计划周期开始日）
   */
  anchorType?: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault?: number;

  /**
   * 方案说明
   */
  schemeDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  periodSchemeStatus?: number;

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
 * MrpPeriodScheme 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MrpPeriodSchemeImport
 * @description 对应后端 TaktMrpPeriodSchemeImportDto
 */
export interface MrpPeriodSchemeImport {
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
   * 周期方案编码（租户+公司+工厂内业务唯一）
   */
  periodSchemeCode?: string;

  /**
   * 周期方案名称
   */
  periodSchemeName?: string;

  /**
   * 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
   */
  bucketType?: number;

  /**
   * 展望期桶数（时间桶个数；默认 12）
   */
  horizonPeriods?: number;

  /**
   * 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
   */
  horizonDays?: number;

  /**
   * 锚定方式（0=今天 1=计划周期开始日）
   */
  anchorType?: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault?: number;

  /**
   * 方案说明
   */
  schemeDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  periodSchemeStatus?: number;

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
 * MrpPeriodScheme 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MrpPeriodSchemeExport
 * @description 对应后端 TaktMrpPeriodSchemeExportDto
 */
export interface MrpPeriodSchemeExport {
  /**
   * MrpPeriodSchemeID
   */
  mrpPeriodSchemeId: string;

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
   * 周期方案编码（租户+公司+工厂内业务唯一）
   */
  periodSchemeCode: string;

  /**
   * 周期方案名称
   */
  periodSchemeName: string;

  /**
   * 时间桶粒度（0=日 1=周 2=月；与 MPS BucketType 语义对齐）
   */
  bucketType: number;

  /**
   * 展望期桶数（时间桶个数；默认 12）
   */
  horizonPeriods: number;

  /**
   * 展望天数（可选；有值时优先于 HorizonPeriods×桶长换算）
   */
  horizonDays?: number;

  /**
   * 锚定方式（0=今天 1=计划周期开始日）
   */
  anchorType: number;

  /**
   * 是否工厂默认（字典 sys_yes_no；0=否 1=是）
   */
  isDefault: number;

  /**
   * 方案说明
   */
  schemeDescription?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  periodSchemeStatus: number;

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

