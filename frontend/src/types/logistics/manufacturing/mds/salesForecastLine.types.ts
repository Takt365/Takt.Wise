// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mds
// 文件名称：salesForecastLine.types.ts
// 创建时间：2026-12-09
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mds 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 销售预测明细。一行一个物料的预测数量。财年、计划月份与计划版本在主表。
 * 对应前端 TaktSalesForecastLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SalesForecastLine
 * @description 对应后端 TaktSalesForecastLineDto
 */
export interface SalesForecastLine extends CompanyDtoBase {
  /**
   * SalesForecastLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastLineId: string;

  /**
   * 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId: string;

  /**
   * 销售预测名称（填充字段）
   */
  salesForecastHeaderName?: string;

  /**
   * 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
   */
  salesForecastCode: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
   */
  productCategoryCode: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 预测数量（本主表财年、计划月份下的销售数量）
   */
  planQuantity: number;

  /**
   * 预测增减（本版本数量减上一版本同物料数量）
   */
  planQuantityDelta: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * SalesForecastLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesForecastLineQuery
 * @description 对应后端 TaktSalesForecastLineQueryDto
 */
export interface SalesForecastLineQuery extends TaktPagedQuery {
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
   * 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId?: string;

  /**
   * 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
   */
  salesForecastCode?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
   */
  productCategoryCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 预测数量（本主表财年、计划月份下的销售数量）
   */
  planQuantity?: number;

  /**
   * 预测增减（本版本数量减上一版本同物料数量）
   */
  planQuantityDelta?: number;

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
 * 创建SalesForecastLine DTO
 * 对应前端 SalesForecastLineCreate
 * @description 对应后端 TaktSalesForecastLineCreateDto
 */
export interface SalesForecastLineCreate {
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
   * 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId: string;

  /**
   * 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
   */
  salesForecastCode: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
   */
  productCategoryCode: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 预测数量（本主表财年、计划月份下的销售数量）
   */
  planQuantity: number;

  /**
   * 预测增减（本版本数量减上一版本同物料数量）
   */
  planQuantityDelta: number;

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
 * 更新SalesForecastLine DTO
 * 继承 TaktSalesForecastLineCreateDto，添加 SalesForecastLineId 字段
 * 对应前端 SalesForecastLineUpdate
 * @description 对应后端 TaktSalesForecastLineUpdateDto
 */
export interface SalesForecastLineUpdate extends SalesForecastLineCreate {
  /**
   * SalesForecastLineID（标识要更新的实体）
   */
  salesForecastLineId: string;

}


/**
 * SalesForecastLine 作废/撤销作废 DTO
 * 对应前端 SalesForecastLineObsolete
 * @description 对应后端 TaktSalesForecastLineObsoleteDto
 */
export interface SalesForecastLineObsolete {
  /**
   * SalesForecastLineID
   */
  salesForecastLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * SalesForecastLine 导入模板行 DTO
 * 对应前端 SalesForecastLineTemplate
 * @description 对应后端 TaktSalesForecastLineTemplateDto
 */
export interface SalesForecastLineTemplate {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId?: string;

  /**
   * 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
   */
  salesForecastCode?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
   */
  productCategoryCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 预测数量（本主表财年、计划月份下的销售数量）
   */
  planQuantity?: number;

  /**
   * 预测增减（本版本数量减上一版本同物料数量）
   */
  planQuantityDelta?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * SalesForecastLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesForecastLineImport
 * @description 对应后端 TaktSalesForecastLineImportDto
 */
export interface SalesForecastLineImport {
  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId?: string;

  /**
   * 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
   */
  salesForecastCode?: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber?: number;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
   */
  productCategoryCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode?: string;

  /**
   * 机种编码
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 预测数量（本主表财年、计划月份下的销售数量）
   */
  planQuantity?: number;

  /**
   * 预测增减（本版本数量减上一版本同物料数量）
   */
  planQuantityDelta?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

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
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * SalesForecastLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesForecastLineExport
 * @description 对应后端 TaktSalesForecastLineExportDto
 */
export interface SalesForecastLineExport {
  /**
   * SalesForecastLineID
   */
  salesForecastLineId: string;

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
   * 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
   */
  salesForecastHeaderId: string;

  /**
   * 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
   */
  salesForecastCode: string;

  /**
   * 行号（固定步长=10）
   */
  lineNumber: number;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
   */
  productCategoryCode: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
   */
  profitCenterCode: string;

  /**
   * 机种编码
   */
  modelCode: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 预测数量（本主表财年、计划月份下的销售数量）
   */
  planQuantity: number;

  /**
   * 预测增减（本版本数量减上一版本同物料数量）
   */
  planQuantityDelta: number;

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

