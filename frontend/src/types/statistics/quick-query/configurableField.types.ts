// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/statistics/quick-query
// 文件名称：configurableField.types.ts
// 创建时间：2026-06-09
// 创建人：Takt365(Auto Generated)
// 功能描述：statistics/quick-query 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 定制报表输出字段定义
 * 对应前端 TaktConfigurableFieldDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ConfigurableField
 * @description 对应后端 TaktConfigurableFieldDto
 */
export interface ConfigurableField extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 关联定制报表主表 ID（主子表关系）
   */
  configurableId?: string;

  /**
   * 数据源别名
   */
  sourceAlias?: string;

  /**
   * 列名
   */
  columnName?: string;

  /**
   * 显示名称（表头/Excel 列标题）
   */
  displayName?: string;

  /**
   * 输出别名（SELECT AS，为空时使用 display_name）
   */
  outputAlias?: string;

  /**
   * 聚合函数（无分组时为 None）
   */
  aggregateFunc?: number;

  /**
   * 是否输出（0=隐藏 1=显示）
   */
  isVisible?: number;

  /**
   * 排序号（SELECT 列顺序）
   */
  sortOrder?: number;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * ConfigurableField 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ConfigurableFieldExport
 * @description 对应后端 TaktConfigurableFieldExportDto
 */
export interface ConfigurableFieldExport {
  /**
   * ConfigurableFieldID
   */
  configurableFieldId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 关联定制报表主表 ID（主子表关系）
   */
  configurableId: string;

  /**
   * 数据源别名
   */
  sourceAlias: string;

  /**
   * 列名
   */
  columnName: string;

  /**
   * 显示名称（表头/Excel 列标题）
   */
  displayName: string;

  /**
   * 输出别名（SELECT AS，为空时使用 display_name）
   */
  outputAlias?: string;

  /**
   * 聚合函数（无分组时为 None）
   */
  aggregateFunc: number;

  /**
   * 是否输出（0=隐藏 1=显示）
   */
  isVisible: number;

  /**
   * 排序号（SELECT 列顺序）
   */
  sortOrder: number;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建时间
   */
  createdAt: string;

}

/**
 * ConfigurableFieldQuery
 * @description 对应后端 TaktConfigurableFieldQueryDto
 */
export interface ConfigurableFieldQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode） ///
   */
  companyCode?: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode?: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode） ///
   */
  plantCode?: string;

  /**
   * /// 关联定制报表主表 ID（主子表关系） ///
   */
  configurableId?: string;

  /**
   * /// 数据源别名 ///
   */
  sourceAlias?: string;

  /**
   * /// 列名 ///
   */
  columnName?: string;

  /**
   * /// 显示名称（表头/Excel 列标题） ///
   */
  displayName?: string;

  /**
   * /// 输出别名（SELECT AS，为空时使用 display_name） ///
   */
  outputAlias?: string;

  /**
   * /// 聚合函数（无分组时为 None） ///
   */
  aggregateFunc?: number;

  /**
   * /// 是否输出（0=隐藏 1=显示） ///
   */
  isVisible?: number;

  /**
   * /// 排序号（回填）（SELECT 列顺序） ///
   */
  sortOrder?: number;

  /**
   * /// 创建时间（范围查询-开始） ///
   */
  createdAtStart?: string;

  /**
   * /// 创建时间（范围查询-结束） ///
   */
  createdAtEnd?: string;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注（模糊查询） ///
   */
  remark?: string;
}

/**
 * ConfigurableFieldCreate
 * @description 对应后端 TaktConfigurableFieldCreateDto
 */
export interface ConfigurableFieldCreate {
  /**
   * /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code） ///
   */
  tenantCode: string;

  /**
   * /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode） ///
   */
  companyCode: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入） ///
   */
  plantCode: string;

  /**
   * /// 关联定制报表主表 ID（主子表关系） ///
   */
  configurableId: string;

  /**
   * /// 数据源别名 ///
   */
  sourceAlias: string;

  /**
   * /// 列名 ///
   */
  columnName: string;

  /**
   * /// 显示名称（表头/Excel 列标题） ///
   */
  displayName: string;

  /**
   * /// 输出别名（SELECT AS，为空时使用 display_name） ///
   */
  outputAlias?: string;

  /**
   * /// 聚合函数（无分组时为 None） ///
   */
  aggregateFunc: number;

  /**
   * /// 是否输出（0=隐藏 1=显示） ///
   */
  isVisible: number;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注 ///
   */
  remark?: string;
}

/**
 * ConfigurableFieldUpdate
 * @description 对应后端 TaktConfigurableFieldUpdateDto
 */
export interface ConfigurableFieldUpdate extends ConfigurableFieldCreate {
  /**
   * /// ConfigurableFieldID（标识要更新的实体） ///
   */
  configurableFieldId: string;
}
