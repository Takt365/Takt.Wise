// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mds
// 文件名称：salesForecastHeader.types.ts
// 创建时间：2026-12-09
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
 * 销售预测主表（公司级）。一张主表对应一个计划版本、一个财年、一个计划月份。 本位货币与采购供应商在主表。产品类别、利润中心、机种、物料在明细。
 * 对应前端 TaktSalesForecastHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 SalesForecastHeader
 * @description 对应后端 TaktSalesForecastHeaderDto
 */
export interface SalesForecastHeader extends ApprovalDtoBase {
  /**
   * SalesForecastHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId: string;

  /**
   * 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
   */
  salesForecastCode: string;

  /**
   * 计划编制日期（与接收日期分离）
   */
  planDate: string;

  /**
   * 接收日期（收到该版销售预测的日期）
   */
  receiveDate: string;

  /**
   * 财年（如 FY2027。与计划月份一起标识本张主表）
   */
  fiscalYear: string;

  /**
   * 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
   */
  planMonth: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  currencyCode: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1: string;

  /**
   * 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
   */
  planVersionCode: string;

  /**
   * 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
   */
  planVersionName: string;

  /**
   * 销售产品
   */
  salesProduct: string;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

  /**
   * 销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量） （子表：TaktSalesForecastLine）
   */
  lines?: SalesForecastLine[];

}


/**
 * SalesForecastHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesForecastHeaderQuery
 * @description 对应后端 TaktSalesForecastHeaderQueryDto
 */
export interface SalesForecastHeaderQuery extends TaktPagedQuery {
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
   * 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
   */
  salesForecastCode?: string;

  /**
   * 计划编制日期（与接收日期分离）（范围查询-开始）
   */
  planDateStart?: string;

  /**
   * 计划编制日期（与接收日期分离）（范围查询-结束）
   */
  planDateEnd?: string;

  /**
   * 接收日期（收到该版销售预测的日期）（范围查询-开始）
   */
  receiveDateStart?: string;

  /**
   * 接收日期（收到该版销售预测的日期）（范围查询-结束）
   */
  receiveDateEnd?: string;

  /**
   * 财年（如 FY2027。与计划月份一起标识本张主表）
   */
  fiscalYear?: string;

  /**
   * 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
   */
  planMonth?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  currencyCode?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
   */
  planVersionCode?: string;

  /**
   * 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
   */
  planVersionName?: string;

  /**
   * 销售产品
   */
  salesProduct?: string;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus?: number;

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
 * 创建SalesForecastHeader DTO
 * 对应前端 SalesForecastHeaderCreate
 * @description 对应后端 TaktSalesForecastHeaderCreateDto
 */
export interface SalesForecastHeaderCreate {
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
   * 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
   */
  salesForecastCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 计划编制日期（与接收日期分离）
   */
  planDate: string;

  /**
   * 接收日期（收到该版销售预测的日期）
   */
  receiveDate: string;

  /**
   * 财年（如 FY2027。与计划月份一起标识本张主表）
   */
  fiscalYear: string;

  /**
   * 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
   */
  planMonth: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  currencyCode: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1: string;

  /**
   * 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
   */
  planVersionCode: string;

  /**
   * 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
   */
  planVersionName: string;

  /**
   * 销售产品
   */
  salesProduct: string;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

  /**
   * 销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）（子表，级联保存）
   */
  lines?: SalesForecastLineCreate[];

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
 * 更新SalesForecastHeader DTO
 * 继承 TaktSalesForecastHeaderCreateDto，添加 SalesForecastHeaderId 字段
 * 对应前端 SalesForecastHeaderUpdate
 * @description 对应后端 TaktSalesForecastHeaderUpdateDto
 */
export interface SalesForecastHeaderUpdate extends SalesForecastHeaderCreate {
  /**
   * SalesForecastHeaderID（标识要更新的实体）
   */
  salesForecastHeaderId: string;

  /**
   * 销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）（子表，级联保存）
   */
  lines?: SalesForecastLineUpdate[];

}


/**
 * SalesForecastHeader 状态更新 DTO
 * 对应前端 SalesForecastHeaderStatus
 * @description 对应后端 TaktSalesForecastHeaderStatusDto
 */
export interface SalesForecastHeaderStatus {
  /**
   * SalesForecastHeaderID
   */
  salesForecastHeaderId: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

}


/**
 * SalesForecastHeader 导入模板行 DTO
 * 对应前端 SalesForecastHeaderTemplate
 * @description 对应后端 TaktSalesForecastHeaderTemplateDto
 */
export interface SalesForecastHeaderTemplate {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
   */
  salesForecastCode?: string;

  /**
   * 计划编制日期（与接收日期分离）
   */
  planDate?: string;

  /**
   * 接收日期（收到该版销售预测的日期）
   */
  receiveDate?: string;

  /**
   * 财年（如 FY2027。与计划月份一起标识本张主表）
   */
  fiscalYear?: string;

  /**
   * 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
   */
  planMonth?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  currencyCode?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
   */
  planVersionCode?: string;

  /**
   * 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
   */
  planVersionName?: string;

  /**
   * 销售产品
   */
  salesProduct?: string;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus?: number;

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
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * SalesForecastHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesForecastHeaderImport
 * @description 对应后端 TaktSalesForecastHeaderImportDto
 */
export interface SalesForecastHeaderImport {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
   */
  salesForecastCode?: string;

  /**
   * 计划编制日期（与接收日期分离）
   */
  planDate?: string;

  /**
   * 接收日期（收到该版销售预测的日期）
   */
  receiveDate?: string;

  /**
   * 财年（如 FY2027。与计划月份一起标识本张主表）
   */
  fiscalYear?: string;

  /**
   * 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
   */
  planMonth?: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  currencyCode?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1?: string;

  /**
   * 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
   */
  planVersionCode?: string;

  /**
   * 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
   */
  planVersionName?: string;

  /**
   * 销售产品
   */
  salesProduct?: string;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus?: number;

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
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * SalesForecastHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesForecastHeaderExport
 * @description 对应后端 TaktSalesForecastHeaderExportDto
 */
export interface SalesForecastHeaderExport {
  /**
   * SalesForecastHeaderID
   */
  salesForecastHeaderId: string;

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
   * 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
   */
  salesForecastCode: string;

  /**
   * 计划编制日期（与接收日期分离）
   */
  planDate: string;

  /**
   * 接收日期（收到该版销售预测的日期）
   */
  receiveDate: string;

  /**
   * 财年（如 FY2027。与计划月份一起标识本张主表）
   */
  fiscalYear: string;

  /**
   * 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
   */
  planMonth: number;

  /**
   * 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
   */
  currencyCode: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
   */
  supplierName1: string;

  /**
   * 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
   */
  planVersionCode: string;

  /**
   * 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
   */
  planVersionName: string;

  /**
   * 销售产品
   */
  salesProduct: string;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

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

