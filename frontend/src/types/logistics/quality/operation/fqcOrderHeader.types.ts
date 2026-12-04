// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/operation
// 文件名称：fqcOrderHeader.types.ts
// 创建时间：2026-07-23
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/operation 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * FQC出货检验单实体
 * 对应前端 TaktFqcOrderHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 FqcOrderHeader
 * @description 对应后端 TaktFqcOrderHeaderDto
 */
export interface FqcOrderHeader extends CompanyDtoBase {

  /**
   * 来源单号（选项 TaktSalesOrderHeaders/options；DictValue=__P_SalesOrderHeaderCode__）
   */
  sourceCode?: string;

  /**
   * 检验日期
   */
  inspectionDate?: string;

  /**
   * FQC检验单编码（唯一索引，根据来源单号自动生成）
   */
  fqcOrderCode?: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 总入库数
   */
  totalWarehouseQuantity?: number;

  /**
   * 总抽样数量（自动计算 = 各明细抽样数量合计）
   */
  totalSampleQuantity?: number;

  /**
   * 总合格数量（自动计算 = 各明细合格数量合计）
   */
  totalQualifiedQuantity?: number;

  /**
   * 总不合格数量（自动计算 = 各明细不合格数量合计）
   */
  totalUnqualifiedQuantity?: number;

  /**
   * 总验退数量（自动计算 = 各明细验退数量合计）
   */
  totalInspectionReturnQuantity?: number;

  /**
   * 判定人（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode）
   */
  judgeByEmployeeName?: string;

  /**
   * 判定日期
   */
  judgeDate?: string;

  /**
   * 判定说明
   */
  judgeDescription?: string;

  /**
   * 判定状态（字典 logistics_quality_judge_status）
   */
  judgeStatus?: number;

  /**
   * FQC检验单明细列表（主子表关系）（子表，级联保存）
   */
  items?: FqcOrderLineCreate[];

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
 * FqcOrderHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 FqcOrderHeaderExport
 * @description 对应后端 TaktFqcOrderHeaderExportDto
 */
export interface FqcOrderHeaderExport {
  /**
   * FqcOrderHeaderID
   */
  fqcOrderHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 来源单号（选项 TaktSalesOrderHeaders/options；DictValue=__P_SalesOrderHeaderCode__）
   */
  sourceCode: string;

  /**
   * 检验日期
   */
  inspectionDate?: string;

  /**
   * FQC检验单编码（唯一索引，根据来源单号自动生成）
   */
  fqcOrderCode: string;

  /**
   * 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
   */
  customerCode?: string;

  /**
   * 总入库数
   */
  totalWarehouseQuantity: number;

  /**
   * 总抽样数量（自动计算 = 各明细抽样数量合计）
   */
  totalSampleQuantity: number;

  /**
   * 总合格数量（自动计算 = 各明细合格数量合计）
   */
  totalQualifiedQuantity: number;

  /**
   * 总不合格数量（自动计算 = 各明细不合格数量合计）
   */
  totalUnqualifiedQuantity: number;

  /**
   * 总验退数量（自动计算 = 各明细验退数量合计）
   */
  totalInspectionReturnQuantity: number;

  /**
   * 判定人（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode）
   */
  judgeByEmployeeName?: string;

  /**
   * 判定日期
   */
  judgeDate?: string;

  /**
   * 判定说明
   */
  judgeDescription?: string;

  /**
   * 判定状态（字典 logistics_quality_judge_status）
   */
  judgeStatus: number;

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
 * FqcOrderHeaderQuery
 * @description 对应后端 TaktFqcOrderHeaderQueryDto
 */
export interface FqcOrderHeaderQuery extends TaktPagedQuery {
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
   * /// 来源单号（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode） ///
   */
  sourceCode?: string;

  /**
   * /// 检验日期（范围查询-开始） ///
   */
  inspectionDateStart?: string;

  /**
   * /// 检验日期（范围查询-结束） ///
   */
  inspectionDateEnd?: string;

  /**
   * /// FQC检验单编码（唯一索引，前缀 26 + 8 位序号；创建时由规则 LG-QLT-FQC-ORD 生成，非手输） ///
   */
  fqcOrderCode?: string;

  /**
   * /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode） ///
   */
  customerCode?: string;

  /**
   * /// 总入库数 ///
   */
  totalWarehouseQuantity?: number;

  /**
   * /// 总抽样数量（自动计算 = 各明细抽样数量合计） ///
   */
  totalSampleQuantity?: number;

  /**
   * /// 总合格数量（自动计算 = 各明细合格数量合计） ///
   */
  totalQualifiedQuantity?: number;

  /**
   * /// 总不合格数量（自动计算 = 各明细不合格数量合计） ///
   */
  totalUnqualifiedQuantity?: number;

  /**
   * /// 总验退数量（自动计算 = 各明细验退数量合计） ///
   */
  totalInspectionReturnQuantity?: number;

  /**
   * /// 判定人（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode） ///
   */
  judgeByEmployeeName?: string;

  /**
   * /// 判定日期（范围查询-开始） ///
   */
  judgeDateStart?: string;

  /**
   * /// 判定日期（范围查询-结束） ///
   */
  judgeDateEnd?: string;

  /**
   * /// 判定说明 ///
   */
  judgeDescription?: string;

  /**
   * /// 判定状态（字典 logistics_quality_judge_status） ///
   */
  judgeStatus?: number;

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
 * FqcOrderHeaderCreate
 * @description 对应后端 TaktFqcOrderHeaderCreateDto
 */
export interface FqcOrderHeaderCreate {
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
   * /// 来源单号（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode） ///
   */
  sourceCode: string;

  /**
   * /// 检验日期 ///
   */
  inspectionDate?: string;

  /**
   * /// FQC检验单编码（唯一索引，前缀 26 + 8 位序号；创建时由规则 LG-QLT-FQC-ORD 生成，非手输） ///
   */
  fqcOrderCode: string;

  /**
   * /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode） ///
   */
  customerCode?: string;

  /**
   * /// 总入库数 ///
   */
  totalWarehouseQuantity: number;

  /**
   * /// 总抽样数量（自动计算 = 各明细抽样数量合计） ///
   */
  totalSampleQuantity: number;

  /**
   * /// 总合格数量（自动计算 = 各明细合格数量合计） ///
   */
  totalQualifiedQuantity: number;

  /**
   * /// 总不合格数量（自动计算 = 各明细不合格数量合计） ///
   */
  totalUnqualifiedQuantity: number;

  /**
   * /// 总验退数量（自动计算 = 各明细验退数量合计） ///
   */
  totalInspectionReturnQuantity: number;

  /**
   * /// 判定人（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode） ///
   */
  judgeByEmployeeName?: string;

  /**
   * /// 判定日期 ///
   */
  judgeDate?: string;

  /**
   * /// 判定说明 ///
   */
  judgeDescription?: string;

  /**
   * /// 判定状态（字典 logistics_quality_judge_status） ///
   */
  judgeStatus: number;

  /**
   * /// FQC检验单明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: FqcOrderLineCreate[];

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
 * FqcOrderHeaderUpdate
 * @description 对应后端 TaktFqcOrderHeaderUpdateDto
 */
export interface FqcOrderHeaderUpdate extends FqcOrderHeaderCreate {
  /**
   * /// FqcOrderHeaderID（标识要更新的实体） ///
   */
  fqcOrderHeaderId: string;

  /**
   * /// FQC检验单明细列表（主子表关系）（子表，级联保存） ///
   */
  items?: FqcOrderLineUpdate[];
}
