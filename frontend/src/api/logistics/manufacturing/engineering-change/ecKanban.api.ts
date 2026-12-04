// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/api/logistics/manufacturing/engineering-change
// 文件名称：ecKanban.api.ts
// 创建时间：2026-06-22
// 创建人：Takt365(Cursor AI)
// 功能描述：设变看板 API
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import request from '@/api/request';
import type { TaktPagedResult } from '@/types/common.types';
import type {
  EcKanban,
  EcKanbanBoardStat,
  EcKanbanQuery,
} from '@/types/logistics/manufacturing/engineering-change/ecKanban.types';

const TAKTECKANBANS_API_BASE = 'TaktEcKanbans';

/**
 * 获取设变看板列表（分页；须传 panelKey，total=该页签展示行数）
 * @param queryDto 查询条件（pageIndex/pageSize/panelKey）
 * @returns {Promise<TaktPagedResult<EcKanban>>} 分页结果（每条 DTO 仅含当前页一行）
 */
export function getEcKanbanList(queryDto: EcKanbanQuery) {
  // BuildRowsAsync 拉多部门明细，单页亦可能超过默认 30s
  return request.get<TaktPagedResult<EcKanban>>(`/${TAKTECKANBANS_API_BASE}/list`, {
    params: queryDto,
    timeout: 120_000,
  });
}

/**
 * 获取设变看板统计（看板页签）
 * @param queryDto 查询条件
 * @returns {Promise<EcKanbanBoardStat>} 统计结果
 */
export function getEcKanbanBoardStat(queryDto: EcKanbanQuery) {
  return request.get<EcKanbanBoardStat>(`/${TAKTECKANBANS_API_BASE}/board-stat`, { params: queryDto });
}

/**
 * 获取设变看板详情
 */
export function getEcKanbanByEcId(ecTeId: string) {
  return request.get<EcKanban>(`/${TAKTECKANBANS_API_BASE}/${ecTeId}`);
}


/**
 * 导出设变看板
 */
export function exportEcKanbanData(queryDto?: EcKanbanQuery) {
  return request.get(`/${TAKTECKANBANS_API_BASE}/export`, { params: queryDto, responseType: 'blob' });
}
