// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：productionOrder.types.ts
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
 * 生产工单实体
 * 对应前端 TaktProductionOrderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ProductionOrder
 * @description 对应后端 TaktProductionOrderDto
 */
export interface ProductionOrder extends CompanyDtoBase {

  /**
   * 工单类别（字典 logistics_manufacturing_prod_order_type，存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF）
   */
  prodOrderType?: string;

  /**
   * 工单号
   */
  prodOrderCode?: string;

  /**
   * 物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  materialCode?: string;

  /**
   * 工单数量
   */
  prodOrderQty?: number;

  /**
   * 已生产数量
   */
  producedQty?: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code，存 DictValue）
   */
  unitOfMeasure?: string;

  /**
   * 实际开始日期
   */
  actualStartDate?: string;

  /**
   * 实际完成日期
   */
  actualEndDate?: string;

  /**
   * 优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）
   */
  priority?: number;

  /**
   * 工作中心（选项 TaktWorkCenterHeaders/options，存 WorkCenterCode，ExtValue=PlantCode 过滤）
   */
  workCenter?: string;

  /**
   * 生产批次
   */
  prodBatch?: string;

  /**
   * 序列号
   */
  serialCode?: string;

  /**
   * 工艺路线编码
   */
  routingCode?: string;

  /**
   * 来源计划订单 ID（关联 TaktPlannedOrder.Id，选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤）
   */
  plannedOrderId?: string;

  /**
   * 来源 APS 订单 ID（关联 TaktApsOrder.Id，选项 TaktApsOrders/options，ExtValue=PlantCode 过滤）
   */
  apsOrderId?: string;

  /**
   * 计划开工时间
   */
  plannedStartTime?: string;

  /**
   * 计划完工时间
   */
  plannedEndTime?: string;

  /**
   * 状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成）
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
 * ProductionOrder 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ProductionOrderExport
 * @description 对应后端 TaktProductionOrderExportDto
 */
export interface ProductionOrderExport {
  /**
   * ProductionOrderID
   */
  productionOrderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（关联 TaktPlant.PlantCode，选项 TaktPlants/options）
   */
  plantCode: string;

  /**
   * 工单类别（字典 logistics_manufacturing_prod_order_type，存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF）
   */
  prodOrderType: string;

  /**
   * 工单号
   */
  prodOrderCode: string;

  /**
   * 物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  materialCode: string;

  /**
   * 工单数量
   */
  prodOrderQty: number;

  /**
   * 已生产数量
   */
  producedQty: number;

  /**
   * 计量单位（字典 logistics_materials_unit_of_measure_code，存 DictValue）
   */
  unitOfMeasure: string;

  /**
   * 实际开始日期
   */
  actualStartDate?: string;

  /**
   * 实际完成日期
   */
  actualEndDate?: string;

  /**
   * 优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）
   */
  priority: number;

  /**
   * 工作中心（选项 TaktWorkCenterHeaders/options，存 WorkCenterCode，ExtValue=PlantCode 过滤）
   */
  workCenter?: string;

  /**
   * 生产批次
   */
  prodBatch?: string;

  /**
   * 序列号
   */
  serialCode?: string;

  /**
   * 工艺路线编码
   */
  routingCode?: string;

  /**
   * 来源计划订单 ID（关联 TaktPlannedOrder.Id，选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤）
   */
  plannedOrderId?: string;

  /**
   * 来源 APS 订单 ID（关联 TaktApsOrder.Id，选项 TaktApsOrders/options，ExtValue=PlantCode 过滤）
   */
  apsOrderId?: string;

  /**
   * 计划开工时间
   */
  plannedStartTime?: string;

  /**
   * 计划完工时间
   */
  plannedEndTime?: string;

  /**
   * 状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成）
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
 * ProductionOrderQuery
 * @description 对应后端 TaktProductionOrderQueryDto
 */
export interface ProductionOrderQuery extends TaktPagedQuery {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=Id） ///
   */
  plantCode?: string;

  /**
   * /// 工单类别（字典 logistics_manufacturing_prod_order_type；存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF） ///
   */
  prodOrderType?: string;

  /**
   * /// 工单号 ///
   */
  prodOrderCode?: string;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode?: string;

  /**
   * /// 物料描述（回填：随物料） ///
   */
  materialDescription?: string;

  /**
   * /// 工单数量 ///
   */
  prodOrderQty?: number;

  /**
   * /// 已生产数量 ///
   */
  producedQty?: number;

  /**
   * /// 计量单位（字典 logistics_materials_unit_of_measure_code；存 DictValue） ///
   */
  unitOfMeasure?: string;

  /**
   * /// 实际开始日期（范围查询-开始） ///
   */
  actualStartDateStart?: string;

  /**
   * /// 实际开始日期（范围查询-结束） ///
   */
  actualStartDateEnd?: string;

  /**
   * /// 实际完成日期（范围查询-开始） ///
   */
  actualEndDateStart?: string;

  /**
   * /// 实际完成日期（范围查询-结束） ///
   */
  actualEndDateEnd?: string;

  /**
   * /// 优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低） ///
   */
  priority?: number;

  /**
   * /// 工作中心（表单可选单码 TaktWorkCenterHeaders/options，故 Length=140，非单码 10） ///
   */
  workCenter?: string;

  /**
   * /// 生产批次 ///
   */
  prodBatch?: string;

  /**
   * /// 序列号 ///
   */
  serialCode?: string;

  /**
   * /// 工艺路线编码 ///
   */
  routingCode?: string;

  /**
   * /// 来源计划订单 ID（选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤，DictValue=Id） ///
   */
  plannedOrderId?: string;

  /**
   * /// 来源 APS 订单 ID（选项 TaktApsOrders/options，ExtValue=PlantCode 过滤，DictValue=Id） ///
   */
  apsOrderId?: string;

  /**
   * /// 计划开工时间（范围查询-开始） ///
   */
  plannedStartTimeStart?: string;

  /**
   * /// 计划开工时间（范围查询-结束） ///
   */
  plannedStartTimeEnd?: string;

  /**
   * /// 计划完工时间（范围查询-开始） ///
   */
  plannedEndTimeStart?: string;

  /**
   * /// 计划完工时间（范围查询-结束） ///
   */
  plannedEndTimeEnd?: string;

  /**
   * /// 计划生产时间（天数，整数） ///
   */
  plannedProductionTime?: number;

  /**
   * /// 最小起订量（基本单位数量） ///
   */
  minOrderQuantity?: number;

  /**
   * /// 状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成） ///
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
 * ProductionOrderCreate
 * @description 对应后端 TaktProductionOrderCreateDto
 */
export interface ProductionOrderCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=Id） ///
   */
  plantCode: string;

  /**
   * /// 工单类别（字典 logistics_manufacturing_prod_order_type；存 DictValue，如 ZDTA/ZDTB/ZDTC/ZDTD/ZDTE/ZDTF） ///
   */
  prodOrderType: string;

  /**
   * /// 工单号 ///
   */
  prodOrderCode: string;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode: string;

  /**
   * /// 物料描述（回填：随物料） ///
   */
  materialDescription: string;

  /**
   * /// 工单数量 ///
   */
  prodOrderQty: number;

  /**
   * /// 已生产数量 ///
   */
  producedQty: number;

  /**
   * /// 计量单位（字典 logistics_materials_unit_of_measure_code；存 DictValue） ///
   */
  unitOfMeasure: string;

  /**
   * /// 实际开始日期 ///
   */
  actualStartDate?: string;

  /**
   * /// 实际完成日期 ///
   */
  actualEndDate?: string;

  /**
   * /// 优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低） ///
   */
  priority: number;

  /**
   * /// 工作中心（表单可选单码 TaktWorkCenterHeaders/options，故 Length=140，非单码 10） ///
   */
  workCenter?: string;

  /**
   * /// 生产批次 ///
   */
  prodBatch?: string;

  /**
   * /// 序列号 ///
   */
  serialCode?: string;

  /**
   * /// 工艺路线编码 ///
   */
  routingCode?: string;

  /**
   * /// 来源计划订单 ID（选项 TaktPlannedOrders/options，ExtValue=PlantCode 过滤，DictValue=Id） ///
   */
  plannedOrderId?: string;

  /**
   * /// 来源 APS 订单 ID（选项 TaktApsOrders/options，ExtValue=PlantCode 过滤，DictValue=Id） ///
   */
  apsOrderId?: string;

  /**
   * /// 计划开工时间 ///
   */
  plannedStartTime?: string;

  /**
   * /// 计划完工时间 ///
   */
  plannedEndTime?: string;

  /**
   * /// 计划生产时间（天数，整数） ///
   */
  plannedProductionTime: number;

  /**
   * /// 最小起订量（基本单位数量，整数） ///
   */
  minOrderQuantity: number;

  /**
   * /// 状态（字典 logistics_manufacturing_prod_status；1=进行中 2=已完成） ///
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
 * ProductionOrderUpdate
 * @description 对应后端 TaktProductionOrderUpdateDto
 */
export interface ProductionOrderUpdate extends ProductionOrderCreate {
  /**
   * /// ProductionOrderID（标识要更新的实体） ///
   */
  productionOrderId: string;
}
