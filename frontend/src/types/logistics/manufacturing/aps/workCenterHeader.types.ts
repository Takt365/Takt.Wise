// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：workCenterHeader.types.ts
// 创建时间：2026-11-26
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
import type { WorkCenterLineUpdate } from '@/types/logistics/manufacturing/aps/workCenterLine.types';

/**
 * 工作中心（WC；PlantCode 对齐 TaktCalendar.RelatedPlant）
 * 对应前端 TaktWorkCenterHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 WorkCenterHeader
 * @description 对应后端 TaktWorkCenterHeaderDto
 */
export interface WorkCenterHeader extends CompanyDtoBase {
  /**
   * WorkCenterHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  workCenterHeaderId: string;

  /**
   * 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  workCenterCode: string;

  /**
   * 工作中心描述
   */
  workCenterDescription: string;

  /**
   * 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
   */
  workCenterCategory: string;

  /**
   * 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
   */
  usageCategory: string;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

  /**
   * 工作中心明细列表 （子表：TaktWorkCenterLine）
   */
  lines?: WorkCenterLine[];

}

/**
 * WorkCenterHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 WorkCenterHeaderQuery
 * @description 对应后端 TaktWorkCenterHeaderQueryDto
 */
export interface WorkCenterHeaderQuery extends TaktPagedQuery {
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
   * 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  workCenterCode?: string;

  /**
   * 工作中心描述
   */
  workCenterDescription?: string;

  /**
   * 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
   */
  workCenterCategory?: string;

  /**
   * 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
   */
  usageCategory?: string;

  /**
   * 有效起始日（范围查询-开始）
   */
  validFromStart?: string;

  /**
   * 有效起始日（范围查询-结束）
   */
  validFromEnd?: string;

  /**
   * 有效截止日（范围查询-开始）
   */
  validToStart?: string;

  /**
   * 有效截止日（范围查询-结束）
   */
  validToEnd?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus?: number;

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
 * 创建WorkCenterHeader DTO
 * 对应前端 WorkCenterHeaderCreate
 * @description 对应后端 TaktWorkCenterHeaderCreateDto
 */
export interface WorkCenterHeaderCreate {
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
   * 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  workCenterCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 工作中心描述
   */
  workCenterDescription: string;

  /**
   * 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
   */
  workCenterCategory: string;

  /**
   * 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
   */
  usageCategory: string;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: WorkCenterLineCreate[];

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
 * 更新WorkCenterHeader DTO
 * 继承 TaktWorkCenterHeaderCreateDto，添加 WorkCenterHeaderId 字段
 * 对应前端 WorkCenterHeaderUpdate
 * @description 对应后端 TaktWorkCenterHeaderUpdateDto
 */
export interface WorkCenterHeaderUpdate extends WorkCenterHeaderCreate {
  /**
   * WorkCenterHeaderID（标识要更新的实体）
   */
  workCenterHeaderId: string;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: WorkCenterLineUpdate[];

}

/**
 * WorkCenterHeader 状态更新 DTO
 * 对应前端 WorkCenterHeaderStatus
 * @description 对应后端 TaktWorkCenterHeaderStatusDto
 */
export interface WorkCenterHeaderStatus {
  /**
   * WorkCenterHeaderID
   */
  workCenterHeaderId: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

}

/**
 * WorkCenterHeader 导入模板行 DTO
 * 对应前端 WorkCenterHeaderTemplate
 * @description 对应后端 TaktWorkCenterHeaderTemplateDto
 */
export interface WorkCenterHeaderTemplate {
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
   * 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  workCenterCode?: string;

  /**
   * 工作中心描述
   */
  workCenterDescription?: string;

  /**
   * 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
   */
  workCenterCategory?: string;

  /**
   * 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
   */
  usageCategory?: string;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日
   */
  validTo?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus?: number;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: WorkCenterLineCreate[];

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
 * WorkCenterHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 WorkCenterHeaderImport
 * @description 对应后端 TaktWorkCenterHeaderImportDto
 */
export interface WorkCenterHeaderImport {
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
   * 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  workCenterCode?: string;

  /**
   * 工作中心描述
   */
  workCenterDescription?: string;

  /**
   * 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
   */
  workCenterCategory?: string;

  /**
   * 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
   */
  usageCategory?: string;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日
   */
  validTo?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus?: number;

  /**
   * 工作中心明细列表（子表，级联保存）
   */
  lines?: WorkCenterLineCreate[];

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
 * WorkCenterHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 WorkCenterHeaderExport
 * @description 对应后端 TaktWorkCenterHeaderExportDto
 */
export interface WorkCenterHeaderExport {
  /**
   * WorkCenterHeaderID
   */
  workCenterHeaderId: string;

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
   * 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
   */
  workCenterCode: string;

  /**
   * 工作中心描述
   */
  workCenterDescription: string;

  /**
   * 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
   */
  workCenterCategory: string;

  /**
   * 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
   */
  usageCategory: string;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日
   */
  validTo: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  workCenterStatus: number;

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

