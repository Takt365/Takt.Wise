// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：inventoryProvisionHeader.types.ts
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/financial 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { InventoryProvisionLineUpdate } from '@/types/accounting/financial/inventoryProvisionLine.types';

/**
 * 存货跌价准备计提单据主表（国际通用 IAS 2 Inventories / 中国 CAS《企业会计准则第1号——存货》： 资产负债表日按成本与可变现净值孰低计量；成本高于可变现净值时计提跌价准备； IFRS/CAS 允许在原计提范围内转回；审批态与 ApprovalStatus 对齐）
 * 对应前端 TaktInventoryProvisionHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 InventoryProvisionHeader
 * @description 对应后端 TaktInventoryProvisionHeaderDto
 */
export interface InventoryProvisionHeader extends ApprovalDtoBase {
  /**
   * InventoryProvisionHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  inventoryProvisionHeaderId: string;

  /**
   * 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
   */
  inventoryProvisionCode: string;

  /**
   * 跌价准备标题
   */
  inventoryProvisionTitle: string;

  /**
   * 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
   */
  periodCode: string;

  /**
   * 计提日期（资产负债表日 / 跌价准备确认日）
   */
  provisionDate: string;

  /**
   * 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
   */
  measurementBasis: number;

  /**
   * 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
   */
  provisionScope: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode: string;

  /**
   * 存货成本金额合计（明细 ExtendedCost 汇总）
   */
  totalExtendedCost: number;

  /**
   * 库龄跌价准备合计（明细 AgingReserve 汇总）
   */
  totalAgingReserve: number;

  /**
   * 可变现净值跌价准备合计（明细 NrvReserve 汇总）
   */
  totalNrvReserve: number;

  /**
   * 最终跌价准备合计（明细 FinalReserve 汇总）
   */
  totalFinalReserve: number;

  /**
   * 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
   */
  totalAdjustmentsReserve: number;

  /**
   * B类跌价准备合计（明细 BStockReserve 汇总）
   */
  totalBStockReserve: number;

  /**
   * C类跌价准备合计（明细 CStockReserve 汇总）
   */
  totalCStockReserve: number;

  /**
   * 跌价准备合计（明细 TotalReserve 汇总）
   */
  totalReserve: number;

  /**
   * 现有跌价准备合计（明细 CurrentReserve 汇总）
   */
  totalCurrentReserve: number;

  /**
   * 应补提跌价准备合计（明细 AddReserveRequired 汇总）
   */
  totalAddReserveRequired: number;

  /**
   * 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  inventoryProvisionStatus: number;

  /**
   * 存货跌价准备明细列表（主子表关系） （子表：TaktInventoryProvisionLine）
   */
  lines?: InventoryProvisionLine[];

}

/**
 * InventoryProvisionHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 InventoryProvisionHeaderQuery
 * @description 对应后端 TaktInventoryProvisionHeaderQueryDto
 */
export interface InventoryProvisionHeaderQuery extends TaktPagedQuery {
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
   * 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
   */
  inventoryProvisionCode?: string;

  /**
   * 跌价准备标题
   */
  inventoryProvisionTitle?: string;

  /**
   * 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
   */
  periodCode?: string;

  /**
   * 计提日期（资产负债表日 / 跌价准备确认日）（范围查询-开始）
   */
  provisionDateStart?: string;

  /**
   * 计提日期（资产负债表日 / 跌价准备确认日）（范围查询-结束）
   */
  provisionDateEnd?: string;

  /**
   * 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
   */
  measurementBasis?: number;

  /**
   * 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
   */
  provisionScope?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode?: string;

  /**
   * 存货成本金额合计（明细 ExtendedCost 汇总）
   */
  totalExtendedCost?: number;

  /**
   * 库龄跌价准备合计（明细 AgingReserve 汇总）
   */
  totalAgingReserve?: number;

  /**
   * 可变现净值跌价准备合计（明细 NrvReserve 汇总）
   */
  totalNrvReserve?: number;

  /**
   * 最终跌价准备合计（明细 FinalReserve 汇总）
   */
  totalFinalReserve?: number;

  /**
   * 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
   */
  totalAdjustmentsReserve?: number;

  /**
   * B类跌价准备合计（明细 BStockReserve 汇总）
   */
  totalBStockReserve?: number;

  /**
   * C类跌价准备合计（明细 CStockReserve 汇总）
   */
  totalCStockReserve?: number;

  /**
   * 跌价准备合计（明细 TotalReserve 汇总）
   */
  totalReserve?: number;

  /**
   * 现有跌价准备合计（明细 CurrentReserve 汇总）
   */
  totalCurrentReserve?: number;

  /**
   * 应补提跌价准备合计（明细 AddReserveRequired 汇总）
   */
  totalAddReserveRequired?: number;

  /**
   * 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  inventoryProvisionStatus?: number;

  /**
   * 审批状态（字典 sys_approval_status；与 TaktApprovalEntityBase.ApprovalStatus 一致）
   */
  approvalStatus?: number;

  /**
   * 发起人ID
   */
  initiatorId?: string;

  /**
   * 发起时间（范围查询-开始）
   */
  initiatedAtStart?: string;

  /**
   * 发起时间（范围查询-结束）
   */
  initiatedAtEnd?: string;

  /**
   * 最终审批人ID
   */
  approvedBy?: string;

  /**
   * 最终审批时间（范围查询-开始）
   */
  approvedAtStart?: string;

  /**
   * 最终审批时间（范围查询-结束）
   */
  approvedAtEnd?: string;

  /**
   * 流程实例 ID
   */
  flowInstanceId?: string;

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
 * 创建InventoryProvisionHeader DTO
 * 对应前端 InventoryProvisionHeaderCreate
 * @description 对应后端 TaktInventoryProvisionHeaderCreateDto
 */
export interface InventoryProvisionHeaderCreate {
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
   * 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
   */
  inventoryProvisionCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 跌价准备标题
   */
  inventoryProvisionTitle: string;

  /**
   * 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
   */
  periodCode: string;

  /**
   * 计提日期（资产负债表日 / 跌价准备确认日）
   */
  provisionDate: string;

  /**
   * 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
   */
  measurementBasis: number;

  /**
   * 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
   */
  provisionScope: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode: string;

  /**
   * 存货成本金额合计（明细 ExtendedCost 汇总）
   */
  totalExtendedCost: number;

  /**
   * 库龄跌价准备合计（明细 AgingReserve 汇总）
   */
  totalAgingReserve: number;

  /**
   * 可变现净值跌价准备合计（明细 NrvReserve 汇总）
   */
  totalNrvReserve: number;

  /**
   * 最终跌价准备合计（明细 FinalReserve 汇总）
   */
  totalFinalReserve: number;

  /**
   * 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
   */
  totalAdjustmentsReserve: number;

  /**
   * B类跌价准备合计（明细 BStockReserve 汇总）
   */
  totalBStockReserve: number;

  /**
   * C类跌价准备合计（明细 CStockReserve 汇总）
   */
  totalCStockReserve: number;

  /**
   * 跌价准备合计（明细 TotalReserve 汇总）
   */
  totalReserve: number;

  /**
   * 现有跌价准备合计（明细 CurrentReserve 汇总）
   */
  totalCurrentReserve: number;

  /**
   * 应补提跌价准备合计（明细 AddReserveRequired 汇总）
   */
  totalAddReserveRequired: number;

  /**
   * 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  inventoryProvisionStatus: number;

  /**
   * 存货跌价准备明细列表（主子表关系）（子表，级联保存）
   */
  lines?: InventoryProvisionLineCreate[];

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
 * 更新InventoryProvisionHeader DTO
 * 继承 TaktInventoryProvisionHeaderCreateDto，添加 InventoryProvisionHeaderId 字段
 * 对应前端 InventoryProvisionHeaderUpdate
 * @description 对应后端 TaktInventoryProvisionHeaderUpdateDto
 */
export interface InventoryProvisionHeaderUpdate extends InventoryProvisionHeaderCreate {
  /**
   * InventoryProvisionHeaderID（标识要更新的实体）
   */
  inventoryProvisionHeaderId: string;

  /**
   * 存货跌价准备明细列表（主子表关系）（子表，级联保存）
   */
  lines?: InventoryProvisionLineUpdate[];

}

/**
 * InventoryProvisionHeader 状态更新 DTO
 * 对应前端 InventoryProvisionHeaderStatus
 * @description 对应后端 TaktInventoryProvisionHeaderStatusDto
 */
export interface InventoryProvisionHeaderStatus {
  /**
   * InventoryProvisionHeaderID
   */
  inventoryProvisionHeaderId: string;

  /**
   * 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  inventoryProvisionStatus: number;

}

/**
 * InventoryProvisionHeader 导入模板行 DTO
 * 对应前端 InventoryProvisionHeaderTemplate
 * @description 对应后端 TaktInventoryProvisionHeaderTemplateDto
 */
export interface InventoryProvisionHeaderTemplate {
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
   * 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
   */
  inventoryProvisionCode?: string;

  /**
   * 跌价准备标题
   */
  inventoryProvisionTitle?: string;

  /**
   * 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
   */
  periodCode?: string;

  /**
   * 计提日期（资产负债表日 / 跌价准备确认日）
   */
  provisionDate?: string;

  /**
   * 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
   */
  measurementBasis?: number;

  /**
   * 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
   */
  provisionScope?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode?: string;

  /**
   * 存货成本金额合计（明细 ExtendedCost 汇总）
   */
  totalExtendedCost?: number;

  /**
   * 库龄跌价准备合计（明细 AgingReserve 汇总）
   */
  totalAgingReserve?: number;

  /**
   * 可变现净值跌价准备合计（明细 NrvReserve 汇总）
   */
  totalNrvReserve?: number;

  /**
   * 最终跌价准备合计（明细 FinalReserve 汇总）
   */
  totalFinalReserve?: number;

  /**
   * 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
   */
  totalAdjustmentsReserve?: number;

  /**
   * B类跌价准备合计（明细 BStockReserve 汇总）
   */
  totalBStockReserve?: number;

  /**
   * C类跌价准备合计（明细 CStockReserve 汇总）
   */
  totalCStockReserve?: number;

  /**
   * 跌价准备合计（明细 TotalReserve 汇总）
   */
  totalReserve?: number;

  /**
   * 现有跌价准备合计（明细 CurrentReserve 汇总）
   */
  totalCurrentReserve?: number;

  /**
   * 应补提跌价准备合计（明细 AddReserveRequired 汇总）
   */
  totalAddReserveRequired?: number;

  /**
   * 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  inventoryProvisionStatus?: number;

  /**
   * 存货跌价准备明细列表（主子表关系）（子表，级联保存）
   */
  lines?: InventoryProvisionLineCreate[];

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
 * InventoryProvisionHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 InventoryProvisionHeaderImport
 * @description 对应后端 TaktInventoryProvisionHeaderImportDto
 */
export interface InventoryProvisionHeaderImport {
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
   * 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
   */
  inventoryProvisionCode?: string;

  /**
   * 跌价准备标题
   */
  inventoryProvisionTitle?: string;

  /**
   * 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
   */
  periodCode?: string;

  /**
   * 计提日期（资产负债表日 / 跌价准备确认日）
   */
  provisionDate?: string;

  /**
   * 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
   */
  measurementBasis?: number;

  /**
   * 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
   */
  provisionScope?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode?: string;

  /**
   * 存货成本金额合计（明细 ExtendedCost 汇总）
   */
  totalExtendedCost?: number;

  /**
   * 库龄跌价准备合计（明细 AgingReserve 汇总）
   */
  totalAgingReserve?: number;

  /**
   * 可变现净值跌价准备合计（明细 NrvReserve 汇总）
   */
  totalNrvReserve?: number;

  /**
   * 最终跌价准备合计（明细 FinalReserve 汇总）
   */
  totalFinalReserve?: number;

  /**
   * 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
   */
  totalAdjustmentsReserve?: number;

  /**
   * B类跌价准备合计（明细 BStockReserve 汇总）
   */
  totalBStockReserve?: number;

  /**
   * C类跌价准备合计（明细 CStockReserve 汇总）
   */
  totalCStockReserve?: number;

  /**
   * 跌价准备合计（明细 TotalReserve 汇总）
   */
  totalReserve?: number;

  /**
   * 现有跌价准备合计（明细 CurrentReserve 汇总）
   */
  totalCurrentReserve?: number;

  /**
   * 应补提跌价准备合计（明细 AddReserveRequired 汇总）
   */
  totalAddReserveRequired?: number;

  /**
   * 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  inventoryProvisionStatus?: number;

  /**
   * 存货跌价准备明细列表（主子表关系）（子表，级联保存）
   */
  lines?: InventoryProvisionLineCreate[];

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
 * InventoryProvisionHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 InventoryProvisionHeaderExport
 * @description 对应后端 TaktInventoryProvisionHeaderExportDto
 */
export interface InventoryProvisionHeaderExport {
  /**
   * InventoryProvisionHeaderID
   */
  inventoryProvisionHeaderId: string;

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
   * 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
   */
  inventoryProvisionCode: string;

  /**
   * 跌价准备标题
   */
  inventoryProvisionTitle: string;

  /**
   * 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
   */
  periodCode: string;

  /**
   * 计提日期（资产负债表日 / 跌价准备确认日）
   */
  provisionDate: string;

  /**
   * 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
   */
  measurementBasis: number;

  /**
   * 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
   */
  provisionScope: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode: string;

  /**
   * 存货成本金额合计（明细 ExtendedCost 汇总）
   */
  totalExtendedCost: number;

  /**
   * 库龄跌价准备合计（明细 AgingReserve 汇总）
   */
  totalAgingReserve: number;

  /**
   * 可变现净值跌价准备合计（明细 NrvReserve 汇总）
   */
  totalNrvReserve: number;

  /**
   * 最终跌价准备合计（明细 FinalReserve 汇总）
   */
  totalFinalReserve: number;

  /**
   * 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
   */
  totalAdjustmentsReserve: number;

  /**
   * B类跌价准备合计（明细 BStockReserve 汇总）
   */
  totalBStockReserve: number;

  /**
   * C类跌价准备合计（明细 CStockReserve 汇总）
   */
  totalCStockReserve: number;

  /**
   * 跌价准备合计（明细 TotalReserve 汇总）
   */
  totalReserve: number;

  /**
   * 现有跌价准备合计（明细 CurrentReserve 汇总）
   */
  totalCurrentReserve: number;

  /**
   * 应补提跌价准备合计（明细 AddReserveRequired 汇总）
   */
  totalAddReserveRequired: number;

  /**
   * 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  inventoryProvisionStatus: number;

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

