// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：productionDispatch.types.ts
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
 * 生产派工单（Prod_Order → Dispatch → MES 报工）
 * 对应前端 TaktProductionDispatchDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ProductionDispatch
 * @description 对应后端 TaktProductionDispatchDto
 */
export interface ProductionDispatch extends CompanyDtoBase {

  /**
   * 派工单编码
   */
  dispatchCode?: string;

  /**
   * 生产工单 ID（关联 TaktProductionOrder.Id，选项 TaktProductionOrders/options）
   */
  productionOrderId?: string;

  /**
   * 工单号（关联 TaktProductionOrder.ProdOrderCode，冗余）
   */
  prodOrderCode?: string;

  /**
   * APS 工序排程 ID（关联 TaktApsOperation.Id，选项 TaktApsOperations/options）
   */
  apsOperationId?: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 工序编码
   */
  processCode?: string;

  /**
   * 派工数量
   */
  dispatchQuantity?: number;

  /**
   * 计划开始时间
   */
  plannedStartTime?: string;

  /**
   * 计划结束时间
   */
  plannedEndTime?: string;

  /**
   * 派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消）
   */
  dispatchStatus?: number;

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
 * ProductionDispatch 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ProductionDispatchExport
 * @description 对应后端 TaktProductionDispatchExportDto
 */
export interface ProductionDispatchExport {
  /**
   * ProductionDispatchID
   */
  productionDispatchId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 派工单编码
   */
  dispatchCode: string;

  /**
   * 生产工单 ID（关联 TaktProductionOrder.Id，选项 TaktProductionOrders/options）
   */
  productionOrderId: string;

  /**
   * 工单号（关联 TaktProductionOrder.ProdOrderCode，冗余）
   */
  prodOrderCode: string;

  /**
   * APS 工序排程 ID（关联 TaktApsOperation.Id，选项 TaktApsOperations/options）
   */
  apsOperationId?: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 工序编码
   */
  processCode?: string;

  /**
   * 派工数量
   */
  dispatchQuantity: number;

  /**
   * 计划开始时间
   */
  plannedStartTime?: string;

  /**
   * 计划结束时间
   */
  plannedEndTime?: string;

  /**
   * 派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消）
   */
  dispatchStatus: number;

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
 * ProductionDispatchQuery
 * @description 对应后端 TaktProductionDispatchQueryDto
 */
export interface ProductionDispatchQuery extends TaktPagedQuery {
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
   * /// 派工单编码 ///
   */
  dispatchCode?: string;

  /**
   * /// 生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id） ///
   */
  productionOrderId?: string;

  /**
   * /// 工单号（关联 TaktProductionOrder.ProdOrderCode，冗余） ///
   */
  prodOrderCode?: string;

  /**
   * /// APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id） ///
   */
  apsOperationId?: string;

  /**
   * /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode） ///
   */
  workCenterCode?: string;

  /**
   * /// 工序编码 ///
   */
  processCode?: string;

  /**
   * /// 派工数量 ///
   */
  dispatchQuantity?: number;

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
   * /// 派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消） ///
   */
  dispatchStatus?: number;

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
 * ProductionDispatchCreate
 * @description 对应后端 TaktProductionDispatchCreateDto
 */
export interface ProductionDispatchCreate {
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
   * /// 派工单编码 ///
   */
  dispatchCode: string;

  /**
   * /// 生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id） ///
   */
  productionOrderId: string;

  /**
   * /// 工单号（关联 TaktProductionOrder.ProdOrderCode，冗余） ///
   */
  prodOrderCode: string;

  /**
   * /// APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id） ///
   */
  apsOperationId?: string;

  /**
   * /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode） ///
   */
  workCenterCode?: string;

  /**
   * /// 工序编码 ///
   */
  processCode?: string;

  /**
   * /// 派工数量 ///
   */
  dispatchQuantity: number;

  /**
   * /// 计划开始时间 ///
   */
  plannedStartTime?: string;

  /**
   * /// 计划结束时间 ///
   */
  plannedEndTime?: string;

  /**
   * /// 派工状态（字典 production_dispatch_status；0=待执行，1=执行中，2=已完成，3=已取消） ///
   */
  dispatchStatus: number;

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
 * ProductionDispatchUpdate
 * @description 对应后端 TaktProductionDispatchUpdateDto
 */
export interface ProductionDispatchUpdate extends ProductionDispatchCreate {
  /**
   * /// ProductionDispatchID（标识要更新的实体） ///
   */
  productionDispatchId: string;
}
