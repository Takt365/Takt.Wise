// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/bom
// 文件名称：standardOperationTime.types.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/bom 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 标准工时实体
 * 对应前端 TaktStandardOperationTimeDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 StandardOperationTime
 * @description 对应后端 TaktStandardOperationTimeDto
 */
export interface StandardOperationTime extends ApprovalDtoBase {

  /**
   * 物料编码（选项 TaktGeneralMaterials/options）
   */
  materialCode?: string;

  /**
   * 工作中心（选项 TaktWorkCenterHeaders/options，按工厂 ExtValue 过滤）
   */
  workCenter?: string;

  /**
   * 工序描述
   */
  operationDesc?: string;

  /**
   * 标准工时（分钟）
   */
  standardMinutes?: number;

  /**
   * 工时单位（字典 logistics_manufacturing_time_unit，默认 MIN）
   */
  timeUnit?: string;

  /**
   * 标准点数
   */
  standardShorts?: number;

  /**
   * 点数单位（字典 logistics_manufacturing_points_unit，默认 SHORT）
   */
  pointsUnit?: string;

  /**
   * 点数转分钟汇率（decimal，精度 3 位小数；可选值参见字典 logistics_manufacturing_points_to_minutes_rate：普通=1，AI=0.028，SMT=0.045）
   */
  pointsToMinutesRate?: number;

  /**
   * 转换后标准工时（分钟）
   */
  convertedMinutes?: number;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日
   */
  validTo?: string;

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
 * StandardOperationTime 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 StandardOperationTimeExport
 * @description 对应后端 TaktStandardOperationTimeExportDto
 */
export interface StandardOperationTimeExport {
  /**
   * StandardOperationTimeID
   */
  standardOperationTimeId: string;

  /**
   * 工厂代码（选项 TaktPlants/options）
   */
  plantCode: string;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options）
   */
  materialCode: string;

  /**
   * 工作中心（选项 TaktWorkCenterHeaders/options，按工厂 ExtValue 过滤）
   */
  workCenter: string;

  /**
   * 工序描述
   */
  operationDesc?: string;

  /**
   * 标准工时（分钟）
   */
  standardMinutes: number;

  /**
   * 工时单位（字典 logistics_manufacturing_time_unit，默认 MIN）
   */
  timeUnit: string;

  /**
   * 标准点数
   */
  standardShorts: number;

  /**
   * 点数单位（字典 logistics_manufacturing_points_unit，默认 SHORT）
   */
  pointsUnit: string;

  /**
   * 点数转分钟汇率（decimal，精度 3 位小数；可选值参见字典 logistics_manufacturing_points_to_minutes_rate：普通=1，AI=0.028，SMT=0.045）
   */
  pointsToMinutesRate: number;

  /**
   * 转换后标准工时（分钟）
   */
  convertedMinutes: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo?: string;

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
 * StandardOperationTimeQuery
 * @description 对应后端 TaktStandardOperationTimeQueryDto
 */
export interface StandardOperationTimeQuery extends TaktPagedQuery {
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
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode?: string;

  /**
   * /// 工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode，ExtValue=PlantCode） ///
   */
  workCenter?: string;

  /**
   * /// 工序描述 ///
   */
  operationDesc?: string;

  /**
   * /// 标准工时（分钟） ///
   */
  standardMinutes?: number;

  /**
   * /// 工时单位（字典 logistics_manufacturing_time_unit；默认 MIN） ///
   */
  timeUnit?: string;

  /**
   * /// 标准点数 ///
   */
  standardShorts?: number;

  /**
   * /// 点数单位（字典 logistics_manufacturing_points_unit；默认 SHORT） ///
   */
  pointsUnit?: string;

  /**
   * /// 点数转分钟汇率（decimal，精度 3 位小数；可选值参见字典 logistics_manufacturing_points_to_minutes_rate：普通=1，AI=0.028，SMT=0.045） ///
   */
  pointsToMinutesRate?: number;

  /**
   * /// 转换后标准工时（分钟） ///
   */
  convertedMinutes?: number;

  /**
   * /// 有效起始日（范围查询-开始） ///
   */
  validFromStart?: string;

  /**
   * /// 有效起始日（范围查询-结束） ///
   */
  validFromEnd?: string;

  /**
   * /// 有效截止日（范围查询-开始） ///
   */
  validToStart?: string;

  /**
   * /// 有效截止日（范围查询-结束） ///
   */
  validToEnd?: string;

  /**
   * /// 审批状态（字典 sys_approval_status；与 TaktApprovalEntityBase.ApprovalStatus 一致） ///
   */
  approvalStatus?: number;

  /**
   * /// 发起人ID ///
   */
  initiatorId?: string;

  /**
   * /// 发起时间（范围查询-开始） ///
   */
  initiatedAtStart?: string;

  /**
   * /// 发起时间（范围查询-结束） ///
   */
  initiatedAtEnd?: string;

  /**
   * /// 最终审批人ID ///
   */
  approvedBy?: string;

  /**
   * /// 最终审批时间（范围查询-开始） ///
   */
  approvedAtStart?: string;

  /**
   * /// 最终审批时间（范围查询-结束） ///
   */
  approvedAtEnd?: string;

  /**
   * /// 流程实例 ID ///
   */
  flowInstanceId?: string;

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
 * StandardOperationTimeCreate
 * @description 对应后端 TaktStandardOperationTimeCreateDto
 */
export interface StandardOperationTimeCreate {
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
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode: string;

  /**
   * /// 工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode，ExtValue=PlantCode） ///
   */
  workCenter: string;

  /**
   * /// 工序描述 ///
   */
  operationDesc?: string;

  /**
   * /// 标准工时（分钟） ///
   */
  standardMinutes: number;

  /**
   * /// 工时单位（字典 logistics_manufacturing_time_unit；默认 MIN） ///
   */
  timeUnit: string;

  /**
   * /// 标准点数 ///
   */
  standardShorts: number;

  /**
   * /// 点数单位（字典 logistics_manufacturing_points_unit；默认 SHORT） ///
   */
  pointsUnit: string;

  /**
   * /// 点数转分钟汇率（decimal，精度 3 位小数；可选值参见字典 logistics_manufacturing_points_to_minutes_rate：普通=1，AI=0.028，SMT=0.045） ///
   */
  pointsToMinutesRate: number;

  /**
   * /// 转换后标准工时（分钟） ///
   */
  convertedMinutes: number;

  /**
   * /// 有效起始日 ///
   */
  validFrom: string;

  /**
   * /// 有效截止日 ///
   */
  validTo?: string;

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
 * StandardOperationTimeUpdate
 * @description 对应后端 TaktStandardOperationTimeUpdateDto
 */
export interface StandardOperationTimeUpdate extends StandardOperationTimeCreate {
  /**
   * /// StandardOperationTimeID（标识要更新的实体） ///
   */
  standardOperationTimeId: string;
}
