// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/cost
// 文件名称：incidentItem.types.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/cost 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 品质事故明细 - 废弃零件明细行
 * 对应前端 TaktQualityIncidentLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 QualityIncidentLine
 * @description 对应后端 TaktQualityIncidentLineDto
 */
export interface QualityIncidentLine extends CompanyDtoBase {
  /**
   * QualityIncidentLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  qualityIncidentLineId: string;

  /**
   * 品质事故主表 ID（关联 TaktQualityIncidentHeader.Id，选项 TaktQualityIncidentHeaders/options）
   */
  qualityIncidentHeaderId: string;

  /**
   * 品质事故主表 名称（填充字段）
   */
  qualityIncidentHeaderName?: string;

  /**
   * 品质事故编码（冗余字段，便于查询）
   */
  qualityIncidentCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options，DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述
   */
  materialDescription: string;

  /**
   * 废弃费用(元)
   */
  scrapCost: number;

  /**
   * 废弃数量
   */
  scrapSize: number;

  /**
   * 零件单价(元)
   */
  partPrice: number;

  /**
   * 废弃处理费用(元)
   */
  scrapReasonCost: number;

  /**
   * 运费(元)
   */
  freightCharges: number;

  /**
   * 其他费用(元)
   */
  otherExpenses: number;

  /**
   * 处理作业时间(分钟)
   */
  reasonWorkTimeMinutes: number;

  /**
   * 关税(元)
   */
  tax: number;

  /**
   * 处理发生其他费用(元)
   */
  reasonOtherExpenses: number;

  /**
   * 废弃备注
   */
  scrapNote?: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 品质事故主表(导航属性) （主表：TaktQualityIncidentHeader）
   */
  incident?: QualityIncidentHeader;

}


/**
 * QualityIncidentLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 QualityIncidentLineQuery
 * @description 对应后端 TaktQualityIncidentLineQueryDto
 */
export interface QualityIncidentLineQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司代码
   */
  companyCode?: string;

  /**
   * 品质事故主表 ID（关联 TaktQualityIncidentHeader.Id，选项 TaktQualityIncidentHeaders/options）
   */
  qualityIncidentHeaderId?: string;

  /**
   * 品质事故编码（冗余字段，便于查询）
   */
  qualityIncidentCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options，DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述
   */
  materialDescription?: string;

  /**
   * 废弃费用(元)
   */
  scrapCost?: number;

  /**
   * 废弃数量
   */
  scrapSize?: number;

  /**
   * 零件单价(元)
   */
  partPrice?: number;

  /**
   * 废弃处理费用(元)
   */
  scrapReasonCost?: number;

  /**
   * 运费(元)
   */
  freightCharges?: number;

  /**
   * 其他费用(元)
   */
  otherExpenses?: number;

  /**
   * 处理作业时间(分钟)
   */
  reasonWorkTimeMinutes?: number;

  /**
   * 关税(元)
   */
  tax?: number;

  /**
   * 处理发生其他费用(元)
   */
  reasonOtherExpenses?: number;

  /**
   * 废弃备注
   */
  scrapNote?: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * 创建QualityIncidentLine DTO
 * 对应前端 QualityIncidentLineCreate
 * @description 对应后端 TaktQualityIncidentLineCreateDto
 */
export interface QualityIncidentLineCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 品质事故主表 ID（关联 TaktQualityIncidentHeader.Id，选项 TaktQualityIncidentHeaders/options）
   */
  qualityIncidentHeaderId: string;

  /**
   * 品质事故编码（冗余字段，便于查询）
   */
  qualityIncidentCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options，DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述
   */
  materialDescription: string;

  /**
   * 废弃费用(元)
   */
  scrapCost: number;

  /**
   * 废弃数量
   */
  scrapSize: number;

  /**
   * 零件单价(元)
   */
  partPrice: number;

  /**
   * 废弃处理费用(元)
   */
  scrapReasonCost: number;

  /**
   * 运费(元)
   */
  freightCharges: number;

  /**
   * 其他费用(元)
   */
  otherExpenses: number;

  /**
   * 处理作业时间(分钟)
   */
  reasonWorkTimeMinutes: number;

  /**
   * 关税(元)
   */
  tax: number;

  /**
   * 处理发生其他费用(元)
   */
  reasonOtherExpenses: number;

  /**
   * 废弃备注
   */
  scrapNote?: string;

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

}


/**
 * 更新QualityIncidentLine DTO
 * 继承 TaktQualityIncidentLineCreateDto，添加 QualityIncidentLineId 字段
 * 对应前端 QualityIncidentLineUpdate
 * @description 对应后端 TaktQualityIncidentLineUpdateDto
 */
export interface QualityIncidentLineUpdate extends QualityIncidentLineCreate {
  /**
   * QualityIncidentLineID（标识要更新的实体）
   */
  qualityIncidentLineId: string;

}


/**
 * QualityIncidentLine 作废/撤销作废 DTO
 * 对应前端 QualityIncidentLineObsolete
 * @description 对应后端 TaktQualityIncidentLineObsoleteDto
 */
export interface QualityIncidentLineObsolete {
  /**
   * QualityIncidentLineID
   */
  qualityIncidentLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * QualityIncidentLine 导入模板行 DTO
 * 对应前端 QualityIncidentLineTemplate
 * @description 对应后端 TaktQualityIncidentLineTemplateDto
 */
export interface QualityIncidentLineTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 品质事故主表 ID（关联 TaktQualityIncidentHeader.Id，选项 TaktQualityIncidentHeaders/options）
   */
  qualityIncidentHeaderId?: string;

  /**
   * 品质事故编码（冗余字段，便于查询）
   */
  qualityIncidentCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options，DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述
   */
  materialDescription?: string;

  /**
   * 废弃费用(元)
   */
  scrapCost?: number;

  /**
   * 废弃数量
   */
  scrapSize?: number;

  /**
   * 零件单价(元)
   */
  partPrice?: number;

  /**
   * 废弃处理费用(元)
   */
  scrapReasonCost?: number;

  /**
   * 运费(元)
   */
  freightCharges?: number;

  /**
   * 其他费用(元)
   */
  otherExpenses?: number;

  /**
   * 处理作业时间(分钟)
   */
  reasonWorkTimeMinutes?: number;

  /**
   * 关税(元)
   */
  tax?: number;

  /**
   * 处理发生其他费用(元)
   */
  reasonOtherExpenses?: number;

  /**
   * 废弃备注
   */
  scrapNote?: string;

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
 * QualityIncidentLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 QualityIncidentLineImport
 * @description 对应后端 TaktQualityIncidentLineImportDto
 */
export interface QualityIncidentLineImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 品质事故主表 ID（关联 TaktQualityIncidentHeader.Id，选项 TaktQualityIncidentHeaders/options）
   */
  qualityIncidentHeaderId?: string;

  /**
   * 品质事故编码（冗余字段，便于查询）
   */
  qualityIncidentCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options，DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述
   */
  materialDescription?: string;

  /**
   * 废弃费用(元)
   */
  scrapCost?: number;

  /**
   * 废弃数量
   */
  scrapSize?: number;

  /**
   * 零件单价(元)
   */
  partPrice?: number;

  /**
   * 废弃处理费用(元)
   */
  scrapReasonCost?: number;

  /**
   * 运费(元)
   */
  freightCharges?: number;

  /**
   * 其他费用(元)
   */
  otherExpenses?: number;

  /**
   * 处理作业时间(分钟)
   */
  reasonWorkTimeMinutes?: number;

  /**
   * 关税(元)
   */
  tax?: number;

  /**
   * 处理发生其他费用(元)
   */
  reasonOtherExpenses?: number;

  /**
   * 废弃备注
   */
  scrapNote?: string;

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
 * QualityIncidentLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 QualityIncidentLineExport
 * @description 对应后端 TaktQualityIncidentLineExportDto
 */
export interface QualityIncidentLineExport {
  /**
   * QualityIncidentLineID
   */
  qualityIncidentLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 品质事故主表 ID（关联 TaktQualityIncidentHeader.Id，选项 TaktQualityIncidentHeaders/options）
   */
  qualityIncidentHeaderId: string;

  /**
   * 品质事故编码（冗余字段，便于查询）
   */
  qualityIncidentCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options，DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述
   */
  materialDescription: string;

  /**
   * 废弃费用(元)
   */
  scrapCost: number;

  /**
   * 废弃数量
   */
  scrapSize: number;

  /**
   * 零件单价(元)
   */
  partPrice: number;

  /**
   * 废弃处理费用(元)
   */
  scrapReasonCost: number;

  /**
   * 运费(元)
   */
  freightCharges: number;

  /**
   * 其他费用(元)
   */
  otherExpenses: number;

  /**
   * 处理作业时间(分钟)
   */
  reasonWorkTimeMinutes: number;

  /**
   * 关税(元)
   */
  tax: number;

  /**
   * 处理发生其他费用(元)
   */
  reasonOtherExpenses: number;

  /**
   * 废弃备注
   */
  scrapNote?: string;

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

