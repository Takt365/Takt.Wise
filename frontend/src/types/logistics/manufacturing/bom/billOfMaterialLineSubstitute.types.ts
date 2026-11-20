// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/bom
// 文件名称：billOfMaterialLineSubstitute.types.ts
// 创建时间：2026-08-28
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/bom 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * BOM替代料实体（挂载于物料清单明细行，一行主件可维护多条替代物料）
 * 对应前端 TaktBillOfMaterialLineSubstituteDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 BillOfMaterialLineSubstitute
 * @description 对应后端 TaktBillOfMaterialLineSubstituteDto
 */
export interface BillOfMaterialLineSubstitute extends CompanyDtoBase {
  /**
   * BillOfMaterialLineSubstituteID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  billOfMaterialLineSubstituteId: string;

  /**
   * 物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialLineId: string;

  /**
   * 物料清单明细名称（填充字段）
   */
  billOfMaterialLineName?: string;

  /**
   * 物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialHeaderId: string;

  /**
   * 物料清单名称（填充字段）
   */
  billOfMaterialHeaderName?: string;

  /**
   * BOM编码（冗余，便于查询）
   */
  bomCode: string;

  /**
   * 主件物料编码（冗余，对应明细行子项物料编码）
   */
  primaryMaterialCode: string;

  /**
   * 替代行号（步长10：10/20/30…）
   */
  lineNumber: number;

  /**
   * 替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）
   */
  substituteMaterialId: string;

  /**
   * 替代物料名称（填充字段）
   */
  substituteMaterialName?: string;

  /**
   * 替代物料编码（冗余）
   */
  substituteMaterialCode: string;

  /**
   * 替代组号（与明细行 substitute_group 对齐，便于组内检索）
   */
  substituteGroup?: string;

  /**
   * 替代优先级（越小越优先）
   */
  substitutePriority: number;

  /**
   * 替代用量
   */
  usageQuantity: number;

  /**
   * 单位（字典 logistics_materials_unit_of_measure_code）
   */
  materialUnit: string;

  /**
   * 替代比例（相对主件用量，默认1表示等量替代）
   */
  usageRatio: number;

  /**
   * 是否启用（0=否，1=是，字典 sys_yes_no）
   */
  isEnabled: number;

  /**
   * 生效日期
   */
  effectiveDate?: string;

  /**
   * 失效日期（为空表示永久有效）
   */
  expiryDate?: string;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 物料清单明细（主表） （主表：TaktBillOfMaterialLine）
   */
  billOfMaterialLine?: BillOfMaterialLine;

  /**
   * 替代物料（工厂物料主数据） （主表：TaktMaterialPlant）
   */
  substituteMaterialPlant?: MaterialPlant;

}


/**
 * BillOfMaterialLineSubstitute 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 BillOfMaterialLineSubstituteQuery
 * @description 对应后端 TaktBillOfMaterialLineSubstituteQueryDto
 */
export interface BillOfMaterialLineSubstituteQuery extends TaktPagedQuery {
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
   * 物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialLineId?: string;

  /**
   * 物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialHeaderId?: string;

  /**
   * BOM编码（冗余，便于查询）
   */
  bomCode?: string;

  /**
   * 主件物料编码（冗余，对应明细行子项物料编码）
   */
  primaryMaterialCode?: string;

  /**
   * 替代行号（步长10：10/20/30…）
   */
  lineNumber?: number;

  /**
   * 替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）
   */
  substituteMaterialId?: string;

  /**
   * 替代物料编码（冗余）
   */
  substituteMaterialCode?: string;

  /**
   * 替代组号（与明细行 substitute_group 对齐，便于组内检索）
   */
  substituteGroup?: string;

  /**
   * 替代优先级（越小越优先）
   */
  substitutePriority?: number;

  /**
   * 替代用量
   */
  usageQuantity?: number;

  /**
   * 单位（字典 logistics_materials_unit_of_measure_code）
   */
  materialUnit?: string;

  /**
   * 替代比例（相对主件用量，默认1表示等量替代）
   */
  usageRatio?: number;

  /**
   * 是否启用（0=否，1=是，字典 sys_yes_no）
   */
  isEnabled?: number;

  /**
   * 生效日期（范围查询-开始）
   */
  effectiveDateStart?: string;

  /**
   * 生效日期（范围查询-结束）
   */
  effectiveDateEnd?: string;

  /**
   * 失效日期（为空表示永久有效）（范围查询-开始）
   */
  expiryDateStart?: string;

  /**
   * 失效日期（为空表示永久有效）（范围查询-结束）
   */
  expiryDateEnd?: string;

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
 * 创建BillOfMaterialLineSubstitute DTO
 * 对应前端 BillOfMaterialLineSubstituteCreate
 * @description 对应后端 TaktBillOfMaterialLineSubstituteCreateDto
 */
export interface BillOfMaterialLineSubstituteCreate {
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
   * 物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialLineId: string;

  /**
   * 物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialHeaderId: string;

  /**
   * BOM编码（冗余，便于查询）
   */
  bomCode: string;

  /**
   * 主件物料编码（冗余，对应明细行子项物料编码）
   */
  primaryMaterialCode: string;

  /**
   * 替代行号（步长10：10/20/30…）
   */
  lineNumber: number;

  /**
   * 替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）
   */
  substituteMaterialId: string;

  /**
   * 替代物料编码（冗余）
   */
  substituteMaterialCode: string;

  /**
   * 替代组号（与明细行 substitute_group 对齐，便于组内检索）
   */
  substituteGroup?: string;

  /**
   * 替代优先级（越小越优先）
   */
  substitutePriority: number;

  /**
   * 替代用量
   */
  usageQuantity: number;

  /**
   * 单位（字典 logistics_materials_unit_of_measure_code）
   */
  materialUnit: string;

  /**
   * 替代比例（相对主件用量，默认1表示等量替代）
   */
  usageRatio: number;

  /**
   * 是否启用（0=否，1=是，字典 sys_yes_no）
   */
  isEnabled: number;

  /**
   * 生效日期
   */
  effectiveDate?: string;

  /**
   * 失效日期（为空表示永久有效）
   */
  expiryDate?: string;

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
 * 更新BillOfMaterialLineSubstitute DTO
 * 继承 TaktBillOfMaterialLineSubstituteCreateDto，添加 BillOfMaterialLineSubstituteId 字段
 * 对应前端 BillOfMaterialLineSubstituteUpdate
 * @description 对应后端 TaktBillOfMaterialLineSubstituteUpdateDto
 */
export interface BillOfMaterialLineSubstituteUpdate extends BillOfMaterialLineSubstituteCreate {
  /**
   * BillOfMaterialLineSubstituteID（标识要更新的实体）
   */
  billOfMaterialLineSubstituteId: string;

}


/**
 * BillOfMaterialLineSubstitute 作废/撤销作废 DTO
 * 对应前端 BillOfMaterialLineSubstituteObsolete
 * @description 对应后端 TaktBillOfMaterialLineSubstituteObsoleteDto
 */
export interface BillOfMaterialLineSubstituteObsolete {
  /**
   * BillOfMaterialLineSubstituteID
   */
  billOfMaterialLineSubstituteId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * BillOfMaterialLineSubstitute 导入模板行 DTO
 * 对应前端 BillOfMaterialLineSubstituteTemplate
 * @description 对应后端 TaktBillOfMaterialLineSubstituteTemplateDto
 */
export interface BillOfMaterialLineSubstituteTemplate {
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
   * 物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialLineId?: string;

  /**
   * 物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialHeaderId?: string;

  /**
   * BOM编码（冗余，便于查询）
   */
  bomCode?: string;

  /**
   * 主件物料编码（冗余，对应明细行子项物料编码）
   */
  primaryMaterialCode?: string;

  /**
   * 替代行号（步长10：10/20/30…）
   */
  lineNumber?: number;

  /**
   * 替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）
   */
  substituteMaterialId?: string;

  /**
   * 替代物料编码（冗余）
   */
  substituteMaterialCode?: string;

  /**
   * 替代组号（与明细行 substitute_group 对齐，便于组内检索）
   */
  substituteGroup?: string;

  /**
   * 替代优先级（越小越优先）
   */
  substitutePriority?: number;

  /**
   * 替代用量
   */
  usageQuantity?: number;

  /**
   * 单位（字典 logistics_materials_unit_of_measure_code）
   */
  materialUnit?: string;

  /**
   * 替代比例（相对主件用量，默认1表示等量替代）
   */
  usageRatio?: number;

  /**
   * 是否启用（0=否，1=是，字典 sys_yes_no）
   */
  isEnabled?: number;

  /**
   * 生效日期
   */
  effectiveDate?: string;

  /**
   * 失效日期（为空表示永久有效）
   */
  expiryDate?: string;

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
 * BillOfMaterialLineSubstitute 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 BillOfMaterialLineSubstituteImport
 * @description 对应后端 TaktBillOfMaterialLineSubstituteImportDto
 */
export interface BillOfMaterialLineSubstituteImport {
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
   * 物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialLineId?: string;

  /**
   * 物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialHeaderId?: string;

  /**
   * BOM编码（冗余，便于查询）
   */
  bomCode?: string;

  /**
   * 主件物料编码（冗余，对应明细行子项物料编码）
   */
  primaryMaterialCode?: string;

  /**
   * 替代行号（步长10：10/20/30…）
   */
  lineNumber?: number;

  /**
   * 替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）
   */
  substituteMaterialId?: string;

  /**
   * 替代物料编码（冗余）
   */
  substituteMaterialCode?: string;

  /**
   * 替代组号（与明细行 substitute_group 对齐，便于组内检索）
   */
  substituteGroup?: string;

  /**
   * 替代优先级（越小越优先）
   */
  substitutePriority?: number;

  /**
   * 替代用量
   */
  usageQuantity?: number;

  /**
   * 单位（字典 logistics_materials_unit_of_measure_code）
   */
  materialUnit?: string;

  /**
   * 替代比例（相对主件用量，默认1表示等量替代）
   */
  usageRatio?: number;

  /**
   * 是否启用（0=否，1=是，字典 sys_yes_no）
   */
  isEnabled?: number;

  /**
   * 生效日期
   */
  effectiveDate?: string;

  /**
   * 失效日期（为空表示永久有效）
   */
  expiryDate?: string;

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
 * BillOfMaterialLineSubstitute 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 BillOfMaterialLineSubstituteExport
 * @description 对应后端 TaktBillOfMaterialLineSubstituteExportDto
 */
export interface BillOfMaterialLineSubstituteExport {
  /**
   * BillOfMaterialLineSubstituteID
   */
  billOfMaterialLineSubstituteId: string;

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
   * 物料清单明细ID（主子表关系，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialLineId: string;

  /**
   * 物料清单ID（冗余，便于按BOM头查询，序列化为string以避免Javascript精度问题）
   */
  billOfMaterialHeaderId: string;

  /**
   * BOM编码（冗余，便于查询）
   */
  bomCode: string;

  /**
   * 主件物料编码（冗余，对应明细行子项物料编码）
   */
  primaryMaterialCode: string;

  /**
   * 替代行号（步长10：10/20/30…）
   */
  lineNumber: number;

  /**
   * 替代物料ID（选项 TaktMaterialPlants/options；DictValue=Id，ExtValue=PlantCode）
   */
  substituteMaterialId: string;

  /**
   * 替代物料编码（冗余）
   */
  substituteMaterialCode: string;

  /**
   * 替代组号（与明细行 substitute_group 对齐，便于组内检索）
   */
  substituteGroup?: string;

  /**
   * 替代优先级（越小越优先）
   */
  substitutePriority: number;

  /**
   * 替代用量
   */
  usageQuantity: number;

  /**
   * 单位（字典 logistics_materials_unit_of_measure_code）
   */
  materialUnit: string;

  /**
   * 替代比例（相对主件用量，默认1表示等量替代）
   */
  usageRatio: number;

  /**
   * 是否启用（0=否，1=是，字典 sys_yes_no）
   */
  isEnabled: number;

  /**
   * 生效日期
   */
  effectiveDate?: string;

  /**
   * 失效日期（为空表示永久有效）
   */
  expiryDate?: string;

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

