// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mds
// 文件名称：masterDemandScheduleHeader.types.ts
// 创建时间：2026-07-13
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mds 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 主需求计划 MDS 头表（公司级；承接销售订单与预测，下推 MPS）
 * 对应前端 TaktMasterDemandScheduleHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 MasterDemandScheduleHeader
 * @description 对应后端 TaktMasterDemandScheduleHeaderDto
 */
export interface MasterDemandScheduleHeader extends ApprovalDtoBase {

  /**
   * MDS 编码（租户+公司+工厂内业务唯一）
   */
  mdsCode?: string;

  /**
   * 计划周期开始
   */
  planPeriodStart?: string;

  /**
   * 计划周期结束
   */
  planPeriodEnd?: string;

  /**
   * 时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月）
   */
  bucketType?: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  scheduleStatus?: number;

  /**
   * MDS 明细行（按物料与时间桶）（子表，级联保存）
   */
  lines?: MasterDemandScheduleLineCreate[];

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
 * MasterDemandScheduleHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MasterDemandScheduleHeaderExport
 * @description 对应后端 TaktMasterDemandScheduleHeaderExportDto
 */
export interface MasterDemandScheduleHeaderExport {
  /**
   * MasterDemandScheduleHeaderID
   */
  masterDemandScheduleHeaderId: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * MDS 编码（租户+公司+工厂内业务唯一）
   */
  mdsCode: string;

  /**
   * 计划周期开始
   */
  planPeriodStart: string;

  /**
   * 计划周期结束
   */
  planPeriodEnd: string;

  /**
   * 时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月）
   */
  bucketType: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  scheduleStatus: number;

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
 * MasterDemandScheduleHeaderQuery
 * @description 对应后端 TaktMasterDemandScheduleHeaderQueryDto
 */
export interface MasterDemandScheduleHeaderQuery extends TaktPagedQuery {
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
   * /// MDS 编码（租户+公司+工厂内业务唯一） ///
   */
  mdsCode?: string;

  /**
   * /// 计划周期开始（范围查询-开始） ///
   */
  planPeriodStartStart?: string;

  /**
   * /// 计划周期开始（范围查询-结束） ///
   */
  planPeriodStartEnd?: string;

  /**
   * /// 计划周期结束（范围查询-开始） ///
   */
  planPeriodEndStart?: string;

  /**
   * /// 计划周期结束（范围查询-结束） ///
   */
  planPeriodEndEnd?: string;

  /**
   * /// 时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月） ///
   */
  bucketType?: number;

  /**
   * /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定） ///
   */
  scheduleStatus?: number;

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
 * MasterDemandScheduleHeaderCreate
 * @description 对应后端 TaktMasterDemandScheduleHeaderCreateDto
 */
export interface MasterDemandScheduleHeaderCreate {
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
   * /// MDS 编码（租户+公司+工厂内业务唯一） ///
   */
  mdsCode: string;

  /**
   * /// 计划周期开始 ///
   */
  planPeriodStart: string;

  /**
   * /// 计划周期结束 ///
   */
  planPeriodEnd: string;

  /**
   * /// 时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月） ///
   */
  bucketType: number;

  /**
   * /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定） ///
   */
  scheduleStatus: number;

  /**
   * /// MDS 明细行（按物料与时间桶）（子表，级联保存） ///
   */
  lines?: MasterDemandScheduleLineCreate[];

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
 * MasterDemandScheduleHeaderUpdate
 * @description 对应后端 TaktMasterDemandScheduleHeaderUpdateDto
 */
export interface MasterDemandScheduleHeaderUpdate extends MasterDemandScheduleHeaderCreate {
  /**
   * /// MasterDemandScheduleHeaderID（标识要更新的实体） ///
   */
  masterDemandScheduleHeaderId: string;

  /**
   * /// MDS 明细行（按物料与时间桶）（子表，级联保存） ///
   */
  lines?: MasterDemandScheduleLineUpdate[];
}
