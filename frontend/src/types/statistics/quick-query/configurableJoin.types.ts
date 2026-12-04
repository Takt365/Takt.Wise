// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/statistics/quick-query
// 文件名称：configurableJoin.types.ts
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
 * 定制报表多表关联定义
 * 对应前端 TaktConfigurableJoinDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ConfigurableJoin
 * @description 对应后端 TaktConfigurableJoinDto
 */
export interface ConfigurableJoin extends CompanyDtoBase {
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
   * 关联类型（内/左/右/全连接）
   */
  joinType?: number;

  /**
   * 左表数据源别名
   */
  leftSourceAlias?: string;

  /**
   * 左表关联列名
   */
  leftColumnName?: string;

  /**
   * 右表数据源别名
   */
  rightSourceAlias?: string;

  /**
   * 右表关联列名
   */
  rightColumnName?: string;

  /**
   * 排序号（JOIN 应用顺序）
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
 * ConfigurableJoin 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ConfigurableJoinExport
 * @description 对应后端 TaktConfigurableJoinExportDto
 */
export interface ConfigurableJoinExport {
  /**
   * ConfigurableJoinID
   */
  configurableJoinId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 关联定制报表主表 ID（主子表关系）
   */
  configurableId: string;

  /**
   * 关联类型（内/左/右/全连接）
   */
  joinType: number;

  /**
   * 左表数据源别名
   */
  leftSourceAlias: string;

  /**
   * 左表关联列名
   */
  leftColumnName: string;

  /**
   * 右表数据源别名
   */
  rightSourceAlias: string;

  /**
   * 右表关联列名
   */
  rightColumnName: string;

  /**
   * 排序号（JOIN 应用顺序）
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
 * ConfigurableJoinQuery
 * @description 对应后端 TaktConfigurableJoinQueryDto
 */
export interface ConfigurableJoinQuery extends TaktPagedQuery {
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
   * /// 关联类型（内/左/右/全连接） ///
   */
  joinType?: number;

  /**
   * /// 左表数据源别名 ///
   */
  leftSourceAlias?: string;

  /**
   * /// 左表关联列名 ///
   */
  leftColumnName?: string;

  /**
   * /// 右表数据源别名 ///
   */
  rightSourceAlias?: string;

  /**
   * /// 右表关联列名 ///
   */
  rightColumnName?: string;

  /**
   * /// 排序号（回填）（JOIN 应用顺序） ///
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
 * ConfigurableJoinCreate
 * @description 对应后端 TaktConfigurableJoinCreateDto
 */
export interface ConfigurableJoinCreate {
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
   * /// 关联类型（内/左/右/全连接） ///
   */
  joinType: number;

  /**
   * /// 左表数据源别名 ///
   */
  leftSourceAlias: string;

  /**
   * /// 左表关联列名 ///
   */
  leftColumnName: string;

  /**
   * /// 右表数据源别名 ///
   */
  rightSourceAlias: string;

  /**
   * /// 右表关联列名 ///
   */
  rightColumnName: string;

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
 * ConfigurableJoinUpdate
 * @description 对应后端 TaktConfigurableJoinUpdateDto
 */
export interface ConfigurableJoinUpdate extends ConfigurableJoinCreate {
  /**
   * /// ConfigurableJoinID（标识要更新的实体） ///
   */
  configurableJoinId: string;
}
