// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mds
// 文件名称：masterDemandScheduleLine.types.ts
// 创建时间：2026-07-13
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mds 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 主需求计划 MDS 行（物料 + 时间桶 + 需求来源）
 * 对应前端 TaktMasterDemandScheduleLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MasterDemandScheduleLine
 * @description 对应后端 TaktMasterDemandScheduleLineDto
 */
export interface MasterDemandScheduleLine extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * MDS 头表 ID（主子表关系）
   */
  masterDemandScheduleHeaderId?: string;

  /**
   * MDS 编码（冗余）
   */
  mdsCode?: string;

  /**
   * 需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工）
   */
  demandSourceType?: number;

  /**
   * 来源销售订单 ID（可选）
   */
  salesOrderHeaderId?: string;

  /**
   * 来源销售订单行号（可选；与 SalesOrderHeaderId 成对）
   */
  salesOrderLineNumber?: number;

  /**
   * 来源销售预测 ID（可选；预测/计划类需求）
   */
  salesForecastHeaderId?: string;

  /**
   * 来源销售预测行号（可选；与 SalesForecastHeaderId 成对）
   */
  salesForecastLineNumber?: number;

  /**
   * 来源销售预测版本号（1～20）
   */
  salesForecastVersionNo?: number;

  /**
   * 物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  materialCode?: string;
  /**
   * 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch）
   */
  plannedBatch?: string;

  /**
   * 时间桶开始
   */
  bucketStart?: string;

  /**
   * 时间桶结束
   */
  bucketEnd?: string;

  /**
   * 需求数量（基本单位）
   */
  demandQuantity?: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code，DictValue=PC/EA 等；默认 PC）
   */
  unitOfMeasure?: string;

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
 * MasterDemandScheduleLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MasterDemandScheduleLineExport
 * @description 对应后端 TaktMasterDemandScheduleLineExportDto
 */
export interface MasterDemandScheduleLineExport {
  /**
   * MasterDemandScheduleLineID
   */
  masterDemandScheduleLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * MDS 头表 ID（主子表关系）
   */
  masterDemandScheduleHeaderId: string;

  /**
   * MDS 编码（冗余）
   */
  mdsCode: string;

  /**
   * 需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工）
   */
  demandSourceType: number;

  /**
   * 来源销售订单 ID（可选）
   */
  salesOrderHeaderId?: string;

  /**
   * 来源销售订单行号（可选；与 SalesOrderHeaderId 成对）
   */
  salesOrderLineNumber?: number;

  /**
   * 来源销售预测 ID（可选；预测/计划类需求）
   */
  salesForecastHeaderId?: string;

  /**
   * 来源销售预测行号（可选；与 SalesForecastHeaderId 成对）
   */
  salesForecastLineNumber?: number;

  /**
   * 来源销售预测版本号（1～20）
   */
  salesForecastVersionNo?: number;

  /**
   * 物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  materialCode: string;
  /**
   * 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch）
   */
  plannedBatch?: string;

  /**
   * 时间桶开始
   */
  bucketStart: string;

  /**
   * 时间桶结束
   */
  bucketEnd: string;

  /**
   * 需求数量（基本单位）
   */
  demandQuantity: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code，DictValue=PC/EA 等；默认 PC）
   */
  unitOfMeasure: string;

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
 * MasterDemandScheduleLineQuery
 * @description 对应后端 TaktMasterDemandScheduleLineQueryDto
 */
export interface MasterDemandScheduleLineQuery extends TaktPagedQuery {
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
   * /// MDS 头表 ID（主子表关系） ///
   */
  masterDemandScheduleHeaderId?: string;

  /**
   * /// MDS 编码（冗余） ///
   */
  mdsCode?: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工） ///
   */
  demandSourceType?: number;

  /**
   * /// 来源销售订单 ID（可选） ///
   */
  salesOrderHeaderId?: string;

  /**
   * /// 来源销售订单行号（可选；与 SalesOrderHeaderId 成对） ///
   */
  salesOrderLineNumber?: number;

  /**
   * /// 来源销售预测 ID（可选；预测/计划类需求） ///
   */
  salesForecastHeaderId?: string;

  /**
   * /// 来源销售预测行号（可选；与 SalesForecastHeaderId 成对） ///
   */
  salesForecastLineNumber?: number;

  /**
   * /// 来源销售预测版本号（1～20；取该月参与 MDS 的版本） ///
   */
  salesForecastVersionNo?: number;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode?: string;

  /**
   * /// 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch） ///
   */
  plannedBatch?: string;

  /**
   * /// 时间桶开始（范围查询-开始） ///
   */
  bucketStartStart?: string;

  /**
   * /// 时间桶开始（范围查询-结束） ///
   */
  bucketStartEnd?: string;

  /**
   * /// 时间桶结束（范围查询-开始） ///
   */
  bucketEndStart?: string;

  /**
   * /// 时间桶结束（范围查询-结束） ///
   */
  bucketEndEnd?: string;

  /**
   * /// 需求数量（基本单位） ///
   */
  demandQuantity?: number;

  /**
   * /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC） ///
   */
  unitOfMeasure?: string;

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
 * MasterDemandScheduleLineCreate
 * @description 对应后端 TaktMasterDemandScheduleLineCreateDto
 */
export interface MasterDemandScheduleLineCreate {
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
   * /// MDS 头表 ID（主子表关系） ///
   */
  masterDemandScheduleHeaderId: string;

  /**
   * /// MDS 编码（冗余） ///
   */
  mdsCode: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 需求来源（字典 mds_demand_source；0=销售订单，1=预测，2=手工） ///
   */
  demandSourceType: number;

  /**
   * /// 来源销售订单 ID（可选） ///
   */
  salesOrderHeaderId?: string;

  /**
   * /// 来源销售订单行号（可选；与 SalesOrderHeaderId 成对） ///
   */
  salesOrderLineNumber?: number;

  /**
   * /// 来源销售预测 ID（可选；预测/计划类需求） ///
   */
  salesForecastHeaderId?: string;

  /**
   * /// 来源销售预测行号（可选；与 SalesForecastHeaderId 成对） ///
   */
  salesForecastLineNumber?: number;

  /**
   * /// 来源销售预测版本号（1～20；取该月参与 MDS 的版本） ///
   */
  salesForecastVersionNo?: number;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode: string;

  /**
   * /// 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch） ///
   */
  plannedBatch?: string;

  /**
   * /// 时间桶开始 ///
   */
  bucketStart: string;

  /**
   * /// 时间桶结束 ///
   */
  bucketEnd: string;

  /**
   * /// 需求数量（基本单位） ///
   */
  demandQuantity: number;

  /**
   * /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC） ///
   */
  unitOfMeasure: string;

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
 * MasterDemandScheduleLineUpdate
 * @description 对应后端 TaktMasterDemandScheduleLineUpdateDto
 */
export interface MasterDemandScheduleLineUpdate extends MasterDemandScheduleLineCreate {
  /**
   * /// MasterDemandScheduleLineID（标识要更新的实体） ///
   */
  masterDemandScheduleLineId: string;
}
