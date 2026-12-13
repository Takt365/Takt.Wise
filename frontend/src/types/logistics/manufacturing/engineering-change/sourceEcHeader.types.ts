// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/engineering-change
// 文件名称：sourceEcHeader.types.ts
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/engineering-change 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { SourceEcLineUpdate } from '@/types/logistics/manufacturing/engineering-change/sourceEcLine.types';

/**
 * 设变来源明细列表
 * 对应前端 TaktSourceEcHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SourceEcHeader
 * @description 对应后端 TaktSourceEcHeaderDto
 */
export interface SourceEcHeader extends CompanyDtoBase {
  /**
   * SourceEcHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  sourceEcHeaderId: string;

  /**
   * 设变号码
   */
  sourceEcCode: string;

  /**
   * 机种
   */
  sourceModel: string;

  /**
   * 标题
   */
  sourceTitle: string;

  /**
   * 状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）
   */
  sourceStatus: string;

  /**
   * 发行日期
   */
  sourceIssueDate: string;

  /**
   * TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）
   */
  sourceTcjOwner?: string;

  /**
   * TCJ依赖
   */
  sourceTcjDependency?: string;

  /**
   * 设变会议
   */
  sourceEcMeeting?: string;

  /**
   * PP番号
   */
  sourcePpCode?: string;

  /**
   * 技联书
   */
  sourceTechnicalNoticeCode?: string;

  /**
   * 实施
   */
  sourceImplementation?: string;

  /**
   * 主变更理由
   */
  sourceMainChangeReason?: string;

  /**
   * 次变更理由
   */
  sourceSecondaryChangeReason?: string;

  /**
   * 安规
   */
  sourceSafetyRegulation?: string;

  /**
   * 进行状况
   */
  sourceProgressStatus?: string;

  /**
   * 机番管理
   */
  sourceSerialNumberControl?: string;

  /**
   * 客户承认
   */
  sourceCustomerApproval?: string;

  /**
   * 服务手册订正
   */
  sourceServiceManualRevision?: string;

  /**
   * 用户手册订正
   */
  sourceUserManualRevision?: string;

  /**
   * 宣传手册订正
   */
  sourcePromotionManualRevision?: string;

  /**
   * 标准书订正
   */
  sourceStandardDocumentRevision?: string;

  /**
   * 情报发行
   */
  sourceInformationRelease?: string;

  /**
   * 成本变动
   */
  sourceCostChange?: string;

  /**
   * 单位成本
   */
  sourceUnitCost: number;

  /**
   * 模具装备改修费
   */
  sourceToolingModificationCost: number;

  /**
   * 相关图纸
   */
  sourceRelatedDrawing?: string;

  /**
   * 设变内容
   */
  sourceEcContent: string;

  /**
   * 设变来源明细列表 （子表：TaktSourceEcLine）
   */
  sourceEcDetails?: SourceEcLine[];

}

/**
 * SourceEcHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SourceEcHeaderQuery
 * @description 对应后端 TaktSourceEcHeaderQueryDto
 */
export interface SourceEcHeaderQuery extends TaktPagedQuery {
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
   * 设变号码
   */
  sourceEcCode?: string;

  /**
   * 机种
   */
  sourceModel?: string;

  /**
   * 标题
   */
  sourceTitle?: string;

  /**
   * 状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）
   */
  sourceStatus?: string;

  /**
   * 发行日期（范围查询-开始）
   */
  sourceIssueDateStart?: string;

  /**
   * 发行日期（范围查询-结束）
   */
  sourceIssueDateEnd?: string;

  /**
   * TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）
   */
  sourceTcjOwner?: string;

  /**
   * TCJ依赖
   */
  sourceTcjDependency?: string;

  /**
   * 设变会议
   */
  sourceEcMeeting?: string;

  /**
   * PP番号
   */
  sourcePpCode?: string;

  /**
   * 技联书
   */
  sourceTechnicalNoticeCode?: string;

  /**
   * 实施
   */
  sourceImplementation?: string;

  /**
   * 主变更理由
   */
  sourceMainChangeReason?: string;

  /**
   * 次变更理由
   */
  sourceSecondaryChangeReason?: string;

  /**
   * 安规
   */
  sourceSafetyRegulation?: string;

  /**
   * 进行状况
   */
  sourceProgressStatus?: string;

  /**
   * 机番管理
   */
  sourceSerialNumberControl?: string;

  /**
   * 客户承认
   */
  sourceCustomerApproval?: string;

  /**
   * 服务手册订正
   */
  sourceServiceManualRevision?: string;

  /**
   * 用户手册订正
   */
  sourceUserManualRevision?: string;

  /**
   * 宣传手册订正
   */
  sourcePromotionManualRevision?: string;

  /**
   * 标准书订正
   */
  sourceStandardDocumentRevision?: string;

  /**
   * 情报发行
   */
  sourceInformationRelease?: string;

  /**
   * 成本变动
   */
  sourceCostChange?: string;

  /**
   * 单位成本
   */
  sourceUnitCost?: number;

  /**
   * 模具装备改修费
   */
  sourceToolingModificationCost?: number;

  /**
   * 相关图纸
   */
  sourceRelatedDrawing?: string;

  /**
   * 设变内容
   */
  sourceEcContent?: string;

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
 * 创建SourceEcHeader DTO
 * 对应前端 SourceEcHeaderCreate
 * @description 对应后端 TaktSourceEcHeaderCreateDto
 */
export interface SourceEcHeaderCreate {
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
   * 设变号码
   */
  sourceEcCode: string;

  /**
   * 机种
   */
  sourceModel: string;

  /**
   * 标题
   */
  sourceTitle: string;

  /**
   * 状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）
   */
  sourceStatus: string;

  /**
   * 发行日期
   */
  sourceIssueDate: string;

  /**
   * TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）
   */
  sourceTcjOwner?: string;

  /**
   * TCJ依赖
   */
  sourceTcjDependency?: string;

  /**
   * 设变会议
   */
  sourceEcMeeting?: string;

  /**
   * PP番号
   */
  sourcePpCode?: string;

  /**
   * 技联书
   */
  sourceTechnicalNoticeCode?: string;

  /**
   * 实施
   */
  sourceImplementation?: string;

  /**
   * 主变更理由
   */
  sourceMainChangeReason?: string;

  /**
   * 次变更理由
   */
  sourceSecondaryChangeReason?: string;

  /**
   * 安规
   */
  sourceSafetyRegulation?: string;

  /**
   * 进行状况
   */
  sourceProgressStatus?: string;

  /**
   * 机番管理
   */
  sourceSerialNumberControl?: string;

  /**
   * 客户承认
   */
  sourceCustomerApproval?: string;

  /**
   * 服务手册订正
   */
  sourceServiceManualRevision?: string;

  /**
   * 用户手册订正
   */
  sourceUserManualRevision?: string;

  /**
   * 宣传手册订正
   */
  sourcePromotionManualRevision?: string;

  /**
   * 标准书订正
   */
  sourceStandardDocumentRevision?: string;

  /**
   * 情报发行
   */
  sourceInformationRelease?: string;

  /**
   * 成本变动
   */
  sourceCostChange?: string;

  /**
   * 单位成本
   */
  sourceUnitCost: number;

  /**
   * 模具装备改修费
   */
  sourceToolingModificationCost: number;

  /**
   * 相关图纸
   */
  sourceRelatedDrawing?: string;

  /**
   * 设变内容
   */
  sourceEcContent: string;

  /**
   * 设变来源明细列表（子表，级联保存）
   */
  sourceEcDetails?: SourceEcLineCreate[];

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
 * 更新SourceEcHeader DTO
 * 继承 TaktSourceEcHeaderCreateDto，添加 SourceEcHeaderId 字段
 * 对应前端 SourceEcHeaderUpdate
 * @description 对应后端 TaktSourceEcHeaderUpdateDto
 */
export interface SourceEcHeaderUpdate extends SourceEcHeaderCreate {
  /**
   * SourceEcHeaderID（标识要更新的实体）
   */
  sourceEcHeaderId: string;

  /**
   * 设变来源明细列表（子表，级联保存）
   */
  sourceEcDetails?: SourceEcLineUpdate[];

}

/**
 * SourceEcHeader 状态更新 DTO
 * 对应前端 SourceEcHeaderStatus
 * @description 对应后端 TaktSourceEcHeaderStatusDto
 */
export interface SourceEcHeaderStatus {
  /**
   * SourceEcHeaderID
   */
  sourceEcHeaderId: string;

  /**
   * 状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）
   */
  sourceStatus: string;

}

/**
 * SourceEcHeader 导入模板行 DTO
 * 对应前端 SourceEcHeaderTemplate
 * @description 对应后端 TaktSourceEcHeaderTemplateDto
 */
export interface SourceEcHeaderTemplate {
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
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 设变号码
   */
  sourceEcCode?: string;

  /**
   * 机种
   */
  sourceModel?: string;

  /**
   * 标题
   */
  sourceTitle?: string;

  /**
   * 状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）
   */
  sourceStatus?: string;

  /**
   * 发行日期
   */
  sourceIssueDate?: string;

  /**
   * TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）
   */
  sourceTcjOwner?: string;

  /**
   * TCJ依赖
   */
  sourceTcjDependency?: string;

  /**
   * 设变会议
   */
  sourceEcMeeting?: string;

  /**
   * PP番号
   */
  sourcePpCode?: string;

  /**
   * 技联书
   */
  sourceTechnicalNoticeCode?: string;

  /**
   * 实施
   */
  sourceImplementation?: string;

  /**
   * 主变更理由
   */
  sourceMainChangeReason?: string;

  /**
   * 次变更理由
   */
  sourceSecondaryChangeReason?: string;

  /**
   * 安规
   */
  sourceSafetyRegulation?: string;

  /**
   * 进行状况
   */
  sourceProgressStatus?: string;

  /**
   * 机番管理
   */
  sourceSerialNumberControl?: string;

  /**
   * 客户承认
   */
  sourceCustomerApproval?: string;

  /**
   * 服务手册订正
   */
  sourceServiceManualRevision?: string;

  /**
   * 用户手册订正
   */
  sourceUserManualRevision?: string;

  /**
   * 宣传手册订正
   */
  sourcePromotionManualRevision?: string;

  /**
   * 标准书订正
   */
  sourceStandardDocumentRevision?: string;

  /**
   * 情报发行
   */
  sourceInformationRelease?: string;

  /**
   * 成本变动
   */
  sourceCostChange?: string;

  /**
   * 单位成本
   */
  sourceUnitCost?: number;

  /**
   * 模具装备改修费
   */
  sourceToolingModificationCost?: number;

  /**
   * 相关图纸
   */
  sourceRelatedDrawing?: string;

  /**
   * 设变内容
   */
  sourceEcContent?: string;

  /**
   * 设变来源明细列表（子表，级联保存）
   */
  sourceEcDetails?: SourceEcLineCreate[];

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
 * SourceEcHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SourceEcHeaderImport
 * @description 对应后端 TaktSourceEcHeaderImportDto
 */
export interface SourceEcHeaderImport {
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
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 设变号码
   */
  sourceEcCode?: string;

  /**
   * 机种
   */
  sourceModel?: string;

  /**
   * 标题
   */
  sourceTitle?: string;

  /**
   * 状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）
   */
  sourceStatus?: string;

  /**
   * 发行日期
   */
  sourceIssueDate?: string;

  /**
   * TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）
   */
  sourceTcjOwner?: string;

  /**
   * TCJ依赖
   */
  sourceTcjDependency?: string;

  /**
   * 设变会议
   */
  sourceEcMeeting?: string;

  /**
   * PP番号
   */
  sourcePpCode?: string;

  /**
   * 技联书
   */
  sourceTechnicalNoticeCode?: string;

  /**
   * 实施
   */
  sourceImplementation?: string;

  /**
   * 主变更理由
   */
  sourceMainChangeReason?: string;

  /**
   * 次变更理由
   */
  sourceSecondaryChangeReason?: string;

  /**
   * 安规
   */
  sourceSafetyRegulation?: string;

  /**
   * 进行状况
   */
  sourceProgressStatus?: string;

  /**
   * 机番管理
   */
  sourceSerialNumberControl?: string;

  /**
   * 客户承认
   */
  sourceCustomerApproval?: string;

  /**
   * 服务手册订正
   */
  sourceServiceManualRevision?: string;

  /**
   * 用户手册订正
   */
  sourceUserManualRevision?: string;

  /**
   * 宣传手册订正
   */
  sourcePromotionManualRevision?: string;

  /**
   * 标准书订正
   */
  sourceStandardDocumentRevision?: string;

  /**
   * 情报发行
   */
  sourceInformationRelease?: string;

  /**
   * 成本变动
   */
  sourceCostChange?: string;

  /**
   * 单位成本
   */
  sourceUnitCost?: number;

  /**
   * 模具装备改修费
   */
  sourceToolingModificationCost?: number;

  /**
   * 相关图纸
   */
  sourceRelatedDrawing?: string;

  /**
   * 设变内容
   */
  sourceEcContent?: string;

  /**
   * 设变来源明细列表（子表，级联保存）
   */
  sourceEcDetails?: SourceEcLineCreate[];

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
 * SourceEcHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SourceEcHeaderExport
 * @description 对应后端 TaktSourceEcHeaderExportDto
 */
export interface SourceEcHeaderExport {
  /**
   * SourceEcHeaderID
   */
  sourceEcHeaderId: string;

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
   * 设变号码
   */
  sourceEcCode: string;

  /**
   * 机种
   */
  sourceModel: string;

  /**
   * 标题
   */
  sourceTitle: string;

  /**
   * 状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）
   */
  sourceStatus: string;

  /**
   * 发行日期
   */
  sourceIssueDate: string;

  /**
   * TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）
   */
  sourceTcjOwner?: string;

  /**
   * TCJ依赖
   */
  sourceTcjDependency?: string;

  /**
   * 设变会议
   */
  sourceEcMeeting?: string;

  /**
   * PP番号
   */
  sourcePpCode?: string;

  /**
   * 技联书
   */
  sourceTechnicalNoticeCode?: string;

  /**
   * 实施
   */
  sourceImplementation?: string;

  /**
   * 主变更理由
   */
  sourceMainChangeReason?: string;

  /**
   * 次变更理由
   */
  sourceSecondaryChangeReason?: string;

  /**
   * 安规
   */
  sourceSafetyRegulation?: string;

  /**
   * 进行状况
   */
  sourceProgressStatus?: string;

  /**
   * 机番管理
   */
  sourceSerialNumberControl?: string;

  /**
   * 客户承认
   */
  sourceCustomerApproval?: string;

  /**
   * 服务手册订正
   */
  sourceServiceManualRevision?: string;

  /**
   * 用户手册订正
   */
  sourceUserManualRevision?: string;

  /**
   * 宣传手册订正
   */
  sourcePromotionManualRevision?: string;

  /**
   * 标准书订正
   */
  sourceStandardDocumentRevision?: string;

  /**
   * 情报发行
   */
  sourceInformationRelease?: string;

  /**
   * 成本变动
   */
  sourceCostChange?: string;

  /**
   * 单位成本
   */
  sourceUnitCost: number;

  /**
   * 模具装备改修费
   */
  sourceToolingModificationCost: number;

  /**
   * 相关图纸
   */
  sourceRelatedDrawing?: string;

  /**
   * 设变内容
   */
  sourceEcContent: string;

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

