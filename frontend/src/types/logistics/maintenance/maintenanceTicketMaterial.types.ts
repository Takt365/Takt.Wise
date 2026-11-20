// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/maintenance
// 文件名称：ticketMaterial.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/maintenance 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 维护工单领料明细实体（主子表：挂载于维护工单）
 * 对应前端 TaktMaintenanceTicketMaterialDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MaintenanceTicketMaterial
 * @description 对应后端 TaktMaintenanceTicketMaterialDto
 */
export interface MaintenanceTicketMaterial extends CompanyDtoBase {
  /**
   * MaintenanceTicketMaterialID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  maintenanceTicketMaterialId: string;

  /**
   * 维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  maintenanceTicketHeaderId: string;

  /**
   * 维护工单名称（填充字段）
   */
  maintenanceTicketHeaderName?: string;

  /**
   * 维护工单号（冗余）
   */
  ticketCode: string;

  /**
   * 行号（步长10：10/20/30…）
   */
  lineNumber: number;

  /**
   * 物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）
   */
  materialId: string;

  /**
   * 物料名称（填充字段）
   */
  materialName?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 需求数量
   */
  requiredQuantity: number;

  /**
   * 已领数量
   */
  issuedQuantity: number;

  /**
   * 单位
   */
  materialUnit: string;

  /**
   * 单价
   */
  unitPrice: number;

  /**
   * 金额
   */
  amount: number;

  /**
   * 仓库编码
   */
  warehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 领料状态（0=待领料，1=部分领料，2=已领料）
   */
  issueStatus: number;

  /**
   * 领料时间
   */
  issueTime?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 维护工单（主表） （主表：TaktMaintenanceTicketHeader）
   */
  maintenanceTicketHeader?: MaintenanceTicketHeader;

  /**
   * 物料（工厂物料主数据） （主表：TaktMaterialPlant）
   */
  materialPlant?: MaterialPlant;

}


/**
 * MaintenanceTicketMaterial 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MaintenanceTicketMaterialQuery
 * @description 对应后端 TaktMaintenanceTicketMaterialQueryDto
 */
export interface MaintenanceTicketMaterialQuery extends TaktPagedQuery {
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
   * 维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  maintenanceTicketHeaderId?: string;

  /**
   * 维护工单号（冗余）
   */
  ticketCode?: string;

  /**
   * 行号（步长10：10/20/30…）
   */
  lineNumber?: number;

  /**
   * 物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）
   */
  materialId?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 需求数量
   */
  requiredQuantity?: number;

  /**
   * 已领数量
   */
  issuedQuantity?: number;

  /**
   * 单位
   */
  materialUnit?: string;

  /**
   * 单价
   */
  unitPrice?: number;

  /**
   * 金额
   */
  amount?: number;

  /**
   * 仓库编码
   */
  warehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 领料状态（0=待领料，1=部分领料，2=已领料）
   */
  issueStatus?: number;

  /**
   * 领料时间（范围查询-开始）
   */
  issueTimeStart?: string;

  /**
   * 领料时间（范围查询-结束）
   */
  issueTimeEnd?: string;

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
 * 创建MaintenanceTicketMaterial DTO
 * 对应前端 MaintenanceTicketMaterialCreate
 * @description 对应后端 TaktMaintenanceTicketMaterialCreateDto
 */
export interface MaintenanceTicketMaterialCreate {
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
   * 维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  maintenanceTicketHeaderId: string;

  /**
   * 维护工单号（冗余）
   */
  ticketCode: string;

  /**
   * 行号（步长10：10/20/30…）
   */
  lineNumber: number;

  /**
   * 物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）
   */
  materialId: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 需求数量
   */
  requiredQuantity: number;

  /**
   * 已领数量
   */
  issuedQuantity: number;

  /**
   * 单位
   */
  materialUnit: string;

  /**
   * 单价
   */
  unitPrice: number;

  /**
   * 金额
   */
  amount: number;

  /**
   * 仓库编码
   */
  warehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 领料状态（0=待领料，1=部分领料，2=已领料）
   */
  issueStatus: number;

  /**
   * 领料时间
   */
  issueTime?: string;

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
 * 更新MaintenanceTicketMaterial DTO
 * 继承 TaktMaintenanceTicketMaterialCreateDto，添加 MaintenanceTicketMaterialId 字段
 * 对应前端 MaintenanceTicketMaterialUpdate
 * @description 对应后端 TaktMaintenanceTicketMaterialUpdateDto
 */
export interface MaintenanceTicketMaterialUpdate extends MaintenanceTicketMaterialCreate {
  /**
   * MaintenanceTicketMaterialID（标识要更新的实体）
   */
  maintenanceTicketMaterialId: string;

}


/**
 * MaintenanceTicketMaterial 状态更新 DTO
 * 对应前端 MaintenanceTicketMaterialStatus
 * @description 对应后端 TaktMaintenanceTicketMaterialStatusDto
 */
export interface MaintenanceTicketMaterialStatus {
  /**
   * MaintenanceTicketMaterialID
   */
  maintenanceTicketMaterialId: string;

  /**
   * 领料状态（0=待领料，1=部分领料，2=已领料）
   */
  issueStatus: number;

}


/**
 * MaintenanceTicketMaterial 作废/撤销作废 DTO
 * 对应前端 MaintenanceTicketMaterialObsolete
 * @description 对应后端 TaktMaintenanceTicketMaterialObsoleteDto
 */
export interface MaintenanceTicketMaterialObsolete {
  /**
   * MaintenanceTicketMaterialID
   */
  maintenanceTicketMaterialId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * MaintenanceTicketMaterial 导入模板行 DTO
 * 对应前端 MaintenanceTicketMaterialTemplate
 * @description 对应后端 TaktMaintenanceTicketMaterialTemplateDto
 */
export interface MaintenanceTicketMaterialTemplate {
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
   * 维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  maintenanceTicketHeaderId?: string;

  /**
   * 维护工单号（冗余）
   */
  ticketCode?: string;

  /**
   * 行号（步长10：10/20/30…）
   */
  lineNumber?: number;

  /**
   * 物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）
   */
  materialId?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 需求数量
   */
  requiredQuantity?: number;

  /**
   * 已领数量
   */
  issuedQuantity?: number;

  /**
   * 单位
   */
  materialUnit?: string;

  /**
   * 单价
   */
  unitPrice?: number;

  /**
   * 金额
   */
  amount?: number;

  /**
   * 仓库编码
   */
  warehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 领料状态（0=待领料，1=部分领料，2=已领料）
   */
  issueStatus?: number;

  /**
   * 领料时间
   */
  issueTime?: string;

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
 * MaintenanceTicketMaterial 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MaintenanceTicketMaterialImport
 * @description 对应后端 TaktMaintenanceTicketMaterialImportDto
 */
export interface MaintenanceTicketMaterialImport {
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
   * 维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  maintenanceTicketHeaderId?: string;

  /**
   * 维护工单号（冗余）
   */
  ticketCode?: string;

  /**
   * 行号（步长10：10/20/30…）
   */
  lineNumber?: number;

  /**
   * 物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）
   */
  materialId?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 需求数量
   */
  requiredQuantity?: number;

  /**
   * 已领数量
   */
  issuedQuantity?: number;

  /**
   * 单位
   */
  materialUnit?: string;

  /**
   * 单价
   */
  unitPrice?: number;

  /**
   * 金额
   */
  amount?: number;

  /**
   * 仓库编码
   */
  warehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 领料状态（0=待领料，1=部分领料，2=已领料）
   */
  issueStatus?: number;

  /**
   * 领料时间
   */
  issueTime?: string;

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
 * MaintenanceTicketMaterial 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MaintenanceTicketMaterialExport
 * @description 对应后端 TaktMaintenanceTicketMaterialExportDto
 */
export interface MaintenanceTicketMaterialExport {
  /**
   * MaintenanceTicketMaterialID
   */
  maintenanceTicketMaterialId: string;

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
   * 维护工单ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  maintenanceTicketHeaderId: string;

  /**
   * 维护工单号（冗余）
   */
  ticketCode: string;

  /**
   * 行号（步长10：10/20/30…）
   */
  lineNumber: number;

  /**
   * 物料ID（关联工厂物料主数据，序列化为string以避免Javascript精度问题）
   */
  materialId: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 需求数量
   */
  requiredQuantity: number;

  /**
   * 已领数量
   */
  issuedQuantity: number;

  /**
   * 单位
   */
  materialUnit: string;

  /**
   * 单价
   */
  unitPrice: number;

  /**
   * 金额
   */
  amount: number;

  /**
   * 仓库编码
   */
  warehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 领料状态（0=待领料，1=部分领料，2=已领料）
   */
  issueStatus: number;

  /**
   * 领料时间
   */
  issueTime?: string;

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

