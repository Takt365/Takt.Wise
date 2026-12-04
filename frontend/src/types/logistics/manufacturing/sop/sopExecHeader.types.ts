// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/sop
// 文件名称：sopExecHeader.types.ts
// 创建时间：2026-06-15
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/sop 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * SOP 工位执行追溯实体
 * 对应前端 TaktSopExecHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SopExecHeader
 * @description 对应后端 TaktSopExecHeaderDto
 */
export interface SopExecHeader extends CompanyDtoBase {
  /**
   * SopExecID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  sopExecHeaderId: string;

  /**
   * 生产工单 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  productionOrderId?: string;

  /**
   * 生产工单 名称（填充字段）
   */
  productionOrderName?: string;

  /**
   * MES 工单号（冗余，便于追溯查询）
   */
  workOrderNo: string;

  /**
   * 产品序列号 SN
   */
  serialNumber?: string;

  /**
   * 产品/机种物料编码
   */
  materialCode: string;

  /**
   * 工序 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  routingLineId: string;

  /**
   * 工序 名称（填充字段）
   */
  routingLineName?: string;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType: number;

  /**
   * 工位 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  workstationId: string;

  /**
   * 工位 名称（填充字段）
   */
  workstationName?: string;

  /**
   * 员工 ID（员工卡，序列化为 string 以避免 Javascript 精度问题）
   */
  employeeHeaderId: string;

  /**
   * 员工 名称（填充字段）
   */
  employeeName?: string;

  /**
   * SOP 主档 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocHeaderId: string;

  /**
   * SOP 主档 名称（填充字段）
   */
  sopName?: string;

  /**
   * SOP 版本 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocRevisionId: string;

  /**
   * SOP 版本 名称（填充字段）
   */
  revisionName?: string;

  /**
   * 版本号快照
   */
  revision: string;

  /**
   * 使用语言（zh-CN 简体 / en-US 英文 / ja-JP 日文 / zh-HK 香港繁体；与 TaktCultureHeader.CultureCode 一致）
   */
  contentLang: string;

  /**
   * 开始时间
   */
  startedAt: string;

  /**
   * 结束时间
   */
  endedAt?: string;

  /**
   * 自检结果（1=合格，2=不合格，3=不适用；字典 logistics_manufacturing_sop_check_result）
   */
  selfCheckResult?: number;

  /**
   * 执行状态（1=进行中，2=完成，3=中断；字典 logistics_manufacturing_sop_exec_status）
   */
  execStatus: number;

  /**
   * 当前工步 ID（运行时指针，序列化为 string 以避免 Javascript 精度问题）
   */
  currentSopDocStepId?: string;

  /**
   * 当前工步 名称（填充字段）
   */
  currentStepName?: string;

  /**
   * 工位 （主表：TaktSopWorkstation）
   */
  workstation?: SopWorkstation;

  /**
   * 工步执行明细 （子表：TaktSopExecStep）
   */
  steps?: SopExecStep[];

  /**
   * 扫码记录 （子表：TaktSopExecScan）
   */
  scans?: SopExecScan[];

  /**
   * 作业参数 （子表：TaktSopExecArgument）
   */
  arguments?: SopExecArgument[];

}


/**
 * SopExecHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SopExecQuery
 * @description 对应后端 TaktSopExecHeaderQueryDto
 */
export interface SopExecQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司代码
   */
  companyCode?: string;

  /**
   * 生产工单 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  productionOrderId?: string;

  /**
   * MES 工单号（冗余，便于追溯查询）
   */
  workOrderNo?: string;

  /**
   * 产品序列号 SN
   */
  serialNumber?: string;

  /**
   * 产品/机种物料编码
   */
  materialCode?: string;

  /**
   * 工序 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  routingLineId?: string;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType?: number;

  /**
   * 工位 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  workstationId?: string;

  /**
   * 员工 ID（员工卡，序列化为 string 以避免 Javascript 精度问题）
   */
  employeeHeaderId?: string;

  /**
   * SOP 主档 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocHeaderId?: string;

  /**
   * SOP 版本 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocRevisionId?: string;

  /**
   * 版本号快照
   */
  revision?: string;

  /**
   * 使用语言（zh-CN 简体 / en-US 英文 / ja-JP 日文 / zh-HK 香港繁体；与 TaktCultureHeader.CultureCode 一致）
   */
  contentLang?: string;

  /**
   * 开始时间（范围查询-开始）
   */
  startedAtStart?: string;

  /**
   * 开始时间（范围查询-结束）
   */
  startedAtEnd?: string;

  /**
   * 结束时间（范围查询-开始）
   */
  endedAtStart?: string;

  /**
   * 结束时间（范围查询-结束）
   */
  endedAtEnd?: string;

  /**
   * 自检结果（1=合格，2=不合格，3=不适用；字典 logistics_manufacturing_sop_check_result）
   */
  selfCheckResult?: number;

  /**
   * 执行状态（1=进行中，2=完成，3=中断；字典 logistics_manufacturing_sop_exec_status）
   */
  execStatus?: number;

  /**
   * 当前工步 ID（运行时指针，序列化为 string 以避免 Javascript 精度问题）
   */
  currentSopDocStepId?: string;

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
 * 创建SopExecHeader DTO
 * 对应前端 SopExecCreate
 * @description 对应后端 TaktSopExecHeaderCreateDto
 */
export interface SopExecCreate {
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
  companyDefaultCulture: string;

  /**
   * 生产工单 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  productionOrderId?: string;

  /**
   * MES 工单号（冗余，便于追溯查询）
   */
  workOrderNo: string;

  /**
   * 产品序列号 SN
   */
  serialNumber?: string;

  /**
   * 产品/机种物料编码
   */
  materialCode: string;

  /**
   * 工序 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  routingLineId: string;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType: number;

  /**
   * 工位 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  workstationId: string;

  /**
   * 员工 ID（员工卡，序列化为 string 以避免 Javascript 精度问题）
   */
  employeeHeaderId: string;

  /**
   * SOP 主档 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocHeaderId: string;

  /**
   * SOP 版本 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocRevisionId: string;

  /**
   * 版本号快照
   */
  revision: string;

  /**
   * 使用语言（zh-CN 简体 / en-US 英文 / ja-JP 日文 / zh-HK 香港繁体；与 TaktCultureHeader.CultureCode 一致）
   */
  contentLang: string;

  /**
   * 开始时间
   */
  startedAt: string;

  /**
   * 结束时间
   */
  endedAt?: string;

  /**
   * 自检结果（1=合格，2=不合格，3=不适用；字典 logistics_manufacturing_sop_check_result）
   */
  selfCheckResult?: number;

  /**
   * 执行状态（1=进行中，2=完成，3=中断；字典 logistics_manufacturing_sop_exec_status）
   */
  execStatus: number;

  /**
   * 当前工步 ID（运行时指针，序列化为 string 以避免 Javascript 精度问题）
   */
  currentSopDocStepId?: string;

  /**
   * 工步执行明细（子表，级联保存）
   */
  steps?: SopExecStepCreate[];

  /**
   * 扫码记录（子表，级联保存）
   */
  scans?: SopExecScanCreate[];

  /**
   * 作业参数（子表，级联保存）
   */
  arguments?: SopArgumentCreate[];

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
 * 更新SopExecHeader DTO
 * 继承 TaktSopExecHeaderCreateDto，添加 SopExecHeaderId 字段
 * 对应前端 SopExecUpdate
 * @description 对应后端 TaktSopExecHeaderUpdateDto
 */
export interface SopExecUpdate extends SopExecCreate {
  /**
   * SopExecID（标识要更新的实体）
   */
  sopExecHeaderId: string;

}


/**
 * SopExecHeader 状态更新 DTO
 * 对应前端 SopExecStatus
 * @description 对应后端 TaktSopExecStatusDto
 */
export interface SopExecStatus {
  /**
   * SopExecID
   */
  sopExecHeaderId: string;

  /**
   * 执行状态（1=进行中，2=完成，3=中断；字典 logistics_manufacturing_sop_exec_status）
   */
  execStatus: number;

}


/**
 * SopExecHeader 导入模板行 DTO
 * 对应前端 SopExecTemplate
 * @description 对应后端 TaktSopExecHeaderTemplateDto
 */
export interface SopExecTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 生产工单 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  productionOrderId?: string;

  /**
   * MES 工单号（冗余，便于追溯查询）
   */
  workOrderNo?: string;

  /**
   * 产品序列号 SN
   */
  serialNumber?: string;

  /**
   * 产品/机种物料编码
   */
  materialCode?: string;

  /**
   * 工序 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  routingLineId?: string;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType?: number;

  /**
   * 工位 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  workstationId?: string;

  /**
   * 员工 ID（员工卡，序列化为 string 以避免 Javascript 精度问题）
   */
  employeeHeaderId?: string;

  /**
   * SOP 主档 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocHeaderId?: string;

  /**
   * SOP 版本 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocRevisionId?: string;

  /**
   * 版本号快照
   */
  revision?: string;

  /**
   * 使用语言（zh-CN 简体 / en-US 英文 / ja-JP 日文 / zh-HK 香港繁体；与 TaktCultureHeader.CultureCode 一致）
   */
  contentLang?: string;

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
 * SopExecHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SopExecImport
 * @description 对应后端 TaktSopExecHeaderImportDto
 */
export interface SopExecImport {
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
  companyDefaultCulture?: string;

  /**
   * 生产工单 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  productionOrderId?: string;

  /**
   * MES 工单号（冗余，便于追溯查询）
   */
  workOrderNo?: string;

  /**
   * 产品序列号 SN
   */
  serialNumber?: string;

  /**
   * 产品/机种物料编码
   */
  materialCode?: string;

  /**
   * 工序 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  routingLineId?: string;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType?: number;

  /**
   * 工位 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  workstationId?: string;

  /**
   * 员工 ID（员工卡，序列化为 string 以避免 Javascript 精度问题）
   */
  employeeHeaderId?: string;

  /**
   * SOP 主档 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocHeaderId?: string;

  /**
   * SOP 版本 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocRevisionId?: string;

  /**
   * 版本号快照
   */
  revision?: string;

  /**
   * 使用语言（zh-CN 简体 / en-US 英文 / ja-JP 日文 / zh-HK 香港繁体；与 TaktCultureHeader.CultureCode 一致）
   */
  contentLang?: string;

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
 * SopExecHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SopExecExport
 * @description 对应后端 TaktSopExecHeaderExportDto
 */
export interface SopExecExport {
  /**
   * SopExecID
   */
  sopExecHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 生产工单 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  productionOrderId?: string;

  /**
   * MES 工单号（冗余，便于追溯查询）
   */
  workOrderNo: string;

  /**
   * 产品序列号 SN
   */
  serialNumber?: string;

  /**
   * 产品/机种物料编码
   */
  materialCode: string;

  /**
   * 工序 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  routingLineId: string;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType: number;

  /**
   * 工位 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  workstationId: string;

  /**
   * 员工 ID（员工卡，序列化为 string 以避免 Javascript 精度问题）
   */
  employeeHeaderId: string;

  /**
   * SOP 主档 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocHeaderId: string;

  /**
   * SOP 版本 ID（序列化为 string 以避免 Javascript 精度问题）
   */
  sopDocRevisionId: string;

  /**
   * 版本号快照
   */
  revision: string;

  /**
   * 使用语言（zh-CN 简体 / en-US 英文 / ja-JP 日文 / zh-HK 香港繁体；与 TaktCultureHeader.CultureCode 一致）
   */
  contentLang: string;

  /**
   * 开始时间
   */
  startedAt: string;

  /**
   * 结束时间
   */
  endedAt?: string;

  /**
   * 自检结果（1=合格，2=不合格，3=不适用；字典 logistics_manufacturing_sop_check_result）
   */
  selfCheckResult?: number;

  /**
   * 执行状态（1=进行中，2=完成，3=中断；字典 logistics_manufacturing_sop_exec_status）
   */
  execStatus: number;

  /**
   * 当前工步 ID（运行时指针，序列化为 string 以避免 Javascript 精度问题）
   */
  currentSopDocStepId?: string;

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
 * SopExecHeaderQuery
 * @description 对应后端 TaktSopExecHeaderQueryDto
 */
export interface SopExecHeaderQuery extends TaktPagedQuery {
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
   * /// 生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id） ///
   */
  productionOrderId?: string;

  /**
   * /// MES 工单号（冗余，便于追溯查询） ///
   */
  workOrderCode?: string;

  /**
   * /// 产品序列号 SN ///
   */
  serialNumber?: string;

  /**
   * /// 产品/机种物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode?: string;

  /**
   * /// 工序 ID（选项 TaktRoutingLines/options；DictValue=Id） ///
   */
  routingLineId?: string;

  /**
   * /// 工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装） ///
   */
  processSegmentType?: number;

  /**
   * /// 工位 ID（选项 TaktSopWorkstations/options；DictValue=Id） ///
   */
  workstationId?: string;

  /**
   * /// 员工 ID（选项 TaktEmployeeHeaders/options；DictValue=Id） ///
   */
  employeeHeaderId?: string;

  /**
   * /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id） ///
   */
  sopDocHeaderId?: string;

  /**
   * /// SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id） ///
   */
  sopDocRevisionId?: string;

  /**
   * /// 版本号快照 ///
   */
  revision?: string;

  /**
   * /// 开始时间（范围查询-开始） ///
   */
  startedAtStart?: string;

  /**
   * /// 开始时间（范围查询-结束） ///
   */
  startedAtEnd?: string;

  /**
   * /// 结束时间（范围查询-开始） ///
   */
  endedAtStart?: string;

  /**
   * /// 结束时间（范围查询-结束） ///
   */
  endedAtEnd?: string;

  /**
   * /// 自检结果（字典 logistics_manufacturing_sop_check_result；1=合格，2=不合格，3=不适用/跳过） ///
   */
  selfCheckResult?: number;

  /**
   * /// 执行状态（字典 logistics_manufacturing_sop_exec_status；1=进行中，2=完成，3=中断） ///
   */
  execStatus?: number;

  /**
   * /// 当前工步 ID（选项 TaktSopDocSteps/options；DictValue=Id） ///
   */
  currentSopDocStepId?: string;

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
 * SopExecHeaderCreate
 * @description 对应后端 TaktSopExecHeaderCreateDto
 */
export interface SopExecHeaderCreate {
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
   * /// 生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id） ///
   */
  productionOrderId?: string;

  /**
   * /// MES 工单号（冗余，便于追溯查询） ///
   */
  workOrderCode: string;

  /**
   * /// 产品序列号 SN ///
   */
  serialNumber?: string;

  /**
   * /// 产品/机种物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode: string;

  /**
   * /// 工序 ID（选项 TaktRoutingLines/options；DictValue=Id） ///
   */
  routingLineId: string;

  /**
   * /// 工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装） ///
   */
  processSegmentType: number;

  /**
   * /// 工位 ID（选项 TaktSopWorkstations/options；DictValue=Id） ///
   */
  workstationId: string;

  /**
   * /// 员工 ID（选项 TaktEmployeeHeaders/options；DictValue=Id） ///
   */
  employeeHeaderId: string;

  /**
   * /// SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id） ///
   */
  sopDocHeaderId: string;

  /**
   * /// SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id） ///
   */
  sopDocRevisionId: string;

  /**
   * /// 版本号快照 ///
   */
  revision: string;

  /**
   * /// 开始时间 ///
   */
  startedAt: string;

  /**
   * /// 结束时间 ///
   */
  endedAt?: string;

  /**
   * /// 自检结果（字典 logistics_manufacturing_sop_check_result；1=合格，2=不合格，3=不适用/跳过） ///
   */
  selfCheckResult?: number;

  /**
   * /// 执行状态（字典 logistics_manufacturing_sop_exec_status；1=进行中，2=完成，3=中断） ///
   */
  execStatus: number;

  /**
   * /// 当前工步 ID（选项 TaktSopDocSteps/options；DictValue=Id） ///
   */
  currentSopDocStepId?: string;

  /**
   * /// 工步执行明细（子表，级联保存） ///
   */
  steps?: SopExecStepCreate[];

  /**
   * /// 扫码记录（子表，级联保存） ///
   */
  scans?: SopExecScanCreate[];

  /**
   * /// 作业参数（子表，级联保存） ///
   */
  arguments?: SopExecArgumentCreate[];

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
 * SopExecHeaderUpdate
 * @description 对应后端 TaktSopExecHeaderUpdateDto
 */
export interface SopExecHeaderUpdate extends SopExecHeaderCreate {
  /**
   * /// SopExecID（标识要更新的实体） ///
   */
  sopExecHeaderId: string;

  /**
   * /// 工步执行明细（子表，级联保存） ///
   */
  steps?: SopExecStepUpdate[];

  /**
   * /// 扫码记录（子表，级联保存） ///
   */
  scans?: SopExecScanUpdate[];

  /**
   * /// 作业参数（子表，级联保存） ///
   */
  arguments?: SopExecArgumentUpdate[];
}
