// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mrp
// 文件名称：materialRequirementsPlanningHeader.types.ts
// 创建时间：2026-07-23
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
 * 物料需求计划 MRP 头表（公司级；MPS 下推，产出 TaktPlannedOrder / TaktProductionPlanHeader / TaktPurchasePlanHeader）
 * 对应前端 TaktMaterialRequirementsPlanningHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 MaterialRequirementsPlanningHeader
 * @description 对应后端 TaktMaterialRequirementsPlanningHeaderDto
 */
export interface MaterialRequirementsPlanningHeader extends ApprovalDtoBase {

  /**
   * MRP 编码（租户+公司+工厂内业务唯一）
   */
  materialRequirementsPlanningCode?: string;

  /**
   * 来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id）
   */
  masterProductionScheduleHeaderId?: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 来源 MDS 头表 ID（Demand 层追溯，可选）
   */
  masterDemandScheduleHeaderId?: string;

  /**
   * 来源 MDS 编码（冗余）
   */
  mdsCode?: string;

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
   * 计划人员工ID（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  plannerGroupCode?: string;

  /**
   * 计划人（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode）
   */
  planBy?: string;

  /**
   * 运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败）
   */
  runStatus?: number;

  /**
   * 产出生产计划 ID（运算完成后回写）
   */
  productionPlanHeaderId?: string;

  /**
   * 产出生产计划编码（冗余）
   */
  productionPlanCode?: string;

  /**
   * 产出采购计划 ID（运算完成后回写）
   */
  purchasePlanHeaderId?: string;

  /**
   * 产出采购计划编码（冗余）
   */
  purchasePlanCode?: string;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * MRP 需求明细列表（主子表关系）（子表，级联保存）
   */
  items?: MaterialRequirementsPlanningLineCreate[];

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
 * MaterialRequirementsPlanningHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MaterialRequirementsPlanningHeaderExport
 * @description 对应后端 TaktMaterialRequirementsPlanningHeaderExportDto
 */
export interface MaterialRequirementsPlanningHeaderExport {
  /**
   * MaterialRequirementsPlanningHeaderID
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * MRP 编码（租户+公司+工厂内业务唯一）
   */
  materialRequirementsPlanningCode: string;

  /**
   * 来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id）
   */
  masterProductionScheduleHeaderId?: string;

  /**
   * 来源 MPS 编码（冗余）
   */
  mpsCode?: string;

  /**
   * 来源 MDS 头表 ID（Demand 层追溯，可选）
   */
  masterDemandScheduleHeaderId?: string;

  /**
   * 来源 MDS 编码（冗余）
   */
  mdsCode?: string;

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
   * 计划人员工ID（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  plannerGroupCode?: string;

  /**
   * 计划人（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode）
   */
  planBy: string;

  /**
   * 运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败）
   */
  runStatus: number;

  /**
   * 产出生产计划 ID（运算完成后回写）
   */
  productionPlanHeaderId?: string;

  /**
   * 产出生产计划编码（冗余）
   */
  productionPlanCode?: string;

  /**
   * 产出采购计划 ID（运算完成后回写）
   */
  purchasePlanHeaderId?: string;

  /**
   * 产出采购计划编码（冗余）
   */
  purchasePlanCode?: string;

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
 * MaterialRequirementsPlanningHeaderQuery
 * @description 对应后端 TaktMaterialRequirementsPlanningHeaderQueryDto
 */
export interface MaterialRequirementsPlanningHeaderQuery extends TaktPagedQuery {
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
   * /// MRP 编码（租户+公司+工厂内业务唯一） ///
   */
  materialRequirementsPlanningCode?: string;

  /**
   * /// 来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id） ///
   */
  masterProductionScheduleHeaderId?: string;

  /**
   * /// 来源 MPS 编码（冗余） ///
   */
  mpsCode?: string;

  /**
   * /// 来源 MDS 头表 ID（Demand 层追溯，可选） ///
   */
  masterDemandScheduleHeaderId?: string;

  /**
   * /// 来源 MDS 编码（冗余） ///
   */
  mdsCode?: string;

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
   * /// 运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败） ///
   */
  runStatus?: number;

  /**
   * /// 产出生产计划 ID（运算完成后回写） ///
   */
  productionPlanHeaderId?: string;

  /**
   * /// 产出生产计划编码（冗余） ///
   */
  productionPlanCode?: string;

  /**
   * /// 产出采购计划 ID（运算完成后回写） ///
   */
  purchasePlanHeaderId?: string;

  /**
   * /// 产出采购计划编码（冗余） ///
   */
  purchasePlanCode?: string;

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
 * MaterialRequirementsPlanningHeaderCreate
 * @description 对应后端 TaktMaterialRequirementsPlanningHeaderCreateDto
 */
export interface MaterialRequirementsPlanningHeaderCreate {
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
   * /// MRP 编码（租户+公司+工厂内业务唯一） ///
   */
  materialRequirementsPlanningCode: string;

  /**
   * /// 来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id） ///
   */
  masterProductionScheduleHeaderId?: string;

  /**
   * /// 来源 MPS 编码（冗余） ///
   */
  mpsCode?: string;

  /**
   * /// 来源 MDS 头表 ID（Demand 层追溯，可选） ///
   */
  masterDemandScheduleHeaderId?: string;

  /**
   * /// 来源 MDS 编码（冗余） ///
   */
  mdsCode?: string;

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
   * /// 运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败） ///
   */
  runStatus: number;

  /**
   * /// 产出生产计划 ID（运算完成后回写） ///
   */
  productionPlanHeaderId?: string;

  /**
   * /// 产出生产计划编码（冗余） ///
   */
  productionPlanCode?: string;

  /**
   * /// 产出采购计划 ID（运算完成后回写） ///
   */
  purchasePlanHeaderId?: string;

  /**
   * /// 产出采购计划编码（冗余） ///
   */
  purchasePlanCode?: string;

  /**
   * /// 计划说明 ///
   */
  planDescription?: string;

  /**
   * /// MRP 需求明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: MaterialRequirementsPlanningLineCreate[];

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
 * MaterialRequirementsPlanningHeaderUpdate
 * @description 对应后端 TaktMaterialRequirementsPlanningHeaderUpdateDto
 */
export interface MaterialRequirementsPlanningHeaderUpdate extends MaterialRequirementsPlanningHeaderCreate {
  /**
   * /// MaterialRequirementsPlanningHeaderID（标识要更新的实体） ///
   */
  materialRequirementsPlanningHeaderId: string;

  /**
   * /// MRP 需求明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: MaterialRequirementsPlanningLineUpdate[];
}
