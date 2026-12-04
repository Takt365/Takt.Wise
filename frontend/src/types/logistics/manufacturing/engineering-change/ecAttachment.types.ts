// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/engineering-change
// 文件名称：ecAttachment.types.ts
// 创建时间：2026-07-09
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

/**
 * 设变附件实体（技术阶段一 ②，隶属 TaktEcTe）。文件类别见字典 logistics_manufacturing_ec_attachment_type；与主表、明细保存后由系统生成 TaktEcNotification。
 * 对应前端 TaktEcAttachmentDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 EcAttachment
 * @description 对应后端 TaktEcAttachmentDto
 */
export interface EcAttachment extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 设变主表ID
   */
  ecTeId?: string;

  /**
   * 设变单号（冗余字段,便于查询）
   */
  ecCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC）
   */
  attachmentType?: string;

  /**
   * 文件编码（如联络编码等）
   */
  docCode?: string;

  /**
   * 文件名称（等于文件编码 DocCode + 原扩展名，与源文件名无关）
   */
  fileName?: string;

  /**
   * 访问地址（URL）
   */
  accessUrl?: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * EcAttachment 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 EcAttachmentExport
 * @description 对应后端 TaktEcAttachmentExportDto
 */
export interface EcAttachmentExport {
  /**
   * EcAttachmentID
   */
  ecAttachmentId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 设变主表ID
   */
  ecTeId: string;

  /**
   * 设变单号（冗余字段,便于查询）
   */
  ecCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC）
   */
  attachmentType: string;

  /**
   * 文件编码（如联络编码等）
   */
  docCode: string;

  /**
   * 文件名称（等于文件编码 DocCode + 原扩展名，与源文件名无关）
   */
  fileName: string;

  /**
   * 访问地址（URL）
   */
  accessUrl: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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
 * EcAttachmentQuery
 * @description 对应后端 TaktEcAttachmentQueryDto
 */
export interface EcAttachmentQuery extends TaktPagedQuery {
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
   * /// 设变主表ID ///
   */
  ecTeId?: string;

  /**
   * /// 设变单号（冗余字段,便于查询） ///
   */
  ecCode?: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC） ///
   */
  attachmentType?: string;

  /**
   * /// 文件编码（如联络编码等） ///
   */
  docCode?: string;

  /**
   * /// 文件名称 ///
   */
  fileName?: string;

  /**
   * /// 访问地址（URL） ///
   */
  accessUrl?: string;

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
 * EcAttachmentCreate
 * @description 对应后端 TaktEcAttachmentCreateDto
 */
export interface EcAttachmentCreate {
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
   * /// 设变主表ID ///
   */
  ecTeId: string;

  /**
   * /// 设变单号（冗余字段,便于查询） ///
   */
  ecCode: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC） ///
   */
  attachmentType: string;

  /**
   * /// 文件编码（如联络编码等） ///
   */
  docCode: string;

  /**
   * /// 文件名称（上传后强制等于文件编码 DocCode + 原扩展名，与源文件名无关） ///
   */
  fileName: string;

  /**
   * /// 访问地址（URL） ///
   */
  accessUrl: string;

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
 * EcAttachmentUpdate
 * @description 对应后端 TaktEcAttachmentUpdateDto
 */
export interface EcAttachmentUpdate extends EcAttachmentCreate {
  /**
   * /// EcAttachmentID（标识要更新的实体） ///
   */
  ecAttachmentId: string;
}
