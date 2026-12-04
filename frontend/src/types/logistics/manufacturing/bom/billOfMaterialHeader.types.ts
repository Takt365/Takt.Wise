// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/bom
// 文件名称：billOfMaterialHeader.types.ts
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
import type { BillOfMaterialLineUpdate } from '@/types/logistics/manufacturing/bom/billOfMaterialLine.types';

/**
 * Takt物料清单实体（规范化：每个父件在工厂下维护一张BOM抬头，多层结构通过子件物料递归关联其自身BOM实现）
 * 对应前端 TaktBillOfMaterialHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 BillOfMaterialHeader
 * @description 对应后端 TaktBillOfMaterialHeaderDto
 */
export interface BillOfMaterialHeader extends CompanyDtoBase {
  /**
   * BillOfMaterialHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  billOfMaterialHeaderId: string;

  /**
   * BOM编码（业务单据号，便于检索，非唯一键）
   */
  bomCode: string;

  /**
   * BOM名称
   */
  bomName: string;

  /**
   * 父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  parentMaterialCode: string;

  /**
   * 父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  parentMaterialDescription?: string;

  /**
   * BOM版本号
   */
  bomVersion: string;

  /**
   * BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）
   */
  bomType: number;

  /**
   * 备选BOM编码（对应，如01/02）
   */
  alternativeBomNumber: string;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日（为空表示永久有效）
   */
  validTo?: string;

  /**
   * 父物料单位（字典 logistics_materials_unit_of_measure_code）
   */
  parentMaterialUnit: string;

  /**
   * 基本数量（BOM基数，对应）
   */
  parentMaterialQuantity: number;

  /**
   * BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）
   */
  bomGroupCode?: string;

  /**
   * BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）
   */
  bomGroupName?: string;

  /**
   * BOM描述
   */
  bomDescription?: string;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder: number;

  /**
   * BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）
   */
  bomStatus: number;

  /**
   * BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开） （子表：TaktBillOfMaterialLine）
   */
  items?: BillOfMaterialLine[];

}

/**
 * BillOfMaterialHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 BillOfMaterialHeaderQuery
 * @description 对应后端 TaktBillOfMaterialHeaderQueryDto
 */
export interface BillOfMaterialHeaderQuery extends TaktPagedQuery {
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
   * BOM编码（业务单据号，便于检索，非唯一键）
   */
  bomCode?: string;

  /**
   * BOM名称
   */
  bomName?: string;

  /**
   * 父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  parentMaterialCode?: string;

  /**
   * 父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  parentMaterialDescription?: string;

  /**
   * BOM版本号
   */
  bomVersion?: string;

  /**
   * BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）
   */
  bomType?: number;

  /**
   * 备选BOM编码（对应，如01/02）
   */
  alternativeBomNumber?: string;

  /**
   * 有效起始日（范围查询-开始）
   */
  validFromStart?: string;

  /**
   * 有效起始日（范围查询-结束）
   */
  validFromEnd?: string;

  /**
   * 有效截止日（为空表示永久有效）（范围查询-开始）
   */
  validToStart?: string;

  /**
   * 有效截止日（为空表示永久有效）（范围查询-结束）
   */
  validToEnd?: string;

  /**
   * 父物料单位（字典 logistics_materials_unit_of_measure_code）
   */
  parentMaterialUnit?: string;

  /**
   * 基本数量（BOM基数，对应）
   */
  parentMaterialQuantity?: number;

  /**
   * BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）
   */
  bomGroupCode?: string;

  /**
   * BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）
   */
  bomGroupName?: string;

  /**
   * BOM描述
   */
  bomDescription?: string;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder?: number;

  /**
   * BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）
   */
  bomStatus?: number;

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
 * 创建BillOfMaterialHeader DTO
 * 对应前端 BillOfMaterialHeaderCreate
 * @description 对应后端 TaktBillOfMaterialHeaderCreateDto
 */
export interface BillOfMaterialHeaderCreate {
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
   * BOM编码（业务单据号，便于检索，非唯一键）
   */
  bomCode: string;

  /**
   * BOM名称
   */
  bomName: string;

  /**
   * 父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  parentMaterialCode: string;

  /**
   * 父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  parentMaterialDescription?: string;

  /**
   * BOM版本号
   */
  bomVersion: string;

  /**
   * BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）
   */
  bomType: number;

  /**
   * 备选BOM编码（对应，如01/02）
   */
  alternativeBomNumber: string;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日（为空表示永久有效）
   */
  validTo?: string;

  /**
   * 父物料单位（字典 logistics_materials_unit_of_measure_code）
   */
  parentMaterialUnit: string;

  /**
   * 基本数量（BOM基数，对应）
   */
  parentMaterialQuantity: number;

  /**
   * BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）
   */
  bomGroupCode?: string;

  /**
   * BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）
   */
  bomGroupName?: string;

  /**
   * BOM描述
   */
  bomDescription?: string;

  /**
   * BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）
   */
  bomStatus: number;

  /**
   * BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）（子表，级联保存）
   */
  items?: BillOfMaterialLineCreate[];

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
 * 更新BillOfMaterialHeader DTO
 * 继承 TaktBillOfMaterialHeaderCreateDto，添加 BillOfMaterialHeaderId 字段
 * 对应前端 BillOfMaterialHeaderUpdate
 * @description 对应后端 TaktBillOfMaterialHeaderUpdateDto
 */
export interface BillOfMaterialHeaderUpdate extends BillOfMaterialHeaderCreate {
  /**
   * BillOfMaterialHeaderID（标识要更新的实体）
   */
  billOfMaterialHeaderId: string;

  /**
   * BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）（子表，级联保存）
   */
  items?: BillOfMaterialLineUpdate[];

}

/**
 * BillOfMaterialHeader 状态更新 DTO
 * 对应前端 BillOfMaterialHeaderStatus
 * @description 对应后端 TaktBillOfMaterialHeaderStatusDto
 */
export interface BillOfMaterialHeaderStatus {
  /**
   * BillOfMaterialHeaderID
   */
  billOfMaterialHeaderId: string;

  /**
   * BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）
   */
  bomStatus: number;

}

/**
 * BillOfMaterialHeader 排序更新 DTO
 * 对应前端 BillOfMaterialHeaderSort
 * @description 对应后端 TaktBillOfMaterialHeaderSortDto
 */
export interface BillOfMaterialHeaderSort {
  /**
   * BillOfMaterialHeaderID
   */
  billOfMaterialHeaderId: string;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder: number;

}

/**
 * BillOfMaterialHeader 导入模板行 DTO
 * 对应前端 BillOfMaterialHeaderTemplate
 * @description 对应后端 TaktBillOfMaterialHeaderTemplateDto
 */
export interface BillOfMaterialHeaderTemplate {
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
   * BOM编码（业务单据号，便于检索，非唯一键）
   */
  bomCode?: string;

  /**
   * BOM名称
   */
  bomName?: string;

  /**
   * 父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  parentMaterialCode?: string;

  /**
   * 父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  parentMaterialDescription?: string;

  /**
   * BOM版本号
   */
  bomVersion?: string;

  /**
   * BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）
   */
  bomType?: number;

  /**
   * 备选BOM编码（对应，如01/02）
   */
  alternativeBomNumber?: string;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日（为空表示永久有效）
   */
  validTo?: string;

  /**
   * 父物料单位（字典 logistics_materials_unit_of_measure_code）
   */
  parentMaterialUnit?: string;

  /**
   * 基本数量（BOM基数，对应）
   */
  parentMaterialQuantity?: number;

  /**
   * BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）
   */
  bomGroupCode?: string;

  /**
   * BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）
   */
  bomGroupName?: string;

  /**
   * BOM描述
   */
  bomDescription?: string;

  /**
   * BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）
   */
  bomStatus?: number;

  /**
   * BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）（子表，级联保存）
   */
  items?: BillOfMaterialLineCreate[];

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
 * BillOfMaterialHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 BillOfMaterialHeaderImport
 * @description 对应后端 TaktBillOfMaterialHeaderImportDto
 */
export interface BillOfMaterialHeaderImport {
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
   * BOM编码（业务单据号，便于检索，非唯一键）
   */
  bomCode?: string;

  /**
   * BOM名称
   */
  bomName?: string;

  /**
   * 父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  parentMaterialCode?: string;

  /**
   * 父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  parentMaterialDescription?: string;

  /**
   * BOM版本号
   */
  bomVersion?: string;

  /**
   * BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）
   */
  bomType?: number;

  /**
   * 备选BOM编码（对应，如01/02）
   */
  alternativeBomNumber?: string;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截止日（为空表示永久有效）
   */
  validTo?: string;

  /**
   * 父物料单位（字典 logistics_materials_unit_of_measure_code）
   */
  parentMaterialUnit?: string;

  /**
   * 基本数量（BOM基数，对应）
   */
  parentMaterialQuantity?: number;

  /**
   * BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）
   */
  bomGroupCode?: string;

  /**
   * BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）
   */
  bomGroupName?: string;

  /**
   * BOM描述
   */
  bomDescription?: string;

  /**
   * BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）
   */
  bomStatus?: number;

  /**
   * BOM组成件明细（扁平单层；多层通过子件物料关联其BOM头递归展开）（子表，级联保存）
   */
  items?: BillOfMaterialLineCreate[];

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
 * BillOfMaterialHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 BillOfMaterialHeaderExport
 * @description 对应后端 TaktBillOfMaterialHeaderExportDto
 */
export interface BillOfMaterialHeaderExport {
  /**
   * BillOfMaterialHeaderID
   */
  billOfMaterialHeaderId: string;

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
   * BOM编码（业务单据号，便于检索，非唯一键）
   */
  bomCode: string;

  /**
   * BOM名称
   */
  bomName: string;

  /**
   * 父物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  parentMaterialCode: string;

  /**
   * 父物料描述（冗余：按 ParentMaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  parentMaterialDescription?: string;

  /**
   * BOM版本号
   */
  bomVersion: string;

  /**
   * BOM类型/用途（字典 logistics_manufacturing_bom_type；0=标准，1=工程，2=制造，3=成本，4=销售）
   */
  bomType: number;

  /**
   * 备选BOM编码（对应，如01/02）
   */
  alternativeBomNumber: string;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截止日（为空表示永久有效）
   */
  validTo?: string;

  /**
   * 父物料单位（字典 logistics_materials_unit_of_measure_code）
   */
  parentMaterialUnit: string;

  /**
   * 基本数量（BOM基数，对应）
   */
  parentMaterialQuantity: number;

  /**
   * BOM组编码（选项 TaktBomGroups/options?bomGroupCategory=1；DictValue=BomGroupCode）
   */
  bomGroupCode?: string;

  /**
   * BOM组名称（冗余：按 BomGroupCode 取 TaktBomGroups.BomGroupName 联动）
   */
  bomGroupName?: string;

  /**
   * BOM描述
   */
  bomDescription?: string;

  /**
   * 排序号（回填）（越小越靠前）
   */
  sortOrder: number;

  /**
   * BOM状态（字典 logistics_manufacturing_bom_status；0=草稿，1=已发布，2=已停用）
   */
  bomStatus: number;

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

