// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/operation
// 文件名称：ipqcOrderLine.types.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/operation 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * IPQC制程检验单明细实体
 * 对应前端 TaktIpqcOrderLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 IpqcOrderLine
 * @description 对应后端 TaktIpqcOrderLineDto
 */
export interface IpqcOrderLine extends CompanyDtoBase {
  /**
   * IpqcOrderLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  ipqcOrderLineId: string;

  /**
   * IPQC检验单 ID（关联 TaktIpqcOrderHeader.Id，选项 TaktIpqcOrderHeaders/options）
   */
  ipqcOrderHeaderId: string;

  /**
   * IPQC检验单 名称（填充字段）
   */
  ipqcOrderHeaderName?: string;

  /**
   * IPQC检验单编码（冗余字段，便于查询）
   */
  ipqcOrderCode: string;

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
   * 批次号
   */
  prodBatch?: string;

  /**
   * 生产数量
   */
  productionQuantity: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options，DictValue=StandardCode）
   */
  standardCode: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode: string;

  /**
   * 检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）
   */
  inspectionMethod: number;

  /**
   * 抽样数量
   */
  sampleQuantity: number;

  /**
   * 合格数量
   */
  qualifiedQuantity: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（人员代码）
   */
  inspectorBy: string;

  /**
   * 检验日期
   */
  inspectionDate: string;

  /**
   * 判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）
   */
  judgeStatus: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * IPQC检验单（主表） （主表：TaktIpqcOrderHeader）
   */
  order?: IpqcOrderHeader;

  /**
   * 不良处理记录列表（主子表关系） （子表：TaktIpqcDefectHandling）
   */
  defectHandlings?: IpqcDefectHandling[];

}


/**
 * IpqcOrderLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 IpqcOrderLineQuery
 * @description 对应后端 TaktIpqcOrderLineQueryDto
 */
export interface IpqcOrderLineQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司代码
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode?: string;

  /**
   * IPQC检验单 ID（关联 TaktIpqcOrderHeader.Id，选项 TaktIpqcOrderHeaders/options）
   */
  ipqcOrderHeaderId?: string;

  /**
   * IPQC检验单编码（冗余字段，便于查询）
   */
  ipqcOrderCode?: string;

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
   * 批次号
   */
  prodBatch?: string;

  /**
   * 生产数量
   */
  productionQuantity?: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options，DictValue=StandardCode）
   */
  standardCode?: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode?: string;

  /**
   * 检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）
   */
  inspectionMethod?: number;

  /**
   * 抽样数量
   */
  sampleQuantity?: number;

  /**
   * 合格数量
   */
  qualifiedQuantity?: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity?: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity?: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（人员代码）
   */
  inspectorBy?: string;

  /**
   * 检验日期（范围查询-开始）
   */
  inspectionDateStart?: string;

  /**
   * 检验日期（范围查询-结束）
   */
  inspectionDateEnd?: string;

  /**
   * 判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）
   */
  judgeStatus?: number;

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
 * 创建IpqcOrderLine DTO
 * 对应前端 IpqcOrderLineCreate
 * @description 对应后端 TaktIpqcOrderLineCreateDto
 */
export interface IpqcOrderLineCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * IPQC检验单 ID（关联 TaktIpqcOrderHeader.Id，选项 TaktIpqcOrderHeaders/options）
   */
  ipqcOrderHeaderId: string;

  /**
   * IPQC检验单编码（冗余字段，便于查询）
   */
  ipqcOrderCode: string;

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
   * 批次号
   */
  prodBatch?: string;

  /**
   * 生产数量
   */
  productionQuantity: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options，DictValue=StandardCode）
   */
  standardCode: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode: string;

  /**
   * 检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）
   */
  inspectionMethod: number;

  /**
   * 抽样数量
   */
  sampleQuantity: number;

  /**
   * 合格数量
   */
  qualifiedQuantity: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（人员代码）
   */
  inspectorBy: string;

  /**
   * 检验日期
   */
  inspectionDate: string;

  /**
   * 判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）
   */
  judgeStatus: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 不良处理记录列表（主子表关系）（子表，级联保存）
   */
  defectHandlings?: IpqcDefectHandlingUpdate[];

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
 * 更新IpqcOrderLine DTO
 * 继承 TaktIpqcOrderLineCreateDto，添加 IpqcOrderLineId 字段
 * 对应前端 IpqcOrderLineUpdate
 * @description 对应后端 TaktIpqcOrderLineUpdateDto
 */
export interface IpqcOrderLineUpdate extends IpqcOrderLineCreate {
  /**
   * IpqcOrderLineID（标识要更新的实体）
   */
  ipqcOrderLineId: string;

}


/**
 * IpqcOrderLine 状态更新 DTO
 * 对应前端 IpqcOrderLineStatus
 * @description 对应后端 TaktIpqcOrderLineStatusDto
 */
export interface IpqcOrderLineStatus {
  /**
   * IpqcOrderLineID
   */
  ipqcOrderLineId: string;

  /**
   * 判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）
   */
  judgeStatus: number;

}


/**
 * IpqcOrderLine 作废/撤销作废 DTO
 * 对应前端 IpqcOrderLineObsolete
 * @description 对应后端 TaktIpqcOrderLineObsoleteDto
 */
export interface IpqcOrderLineObsolete {
  /**
   * IpqcOrderLineID
   */
  ipqcOrderLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * IpqcOrderLine 导入模板行 DTO
 * 对应前端 IpqcOrderLineTemplate
 * @description 对应后端 TaktIpqcOrderLineTemplateDto
 */
export interface IpqcOrderLineTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode?: string;

  /**
   * IPQC检验单 ID（关联 TaktIpqcOrderHeader.Id，选项 TaktIpqcOrderHeaders/options）
   */
  ipqcOrderHeaderId?: string;

  /**
   * IPQC检验单编码（冗余字段，便于查询）
   */
  ipqcOrderCode?: string;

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
   * 批次号
   */
  prodBatch?: string;

  /**
   * 生产数量
   */
  productionQuantity?: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options，DictValue=StandardCode）
   */
  standardCode?: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode?: string;

  /**
   * 检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）
   */
  inspectionMethod?: number;

  /**
   * 抽样数量
   */
  sampleQuantity?: number;

  /**
   * 合格数量
   */
  qualifiedQuantity?: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity?: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity?: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（人员代码）
   */
  inspectorBy?: string;

  /**
   * 检验日期
   */
  inspectionDate?: string;

  /**
   * 判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）
   */
  judgeStatus?: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

  /**
   * 不良处理记录列表（主子表关系）（子表，级联保存）
   */
  defectHandlings?: IpqcDefectHandlingCreate[];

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
 * IpqcOrderLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 IpqcOrderLineImport
 * @description 对应后端 TaktIpqcOrderLineImportDto
 */
export interface IpqcOrderLineImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码）
   */
  plantCode?: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * IPQC检验单 ID（关联 TaktIpqcOrderHeader.Id，选项 TaktIpqcOrderHeaders/options）
   */
  ipqcOrderHeaderId?: string;

  /**
   * IPQC检验单编码（冗余字段，便于查询）
   */
  ipqcOrderCode?: string;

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
   * 批次号
   */
  prodBatch?: string;

  /**
   * 生产数量
   */
  productionQuantity?: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options，DictValue=StandardCode）
   */
  standardCode?: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode?: string;

  /**
   * 检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）
   */
  inspectionMethod?: number;

  /**
   * 抽样数量
   */
  sampleQuantity?: number;

  /**
   * 合格数量
   */
  qualifiedQuantity?: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity?: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity?: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（人员代码）
   */
  inspectorBy?: string;

  /**
   * 检验日期
   */
  inspectionDate?: string;

  /**
   * 判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）
   */
  judgeStatus?: number;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

  /**
   * 不良处理记录列表（主子表关系）（子表，级联保存）
   */
  defectHandlings?: IpqcDefectHandlingCreate[];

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
 * IpqcOrderLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 IpqcOrderLineExport
 * @description 对应后端 TaktIpqcOrderLineExportDto
 */
export interface IpqcOrderLineExport {
  /**
   * IpqcOrderLineID
   */
  ipqcOrderLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * IPQC检验单 ID（关联 TaktIpqcOrderHeader.Id，选项 TaktIpqcOrderHeaders/options）
   */
  ipqcOrderHeaderId: string;

  /**
   * IPQC检验单编码（冗余字段，便于查询）
   */
  ipqcOrderCode: string;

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
   * 批次号
   */
  prodBatch?: string;

  /**
   * 生产数量
   */
  productionQuantity: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options，DictValue=StandardCode）
   */
  standardCode: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options，DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode: string;

  /**
   * 检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）
   */
  inspectionMethod: number;

  /**
   * 抽样数量
   */
  sampleQuantity: number;

  /**
   * 合格数量
   */
  qualifiedQuantity: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（人员代码）
   */
  inspectorBy: string;

  /**
   * 检验日期
   */
  inspectionDate: string;

  /**
   * 判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）
   */
  judgeStatus: number;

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

