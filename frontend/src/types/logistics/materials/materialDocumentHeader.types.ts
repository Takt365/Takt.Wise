// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/materials
// 文件名称：materialDocumentHeader.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/materials 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { MaterialDocumentLineUpdate } from '@/types/logistics/materials/materialDocumentLine.types';

/**
 * Takt物料凭证主表实体（公司级）
 * 对应前端 TaktMaterialDocumentHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MaterialDocumentHeader
 * @description 对应后端 TaktMaterialDocumentHeaderDto
 */
export interface MaterialDocumentHeader extends CompanyDtoBase {
  /**
   * MaterialDocumentHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  materialDocumentHeaderId: string;

  /**
   * 物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）
   */
  materialDocumentCode: string;

  /**
   * 物料凭证的年份
   */
  materialDocumentYear: string;

  /**
   * 交易/事件类型（字典 logistics_material_document_transaction_event_type）
   */
  transactionEventType?: string;

  /**
   * 凭证类型（字典 logistics_material_document_type）
   */
  documentType?: string;

  /**
   * 凭证类型重新评估
   */
  revaluationType?: string;

  /**
   * 凭证日期
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 参照（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本（最长 25，故 Length=25）
   */
  headerText?: string;

  /**
   * 提货单（最长 16，故 Length=16）
   */
  billOfLadingCode?: string;

  /**
   * 交货单
   */
  deliveryCode?: string;

  /**
   * 事务代码
   */
  transactionCode?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 物料凭证行项目列表（主子表关系） （子表：TaktMaterialDocumentLine）
   */
  lines?: MaterialDocumentLine[];

}

/**
 * MaterialDocumentHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MaterialDocumentHeaderQuery
 * @description 对应后端 TaktMaterialDocumentHeaderQueryDto
 */
export interface MaterialDocumentHeaderQuery extends TaktPagedQuery {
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
   * 物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）
   */
  materialDocumentCode?: string;

  /**
   * 物料凭证的年份
   */
  materialDocumentYear?: string;

  /**
   * 交易/事件类型（字典 logistics_material_document_transaction_event_type）
   */
  transactionEventType?: string;

  /**
   * 凭证类型（字典 logistics_material_document_type）
   */
  documentType?: string;

  /**
   * 凭证类型重新评估
   */
  revaluationType?: string;

  /**
   * 凭证日期（范围查询-开始）
   */
  documentDateStart?: string;

  /**
   * 凭证日期（范围查询-结束）
   */
  documentDateEnd?: string;

  /**
   * 过帐日期（范围查询-开始）
   */
  postingDateStart?: string;

  /**
   * 过帐日期（范围查询-结束）
   */
  postingDateEnd?: string;

  /**
   * 参照（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本（最长 25，故 Length=25）
   */
  headerText?: string;

  /**
   * 提货单（最长 16，故 Length=16）
   */
  billOfLadingCode?: string;

  /**
   * 交货单
   */
  deliveryCode?: string;

  /**
   * 事务代码
   */
  transactionCode?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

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
 * 创建MaterialDocumentHeader DTO
 * 对应前端 MaterialDocumentHeaderCreate
 * @description 对应后端 TaktMaterialDocumentHeaderCreateDto
 */
export interface MaterialDocumentHeaderCreate {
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
   * 物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）
   */
  materialDocumentCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 物料凭证的年份
   */
  materialDocumentYear: string;

  /**
   * 交易/事件类型（字典 logistics_material_document_transaction_event_type）
   */
  transactionEventType?: string;

  /**
   * 凭证类型（字典 logistics_material_document_type）
   */
  documentType?: string;

  /**
   * 凭证类型重新评估
   */
  revaluationType?: string;

  /**
   * 凭证日期
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 参照（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本（最长 25，故 Length=25）
   */
  headerText?: string;

  /**
   * 提货单（最长 16，故 Length=16）
   */
  billOfLadingCode?: string;

  /**
   * 交货单
   */
  deliveryCode?: string;

  /**
   * 事务代码
   */
  transactionCode?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 物料凭证行项目列表（主子表关系）（子表，级联保存）
   */
  lines?: MaterialDocumentLineCreate[];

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
 * 更新MaterialDocumentHeader DTO
 * 继承 TaktMaterialDocumentHeaderCreateDto，添加 MaterialDocumentHeaderId 字段
 * 对应前端 MaterialDocumentHeaderUpdate
 * @description 对应后端 TaktMaterialDocumentHeaderUpdateDto
 */
export interface MaterialDocumentHeaderUpdate extends MaterialDocumentHeaderCreate {
  /**
   * MaterialDocumentHeaderID（标识要更新的实体）
   */
  materialDocumentHeaderId: string;

  /**
   * 物料凭证行项目列表（主子表关系）（子表，级联保存）
   */
  lines?: MaterialDocumentLineUpdate[];

}

/**
 * MaterialDocumentHeader 导入模板行 DTO
 * 对应前端 MaterialDocumentHeaderTemplate
 * @description 对应后端 TaktMaterialDocumentHeaderTemplateDto
 */
export interface MaterialDocumentHeaderTemplate {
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
   * 物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）
   */
  materialDocumentCode?: string;

  /**
   * 物料凭证的年份
   */
  materialDocumentYear?: string;

  /**
   * 交易/事件类型（字典 logistics_material_document_transaction_event_type）
   */
  transactionEventType?: string;

  /**
   * 凭证类型（字典 logistics_material_document_type）
   */
  documentType?: string;

  /**
   * 凭证类型重新评估
   */
  revaluationType?: string;

  /**
   * 凭证日期
   */
  documentDate?: string;

  /**
   * 过帐日期
   */
  postingDate?: string;

  /**
   * 参照（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本（最长 25，故 Length=25）
   */
  headerText?: string;

  /**
   * 提货单（最长 16，故 Length=16）
   */
  billOfLadingCode?: string;

  /**
   * 交货单
   */
  deliveryCode?: string;

  /**
   * 事务代码
   */
  transactionCode?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 物料凭证行项目列表（主子表关系）（子表，级联保存）
   */
  lines?: MaterialDocumentLineCreate[];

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
 * MaterialDocumentHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MaterialDocumentHeaderImport
 * @description 对应后端 TaktMaterialDocumentHeaderImportDto
 */
export interface MaterialDocumentHeaderImport {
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
   * 物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）
   */
  materialDocumentCode?: string;

  /**
   * 物料凭证的年份
   */
  materialDocumentYear?: string;

  /**
   * 交易/事件类型（字典 logistics_material_document_transaction_event_type）
   */
  transactionEventType?: string;

  /**
   * 凭证类型（字典 logistics_material_document_type）
   */
  documentType?: string;

  /**
   * 凭证类型重新评估
   */
  revaluationType?: string;

  /**
   * 凭证日期
   */
  documentDate?: string;

  /**
   * 过帐日期
   */
  postingDate?: string;

  /**
   * 参照（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本（最长 25，故 Length=25）
   */
  headerText?: string;

  /**
   * 提货单（最长 16，故 Length=16）
   */
  billOfLadingCode?: string;

  /**
   * 交货单
   */
  deliveryCode?: string;

  /**
   * 事务代码
   */
  transactionCode?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

  /**
   * 物料凭证行项目列表（主子表关系）（子表，级联保存）
   */
  lines?: MaterialDocumentLineCreate[];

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
 * MaterialDocumentHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MaterialDocumentHeaderExport
 * @description 对应后端 TaktMaterialDocumentHeaderExportDto
 */
export interface MaterialDocumentHeaderExport {
  /**
   * MaterialDocumentHeaderID
   */
  materialDocumentHeaderId: string;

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
   * 物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）
   */
  materialDocumentCode: string;

  /**
   * 物料凭证的年份
   */
  materialDocumentYear: string;

  /**
   * 交易/事件类型（字典 logistics_material_document_transaction_event_type）
   */
  transactionEventType?: string;

  /**
   * 凭证类型（字典 logistics_material_document_type）
   */
  documentType?: string;

  /**
   * 凭证类型重新评估
   */
  revaluationType?: string;

  /**
   * 凭证日期
   */
  documentDate: string;

  /**
   * 过帐日期
   */
  postingDate: string;

  /**
   * 参照（最长 16，故 Length=16）
   */
  referenceCode?: string;

  /**
   * 凭证抬头文本（最长 25，故 Length=25）
   */
  headerText?: string;

  /**
   * 提货单（最长 16，故 Length=16）
   */
  billOfLadingCode?: string;

  /**
   * 交货单
   */
  deliveryCode?: string;

  /**
   * 事务代码
   */
  transactionCode?: string;

  /**
   * 过账人（当前登录用户对应的 EmployeeCode）
   */
  postedBy?: string;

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

