// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/meeting-center
// 文件名称：meeting.types.ts
// 创建时间：2026-06-24
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/meeting-center 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 会议中心主实体 支持内部/外部/视频/混合会议排期、议程及参与人管理
 * 对应前端 TaktMeetingHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 MeetingHeader
 * @description 对应后端 TaktMeetingHeaderDto
 */
export interface MeetingHeader extends ApprovalDtoBase {
  /**
   * MeetingID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  meetingHeaderId: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 会议编码（租户+公司内唯一）
   */
  meetingCode?: string;

  /**
   * 会议标题
   */
  meetingTitle?: string;

  /**
   * 会议类型
   */
  meetingType?: number;

  /**
   * 会议状态
   */
  meetingStatus?: number;

  /**
   * 开始时间
   */
  startTime?: string;

  /**
   * 结束时间
   */
  endTime?: string;

  /**
   * 会议地点（线下会议室名称或地址）
   */
  location?: string;

  /**
   * 会议链接（线上会议 URL）
   */
  meetingLink?: string;

  /**
   * 会议议程（会前）
   */
  meetingAgenda?: string;

  /**
   * 标签（逗号分隔或 JSON 数组存储）
   */
  meetingTags?: string;

  /**
   * 组织人 ID
   */
  organizerId?: string;

  /**
   * 组织人姓名
   */
  organizerName?: string;

  /**
   * 主办部门 ID
   */
  deptId?: string;

  /**
   * 主办部门名称
   */
  deptName?: string;

  /**
   * 最大参会人数（0 表示不限）
   */
  maxAttendees?: number;

  /**
   * 提前提醒分钟数（0 表示不提醒）
   */
  reminderMinutes?: number;

  /**
   * 会议室 ID
   */
  meetingRoomId?: string;

  /**
   * 会议室名称（冗余快照）
   */
  meetingRoomName?: string;

  /**
   * 参与人列表（主子表关系）（子表，级联保存）
   */
  attendees?: Array<Record<string, unknown>>;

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
 * MeetingHeader 查询 DTO
 * @description 对应后端 TaktMeetingHeaderQueryDto
 */
export interface MeetingQuery extends TaktPagedQuery {
  meetingCode?: string;
  meetingTitle?: string;
  meetingType?: number;
  meetingStatus?: number;
  organizerId?: string;
  meetingRoomId?: string;
  startTimeStart?: string;
  startTimeEnd?: string;
  endTimeStart?: string;
  endTimeEnd?: string;
  keyword?: string;
}

/**
 * MeetingHeader 创建 DTO
 * @description 对应后端 TaktMeetingHeaderCreateDto
 */
export interface MeetingCreate {
  tenantCode?: string;
  companyCode?: string;
  cultureCode?: string;
  plantCode?: string;
  meetingCode: string;
  numberingRuleCode?: string;
  meetingTitle: string;
  meetingType?: number;
  startTime: string;
  endTime: string;
  location?: string;
  meetingLink?: string;
  meetingAgenda?: string;
  meetingTags?: string;
  organizerId: string;
  organizerName: string;
  deptId?: string;
  deptName?: string;
  maxAttendees?: number;
  reminderMinutes?: number;
  meetingRoomId?: string;
  meetingRoomName?: string;
  meetingStatus?: number;
  attendees?: Array<Record<string, unknown>>;
  extField?: string;
  remark?: string;
}

/**
 * MeetingHeader 更新 DTO
 * @description 对应后端 TaktMeetingHeaderUpdateDto
 */
export interface MeetingUpdate extends MeetingCreate {
  meetingHeaderId: string;
}

/**
 * MeetingHeader 状态更新 DTO
 * @description 对应后端 TaktMeetingStatusDto
 */
export interface MeetingStatus {
  meetingHeaderId: string;
  meetingStatus: number;
}

/**
 * MeetingHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MeetingExport
 * @description 对应后端 TaktMeetingHeaderExportDto
 */
export interface MeetingExport {
  /**
   * MeetingID
   */
  meetingHeaderId: string;

  /**
   * 会议编码（租户+公司内唯一）
   */
  meetingCode: string;

  /**
   * 会议标题
   */
  meetingTitle: string;

  /**
   * 会议类型
   */
  meetingType: number;

  /**
   * 会议状态
   */
  meetingStatus: number;

  /**
   * 开始时间
   */
  startTime: string;

  /**
   * 结束时间
   */
  endTime: string;

  /**
   * 会议地点（线下会议室名称或地址）
   */
  location?: string;

  /**
   * 会议链接（线上会议 URL）
   */
  meetingLink?: string;

  /**
   * 会议议程（会前）
   */
  meetingAgenda?: string;

  /**
   * 标签（逗号分隔或 JSON 数组存储）
   */
  meetingTags?: string;

  /**
   * 组织人 ID
   */
  organizerId: string;

  /**
   * 组织人姓名
   */
  organizerName: string;

  /**
   * 主办部门 ID
   */
  deptId?: string;

  /**
   * 主办部门名称
   */
  deptName?: string;

  /**
   * 最大参会人数（0 表示不限）
   */
  maxAttendees: number;

  /**
   * 提前提醒分钟数（0 表示不提醒）
   */
  reminderMinutes: number;

  /**
   * 会议室 ID
   */
  meetingRoomId?: string;

  /**
   * 会议室名称（冗余快照）
   */
  meetingRoomName?: string;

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

