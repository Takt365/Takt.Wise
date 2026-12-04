// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/help-desk
// 文件名称：selfService.types.ts
// 创建时间：2026-06-24
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/help-desk 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 服务台自助服务项实体
 * 对应前端 TaktSelfServiceDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SelfService
 * @description 对应后端 TaktSelfServiceDto
 */
export interface SelfService extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 自助服务名称
   */
  serviceName?: string;

  /**
   * 服务类型（0=链接，1=表单，2=知识引导）
   */
  serviceType?: number;

  /**
   * 描述
   */
  selfServiceDescription?: string;

  /**
   * 链接地址或表单编码
   */
  linkOrCode?: string;

  /**
   * 图标或图片 URL
   */
  iconUrl?: string;

  /**
   * 自助服务状态（1=启用，0=禁用）
   */
  selfServiceStatus?: number;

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
 * SelfService 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SelfServiceExport
 * @description 对应后端 TaktSelfServiceExportDto
 */
export interface SelfServiceExport {
  /**
   * SelfServiceID
   */
  selfServiceId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 自助服务名称
   */
  serviceName: string;

  /**
   * 服务类型（0=链接，1=表单，2=知识引导）
   */
  serviceType: number;

  /**
   * 描述
   */
  selfServiceDescription?: string;

  /**
   * 链接地址或表单编码
   */
  linkOrCode?: string;

  /**
   * 图标或图片 URL
   */
  iconUrl?: string;

  /**
   * 自助服务状态（1=启用，0=禁用）
   */
  selfServiceStatus: number;

  /**
   * 排序号（越小越靠前）
   */
  sortOrder: number;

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

/**
 * SelfServiceQuery
 * @description 对应后端 TaktSelfServiceQueryDto
 */
export interface SelfServiceQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司代码 ///
   */
  companyCode?: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode?: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode?: string;

  /**
   * /// 自助服务名称 ///
   */
  serviceName?: string;

  /**
   * /// 服务类型（字典 routine_self_service_type；0=链接 1=表单 2=知识引导） ///
   */
  serviceType?: number;

  /**
   * /// 描述 ///
   */
  selfServiceDescription?: string;

  /**
   * /// 链接地址或表单编码 ///
   */
  linkOrCode?: string;

  /**
   * /// 图标或图片 URL ///
   */
  iconUrl?: string;

  /**
   * /// 附件（JSON 列表形式，由 TaktFile 统一上传到服务器） ///
   */
  attachments?: string;

  /**
   * /// 排序号（回填）（越小越靠前） ///
   */
  sortOrder?: number;

  /**
   * /// 自助服务状态（字典 sys_normal_disable；1=启用 0=禁用） ///
   */
  selfServiceStatus?: number;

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
 * SelfServiceCreate
 * @description 对应后端 TaktSelfServiceCreateDto
 */
export interface SelfServiceCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode: string;

  /**
   * /// 自助服务名称 ///
   */
  serviceName: string;

  /**
   * /// 服务类型（字典 routine_self_service_type；0=链接 1=表单 2=知识引导） ///
   */
  serviceType: number;

  /**
   * /// 描述 ///
   */
  selfServiceDescription?: string;

  /**
   * /// 链接地址或表单编码 ///
   */
  linkOrCode?: string;

  /**
   * /// 图标或图片 URL ///
   */
  iconUrl?: string;

  /**
   * /// 附件（JSON 列表形式，由 TaktFile 统一上传到服务器） ///
   */
  attachments?: string;

  /**
   * /// 自助服务状态（字典 sys_normal_disable；1=启用 0=禁用） ///
   */
  selfServiceStatus: number;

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
 * SelfServiceUpdate
 * @description 对应后端 TaktSelfServiceUpdateDto
 */
export interface SelfServiceUpdate extends SelfServiceCreate {
  /**
   * /// SelfServiceID（标识要更新的实体） ///
   */
  selfServiceId: string;
}
