// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/foundation
// 文件名称：dictHeader.types.ts
// 创建时间：2026-07-20
// 创建人：Takt365(Auto Generated)
// 功能描述：foundation 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  TaktPagedQuery,
  TenantCoreDtoBase
} from '@/types/common.types';

/**
 * 字典类型实体 用于定义系统中使用的各种字典分类，如：订单状态、用户类型、审批状态等 租户级实体：字典类型在租户内共享，不需要公司隔离
 * 对应前端 TaktDictHeaderDto
 * 继承 TaktTenantCoreDtoBase（组合 4）
 * 对应前端 DictHeader
 * @description 对应后端 TaktDictHeaderDto
 */
export interface DictHeader extends TenantCoreDtoBase {
  /**
   * DictHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  dictHeaderId: string;

  /**
   * 字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，Length=140；如 accounting_controlling_cost_center_type）
   */
  dictHeaderCode: string;

  /**
   * 字典类型名称（如：订单状态、用户类型）
   */
  dictHeaderName: string;

  /**
   * 数据源（字典 sys_data_source；0=系统表 1=SQL查询）
   */
  dataSource: number;

  /**
   * SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder
   */
  dictScript?: string;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是）
   */
  isBuiltIn: number;

  /**
   * 排序号
   */
  sortOrder: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  dictStatus: number;

  /**
   * 字典数据列表（一对多关联） （子表：TaktDictLine）
   */
  lines?: DictLine[];

}

/**
 * DictHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 DictHeaderQuery
 * @description 对应后端 TaktDictHeaderQueryDto
 */
export interface DictHeaderQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，Length=140；如 accounting_controlling_cost_center_type）
   */
  dictHeaderCode?: string;

  /**
   * 字典类型名称（如：订单状态、用户类型）
   */
  dictHeaderName?: string;

  /**
   * 数据源（字典 sys_data_source；0=系统表 1=SQL查询）
   */
  dataSource?: number;

  /**
   * SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder
   */
  dictScript?: string;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是）
   */
  isBuiltIn?: number;

  /**
   * 排序号
   */
  sortOrder?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  dictStatus?: number;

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
 * 创建DictHeader DTO
 * 对应前端 DictHeaderCreate
 * @description 对应后端 TaktDictHeaderCreateDto
 */
export interface DictHeaderCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，Length=140；如 accounting_controlling_cost_center_type）
   */
  dictHeaderCode: string;

  /**
   * 字典类型名称（如：订单状态、用户类型）
   */
  dictHeaderName: string;

  /**
   * 数据源（字典 sys_data_source；0=系统表 1=SQL查询）
   */
  dataSource: number;

  /**
   * SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder
   */
  dictScript?: string;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是）
   */
  isBuiltIn: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  dictStatus: number;

  /**
   * 字典数据列表（一对多关联）（子表，级联保存）
   */
  lines?: DictLineCreate[];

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
 * 更新DictHeader DTO
 * 继承 TaktDictHeaderCreateDto，添加 DictHeaderId 字段
 * 对应前端 DictHeaderUpdate
 * @description 对应后端 TaktDictHeaderUpdateDto
 */
export interface DictHeaderUpdate extends DictHeaderCreate {
  /**
   * DictHeaderID（标识要更新的实体）
   */
  dictHeaderId: string;

}

/**
 * DictHeader 状态更新 DTO
 * 对应前端 DictHeaderStatus
 * @description 对应后端 TaktDictHeaderStatusDto
 */
export interface DictHeaderStatus {
  /**
   * DictHeaderID
   */
  dictHeaderId: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  dictStatus: number;

}

/**
 * DictHeader 内置更新 DTO
 * 对应前端 DictHeaderBuiltIn
 * @description 对应后端 TaktDictHeaderBuiltInDto
 */
export interface DictHeaderBuiltIn {
  /**
   * DictHeaderID
   */
  dictHeaderId: string;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否）
   */
  isBuiltIn: number;

}

/**
 * DictHeader 排序更新 DTO
 * 对应前端 DictHeaderSort
 * @description 对应后端 TaktDictHeaderSortDto
 */
export interface DictHeaderSort {
  /**
   * DictHeaderID
   */
  dictHeaderId: string;

  /**
   * 排序号
   */
  sortOrder: number;

}

/**
 * DictHeader 导入模板行 DTO
 * 对应前端 DictHeaderTemplate
 * @description 对应后端 TaktDictHeaderTemplateDto
 */
export interface DictHeaderTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，Length=140；如 accounting_controlling_cost_center_type）
   */
  dictHeaderCode?: string;

  /**
   * 字典类型名称（如：订单状态、用户类型）
   */
  dictHeaderName?: string;

  /**
   * 数据源（字典 sys_data_source；0=系统表 1=SQL查询）
   */
  dataSource?: number;

  /**
   * SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder
   */
  dictScript?: string;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是）
   */
  isBuiltIn?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  dictStatus?: number;

  /**
   * 字典数据列表（一对多关联）（子表，级联保存）
   */
  lines?: DictLineCreate[];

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
 * DictHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 DictHeaderImport
 * @description 对应后端 TaktDictHeaderImportDto
 */
export interface DictHeaderImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，Length=140；如 accounting_controlling_cost_center_type）
   */
  dictHeaderCode?: string;

  /**
   * 字典类型名称（如：订单状态、用户类型）
   */
  dictHeaderName?: string;

  /**
   * 数据源（字典 sys_data_source；0=系统表 1=SQL查询）
   */
  dataSource?: number;

  /**
   * SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder
   */
  dictScript?: string;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是）
   */
  isBuiltIn?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  dictStatus?: number;

  /**
   * 字典数据列表（一对多关联）（子表，级联保存）
   */
  lines?: DictLineCreate[];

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
 * DictHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 DictHeaderExport
 * @description 对应后端 TaktDictHeaderExportDto
 */
export interface DictHeaderExport {
  /**
   * DictHeaderID
   */
  dictHeaderId: string;

  /**
   * 字典类型编码（租户内唯一；命名 {领域}_{业务}_{项}，Length=140；如 accounting_controlling_cost_center_type）
   */
  dictHeaderCode: string;

  /**
   * 字典类型名称（如：订单状态、用户类型）
   */
  dictHeaderName: string;

  /**
   * 数据源（字典 sys_data_source；0=系统表 1=SQL查询）
   */
  dataSource: number;

  /**
   * SQL脚本（仅当DataSource=SqlScript时使用） SQL必须返回DictValue和DictLabel列，可选返回ListClass、CssClass、SortOrder
   */
  dictScript?: string;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是）
   */
  isBuiltIn: number;

  /**
   * 排序号
   */
  sortOrder: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  dictStatus: number;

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

