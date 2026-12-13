// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/help-desk
// 文件名称：mailTicket.types.ts
// 创建时间：2026-12-10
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
 * 服务台邮件密码实体
 * 对应前端 TaktMailTicketDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MailTicket
 * @description 对应后端 TaktMailTicketDto
 */
export interface MailTicket extends CompanyDtoBase {
  /**
   * MailTicketID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mailTicketId: string;

  /**
   * 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
   */
  emailAddr: string;

  /**
   * 密码过期天数（0=永不过期；默认 180 天）
   */
  emailExpireDays: number;

  /**
   * 密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入；密码到期日=本时间+ExpireDays）
   */
  emailEffectiveAt?: string;

}


/**
 * MailTicket 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MailTicketQuery
 * @description 对应后端 TaktMailTicketQueryDto
 */
export interface MailTicketQuery extends TaktPagedQuery {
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
   * 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
   */
  emailAddr?: string;

  /**
   * 密码过期天数（0=永不过期；默认 180 天）
   */
  emailExpireDays?: number;

  /**
   * 密码生效时间（范围查询-开始）
   */
  emailEffectiveAtStart?: string;

  /**
   * 密码生效时间（范围查询-结束）
   */
  emailEffectiveAtEnd?: string;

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
 * 创建MailTicket DTO
 * 对应前端 MailTicketCreate
 * @description 对应后端 TaktMailTicketCreateDto
 */
export interface MailTicketCreate {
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
   * 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
   */
  emailAddr: string;

  /**
   * 邮箱密码明文（可手工输入或由生成接口按密码规则生成；服务层校验复杂度后哈希入库，响应不返回。新增必填）
   */
  emailPassword: string;

  /**
   * 密码过期天数（0=永不过期；默认 180 天）
   */
  emailExpireDays: number;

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
 * 更新MailTicket DTO
 * 继承 TaktMailTicketCreateDto，添加 MailTicketId 字段；更新时 emailPassword 留空表示不修改密码
 * 对应前端 MailTicketUpdate
 * @description 对应后端 TaktMailTicketUpdateDto
 */
export interface MailTicketUpdate extends Omit<MailTicketCreate, 'emailPassword'> {
  /**
   * 邮箱密码明文（留空表示不修改密码）
   */
  emailPassword?: string;

  /**
   * MailTicketID（标识要更新的实体）
   */
  mailTicketId: string;

}


/**
 * MailTicket 导入模板行 DTO
 * 对应前端 MailTicketTemplate
 * @description 对应后端 TaktMailTicketTemplateDto
 */
export interface MailTicketTemplate {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
   */
  emailAddr?: string;

  /**
   * 邮箱密码明文（导入时按密码策略校验复杂度，服务层哈希入库）
   */
  emailPassword?: string;

  /**
   * 密码过期天数（0=永不过期；默认 180 天）
   */
  emailExpireDays?: number;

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
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建人ID(非空;无当前用户时仓储填 900001)
   */
  createdBy?: string;

  /**
   * 创建时间(非空)
   */
  createdAt?: string;

}


/**
 * MailTicket 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MailTicketImport
 * @description 对应后端 TaktMailTicketImportDto
 */
export interface MailTicketImport {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
   */
  emailAddr?: string;

  /**
   * 邮箱密码明文（导入时按密码策略校验复杂度，服务层哈希入库）
   */
  emailPassword?: string;

  /**
   * 密码过期天数（0=永不过期；默认 180 天）
   */
  emailExpireDays?: number;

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
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建人ID(非空;无当前用户时仓储填 900001)
   */
  createdBy?: string;

  /**
   * 创建时间(非空)
   */
  createdAt?: string;

}


/**
 * MailTicket 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MailTicketExport
 * @description 对应后端 TaktMailTicketExportDto
 */
export interface MailTicketExport {
  /**
   * MailTicketID
   */
  mailTicketId: string;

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
   * 邮箱地址（Length=100：邮箱地址常见长度，与员工档案 Email 一致）
   */
  emailAddr: string;

  /**
   * 密码过期天数（0=永不过期；默认 180 天）
   */
  emailExpireDays: number;

  /**
   * 密码生效时间（新密码开始使用的时间；每次设置或修改密码时写入；密码到期日=本时间+ExpireDays）
   */
  emailEffectiveAt?: string;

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
