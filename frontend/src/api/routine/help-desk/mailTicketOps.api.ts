// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/routine/help-desk
// 文件名称：mailTicketOps.api.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件工单扩展 API（密码策略/重置/一次性取回；手工维护，generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request';
import type {
  MailTicketCheckResult,
  MailTicketGenerateResult,
  MailTicketPolicy,
  MailTicketResetResult,
  MailTicketRetrieveResult,
} from '@/types/routine/help-desk/mailTicketOps.types';

/**
 * API 路径前缀（对应后端 TaktMailTicketOpsController）
 */
const MAIL_TICKET_OPS_API_BASE = 'TaktMailTicketOps';

/**
 * 获取邮件密码复杂度策略（与后端 PasswordPolicy 一致，供表单实时校验）
 * @returns {Promise<MailTicketPolicy>} 密码策略
 */
export function getMailTicketPolicy(): Promise<MailTicketPolicy> {
  return request<MailTicketPolicy>({
    url: `${MAIL_TICKET_OPS_API_BASE}/password-policy`,
    method: 'get',
  });
}

/**
 * 按密码规则生成一个新密码（不落库；可重复调用刷新）
 * @param {string} id 邮件密码ID（编辑时传入，用于避开当前及历史密码）
 * @param {string} email 邮箱地址（用于避开用户名/用户标识）
 * @returns {Promise<MailTicketGenerateResult>} 明文密码
 */
export function generateMailTicket(id?: string, email?: string): Promise<MailTicketGenerateResult> {
  return request<MailTicketGenerateResult>({
    url: `${MAIL_TICKET_OPS_API_BASE}/generate-password`,
    method: 'get',
    params: { id: id || undefined, email: email || undefined },
  });
}

/**
 * 按密码强度规则逐条检查明文密码（后端统一校验，不落库）
 * @param {string} password 明文密码
 * @param {string} email 邮箱地址（用于禁用用户名/用户标识检查）
 * @returns {Promise<MailTicketCheckResult>} 违反的规则码列表
 */
export function checkMailTicket(password: string, email?: string): Promise<MailTicketCheckResult> {
  return request<MailTicketCheckResult>({
    url: `${MAIL_TICKET_OPS_API_BASE}/check-password`,
    method: 'post',
    data: { password, email },
  });
}

/**
 * 重置全部邮件密码（按密码规则自动更新，发信成功后生效）
 * @param {string} effectiveAt 新密码生效时间（YYYY-MM-DD HH:mm:ss）
 * @returns {Promise<MailTicketResetResult>} 处理结果
 */
export function resetAllMailTicket(effectiveAt: string): Promise<MailTicketResetResult> {
  return request<MailTicketResetResult>({
    url: `${MAIL_TICKET_OPS_API_BASE}/reset-all`,
    method: 'post',
    data: { effectiveAt },
  });
}

/**
 * 凭邮件中的一次性链接获取新密码（匿名；取回后链接立即失效）
 * @param {string} token 链接令牌
 * @param {string} tenantCode 租户编码
 * @param {string} companyCode 公司编码
 * @param {string} email 邮箱地址
 * @returns {Promise<MailTicketRetrieveResult>} 邮箱地址与新密码
 */
export function retrieveMailTicket(
  token: string,
  tenantCode: string,
  companyCode: string,
  email: string
): Promise<MailTicketRetrieveResult> {
  return request<MailTicketRetrieveResult>({
    url: `${MAIL_TICKET_OPS_API_BASE}/retrieve`,
    method: 'post',
    data: { token, tenantCode, companyCode, email },
    skipTokenRefresh: true,
    skipLoginAuthError: true,
  });
}

/**
 * 确认已复制密码（匿名；写入获取历史为成功并完全作废链接）
 * @param {string} token 链接令牌
 * @param {string} tenantCode 租户编码
 * @param {string} companyCode 公司编码
 * @returns {Promise<void>}
 */
export function confirmMailTicketCopied(
  token: string,
  tenantCode: string,
  companyCode: string
): Promise<void> {
  return request({
    url: `${MAIL_TICKET_OPS_API_BASE}/retrieve/copy-confirm`,
    method: 'post',
    data: { token, tenantCode, companyCode },
    skipTokenRefresh: true,
    skipLoginAuthError: true,
  });
}
