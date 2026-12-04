// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mrp
// 文件名称：history.types.ts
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
 * MRP 历史记录（运算/发布审计；页面只读查询与导出）
 * 对应前端 TaktMrpHistoryDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MrpHistory
 * @description 对应后端 TaktMrpHistoryDto
 */
export interface MrpHistory extends CompanyDtoBase {
  /**
   * MrpHistoryID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mrpHistoryId: string;

  /**
   * 历史编码（同次运算唯一业务码）
   */
  historyCode: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * MRP 头表 名称（填充字段）
   */
  materialRequirementsPlanningHeaderName?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 动作类型（0=运算 1=发布）
   */
  actionType: number;

  /**
   * 运算开始时间
   */
  runAt: string;

  /**
   * 耗时毫秒
   */
  elapsedMs: number;

  /**
   * 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
   */
  resultStatus: number;

  /**
   * 明细行数
   */
  lineCount: number;

  /**
   * BOM 类型（快照）
   */
  bomType?: number;

  /**
   * 最大展开层级（快照）
   */
  maxBomLevel?: number;

  /**
   * 计入开放采购订单（快照；字典 sys_yes_no）
   */
  includeOpenPurchaseOrders?: number;

  /**
   * 计入计划订单（快照；字典 sys_yes_no）
   */
  includePlannedOrders?: number;

  /**
   * 参数编码（运算时采用的参数，可空）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（快照，可空）
   */
  periodSchemeCode?: string;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

}

/**
 * MrpHistory 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MrpHistoryQuery
 * @description 对应后端 TaktMrpHistoryQueryDto
 */
export interface MrpHistoryQuery extends TaktPagedQuery {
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
   * 历史编码（同次运算唯一业务码）
   */
  historyCode?: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 动作类型（0=运算 1=发布）
   */
  actionType?: number;

  /**
   * 运算开始时间（范围查询-开始）
   */
  runAtStart?: string;

  /**
   * 运算开始时间（范围查询-结束）
   */
  runAtEnd?: string;

  /**
   * 耗时毫秒
   */
  elapsedMs?: number;

  /**
   * 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
   */
  resultStatus?: number;

  /**
   * 明细行数
   */
  lineCount?: number;

  /**
   * BOM 类型（快照）
   */
  bomType?: number;

  /**
   * 最大展开层级（快照）
   */
  maxBomLevel?: number;

  /**
   * 计入开放采购订单（快照；字典 sys_yes_no）
   */
  includeOpenPurchaseOrders?: number;

  /**
   * 计入计划订单（快照；字典 sys_yes_no）
   */
  includePlannedOrders?: number;

  /**
   * 参数编码（运算时采用的参数，可空）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（快照，可空）
   */
  periodSchemeCode?: string;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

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
 * 创建MrpHistory DTO
 * 对应前端 MrpHistoryCreate
 * @description 对应后端 TaktMrpHistoryCreateDto
 */
export interface MrpHistoryCreate {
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
   * 历史编码（同次运算唯一业务码）
   */
  historyCode: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 动作类型（0=运算 1=发布）
   */
  actionType: number;

  /**
   * 运算开始时间
   */
  runAt: string;

  /**
   * 耗时毫秒
   */
  elapsedMs: number;

  /**
   * 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
   */
  resultStatus: number;

  /**
   * 明细行数
   */
  lineCount: number;

  /**
   * BOM 类型（快照）
   */
  bomType?: number;

  /**
   * 最大展开层级（快照）
   */
  maxBomLevel?: number;

  /**
   * 计入开放采购订单（快照；字典 sys_yes_no）
   */
  includeOpenPurchaseOrders?: number;

  /**
   * 计入计划订单（快照；字典 sys_yes_no）
   */
  includePlannedOrders?: number;

  /**
   * 参数编码（运算时采用的参数，可空）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（快照，可空）
   */
  periodSchemeCode?: string;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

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
 * 更新MrpHistory DTO
 * 继承 TaktMrpHistoryCreateDto，添加 MrpHistoryId 字段
 * 对应前端 MrpHistoryUpdate
 * @description 对应后端 TaktMrpHistoryUpdateDto
 */
export interface MrpHistoryUpdate extends MrpHistoryCreate {
  /**
   * MrpHistoryID（标识要更新的实体）
   */
  mrpHistoryId: string;

}

/**
 * MrpHistory 状态更新 DTO
 * 对应前端 MrpHistoryStatus
 * @description 对应后端 TaktMrpHistoryStatusDto
 */
export interface MrpHistoryStatus {
  /**
   * MrpHistoryID
   */
  mrpHistoryId: string;

  /**
   * 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
   */
  resultStatus: number;

}

/**
 * MrpHistory 导入模板行 DTO
 * 对应前端 MrpHistoryTemplate
 * @description 对应后端 TaktMrpHistoryTemplateDto
 */
export interface MrpHistoryTemplate {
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
   * 历史编码（同次运算唯一业务码）
   */
  historyCode?: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 动作类型（0=运算 1=发布）
   */
  actionType?: number;

  /**
   * 运算开始时间
   */
  runAt?: string;

  /**
   * 耗时毫秒
   */
  elapsedMs?: number;

  /**
   * 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
   */
  resultStatus?: number;

  /**
   * 明细行数
   */
  lineCount?: number;

  /**
   * BOM 类型（快照）
   */
  bomType?: number;

  /**
   * 最大展开层级（快照）
   */
  maxBomLevel?: number;

  /**
   * 计入开放采购订单（快照；字典 sys_yes_no）
   */
  includeOpenPurchaseOrders?: number;

  /**
   * 计入计划订单（快照；字典 sys_yes_no）
   */
  includePlannedOrders?: number;

  /**
   * 参数编码（运算时采用的参数，可空）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（快照，可空）
   */
  periodSchemeCode?: string;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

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
 * MrpHistory 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MrpHistoryImport
 * @description 对应后端 TaktMrpHistoryImportDto
 */
export interface MrpHistoryImport {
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
   * 历史编码（同次运算唯一业务码）
   */
  historyCode?: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 动作类型（0=运算 1=发布）
   */
  actionType?: number;

  /**
   * 运算开始时间
   */
  runAt?: string;

  /**
   * 耗时毫秒
   */
  elapsedMs?: number;

  /**
   * 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
   */
  resultStatus?: number;

  /**
   * 明细行数
   */
  lineCount?: number;

  /**
   * BOM 类型（快照）
   */
  bomType?: number;

  /**
   * 最大展开层级（快照）
   */
  maxBomLevel?: number;

  /**
   * 计入开放采购订单（快照；字典 sys_yes_no）
   */
  includeOpenPurchaseOrders?: number;

  /**
   * 计入计划订单（快照；字典 sys_yes_no）
   */
  includePlannedOrders?: number;

  /**
   * 参数编码（运算时采用的参数，可空）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（快照，可空）
   */
  periodSchemeCode?: string;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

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
 * MrpHistory 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MrpHistoryExport
 * @description 对应后端 TaktMrpHistoryExportDto
 */
export interface MrpHistoryExport {
  /**
   * MrpHistoryID
   */
  mrpHistoryId: string;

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
   * 历史编码（同次运算唯一业务码）
   */
  historyCode: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 动作类型（0=运算 1=发布）
   */
  actionType: number;

  /**
   * 运算开始时间
   */
  runAt: string;

  /**
   * 耗时毫秒
   */
  elapsedMs: number;

  /**
   * 结果状态（0=失败 1=成功；与 MRP RunStatus 终态对应）
   */
  resultStatus: number;

  /**
   * 明细行数
   */
  lineCount: number;

  /**
   * BOM 类型（快照）
   */
  bomType?: number;

  /**
   * 最大展开层级（快照）
   */
  maxBomLevel?: number;

  /**
   * 计入开放采购订单（快照；字典 sys_yes_no）
   */
  includeOpenPurchaseOrders?: number;

  /**
   * 计入计划订单（快照；字典 sys_yes_no）
   */
  includePlannedOrders?: number;

  /**
   * 参数编码（运算时采用的参数，可空）
   */
  parameterCode?: string;

  /**
   * 周期方案编码（快照，可空）
   */
  periodSchemeCode?: string;

  /**
   * 错误信息（失败时）
   */
  errorMessage?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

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

