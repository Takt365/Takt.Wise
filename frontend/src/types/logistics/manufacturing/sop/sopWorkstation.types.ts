// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/sop
// 文件名称：sopWorkstation.types.ts
// 创建时间：2026-06-15
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/sop 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * SOP 工位主数据实体
 * 对应前端 TaktSopWorkstationDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SopWorkstation
 * @description 对应后端 TaktSopWorkstationDto
 */
export interface SopWorkstation extends CompanyDtoBase {

  /**
   * 工位编码（工厂内唯一）
   */
  workstationCode?: string;

  /**
   * 工位名称
   */
  workstationName?: string;

  /**
   * 工作中心
   */
  workCenter?: string;

  /**
   * 生产线
   */
  productionLine?: string;

  /**
   * 工位类型（1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他；字典 sys_workstation_type）
   */
  workstationType?: number;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType?: number;

  /**
   * 启用状态（字典 sys_normal_disable，0=停用，1=启用）
   */
  workstationStatus?: number;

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
 * SopWorkstation 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SopWorkstationExport
 * @description 对应后端 TaktSopWorkstationExportDto
 */
export interface SopWorkstationExport {
  /**
   * SopWorkstationID
   */
  sopWorkstationId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码
   */
  plantCode: string;

  /**
   * 工位编码（工厂内唯一）
   */
  workstationCode: string;

  /**
   * 工位名称
   */
  workstationName: string;

  /**
   * 工作中心
   */
  workCenter?: string;

  /**
   * 生产线
   */
  productionLine?: string;

  /**
   * 工位类型（1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他；字典 sys_workstation_type）
   */
  workstationType: number;

  /**
   * 工艺段类型（1=SMT，2=自插，3=手插，4=修正，5=总装；字典 logistics_manufacturing_process_segment_type）
   */
  processSegmentType: number;

  /**
   * 启用状态（字典 sys_normal_disable，0=停用，1=启用）
   */
  workstationStatus: number;

  /**
   * 排序号
   */
  sortOrder: number;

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
 * SopWorkstationQuery
 * @description 对应后端 TaktSopWorkstationQueryDto
 */
export interface SopWorkstationQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司代码 ///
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
   * /// 工位编码（工厂内唯一） ///
   */
  workstationCode?: string;

  /**
   * /// 工位名称 ///
   */
  workstationName?: string;

  /**
   * /// 工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode） ///
   */
  workCenter?: string;

  /**
   * /// 生产班组 ///
   */
  productionLine?: string;

  /**
   * /// 工位类型（字典 sys_workstation_type；1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他） ///
   */
  workstationType?: number;

  /**
   * /// 工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装） ///
   */
  processSegmentType?: number;

  /**
   * /// 启用状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定） ///
   */
  workstationStatus?: number;

  /**
   * /// 排序号（回填） ///
   */
  sortOrder?: number;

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
 * SopWorkstationCreate
 * @description 对应后端 TaktSopWorkstationCreateDto
 */
export interface SopWorkstationCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode） ///
   */
  plantCode: string;

  /**
   * /// 工位编码（工厂内唯一） ///
   */
  workstationCode: string;

  /**
   * /// 工位名称 ///
   */
  workstationName: string;

  /**
   * /// 工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode） ///
   */
  workCenter?: string;

  /**
   * /// 生产班组 ///
   */
  productionLine?: string;

  /**
   * /// 工位类型（字典 sys_workstation_type；1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他） ///
   */
  workstationType: number;

  /**
   * /// 工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装） ///
   */
  processSegmentType: number;

  /**
   * /// 启用状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定） ///
   */
  workstationStatus: number;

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
 * SopWorkstationUpdate
 * @description 对应后端 TaktSopWorkstationUpdateDto
 */
export interface SopWorkstationUpdate extends SopWorkstationCreate {
  /**
   * /// SopWorkstationID（标识要更新的实体） ///
   */
  sopWorkstationId: string;
}
