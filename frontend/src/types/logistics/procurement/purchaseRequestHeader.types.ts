// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseRequestHeader.types.ts
// 创建时间：2026-09-04
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt采购申请实体
 * 对应前端 TaktPurchaseRequestHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 PurchaseRequestHeader
 * @description 对应后端 TaktPurchaseRequestHeaderDto
 */
export interface PurchaseRequestHeader extends ApprovalDtoBase {
  /**
   * PurchaseRequestHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseRequestHeaderId: string;

  /**
   * 采购申请编码（唯一索引）
   */
  purchaseRequestCode: string;









  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）
   */
  chainScheme: number;

  /**
   * PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）
   */
  poDecision?: number;

  /**
   * PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）
   */
  countersignHeaderId?: string;

  /**
   * PR 会签单 名称（填充字段）
   */
  countersignHeaderName?: string;

  /**
   * PR 会签编码（冗余）
   */
  countersignCode?: string;

  /**
   * 申请日期
   */
  requestDate: string;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  requestEmployeeId?: string;

  /**
   * 申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  requestEmployeeName?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1: string;

  /**
   * 采购申请类型（字典 logistics_order_type；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）
   */
  purchaseRequestType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate: number;

  /**
   * 税费（精确到分）
   */
  taxAmount: number;

  /**
   * 申请总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 申请总金额（精确到分，存储为整数，单位为分）
   */
  totalAmount: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转订单金额（精确到分，存储为整数，单位为分）
   */
  convertedAmount: number;

  /**
   * 申请原因
   */
  requestReason?: string;

  /**
   * 申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  requestStatus: number;

  /**
   * 转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 采购申请明细列表（主子表关系，一个申请可以有多个明细） （子表：TaktPurchaseRequestLine）
   */
  items?: PurchaseRequestLine[];

}


/**
 * PurchaseRequestHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseRequestHeaderQuery
 * @description 对应后端 TaktPurchaseRequestHeaderQueryDto
 */
export interface PurchaseRequestHeaderQuery extends TaktPagedQuery {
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
   * 采购申请编码（唯一索引）
   */
  purchaseRequestCode?: string;







  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）
   */
  chainScheme?: number;

  /**
   * PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）
   */
  poDecision?: number;

  /**
   * PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）
   */
  countersignHeaderId?: string;

  /**
   * PR 会签编码（冗余）
   */
  countersignCode?: string;

  /**
   * 申请日期（范围查询-开始）
   */
  requestDateStart?: string;

  /**
   * 申请日期（范围查询-结束）
   */
  requestDateEnd?: string;

  /**
   * 要求到货日期（范围查询-开始）
   */
  requiredArrivalDateStart?: string;

  /**
   * 要求到货日期（范围查询-结束）
   */
  requiredArrivalDateEnd?: string;

  /**
   * 申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  requestEmployeeId?: string;

  /**
   * 申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  requestEmployeeName?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 采购申请类型（字典 logistics_order_type；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）
   */
  purchaseRequestType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate?: number;

  /**
   * 税费（精确到分）
   */
  taxAmount?: number;

  /**
   * 申请总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 申请总金额（精确到分，存储为整数，单位为分）
   */
  totalAmount?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转订单金额（精确到分，存储为整数，单位为分）
   */
  convertedAmount?: number;

  /**
   * 申请原因
   */
  requestReason?: string;

  /**
   * 申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  requestStatus?: number;

  /**
   * 转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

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
 * 创建PurchaseRequestHeader DTO
 * 对应前端 PurchaseRequestHeaderCreate
 * @description 对应后端 TaktPurchaseRequestHeaderCreateDto
 */
export interface PurchaseRequestHeaderCreate {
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
   * 采购申请编码（唯一索引；前端表单选择编码规则后自动通过 TaktNumbering 采购申请编码规则生成并展示，非手输；单据类型菜单：采购申请）
   */
  purchaseRequestCode: string;

  /**
   * 编码规则编码（新增时选择采购申请编码规则后取号；不落库）
   */
  numberingRuleCode?: string;







  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）
   */
  chainScheme: number;

  /**
   * PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）
   */
  poDecision?: number;

  /**
   * PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）
   */
  countersignHeaderId?: string;

  /**
   * PR 会签编码（冗余）
   */
  countersignCode?: string;

  /**
   * 申请日期
   */
  requestDate: string;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  requestEmployeeId?: string;

  /**
   * 申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  requestEmployeeName?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1: string;

  /**
   * 采购申请类型（字典 logistics_order_type；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）
   */
  purchaseRequestType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate: number;

  /**
   * 税费（精确到分）
   */
  taxAmount: number;

  /**
   * 申请总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 申请总金额（精确到分，存储为整数，单位为分）
   */
  totalAmount: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转订单金额（精确到分，存储为整数，单位为分）
   */
  convertedAmount: number;

  /**
   * 申请原因
   */
  requestReason?: string;

  /**
   * 申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  requestStatus: number;

  /**
   * 转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 采购申请明细列表（主子表关系，一个申请可以有多个明细）（子表，级联保存）
   */
  items?: PurchaseRequestLineCreate[];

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
 * 更新PurchaseRequestHeader DTO
 * 继承 TaktPurchaseRequestHeaderCreateDto，添加 PurchaseRequestHeaderId 字段
 * 对应前端 PurchaseRequestHeaderUpdate
 * @description 对应后端 TaktPurchaseRequestHeaderUpdateDto
 */
export interface PurchaseRequestHeaderUpdate extends PurchaseRequestHeaderCreate {
  /**
   * PurchaseRequestHeaderID（标识要更新的实体）
   */
  purchaseRequestHeaderId: string;

  /**
   * 采购申请明细列表（主子表关系，一个申请可以有多个明细）（子表，级联保存）
   */
  items?: any;

}


/**
 * PurchaseRequestHeader 状态更新 DTO
 * 对应前端 PurchaseRequestHeaderStatus
 * @description 对应后端 TaktPurchaseRequestHeaderStatusDto
 */
export interface PurchaseRequestHeaderStatus {
  /**
   * PurchaseRequestHeaderID
   */
  purchaseRequestHeaderId: string;

  /**
   * 申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  requestStatus: number;

}


/**
 * PurchaseRequestHeader 导入模板行 DTO
 * 对应前端 PurchaseRequestHeaderTemplate
 * @description 对应后端 TaktPurchaseRequestHeaderTemplateDto
 */
export interface PurchaseRequestHeaderTemplate {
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
   * 采购申请编码（唯一索引）
   */
  purchaseRequestCode?: string;







  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）
   */
  chainScheme?: number;

  /**
   * PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）
   */
  poDecision?: number;

  /**
   * PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）
   */
  countersignHeaderId?: string;

  /**
   * PR 会签编码（冗余）
   */
  countersignCode?: string;

  /**
   * 申请日期
   */
  requestDate?: string;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  requestEmployeeId?: string;

  /**
   * 申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  requestEmployeeName?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 采购申请类型（字典 logistics_order_type；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）
   */
  purchaseRequestType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate?: number;

  /**
   * 税费（精确到分）
   */
  taxAmount?: number;

  /**
   * 申请总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 申请总金额（精确到分，存储为整数，单位为分）
   */
  totalAmount?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转订单金额（精确到分，存储为整数，单位为分）
   */
  convertedAmount?: number;

  /**
   * 申请原因
   */
  requestReason?: string;

  /**
   * 申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  requestStatus?: number;

  /**
   * 转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 采购申请明细列表（主子表关系，一个申请可以有多个明细）（子表，级联保存）
   */
  items?: PurchaseRequestLineCreate[];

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
 * PurchaseRequestHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseRequestHeaderImport
 * @description 对应后端 TaktPurchaseRequestHeaderImportDto
 */
export interface PurchaseRequestHeaderImport {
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
   * 采购申请编码（唯一索引）
   */
  purchaseRequestCode?: string;







  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）
   */
  chainScheme?: number;

  /**
   * PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）
   */
  poDecision?: number;

  /**
   * PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）
   */
  countersignHeaderId?: string;

  /**
   * PR 会签编码（冗余）
   */
  countersignCode?: string;

  /**
   * 申请日期
   */
  requestDate?: string;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  requestEmployeeId?: string;

  /**
   * 申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  requestEmployeeName?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 采购申请类型（字典 logistics_order_type；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）
   */
  purchaseRequestType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode?: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate?: number;

  /**
   * 税费（精确到分）
   */
  taxAmount?: number;

  /**
   * 申请总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 申请总金额（精确到分，存储为整数，单位为分）
   */
  totalAmount?: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转订单金额（精确到分，存储为整数，单位为分）
   */
  convertedAmount?: number;

  /**
   * 申请原因
   */
  requestReason?: string;

  /**
   * 申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  requestStatus?: number;

  /**
   * 转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 采购申请明细列表（主子表关系，一个申请可以有多个明细）（子表，级联保存）
   */
  items?: PurchaseRequestLineCreate[];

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
 * PurchaseRequestHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseRequestHeaderExport
 * @description 对应后端 TaktPurchaseRequestHeaderExportDto
 */
export interface PurchaseRequestHeaderExport {
  /**
   * PurchaseRequestHeaderID
   */
  purchaseRequestHeaderId: string;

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
   * 采购申请编码（唯一索引）
   */
  purchaseRequestCode: string;







  /**
   * 采购链路方案（字典 logistics_procurement_chain_scheme；1=方案一，2=方案二）
   */
  chainScheme: number;

  /**
   * PO 生成决策（方案一：null=待决策，1=生成 PO，0=暂不生成 PO）
   */
  poDecision?: number;

  /**
   * PR 会签单 ID（选项 TaktCountersignHeaders/options；DictValue=Id）
   */
  countersignHeaderId?: string;

  /**
   * PR 会签编码（冗余）
   */
  countersignCode?: string;

  /**
   * 申请日期
   */
  requestDate: string;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 申请人员工（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  requestEmployeeId?: string;

  /**
   * 申请人名称（冗余：按 RequestEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  requestEmployeeName?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode；一单一供应商，明细禁止再挂供应商）
   */
  supplierCode: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1: string;

  /**
   * 采购申请类型（字典 logistics_order_type；与采购订单/询价共用；DictValue=A-AB/A-AN/B-FO/B-NB/B-RV/F-DB/F-EUB/F-FO/F-NB/F-UB/K-MK/K-WK/L-LP/L-LPA/L-LU；ExtLabel=凭证类别 A询价/B申请/F订单/K合同/L计划协议；申请默认 B-NB）
   */
  purchaseRequestType?: string;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=ZRM001/ZRM002/RM0000～RMREGU；ExtLabel=A；ExtValue=M；默认 ZRM001）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
   */
  currencyCode: string;

  /**
   * 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
   */
  taxCode?: string;

  /**
   * 税率（百分比整数；一单一税率；由税码 TaxCode 回填，如 J2→13）
   */
  taxRate: number;

  /**
   * 税费（精确到分）
   */
  taxAmount: number;

  /**
   * 申请总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 申请总金额（精确到分，存储为整数，单位为分）
   */
  totalAmount: number;

  /**
   * 已转订单数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转订单金额（精确到分，存储为整数，单位为分）
   */
  convertedAmount: number;

  /**
   * 申请原因
   */
  requestReason?: string;

  /**
   * 申请状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
   */
  requestStatus: number;

  /**
   * 转订单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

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

