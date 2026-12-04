// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/meeting-center
// 文件名称：meetingAttendee.types.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/meeting-center 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 参会人员子实体
 * 对应前端 TaktMeetingAttendeeDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MeetingAttendee
 * @description 对应后端 TaktMeetingAttendeeDto
 */
export interface MeetingAttendee extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 会议 ID
   */
  meetingHeaderId?: string;

  /**
   * 用户 ID
   */
  userId?: string;

  /**
   * 用户姓名
   */
  userName?: string;

  /**
   * 参与角色
   */
  attendeeRole?: number;

  /**
   * 出席状态
   */
  attendanceStatus?: number;

  /**
   * 签到时间
   */
  checkInTime?: string;

  /**
   * 签退时间
   */
  checkOutTime?: string;

  /**
   * 签到方式（0=手动，1=扫码，2=人脸等）
   */
  checkInMethod?: number;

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
 * MeetingAttendee 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MeetingAttendeeExport
 * @description 对应后端 TaktMeetingAttendeeExportDto
 */
export interface MeetingAttendeeExport {
  /**
   * MeetingAttendeeID
   */
  meetingAttendeeId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 会议 ID
   */
  meetingHeaderId: string;

  /**
   * 用户 ID
   */
  userId: string;

  /**
   * 用户姓名
   */
  userName: string;

  /**
   * 参与角色
   */
  attendeeRole: number;

  /**
   * 出席状态
   */
  attendanceStatus: number;

  /**
   * 签到时间
   */
  checkInTime?: string;

  /**
   * 签退时间
   */
  checkOutTime?: string;

  /**
   * 签到方式（0=手动，1=扫码，2=人脸等）
   */
  checkInMethod: number;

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
 * MeetingAttendeeQuery
 * @description 对应后端 TaktMeetingAttendeeQueryDto
 */
export interface MeetingAttendeeQuery extends TaktPagedQuery {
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
   * /// 会议 ID（选项 TaktMeetings/options；DictValue=Id） ///
   */
  meetingHeaderId?: string;

  /**
   * /// 行号（固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 用户 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  userId?: string;

  /**
   * /// 用户姓名（冗余字段，便于查询） ///
   */
  userName?: string;

  /**
   * /// 参与角色（字典 routine_meeting_center_attendee_role；0=参会人 1=主持人 2=记录人 3=嘉宾） ///
   */
  attendeeRole?: number;

  /**
   * /// 签到时间（范围查询-开始） ///
   */
  checkInTimeStart?: string;

  /**
   * /// 签到时间（范围查询-结束） ///
   */
  checkInTimeEnd?: string;

  /**
   * /// 签退时间（范围查询-开始） ///
   */
  checkOutTimeStart?: string;

  /**
   * /// 签退时间（范围查询-结束） ///
   */
  checkOutTimeEnd?: string;

  /**
   * /// 签到方式（字典 routine_meeting_center_check_in_method；0=手动 1=扫码 2=人脸 3=门禁） ///
   */
  checkInMethod?: number;

  /**
   * /// 出席状态（字典 routine_meeting_center_attendance_status；0=待确认 1=已出席 2=缺席 3=迟到 4=请假） ///
   */
  attendanceStatus?: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
   */
  isObsolete?: number;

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
 * MeetingAttendeeCreate
 * @description 对应后端 TaktMeetingAttendeeCreateDto
 */
export interface MeetingAttendeeCreate {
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
   * /// 会议 ID（选项 TaktMeetings/options；DictValue=Id） ///
   */
  meetingHeaderId: string;

  /**
   * /// 行号（固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 用户 ID（选项 TaktUsers/options；DictValue=Id） ///
   */
  userId: string;

  /**
   * /// 用户姓名（冗余字段，便于查询） ///
   */
  userName: string;

  /**
   * /// 参与角色（字典 routine_meeting_center_attendee_role；0=参会人 1=主持人 2=记录人 3=嘉宾） ///
   */
  attendeeRole: number;

  /**
   * /// 签到时间 ///
   */
  checkInTime?: string;

  /**
   * /// 签退时间 ///
   */
  checkOutTime?: string;

  /**
   * /// 签到方式（字典 routine_meeting_center_check_in_method；0=手动 1=扫码 2=人脸 3=门禁） ///
   */
  checkInMethod: number;

  /**
   * /// 出席状态（字典 routine_meeting_center_attendance_status；0=待确认 1=已出席 2=缺席 3=迟到 4=请假） ///
   */
  attendanceStatus: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
   */
  isObsolete: number;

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
 * MeetingAttendeeUpdate
 * @description 对应后端 TaktMeetingAttendeeUpdateDto
 */
export interface MeetingAttendeeUpdate extends MeetingAttendeeCreate {
  /**
   * /// MeetingAttendeeID（标识要更新的实体） ///
   */
  meetingAttendeeId: string;
}
