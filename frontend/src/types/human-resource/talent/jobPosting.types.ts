// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/human-resource/talent
// 文件名称：jobPosting.types.ts
// 创建时间：2026-06-09
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/talent 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 职位发布（业务发布单，非审批单；状态见 posting_status）
 * 对应前端 TaktJobPostingDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 JobPosting
 * @description 对应后端 TaktJobPostingDto
 */
export interface JobPosting extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 招聘计划ID
   */
  staffingRequisitionId?: string;

  /**
   * 发布编码（租户+公司内唯一）
   */
  postingCode?: string;

  /**
   * 职位标题
   */
  jobPostingTitle?: string;

  /**
   * 发布状态（0=草稿，1=招聘中，2=已暂停，3=已关闭）
   */
  postingStatus?: number;

  /**
   * 发布渠道（0=官网，1=招聘网站，2=内推，3=校园，9=其他）
   */
  publishChannel?: number;

  /**
   * 发布说明
   */
  reason?: string;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * JobPosting 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 JobPostingExport
 * @description 对应后端 TaktJobPostingExportDto
 */
export interface JobPostingExport {
  /**
   * JobPostingID
   */
  jobPostingId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 招聘计划ID
   */
  staffingRequisitionId: string;

  /**
   * 发布编码（租户+公司内唯一）
   */
  postingCode: string;

  /**
   * 职位标题
   */
  jobPostingTitle: string;

  /**
   * 发布状态（0=草稿，1=招聘中，2=已暂停，3=已关闭）
   */
  postingStatus: number;

  /**
   * 职位发布日期
   */
  publishDate: string;

  /**
   * 招聘开放日期
   */
  openDate: string;

  /**
   * 招聘关闭日期
   */
  closeDate?: string;

  /**
   * 发布渠道（0=官网，1=招聘网站，2=内推，3=校园，9=其他）
   */
  publishChannel: number;

  /**
   * 发布说明
   */
  reason?: string;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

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
 * JobPostingQuery
 * @description 对应后端 TaktJobPostingQueryDto
 */
export interface JobPostingQuery extends TaktPagedQuery {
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
   * /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id） ///
   */
  staffingRequisitionId?: string;

  /**
   * /// 发布编码（租户+公司内唯一） ///
   */
  postingCode?: string;

  /**
   * /// 职位标题 ///
   */
  jobPostingTitle?: string;

  /**
   * /// 职位发布日期（范围查询-开始） ///
   */
  publishDateStart?: string;

  /**
   * /// 职位发布日期（范围查询-结束） ///
   */
  publishDateEnd?: string;

  /**
   * /// 招聘开放日期（范围查询-开始） ///
   */
  openDateStart?: string;

  /**
   * /// 招聘开放日期（范围查询-结束） ///
   */
  openDateEnd?: string;

  /**
   * /// 招聘关闭日期（范围查询-开始） ///
   */
  closeDateStart?: string;

  /**
   * /// 招聘关闭日期（范围查询-结束） ///
   */
  closeDateEnd?: string;

  /**
   * /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他） ///
   */
  publishChannel?: number;

  /**
   * /// 发布说明 ///
   */
  reason?: string;

  /**
   * /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭） ///
   */
  postingStatus?: number;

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
 * JobPostingCreate
 * @description 对应后端 TaktJobPostingCreateDto
 */
export interface JobPostingCreate {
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
   * /// 用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id） ///
   */
  staffingRequisitionId: string;

  /**
   * /// 发布编码（租户+公司内唯一） ///
   */
  postingCode: string;

  /**
   * /// 职位标题 ///
   */
  jobPostingTitle: string;

  /**
   * /// 职位发布日期 ///
   */
  publishDate: string;

  /**
   * /// 招聘开放日期 ///
   */
  openDate: string;

  /**
   * /// 招聘关闭日期 ///
   */
  closeDate?: string;

  /**
   * /// 发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他） ///
   */
  publishChannel: number;

  /**
   * /// 发布说明 ///
   */
  reason?: string;

  /**
   * /// 发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭） ///
   */
  postingStatus: number;

  /**
   * /// 正式录用（子表，级联保存） ///
   */
  talentHirings?: TalentHiringCreate[];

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
 * JobPostingUpdate
 * @description 对应后端 TaktJobPostingUpdateDto
 */
export interface JobPostingUpdate extends JobPostingCreate {
  /**
   * /// JobPostingID（标识要更新的实体） ///
   */
  jobPostingId: string;

  /**
   * /// 正式录用（子表，级联保存） ///
   */
  talentHirings?: TalentHiringUpdate[];
}
