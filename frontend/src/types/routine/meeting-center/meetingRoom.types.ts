// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/meeting-center
// 文件名称：meetingRoom.types.ts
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
 * 会议室实体 维护线下会议室编码、位置、容量与设施，供会议排期预约
 * 对应前端 TaktMeetingRoomDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MeetingRoom
 * @description 对应后端 TaktMeetingRoomDto
 */
export interface MeetingRoom extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 会议室编码（租户+公司内唯一）
   */
  roomCode?: string;

  /**
   * 会议室名称
   */
  roomName?: string;

  /**
   * 楼栋/建筑
   */
  building?: string;

  /**
   * 楼层
   */
  floor?: string;

  /**
   * 详细位置说明
   */
  locationDetail?: string;

  /**
   * 容纳人数（0 表示不限）
   */
  capacity?: number;

  /**
   * 设施说明（投影、视频会议设备等）
   */
  facilities?: string;

  /**
   * 会议室状态
   */
  roomStatus?: number;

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
 * MeetingRoom 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MeetingRoomExport
 * @description 对应后端 TaktMeetingRoomExportDto
 */
export interface MeetingRoomExport {
  /**
   * MeetingRoomID
   */
  meetingRoomId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 会议室编码（租户+公司内唯一）
   */
  roomCode: string;

  /**
   * 会议室名称
   */
  roomName: string;

  /**
   * 楼栋/建筑
   */
  building?: string;

  /**
   * 楼层
   */
  floor?: string;

  /**
   * 详细位置说明
   */
  locationDetail?: string;

  /**
   * 容纳人数（0 表示不限）
   */
  capacity: number;

  /**
   * 设施说明（投影、视频会议设备等）
   */
  facilities?: string;

  /**
   * 会议室状态
   */
  roomStatus: number;

  /**
   * 排序号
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
 * MeetingRoomQuery
 * @description 对应后端 TaktMeetingRoomQueryDto
 */
export interface MeetingRoomQuery extends TaktPagedQuery {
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
   * /// 会议室编码（租户+公司内唯一） ///
   */
  roomCode?: string;

  /**
   * /// 会议室名称 ///
   */
  roomName?: string;

  /**
   * /// 楼栋/建筑 ///
   */
  building?: string;

  /**
   * /// 楼层 ///
   */
  floor?: string;

  /**
   * /// 详细位置说明 ///
   */
  locationDetail?: string;

  /**
   * /// 容纳人数（0 表示不限） ///
   */
  capacity?: number;

  /**
   * /// 设施说明（投影、视频会议设备等） ///
   */
  facilities?: string;

  /**
   * /// 排序号（回填） ///
   */
  sortOrder?: number;

  /**
   * /// 会议室状态（字典 routine_meeting_center_room_status；0=可用 1=使用中 2=维护中 3=停用） ///
   */
  roomStatus?: number;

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
 * MeetingRoomCreate
 * @description 对应后端 TaktMeetingRoomCreateDto
 */
export interface MeetingRoomCreate {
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
   * /// 会议室编码（租户+公司内唯一） ///
   */
  roomCode: string;

  /**
   * /// 会议室名称 ///
   */
  roomName: string;

  /**
   * /// 楼栋/建筑 ///
   */
  building?: string;

  /**
   * /// 楼层 ///
   */
  floor?: string;

  /**
   * /// 详细位置说明 ///
   */
  locationDetail?: string;

  /**
   * /// 容纳人数（0 表示不限） ///
   */
  capacity: number;

  /**
   * /// 设施说明（投影、视频会议设备等） ///
   */
  facilities?: string;

  /**
   * /// 会议室状态（字典 routine_meeting_center_room_status；0=可用 1=使用中 2=维护中 3=停用） ///
   */
  roomStatus: number;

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
 * MeetingRoomUpdate
 * @description 对应后端 TaktMeetingRoomUpdateDto
 */
export interface MeetingRoomUpdate extends MeetingRoomCreate {
  /**
   * /// MeetingRoomID（标识要更新的实体） ///
   */
  meetingRoomId: string;
}
