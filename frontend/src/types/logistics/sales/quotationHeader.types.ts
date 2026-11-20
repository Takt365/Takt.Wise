// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：quotation.types.ts
// 创建时间：2026-09-04
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/sales 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { SalesQuotationComponent } from '@/types/logistics/sales/quotationComponent.types';
import type { SalesQuotationProduct } from '@/types/logistics/sales/quotationProduct.types';
import type { SalesQuotationMold } from '@/types/logistics/sales/quotationMold.types';
import type { SalesQuotationOperation } from '@/types/logistics/sales/quotationOperation.types';

/**
 * Takt销售报价实体
 * 对应前端 TaktSalesQuotationHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SalesQuotationHeader
 * @description 对应后端 TaktSalesQuotationHeaderDto
 */
export interface SalesQuotationHeader extends CompanyDtoBase {
  /**
   * SalesQuotationID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesQuotationHeaderId: string;

  /**
   * 销售报价编码（唯一索引）
   */
  salesQuotationCode: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode: string;

  /**
   * 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
   */
  customerName1: string;

  /**
   * 报价日期
   */
  quotationDate: string;

  /**
   * 有效起始日（空则创建时取报价日期）
   */
  validFrom?: string;

  /**
   * 有效截至日（空则创建时取报价日期加一个月再减一天）
   */
  validTo?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;

  /**
   * 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
   */
  salesGroup?: string;

  /**
   * 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
   */
  salesQuotationType?: number;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 报价总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 折扣金额
   */
  discountAmount: number;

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
   * 税费
   */
  taxAmount: number;

  /**
   * 移动材料金额（重算回填）
   */
  quotationAmountMoving: number;

  /**
   * 标准材料金额（重算回填）
   */
  quotationAmountStandard: number;

  /**
   * 采购材料金额（重算回填）
   */
  quotationAmountPurchase: number;

  /**
   * 移动报价总金额（重算回填）
   */
  totalAmountMoving: number;

  /**
   * 移动报价实付金额（重算回填）
   */
  actualAmountMoving: number;

  /**
   * 标准报价总金额（重算回填）
   */
  totalAmountStandard: number;

  /**
   * 标准报价实付金额（重算回填）
   */
  actualAmountStandard: number;

  /**
   * 采购报价总金额（重算回填）
   */
  totalAmountPurchase: number;

  /**
   * 采购报价实付金额（重算回填）
   */
  actualAmountPurchase: number;

  /**
   * 工时费率（元/小时）
   */
  laborHourRate: number;

  /**
   * 制造费率（元/小时）
   */
  manufacturingHourRate: number;

  /**
   * 核算日期
   */
  costingDate?: string;

  /**
   * 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
   */
  hasSalesOrder?: number;

  /**
   * 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
   */
  quotationStatus: number;
  /** 审批状态（字典 sys_approval_status） */
  approvalStatus: number;
  /** 流程实例 ID */
  flowInstanceId?: string;

  /**
   * 销售报价明细列表（主子表关系） （子表：TaktSalesQuotationProduct）
   */
  items?: SalesQuotationProduct[];

  /** BOM 构成组件快照（子表 TaktSalesQuotationComponent） */
  components?: SalesQuotationComponent[];

  /** 工序快照（子表 TaktSalesQuotationOperation） */
  operations?: SalesQuotationOperation[];

  /** 模具明细（子表 TaktSalesQuotationMold） */
  molds?: SalesQuotationMold[];

}


/**
 * SalesQuotationHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesQuotationQuery
 * @description 对应后端 TaktSalesQuotationHeaderQueryDto
 */
export interface SalesQuotationQuery extends TaktPagedQuery {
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
   * 销售报价编码（唯一索引）
   */
  salesQuotationCode?: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
   */
  customerName1?: string;

  /**
   * 报价日期（范围查询-开始）
   */
  quotationDateStart?: string;

  /**
   * 报价日期（范围查询-结束）
   */
  quotationDateEnd?: string;

  /**
   * 有效起始日（范围查询-开始）
   */
  validFromStart?: string;

  /**
   * 有效起始日（范围查询-结束）
   */
  validFromEnd?: string;

  /**
   * 有效截至日（范围查询-开始）
   */
  validToStart?: string;

  /**
   * 有效截至日（范围查询-结束）
   */
  validToEnd?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;

  /**
   * 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
   */
  salesGroup?: string;

  /**
   * 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
   */
  salesQuotationType?: number;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 报价总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 折扣金额
   */
  discountAmount?: number;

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
   * 税费
   */
  taxAmount?: number;

  /**
   * 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
   */
  hasSalesOrder?: number;

  /**
   * 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
   */
  quotationStatus?: number;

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
 * 创建SalesQuotationHeader DTO
 * 对应前端 SalesQuotationHeaderCreate
 * @description 对应后端 TaktSalesQuotationHeaderCreateDto
 */
export interface SalesQuotationHeaderCreate {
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
   * 销售报价编码（唯一索引；前端表单选择编码规则后自动通过 TaktNumbering 销售报价编码规则生成并展示，非手输；单据类型菜单：销售报价）
   */
  salesQuotationCode: string;

  /**
   * 编码规则编码（新增时选择销售报价编码规则后取号；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 定价条件编码规则（新增时选择后取号；不落库）
   */
  pricingConditionNumberingRuleCode?: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode: string;

  /**
   * 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
   */
  customerName1: string;

  /**
   * 报价日期
   */
  quotationDate: string;

  /**
   * 有效起始日（空则创建时取报价日期）
   */
  validFrom?: string;

  /**
   * 有效截至日（空则创建时取报价日期加一个月再减一天）
   */
  validTo?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;

  /**
   * 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
   */
  salesGroup?: string;

  /**
   * 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
   */
  salesQuotationType?: number;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 报价总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 折扣金额
   */
  discountAmount: number;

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
   * 税费
   */
  taxAmount: number;

  /**
   * 移动材料金额（重算回填）
   */
  quotationAmountMoving: number;

  /**
   * 标准材料金额（重算回填）
   */
  quotationAmountStandard: number;

  /**
   * 采购材料金额（重算回填）
   */
  quotationAmountPurchase: number;

  /**
   * 移动报价总金额（重算回填）
   */
  totalAmountMoving: number;

  /**
   * 移动报价实付金额（重算回填）
   */
  actualAmountMoving: number;

  /**
   * 标准报价总金额（重算回填）
   */
  totalAmountStandard: number;

  /**
   * 标准报价实付金额（重算回填）
   */
  actualAmountStandard: number;

  /**
   * 采购报价总金额（重算回填）
   */
  totalAmountPurchase: number;

  /**
   * 采购报价实付金额（重算回填）
   */
  actualAmountPurchase: number;

  /**
   * 工时费率（元/小时）
   */
  laborHourRate: number;

  /**
   * 制造费率（元/小时）
   */
  manufacturingHourRate: number;

  /**
   * 核算日期
   */
  costingDate?: string;

  /**
   * 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
   */
  hasSalesOrder?: number;

  /**
   * 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
   */
  quotationStatus: number;
  /** 审批状态（字典 sys_approval_status） */
  approvalStatus: number;
  /** 流程实例 ID */
  flowInstanceId?: string;

  /**
   * 销售报价明细列表（主子表关系）（子表，级联保存）
   */
  items?: SalesQuotationProductCreate[];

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
 * 更新SalesQuotationHeader DTO
 * 继承 TaktSalesQuotationHeaderCreateDto，添加 SalesQuotationHeaderId 字段
 * 对应前端 SalesQuotationHeaderUpdate
 * @description 对应后端 TaktSalesQuotationHeaderUpdateDto
 */
export interface SalesQuotationHeaderUpdate extends SalesQuotationHeaderCreate {
  /**
   * SalesQuotationID（标识要更新的实体）
   */
  salesQuotationHeaderId: string;

  /**
   * 销售报价明细列表（主子表关系）（子表，级联保存）
   */
  items?: any;

}


/**
 * SalesQuotationHeader 状态更新 DTO
 * 对应前端 SalesQuotationHeaderStatus
 * @description 对应后端 TaktSalesQuotationHeaderStatusDto
 */
export interface SalesQuotationHeaderStatus {
  /**
   * SalesQuotationID
   */
  salesQuotationHeaderId: string;

  /**
   * 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
   */
  quotationStatus: number;
  /** 审批状态（字典 sys_approval_status） */
  approvalStatus: number;
  /** 流程实例 ID */
  flowInstanceId?: string;

}


/**
 * SalesQuotationHeader 导入模板行 DTO
 * 对应前端 SalesQuotationTemplate
 * @description 对应后端 TaktSalesQuotationHeaderTemplateDto
 */
export interface SalesQuotationTemplate {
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
   * 销售报价编码（唯一索引）
   */
  salesQuotationCode?: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
   */
  customerName1?: string;

  /**
   * 报价日期
   */
  quotationDate?: string;

  /**
   * 有效起始日（空则创建时取报价日期）
   */
  validFrom?: string;

  /**
   * 有效截至日（空则创建时取报价日期加一个月再减一天）
   */
  validTo?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;

  /**
   * 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
   */
  salesGroup?: string;

  /**
   * 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
   */
  salesQuotationType?: number;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 报价总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 折扣金额
   */
  discountAmount?: number;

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
   * 税费
   */
  taxAmount?: number;

  /**
   * 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
   */
  hasSalesOrder?: number;

  /**
   * 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
   */
  quotationStatus?: number;

  /**
   * 销售报价明细列表（主子表关系）（子表，级联保存）
   */
  items?: SalesQuotationProductCreate[];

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
 * SalesQuotationHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesQuotationImport
 * @description 对应后端 TaktSalesQuotationHeaderImportDto
 */
export interface SalesQuotationImport {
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
   * 销售报价编码（唯一索引）
   */
  salesQuotationCode?: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
   */
  customerName1?: string;

  /**
   * 报价日期
   */
  quotationDate?: string;

  /**
   * 有效起始日（空则创建时取报价日期）
   */
  validFrom?: string;

  /**
   * 有效截至日（空则创建时取报价日期加一个月再减一天）
   */
  validTo?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;

  /**
   * 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
   */
  salesGroup?: string;

  /**
   * 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
   */
  salesQuotationType?: number;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 报价总数量（基本单位数量）
   */
  totalQuantity?: number;

  /**
   * 折扣金额
   */
  discountAmount?: number;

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
   * 税费
   */
  taxAmount?: number;

  /**
   * 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
   */
  hasSalesOrder?: number;

  /**
   * 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
   */
  quotationStatus?: number;

  /**
   * 销售报价明细列表（主子表关系）（子表，级联保存）
   */
  items?: SalesQuotationProductCreate[];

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
 * SalesQuotationHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesQuotationExport
 * @description 对应后端 TaktSalesQuotationHeaderExportDto
 */
export interface SalesQuotationExport {
  /**
   * SalesQuotationID
   */
  salesQuotationHeaderId: string;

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
   * 销售报价编码（唯一索引）
   */
  salesQuotationCode: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode: string;

  /**
   * 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
   */
  customerName1: string;

  /**
   * 报价日期
   */
  quotationDate: string;

  /**
   * 有效起始日（空则创建时取报价日期）
   */
  validFrom?: string;

  /**
   * 有效截至日（空则创建时取报价日期加一个月再减一天）
   */
  validTo?: string;

  /**
   * 计划交货时间（天数，整数；默认 30）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;

  /**
   * 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
   */
  salesGroup?: string;

  /**
   * 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
   */
  salesQuotationType?: number;

  /**
   * 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
   */
  pricingProcedure?: string;

  /**
   * 定价条件编码
   */
  pricingConditionCode?: string;

  /**
   * 报价总数量（基本单位数量）
   */
  totalQuantity: number;

  /**
   * 折扣金额
   */
  discountAmount: number;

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
   * 税费
   */
  taxAmount: number;

  /**
   * 移动材料金额（重算回填）
   */
  quotationAmountMoving: number;

  /**
   * 标准材料金额（重算回填）
   */
  quotationAmountStandard: number;

  /**
   * 采购材料金额（重算回填）
   */
  quotationAmountPurchase: number;

  /**
   * 移动报价总金额（重算回填）
   */
  totalAmountMoving: number;

  /**
   * 移动报价实付金额（重算回填）
   */
  actualAmountMoving: number;

  /**
   * 标准报价总金额（重算回填）
   */
  totalAmountStandard: number;

  /**
   * 标准报价实付金额（重算回填）
   */
  actualAmountStandard: number;

  /**
   * 采购报价总金额（重算回填）
   */
  totalAmountPurchase: number;

  /**
   * 采购报价实付金额（重算回填）
   */
  actualAmountPurchase: number;

  /**
   * 工时费率（元/小时）
   */
  laborHourRate: number;

  /**
   * 制造费率（元/小时）
   */
  manufacturingHourRate: number;

  /**
   * 核算日期
   */
  costingDate?: string;

  /**
   * 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
   */
  hasSalesOrder?: number;

  /**
   * 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
   */
  quotationStatus: number;
  /** 审批状态（字典 sys_approval_status） */
  approvalStatus: number;
  /** 流程实例 ID */
  flowInstanceId?: string;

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
 * 更新成品行利润率（写入 Product.ProfitRate 后触发重算）
 * 对应后端 TaktSalesQuotationProductProfitDto
 */
export interface SalesQuotationProductProfit {
  /** 销售报价成品行 Id */
  salesQuotationProductId: string;
  /** 利润率（0-100） */
  profitRate: number;
}

/**
 * 报价转销售订单请求
 * 对应后端 TaktSalesQuotationConvertToOrderDto
 */
export interface SalesQuotationConvertToOrder {
  /** 销售报价主表 Id */
  salesQuotationHeaderId: string;
  /** 销售订单编码规则 */
  numberingRuleCode: string;
}

/**
 * 选中工厂物料后的当期 BOM / 标准工时 / 模具预览
 * 对应后端 TaktSalesQuotationMaterialBreakdownDto
 */
export interface SalesQuotationMaterialBreakdown {
  /** 物料描述（工厂物料） */
  materialDescription?: string;
  /** 物料规格（工厂物料） */
  materialSpecification?: string;
  /** 海关编码（包装物料） */
  hsCode?: string;
  /** 销售单位（工厂物料基本单位） */
  salesUnit?: string;
  /** 标准工时合计（分钟） */
  stdMinutes?: number;
  /** 标准点数合计 */
  stdShorts?: number;
  /** 毛重 */
  grossWeight?: number;
  /** 净重 */
  netWeight?: number;
  /** 重量单位 */
  weightUnit?: string;
  /** 体积 */
  volume?: number;
  /** 体积单位 */
  volumeUnit?: string;
  /** 利润中心 */
  profitCenterCode?: string;
  /** 上月最后核算日的 BOM 构成 */
  components: SalesQuotationComponent[];
  /** 当前有效标准工时 */
  operations: SalesQuotationOperation[];
  /** 模具清单 */
  molds: SalesQuotationMold[];
}

/**
 * 按机种展开的成品/半成品、BOM、工序和去重模具
 * 对应后端 TaktSalesQuotationModelBreakdownDto
 */
export interface SalesQuotationModelBreakdown {
  /** 机种编码 */
  modelCode: string
  /** 成品/半成品行 */
  products: SalesQuotationProduct[]
  /** 各成品 BOM */
  components: SalesQuotationComponent[]
  /** 各成品工序 */
  operations: SalesQuotationOperation[]
  /** 去重后的模具 */
  molds: SalesQuotationMold[]
}

