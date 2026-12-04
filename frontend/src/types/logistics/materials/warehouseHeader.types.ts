// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/materials
// 文件名称：warehouseHeader.types.ts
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
import type { WarehouseBinLocationUpdate } from '@/types/logistics/materials/warehouseBinLocation.types';

/**
 * Takt仓库主数据主表实体（公司级；按工厂划分仓储地点；一对多库位）
 * 对应前端 TaktWarehouseHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 WarehouseHeader
 * @description 对应后端 TaktWarehouseHeaderDto
 */
export interface WarehouseHeader extends CompanyDtoBase {
  /**
   * WarehouseHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  warehouseHeaderId: string;

  /**
   * 存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）
   */
  warehouseCode: string;

  /**
   * 仓库名称
   */
  warehouseName: string;

  /**
   * 仓库简称
   */
  warehouseShortName?: string;

  /**
   * 仓库地址（address）
   */
  address?: string;

  /**
   * 联系人（contact_person）
   */
  contactPerson?: string;

  /**
   * 联系电话（contact_phone）
   */
  contactPhone?: string;

  /**
   * 仓库负责人（选项 TaktUsers/options；DictValue=Id）
   */
  managerUserId?: string;

  /**
   * 仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）
   */
  managerUserName?: string;

  /**
   * 虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）
   */
  isVirtual: number;

  /**
   * 仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）
   */
  warehouseType: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn: number;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder: number;

  /**
   * 仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  warehouseStatus: number;

  /**
   * 库位列表（主子表关系；TaktWarehouseBinLocation） （子表：TaktWarehouseBinLocation）
   */
  binLocations?: WarehouseBinLocation[];

}

/**
 * WarehouseHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 WarehouseHeaderQuery
 * @description 对应后端 TaktWarehouseHeaderQueryDto
 */
export interface WarehouseHeaderQuery extends TaktPagedQuery {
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
   * 存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）
   */
  warehouseCode?: string;

  /**
   * 仓库名称
   */
  warehouseName?: string;

  /**
   * 仓库简称
   */
  warehouseShortName?: string;

  /**
   * 仓库地址（address）
   */
  address?: string;

  /**
   * 联系人（contact_person）
   */
  contactPerson?: string;

  /**
   * 联系电话（contact_phone）
   */
  contactPhone?: string;

  /**
   * 仓库负责人（选项 TaktUsers/options；DictValue=Id）
   */
  managerUserId?: string;

  /**
   * 仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）
   */
  managerUserName?: string;

  /**
   * 虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）
   */
  isVirtual?: number;

  /**
   * 仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）
   */
  warehouseType?: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn?: number;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder?: number;

  /**
   * 仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  warehouseStatus?: number;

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
 * 创建WarehouseHeader DTO
 * 对应前端 WarehouseHeaderCreate
 * @description 对应后端 TaktWarehouseHeaderCreateDto
 */
export interface WarehouseHeaderCreate {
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
   * 存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）
   */
  warehouseCode: string;

  /**
   * 仓库名称
   */
  warehouseName: string;

  /**
   * 仓库简称
   */
  warehouseShortName?: string;

  /**
   * 仓库地址（address）
   */
  address?: string;

  /**
   * 联系人（contact_person）
   */
  contactPerson?: string;

  /**
   * 联系电话（contact_phone）
   */
  contactPhone?: string;

  /**
   * 仓库负责人（选项 TaktUsers/options；DictValue=Id）
   */
  managerUserId?: string;

  /**
   * 仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）
   */
  managerUserName?: string;

  /**
   * 虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）
   */
  isVirtual: number;

  /**
   * 仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）
   */
  warehouseType: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn: number;

  /**
   * 仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  warehouseStatus: number;

  /**
   * 库位列表（主子表关系；TaktWarehouseBinLocation）（子表，级联保存）
   */
  binLocations?: WarehouseBinLocationCreate[];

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
 * 更新WarehouseHeader DTO
 * 继承 TaktWarehouseHeaderCreateDto，添加 WarehouseHeaderId 字段
 * 对应前端 WarehouseHeaderUpdate
 * @description 对应后端 TaktWarehouseHeaderUpdateDto
 */
export interface WarehouseHeaderUpdate extends WarehouseHeaderCreate {
  /**
   * WarehouseHeaderID（标识要更新的实体）
   */
  warehouseHeaderId: string;

  /**
   * 库位列表（主子表关系；TaktWarehouseBinLocation）（子表，级联保存）
   */
  binLocations?: WarehouseBinLocationUpdate[];

}

/**
 * WarehouseHeader 状态更新 DTO
 * 对应前端 WarehouseHeaderStatus
 * @description 对应后端 TaktWarehouseHeaderStatusDto
 */
export interface WarehouseHeaderStatus {
  /**
   * WarehouseHeaderID
   */
  warehouseHeaderId: string;

  /**
   * 仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  warehouseStatus: number;

}

/**
 * WarehouseHeader 排序更新 DTO
 * 对应前端 WarehouseHeaderSort
 * @description 对应后端 TaktWarehouseHeaderSortDto
 */
export interface WarehouseHeaderSort {
  /**
   * WarehouseHeaderID
   */
  warehouseHeaderId: string;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder: number;

}

/**
 * WarehouseHeader 内置更新 DTO
 * 对应前端 WarehouseHeaderBuiltIn
 * @description 对应后端 TaktWarehouseHeaderBuiltInDto
 */
export interface WarehouseHeaderBuiltIn {
  /**
   * WarehouseHeaderID
   */
  warehouseHeaderId: string;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否）
   */
  isBuiltIn: number;

}

/**
 * WarehouseHeader 导入模板行 DTO
 * 对应前端 WarehouseHeaderTemplate
 * @description 对应后端 TaktWarehouseHeaderTemplateDto
 */
export interface WarehouseHeaderTemplate {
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
   * 存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）
   */
  warehouseCode?: string;

  /**
   * 仓库名称
   */
  warehouseName?: string;

  /**
   * 仓库简称
   */
  warehouseShortName?: string;

  /**
   * 仓库地址（address）
   */
  address?: string;

  /**
   * 联系人（contact_person）
   */
  contactPerson?: string;

  /**
   * 联系电话（contact_phone）
   */
  contactPhone?: string;

  /**
   * 仓库负责人（选项 TaktUsers/options；DictValue=Id）
   */
  managerUserId?: string;

  /**
   * 仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）
   */
  managerUserName?: string;

  /**
   * 虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）
   */
  isVirtual?: number;

  /**
   * 仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）
   */
  warehouseType?: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn?: number;

  /**
   * 仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  warehouseStatus?: number;

  /**
   * 库位列表（主子表关系；TaktWarehouseBinLocation）（子表，级联保存）
   */
  binLocations?: WarehouseBinLocationCreate[];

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
 * WarehouseHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 WarehouseHeaderImport
 * @description 对应后端 TaktWarehouseHeaderImportDto
 */
export interface WarehouseHeaderImport {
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
   * 存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）
   */
  warehouseCode?: string;

  /**
   * 仓库名称
   */
  warehouseName?: string;

  /**
   * 仓库简称
   */
  warehouseShortName?: string;

  /**
   * 仓库地址（address）
   */
  address?: string;

  /**
   * 联系人（contact_person）
   */
  contactPerson?: string;

  /**
   * 联系电话（contact_phone）
   */
  contactPhone?: string;

  /**
   * 仓库负责人（选项 TaktUsers/options；DictValue=Id）
   */
  managerUserId?: string;

  /**
   * 仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）
   */
  managerUserName?: string;

  /**
   * 虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）
   */
  isVirtual?: number;

  /**
   * 仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）
   */
  warehouseType?: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn?: number;

  /**
   * 仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  warehouseStatus?: number;

  /**
   * 库位列表（主子表关系；TaktWarehouseBinLocation）（子表，级联保存）
   */
  binLocations?: WarehouseBinLocationCreate[];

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
 * WarehouseHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 WarehouseHeaderExport
 * @description 对应后端 TaktWarehouseHeaderExportDto
 */
export interface WarehouseHeaderExport {
  /**
   * WarehouseHeaderID
   */
  warehouseHeaderId: string;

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
   * 存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）
   */
  warehouseCode: string;

  /**
   * 仓库名称
   */
  warehouseName: string;

  /**
   * 仓库简称
   */
  warehouseShortName?: string;

  /**
   * 仓库地址（address）
   */
  address?: string;

  /**
   * 联系人（contact_person）
   */
  contactPerson?: string;

  /**
   * 联系电话（contact_phone）
   */
  contactPhone?: string;

  /**
   * 仓库负责人（选项 TaktUsers/options；DictValue=Id）
   */
  managerUserId?: string;

  /**
   * 仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）
   */
  managerUserName?: string;

  /**
   * 虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）
   */
  isVirtual: number;

  /**
   * 仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）
   */
  warehouseType: number;

  /**
   * 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
   */
  isBuiltIn: number;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder: number;

  /**
   * 仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  warehouseStatus: number;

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

