// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/materials
// 文件名称：materialPlant.types.ts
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
 * Takt工厂物料实体 <para>业务唯一键（新增/更新匹配）：TenantCode+CompanyCode+PlantCode+MaterialCode。</para>
 * 对应前端 TaktMaterialPlantDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MaterialPlant
 * @description 对应后端 TaktMaterialPlantDto
 */
export interface MaterialPlant extends CompanyDtoBase {
  /**
   * MaterialPlantID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  materialPlantId: string;

  /**
   * 物料编码（选项 TaktGeneralMaterials/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode→CultureCode 取 TaktMaterialDescription.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）
   */
  industrySector: string;

  /**
   * 物料层级
   */
  materialHierarchy?: string;

  /**
   * 物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）
   */
  materialGroup: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup: string;

  /**
   * 采购类型（字典 logistics_procurement_type；E=自制生产，F=外部采购，X=两种采购类型；默认 F）
   */
  purchaseType: string;

  /**
   * 特殊采购（字典 logistics_procurement_special_procurement_type；0=无，10=寄售，30=外协加工，50=虚设品号；默认 0）
   */
  specialProcurement: number;

  /**
   * 是否散装（字典 sys_yes_no；0=否，1=是）
   */
  isBulk: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity: number;

  /**
   * 舍入值（基本单位数量，用于数量舍入，整数）
   */
  roundingValue: number;

  /**
   * 计划交货时间（天数，整数）
   */
  plannedDeliveryTimeDays: number;

  /**
   * 自制生产天数（内部生产所需天数，支持 1 位小数，如 0.5、2.5）
   */
  inHouseProductionDays: number;

  /**
   * 制造商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  manufacturer?: string;

  /**
   * 制造商物料编码（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）
   */
  manufacturerMaterialCode?: string;

  /**
   * 币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
   */
  currencyCode: string;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl: string;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 移动价格（decimal，4 位小数）
   */
  movingPrice: number;

  /**
   * 差异码（6）
   */
  differenceCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenter: string;

  /**
   * 当前库存（基本单位数量，decimal，4 位小数）
   */
  currentStock: number;

  /**
   * 生产仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  productionWarehouseCode: string;

  /**
   * 采购仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  purchasingWarehouseCode: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation: string;

  /**
   * 是否需检验（字典 sys_yes_no；0=否，1=是）
   */
  requiresInspection: number;

  /**
   * 批次标识（字典 sys_yes_no；0=否，1=是）
   */
  isBatch: number;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 物料状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  materialStatus: number;

}


/**
 * MaterialPlant 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MaterialPlantQuery
 * @description 对应后端 TaktMaterialPlantQueryDto
 */
export interface MaterialPlantQuery extends TaktPagedQuery {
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
   * 物料编码（选项 TaktGeneralMaterials/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode→CultureCode 取 TaktMaterialDescription.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）
   */
  industrySector?: string;

  /**
   * 物料层级
   */
  materialHierarchy?: string;

  /**
   * 物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）
   */
  materialGroup?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 采购类型（字典 logistics_procurement_type；E=自制生产，F=外部采购，X=两种采购类型；默认 F）
   */
  purchaseType?: string;

  /**
   * 特殊采购（字典 logistics_procurement_special_procurement_type；0=无，10=寄售，30=外协加工，50=虚设品号；默认 0）
   */
  specialProcurement?: number;

  /**
   * 是否散装（字典 sys_yes_no；0=否，1=是）
   */
  isBulk?: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity?: number;

  /**
   * 舍入值（基本单位数量，用于数量舍入，整数）
   */
  roundingValue?: number;

  /**
   * 计划交货时间（天数，整数）
   */
  plannedDeliveryTimeDays?: number;

  /**
   * 自制生产天数（内部生产所需天数，支持 1 位小数，如 0.5、2.5）
   */
  inHouseProductionDays?: number;

  /**
   * 制造商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  manufacturer?: string;

  /**
   * 制造商物料编码（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）
   */
  manufacturerMaterialCode?: string;

  /**
   * 币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
   */
  currencyCode?: string;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl?: string;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 移动价格（decimal，4 位小数）
   */
  movingPrice?: number;

  /**
   * 差异码（6）
   */
  differenceCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenter?: string;

  /**
   * 当前库存（基本单位数量，decimal，4 位小数）
   */
  currentStock?: number;

  /**
   * 生产仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  productionWarehouseCode?: string;

  /**
   * 采购仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  purchasingWarehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 是否需检验（字典 sys_yes_no；0=否，1=是）
   */
  requiresInspection?: number;

  /**
   * 批次标识（字典 sys_yes_no；0=否，1=是）
   */
  isBatch?: number;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 物料状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  materialStatus?: number;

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
 * 创建MaterialPlant DTO
 * 对应前端 MaterialPlantCreate
 * @description 对应后端 TaktMaterialPlantCreateDto
 */
export interface MaterialPlantCreate {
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
   * 物料编码（选项 TaktGeneralMaterials/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode→CultureCode 取 TaktMaterialDescription.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）
   */
  industrySector: string;

  /**
   * 物料层级
   */
  materialHierarchy?: string;

  /**
   * 物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）
   */
  materialGroup: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup: string;

  /**
   * 采购类型（字典 logistics_procurement_type；E=自制生产，F=外部采购，X=两种采购类型；默认 F）
   */
  purchaseType: string;

  /**
   * 特殊采购（字典 logistics_procurement_special_procurement_type；0=无，10=寄售，30=外协加工，50=虚设品号；默认 0）
   */
  specialProcurement: number;

  /**
   * 是否散装（字典 sys_yes_no；0=否，1=是）
   */
  isBulk: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity: number;

  /**
   * 舍入值（基本单位数量，用于数量舍入，整数）
   */
  roundingValue: number;

  /**
   * 计划交货时间（天数，整数）
   */
  plannedDeliveryTimeDays: number;

  /**
   * 自制生产天数（内部生产所需天数，支持 1 位小数，如 0.5、2.5）
   */
  inHouseProductionDays: number;

  /**
   * 制造商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  manufacturer?: string;

  /**
   * 制造商物料编码（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）
   */
  manufacturerMaterialCode?: string;

  /**
   * 币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
   */
  currencyCode: string;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl: string;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 移动价格（decimal，4 位小数）
   */
  movingPrice: number;

  /**
   * 差异码（6）
   */
  differenceCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenter: string;

  /**
   * 当前库存（基本单位数量，decimal，4 位小数）
   */
  currentStock: number;

  /**
   * 生产仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  productionWarehouseCode: string;

  /**
   * 采购仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  purchasingWarehouseCode: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation: string;

  /**
   * 是否需检验（字典 sys_yes_no；0=否，1=是）
   */
  requiresInspection: number;

  /**
   * 批次标识（字典 sys_yes_no；0=否，1=是）
   */
  isBatch: number;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 物料状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  materialStatus: number;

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
 * 更新MaterialPlant DTO
 * 继承 TaktMaterialPlantCreateDto，添加 MaterialPlantId 字段
 * 对应前端 MaterialPlantUpdate
 * @description 对应后端 TaktMaterialPlantUpdateDto
 */
export interface MaterialPlantUpdate extends MaterialPlantCreate {
  /**
   * MaterialPlantID（标识要更新的实体）
   */
  materialPlantId: string;

}


/**
 * MaterialPlant 状态更新 DTO
 * 对应前端 MaterialPlantStatus
 * @description 对应后端 TaktMaterialPlantStatusDto
 */
export interface MaterialPlantStatus {
  /**
   * MaterialPlantID
   */
  materialPlantId: string;

  /**
   * 物料状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  materialStatus: number;

}


/**
 * MaterialPlant 导入模板行 DTO
 * 对应前端 MaterialPlantTemplate
 * @description 对应后端 TaktMaterialPlantTemplateDto
 */
export interface MaterialPlantTemplate {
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
   * 物料编码（选项 TaktGeneralMaterials/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode→CultureCode 取 TaktMaterialDescription.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）
   */
  industrySector?: string;

  /**
   * 物料层级
   */
  materialHierarchy?: string;

  /**
   * 物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）
   */
  materialGroup?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 采购类型（字典 logistics_procurement_type；E=自制生产，F=外部采购，X=两种采购类型；默认 F）
   */
  purchaseType?: string;

  /**
   * 特殊采购（字典 logistics_procurement_special_procurement_type；0=无，10=寄售，30=外协加工，50=虚设品号；默认 0）
   */
  specialProcurement?: number;

  /**
   * 是否散装（字典 sys_yes_no；0=否，1=是）
   */
  isBulk?: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity?: number;

  /**
   * 舍入值（基本单位数量，用于数量舍入，整数）
   */
  roundingValue?: number;

  /**
   * 计划交货时间（天数，整数）
   */
  plannedDeliveryTimeDays?: number;

  /**
   * 自制生产天数（内部生产所需天数，支持 1 位小数，如 0.5、2.5）
   */
  inHouseProductionDays?: number;

  /**
   * 制造商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  manufacturer?: string;

  /**
   * 制造商物料编码（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）
   */
  manufacturerMaterialCode?: string;

  /**
   * 币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
   */
  currencyCode?: string;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl?: string;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 移动价格（decimal，4 位小数）
   */
  movingPrice?: number;

  /**
   * 差异码（6）
   */
  differenceCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenter?: string;

  /**
   * 当前库存（基本单位数量，decimal，4 位小数）
   */
  currentStock?: number;

  /**
   * 生产仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  productionWarehouseCode?: string;

  /**
   * 采购仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  purchasingWarehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 是否需检验（字典 sys_yes_no；0=否，1=是）
   */
  requiresInspection?: number;

  /**
   * 批次标识（字典 sys_yes_no；0=否，1=是）
   */
  isBatch?: number;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 物料状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  materialStatus?: number;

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
 * MaterialPlant 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MaterialPlantImport
 * @description 对应后端 TaktMaterialPlantImportDto
 */
export interface MaterialPlantImport {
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
   * 物料编码（选项 TaktGeneralMaterials/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode→CultureCode 取 TaktMaterialDescription.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）
   */
  industrySector?: string;

  /**
   * 物料层级
   */
  materialHierarchy?: string;

  /**
   * 物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）
   */
  materialGroup?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup?: string;

  /**
   * 采购类型（字典 logistics_procurement_type；E=自制生产，F=外部采购，X=两种采购类型；默认 F）
   */
  purchaseType?: string;

  /**
   * 特殊采购（字典 logistics_procurement_special_procurement_type；0=无，10=寄售，30=外协加工，50=虚设品号；默认 0）
   */
  specialProcurement?: number;

  /**
   * 是否散装（字典 sys_yes_no；0=否，1=是）
   */
  isBulk?: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity?: number;

  /**
   * 舍入值（基本单位数量，用于数量舍入，整数）
   */
  roundingValue?: number;

  /**
   * 计划交货时间（天数，整数）
   */
  plannedDeliveryTimeDays?: number;

  /**
   * 自制生产天数（内部生产所需天数，支持 1 位小数，如 0.5、2.5）
   */
  inHouseProductionDays?: number;

  /**
   * 制造商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  manufacturer?: string;

  /**
   * 制造商物料编码（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）
   */
  manufacturerMaterialCode?: string;

  /**
   * 币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
   */
  currencyCode?: string;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl?: string;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit?: number;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 移动价格（decimal，4 位小数）
   */
  movingPrice?: number;

  /**
   * 差异码（6）
   */
  differenceCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenter?: string;

  /**
   * 当前库存（基本单位数量，decimal，4 位小数）
   */
  currentStock?: number;

  /**
   * 生产仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  productionWarehouseCode?: string;

  /**
   * 采购仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  purchasingWarehouseCode?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation?: string;

  /**
   * 是否需检验（字典 sys_yes_no；0=否，1=是）
   */
  requiresInspection?: number;

  /**
   * 批次标识（字典 sys_yes_no；0=否，1=是）
   */
  isBatch?: number;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 物料状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  materialStatus?: number;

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
 * MaterialPlant 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MaterialPlantExport
 * @description 对应后端 TaktMaterialPlantExportDto
 */
export interface MaterialPlantExport {
  /**
   * MaterialPlantID
   */
  materialPlantId: string;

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
   * 物料编码（选项 TaktGeneralMaterials/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode→CultureCode 取 TaktMaterialDescription.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 物料规格（回填：随物料）
   */
  materialSpecification?: string;

  /**
   * 行业领域（字典 logistics_materials_industry_sector；A=工厂工程/装备制造，C=化工，M=机械工程，P=制药/医药）
   */
  industrySector: string;

  /**
   * 物料层级
   */
  materialHierarchy?: string;

  /**
   * 物料组（选项 TaktMaterialGroups/options；DictValue=MaterialGroupCode）
   */
  materialGroup: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
   */
  baseUnit: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）
   */
  purchaseGroup: string;

  /**
   * 采购类型（字典 logistics_procurement_type；E=自制生产，F=外部采购，X=两种采购类型；默认 F）
   */
  purchaseType: string;

  /**
   * 特殊采购（字典 logistics_procurement_special_procurement_type；0=无，10=寄售，30=外协加工，50=虚设品号；默认 0）
   */
  specialProcurement: number;

  /**
   * 是否散装（字典 sys_yes_no；0=否，1=是）
   */
  isBulk: number;

  /**
   * 最小起订量（基本单位数量，整数）
   */
  minOrderQuantity: number;

  /**
   * 舍入值（基本单位数量，用于数量舍入，整数）
   */
  roundingValue: number;

  /**
   * 计划交货时间（天数，整数）
   */
  plannedDeliveryTimeDays: number;

  /**
   * 自制生产天数（内部生产所需天数，支持 1 位小数，如 0.5、2.5）
   */
  inHouseProductionDays: number;

  /**
   * 制造商（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  manufacturer?: string;

  /**
   * 制造商物料编码（选项 TaktManufacturerMaterials/options；DictValue=ManufacturerMaterialCode）
   */
  manufacturerMaterialCode?: string;

  /**
   * 币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等）
   */
  currencyCode: string;

  /**
   * 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
   */
  priceControl: string;

  /**
   * 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
   */
  priceUnit: number;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 移动价格（decimal，4 位小数）
   */
  movingPrice: number;

  /**
   * 差异码（6）
   */
  differenceCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenter: string;

  /**
   * 当前库存（基本单位数量，decimal，4 位小数）
   */
  currentStock: number;

  /**
   * 生产仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  productionWarehouseCode: string;

  /**
   * 采购仓库编码（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  purchasingWarehouseCode: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode）
   */
  binLocation: string;

  /**
   * 是否需检验（字典 sys_yes_no；0=否，1=是）
   */
  requiresInspection: number;

  /**
   * 批次标识（字典 sys_yes_no；0=否，1=是）
   */
  isBatch: number;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 物料状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）
   */
  materialStatus: number;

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

