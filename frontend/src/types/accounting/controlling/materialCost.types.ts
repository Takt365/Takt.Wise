// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/controlling
// 文件名称：totalMaterialCost.types.ts
// 创建时间：2026-12-03
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/controlling 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 材料费表 一行对应一个工厂、一个会计期间、一个客户、一个利润中心、一个机种、一个物料。金额由业务计算后写入。 材料费比率 = 总材料费 ÷ 交易金额（交易金额为 0 时取 0）。
 * 对应前端 TaktMaterialCostDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 MaterialCost
 * @description 对应后端 TaktMaterialCostDto
 */
export interface MaterialCost extends CompanyDtoBase {
  /**
   * MaterialCostID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  materialCostId: string;

  /**
   * 会计期间（YYYY-MM）
   */
  periodCode: string;

  /**
   * 客户编码
   */
  customerCode: string;

  /**
   * 利润中心编码
   */
  profitCenterCode: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（本厂物料编码）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 交易数量
   */
  transactionQuantity: number;

  /**
   * 交易金额
   */
  transactionAmount: number;

  /**
   * 单位BOM成本
   */
  unitBomCost: number;

  /**
   * 总材料费
   */
  totalMaterialCost: number;

  /**
   * 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
   */
  materialCostRate: number;

}

/**
 * MaterialCost 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 MaterialCostQuery
 * @description 对应后端 TaktMaterialCostQueryDto
 */
export interface MaterialCostQuery extends TaktPagedQuery {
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
   * 会计期间（YYYY-MM）
   */
  periodCode?: string;

  /**
   * 客户编码
   */
  customerCode?: string;

  /**
   * 利润中心编码
   */
  profitCenterCode?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（本厂物料编码）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 交易数量
   */
  transactionQuantity?: number;

  /**
   * 交易金额
   */
  transactionAmount?: number;

  /**
   * 单位BOM成本
   */
  unitBomCost?: number;

  /**
   * 总材料费
   */
  totalMaterialCost?: number;

  /**
   * 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
   */
  materialCostRate?: number;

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
 * 创建MaterialCost DTO
 * 对应前端 MaterialCostCreate
 * @description 对应后端 TaktMaterialCostCreateDto
 */
export interface MaterialCostCreate {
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
   * 会计期间（YYYY-MM）
   */
  periodCode: string;

  /**
   * 客户编码
   */
  customerCode: string;

  /**
   * 利润中心编码
   */
  profitCenterCode: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（本厂物料编码）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 交易数量
   */
  transactionQuantity: number;

  /**
   * 交易金额
   */
  transactionAmount: number;

  /**
   * 单位BOM成本
   */
  unitBomCost: number;

  /**
   * 总材料费
   */
  totalMaterialCost: number;

  /**
   * 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
   */
  materialCostRate: number;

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
 * 更新MaterialCost DTO
 * 继承 TaktMaterialCostCreateDto，添加 MaterialCostId 字段
 * 对应前端 MaterialCostUpdate
 * @description 对应后端 TaktMaterialCostUpdateDto
 */
export interface MaterialCostUpdate extends MaterialCostCreate {
  /**
   * MaterialCostID（标识要更新的实体）
   */
  materialCostId: string;

}

/**
 * MaterialCost 导入模板行 DTO
 * 对应前端 MaterialCostTemplate
 * @description 对应后端 TaktMaterialCostTemplateDto
 */
export interface MaterialCostTemplate {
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
   * 会计期间（YYYY-MM）
   */
  periodCode?: string;

  /**
   * 客户编码
   */
  customerCode?: string;

  /**
   * 利润中心编码
   */
  profitCenterCode?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（本厂物料编码）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 交易数量
   */
  transactionQuantity?: number;

  /**
   * 交易金额
   */
  transactionAmount?: number;

  /**
   * 单位BOM成本
   */
  unitBomCost?: number;

  /**
   * 总材料费
   */
  totalMaterialCost?: number;

  /**
   * 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
   */
  materialCostRate?: number;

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
 * MaterialCost 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 MaterialCostImport
 * @description 对应后端 TaktMaterialCostImportDto
 */
export interface MaterialCostImport {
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
   * 会计期间（YYYY-MM）
   */
  periodCode?: string;

  /**
   * 客户编码
   */
  customerCode?: string;

  /**
   * 利润中心编码
   */
  profitCenterCode?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（本厂物料编码）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType?: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus?: string;

  /**
   * 交易数量
   */
  transactionQuantity?: number;

  /**
   * 交易金额
   */
  transactionAmount?: number;

  /**
   * 单位BOM成本
   */
  unitBomCost?: number;

  /**
   * 总材料费
   */
  totalMaterialCost?: number;

  /**
   * 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
   */
  materialCostRate?: number;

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
 * MaterialCost 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 MaterialCostExport
 * @description 对应后端 TaktMaterialCostExportDto
 */
export interface MaterialCostExport {
  /**
   * MaterialCostID
   */
  materialCostId: string;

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
   * 会计期间（YYYY-MM）
   */
  periodCode: string;

  /**
   * 客户编码
   */
  customerCode: string;

  /**
   * 利润中心编码
   */
  profitCenterCode: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（本厂物料编码）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
   */
  materialType: string;

  /**
   * 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
   */
  discontinuedStatus: string;

  /**
   * 交易数量
   */
  transactionQuantity: number;

  /**
   * 交易金额
   */
  transactionAmount: number;

  /**
   * 单位BOM成本
   */
  unitBomCost: number;

  /**
   * 总材料费
   */
  totalMaterialCost: number;

  /**
   * 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
   */
  materialCostRate: number;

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

