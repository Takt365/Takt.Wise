// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/bom
// 文件名称：materialCostLine.types.ts
// 创建时间：2026-11-16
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
 * BOM 物料成本明细行（业务源数据：先导入/维护明细，再按工厂+产品+核算日聚合写入 TaktBomMaterialCostHeader；与主表按产品编码+核算日期关联，不存主表 Id） <para>软删除：本表业务上永不软删，IsDeleted 恒为 0；计算/回填勿按软删过滤明细。</para>
 * 对应前端 TaktBomMaterialCostLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 BomMaterialCostLine
 * @description 对应后端 TaktBomMaterialCostLineDto
 */
export interface BomMaterialCostLine extends CompanyDtoBase {
  /**
   * BomMaterialCostLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  bomMaterialCostLineId: string;

  /**
   * 层级（BOM 展开层级，如 01/02）
   */
  bomLevel: string;

  /**
   * BOM 项目号（子件行项目号，如 0010）
   */
  bomItemCode: string;

  /**
   * 产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  productCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 产品描述
   */
  productDescription: string;

  /**
   * 组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  componentCode: string;

  /**
   * 组件描述
   */
  componentDescription: string;

  /**
   * 组件数量
   */
  componentQuantity: number;

  /**
   * 批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）
   */
  batchIndicator?: string;

  /**
   * 生产相关（空或 X）
   */
  productionRelated?: string;

  /**
   * PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）
   */
  pcbSectIndicator?: string;

  /**
   * 采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数
   */
  purchaseType: string;

  /**
   * 特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）
   */
  specialProcurementType?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=Id）
   */
  profitCenterCode: string;

  /**
   * 移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）
   */
  movingAveragePrice: number;

  /**
   * 移动价格单位
   */
  movingPriceUnit: number;

  /**
   * 移动货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  movingPriceCurrencyCode: string;

  /**
   * 标准价格（5 位小数）
   */
  standardPrice: number;

  /**
   * 标准价格单位
   */
  standardPriceUnit: number;

  /**
   * 标准货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  standardCurrencyCode: string;

  /**
   * 采购组织
   */
  purchaseOrganization: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=Id）
   */
  purchaseGroup: string;

  /**
   * 净价（采购价格，5 位小数）
   */
  netPurchasePrice: number;

  /**
   * 采购价格单位
   */
  purchasePriceUnit: number;

  /**
   * 采购货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  purchaseCurrencyCode: string;

  /**
   * 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
   */
  periodCode: string;

  /**
   * 核算日期
   */
  costingDate: string;

  /**
   * 材料成本主表（按产品编码+核算日期关联；同工厂。不存主表 Id） （主表：TaktBomMaterialCostHeader）
   */
  bomMaterialCostHeader?: BomMaterialCostHeader;

}


/**
 * BomMaterialCostLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 BomMaterialCostLineQuery
 * @description 对应后端 TaktBomMaterialCostLineQueryDto
 */
export interface BomMaterialCostLineQuery extends TaktPagedQuery {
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
   * 层级（BOM 展开层级，如 01/02）
   */
  bomLevel?: string;

  /**
   * BOM 项目号（子件行项目号，如 0010）
   */
  bomItemCode?: string;

  /**
   * 产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  productCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 产品描述
   */
  productDescription?: string;

  /**
   * 组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  componentCode?: string;

  /**
   * 组件描述
   */
  componentDescription?: string;

  /**
   * 组件数量
   */
  componentQuantity?: number;

  /**
   * 批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）
   */
  batchIndicator?: string;

  /**
   * 生产相关（空或 X）
   */
  productionRelated?: string;

  /**
   * PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）
   */
  pcbSectIndicator?: string;

  /**
   * 采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数
   */
  purchaseType?: string;

  /**
   * 特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）
   */
  specialProcurementType?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=Id）
   */
  profitCenterCode?: string;

  /**
   * 移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）
   */
  movingAveragePrice?: number;

  /**
   * 移动价格单位
   */
  movingPriceUnit?: number;

  /**
   * 移动货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  movingPriceCurrencyCode?: string;

  /**
   * 标准价格（5 位小数）
   */
  standardPrice?: number;

  /**
   * 标准价格单位
   */
  standardPriceUnit?: number;

  /**
   * 标准货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  standardCurrencyCode?: string;

  /**
   * 采购组织
   */
  purchaseOrganization?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=Id）
   */
  purchaseGroup?: string;

  /**
   * 净价（采购价格，5 位小数）
   */
  netPurchasePrice?: number;

  /**
   * 采购价格单位
   */
  purchasePriceUnit?: number;

  /**
   * 采购货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  purchaseCurrencyCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
   */
  periodCode?: string;

  /**
   * 核算日期（范围查询-开始）
   */
  costingDateStart?: string;

  /**
   * 核算日期（范围查询-结束）
   */
  costingDateEnd?: string;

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
 * 创建BomMaterialCostLine DTO
 * 对应前端 BomMaterialCostLineCreate
 * @description 对应后端 TaktBomMaterialCostLineCreateDto
 */
export interface BomMaterialCostLineCreate {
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
   * 层级（BOM 展开层级，如 01/02）
   */
  bomLevel: string;

  /**
   * BOM 项目号（子件行项目号，如 0010）
   */
  bomItemCode: string;

  /**
   * 产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  productCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 产品描述
   */
  productDescription: string;

  /**
   * 组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  componentCode: string;

  /**
   * 组件描述
   */
  componentDescription: string;

  /**
   * 组件数量
   */
  componentQuantity: number;

  /**
   * 批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）
   */
  batchIndicator?: string;

  /**
   * 生产相关（空或 X）
   */
  productionRelated?: string;

  /**
   * PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）
   */
  pcbSectIndicator?: string;

  /**
   * 采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数
   */
  purchaseType: string;

  /**
   * 特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）
   */
  specialProcurementType?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=Id）
   */
  profitCenterCode: string;

  /**
   * 移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）
   */
  movingAveragePrice: number;

  /**
   * 移动价格单位
   */
  movingPriceUnit: number;

  /**
   * 移动货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  movingPriceCurrencyCode: string;

  /**
   * 标准价格（5 位小数）
   */
  standardPrice: number;

  /**
   * 标准价格单位
   */
  standardPriceUnit: number;

  /**
   * 标准货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  standardCurrencyCode: string;

  /**
   * 采购组织
   */
  purchaseOrganization: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=Id）
   */
  purchaseGroup: string;

  /**
   * 净价（采购价格，5 位小数）
   */
  netPurchasePrice: number;

  /**
   * 采购价格单位
   */
  purchasePriceUnit: number;

  /**
   * 采购货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  purchaseCurrencyCode: string;

  /**
   * 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
   */
  periodCode: string;

  /**
   * 核算日期
   */
  costingDate: string;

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
 * 更新BomMaterialCostLine DTO
 * 继承 TaktBomMaterialCostLineCreateDto，添加 BomMaterialCostLineId 字段
 * 对应前端 BomMaterialCostLineUpdate
 * @description 对应后端 TaktBomMaterialCostLineUpdateDto
 */
export interface BomMaterialCostLineUpdate extends BomMaterialCostLineCreate {
  /**
   * BomMaterialCostLineID（标识要更新的实体）
   */
  bomMaterialCostLineId: string;

}


/**
 * BomMaterialCostLine 导入模板行 DTO
 * 对应前端 BomMaterialCostLineTemplate
 * @description 对应后端 TaktBomMaterialCostLineTemplateDto
 */
export interface BomMaterialCostLineTemplate {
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
   * 层级（BOM 展开层级，如 01/02）
   */
  bomLevel?: string;

  /**
   * BOM 项目号（子件行项目号，如 0010）
   */
  bomItemCode?: string;

  /**
   * 产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  productCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 产品描述
   */
  productDescription?: string;

  /**
   * 组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  componentCode?: string;

  /**
   * 组件描述
   */
  componentDescription?: string;

  /**
   * 组件数量
   */
  componentQuantity?: number;

  /**
   * 批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）
   */
  batchIndicator?: string;

  /**
   * 生产相关（空或 X）
   */
  productionRelated?: string;

  /**
   * PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）
   */
  pcbSectIndicator?: string;

  /**
   * 采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数
   */
  purchaseType?: string;

  /**
   * 特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）
   */
  specialProcurementType?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=Id）
   */
  profitCenterCode?: string;

  /**
   * 移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）
   */
  movingAveragePrice?: number;

  /**
   * 移动价格单位
   */
  movingPriceUnit?: number;

  /**
   * 移动货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  movingPriceCurrencyCode?: string;

  /**
   * 标准价格（5 位小数）
   */
  standardPrice?: number;

  /**
   * 标准价格单位
   */
  standardPriceUnit?: number;

  /**
   * 标准货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  standardCurrencyCode?: string;

  /**
   * 采购组织
   */
  purchaseOrganization?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=Id）
   */
  purchaseGroup?: string;

  /**
   * 净价（采购价格，5 位小数）
   */
  netPurchasePrice?: number;

  /**
   * 采购价格单位
   */
  purchasePriceUnit?: number;

  /**
   * 采购货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  purchaseCurrencyCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
   */
  periodCode?: string;

  /**
   * 核算日期
   */
  costingDate?: string;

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
 * BomMaterialCostLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 BomMaterialCostLineImport
 * @description 对应后端 TaktBomMaterialCostLineImportDto
 */
export interface BomMaterialCostLineImport {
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
   * 层级（BOM 展开层级，如 01/02）
   */
  bomLevel?: string;

  /**
   * BOM 项目号（子件行项目号，如 0010）
   */
  bomItemCode?: string;

  /**
   * 产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  productCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 产品描述
   */
  productDescription?: string;

  /**
   * 组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  componentCode?: string;

  /**
   * 组件描述
   */
  componentDescription?: string;

  /**
   * 组件数量
   */
  componentQuantity?: number;

  /**
   * 批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）
   */
  batchIndicator?: string;

  /**
   * 生产相关（空或 X）
   */
  productionRelated?: string;

  /**
   * PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）
   */
  pcbSectIndicator?: string;

  /**
   * 采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数
   */
  purchaseType?: string;

  /**
   * 特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）
   */
  specialProcurementType?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=Id）
   */
  profitCenterCode?: string;

  /**
   * 移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）
   */
  movingAveragePrice?: number;

  /**
   * 移动价格单位
   */
  movingPriceUnit?: number;

  /**
   * 移动货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  movingPriceCurrencyCode?: string;

  /**
   * 标准价格（5 位小数）
   */
  standardPrice?: number;

  /**
   * 标准价格单位
   */
  standardPriceUnit?: number;

  /**
   * 标准货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  standardCurrencyCode?: string;

  /**
   * 采购组织
   */
  purchaseOrganization?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=Id）
   */
  purchaseGroup?: string;

  /**
   * 净价（采购价格，5 位小数）
   */
  netPurchasePrice?: number;

  /**
   * 采购价格单位
   */
  purchasePriceUnit?: number;

  /**
   * 采购货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  purchaseCurrencyCode?: string;

  /**
   * 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
   */
  periodCode?: string;

  /**
   * 核算日期
   */
  costingDate?: string;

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
 * BomMaterialCostLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 BomMaterialCostLineExport
 * @description 对应后端 TaktBomMaterialCostLineExportDto
 */
export interface BomMaterialCostLineExport {
  /**
   * BomMaterialCostLineID
   */
  bomMaterialCostLineId: string;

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
   * 层级（BOM 展开层级，如 01/02）
   */
  bomLevel: string;

  /**
   * BOM 项目号（子件行项目号，如 0010）
   */
  bomItemCode: string;

  /**
   * 产品编码（父件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  productCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 产品描述
   */
  productDescription: string;

  /**
   * 组件编码（子件物料编码，选项 TaktMaterialPlants/options，DictValue=MaterialCode，ExtValue=PlantCode）；导入时 18 位纯数字自动归一化为后 10 位
   */
  componentCode: string;

  /**
   * 组件描述
   */
  componentDescription: string;

  /**
   * 组件数量
   */
  componentQuantity: number;

  /**
   * 批量标识（空才参与成本合计、零价清单、移动价回填与建议替代；X 排除）
   */
  batchIndicator?: string;

  /**
   * 生产相关（空或 X）
   */
  productionRelated?: string;

  /**
   * PCB SECT 标识（空才可参与成本合计与零价清单；非空一律排除；打标写入 X）
   */
  pcbSectIndicator?: string;

  /**
   * 采购类型（F=外部采购，E=自制生产）；仅批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空的行参与产品 BOM 材料成本汇总，行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数
   */
  purchaseType: string;

  /**
   * 特殊采购类（空才参与成本合计、零价、建议替代、价格差异与组件差异；有值则排除）
   */
  specialProcurementType?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=Id）
   */
  profitCenterCode: string;

  /**
   * 移动平均价（5 位小数；回填口径=工厂+核算月+组件→全部产品明细强制写回）
   */
  movingAveragePrice: number;

  /**
   * 移动价格单位
   */
  movingPriceUnit: number;

  /**
   * 移动货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  movingPriceCurrencyCode: string;

  /**
   * 标准价格（5 位小数）
   */
  standardPrice: number;

  /**
   * 标准价格单位
   */
  standardPriceUnit: number;

  /**
   * 标准货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  standardCurrencyCode: string;

  /**
   * 采购组织
   */
  purchaseOrganization: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）
   */
  supplierCode: string;

  /**
   * 采购组（选项 TaktPurchaseGroups/options；DictValue=Id）
   */
  purchaseGroup: string;

  /**
   * 净价（采购价格，5 位小数）
   */
  netPurchasePrice: number;

  /**
   * 采购价格单位
   */
  purchasePriceUnit: number;

  /**
   * 采购货币（字典 accounting_financial_currency_code；如 CNY/USD）
   */
  purchaseCurrencyCode: string;

  /**
   * 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
   */
  periodCode: string;

  /**
   * 核算日期
   */
  costingDate: string;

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

