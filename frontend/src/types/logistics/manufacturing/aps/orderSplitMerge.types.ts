// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：orderSplitMerge.types.ts
// 创建时间：2026-11-25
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
 * APS 订单拆分与合并（公司+工厂级；拆分/合并操作履历）
 * 对应前端 TaktApsOrderSplitMergeDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ApsOrderSplitMerge
 * @description 对应后端 TaktApsOrderSplitMergeDto
 */
export interface ApsOrderSplitMerge extends CompanyDtoBase {
  /**
   * ApsOrderSplitMergeID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  apsOrderSplitMergeId: string;

  /**
   * 拆分合并编码（租户+公司+工厂内业务唯一）
   */
  splitMergeCode: string;

  /**
   * 动作类型（0=拆分 1=合并）
   */
  actionType: number;

  /**
   * 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
   */
  sourceApsOrderCode: string;

  /**
   * 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
   */
  resultApsOrderCodeGroup?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 来源数量
   */
  sourceQuantity: number;

  /**
   * 结果数量合计
   */
  resultQuantity: number;

  /**
   * 动作时间
   */
  actionAt: string;

  /**
   * 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  operatorEmployeeName?: string;

  /**
   * 动作原因
   */
  actionReason?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  splitMergeStatus: number;

}

/**
 * ApsOrderSplitMerge 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 ApsOrderSplitMergeQuery
 * @description 对应后端 TaktApsOrderSplitMergeQueryDto
 */
export interface ApsOrderSplitMergeQuery extends TaktPagedQuery {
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
   * 拆分合并编码（租户+公司+工厂内业务唯一）
   */
  splitMergeCode?: string;

  /**
   * 动作类型（0=拆分 1=合并）
   */
  actionType?: number;

  /**
   * 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
   */
  sourceApsOrderCode?: string;

  /**
   * 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
   */
  resultApsOrderCodeGroup?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 来源数量
   */
  sourceQuantity?: number;

  /**
   * 结果数量合计
   */
  resultQuantity?: number;

  /**
   * 动作时间（范围查询-开始）
   */
  actionAtStart?: string;

  /**
   * 动作时间（范围查询-结束）
   */
  actionAtEnd?: string;

  /**
   * 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  operatorEmployeeName?: string;

  /**
   * 动作原因
   */
  actionReason?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  splitMergeStatus?: number;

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
 * 创建ApsOrderSplitMerge DTO
 * 对应前端 ApsOrderSplitMergeCreate
 * @description 对应后端 TaktApsOrderSplitMergeCreateDto
 */
export interface ApsOrderSplitMergeCreate {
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
   * 拆分合并编码（租户+公司+工厂内业务唯一）
   */
  splitMergeCode: string;

  /**
   * 动作类型（0=拆分 1=合并）
   */
  actionType: number;

  /**
   * 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
   */
  sourceApsOrderCode: string;

  /**
   * 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
   */
  resultApsOrderCodeGroup?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 来源数量
   */
  sourceQuantity: number;

  /**
   * 结果数量合计
   */
  resultQuantity: number;

  /**
   * 动作时间
   */
  actionAt: string;

  /**
   * 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  operatorEmployeeName?: string;

  /**
   * 动作原因
   */
  actionReason?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  splitMergeStatus: number;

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
 * 更新ApsOrderSplitMerge DTO
 * 继承 TaktApsOrderSplitMergeCreateDto，添加 ApsOrderSplitMergeId 字段
 * 对应前端 ApsOrderSplitMergeUpdate
 * @description 对应后端 TaktApsOrderSplitMergeUpdateDto
 */
export interface ApsOrderSplitMergeUpdate extends ApsOrderSplitMergeCreate {
  /**
   * ApsOrderSplitMergeID（标识要更新的实体）
   */
  apsOrderSplitMergeId: string;

}

/**
 * ApsOrderSplitMerge 状态更新 DTO
 * 对应前端 ApsOrderSplitMergeStatus
 * @description 对应后端 TaktApsOrderSplitMergeStatusDto
 */
export interface ApsOrderSplitMergeStatus {
  /**
   * ApsOrderSplitMergeID
   */
  apsOrderSplitMergeId: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  splitMergeStatus: number;

}

/**
 * ApsOrderSplitMerge 导入模板行 DTO
 * 对应前端 ApsOrderSplitMergeTemplate
 * @description 对应后端 TaktApsOrderSplitMergeTemplateDto
 */
export interface ApsOrderSplitMergeTemplate {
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
   * 拆分合并编码（租户+公司+工厂内业务唯一）
   */
  splitMergeCode?: string;

  /**
   * 动作类型（0=拆分 1=合并）
   */
  actionType?: number;

  /**
   * 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
   */
  sourceApsOrderCode?: string;

  /**
   * 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
   */
  resultApsOrderCodeGroup?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 来源数量
   */
  sourceQuantity?: number;

  /**
   * 结果数量合计
   */
  resultQuantity?: number;

  /**
   * 动作时间
   */
  actionAt?: string;

  /**
   * 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  operatorEmployeeName?: string;

  /**
   * 动作原因
   */
  actionReason?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  splitMergeStatus?: number;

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
 * ApsOrderSplitMerge 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 ApsOrderSplitMergeImport
 * @description 对应后端 TaktApsOrderSplitMergeImportDto
 */
export interface ApsOrderSplitMergeImport {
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
   * 拆分合并编码（租户+公司+工厂内业务唯一）
   */
  splitMergeCode?: string;

  /**
   * 动作类型（0=拆分 1=合并）
   */
  actionType?: number;

  /**
   * 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
   */
  sourceApsOrderCode?: string;

  /**
   * 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
   */
  resultApsOrderCodeGroup?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 来源数量
   */
  sourceQuantity?: number;

  /**
   * 结果数量合计
   */
  resultQuantity?: number;

  /**
   * 动作时间
   */
  actionAt?: string;

  /**
   * 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  operatorEmployeeName?: string;

  /**
   * 动作原因
   */
  actionReason?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  splitMergeStatus?: number;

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
 * ApsOrderSplitMerge 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ApsOrderSplitMergeExport
 * @description 对应后端 TaktApsOrderSplitMergeExportDto
 */
export interface ApsOrderSplitMergeExport {
  /**
   * ApsOrderSplitMergeID
   */
  apsOrderSplitMergeId: string;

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
   * 拆分合并编码（租户+公司+工厂内业务唯一）
   */
  splitMergeCode: string;

  /**
   * 动作类型（0=拆分 1=合并）
   */
  actionType: number;

  /**
   * 来源 APS 订单编码（选项 TaktApsOrders/options；DictValue=ApsOrderCode）
   */
  sourceApsOrderCode: string;

  /**
   * 结果 APS 订单编码组（拆分多单或合并目标；分号分隔；nvarchar Length=-1）
   */
  resultApsOrderCodeGroup?: string;

  /**
   * 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 来源数量
   */
  sourceQuantity: number;

  /**
   * 结果数量合计
   */
  resultQuantity: number;

  /**
   * 动作时间
   */
  actionAt: string;

  /**
   * 操作人姓名（冗余：按操作人取 TaktEmployeeHeader.EmployeeName 联动）
   */
  operatorEmployeeName?: string;

  /**
   * 动作原因
   */
  actionReason?: string;

  /**
   * 结果说明
   */
  resultMessage?: string;

  /**
   * 状态（字典 sys_normal_disable；0=禁用 1=启用）
   */
  splitMergeStatus: number;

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

