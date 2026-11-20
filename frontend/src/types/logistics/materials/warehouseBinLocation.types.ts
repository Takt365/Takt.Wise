// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/materials
// 文件名称：warehouseBinLocation.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/materials 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt仓库库位子表实体（公司级；从属于 TaktWarehouseHeader）
 * 对应前端 TaktWarehouseBinLocationDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 WarehouseBinLocation
 * @description 对应后端 TaktWarehouseBinLocationDto
 */
export interface WarehouseBinLocation extends CompanyDtoBase {
  /**
   * WarehouseBinLocationID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  warehouseBinLocationId: string;

  /**
   * 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
   */
  warehouseHeaderId: string;

  /**
   * 仓库主表 名称（填充字段）
   */
  warehouseHeaderName?: string;

  /**
   * 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
   */
  warehouseCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
   */
  locationCode: string;

  /**
   * 库位名称
   */
  locationName: string;

  /**
   * 库位类型（字典 logistics_materials_bin_location_type）
   */
  locationType: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 所属仓库主表（主子表关系） （主表：TaktWarehouseHeader）
   */
  warehouseHeader?: WarehouseHeader;

}


/**
 * WarehouseBinLocation 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 WarehouseBinLocationQuery
 * @description 对应后端 TaktWarehouseBinLocationQueryDto
 */
export interface WarehouseBinLocationQuery extends TaktPagedQuery {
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
   * 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
   */
  warehouseHeaderId?: string;

  /**
   * 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
   */
  locationCode?: string;

  /**
   * 库位名称
   */
  locationName?: string;

  /**
   * 库位类型（字典 logistics_materials_bin_location_type）
   */
  locationType?: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
 * 创建WarehouseBinLocation DTO
 * 对应前端 WarehouseBinLocationCreate
 * @description 对应后端 TaktWarehouseBinLocationCreateDto
 */
export interface WarehouseBinLocationCreate {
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
   * 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
   */
  warehouseHeaderId: string;

  /**
   * 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
   */
  warehouseCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
   */
  locationCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 库位名称
   */
  locationName: string;

  /**
   * 库位类型（字典 logistics_materials_bin_location_type）
   */
  locationType: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn: number;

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

}


/**
 * 更新WarehouseBinLocation DTO
 * 继承 TaktWarehouseBinLocationCreateDto，添加 WarehouseBinLocationId 字段
 * 对应前端 WarehouseBinLocationUpdate
 * @description 对应后端 TaktWarehouseBinLocationUpdateDto
 */
export interface WarehouseBinLocationUpdate extends WarehouseBinLocationCreate {
  /**
   * WarehouseBinLocationID（标识要更新的实体）
   */
  warehouseBinLocationId: string;

}


/**
 * WarehouseBinLocation 内置更新 DTO
 * 对应前端 WarehouseBinLocationBuiltIn
 * @description 对应后端 TaktWarehouseBinLocationBuiltInDto
 */
export interface WarehouseBinLocationBuiltIn {
  /**
   * WarehouseBinLocationID
   */
  warehouseBinLocationId: string;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否）
   */
  isBuiltIn: number;

}


/**
 * WarehouseBinLocation 作废/撤销作废 DTO
 * 对应前端 WarehouseBinLocationObsolete
 * @description 对应后端 TaktWarehouseBinLocationObsoleteDto
 */
export interface WarehouseBinLocationObsolete {
  /**
   * WarehouseBinLocationID
   */
  warehouseBinLocationId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * WarehouseBinLocation 导入模板行 DTO
 * 对应前端 WarehouseBinLocationTemplate
 * @description 对应后端 TaktWarehouseBinLocationTemplateDto
 */
export interface WarehouseBinLocationTemplate {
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
   * 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
   */
  warehouseHeaderId?: string;

  /**
   * 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
   */
  locationCode?: string;

  /**
   * 库位名称
   */
  locationName?: string;

  /**
   * 库位类型（字典 logistics_materials_bin_location_type）
   */
  locationType?: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn?: number;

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
 * WarehouseBinLocation 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 WarehouseBinLocationImport
 * @description 对应后端 TaktWarehouseBinLocationImportDto
 */
export interface WarehouseBinLocationImport {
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
   * 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
   */
  warehouseHeaderId?: string;

  /**
   * 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
   */
  locationCode?: string;

  /**
   * 库位名称
   */
  locationName?: string;

  /**
   * 库位类型（字典 logistics_materials_bin_location_type）
   */
  locationType?: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn?: number;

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
 * WarehouseBinLocation 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 WarehouseBinLocationExport
 * @description 对应后端 TaktWarehouseBinLocationExportDto
 */
export interface WarehouseBinLocationExport {
  /**
   * WarehouseBinLocationID
   */
  warehouseBinLocationId: string;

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
   * 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
   */
  warehouseHeaderId: string;

  /**
   * 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
   */
  warehouseCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
   */
  locationCode: string;

  /**
   * 库位名称
   */
  locationName: string;

  /**
   * 库位类型（字典 logistics_materials_bin_location_type）
   */
  locationType: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn: number;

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

