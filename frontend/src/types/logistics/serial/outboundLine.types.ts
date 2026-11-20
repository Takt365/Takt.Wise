// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/serial
// 文件名称：outboundLine.types.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/serial 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 序列号出库明细实体
 * 对应前端 TaktSerialOutboundLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SerialOutboundLine
 * @description 对应后端 TaktSerialOutboundLineDto
 */
export interface SerialOutboundLine extends CompanyDtoBase {
  /**
   * SerialOutboundLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  serialOutboundLineId: string;

  /**
   * 出库主表 ID（关联 TaktSerialOutboundHeader.Id，选项 TaktSerialOutboundHeaders/options）
   */
  serialOutboundHeaderId: string;

  /**
   * 出库主表 名称（填充字段）
   */
  outboundName?: string;

  /**
   * 出库单号（冗余字段，便于查询）
   */
  outboundCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 出库序列号（租户+公司内唯一）
   */
  outboundSerialCode: string;

  /**
   * 关联入库主表 ID（关联 TaktSerialInboundHeader.Id，选项 TaktSerialInboundHeaders/options）
   */
  referenceSerialInboundHeaderId: string;

  /**
   * 关联入库主表 名称（填充字段）
   */
  referenceInboundName?: string;

  /**
   * 关联入库单号（选项 TaktSerialInboundHeaders/options，DictValue=InboundCode）
   */
  referenceInboundCode: string;

  /**
   * 关联入库行号（对应 TaktSerialInboundLine.LineNumber）
   */
  referenceInboundLineNumber: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 出库主表 （主表：TaktSerialOutboundHeader）
   */
  outbound?: SerialOutboundHeader;

}


/**
 * SerialOutboundLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SerialOutboundLineQuery
 * @description 对应后端 TaktSerialOutboundLineQueryDto
 */
export interface SerialOutboundLineQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司代码
   */
  companyCode?: string;

  /**
   * 出库主表 ID（关联 TaktSerialOutboundHeader.Id，选项 TaktSerialOutboundHeaders/options）
   */
  serialOutboundHeaderId?: string;

  /**
   * 出库单号（冗余字段，便于查询）
   */
  outboundCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 出库序列号（租户+公司内唯一）
   */
  outboundSerialCode?: string;

  /**
   * 关联入库主表 ID（关联 TaktSerialInboundHeader.Id，选项 TaktSerialInboundHeaders/options）
   */
  referenceSerialInboundHeaderId?: string;

  /**
   * 关联入库单号（选项 TaktSerialInboundHeaders/options，DictValue=InboundCode）
   */
  referenceInboundCode?: string;

  /**
   * 关联入库行号（对应 TaktSerialInboundLine.LineNumber）
   */
  referenceInboundLineNumber?: number;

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
 * 创建SerialOutboundLine DTO
 * 对应前端 SerialOutboundLineCreate
 * @description 对应后端 TaktSerialOutboundLineCreateDto
 */
export interface SerialOutboundLineCreate {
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
   * 出库主表 ID（关联 TaktSerialOutboundHeader.Id，选项 TaktSerialOutboundHeaders/options）
   */
  serialOutboundHeaderId: string;

  /**
   * 出库单号（冗余字段，便于查询）
   */
  outboundCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 出库序列号（租户+公司内唯一）
   */
  outboundSerialCode: string;

  /**
   * 关联入库主表 ID（关联 TaktSerialInboundHeader.Id，选项 TaktSerialInboundHeaders/options）
   */
  referenceSerialInboundHeaderId: string;

  /**
   * 关联入库单号（选项 TaktSerialInboundHeaders/options，DictValue=InboundCode）
   */
  referenceInboundCode: string;

  /**
   * 关联入库行号（对应 TaktSerialInboundLine.LineNumber）
   */
  referenceInboundLineNumber: number;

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
 * 更新SerialOutboundLine DTO
 * 继承 TaktSerialOutboundLineCreateDto，添加 SerialOutboundLineId 字段
 * 对应前端 SerialOutboundLineUpdate
 * @description 对应后端 TaktSerialOutboundLineUpdateDto
 */
export interface SerialOutboundLineUpdate extends SerialOutboundLineCreate {
  /**
   * SerialOutboundLineID（标识要更新的实体）
   */
  serialOutboundLineId: string;

}


/**
 * SerialOutboundLine 作废/撤销作废 DTO
 * 对应前端 SerialOutboundLineObsolete
 * @description 对应后端 TaktSerialOutboundLineObsoleteDto
 */
export interface SerialOutboundLineObsolete {
  /**
   * SerialOutboundLineID
   */
  serialOutboundLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * SerialOutboundLine 导入模板行 DTO
 * 对应前端 SerialOutboundLineTemplate
 * @description 对应后端 TaktSerialOutboundLineTemplateDto
 */
export interface SerialOutboundLineTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 出库主表 ID（关联 TaktSerialOutboundHeader.Id，选项 TaktSerialOutboundHeaders/options）
   */
  serialOutboundHeaderId?: string;

  /**
   * 出库单号（冗余字段，便于查询）
   */
  outboundCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 出库序列号（租户+公司内唯一）
   */
  outboundSerialCode?: string;

  /**
   * 关联入库主表 ID（关联 TaktSerialInboundHeader.Id，选项 TaktSerialInboundHeaders/options）
   */
  referenceSerialInboundHeaderId?: string;

  /**
   * 关联入库单号（选项 TaktSerialInboundHeaders/options，DictValue=InboundCode）
   */
  referenceInboundCode?: string;

  /**
   * 关联入库行号（对应 TaktSerialInboundLine.LineNumber）
   */
  referenceInboundLineNumber?: number;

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
 * SerialOutboundLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SerialOutboundLineImport
 * @description 对应后端 TaktSerialOutboundLineImportDto
 */
export interface SerialOutboundLineImport {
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
   * 出库主表 ID（关联 TaktSerialOutboundHeader.Id，选项 TaktSerialOutboundHeaders/options）
   */
  serialOutboundHeaderId?: string;

  /**
   * 出库单号（冗余字段，便于查询）
   */
  outboundCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 出库序列号（租户+公司内唯一）
   */
  outboundSerialCode?: string;

  /**
   * 关联入库主表 ID（关联 TaktSerialInboundHeader.Id，选项 TaktSerialInboundHeaders/options）
   */
  referenceSerialInboundHeaderId?: string;

  /**
   * 关联入库单号（选项 TaktSerialInboundHeaders/options，DictValue=InboundCode）
   */
  referenceInboundCode?: string;

  /**
   * 关联入库行号（对应 TaktSerialInboundLine.LineNumber）
   */
  referenceInboundLineNumber?: number;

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
 * SerialOutboundLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SerialOutboundLineExport
 * @description 对应后端 TaktSerialOutboundLineExportDto
 */
export interface SerialOutboundLineExport {
  /**
   * SerialOutboundLineID
   */
  serialOutboundLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 出库主表 ID（关联 TaktSerialOutboundHeader.Id，选项 TaktSerialOutboundHeaders/options）
   */
  serialOutboundHeaderId: string;

  /**
   * 出库单号（冗余字段，便于查询）
   */
  outboundCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 出库序列号（租户+公司内唯一）
   */
  outboundSerialCode: string;

  /**
   * 关联入库主表 ID（关联 TaktSerialInboundHeader.Id，选项 TaktSerialInboundHeaders/options）
   */
  referenceSerialInboundHeaderId: string;

  /**
   * 关联入库单号（选项 TaktSerialInboundHeaders/options，DictValue=InboundCode）
   */
  referenceInboundCode: string;

  /**
   * 关联入库行号（对应 TaktSerialInboundLine.LineNumber）
   */
  referenceInboundLineNumber: number;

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

