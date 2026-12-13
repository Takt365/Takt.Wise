// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/routine/help-desk
// 文件名称：mailTicket.api.ts
// 创建时间：2026-12-10
// 创建人：Takt365(Auto Generated)
// 功能描述：邮件工单标准 CRUD API（扩展能力见 mailTicketOps.api.ts）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request';
import type {
  TaktPagedResult,
  TaktSelectOption
} from '@/types/common.types';
import type {
  MailTicket,
  MailTicketCreate,
  MailTicketQuery,
  MailTicketUpdate
} from '@/types/routine/help-desk/mailTicket.types';

/**
 * API 路径前缀（相对 request baseURL，对应后端 [controller]）
 * @description TaktMailTickets
 */
const MAIL_TICKET_API_BASE = 'TaktMailTickets';

/**
 * 获取邮件密码列表（分页）
 * @param {MailTicketQuery} queryDto 查询DTO
 * @returns {Promise<TaktPagedResult<MailTicket>>} 分页结果
 */
export function getMailTicketList(queryDto: MailTicketQuery): Promise<TaktPagedResult<MailTicket>> {
  return request<TaktPagedResult<MailTicket>>({
    url: `${MAIL_TICKET_API_BASE}/list`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 根据ID获取邮件密码
 * @param {string} id 邮件密码ID
 * @returns {Promise<MailTicket>} 邮件密码DTO
 */
export function getMailTicketById(id: string): Promise<MailTicket> {
  return request<MailTicket>({
    url: `${MAIL_TICKET_API_BASE}/${id}`,
    method: 'get',
  });
}

/**
 * 获取邮件密码选项列表
 * @param {string} plantCode 工厂代码（可选，用于按工厂过滤）
 * @param {string} keyword 搜索关键字（可选，模糊匹配）
 * @returns {Promise<TaktSelectOption[]>} 下拉选项
 */
export function getMailTicketOptions(plantCode?: string, keyword?: string): Promise<TaktSelectOption[]> {
  return request<TaktSelectOption[]>({
    url: `${MAIL_TICKET_API_BASE}/options`,
    method: 'get',
    params: {
      plantCode,
      keyword
    },
  });
}

/**
 * 创建邮件密码
 * @param {MailTicketCreate} dto 创建DTO
 * @returns {Promise<MailTicket>} 邮件密码DTO
 */
export function createMailTicket(dto: MailTicketCreate): Promise<MailTicket> {
  return request<MailTicket>({
    url: `${MAIL_TICKET_API_BASE}`,
    method: 'post',
    data: dto,
  });
}

/**
 * 更新邮件密码
 * @param {string} id 邮件密码ID
 * @param {MailTicketUpdate} dto 更新DTO
 * @returns {Promise<MailTicket>} 邮件密码DTO
 */
export function updateMailTicket(id: string, dto: MailTicketUpdate): Promise<MailTicket> {
  return request<MailTicket>({
    url: `${MAIL_TICKET_API_BASE}/${id}`,
    method: 'put',
    data: dto,
  });
}

/**
 * 删除邮件密码
 * @param {string} id 邮件密码ID
 * @returns {Promise<void>} 操作结果
 */
export function deleteMailTicketById(id: string): Promise<void> {
  return request({
    url: `${MAIL_TICKET_API_BASE}/${id}`,
    method: 'delete',
  });
}

/**
 * 批量删除邮件密码
 * @param {string[]} ids ID列表
 * @returns {Promise<void>} 操作结果
 */
export function deleteMailTicketBatch(ids: string[]): Promise<void> {
  return request({
    url: `${MAIL_TICKET_API_BASE}/batch`,
    method: 'delete',
    data: ids,
  });
}

/**
 * 获取导入模板
 * @param {string} sheetName sheetName
 * @param {string} templateName templateName
 * @returns {Promise<Blob>} Excel文件
 */
export function getMailTicketTemplate(sheetName?: string, templateName?: string): Promise<Blob> {
  return request<Blob>({
    url: `${MAIL_TICKET_API_BASE}/template`,
    method: 'get',
    params: {
      sheetName,
      templateName
    },
    responseType: 'blob',
  });
}

/**
 * 导入邮件密码
 * @param {globalThis.File} file Excel文件
 * @param {string} sheetName sheetName
 * @returns {Promise<{ success: number; fail: number; errors: string[] }>} 导入结果
 */
export function importMailTicket(file: globalThis.File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  const formData = new FormData();
  formData.append('file', file);

  return request({
    url: `${MAIL_TICKET_API_BASE}/import`,
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
    params: {
      sheetName
    },
  });
}

/**
 * 导出邮件密码
 * @param {MailTicketQuery} query query
 * @param {string} sheetName sheetName
 * @param {string} exportName exportName
 * @returns {Promise<Blob>} Excel文件
 */
export function exportMailTicket(
  query?: MailTicketQuery,
  sheetName?: string,
  exportName?: string
): Promise<Blob> {
  return request<Blob>({
    url: `${MAIL_TICKET_API_BASE}/export`,
    method: 'get',
    params: {
      ...query,
      sheetName,
      exportName
    },
    responseType: 'blob',
  });
}
