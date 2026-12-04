// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mrp
// 文件名称：productionPlanHeader.types.ts
// 创建时间：2026-07-13
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mrp 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt生产计划实体（公司级；MRP 运算产出自制件计划，非 MPS 上游）
 * 对应前端 TaktProductionPlanHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 ProductionPlanHeader
 * @description 对应后端 TaktProductionPlanHeaderDto
 */
export interface ProductionPlanHeader extends ApprovalDtoBase {

  /**
   * 生产计划编码（租户+公司+工厂内业务唯一）
   */
  productionPlanCode?: string;

  /**
   * 来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * 来源 MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId?: string;

  /**
   * 来源销售预测编码（冗余字段，便于查询）
   */
  salesForecastCode?: string;

  /**
   * 计划编制日期
   */
  planDate?: string;

  /**
   * 计划周期开始日期
   */
  planPeriodStart?: string;

  /**
   * 计划周期结束日期
   */
  planPeriodEnd?: string;

  /**
   * 计划人员工ID（关联 TaktEmployeeHeader.Id，选项 TaktEmployeeHeaders/options）
   */
  plannerGroupCode?: string;

  /**
   * 计划人（关联 TaktEmployeeHeader.EmployeeCode，选项 TaktEmployeeHeaders/options，DictValue=EmployeeCode）
   */
  planBy?: string;

  /**
   * 计划总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 计划总金额
   */
  totalAmount?: number;

  /**
   * 已转工单/采购数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转工单/采购金额
   */
  convertedAmount?: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  plannedProductionTime?: number;
  minOrderQuantity?: number;
  planStatus?: number;

  /**
   * 转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 生产计划明细列表（主子表关系）（子表，级联保存）
   */
  items?: ProductionPlanLineCreate[];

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
 * ProductionPlanHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ProductionPlanHeaderExport
 * @description 对应后端 TaktProductionPlanHeaderExportDto
 */
export interface ProductionPlanHeaderExport {
  /**
   * ProductionPlanHeaderID
   */
  productionPlanHeaderId: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 生产计划编码（租户+公司+工厂内业务唯一）
   */
  productionPlanCode: string;

  /**
   * 来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * 来源 MRP 编码（冗余）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId?: string;

  /**
   * 来源销售预测编码（冗余字段，便于查询）
   */
  salesForecastCode?: string;

  /**
   * 计划编制日期
   */
  planDate: string;

  /**
   * 计划周期开始日期
   */
  planPeriodStart: string;

  /**
   * 计划周期结束日期
   */
  planPeriodEnd: string;

  /**
   * 计划人员工ID（关联 TaktEmployeeHeader.Id，选项 TaktEmployeeHeaders/options）
   */
  plannerGroupCode?: string;

  /**
   * 计划人（关联 TaktEmployeeHeader.EmployeeCode，选项 TaktEmployeeHeaders/options，DictValue=EmployeeCode）
   */
  planBy: string;

  /**
   * 计划总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 计划总金额
   */
  totalAmount: number;

  /**
   * 已转工单/采购数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转工单/采购金额
   */
  convertedAmount: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

  /**
   * 转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 计划说明
   */
  planDescription?: string;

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
 * ProductionPlanHeaderQuery
 * @description 对应后端 TaktProductionPlanHeaderQueryDto
 */
export interface ProductionPlanHeaderQuery extends TaktPagedQuery {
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
   * /// 生产计划编码（租户+公司+工厂内业务唯一） ///
   */
  productionPlanCode?: string;

  /**
   * /// 来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题） ///
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * /// 来源 MRP 编码（冗余） ///
   */
  materialRequirementsPlanningCode?: string;

  /**
   * /// 来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题） ///
   */
  salesForecastHeaderId?: string;

  /**
   * /// 来源销售预测编码（冗余：按对应 Id 取主数据名称联动） ///
   */
  salesForecastCode?: string;

  /**
   * /// 计划编制日期（范围查询-开始） ///
   */
  planDateStart?: string;

  /**
   * /// 计划编制日期（范围查询-结束） ///
   */
  planDateEnd?: string;

  /**
   * /// 计划周期开始日期（范围查询-开始） ///
   */
  planPeriodStartStart?: string;

  /**
   * /// 计划周期开始日期（范围查询-结束） ///
   */
  planPeriodStartEnd?: string;

  /**
   * /// 计划周期结束日期（范围查询-开始） ///
   */
  planPeriodEndStart?: string;

  /**
   * /// 计划周期结束日期（范围查询-结束） ///
   */
  planPeriodEndEnd?: string;

  /**
   * /// 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode） ///
   */
  plannerGroupCode?: string;

  /**
   * /// 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动） ///
   */
  plannerGroupName?: string;

  /**
   * /// 计划总数量（基本单位数量） ///
   */
  totalQuantity?: number;

  /**
   * /// 计划总金额 ///
   */
  totalAmount?: number;

  /**
   * /// 已转工单/采购数量（基本单位数量） ///
   */
  convertedQuantity?: number;

  /**
   * /// 已转工单/采购金额 ///
   */
  convertedAmount?: number;

  /**
   * /// 计划生产时间（天数，整数） ///
   */
  plannedProductionTime?: number;

  /**
   * /// 最小起订量（基本单位数量） ///
   */
  minOrderQuantity?: number;

  /**
   * /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定） ///
   */
  planStatus?: number;

  /**
   * /// 转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换） ///
   */
  convertedStatus?: number;

  /**
   * /// 计划说明 ///
   */
  planDescription?: string;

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
 * ProductionPlanHeaderCreate
 * @description 对应后端 TaktProductionPlanHeaderCreateDto
 */
export interface ProductionPlanHeaderCreate {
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
   * /// 生产计划编码（租户+公司+工厂内业务唯一） ///
   */
  productionPlanCode: string;

  /**
   * /// 来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题） ///
   */
  materialRequirementsPlanningHeaderId?: string;

  /**
   * /// 来源 MRP 编码（冗余） ///
   */
  materialRequirementsPlanningCode?: string;

  /**
   * /// 来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题） ///
   */
  salesForecastHeaderId?: string;

  /**
   * /// 来源销售预测编码（冗余：按对应 Id 取主数据名称联动） ///
   */
  salesForecastCode?: string;

  /**
   * /// 计划编制日期 ///
   */
  planDate: string;

  /**
   * /// 计划周期开始日期 ///
   */
  planPeriodStart: string;

  /**
   * /// 计划周期结束日期 ///
   */
  planPeriodEnd: string;

  /**
   * /// 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode） ///
   */
  plannerGroupCode?: string;

  /**
   * /// 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动） ///
   */
  plannerGroupName?: string;

  /**
   * /// 计划总数量（基本单位数量） ///
   */
  totalQuantity: number;

  /**
   * /// 计划总金额 ///
   */
  totalAmount: number;

  /**
   * /// 已转工单/采购数量（基本单位数量） ///
   */
  convertedQuantity: number;

  /**
   * /// 已转工单/采购金额 ///
   */
  convertedAmount: number;

  /**
   * /// 计划生产时间（天数，整数） ///
   */
  plannedProductionTime: number;

  /**
   * /// 最小起订量（基本单位数量，整数） ///
   */
  minOrderQuantity: number;

  /**
   * /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定） ///
   */
  planStatus: number;

  /**
   * /// 转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换） ///
   */
  convertedStatus: number;

  /**
   * /// 计划说明 ///
   */
  planDescription?: string;

  /**
   * /// 生产计划明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: ProductionPlanLineCreate[];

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
 * ProductionPlanHeaderUpdate
 * @description 对应后端 TaktProductionPlanHeaderUpdateDto
 */
export interface ProductionPlanHeaderUpdate extends ProductionPlanHeaderCreate {
  /**
   * /// ProductionPlanHeaderID（标识要更新的实体） ///
   */
  productionPlanHeaderId: string;

  /**
   * /// 生产计划明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: ProductionPlanLineUpdate[];
}
