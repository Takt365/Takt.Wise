// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mrp
// 文件名称：materialRequirementsPlanningLine.types.ts
// 创建时间：2026-07-23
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
 * 物料需求计划 MRP 明细行（物料 + 需求日期 + 净需求数量）
 * 对应前端 TaktMaterialRequirementsPlanningLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MaterialRequirementsPlanningLine
 * @description 对应后端 TaktMaterialRequirementsPlanningLineDto
 */
export interface MaterialRequirementsPlanningLine extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * MRP 编码（冗余字段，便于查询）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;
  /**
   * 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch）
   */
  plannedBatch?: string;

  /**
   * 物料描述（回填：随物料）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode，可选）
   */
  modelCode?: string;

  /**
   * 机种名称（冗余）
   */
  modelName?: string;

  /**
   * 父项物料编码（BOM 展开上级，可选）
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级（1=顶层成品）
   */
  bomLevel?: number;

  /**
   * 需求日期
   */
  requirementDate?: string;

  /**
   * 计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  planUnit?: string;

  /**
   * 毛需求数量（基本单位数量）
   */
  grossRequirement?: number;

  /**
   * 计划接收数量（在途/已订未收等，运算快照）
   */
  scheduledReceipts?: number;

  /**
   * 现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock）
   */
  onHandQuantity?: number;

  /**
   * 预计可用库存（运算后 POH 快照）
   */
  projectedOnHand?: number;

  /**
   * 净需求数量（基本单位数量）
   */
  netRequirement?: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外）
   */
  procurementType?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是）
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
 * MaterialRequirementsPlanningLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MaterialRequirementsPlanningLineExport
 * @description 对应后端 TaktMaterialRequirementsPlanningLineExportDto
 */
export interface MaterialRequirementsPlanningLineExport {
  /**
   * MaterialRequirementsPlanningLineID
   */
  materialRequirementsPlanningLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * MRP 编码（冗余字段，便于查询）
   */
  materialRequirementsPlanningCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;
  /**
   * 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch）
   */
  plannedBatch?: string;

  /**
   * 物料描述（回填：随物料）
   */
  materialDescription: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode，可选）
   */
  modelCode?: string;

  /**
   * 机种名称（冗余）
   */
  modelName?: string;

  /**
   * 父项物料编码（BOM 展开上级，可选）
   */
  parentMaterialCode?: string;

  /**
   * BOM 层级（1=顶层成品）
   */
  bomLevel: number;

  /**
   * 需求日期
   */
  requirementDate: string;

  /**
   * 计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  planUnit: string;

  /**
   * 毛需求数量（基本单位数量）
   */
  grossRequirement: number;

  /**
   * 计划接收数量（在途/已订未收等，运算快照）
   */
  scheduledReceipts: number;

  /**
   * 现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock）
   */
  onHandQuantity: number;

  /**
   * 预计可用库存（运算后 POH 快照）
   */
  projectedOnHand: number;

  /**
   * 净需求数量（基本单位数量）
   */
  netRequirement: number;

  /**
   * 供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外）
   */
  procurementType: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是）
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
 * MaterialRequirementsPlanningLineQuery
 * @description 对应后端 TaktMaterialRequirementsPlanningLineQueryDto
 */
export interface MaterialRequirementsPlanningLineQuery extends TaktPagedQuery {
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
   * /// MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题） ///
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * /// MRP 编码（冗余字段，便于查询） ///
   */
  materialRequirementsPlanningCode?: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode?: string;

  /**
   * /// 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch） ///
   */
  plannedBatch?: string;

  /**
   * /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动） ///
   */
  materialDescription?: string;

  /**
   * /// 物料规格（回填：随物料） ///
   */
  materialSpecification?: string;

  /**
   * /// 机种编码（关联 TaktModelDestination.ModelCode，可选） ///
   */
  modelCode?: string;

  /**
   * /// 机种名称（冗余） ///
   */
  modelName?: string;

  /**
   * /// 父项物料编码（BOM 展开上级，可选） ///
   */
  parentMaterialCode?: string;

  /**
   * /// BOM 层级（1=顶层成品） ///
   */
  bomLevel?: number;

  /**
   * /// 需求日期（范围查询-开始） ///
   */
  requirementDateStart?: string;

  /**
   * /// 需求日期（范围查询-结束） ///
   */
  requirementDateEnd?: string;

  /**
   * /// 计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC） ///
   */
  planUnit?: string;

  /**
   * /// 毛需求数量（基本单位数量） ///
   */
  grossRequirement?: number;

  /**
   * /// 计划接收数量（在途/已订未收等，运算快照） ///
   */
  scheduledReceipts?: number;

  /**
   * /// 现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock） ///
   */
  onHandQuantity?: number;

  /**
   * /// 预计可用库存（运算后 POH 快照） ///
   */
  projectedOnHand?: number;

  /**
   * /// 净需求数量（基本单位数量） ///
   */
  netRequirement?: number;

  /**
   * /// 供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外） ///
   */
  procurementType?: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是） ///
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
 * MaterialRequirementsPlanningLineCreate
 * @description 对应后端 TaktMaterialRequirementsPlanningLineCreateDto
 */
export interface MaterialRequirementsPlanningLineCreate {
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
   * /// MRP 头表 ID（主子表关系，序列化为 string 以避免 Javascript 精度问题） ///
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * /// MRP 编码（冗余字段，便于查询） ///
   */
  materialRequirementsPlanningCode: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode: string;

  /**
   * /// 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch） ///
   */
  plannedBatch?: string;

  /**
   * /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动） ///
   */
  materialDescription: string;

  /**
   * /// 物料规格（回填：随物料） ///
   */
  materialSpecification?: string;

  /**
   * /// 机种编码（关联 TaktModelDestination.ModelCode，可选） ///
   */
  modelCode?: string;

  /**
   * /// 机种名称（冗余） ///
   */
  modelName?: string;

  /**
   * /// 父项物料编码（BOM 展开上级，可选） ///
   */
  parentMaterialCode?: string;

  /**
   * /// BOM 层级（1=顶层成品） ///
   */
  bomLevel: number;

  /**
   * /// 需求日期 ///
   */
  requirementDate: string;

  /**
   * /// 计划单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC） ///
   */
  planUnit: string;

  /**
   * /// 毛需求数量（基本单位数量） ///
   */
  grossRequirement: number;

  /**
   * /// 计划接收数量（在途/已订未收等，运算快照） ///
   */
  scheduledReceipts: number;

  /**
   * /// 现有库存数量（运算快照，来源 TaktMaterialPlant.CurrentStock） ///
   */
  onHandQuantity: number;

  /**
   * /// 预计可用库存（运算后 POH 快照） ///
   */
  projectedOnHand: number;

  /**
   * /// 净需求数量（基本单位数量） ///
   */
  netRequirement: number;

  /**
   * /// 供应类型（字典 logistics_procurement_type；0=自制，1=外购，2=委外） ///
   */
  procurementType: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是） ///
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
 * MaterialRequirementsPlanningLineUpdate
 * @description 对应后端 TaktMaterialRequirementsPlanningLineUpdateDto
 */
export interface MaterialRequirementsPlanningLineUpdate extends MaterialRequirementsPlanningLineCreate {
  /**
   * /// MaterialRequirementsPlanningLineID（标识要更新的实体） ///
   */
  materialRequirementsPlanningLineId: string;
}
