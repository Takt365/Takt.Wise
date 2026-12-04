// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/help-desk
// 文件名称：helpTicketReply.types.ts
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
 * 工单回复实体（用户与客服会话）
 * 对应前端 TaktHelpTicketReplyDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 HelpTicketReply
 * @description 对应后端 TaktHelpTicketReplyDto
 */
export interface HelpTicketReply extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 工单 ID
   */
  helpTicketHeaderId?: string;

  /**
   * 作者类型（0=客服，1=用户，2=系统）
   */
  authorType?: number;

  /**
   * 作者用户 ID
   */
  authorId?: string;

  /**
   * 作者姓名
   */
  authorName?: string;

  /**
   * 回复内容
   */
  ticketReplyContent?: string;

  /**
   * 附件列表 JSON
   */
  attachments?: string;

  /**
   * 是否内部备注（仅客服可见）
   */
  isInternal?: number;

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
 * HelpTicketReply 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 TicketReplyExport
 * @description 对应后端 TaktTicketReplyExportDto
 */
export interface TicketReplyExport {
  /**
   * HelpTicketReplyID
   */
  helpTicketReplyId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工单 ID
   */
  helpTicketHeaderId: string;

  /**
   * 作者类型（0=客服，1=用户，2=系统）
   */
  authorType: number;

  /**
   * 作者用户 ID
   */
  authorId: string;

  /**
   * 作者姓名
   */
  authorName?: string;

  /**
   * 回复内容
   */
  ticketReplyContent: string;

  /**
   * 附件列表 JSON
   */
  attachments?: string;

  /**
   * 是否内部备注（仅客服可见）
   */
  isInternal: number;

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
 * HelpTicketReplyQuery
 * @description 对应后端 TaktHelpTicketReplyQueryDto
 */
export interface HelpTicketReplyQuery extends TaktPagedQuery {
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
   * /// 工单 ID（选项 TaktTickets/options；DictValue=Id） ///
   */
  helpTicketHeaderId?: string;

  /**
   * /// 作者类型（字典 routine_help_desk_ticket_reply_author_type；0=客服 1=用户 2=系统） ///
   */
  authorType?: number;

  /**
   * /// 作者 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  authorId?: string;

  /**
   * /// 作者姓名 ///
   */
  authorName?: string;

  /**
   * /// 回复内容 ///
   */
  ticketReplyContent?: string;

  /**
   * /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器） ///
   */
  attachments?: string;

  /**
   * /// 是否内部备注（字典 sys_yes_no；1=是 0=否，仅客服可见） ///
   */
  isInternal?: number;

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

  /**
   * /// 是否包含内部备注（默认 false 仅返回用户可见回复） ///
   */
  includeInternal: boolean;
}

/**
 * HelpTicketReplyCreate
 * @description 对应后端 TaktHelpTicketReplyCreateDto
 */
export interface HelpTicketReplyCreate {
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
   * /// 工单 ID（选项 TaktTickets/options；DictValue=Id） ///
   */
  helpTicketHeaderId: string;

  /**
   * /// 作者类型（字典 routine_help_desk_ticket_reply_author_type；0=客服 1=用户 2=系统） ///
   */
  authorType: number;

  /**
   * /// 作者 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  authorId: string;

  /**
   * /// 作者姓名 ///
   */
  authorName?: string;

  /**
   * /// 回复内容 ///
   */
  ticketReplyContent: string;

  /**
   * /// 附件 （JSON列表形式，由TaktFile 统一上传到服务器） ///
   */
  attachments?: string;

  /**
   * /// 是否内部备注（字典 sys_yes_no；1=是 0=否，仅客服可见） ///
   */
  isInternal: number;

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
 * HelpTicketReplyUpdate
 * @description 对应后端 TaktHelpTicketReplyUpdateDto
 */
export interface HelpTicketReplyUpdate extends HelpTicketReplyCreate {
  /**
   * /// HelpTicketReplyID（标识要更新的实体） ///
   */
  helpTicketReplyId: string;
}
