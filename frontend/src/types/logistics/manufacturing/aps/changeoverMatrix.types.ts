// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/aps
// 文件名称：changeoverMatrix.types.ts
// 创建时间：2026-07-13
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

/**
 * 换型矩阵（工作中心 + 前产品 → 后产品的换型时间）
 * 对应前端 TaktChangeoverMatrixDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ChangeoverMatrix
 * @description 对应后端 TaktChangeoverMatrixDto
 */
export interface ChangeoverMatrix extends CompanyDtoBase {

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode?: string;

  /**
   * 换型前物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  fromMaterialCode?: string;

  /**
   * 换型后物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  toMaterialCode?: string;

  /**
   * 换型时间（分钟）
   */
  changeoverMinutes?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  matrixStatus?: number;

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
 * ChangeoverMatrix 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ChangeoverMatrixExport
 * @description 对应后端 TaktChangeoverMatrixExportDto
 */
export interface ChangeoverMatrixExport {
  /**
   * ChangeoverMatrixID
   */
  changeoverMatrixId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）
   */
  workCenterCode: string;

  /**
   * 换型前物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  fromMaterialCode: string;

  /**
   * 换型后物料编码（关联 TaktGeneralMaterial.MaterialCode，选项 TaktGeneralMaterials/options）
   */
  toMaterialCode: string;

  /**
   * 换型时间（分钟）
   */
  changeoverMinutes: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  matrixStatus: number;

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
 * ChangeoverMatrixQuery
 * @description 对应后端 TaktChangeoverMatrixQueryDto
 */
export interface ChangeoverMatrixQuery extends TaktPagedQuery {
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
   * /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode） ///
   */
  workCenterCode?: string;

  /**
   * /// 换型前物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  fromMaterialCode?: string;

  /**
   * /// 换型后物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  toMaterialCode?: string;

  /**
   * /// 换型时间（分钟） ///
   */
  changeoverMinutes?: number;

  /**
   * /// 状态（字典 sys_normal_disable；1=启用，0=禁用） ///
   */
  matrixStatus?: number;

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
 * ChangeoverMatrixCreate
 * @description 对应后端 TaktChangeoverMatrixCreateDto
 */
export interface ChangeoverMatrixCreate {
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
   * /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode） ///
   */
  workCenterCode: string;

  /**
   * /// 换型前物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  fromMaterialCode: string;

  /**
   * /// 换型后物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  toMaterialCode: string;

  /**
   * /// 换型时间（分钟） ///
   */
  changeoverMinutes: number;

  /**
   * /// 状态（字典 sys_normal_disable；1=启用，0=禁用） ///
   */
  matrixStatus: number;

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
 * ChangeoverMatrixUpdate
 * @description 对应后端 TaktChangeoverMatrixUpdateDto
 */
export interface ChangeoverMatrixUpdate extends ChangeoverMatrixCreate {
  /**
   * /// ChangeoverMatrixID（标识要更新的实体） ///
   */
  changeoverMatrixId: string;
}
