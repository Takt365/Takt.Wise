// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/routine/help-desk
// 文件名称：ticketWorkflow.api.ts
// 创建时间：2026-06-10
// 创建人：Takt365(Cursor AI)
// 功能描述：服务台工单 ITSM 工作流 / 门户 API（手工维护；generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request';
import type { TaktPagedResult } from '@/types/common.types';
import type { HelpTicketHeader } from '@/types/routine/help-desk/ticketHeader.types';

/**
 * API 路径前缀（对应后端 TaktHelpTicketWorkflowsController）
 */
const WORKFLOW_API_BASE = 'TaktHelpTicketWorkflows';

/**
 * 当前用户提交的工单列表（分页）
 * @param queryDto 查询参数
 * @returns 分页结果
 */
export function getMyTicketList(queryDto: any): Promise<TaktPagedResult<HelpTicketHeader>> {
  return request<TaktPagedResult<HelpTicketHeader>>({
    url: `${WORKFLOW_API_BASE}/my-tickets`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 当前用户提交的工单详情
 * @param id 工单 ID
 * @returns 工单 DTO
 */
export function getMyTicketById(id: string): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/my-tickets/${id}`,
    method: 'get',
  });
}

/**
 * 当前用户工单回复列表（分页，不含内部备注）
 * @param id 工单 ID
 * @param queryDto 分页查询
 * @returns 分页结果
 */
export function getMyTicketReplyList(id: string, queryDto: any): Promise<TaktPagedResult<any>> {
  return request<TaktPagedResult<any>>({
    url: `${WORKFLOW_API_BASE}/my-tickets/${id}/replies`,
    method: 'get',
    params: queryDto,
  });
}

/**
 * 门户用户回复自己的工单
 * @param id 工单 ID
 * @param dto 回复内容
 * @returns 回复结果
 */
export function replyMyTicket(id: string, dto: { content: string }): Promise<any> {
  return request<any>({
    url: `${WORKFLOW_API_BASE}/my-tickets/${id}/reply`,
    method: 'post',
    data: dto,
  });
}

/**
 * 门户提交新工单
 * @param dto 提交 DTO
 * @returns 工单 DTO
 */
export function submitTicket(dto: any): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/submit`,
    method: 'post',
    data: dto,
  });
}

/**
 * 客服领取/指派工单
 * @param dto 指派 DTO
 * @returns 工单 DTO
 */
export function assignTicket(dto: { helpTicketHeaderId: string; startImmediately?: boolean }): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/assign`,
    method: 'post',
    data: dto,
  });
}

/**
 * 开始处理工单
 * @param dto 动作 DTO
 * @returns 工单 DTO
 */
export function startTicketProgress(dto: { helpTicketHeaderId: string }): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/start`,
    method: 'post',
    data: dto,
  });
}

/**
 * 等待用户回复
 * @param dto 动作 DTO
 * @returns 工单 DTO
 */
export function waitForRequester(dto: { helpTicketHeaderId: string }): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/wait`,
    method: 'post',
    data: dto,
  });
}

/**
 * 标记工单已解决
 * @param dto 动作 DTO
 * @returns 工单 DTO
 */
export function resolveTicket(dto: { helpTicketHeaderId: string }): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/resolve`,
    method: 'post',
    data: dto,
  });
}

/**
 * 用户确认关闭工单
 * @param dto 动作 DTO
 * @returns 工单 DTO
 */
export function confirmCloseTicket(dto: { helpTicketHeaderId: string }): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/confirm-close`,
    method: 'post',
    data: dto,
  });
}

/**
 * 重新打开工单
 * @param dto 动作 DTO
 * @returns 工单 DTO
 */
export function reopenTicket(dto: { helpTicketHeaderId: string }): Promise<HelpTicketHeader> {
  return request<HelpTicketHeader>({
    url: `${WORKFLOW_API_BASE}/reopen`,
    method: 'post',
    data: dto,
  });
}

/**
 * 客服添加工单回复（会话）
 * @param dto 回复 DTO
 * @returns 回复结果
 */
export function replyTicket(dto: {
  helpTicketHeaderId: string
  content: string
  isInternal?: number
}): Promise<any> {
  return request<any>({
    url: `${WORKFLOW_API_BASE}/reply`,
    method: 'post',
    data: dto,
  });
}

/**
 * 工单回复列表（分页，客服端）
 * @param queryDto 查询（含 helpTicketHeaderId）
 * @returns 分页结果
 */
export function getTicketReplyList(queryDto: any): Promise<TaktPagedResult<any>> {
  return request<TaktPagedResult<any>>({
    url: `${WORKFLOW_API_BASE}/replies`,
    method: 'get',
    params: queryDto,
  });
}
