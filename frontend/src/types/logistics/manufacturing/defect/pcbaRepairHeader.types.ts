// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/defect
// 文件名称：pcbaRepairHeader.types.ts
// 创建时间：2026-07-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/defect 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * PCBA改修日报实体 不良率(%) = 明细不良数量合计 ÷ 明细生产实绩合计 × 100%；直行率(%) = (生产实绩 - 不良数量) ÷ 生产实绩 × 100%。
 * 对应前端 TaktPcbaRepairHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PcbaRepairHeader
 * @description 对应后端 TaktPcbaRepairHeaderDto
 */
export interface PcbaRepairHeader extends CompanyDtoBase {

  /**
   * 生产类别（字典 logistics_manufacturing_prod_category，存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory?: string;

  /**
   * 生产日期
   */
  prodDate?: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options，存 TeamCode，ExtValue=PlantCode 过滤）
   */
  TeamCode?: string;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）
   */
  shiftNo?: number;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options，按 PlantCode 过滤）
   */
  prodOrderCode?: string;

  /**
   * 工单数量
   */
  prodOrderQty?: number;

  /**
   * 机种
   */
  modelCode?: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料编码
   */
  materialCode?: string;

  /**
   * PCBA改修明细列表（子表，级联保存）
   */
  pcbaRepairDetails?: PcbaRepairLineCreate[];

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
 * PcbaRepairHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PcbaRepairHeaderExport
 * @description 对应后端 TaktPcbaRepairHeaderExportDto
 */
export interface PcbaRepairHeaderExport {
  /**
   * PcbaRepairHeaderID
   */
  pcbaRepairHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（回填：随工单）
   */
  plantCode: string;

  /**
   * 生产类别（字典 logistics_manufacturing_prod_category，存 DictValue：EPP/FPP/RWP/MDP/CPP）
   */
  prodCategory: string;

  /**
   * 生产日期
   */
  prodDate: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options，存 TeamCode，ExtValue=PlantCode 过滤）
   */
  TeamCode: string;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）
   */
  shiftNo: number;

  /**
   * 工单类别（回填：随工单）
   */
  prodOrderType?: string;

  /**
   * 工单号（选项 TaktProductionOrders/options，按 PlantCode 过滤）
   */
  prodOrderCode: string;

  /**
   * 工单数量
   */
  prodOrderQty: number;

  /**
   * 机种
   */
  modelCode: string;

  /**
   * 批次
   */
  prodBatch?: string;

  /**
   * 物料编码
   */
  materialCode: string;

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
 * PCBA改修日报列表查询
 * 对应后端 TaktPcbaRepairHeaderQueryDto
 */
export interface PcbaRepairHeaderQuery extends TaktPagedQuery {
  /**
   * 生产日期（范围查询-开始）
   */
  prodDateStart?: string;

  /**
   * 生产日期（范围查询-结束）
   */
  prodDateEnd?: string;
}

/**
 * PcbaRepairHeaderCreate
 * @description 对应后端 TaktPcbaRepairHeaderCreateDto
 */
export interface PcbaRepairHeaderCreate {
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
   * /// 生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP） ///
   */
  prodCategory: string;

  /**
   * /// 生产日期 ///
   */
  prodDate: string;

  /**
   * /// 生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode） ///
   */
  teamCode: string;

  /**
   * /// 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班） ///
   */
  shiftNo: number;

  /**
   * /// 工单类别（回填：随工单） ///
   */
  prodOrderType?: string;

  /**
   * /// 工单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode，ExtValue=PlantCode） ///
   */
  prodOrderCode: string;

  /**
   * /// 工单数量 ///
   */
  prodOrderQty: number;

  /**
   * /// 机种 ///
   */
  modelCode: string;

  /**
   * /// 批次 ///
   */
  prodBatch?: string;

  /**
   * /// 物料编码 ///
   */
  materialCode: string;

  /**
   * /// PCBA改修明细列表（子表，级联保存） ///
   */
  pcbaRepairDetails?: PcbaRepairLineCreate[];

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
 * PcbaRepairHeaderUpdate
 * @description 对应后端 TaktPcbaRepairHeaderUpdateDto
 */
export interface PcbaRepairHeaderUpdate extends PcbaRepairHeaderCreate {
  /**
   * /// PcbaRepairHeaderID（标识要更新的实体） ///
   */
  pcbaRepairHeaderId: string;

  /**
   * /// PCBA改修明细列表（子表，级联保存） ///
   */
  pcbaRepairDetails?: PcbaRepairLineUpdate[];
}
