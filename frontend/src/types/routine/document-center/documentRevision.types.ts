// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/document-center
// 文件名称：documentRevision.types.ts
// 创建时间：2026-11-09
// 创建人：Takt365(Auto Generated)
// 功能描述：routine/document-center 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 文管文档修订历史（TaktDocumentHeader 子表；可选关联 TaktDocumentVersion）
 * 对应前端 TaktDocumentRevisionDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 DocumentRevision
 * @description 对应后端 TaktDocumentRevisionDto
 */
export interface DocumentRevision extends CompanyDtoBase {
  /**
   * DocumentRevisionID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  documentRevisionId: string;

  /**
   * 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
   */
  documentHeaderId: string;

  /**
   * 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
   */
  documentHeaderName?: string;

  /**
   * 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
   */
  documentVersionId?: string;

  /**
   * 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
   */
  documentVersionName?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
   */
  revisionAction: number;

  /**
   * 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
   */
  versionNo: number;

  /**
   * 修订前内容（快照：编辑前 DocumentContent；新建时为空）
   */
  oldContent?: string;

  /**
   * 修订后内容（快照：编辑后 DocumentContent）
   */
  newContent?: string;
/**
   * 修订说明
   */
  revisionNote?: string;

  /**
   * 变更摘要（字段级变更说明或 JSON；Length=2000）
   */
  changeSummary?: string;

  /**
   * 修订人（选项 TaktUsers/options；DictValue=Id）
   */
  revisedBy: string;

  /**
   * 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
   */
  revisedByName?: string;

  /**
   * 修订时间
   */
  revisedAt: string;

  /**
   * 文档（主表） （主表：TaktDocumentHeader）
   */
  documentHeader?: DocumentHeader;

  /**
   * 关联版本 （主表：TaktDocumentVersion）
   */
  documentVersion?: DocumentVersion;

}


/**
 * DocumentRevision 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 DocumentRevisionQuery
 * @description 对应后端 TaktDocumentRevisionQueryDto
 */
export interface DocumentRevisionQuery extends TaktPagedQuery {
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
   * 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
   */
  documentHeaderId?: string;

  /**
   * 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
   */
  documentVersionId?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
   */
  revisionAction?: number;

  /**
   * 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
   */
  versionNo?: number;

  /**
   * 修订前内容（快照：编辑前 DocumentContent；新建时为空）
   */
  oldContent?: string;

  /**
   * 修订后内容（快照：编辑后 DocumentContent）
   */
  newContent?: string;
/**
   * 修订说明
   */
  revisionNote?: string;

  /**
   * 变更摘要（字段级变更说明或 JSON；Length=2000）
   */
  changeSummary?: string;

  /**
   * 修订人（选项 TaktUsers/options；DictValue=Id）
   */
  revisedBy?: string;

  /**
   * 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
   */
  revisedByName?: string;

  /**
   * 修订时间（范围查询-开始）
   */
  revisedAtStart?: string;

  /**
   * 修订时间（范围查询-结束）
   */
  revisedAtEnd?: string;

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
 * 创建DocumentRevision DTO
 * 对应前端 DocumentRevisionCreate
 * @description 对应后端 TaktDocumentRevisionCreateDto
 */
export interface DocumentRevisionCreate {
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
   * 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
   */
  documentHeaderId: string;

  /**
   * 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
   */
  documentVersionId?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
   */
  revisionAction: number;

  /**
   * 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
   */
  versionNo: number;

  /**
   * 修订前内容（快照：编辑前 DocumentContent；新建时为空）
   */
  oldContent?: string;

  /**
   * 修订后内容（快照：编辑后 DocumentContent）
   */
  newContent?: string;
/**
   * 修订说明
   */
  revisionNote?: string;

  /**
   * 变更摘要（字段级变更说明或 JSON；Length=2000）
   */
  changeSummary?: string;

  /**
   * 修订人（选项 TaktUsers/options；DictValue=Id）
   */
  revisedBy: string;

  /**
   * 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
   */
  revisedByName?: string;

  /**
   * 修订时间
   */
  revisedAt: string;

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
 * 更新DocumentRevision DTO
 * 继承 TaktDocumentRevisionCreateDto，添加 DocumentRevisionId 字段
 * 对应前端 DocumentRevisionUpdate
 * @description 对应后端 TaktDocumentRevisionUpdateDto
 */
export interface DocumentRevisionUpdate extends DocumentRevisionCreate {
  /**
   * DocumentRevisionID（标识要更新的实体）
   */
  documentRevisionId: string;

}


/**
 * DocumentRevision 导入模板行 DTO
 * 对应前端 DocumentRevisionTemplate
 * @description 对应后端 TaktDocumentRevisionTemplateDto
 */
export interface DocumentRevisionTemplate {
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
   * 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
   */
  documentHeaderId?: string;

  /**
   * 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
   */
  documentVersionId?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
   */
  revisionAction?: number;

  /**
   * 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
   */
  versionNo?: number;

  /**
   * 修订前内容（快照：编辑前 DocumentContent；新建时为空）
   */
  oldContent?: string;

  /**
   * 修订后内容（快照：编辑后 DocumentContent）
   */
  newContent?: string;
/**
   * 修订说明
   */
  revisionNote?: string;

  /**
   * 变更摘要（字段级变更说明或 JSON；Length=2000）
   */
  changeSummary?: string;

  /**
   * 修订人（选项 TaktUsers/options；DictValue=Id）
   */
  revisedBy?: string;

  /**
   * 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
   */
  revisedByName?: string;

  /**
   * 修订时间
   */
  revisedAt?: string;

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
 * DocumentRevision 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 DocumentRevisionImport
 * @description 对应后端 TaktDocumentRevisionImportDto
 */
export interface DocumentRevisionImport {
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
   * 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
   */
  documentHeaderId?: string;

  /**
   * 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
   */
  documentVersionId?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
   */
  revisionAction?: number;

  /**
   * 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
   */
  versionNo?: number;

  /**
   * 修订前内容（快照：编辑前 DocumentContent；新建时为空）
   */
  oldContent?: string;

  /**
   * 修订后内容（快照：编辑后 DocumentContent）
   */
  newContent?: string;
/**
   * 修订说明
   */
  revisionNote?: string;

  /**
   * 变更摘要（字段级变更说明或 JSON；Length=2000）
   */
  changeSummary?: string;

  /**
   * 修订人（选项 TaktUsers/options；DictValue=Id）
   */
  revisedBy?: string;

  /**
   * 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
   */
  revisedByName?: string;

  /**
   * 修订时间
   */
  revisedAt?: string;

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
 * DocumentRevision 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 DocumentRevisionExport
 * @description 对应后端 TaktDocumentRevisionExportDto
 */
export interface DocumentRevisionExport {
  /**
   * DocumentRevisionID
   */
  documentRevisionId: string;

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
   * 文档（选项 TaktDocumentHeaders/options；DictValue=Id）
   */
  documentHeaderId: string;

  /**
   * 关联版本（选项 TaktDocumentVersions/options；DictValue=Id；元数据修订可空）
   */
  documentVersionId?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 修订动作（字典 routine_document_center_revision_action；0=新建 1=内容修订 2=元数据变更 3=发布 4=撤回 5=作废）
   */
  revisionAction: number;

  /**
   * 修订后版本号（冗余快照；与 DocumentVersion.VersionNo / DocumentHeader.Version 对齐）
   */
  versionNo: number;

  /**
   * 修订前内容（快照：编辑前 DocumentContent；新建时为空）
   */
  oldContent?: string;

  /**
   * 修订后内容（快照：编辑后 DocumentContent）
   */
  newContent?: string;
/**
   * 修订说明
   */
  revisionNote?: string;

  /**
   * 变更摘要（字段级变更说明或 JSON；Length=2000）
   */
  changeSummary?: string;

  /**
   * 修订人（选项 TaktUsers/options；DictValue=Id）
   */
  revisedBy: string;

  /**
   * 修订人姓名（冗余：按 RevisedBy 取 TaktUser.UserName / 显示名联动）
   */
  revisedByName?: string;

  /**
   * 修订时间
   */
  revisedAt: string;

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

