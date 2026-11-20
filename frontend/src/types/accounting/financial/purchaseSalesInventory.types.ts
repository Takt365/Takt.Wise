// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：purchaseSalesInventory.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：accounting/financial 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 进销存表（存货数量金额账；IAS 2 Inventories / CAS《企业会计准则第1号——存货》成本流转） 主勾稽：期末量/额 = 期初 + 本期入库 − 本期出库； 入库可拆采购入库/工单入库；出库可拆销货/领料/调拨出/调整出等； 净量/净额为对应方向轧差；差异列用于采购/生产/销货/其他成本差异分析。 唯一键：租户 + 公司 + 工厂 + 期间 + 物料 + 评估类 + 库存地点
 * 对应前端 TaktPurchaseSalesInventoryDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseSalesInventory
 * @description 对应后端 TaktPurchaseSalesInventoryDto
 */
export interface PurchaseSalesInventory extends CompanyDtoBase {
  /**
   * PurchaseSalesInventoryID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseSalesInventoryId: string;

  /**
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode: string;

  /**
   * 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
   */
  warehouseDescription?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
   */
  binLocation?: string;

  /**
   * 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
   */
  profitCenter?: string;

  /**
   * 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 评估类描述（冗余：按 Valuation 取字典标签联动）
   */
  valuationDescription?: string;

  /**
   * 期初库存量
   */
  openingQty: number;

  /**
   * 期初库存额（IAS 2 / CAS 成本口径）
   */
  openingAmount: number;

  /**
   * 本期入库量（各类入库合计）
   */
  inboundQty: number;

  /**
   * 本期入库额
   */
  inboundAmount: number;

  /**
   * 本期出库量（各类出库合计）
   */
  outboundQty: number;

  /**
   * 本期出库额（结转成本合计）
   */
  outboundAmount: number;

  /**
   * 本期销货量
   */
  salesQty: number;

  /**
   * 本期销货额（销货出库结转成本）
   */
  salesAmount: number;

  /**
   * 本期销退量
   */
  salesReturnQty: number;

  /**
   * 本期销退额
   */
  salesReturnAmount: number;

  /**
   * 本期领料量
   */
  issueQty: number;

  /**
   * 本期领料额
   */
  issueAmount: number;

  /**
   * 本期退料量
   */
  issueReturnQty: number;

  /**
   * 本期退料额
   */
  issueReturnAmount: number;

  /**
   * 本期调拨（入）量
   */
  transferInQty: number;

  /**
   * 本期调拨（入）额
   */
  transferInAmount: number;

  /**
   * 本期调拨（出）量
   */
  transferOutQty: number;

  /**
   * 本期调拨（出）额
   */
  transferOutAmount: number;

  /**
   * 本期调整（入）量
   */
  adjustInQty: number;

  /**
   * 本期调整（入）额
   */
  adjustInAmount: number;

  /**
   * 本期调整（出）量
   */
  adjustOutQty: number;

  /**
   * 本期调整（出）额
   */
  adjustOutAmount: number;

  /**
   * 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
   */
  closingQty: number;

  /**
   * 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
   */
  closingAmount: number;

  /**
   * 本期入库净量（入库相关轧差）
   */
  netInboundQty: number;

  /**
   * 本期入库净额
   */
  netInboundAmount: number;

  /**
   * 本期销货净量（= 本期销货量 − 本期销退量）
   */
  netSalesQty: number;

  /**
   * 本期销货净额（= 本期销货额 − 本期销退额）
   */
  netSalesAmount: number;

  /**
   * 本期领料净量（= 本期领料量 − 本期退料量）
   */
  netIssueQty: number;

  /**
   * 本期领料净额（= 本期领料额 − 本期退料额）
   */
  netIssueAmount: number;

  /**
   * 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
   */
  netTransferQty: number;

  /**
   * 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
   */
  netTransferAmount: number;

  /**
   * 本期调整净量（= 本期调整入量 − 本期调整出量）
   */
  netAdjustQty: number;

  /**
   * 本期调整净额（= 本期调整入额 − 本期调整出额）
   */
  netAdjustAmount: number;

  /**
   * 本期库存净量（= 期末库存量 − 期初库存量）
   */
  netInventoryQty: number;

  /**
   * 本期库存净额（= 期末库存额 − 期初库存额）
   */
  netInventoryAmount: number;

  /**
   * 本期采购净量
   */
  netPurchaseQty: number;

  /**
   * 本期采购净额
   */
  netPurchaseAmount: number;

  /**
   * 本期采购入库量
   */
  purchaseInboundQty: number;

  /**
   * 本期采购入库额
   */
  purchaseInboundAmount: number;

  /**
   * 本期工单入库量
   */
  productionInboundQty: number;

  /**
   * 本期工单入库额
   */
  productionInboundAmount: number;

  /**
   * 本期库存领料量
   */
  stockIssueQty: number;

  /**
   * 本期库存领料额
   */
  stockIssueAmount: number;

  /**
   * 本期工单领料量
   */
  productionIssueQty: number;

  /**
   * 本期工单领料额
   */
  productionIssueAmount: number;

  /**
   * 采购差异（采购价格/数量成本差异）
   */
  purchaseVariance: number;

  /**
   * 生产差异（工单入库/领用成本差异）
   */
  productionVariance: number;

  /**
   * 销货差异（销货出库成本差异）
   */
  salesVariance: number;

  /**
   * 其他差异
   */
  otherVariance: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode: string;

  /**
   * 排序号（回填；越小越靠前）
   */
  sortOrder: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=停用）
   */
  psiStatus: number;

}


/**
 * PurchaseSalesInventory 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseSalesInventoryQuery
 * @description 对应后端 TaktPurchaseSalesInventoryQueryDto
 */
export interface PurchaseSalesInventoryQuery extends TaktPagedQuery {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
   */
  warehouseDescription?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
   */
  binLocation?: string;

  /**
   * 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
   */
  profitCenter?: string;

  /**
   * 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 评估类描述（冗余：按 Valuation 取字典标签联动）
   */
  valuationDescription?: string;

  /**
   * 期初库存量
   */
  openingQty?: number;

  /**
   * 期初库存额（IAS 2 / CAS 成本口径）
   */
  openingAmount?: number;

  /**
   * 本期入库量（各类入库合计）
   */
  inboundQty?: number;

  /**
   * 本期入库额
   */
  inboundAmount?: number;

  /**
   * 本期出库量（各类出库合计）
   */
  outboundQty?: number;

  /**
   * 本期出库额（结转成本合计）
   */
  outboundAmount?: number;

  /**
   * 本期销货量
   */
  salesQty?: number;

  /**
   * 本期销货额（销货出库结转成本）
   */
  salesAmount?: number;

  /**
   * 本期销退量
   */
  salesReturnQty?: number;

  /**
   * 本期销退额
   */
  salesReturnAmount?: number;

  /**
   * 本期领料量
   */
  issueQty?: number;

  /**
   * 本期领料额
   */
  issueAmount?: number;

  /**
   * 本期退料量
   */
  issueReturnQty?: number;

  /**
   * 本期退料额
   */
  issueReturnAmount?: number;

  /**
   * 本期调拨（入）量
   */
  transferInQty?: number;

  /**
   * 本期调拨（入）额
   */
  transferInAmount?: number;

  /**
   * 本期调拨（出）量
   */
  transferOutQty?: number;

  /**
   * 本期调拨（出）额
   */
  transferOutAmount?: number;

  /**
   * 本期调整（入）量
   */
  adjustInQty?: number;

  /**
   * 本期调整（入）额
   */
  adjustInAmount?: number;

  /**
   * 本期调整（出）量
   */
  adjustOutQty?: number;

  /**
   * 本期调整（出）额
   */
  adjustOutAmount?: number;

  /**
   * 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
   */
  closingQty?: number;

  /**
   * 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
   */
  closingAmount?: number;

  /**
   * 本期入库净量（入库相关轧差）
   */
  netInboundQty?: number;

  /**
   * 本期入库净额
   */
  netInboundAmount?: number;

  /**
   * 本期销货净量（= 本期销货量 − 本期销退量）
   */
  netSalesQty?: number;

  /**
   * 本期销货净额（= 本期销货额 − 本期销退额）
   */
  netSalesAmount?: number;

  /**
   * 本期领料净量（= 本期领料量 − 本期退料量）
   */
  netIssueQty?: number;

  /**
   * 本期领料净额（= 本期领料额 − 本期退料额）
   */
  netIssueAmount?: number;

  /**
   * 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
   */
  netTransferQty?: number;

  /**
   * 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
   */
  netTransferAmount?: number;

  /**
   * 本期调整净量（= 本期调整入量 − 本期调整出量）
   */
  netAdjustQty?: number;

  /**
   * 本期调整净额（= 本期调整入额 − 本期调整出额）
   */
  netAdjustAmount?: number;

  /**
   * 本期库存净量（= 期末库存量 − 期初库存量）
   */
  netInventoryQty?: number;

  /**
   * 本期库存净额（= 期末库存额 − 期初库存额）
   */
  netInventoryAmount?: number;

  /**
   * 本期采购净量
   */
  netPurchaseQty?: number;

  /**
   * 本期采购净额
   */
  netPurchaseAmount?: number;

  /**
   * 本期采购入库量
   */
  purchaseInboundQty?: number;

  /**
   * 本期采购入库额
   */
  purchaseInboundAmount?: number;

  /**
   * 本期工单入库量
   */
  productionInboundQty?: number;

  /**
   * 本期工单入库额
   */
  productionInboundAmount?: number;

  /**
   * 本期库存领料量
   */
  stockIssueQty?: number;

  /**
   * 本期库存领料额
   */
  stockIssueAmount?: number;

  /**
   * 本期工单领料量
   */
  productionIssueQty?: number;

  /**
   * 本期工单领料额
   */
  productionIssueAmount?: number;

  /**
   * 采购差异（采购价格/数量成本差异）
   */
  purchaseVariance?: number;

  /**
   * 生产差异（工单入库/领用成本差异）
   */
  productionVariance?: number;

  /**
   * 销货差异（销货出库成本差异）
   */
  salesVariance?: number;

  /**
   * 其他差异
   */
  otherVariance?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode?: string;

  /**
   * 排序号（回填；越小越靠前）
   */
  sortOrder?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=停用）
   */
  psiStatus?: number;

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
 * 创建PurchaseSalesInventory DTO
 * 对应前端 PurchaseSalesInventoryCreate
 * @description 对应后端 TaktPurchaseSalesInventoryCreateDto
 */
export interface PurchaseSalesInventoryCreate {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode: string;

  /**
   * 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
   */
  warehouseDescription?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
   */
  binLocation?: string;

  /**
   * 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
   */
  profitCenter?: string;

  /**
   * 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 评估类描述（冗余：按 Valuation 取字典标签联动）
   */
  valuationDescription?: string;

  /**
   * 期初库存量
   */
  openingQty: number;

  /**
   * 期初库存额（IAS 2 / CAS 成本口径）
   */
  openingAmount: number;

  /**
   * 本期入库量（各类入库合计）
   */
  inboundQty: number;

  /**
   * 本期入库额
   */
  inboundAmount: number;

  /**
   * 本期出库量（各类出库合计）
   */
  outboundQty: number;

  /**
   * 本期出库额（结转成本合计）
   */
  outboundAmount: number;

  /**
   * 本期销货量
   */
  salesQty: number;

  /**
   * 本期销货额（销货出库结转成本）
   */
  salesAmount: number;

  /**
   * 本期销退量
   */
  salesReturnQty: number;

  /**
   * 本期销退额
   */
  salesReturnAmount: number;

  /**
   * 本期领料量
   */
  issueQty: number;

  /**
   * 本期领料额
   */
  issueAmount: number;

  /**
   * 本期退料量
   */
  issueReturnQty: number;

  /**
   * 本期退料额
   */
  issueReturnAmount: number;

  /**
   * 本期调拨（入）量
   */
  transferInQty: number;

  /**
   * 本期调拨（入）额
   */
  transferInAmount: number;

  /**
   * 本期调拨（出）量
   */
  transferOutQty: number;

  /**
   * 本期调拨（出）额
   */
  transferOutAmount: number;

  /**
   * 本期调整（入）量
   */
  adjustInQty: number;

  /**
   * 本期调整（入）额
   */
  adjustInAmount: number;

  /**
   * 本期调整（出）量
   */
  adjustOutQty: number;

  /**
   * 本期调整（出）额
   */
  adjustOutAmount: number;

  /**
   * 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
   */
  closingQty: number;

  /**
   * 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
   */
  closingAmount: number;

  /**
   * 本期入库净量（入库相关轧差）
   */
  netInboundQty: number;

  /**
   * 本期入库净额
   */
  netInboundAmount: number;

  /**
   * 本期销货净量（= 本期销货量 − 本期销退量）
   */
  netSalesQty: number;

  /**
   * 本期销货净额（= 本期销货额 − 本期销退额）
   */
  netSalesAmount: number;

  /**
   * 本期领料净量（= 本期领料量 − 本期退料量）
   */
  netIssueQty: number;

  /**
   * 本期领料净额（= 本期领料额 − 本期退料额）
   */
  netIssueAmount: number;

  /**
   * 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
   */
  netTransferQty: number;

  /**
   * 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
   */
  netTransferAmount: number;

  /**
   * 本期调整净量（= 本期调整入量 − 本期调整出量）
   */
  netAdjustQty: number;

  /**
   * 本期调整净额（= 本期调整入额 − 本期调整出额）
   */
  netAdjustAmount: number;

  /**
   * 本期库存净量（= 期末库存量 − 期初库存量）
   */
  netInventoryQty: number;

  /**
   * 本期库存净额（= 期末库存额 − 期初库存额）
   */
  netInventoryAmount: number;

  /**
   * 本期采购净量
   */
  netPurchaseQty: number;

  /**
   * 本期采购净额
   */
  netPurchaseAmount: number;

  /**
   * 本期采购入库量
   */
  purchaseInboundQty: number;

  /**
   * 本期采购入库额
   */
  purchaseInboundAmount: number;

  /**
   * 本期工单入库量
   */
  productionInboundQty: number;

  /**
   * 本期工单入库额
   */
  productionInboundAmount: number;

  /**
   * 本期库存领料量
   */
  stockIssueQty: number;

  /**
   * 本期库存领料额
   */
  stockIssueAmount: number;

  /**
   * 本期工单领料量
   */
  productionIssueQty: number;

  /**
   * 本期工单领料额
   */
  productionIssueAmount: number;

  /**
   * 采购差异（采购价格/数量成本差异）
   */
  purchaseVariance: number;

  /**
   * 生产差异（工单入库/领用成本差异）
   */
  productionVariance: number;

  /**
   * 销货差异（销货出库成本差异）
   */
  salesVariance: number;

  /**
   * 其他差异
   */
  otherVariance: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=停用）
   */
  psiStatus: number;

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
 * 更新PurchaseSalesInventory DTO
 * 继承 TaktPurchaseSalesInventoryCreateDto，添加 PurchaseSalesInventoryId 字段
 * 对应前端 PurchaseSalesInventoryUpdate
 * @description 对应后端 TaktPurchaseSalesInventoryUpdateDto
 */
export interface PurchaseSalesInventoryUpdate extends PurchaseSalesInventoryCreate {
  /**
   * PurchaseSalesInventoryID（标识要更新的实体）
   */
  purchaseSalesInventoryId: string;

}


/**
 * PurchaseSalesInventory 状态更新 DTO
 * 对应前端 PurchaseSalesInventoryStatus
 * @description 对应后端 TaktPurchaseSalesInventoryStatusDto
 */
export interface PurchaseSalesInventoryStatus {
  /**
   * PurchaseSalesInventoryID
   */
  purchaseSalesInventoryId: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=停用）
   */
  psiStatus: number;

}


/**
 * PurchaseSalesInventory 排序更新 DTO
 * 对应前端 PurchaseSalesInventorySort
 * @description 对应后端 TaktPurchaseSalesInventorySortDto
 */
export interface PurchaseSalesInventorySort {
  /**
   * PurchaseSalesInventoryID
   */
  purchaseSalesInventoryId: string;

  /**
   * 排序号（回填；越小越靠前）
   */
  sortOrder: number;

}


/**
 * PurchaseSalesInventory 导入模板行 DTO
 * 对应前端 PurchaseSalesInventoryTemplate
 * @description 对应后端 TaktPurchaseSalesInventoryTemplateDto
 */
export interface PurchaseSalesInventoryTemplate {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
   */
  warehouseDescription?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
   */
  binLocation?: string;

  /**
   * 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
   */
  profitCenter?: string;

  /**
   * 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 评估类描述（冗余：按 Valuation 取字典标签联动）
   */
  valuationDescription?: string;

  /**
   * 期初库存量
   */
  openingQty?: number;

  /**
   * 期初库存额（IAS 2 / CAS 成本口径）
   */
  openingAmount?: number;

  /**
   * 本期入库量（各类入库合计）
   */
  inboundQty?: number;

  /**
   * 本期入库额
   */
  inboundAmount?: number;

  /**
   * 本期出库量（各类出库合计）
   */
  outboundQty?: number;

  /**
   * 本期出库额（结转成本合计）
   */
  outboundAmount?: number;

  /**
   * 本期销货量
   */
  salesQty?: number;

  /**
   * 本期销货额（销货出库结转成本）
   */
  salesAmount?: number;

  /**
   * 本期销退量
   */
  salesReturnQty?: number;

  /**
   * 本期销退额
   */
  salesReturnAmount?: number;

  /**
   * 本期领料量
   */
  issueQty?: number;

  /**
   * 本期领料额
   */
  issueAmount?: number;

  /**
   * 本期退料量
   */
  issueReturnQty?: number;

  /**
   * 本期退料额
   */
  issueReturnAmount?: number;

  /**
   * 本期调拨（入）量
   */
  transferInQty?: number;

  /**
   * 本期调拨（入）额
   */
  transferInAmount?: number;

  /**
   * 本期调拨（出）量
   */
  transferOutQty?: number;

  /**
   * 本期调拨（出）额
   */
  transferOutAmount?: number;

  /**
   * 本期调整（入）量
   */
  adjustInQty?: number;

  /**
   * 本期调整（入）额
   */
  adjustInAmount?: number;

  /**
   * 本期调整（出）量
   */
  adjustOutQty?: number;

  /**
   * 本期调整（出）额
   */
  adjustOutAmount?: number;

  /**
   * 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
   */
  closingQty?: number;

  /**
   * 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
   */
  closingAmount?: number;

  /**
   * 本期入库净量（入库相关轧差）
   */
  netInboundQty?: number;

  /**
   * 本期入库净额
   */
  netInboundAmount?: number;

  /**
   * 本期销货净量（= 本期销货量 − 本期销退量）
   */
  netSalesQty?: number;

  /**
   * 本期销货净额（= 本期销货额 − 本期销退额）
   */
  netSalesAmount?: number;

  /**
   * 本期领料净量（= 本期领料量 − 本期退料量）
   */
  netIssueQty?: number;

  /**
   * 本期领料净额（= 本期领料额 − 本期退料额）
   */
  netIssueAmount?: number;

  /**
   * 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
   */
  netTransferQty?: number;

  /**
   * 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
   */
  netTransferAmount?: number;

  /**
   * 本期调整净量（= 本期调整入量 − 本期调整出量）
   */
  netAdjustQty?: number;

  /**
   * 本期调整净额（= 本期调整入额 − 本期调整出额）
   */
  netAdjustAmount?: number;

  /**
   * 本期库存净量（= 期末库存量 − 期初库存量）
   */
  netInventoryQty?: number;

  /**
   * 本期库存净额（= 期末库存额 − 期初库存额）
   */
  netInventoryAmount?: number;

  /**
   * 本期采购净量
   */
  netPurchaseQty?: number;

  /**
   * 本期采购净额
   */
  netPurchaseAmount?: number;

  /**
   * 本期采购入库量
   */
  purchaseInboundQty?: number;

  /**
   * 本期采购入库额
   */
  purchaseInboundAmount?: number;

  /**
   * 本期工单入库量
   */
  productionInboundQty?: number;

  /**
   * 本期工单入库额
   */
  productionInboundAmount?: number;

  /**
   * 本期库存领料量
   */
  stockIssueQty?: number;

  /**
   * 本期库存领料额
   */
  stockIssueAmount?: number;

  /**
   * 本期工单领料量
   */
  productionIssueQty?: number;

  /**
   * 本期工单领料额
   */
  productionIssueAmount?: number;

  /**
   * 采购差异（采购价格/数量成本差异）
   */
  purchaseVariance?: number;

  /**
   * 生产差异（工单入库/领用成本差异）
   */
  productionVariance?: number;

  /**
   * 销货差异（销货出库成本差异）
   */
  salesVariance?: number;

  /**
   * 其他差异
   */
  otherVariance?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=停用）
   */
  psiStatus?: number;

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
 * PurchaseSalesInventory 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseSalesInventoryImport
 * @description 对应后端 TaktPurchaseSalesInventoryImportDto
 */
export interface PurchaseSalesInventoryImport {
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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode?: string;

  /**
   * 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode?: string;

  /**
   * 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
   */
  warehouseDescription?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
   */
  binLocation?: string;

  /**
   * 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
   */
  profitCenter?: string;

  /**
   * 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 评估类描述（冗余：按 Valuation 取字典标签联动）
   */
  valuationDescription?: string;

  /**
   * 期初库存量
   */
  openingQty?: number;

  /**
   * 期初库存额（IAS 2 / CAS 成本口径）
   */
  openingAmount?: number;

  /**
   * 本期入库量（各类入库合计）
   */
  inboundQty?: number;

  /**
   * 本期入库额
   */
  inboundAmount?: number;

  /**
   * 本期出库量（各类出库合计）
   */
  outboundQty?: number;

  /**
   * 本期出库额（结转成本合计）
   */
  outboundAmount?: number;

  /**
   * 本期销货量
   */
  salesQty?: number;

  /**
   * 本期销货额（销货出库结转成本）
   */
  salesAmount?: number;

  /**
   * 本期销退量
   */
  salesReturnQty?: number;

  /**
   * 本期销退额
   */
  salesReturnAmount?: number;

  /**
   * 本期领料量
   */
  issueQty?: number;

  /**
   * 本期领料额
   */
  issueAmount?: number;

  /**
   * 本期退料量
   */
  issueReturnQty?: number;

  /**
   * 本期退料额
   */
  issueReturnAmount?: number;

  /**
   * 本期调拨（入）量
   */
  transferInQty?: number;

  /**
   * 本期调拨（入）额
   */
  transferInAmount?: number;

  /**
   * 本期调拨（出）量
   */
  transferOutQty?: number;

  /**
   * 本期调拨（出）额
   */
  transferOutAmount?: number;

  /**
   * 本期调整（入）量
   */
  adjustInQty?: number;

  /**
   * 本期调整（入）额
   */
  adjustInAmount?: number;

  /**
   * 本期调整（出）量
   */
  adjustOutQty?: number;

  /**
   * 本期调整（出）额
   */
  adjustOutAmount?: number;

  /**
   * 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
   */
  closingQty?: number;

  /**
   * 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
   */
  closingAmount?: number;

  /**
   * 本期入库净量（入库相关轧差）
   */
  netInboundQty?: number;

  /**
   * 本期入库净额
   */
  netInboundAmount?: number;

  /**
   * 本期销货净量（= 本期销货量 − 本期销退量）
   */
  netSalesQty?: number;

  /**
   * 本期销货净额（= 本期销货额 − 本期销退额）
   */
  netSalesAmount?: number;

  /**
   * 本期领料净量（= 本期领料量 − 本期退料量）
   */
  netIssueQty?: number;

  /**
   * 本期领料净额（= 本期领料额 − 本期退料额）
   */
  netIssueAmount?: number;

  /**
   * 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
   */
  netTransferQty?: number;

  /**
   * 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
   */
  netTransferAmount?: number;

  /**
   * 本期调整净量（= 本期调整入量 − 本期调整出量）
   */
  netAdjustQty?: number;

  /**
   * 本期调整净额（= 本期调整入额 − 本期调整出额）
   */
  netAdjustAmount?: number;

  /**
   * 本期库存净量（= 期末库存量 − 期初库存量）
   */
  netInventoryQty?: number;

  /**
   * 本期库存净额（= 期末库存额 − 期初库存额）
   */
  netInventoryAmount?: number;

  /**
   * 本期采购净量
   */
  netPurchaseQty?: number;

  /**
   * 本期采购净额
   */
  netPurchaseAmount?: number;

  /**
   * 本期采购入库量
   */
  purchaseInboundQty?: number;

  /**
   * 本期采购入库额
   */
  purchaseInboundAmount?: number;

  /**
   * 本期工单入库量
   */
  productionInboundQty?: number;

  /**
   * 本期工单入库额
   */
  productionInboundAmount?: number;

  /**
   * 本期库存领料量
   */
  stockIssueQty?: number;

  /**
   * 本期库存领料额
   */
  stockIssueAmount?: number;

  /**
   * 本期工单领料量
   */
  productionIssueQty?: number;

  /**
   * 本期工单领料额
   */
  productionIssueAmount?: number;

  /**
   * 采购差异（采购价格/数量成本差异）
   */
  purchaseVariance?: number;

  /**
   * 生产差异（工单入库/领用成本差异）
   */
  productionVariance?: number;

  /**
   * 销货差异（销货出库成本差异）
   */
  salesVariance?: number;

  /**
   * 其他差异
   */
  otherVariance?: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=停用）
   */
  psiStatus?: number;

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
 * PurchaseSalesInventory 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseSalesInventoryExport
 * @description 对应后端 TaktPurchaseSalesInventoryExportDto
 */
export interface PurchaseSalesInventoryExport {
  /**
   * PurchaseSalesInventoryID
   */
  purchaseSalesInventoryId: string;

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
   * 会计期间（YYYY-MM；Length=7）
   */
  periodCode: string;

  /**
   * 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
   */
  warehouseCode: string;

  /**
   * 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
   */
  warehouseDescription?: string;

  /**
   * 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
   */
  binLocation?: string;

  /**
   * 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
   */
  profitCenter?: string;

  /**
   * 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 评估类描述（冗余：按 Valuation 取字典标签联动）
   */
  valuationDescription?: string;

  /**
   * 期初库存量
   */
  openingQty: number;

  /**
   * 期初库存额（IAS 2 / CAS 成本口径）
   */
  openingAmount: number;

  /**
   * 本期入库量（各类入库合计）
   */
  inboundQty: number;

  /**
   * 本期入库额
   */
  inboundAmount: number;

  /**
   * 本期出库量（各类出库合计）
   */
  outboundQty: number;

  /**
   * 本期出库额（结转成本合计）
   */
  outboundAmount: number;

  /**
   * 本期销货量
   */
  salesQty: number;

  /**
   * 本期销货额（销货出库结转成本）
   */
  salesAmount: number;

  /**
   * 本期销退量
   */
  salesReturnQty: number;

  /**
   * 本期销退额
   */
  salesReturnAmount: number;

  /**
   * 本期领料量
   */
  issueQty: number;

  /**
   * 本期领料额
   */
  issueAmount: number;

  /**
   * 本期退料量
   */
  issueReturnQty: number;

  /**
   * 本期退料额
   */
  issueReturnAmount: number;

  /**
   * 本期调拨（入）量
   */
  transferInQty: number;

  /**
   * 本期调拨（入）额
   */
  transferInAmount: number;

  /**
   * 本期调拨（出）量
   */
  transferOutQty: number;

  /**
   * 本期调拨（出）额
   */
  transferOutAmount: number;

  /**
   * 本期调整（入）量
   */
  adjustInQty: number;

  /**
   * 本期调整（入）额
   */
  adjustInAmount: number;

  /**
   * 本期调整（出）量
   */
  adjustOutQty: number;

  /**
   * 本期调整（出）额
   */
  adjustOutAmount: number;

  /**
   * 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
   */
  closingQty: number;

  /**
   * 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
   */
  closingAmount: number;

  /**
   * 本期入库净量（入库相关轧差）
   */
  netInboundQty: number;

  /**
   * 本期入库净额
   */
  netInboundAmount: number;

  /**
   * 本期销货净量（= 本期销货量 − 本期销退量）
   */
  netSalesQty: number;

  /**
   * 本期销货净额（= 本期销货额 − 本期销退额）
   */
  netSalesAmount: number;

  /**
   * 本期领料净量（= 本期领料量 − 本期退料量）
   */
  netIssueQty: number;

  /**
   * 本期领料净额（= 本期领料额 − 本期退料额）
   */
  netIssueAmount: number;

  /**
   * 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
   */
  netTransferQty: number;

  /**
   * 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
   */
  netTransferAmount: number;

  /**
   * 本期调整净量（= 本期调整入量 − 本期调整出量）
   */
  netAdjustQty: number;

  /**
   * 本期调整净额（= 本期调整入额 − 本期调整出额）
   */
  netAdjustAmount: number;

  /**
   * 本期库存净量（= 期末库存量 − 期初库存量）
   */
  netInventoryQty: number;

  /**
   * 本期库存净额（= 期末库存额 − 期初库存额）
   */
  netInventoryAmount: number;

  /**
   * 本期采购净量
   */
  netPurchaseQty: number;

  /**
   * 本期采购净额
   */
  netPurchaseAmount: number;

  /**
   * 本期采购入库量
   */
  purchaseInboundQty: number;

  /**
   * 本期采购入库额
   */
  purchaseInboundAmount: number;

  /**
   * 本期工单入库量
   */
  productionInboundQty: number;

  /**
   * 本期工单入库额
   */
  productionInboundAmount: number;

  /**
   * 本期库存领料量
   */
  stockIssueQty: number;

  /**
   * 本期库存领料额
   */
  stockIssueAmount: number;

  /**
   * 本期工单领料量
   */
  productionIssueQty: number;

  /**
   * 本期工单领料额
   */
  productionIssueAmount: number;

  /**
   * 采购差异（采购价格/数量成本差异）
   */
  purchaseVariance: number;

  /**
   * 生产差异（工单入库/领用成本差异）
   */
  productionVariance: number;

  /**
   * 销货差异（销货出库成本差异）
   */
  salesVariance: number;

  /**
   * 其他差异
   */
  otherVariance: number;

  /**
   * 币种（字典 accounting_financial_currency_code；ISO 4217）
   */
  currencyCode: string;

  /**
   * 排序号（回填；越小越靠前）
   */
  sortOrder: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=停用）
   */
  psiStatus: number;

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

