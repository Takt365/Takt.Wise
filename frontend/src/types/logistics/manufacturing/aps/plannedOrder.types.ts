// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：plannedOrder.types.ts
// 创建时间：2026-07-13
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/aps 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 计划订单（MRP 自制件净需求固化为可排程计划订单，下推 APS）
 * 对应前端 TaktPlannedOrderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PlannedOrder
 * @description 对应后端 TaktPlannedOrderDto
 */
export interface PlannedOrder extends CompanyDtoBase {

  /**
   * 计划订单编码
   */
  plannedOrderCode?: string;

  /**
   * 来源 MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * 来源 MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源 MRP 明细行 ID
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * 物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  materialCode?: string;
  /**
   * 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch）
   */
  plannedBatch?: string;

  /**
   * 计划数量
   */
  plannedQuantity?: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code，DictValue=PC/EA 等；默认 PC）
   */
  unitOfMeasure?: string;

  /**
   * 计划开始时间
   */
  plannedStartTime?: string;

  /**
   * 计划结束时间
   */
  plannedEndTime?: string;

  /**
   * 工艺路线编码（关联 TaktRoutingHeader.RoutingCode，选项 TaktRoutingHeaders/options，DictValue=RoutingCode）
   */
  routingCode?: string;

  /**
   * 计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭）
   */
  plannedProductionTime?: number;
  minOrderQuantity?: number;
  orderStatus?: number;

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
 * PlannedOrder 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PlannedOrderExport
 * @description 对应后端 TaktPlannedOrderExportDto
 */
export interface PlannedOrderExport {
  /**
   * PlannedOrderID
   */
  plannedOrderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 计划订单编码
   */
  plannedOrderCode: string;

  /**
   * 来源 MRP 头表 ID
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * 来源 MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源 MRP 明细行 ID
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * 物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  materialCode: string;
  /**
   * 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch）
   */
  plannedBatch?: string;

  /**
   * 计划数量
   */
  plannedQuantity: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code，DictValue=PC/EA 等；默认 PC）
   */
  unitOfMeasure: string;

  /**
   * 计划开始时间
   */
  plannedStartTime?: string;

  /**
   * 计划结束时间
   */
  plannedEndTime?: string;

  /**
   * 工艺路线编码（关联 TaktRoutingHeader.RoutingCode，选项 TaktRoutingHeaders/options，DictValue=RoutingCode）
   */
  routingCode?: string;

  /**
   * 计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭）
   */
  orderStatus: number;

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
 * PlannedOrderQuery
 * @description 对应后端 TaktPlannedOrderQueryDto
 */
export interface PlannedOrderQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司代码 ///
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
   * /// 计划订单编码 ///
   */
  plannedOrderCode?: string;

  /**
   * /// 来源 MRP 头表 ID ///
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * /// 来源 MRP 编码（冗余） ///
   */
  materialRequirementsPlanningCode?: string;

  /**
   * /// 来源 MRP 明细行 ID ///
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode?: string;

  /**
   * /// 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch） ///
   */
  plannedBatch?: string;

  /**
   * /// 计划数量 ///
   */
  plannedQuantity?: number;

  /**
   * /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC） ///
   */
  unitOfMeasure?: string;

  /**
   * /// 计划开始时间（范围查询-开始） ///
   */
  plannedStartTimeStart?: string;

  /**
   * /// 计划开始时间（范围查询-结束） ///
   */
  plannedStartTimeEnd?: string;

  /**
   * /// 计划结束时间（范围查询-开始） ///
   */
  plannedEndTimeStart?: string;

  /**
   * /// 计划结束时间（范围查询-结束） ///
   */
  plannedEndTimeEnd?: string;

  /**
   * /// 工艺路线编码（选项 TaktRoutingHeaders/options；DictValue=RoutingCode） ///
   */
  routingCode?: string;

  /**
   * /// 计划生产时间（天数，整数） ///
   */
  plannedProductionTime?: number;

  /**
   * /// 最小起订量（基本单位数量） ///
   */
  minOrderQuantity?: number;

  /**
   * /// 计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭） ///
   */
  orderStatus?: number;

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
 * PlannedOrderCreate
 * @description 对应后端 TaktPlannedOrderCreateDto
 */
export interface PlannedOrderCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode） ///
   */
  plantCode: string;

  /**
   * /// 计划订单编码 ///
   */
  plannedOrderCode: string;

  /**
   * /// 来源 MRP 头表 ID ///
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * /// 来源 MRP 编码（冗余） ///
   */
  materialRequirementsPlanningCode?: string;

  /**
   * /// 来源 MRP 明细行 ID ///
   */
  materialRequirementsPlanningLineId?: string;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode: string;

  /**
   * /// 计划批次（发布/释放时带入下阶，正式工单写入 ProdBatch） ///
   */
  plannedBatch?: string;

  /**
   * /// 计划数量 ///
   */
  plannedQuantity: number;

  /**
   * /// 计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC） ///
   */
  unitOfMeasure: string;

  /**
   * /// 计划开始时间 ///
   */
  plannedStartTime?: string;

  /**
   * /// 计划结束时间 ///
   */
  plannedEndTime?: string;

  /**
   * /// 工艺路线编码（选项 TaktRoutingHeaders/options；DictValue=RoutingCode） ///
   */
  routingCode?: string;

  /**
   * /// 计划生产时间（天数，整数） ///
   */
  plannedProductionTime: number;

  /**
   * /// 最小起订量（基本单位数量，整数） ///
   */
  minOrderQuantity: number;

  /**
   * /// 计划订单状态（字典 planned_order_status；0=计划，1=确认，2=已释放，3=已关闭） ///
   */
  orderStatus: number;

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
 * PlannedOrderUpdate
 * @description 对应后端 TaktPlannedOrderUpdateDto
 */
export interface PlannedOrderUpdate extends PlannedOrderCreate {
  /**
   * /// PlannedOrderID（标识要更新的实体） ///
   */
  plannedOrderId: string;
}
