// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mrp
// 文件名称：supplyDemandTrace.types.ts
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mrp 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * MRP 供需追溯行（运算产出只读快照）
 * 对应前端 TaktMrpSupplyDemandTraceDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MrpSupplyDemandTrace
 * @description 对应后端 TaktMrpSupplyDemandTraceDto
 */
export interface MrpSupplyDemandTrace extends CompanyDtoBase {
  /**
   * MrpSupplyDemandTraceID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  mrpSupplyDemandTraceId: string;

  /**
   * 追溯编码（同次运算内可重复业务码；展示用）
   */
  traceCode: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * MRP 头表 名称（填充字段）
   */
  materialRequirementsPlanningHeaderName?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode: string;

  /**
   * MRP 明细行 ID（可空：汇总供应行）
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * MRP 明细行 名称（填充字段）
   */
  materialRequirementsPlanningLineName?: string;

  /**
   * 物料编码
   */
  materialCode: string;

  /**
   * 物料描述（冗余）
   */
  materialDescription: string;

  /**
   * 父项物料编码
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级
   */
  bomLevel: number;

  /**
   * 需求日期
   */
  requirementDate: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 需求类型（0=MPS独立需求 1=BOM相关需求）
   */
  demandType: number;

  /**
   * 需求来源编码（MPS 编码或父项物料）
   */
  demandSourceCode?: string;

  /**
   * 需求数量
   */
  demandQuantity: number;

  /**
   * 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
   */
  supplyType: number;

  /**
   * 供应来源编码（库存/PO/计划订单等标识）
   */
  supplySourceCode?: string;

  /**
   * 供应数量
   */
  supplyQuantity: number;

  /**
   * 对冲数量（pegging）
   */
  peggingQuantity: number;

  /**
   * 毛需求（快照）
   */
  grossRequirement: number;

  /**
   * 现有库存（快照）
   */
  onHandQuantity: number;

  /**
   * 计划接收（快照）
   */
  scheduledReceipts: number;

  /**
   * 净需求（快照）
   */
  netRequirement: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
   */
  procurementType: number;

}

/**
 * MrpSupplyDemandTrace 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MrpSupplyDemandTraceQuery
 * @description 对应后端 TaktMrpSupplyDemandTraceQueryDto
 */
export interface MrpSupplyDemandTraceQuery extends TaktPagedQuery {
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
   * 追溯编码（同次运算内可重复业务码；展示用）
   */
  traceCode?: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * MRP 明细行 ID（可空：汇总供应行）
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * 物料编码
   */
  materialCode?: string;

  /**
   * 物料描述（冗余）
   */
  materialDescription?: string;

  /**
   * 父项物料编码
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级
   */
  bomLevel?: number;

  /**
   * 需求日期（范围查询-开始）
   */
  requirementDateStart?: string;

  /**
   * 需求日期（范围查询-结束）
   */
  requirementDateEnd?: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 需求类型（0=MPS独立需求 1=BOM相关需求）
   */
  demandType?: number;

  /**
   * 需求来源编码（MPS 编码或父项物料）
   */
  demandSourceCode?: string;

  /**
   * 需求数量
   */
  demandQuantity?: number;

  /**
   * 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
   */
  supplyType?: number;

  /**
   * 供应来源编码（库存/PO/计划订单等标识）
   */
  supplySourceCode?: string;

  /**
   * 供应数量
   */
  supplyQuantity?: number;

  /**
   * 对冲数量（pegging）
   */
  peggingQuantity?: number;

  /**
   * 毛需求（快照）
   */
  grossRequirement?: number;

  /**
   * 现有库存（快照）
   */
  onHandQuantity?: number;

  /**
   * 计划接收（快照）
   */
  scheduledReceipts?: number;

  /**
   * 净需求（快照）
   */
  netRequirement?: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
   */
  procurementType?: number;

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
 * 创建MrpSupplyDemandTrace DTO
 * 对应前端 MrpSupplyDemandTraceCreate
 * @description 对应后端 TaktMrpSupplyDemandTraceCreateDto
 */
export interface MrpSupplyDemandTraceCreate {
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
   * 追溯编码（同次运算内可重复业务码；展示用）
   */
  traceCode: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode: string;

  /**
   * MRP 明细行 ID（可空：汇总供应行）
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * 物料编码
   */
  materialCode: string;

  /**
   * 物料描述（冗余）
   */
  materialDescription: string;

  /**
   * 父项物料编码
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级
   */
  bomLevel: number;

  /**
   * 需求日期
   */
  requirementDate: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 需求类型（0=MPS独立需求 1=BOM相关需求）
   */
  demandType: number;

  /**
   * 需求来源编码（MPS 编码或父项物料）
   */
  demandSourceCode?: string;

  /**
   * 需求数量
   */
  demandQuantity: number;

  /**
   * 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
   */
  supplyType: number;

  /**
   * 供应来源编码（库存/PO/计划订单等标识）
   */
  supplySourceCode?: string;

  /**
   * 供应数量
   */
  supplyQuantity: number;

  /**
   * 对冲数量（pegging）
   */
  peggingQuantity: number;

  /**
   * 毛需求（快照）
   */
  grossRequirement: number;

  /**
   * 现有库存（快照）
   */
  onHandQuantity: number;

  /**
   * 计划接收（快照）
   */
  scheduledReceipts: number;

  /**
   * 净需求（快照）
   */
  netRequirement: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
   */
  procurementType: number;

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
 * 更新MrpSupplyDemandTrace DTO
 * 继承 TaktMrpSupplyDemandTraceCreateDto，添加 MrpSupplyDemandTraceId 字段
 * 对应前端 MrpSupplyDemandTraceUpdate
 * @description 对应后端 TaktMrpSupplyDemandTraceUpdateDto
 */
export interface MrpSupplyDemandTraceUpdate extends MrpSupplyDemandTraceCreate {
  /**
   * MrpSupplyDemandTraceID（标识要更新的实体）
   */
  mrpSupplyDemandTraceId: string;

}

/**
 * MrpSupplyDemandTrace 导入模板行 DTO
 * 对应前端 MrpSupplyDemandTraceTemplate
 * @description 对应后端 TaktMrpSupplyDemandTraceTemplateDto
 */
export interface MrpSupplyDemandTraceTemplate {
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
   * 追溯编码（同次运算内可重复业务码；展示用）
   */
  traceCode?: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * MRP 明细行 ID（可空：汇总供应行）
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * 物料编码
   */
  materialCode?: string;

  /**
   * 物料描述（冗余）
   */
  materialDescription?: string;

  /**
   * 父项物料编码
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级
   */
  bomLevel?: number;

  /**
   * 需求日期
   */
  requirementDate?: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 需求类型（0=MPS独立需求 1=BOM相关需求）
   */
  demandType?: number;

  /**
   * 需求来源编码（MPS 编码或父项物料）
   */
  demandSourceCode?: string;

  /**
   * 需求数量
   */
  demandQuantity?: number;

  /**
   * 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
   */
  supplyType?: number;

  /**
   * 供应来源编码（库存/PO/计划订单等标识）
   */
  supplySourceCode?: string;

  /**
   * 供应数量
   */
  supplyQuantity?: number;

  /**
   * 对冲数量（pegging）
   */
  peggingQuantity?: number;

  /**
   * 毛需求（快照）
   */
  grossRequirement?: number;

  /**
   * 现有库存（快照）
   */
  onHandQuantity?: number;

  /**
   * 计划接收（快照）
   */
  scheduledReceipts?: number;

  /**
   * 净需求（快照）
   */
  netRequirement?: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
   */
  procurementType?: number;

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
 * MrpSupplyDemandTrace 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MrpSupplyDemandTraceImport
 * @description 对应后端 TaktMrpSupplyDemandTraceImportDto
 */
export interface MrpSupplyDemandTraceImport {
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
   * 追溯编码（同次运算内可重复业务码；展示用）
   */
  traceCode?: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * MRP 明细行 ID（可空：汇总供应行）
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * 物料编码
   */
  materialCode?: string;

  /**
   * 物料描述（冗余）
   */
  materialDescription?: string;

  /**
   * 父项物料编码
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级
   */
  bomLevel?: number;

  /**
   * 需求日期
   */
  requirementDate?: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 需求类型（0=MPS独立需求 1=BOM相关需求）
   */
  demandType?: number;

  /**
   * 需求来源编码（MPS 编码或父项物料）
   */
  demandSourceCode?: string;

  /**
   * 需求数量
   */
  demandQuantity?: number;

  /**
   * 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
   */
  supplyType?: number;

  /**
   * 供应来源编码（库存/PO/计划订单等标识）
   */
  supplySourceCode?: string;

  /**
   * 供应数量
   */
  supplyQuantity?: number;

  /**
   * 对冲数量（pegging）
   */
  peggingQuantity?: number;

  /**
   * 毛需求（快照）
   */
  grossRequirement?: number;

  /**
   * 现有库存（快照）
   */
  onHandQuantity?: number;

  /**
   * 计划接收（快照）
   */
  scheduledReceipts?: number;

  /**
   * 净需求（快照）
   */
  netRequirement?: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
   */
  procurementType?: number;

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
 * MrpSupplyDemandTrace 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MrpSupplyDemandTraceExport
 * @description 对应后端 TaktMrpSupplyDemandTraceExportDto
 */
export interface MrpSupplyDemandTraceExport {
  /**
   * MrpSupplyDemandTraceID
   */
  mrpSupplyDemandTraceId: string;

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
   * 追溯编码（同次运算内可重复业务码；展示用）
   */
  traceCode: string;

  /**
   * MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * MRP 编码（冗余）
   */
  materialRequirementsPlanningCode: string;

  /**
   * MRP 明细行 ID（可空：汇总供应行）
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * 物料编码
   */
  materialCode: string;

  /**
   * 物料描述（冗余）
   */
  materialDescription: string;

  /**
   * 父项物料编码
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级
   */
  bomLevel: number;

  /**
   * 需求日期
   */
  requirementDate: string;

  /**
   * 计划批次
   */
  plannedBatch?: string;

  /**
   * 需求类型（0=MPS独立需求 1=BOM相关需求）
   */
  demandType: number;

  /**
   * 需求来源编码（MPS 编码或父项物料）
   */
  demandSourceCode?: string;

  /**
   * 需求数量
   */
  demandQuantity: number;

  /**
   * 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
   */
  supplyType: number;

  /**
   * 供应来源编码（库存/PO/计划订单等标识）
   */
  supplySourceCode?: string;

  /**
   * 供应数量
   */
  supplyQuantity: number;

  /**
   * 对冲数量（pegging）
   */
  peggingQuantity: number;

  /**
   * 毛需求（快照）
   */
  grossRequirement: number;

  /**
   * 现有库存（快照）
   */
  onHandQuantity: number;

  /**
   * 计划接收（快照）
   */
  scheduledReceipts: number;

  /**
   * 净需求（快照）
   */
  netRequirement: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
   */
  procurementType: number;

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

