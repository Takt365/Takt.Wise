// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：expenseLine.types.ts
// 创建时间：2026-07-23
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/financial 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 费用单明细实体
 * 对应前端 TaktExpenseLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ExpenseLine
 * @description 对应后端 TaktExpenseLineDto
 */
export interface ExpenseLine extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 费用单 ID（主子表关系）
   */
  expenseHeaderId?: string;

  /**
   * 费用单编码（冗余，便于查询）
   */
  expenseCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
   */
  allocationCategory?: string;

  /**
   * 明细项名称
   */
  itemName?: string;

  /**
   * 明细项说明
   */
  itemDescription?: string;

  /**
   * 数量
   */
  itemQuantity?: number;

  /**
   * 金额
   */
  itemAmount?: number;

  /**
   * 会计科目（选项 TaktAccountTitles/options；DictValue=Id）
   */
  accountTitle?: string;

  /**
   * 发票号码
   */
  invoiceCode?: string;

  /**
   * 费用发生日期
   */
  expenseLineDate?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * ExpenseLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ExpenseLineExport
 * @description 对应后端 TaktExpenseLineExportDto
 */
export interface ExpenseLineExport {
  /**
   * ExpenseLineID
   */
  expenseLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 费用单 ID（主子表关系）
   */
  expenseHeaderId: string;

  /**
   * 费用单编码（冗余，便于查询）
   */
  expenseCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
   */
  allocationCategory: string;

  /**
   * 明细项名称
   */
  itemName: string;

  /**
   * 明细项说明
   */
  itemDescription?: string;

  /**
   * 数量
   */
  itemQuantity: number;

  /**
   * 金额
   */
  itemAmount: number;

  /**
   * 会计科目（选项 TaktAccountTitles/options；DictValue=Id）
   */
  accountTitle?: string;

  /**
   * 发票号码
   */
  invoiceCode?: string;

  /**
   * 费用发生日期
   */
  expenseLineDate?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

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
 * ExpenseLineQuery
 * @description 对应后端 TaktExpenseLineQueryDto
 */
export interface ExpenseLineQuery extends TaktPagedQuery {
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
   * /// 费用单 ID（主子表关系） ///
   */
  expenseHeaderId?: string;

  /**
   * /// 费用单编码（冗余，便于查询） ///
   */
  expenseCode?: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用） ///
   */
  allocationCategory?: string;

  /**
   * /// 明细项名称 ///
   */
  itemName?: string;

  /**
   * /// 明细项说明 ///
   */
  itemDescription?: string;

  /**
   * /// 数量 ///
   */
  itemQuantity?: number;

  /**
   * /// 金额 ///
   */
  itemAmount?: number;

  /**
   * /// 会计科目（选项 TaktAccountTitles/options；DictValue=Id） ///
   */
  accountTitle?: string;

  /**
   * /// 发票号码 ///
   */
  invoiceCode?: string;

  /**
   * /// 费用发生日期（范围查询-开始） ///
   */
  expenseLineDateStart?: string;

  /**
   * /// 费用发生日期（范围查询-结束） ///
   */
  expenseLineDateEnd?: string;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
   */
  isObsolete?: number;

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
 * ExpenseLineCreate
 * @description 对应后端 TaktExpenseLineCreateDto
 */
export interface ExpenseLineCreate {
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
   * /// 费用单 ID（主子表关系） ///
   */
  expenseHeaderId: string;

  /**
   * /// 费用单编码（冗余，便于查询） ///
   */
  expenseCode: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用） ///
   */
  allocationCategory: string;

  /**
   * /// 明细项名称 ///
   */
  itemName: string;

  /**
   * /// 明细项说明 ///
   */
  itemDescription?: string;

  /**
   * /// 数量 ///
   */
  itemQuantity: number;

  /**
   * /// 金额 ///
   */
  itemAmount: number;

  /**
   * /// 会计科目（选项 TaktAccountTitles/options；DictValue=Id） ///
   */
  accountTitle?: string;

  /**
   * /// 发票号码 ///
   */
  invoiceCode?: string;

  /**
   * /// 费用发生日期 ///
   */
  expenseLineDate?: string;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
   */
  isObsolete: number;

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
 * ExpenseLineUpdate
 * @description 对应后端 TaktExpenseLineUpdateDto
 */
export interface ExpenseLineUpdate extends ExpenseLineCreate {
  /**
   * /// ExpenseLineID（标识要更新的实体） ///
   */
  expenseLineId: string;
}
