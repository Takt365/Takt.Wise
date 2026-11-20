// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：sourceOfSupply.types.ts
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt货源清单实体（公司级；PlantCode=采购工厂；唯一键 Tenant+Company+MaterialCode+LineNumber+SupplierCode；LineNumber 同物料下如 10/20）
 * 对应前端 TaktSourceOfSupplyDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SourceOfSupply
 * @description 对应后端 TaktSourceOfSupplyDto
 */
export interface SourceOfSupply extends CompanyDtoBase {
  /**
   * SourceOfSupplyID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  sourceOfSupplyId: string;

  /**
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode: string;

  /**
   * 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
   */
  lineNumber: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode: string;

  /**
   * 固定的供应商（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplier: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截至日
   */
  validTo: string;

  /**
   * 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
   */
  purchasingOrganization?: string;

  /**
   * 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
   */
  purchasingDocumentCategory?: string;

  /**
   * 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
   */
  controlIndicator: number;

  /**
   * 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
   */
  materialPlanning: number;

  /**
   * 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  orderUnit?: string;

  /**
   * 逻辑系统（Length=10）
   */
  logicalSystem?: string;

  /**
   * 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
   */
  specialStock?: string;

  /**
   * 中心合同（Length=20）
   */
  centralContractCode?: string;

  /**
   * 中心合同项目（Length=5）
   */
  centralContractItem?: string;

  /**
   * 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplyingPlant: number;

  /**
   * MPN 物料（选项/制造商物料编码；Length=40）
   */
  mpnMaterialCode?: string;

  /**
   * 已冻结（字典 sys_yes_no；0=否 1=是）
   */
  isBlocked: number;

  /**
   * 协议（Length=20）
   */
  agreementCode?: string;

  /**
   * 协议项目（Length=5）
   */
  agreementItem?: string;

  /**
   * 固定协议条款（字典 sys_yes_no；0=否 1=是）
   */
  fixedAgreementTerms: number;

}


/**
 * SourceOfSupply 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SourceOfSupplyQuery
 * @description 对应后端 TaktSourceOfSupplyQueryDto
 */
export interface SourceOfSupplyQuery extends TaktPagedQuery {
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
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
   */
  lineNumber?: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 固定的供应商（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplier?: number;

  /**
   * 有效起始日（范围查询-开始）
   */
  validFromStart?: string;

  /**
   * 有效起始日（范围查询-结束）
   */
  validFromEnd?: string;

  /**
   * 有效截至日（范围查询-开始）
   */
  validToStart?: string;

  /**
   * 有效截至日（范围查询-结束）
   */
  validToEnd?: string;

  /**
   * 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
   */
  purchasingOrganization?: string;

  /**
   * 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
   */
  purchasingDocumentCategory?: string;

  /**
   * 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
   */
  controlIndicator?: number;

  /**
   * 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
   */
  materialPlanning?: number;

  /**
   * 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  orderUnit?: string;

  /**
   * 逻辑系统（Length=10）
   */
  logicalSystem?: string;

  /**
   * 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
   */
  specialStock?: string;

  /**
   * 中心合同（Length=20）
   */
  centralContractCode?: string;

  /**
   * 中心合同项目（Length=5）
   */
  centralContractItem?: string;

  /**
   * 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplyingPlant?: number;

  /**
   * MPN 物料（选项/制造商物料编码；Length=40）
   */
  mpnMaterialCode?: string;

  /**
   * 已冻结（字典 sys_yes_no；0=否 1=是）
   */
  isBlocked?: number;

  /**
   * 协议（Length=20）
   */
  agreementCode?: string;

  /**
   * 协议项目（Length=5）
   */
  agreementItem?: string;

  /**
   * 固定协议条款（字典 sys_yes_no；0=否 1=是）
   */
  fixedAgreementTerms?: number;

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
 * 创建SourceOfSupply DTO
 * 对应前端 SourceOfSupplyCreate
 * @description 对应后端 TaktSourceOfSupplyCreateDto
 */
export interface SourceOfSupplyCreate {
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
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode: string;

  /**
   * 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
   */
  lineNumber: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode: string;

  /**
   * 固定的供应商（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplier: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截至日
   */
  validTo: string;

  /**
   * 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
   */
  purchasingOrganization?: string;

  /**
   * 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
   */
  purchasingDocumentCategory?: string;

  /**
   * 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
   */
  controlIndicator: number;

  /**
   * 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
   */
  materialPlanning: number;

  /**
   * 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  orderUnit?: string;

  /**
   * 逻辑系统（Length=10）
   */
  logicalSystem?: string;

  /**
   * 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
   */
  specialStock?: string;

  /**
   * 中心合同（Length=20）
   */
  centralContractCode?: string;

  /**
   * 中心合同项目（Length=5）
   */
  centralContractItem?: string;

  /**
   * 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplyingPlant: number;

  /**
   * MPN 物料（选项/制造商物料编码；Length=40）
   */
  mpnMaterialCode?: string;

  /**
   * 已冻结（字典 sys_yes_no；0=否 1=是）
   */
  isBlocked: number;

  /**
   * 协议（Length=20）
   */
  agreementCode?: string;

  /**
   * 协议项目（Length=5）
   */
  agreementItem?: string;

  /**
   * 固定协议条款（字典 sys_yes_no；0=否 1=是）
   */
  fixedAgreementTerms: number;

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
 * 更新SourceOfSupply DTO
 * 继承 TaktSourceOfSupplyCreateDto，添加 SourceOfSupplyId 字段
 * 对应前端 SourceOfSupplyUpdate
 * @description 对应后端 TaktSourceOfSupplyUpdateDto
 */
export interface SourceOfSupplyUpdate extends SourceOfSupplyCreate {
  /**
   * SourceOfSupplyID（标识要更新的实体）
   */
  sourceOfSupplyId: string;

}


/**
 * SourceOfSupply 导入模板行 DTO
 * 对应前端 SourceOfSupplyTemplate
 * @description 对应后端 TaktSourceOfSupplyTemplateDto
 */
export interface SourceOfSupplyTemplate {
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
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
   */
  lineNumber?: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 固定的供应商（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplier?: number;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截至日
   */
  validTo?: string;

  /**
   * 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
   */
  purchasingOrganization?: string;

  /**
   * 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
   */
  purchasingDocumentCategory?: string;

  /**
   * 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
   */
  controlIndicator?: number;

  /**
   * 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
   */
  materialPlanning?: number;

  /**
   * 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  orderUnit?: string;

  /**
   * 逻辑系统（Length=10）
   */
  logicalSystem?: string;

  /**
   * 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
   */
  specialStock?: string;

  /**
   * 中心合同（Length=20）
   */
  centralContractCode?: string;

  /**
   * 中心合同项目（Length=5）
   */
  centralContractItem?: string;

  /**
   * 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplyingPlant?: number;

  /**
   * MPN 物料（选项/制造商物料编码；Length=40）
   */
  mpnMaterialCode?: string;

  /**
   * 已冻结（字典 sys_yes_no；0=否 1=是）
   */
  isBlocked?: number;

  /**
   * 协议（Length=20）
   */
  agreementCode?: string;

  /**
   * 协议项目（Length=5）
   */
  agreementItem?: string;

  /**
   * 固定协议条款（字典 sys_yes_no；0=否 1=是）
   */
  fixedAgreementTerms?: number;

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
 * SourceOfSupply 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SourceOfSupplyImport
 * @description 对应后端 TaktSourceOfSupplyImportDto
 */
export interface SourceOfSupplyImport {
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
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode?: string;

  /**
   * 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
   */
  lineNumber?: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode?: string;

  /**
   * 固定的供应商（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplier?: number;

  /**
   * 有效起始日
   */
  validFrom?: string;

  /**
   * 有效截至日
   */
  validTo?: string;

  /**
   * 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
   */
  purchasingOrganization?: string;

  /**
   * 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
   */
  purchasingDocumentCategory?: string;

  /**
   * 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
   */
  controlIndicator?: number;

  /**
   * 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
   */
  materialPlanning?: number;

  /**
   * 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  orderUnit?: string;

  /**
   * 逻辑系统（Length=10）
   */
  logicalSystem?: string;

  /**
   * 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
   */
  specialStock?: string;

  /**
   * 中心合同（Length=20）
   */
  centralContractCode?: string;

  /**
   * 中心合同项目（Length=5）
   */
  centralContractItem?: string;

  /**
   * 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplyingPlant?: number;

  /**
   * MPN 物料（选项/制造商物料编码；Length=40）
   */
  mpnMaterialCode?: string;

  /**
   * 已冻结（字典 sys_yes_no；0=否 1=是）
   */
  isBlocked?: number;

  /**
   * 协议（Length=20）
   */
  agreementCode?: string;

  /**
   * 协议项目（Length=5）
   */
  agreementItem?: string;

  /**
   * 固定协议条款（字典 sys_yes_no；0=否 1=是）
   */
  fixedAgreementTerms?: number;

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
 * SourceOfSupply 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SourceOfSupplyExport
 * @description 对应后端 TaktSourceOfSupplyExportDto
 */
export interface SourceOfSupplyExport {
  /**
   * SourceOfSupplyID
   */
  sourceOfSupplyId: string;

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
   * 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
   */
  materialCode: string;

  /**
   * 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
   */
  lineNumber: number;

  /**
   * 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
   */
  supplierCode: string;

  /**
   * 固定的供应商（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplier: number;

  /**
   * 有效起始日
   */
  validFrom: string;

  /**
   * 有效截至日
   */
  validTo: string;

  /**
   * 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
   */
  purchasingOrganization?: string;

  /**
   * 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
   */
  purchasingDocumentCategory?: string;

  /**
   * 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
   */
  controlIndicator: number;

  /**
   * 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
   */
  materialPlanning: number;

  /**
   * 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
   */
  orderUnit?: string;

  /**
   * 逻辑系统（Length=10）
   */
  logicalSystem?: string;

  /**
   * 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
   */
  specialStock?: string;

  /**
   * 中心合同（Length=20）
   */
  centralContractCode?: string;

  /**
   * 中心合同项目（Length=5）
   */
  centralContractItem?: string;

  /**
   * 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
   */
  fixedSupplyingPlant: number;

  /**
   * MPN 物料（选项/制造商物料编码；Length=40）
   */
  mpnMaterialCode?: string;

  /**
   * 已冻结（字典 sys_yes_no；0=否 1=是）
   */
  isBlocked: number;

  /**
   * 协议（Length=20）
   */
  agreementCode?: string;

  /**
   * 协议项目（Length=5）
   */
  agreementItem?: string;

  /**
   * 固定协议条款（字典 sys_yes_no；0=否 1=是）
   */
  fixedAgreementTerms: number;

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

