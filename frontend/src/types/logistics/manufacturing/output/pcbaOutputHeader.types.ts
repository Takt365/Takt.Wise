// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/output
// 文件名称：pcbaOutputHeader.types.ts
// 创建时间：2026-11-13
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/output 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { PcbaOutputLineUpdate } from '@/types/logistics/manufacturing/output/pcbaOutputLine.types';

/**
 * PCBA日报实体 达成率(%) = 明细当日完成数量合计 ÷ 明细人员标准产能合计 × 100%。
 * 对应前端 TaktPcbaOutputHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PcbaOutputHeader
 * @description 对应后端 TaktPcbaOutputHeaderDto
 */
export interface PcbaOutputHeader extends CompanyDtoBase {
  /**
   * PcbaOutputHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputHeaderId: string;

  /**
   * 生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory: string;

  /**
   * 生产日期
   */
  prodDate: string;

  /**
   * 班长（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  teamLeaderEmployeeId?: string;

  /**
   * 班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  teamLeaderName?: string;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）
   */
  prodOrderCode: string;

  /**
   * 机种（回填：随工单）
   */
  modelCode: string;

  /**
   * 物料编码（回填：随工单）
   */
  materialCode: string;

  /**
   * 批次（回填：随工单）
   */
  prodBatch?: string;

  /**
   * 工单数量（回填：随工单）
   */
  prodOrderQty: number;

  /**
   * 序列号（回填：随工单）
   */
  serialCode?: string;

  /**
   * PCBA明细列表 （子表：TaktPcbaOutputLine）
   */
  lines?: PcbaOutputLine[];

}

/**
 * PcbaOutputHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PcbaOutputHeaderQuery
 * @description 对应后端 TaktPcbaOutputHeaderQueryDto
 */
export interface PcbaOutputHeaderQuery extends TaktPagedQuery {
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
   * 生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory?: string;

  /**
   * 生产日期（范围查询-开始）
   */
  prodDateStart?: string;

  /**
   * 生产日期（范围查询-结束）
   */
  prodDateEnd?: string;

  /**
   * 班长（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  teamLeaderEmployeeId?: string;

  /**
   * 班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  teamLeaderName?: string;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）
   */
  prodOrderCode?: string;

  /**
   * 机种（回填：随工单）
   */
  modelCode?: string;

  /**
   * 物料编码（回填：随工单）
   */
  materialCode?: string;

  /**
   * 批次（回填：随工单）
   */
  prodBatch?: string;

  /**
   * 工单数量（回填：随工单）
   */
  prodOrderQty?: number;

  /**
   * 序列号（回填：随工单）
   */
  serialCode?: string;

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
 * 创建PcbaOutputHeader DTO
 * 对应前端 PcbaOutputHeaderCreate
 * @description 对应后端 TaktPcbaOutputHeaderCreateDto
 */
export interface PcbaOutputHeaderCreate {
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
   * 生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory: string;

  /**
   * 生产日期
   */
  prodDate: string;

  /**
   * 班长（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  teamLeaderEmployeeId?: string;

  /**
   * 班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  teamLeaderName?: string;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）
   */
  prodOrderCode: string;

  /**
   * 机种（回填：随工单）
   */
  modelCode: string;

  /**
   * 物料编码（回填：随工单）
   */
  materialCode: string;

  /**
   * 批次（回填：随工单）
   */
  prodBatch?: string;

  /**
   * 工单数量（回填：随工单）
   */
  prodOrderQty: number;

  /**
   * 序列号（回填：随工单）
   */
  serialCode?: string;

  /**
   * PCBA明细列表（子表，级联保存）
   */
  lines?: PcbaOutputLineCreate[];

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
 * 更新PcbaOutputHeader DTO
 * 继承 TaktPcbaOutputHeaderCreateDto，添加 PcbaOutputHeaderId 字段
 * 对应前端 PcbaOutputHeaderUpdate
 * @description 对应后端 TaktPcbaOutputHeaderUpdateDto
 */
export interface PcbaOutputHeaderUpdate extends PcbaOutputHeaderCreate {
  /**
   * PcbaOutputHeaderID（标识要更新的实体）
   */
  pcbaOutputHeaderId: string;

  /**
   * PCBA明细列表（子表，级联保存）
   */
  lines?: PcbaOutputLineUpdate[];

}

/**
 * PcbaOutputHeader 导入模板行 DTO
 * 对应前端 PcbaOutputHeaderTemplate
 * @description 对应后端 TaktPcbaOutputHeaderTemplateDto
 */
export interface PcbaOutputHeaderTemplate {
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
   * 生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory?: string;

  /**
   * 生产日期
   */
  prodDate?: string;

  /**
   * 班长（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  teamLeaderEmployeeId?: string;

  /**
   * 班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  teamLeaderName?: string;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）
   */
  prodOrderCode?: string;

  /**
   * 机种（回填：随工单）
   */
  modelCode?: string;

  /**
   * 物料编码（回填：随工单）
   */
  materialCode?: string;

  /**
   * 批次（回填：随工单）
   */
  prodBatch?: string;

  /**
   * 工单数量（回填：随工单）
   */
  prodOrderQty?: number;

  /**
   * 序列号（回填：随工单）
   */
  serialCode?: string;

  /**
   * PCBA明细列表（子表，级联保存）
   */
  lines?: PcbaOutputLineCreate[];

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
 * PcbaOutputHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PcbaOutputHeaderImport
 * @description 对应后端 TaktPcbaOutputHeaderImportDto
 */
export interface PcbaOutputHeaderImport {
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
   * 生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory?: string;

  /**
   * 生产日期
   */
  prodDate?: string;

  /**
   * 班长（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  teamLeaderEmployeeId?: string;

  /**
   * 班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  teamLeaderName?: string;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）
   */
  prodOrderCode?: string;

  /**
   * 机种（回填：随工单）
   */
  modelCode?: string;

  /**
   * 物料编码（回填：随工单）
   */
  materialCode?: string;

  /**
   * 批次（回填：随工单）
   */
  prodBatch?: string;

  /**
   * 工单数量（回填：随工单）
   */
  prodOrderQty?: number;

  /**
   * 序列号（回填：随工单）
   */
  serialCode?: string;

  /**
   * PCBA明细列表（子表，级联保存）
   */
  lines?: PcbaOutputLineCreate[];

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
 * PcbaOutputHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PcbaOutputHeaderExport
 * @description 对应后端 TaktPcbaOutputHeaderExportDto
 */
export interface PcbaOutputHeaderExport {
  /**
   * PcbaOutputHeaderID
   */
  pcbaOutputHeaderId: string;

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
   * 生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory: string;

  /**
   * 生产日期
   */
  prodDate: string;

  /**
   * 班长（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  teamLeaderEmployeeId?: string;

  /**
   * 班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  teamLeaderName?: string;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode）
   */
  prodOrderCode: string;

  /**
   * 机种（回填：随工单）
   */
  modelCode: string;

  /**
   * 物料编码（回填：随工单）
   */
  materialCode: string;

  /**
   * 批次（回填：随工单）
   */
  prodBatch?: string;

  /**
   * 工单数量（回填：随工单）
   */
  prodOrderQty: number;

  /**
   * 序列号（回填：随工单）
   */
  serialCode?: string;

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

