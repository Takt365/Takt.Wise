// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/accounting/financial
// 文件名称：inventoryProvisionLine.types.ts
// 创建时间：2026-11-12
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
 * 存货跌价准备明细（参照业界跌价明细列：物料分类 + 库存/成本/售价 + A/B/C 库存与比例 + 库龄准备/NRV 准备/最终准备/调整准备 + A 类 1～10 年数量与余额 + B/C 余额； 计量仍服从 IAS 2 / CAS《存货》成本与可变现净值孰低；库龄分档仅作呆滞辅助）
 * 对应前端 TaktInventoryProvisionLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 InventoryProvisionLine
 * @description 对应后端 TaktInventoryProvisionLineDto
 */
export interface InventoryProvisionLine extends CompanyDtoBase {
  /**
   * InventoryProvisionLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  inventoryProvisionLineId: string;

  /**
   * 存货跌价准备主表ID（主子表关系）
   */
  inventoryProvisionHeaderId: string;

  /**
   * 存货跌价准备主表名称（填充字段）
   */
  inventoryProvisionHeaderName?: string;

  /**
   * 跌价准备编码（冗余，便于查询）
   */
  inventoryProvisionCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
   */
  itemType?: string;

  /**
   * 产品组（对应对方 Division；与销售产品组同长 Length=2）
   */
  division?: string;

  /**
   * 品类（对应对方 Category）
   */
  category?: string;

  /**
   * 机种组（对应对方 Model Group）
   */
  modelGroup?: string;

  /**
   * 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 机种（对应对方 Model；Length=40）
   */
  modelCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存数量（对应对方 Inventory Qty；基本单位期末结存）
   */
  stockQuantity: number;

  /**
   * 单位成本（对应对方 Unit Cost）
   */
  unitCost: number;

  /**
   * 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
   */
  extendedCost: number;

  /**
   * 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
   */
  sellablePrice: number;

  /**
   * 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
   */
  normalQty: number;

  /**
   * B类库存数量（对应对方 B-Stock Qty）
   */
  bStockQty: number;

  /**
   * B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
   */
  bReserveRatio: number;

  /**
   * C类库存数量（对应对方 C-Stock Qty）
   */
  cStockQty: number;

  /**
   * C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
   */
  cReserveRatio: number;

  /**
   * 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
   */
  agingReserve: number;

  /**
   * 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
   */
  nrvReserve: number;

  /**
   * 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
   */
  finalReserve: number;

  /**
   * 调整跌价准备（对应对方 Adjustments Reserve）
   */
  adjustmentsReserve: number;

  /**
   * B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
   */
  bStockReserve: number;

  /**
   * C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
   */
  cStockReserve: number;

  /**
   * 跌价准备合计（对应对方 Total Reserve）
   */
  totalReserve: number;

  /**
   * 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
   */
  currentReserve: number;

  /**
   * 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
   */
  addReserveRequired: number;

  /**
   * A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
   */
  aStockQty1Year: number;

  /**
   * A类2年库龄数量（对应对方 A-StockQty(2 Year)）
   */
  aStockQty2Year: number;

  /**
   * A类3年库龄数量（对应对方 A-StockQty(3 Year)）
   */
  aStockQty3Year: number;

  /**
   * A类4年库龄数量（对应对方 A-StockQty(4 Year)）
   */
  aStockQty4Year: number;

  /**
   * A类5年库龄数量（对应对方 A-StockQty(5 Year)）
   */
  aStockQty5Year: number;

  /**
   * A类6年库龄数量（对应对方 A-StockQty(6 Year)）
   */
  aStockQty6Year: number;

  /**
   * A类7年库龄数量（对应对方 A-StockQty(7 Year)）
   */
  aStockQty7Year: number;

  /**
   * A类8年库龄数量（对应对方 A-StockQty(8 Year)）
   */
  aStockQty8Year: number;

  /**
   * A类9年库龄数量（对应对方 A-StockQty(9 Year)）
   */
  aStockQty9Year: number;

  /**
   * A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
   */
  aStockQty10Year: number;

  /**
   * 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
   */
  reserveAmount: number;

  /**
   * A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
   */
  aBalance1Year: number;

  /**
   * A类2年库龄余额（对应对方 A-Balance(2Year)）
   */
  aBalance2Year: number;

  /**
   * A类3年库龄余额（对应对方 A-Balance(3Year)）
   */
  aBalance3Year: number;

  /**
   * A类4年库龄余额（对应对方 A-Balance(4Year)）
   */
  aBalance4Year: number;

  /**
   * A类5年库龄余额（对应对方 A-Balance(5Year)）
   */
  aBalance5Year: number;

  /**
   * A类6年库龄余额（对应对方 A-Balance(6Year)）
   */
  aBalance6Year: number;

  /**
   * A类7年库龄余额（对应对方 A-Balance(7Year)）
   */
  aBalance7Year: number;

  /**
   * A类8年库龄余额（对应对方 A-Balance(8Year)）
   */
  aBalance8Year: number;

  /**
   * A类9年库龄余额（对应对方 A-Balance(9Year)）
   */
  aBalance9Year: number;

  /**
   * A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
   */
  aBalance10Year: number;

  /**
   * B类余额（对应对方 B-Balance；B 类库存成本金额）
   */
  bBalance: number;

  /**
   * C类余额（对应对方 C-Balance；C 类库存成本金额）
   */
  cBalance: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 存货跌价准备主表 （主表：TaktInventoryProvisionHeader）
   */
  inventoryProvisionHeader?: InventoryProvisionHeader;

}


/**
 * InventoryProvisionLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 InventoryProvisionLineQuery
 * @description 对应后端 TaktInventoryProvisionLineQueryDto
 */
export interface InventoryProvisionLineQuery extends TaktPagedQuery {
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
   * 存货跌价准备主表ID（主子表关系）
   */
  inventoryProvisionHeaderId?: string;

  /**
   * 跌价准备编码（冗余，便于查询）
   */
  inventoryProvisionCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
   */
  itemType?: string;

  /**
   * 产品组（对应对方 Division；与销售产品组同长 Length=2）
   */
  division?: string;

  /**
   * 品类（对应对方 Category）
   */
  category?: string;

  /**
   * 机种组（对应对方 Model Group）
   */
  modelGroup?: string;

  /**
   * 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 机种（对应对方 Model；Length=40）
   */
  modelCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存数量（对应对方 Inventory Qty；基本单位期末结存）
   */
  stockQuantity?: number;

  /**
   * 单位成本（对应对方 Unit Cost）
   */
  unitCost?: number;

  /**
   * 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
   */
  extendedCost?: number;

  /**
   * 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
   */
  sellablePrice?: number;

  /**
   * 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
   */
  normalQty?: number;

  /**
   * B类库存数量（对应对方 B-Stock Qty）
   */
  bStockQty?: number;

  /**
   * B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
   */
  bReserveRatio?: number;

  /**
   * C类库存数量（对应对方 C-Stock Qty）
   */
  cStockQty?: number;

  /**
   * C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
   */
  cReserveRatio?: number;

  /**
   * 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
   */
  agingReserve?: number;

  /**
   * 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
   */
  nrvReserve?: number;

  /**
   * 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
   */
  finalReserve?: number;

  /**
   * 调整跌价准备（对应对方 Adjustments Reserve）
   */
  adjustmentsReserve?: number;

  /**
   * B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
   */
  bStockReserve?: number;

  /**
   * C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
   */
  cStockReserve?: number;

  /**
   * 跌价准备合计（对应对方 Total Reserve）
   */
  totalReserve?: number;

  /**
   * 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
   */
  currentReserve?: number;

  /**
   * 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
   */
  addReserveRequired?: number;

  /**
   * A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
   */
  aStockQty1Year?: number;

  /**
   * A类2年库龄数量（对应对方 A-StockQty(2 Year)）
   */
  aStockQty2Year?: number;

  /**
   * A类3年库龄数量（对应对方 A-StockQty(3 Year)）
   */
  aStockQty3Year?: number;

  /**
   * A类4年库龄数量（对应对方 A-StockQty(4 Year)）
   */
  aStockQty4Year?: number;

  /**
   * A类5年库龄数量（对应对方 A-StockQty(5 Year)）
   */
  aStockQty5Year?: number;

  /**
   * A类6年库龄数量（对应对方 A-StockQty(6 Year)）
   */
  aStockQty6Year?: number;

  /**
   * A类7年库龄数量（对应对方 A-StockQty(7 Year)）
   */
  aStockQty7Year?: number;

  /**
   * A类8年库龄数量（对应对方 A-StockQty(8 Year)）
   */
  aStockQty8Year?: number;

  /**
   * A类9年库龄数量（对应对方 A-StockQty(9 Year)）
   */
  aStockQty9Year?: number;

  /**
   * A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
   */
  aStockQty10Year?: number;

  /**
   * 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
   */
  reserveAmount?: number;

  /**
   * A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
   */
  aBalance1Year?: number;

  /**
   * A类2年库龄余额（对应对方 A-Balance(2Year)）
   */
  aBalance2Year?: number;

  /**
   * A类3年库龄余额（对应对方 A-Balance(3Year)）
   */
  aBalance3Year?: number;

  /**
   * A类4年库龄余额（对应对方 A-Balance(4Year)）
   */
  aBalance4Year?: number;

  /**
   * A类5年库龄余额（对应对方 A-Balance(5Year)）
   */
  aBalance5Year?: number;

  /**
   * A类6年库龄余额（对应对方 A-Balance(6Year)）
   */
  aBalance6Year?: number;

  /**
   * A类7年库龄余额（对应对方 A-Balance(7Year)）
   */
  aBalance7Year?: number;

  /**
   * A类8年库龄余额（对应对方 A-Balance(8Year)）
   */
  aBalance8Year?: number;

  /**
   * A类9年库龄余额（对应对方 A-Balance(9Year)）
   */
  aBalance9Year?: number;

  /**
   * A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
   */
  aBalance10Year?: number;

  /**
   * B类余额（对应对方 B-Balance；B 类库存成本金额）
   */
  bBalance?: number;

  /**
   * C类余额（对应对方 C-Balance；C 类库存成本金额）
   */
  cBalance?: number;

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
 * 创建InventoryProvisionLine DTO
 * 对应前端 InventoryProvisionLineCreate
 * @description 对应后端 TaktInventoryProvisionLineCreateDto
 */
export interface InventoryProvisionLineCreate {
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
   * 存货跌价准备主表ID（主子表关系）
   */
  inventoryProvisionHeaderId: string;

  /**
   * 跌价准备编码（冗余，便于查询）
   */
  inventoryProvisionCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
   */
  itemType?: string;

  /**
   * 产品组（对应对方 Division；与销售产品组同长 Length=2）
   */
  division?: string;

  /**
   * 品类（对应对方 Category）
   */
  category?: string;

  /**
   * 机种组（对应对方 Model Group）
   */
  modelGroup?: string;

  /**
   * 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 机种（对应对方 Model；Length=40）
   */
  modelCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存数量（对应对方 Inventory Qty；基本单位期末结存）
   */
  stockQuantity: number;

  /**
   * 单位成本（对应对方 Unit Cost）
   */
  unitCost: number;

  /**
   * 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
   */
  extendedCost: number;

  /**
   * 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
   */
  sellablePrice: number;

  /**
   * 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
   */
  normalQty: number;

  /**
   * B类库存数量（对应对方 B-Stock Qty）
   */
  bStockQty: number;

  /**
   * B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
   */
  bReserveRatio: number;

  /**
   * C类库存数量（对应对方 C-Stock Qty）
   */
  cStockQty: number;

  /**
   * C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
   */
  cReserveRatio: number;

  /**
   * 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
   */
  agingReserve: number;

  /**
   * 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
   */
  nrvReserve: number;

  /**
   * 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
   */
  finalReserve: number;

  /**
   * 调整跌价准备（对应对方 Adjustments Reserve）
   */
  adjustmentsReserve: number;

  /**
   * B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
   */
  bStockReserve: number;

  /**
   * C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
   */
  cStockReserve: number;

  /**
   * 跌价准备合计（对应对方 Total Reserve）
   */
  totalReserve: number;

  /**
   * 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
   */
  currentReserve: number;

  /**
   * 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
   */
  addReserveRequired: number;

  /**
   * A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
   */
  aStockQty1Year: number;

  /**
   * A类2年库龄数量（对应对方 A-StockQty(2 Year)）
   */
  aStockQty2Year: number;

  /**
   * A类3年库龄数量（对应对方 A-StockQty(3 Year)）
   */
  aStockQty3Year: number;

  /**
   * A类4年库龄数量（对应对方 A-StockQty(4 Year)）
   */
  aStockQty4Year: number;

  /**
   * A类5年库龄数量（对应对方 A-StockQty(5 Year)）
   */
  aStockQty5Year: number;

  /**
   * A类6年库龄数量（对应对方 A-StockQty(6 Year)）
   */
  aStockQty6Year: number;

  /**
   * A类7年库龄数量（对应对方 A-StockQty(7 Year)）
   */
  aStockQty7Year: number;

  /**
   * A类8年库龄数量（对应对方 A-StockQty(8 Year)）
   */
  aStockQty8Year: number;

  /**
   * A类9年库龄数量（对应对方 A-StockQty(9 Year)）
   */
  aStockQty9Year: number;

  /**
   * A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
   */
  aStockQty10Year: number;

  /**
   * 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
   */
  reserveAmount: number;

  /**
   * A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
   */
  aBalance1Year: number;

  /**
   * A类2年库龄余额（对应对方 A-Balance(2Year)）
   */
  aBalance2Year: number;

  /**
   * A类3年库龄余额（对应对方 A-Balance(3Year)）
   */
  aBalance3Year: number;

  /**
   * A类4年库龄余额（对应对方 A-Balance(4Year)）
   */
  aBalance4Year: number;

  /**
   * A类5年库龄余额（对应对方 A-Balance(5Year)）
   */
  aBalance5Year: number;

  /**
   * A类6年库龄余额（对应对方 A-Balance(6Year)）
   */
  aBalance6Year: number;

  /**
   * A类7年库龄余额（对应对方 A-Balance(7Year)）
   */
  aBalance7Year: number;

  /**
   * A类8年库龄余额（对应对方 A-Balance(8Year)）
   */
  aBalance8Year: number;

  /**
   * A类9年库龄余额（对应对方 A-Balance(9Year)）
   */
  aBalance9Year: number;

  /**
   * A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
   */
  aBalance10Year: number;

  /**
   * B类余额（对应对方 B-Balance；B 类库存成本金额）
   */
  bBalance: number;

  /**
   * C类余额（对应对方 C-Balance；C 类库存成本金额）
   */
  cBalance: number;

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
 * 更新InventoryProvisionLine DTO
 * 继承 TaktInventoryProvisionLineCreateDto，添加 InventoryProvisionLineId 字段
 * 对应前端 InventoryProvisionLineUpdate
 * @description 对应后端 TaktInventoryProvisionLineUpdateDto
 */
export interface InventoryProvisionLineUpdate extends InventoryProvisionLineCreate {
  /**
   * InventoryProvisionLineID（标识要更新的实体）
   */
  inventoryProvisionLineId: string;

}


/**
 * InventoryProvisionLine 作废/撤销作废 DTO
 * 对应前端 InventoryProvisionLineObsolete
 * @description 对应后端 TaktInventoryProvisionLineObsoleteDto
 */
export interface InventoryProvisionLineObsolete {
  /**
   * InventoryProvisionLineID
   */
  inventoryProvisionLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * InventoryProvisionLine 导入模板行 DTO
 * 对应前端 InventoryProvisionLineTemplate
 * @description 对应后端 TaktInventoryProvisionLineTemplateDto
 */
export interface InventoryProvisionLineTemplate {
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
   * 存货跌价准备主表ID（主子表关系）
   */
  inventoryProvisionHeaderId?: string;

  /**
   * 跌价准备编码（冗余，便于查询）
   */
  inventoryProvisionCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
   */
  itemType?: string;

  /**
   * 产品组（对应对方 Division；与销售产品组同长 Length=2）
   */
  division?: string;

  /**
   * 品类（对应对方 Category）
   */
  category?: string;

  /**
   * 机种组（对应对方 Model Group）
   */
  modelGroup?: string;

  /**
   * 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 机种（对应对方 Model；Length=40）
   */
  modelCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存数量（对应对方 Inventory Qty；基本单位期末结存）
   */
  stockQuantity?: number;

  /**
   * 单位成本（对应对方 Unit Cost）
   */
  unitCost?: number;

  /**
   * 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
   */
  extendedCost?: number;

  /**
   * 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
   */
  sellablePrice?: number;

  /**
   * 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
   */
  normalQty?: number;

  /**
   * B类库存数量（对应对方 B-Stock Qty）
   */
  bStockQty?: number;

  /**
   * B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
   */
  bReserveRatio?: number;

  /**
   * C类库存数量（对应对方 C-Stock Qty）
   */
  cStockQty?: number;

  /**
   * C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
   */
  cReserveRatio?: number;

  /**
   * 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
   */
  agingReserve?: number;

  /**
   * 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
   */
  nrvReserve?: number;

  /**
   * 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
   */
  finalReserve?: number;

  /**
   * 调整跌价准备（对应对方 Adjustments Reserve）
   */
  adjustmentsReserve?: number;

  /**
   * B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
   */
  bStockReserve?: number;

  /**
   * C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
   */
  cStockReserve?: number;

  /**
   * 跌价准备合计（对应对方 Total Reserve）
   */
  totalReserve?: number;

  /**
   * 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
   */
  currentReserve?: number;

  /**
   * 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
   */
  addReserveRequired?: number;

  /**
   * A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
   */
  aStockQty1Year?: number;

  /**
   * A类2年库龄数量（对应对方 A-StockQty(2 Year)）
   */
  aStockQty2Year?: number;

  /**
   * A类3年库龄数量（对应对方 A-StockQty(3 Year)）
   */
  aStockQty3Year?: number;

  /**
   * A类4年库龄数量（对应对方 A-StockQty(4 Year)）
   */
  aStockQty4Year?: number;

  /**
   * A类5年库龄数量（对应对方 A-StockQty(5 Year)）
   */
  aStockQty5Year?: number;

  /**
   * A类6年库龄数量（对应对方 A-StockQty(6 Year)）
   */
  aStockQty6Year?: number;

  /**
   * A类7年库龄数量（对应对方 A-StockQty(7 Year)）
   */
  aStockQty7Year?: number;

  /**
   * A类8年库龄数量（对应对方 A-StockQty(8 Year)）
   */
  aStockQty8Year?: number;

  /**
   * A类9年库龄数量（对应对方 A-StockQty(9 Year)）
   */
  aStockQty9Year?: number;

  /**
   * A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
   */
  aStockQty10Year?: number;

  /**
   * 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
   */
  reserveAmount?: number;

  /**
   * A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
   */
  aBalance1Year?: number;

  /**
   * A类2年库龄余额（对应对方 A-Balance(2Year)）
   */
  aBalance2Year?: number;

  /**
   * A类3年库龄余额（对应对方 A-Balance(3Year)）
   */
  aBalance3Year?: number;

  /**
   * A类4年库龄余额（对应对方 A-Balance(4Year)）
   */
  aBalance4Year?: number;

  /**
   * A类5年库龄余额（对应对方 A-Balance(5Year)）
   */
  aBalance5Year?: number;

  /**
   * A类6年库龄余额（对应对方 A-Balance(6Year)）
   */
  aBalance6Year?: number;

  /**
   * A类7年库龄余额（对应对方 A-Balance(7Year)）
   */
  aBalance7Year?: number;

  /**
   * A类8年库龄余额（对应对方 A-Balance(8Year)）
   */
  aBalance8Year?: number;

  /**
   * A类9年库龄余额（对应对方 A-Balance(9Year)）
   */
  aBalance9Year?: number;

  /**
   * A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
   */
  aBalance10Year?: number;

  /**
   * B类余额（对应对方 B-Balance；B 类库存成本金额）
   */
  bBalance?: number;

  /**
   * C类余额（对应对方 C-Balance；C 类库存成本金额）
   */
  cBalance?: number;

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
 * InventoryProvisionLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 InventoryProvisionLineImport
 * @description 对应后端 TaktInventoryProvisionLineImportDto
 */
export interface InventoryProvisionLineImport {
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
   * 存货跌价准备主表ID（主子表关系）
   */
  inventoryProvisionHeaderId?: string;

  /**
   * 跌价准备编码（冗余，便于查询）
   */
  inventoryProvisionCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
   */
  itemType?: string;

  /**
   * 产品组（对应对方 Division；与销售产品组同长 Length=2）
   */
  division?: string;

  /**
   * 品类（对应对方 Category）
   */
  category?: string;

  /**
   * 机种组（对应对方 Model Group）
   */
  modelGroup?: string;

  /**
   * 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 机种（对应对方 Model；Length=40）
   */
  modelCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation?: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存数量（对应对方 Inventory Qty；基本单位期末结存）
   */
  stockQuantity?: number;

  /**
   * 单位成本（对应对方 Unit Cost）
   */
  unitCost?: number;

  /**
   * 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
   */
  extendedCost?: number;

  /**
   * 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
   */
  sellablePrice?: number;

  /**
   * 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
   */
  normalQty?: number;

  /**
   * B类库存数量（对应对方 B-Stock Qty）
   */
  bStockQty?: number;

  /**
   * B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
   */
  bReserveRatio?: number;

  /**
   * C类库存数量（对应对方 C-Stock Qty）
   */
  cStockQty?: number;

  /**
   * C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
   */
  cReserveRatio?: number;

  /**
   * 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
   */
  agingReserve?: number;

  /**
   * 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
   */
  nrvReserve?: number;

  /**
   * 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
   */
  finalReserve?: number;

  /**
   * 调整跌价准备（对应对方 Adjustments Reserve）
   */
  adjustmentsReserve?: number;

  /**
   * B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
   */
  bStockReserve?: number;

  /**
   * C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
   */
  cStockReserve?: number;

  /**
   * 跌价准备合计（对应对方 Total Reserve）
   */
  totalReserve?: number;

  /**
   * 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
   */
  currentReserve?: number;

  /**
   * 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
   */
  addReserveRequired?: number;

  /**
   * A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
   */
  aStockQty1Year?: number;

  /**
   * A类2年库龄数量（对应对方 A-StockQty(2 Year)）
   */
  aStockQty2Year?: number;

  /**
   * A类3年库龄数量（对应对方 A-StockQty(3 Year)）
   */
  aStockQty3Year?: number;

  /**
   * A类4年库龄数量（对应对方 A-StockQty(4 Year)）
   */
  aStockQty4Year?: number;

  /**
   * A类5年库龄数量（对应对方 A-StockQty(5 Year)）
   */
  aStockQty5Year?: number;

  /**
   * A类6年库龄数量（对应对方 A-StockQty(6 Year)）
   */
  aStockQty6Year?: number;

  /**
   * A类7年库龄数量（对应对方 A-StockQty(7 Year)）
   */
  aStockQty7Year?: number;

  /**
   * A类8年库龄数量（对应对方 A-StockQty(8 Year)）
   */
  aStockQty8Year?: number;

  /**
   * A类9年库龄数量（对应对方 A-StockQty(9 Year)）
   */
  aStockQty9Year?: number;

  /**
   * A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
   */
  aStockQty10Year?: number;

  /**
   * 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
   */
  reserveAmount?: number;

  /**
   * A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
   */
  aBalance1Year?: number;

  /**
   * A类2年库龄余额（对应对方 A-Balance(2Year)）
   */
  aBalance2Year?: number;

  /**
   * A类3年库龄余额（对应对方 A-Balance(3Year)）
   */
  aBalance3Year?: number;

  /**
   * A类4年库龄余额（对应对方 A-Balance(4Year)）
   */
  aBalance4Year?: number;

  /**
   * A类5年库龄余额（对应对方 A-Balance(5Year)）
   */
  aBalance5Year?: number;

  /**
   * A类6年库龄余额（对应对方 A-Balance(6Year)）
   */
  aBalance6Year?: number;

  /**
   * A类7年库龄余额（对应对方 A-Balance(7Year)）
   */
  aBalance7Year?: number;

  /**
   * A类8年库龄余额（对应对方 A-Balance(8Year)）
   */
  aBalance8Year?: number;

  /**
   * A类9年库龄余额（对应对方 A-Balance(9Year)）
   */
  aBalance9Year?: number;

  /**
   * A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
   */
  aBalance10Year?: number;

  /**
   * B类余额（对应对方 B-Balance；B 类库存成本金额）
   */
  bBalance?: number;

  /**
   * C类余额（对应对方 C-Balance；C 类库存成本金额）
   */
  cBalance?: number;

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
 * InventoryProvisionLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 InventoryProvisionLineExport
 * @description 对应后端 TaktInventoryProvisionLineExportDto
 */
export interface InventoryProvisionLineExport {
  /**
   * InventoryProvisionLineID
   */
  inventoryProvisionLineId: string;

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
   * 存货跌价准备主表ID（主子表关系）
   */
  inventoryProvisionHeaderId: string;

  /**
   * 跌价准备编码（冗余，便于查询）
   */
  inventoryProvisionCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
   */
  itemType?: string;

  /**
   * 产品组（对应对方 Division；与销售产品组同长 Length=2）
   */
  division?: string;

  /**
   * 品类（对应对方 Category）
   */
  category?: string;

  /**
   * 机种组（对应对方 Model Group）
   */
  modelGroup?: string;

  /**
   * 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
   */
  materialDescription?: string;

  /**
   * 机种（对应对方 Model；Length=40）
   */
  modelCode?: string;

  /**
   * 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
   */
  valuation: string;

  /**
   * 计量单位
   */
  unitCode?: string;

  /**
   * 库存数量（对应对方 Inventory Qty；基本单位期末结存）
   */
  stockQuantity: number;

  /**
   * 单位成本（对应对方 Unit Cost）
   */
  unitCost: number;

  /**
   * 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
   */
  extendedCost: number;

  /**
   * 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
   */
  sellablePrice: number;

  /**
   * 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
   */
  normalQty: number;

  /**
   * B类库存数量（对应对方 B-Stock Qty）
   */
  bStockQty: number;

  /**
   * B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
   */
  bReserveRatio: number;

  /**
   * C类库存数量（对应对方 C-Stock Qty）
   */
  cStockQty: number;

  /**
   * C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
   */
  cReserveRatio: number;

  /**
   * 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
   */
  agingReserve: number;

  /**
   * 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
   */
  nrvReserve: number;

  /**
   * 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
   */
  finalReserve: number;

  /**
   * 调整跌价准备（对应对方 Adjustments Reserve）
   */
  adjustmentsReserve: number;

  /**
   * B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
   */
  bStockReserve: number;

  /**
   * C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
   */
  cStockReserve: number;

  /**
   * 跌价准备合计（对应对方 Total Reserve）
   */
  totalReserve: number;

  /**
   * 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
   */
  currentReserve: number;

  /**
   * 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
   */
  addReserveRequired: number;

  /**
   * A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
   */
  aStockQty1Year: number;

  /**
   * A类2年库龄数量（对应对方 A-StockQty(2 Year)）
   */
  aStockQty2Year: number;

  /**
   * A类3年库龄数量（对应对方 A-StockQty(3 Year)）
   */
  aStockQty3Year: number;

  /**
   * A类4年库龄数量（对应对方 A-StockQty(4 Year)）
   */
  aStockQty4Year: number;

  /**
   * A类5年库龄数量（对应对方 A-StockQty(5 Year)）
   */
  aStockQty5Year: number;

  /**
   * A类6年库龄数量（对应对方 A-StockQty(6 Year)）
   */
  aStockQty6Year: number;

  /**
   * A类7年库龄数量（对应对方 A-StockQty(7 Year)）
   */
  aStockQty7Year: number;

  /**
   * A类8年库龄数量（对应对方 A-StockQty(8 Year)）
   */
  aStockQty8Year: number;

  /**
   * A类9年库龄数量（对应对方 A-StockQty(9 Year)）
   */
  aStockQty9Year: number;

  /**
   * A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
   */
  aStockQty10Year: number;

  /**
   * 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
   */
  reserveAmount: number;

  /**
   * A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
   */
  aBalance1Year: number;

  /**
   * A类2年库龄余额（对应对方 A-Balance(2Year)）
   */
  aBalance2Year: number;

  /**
   * A类3年库龄余额（对应对方 A-Balance(3Year)）
   */
  aBalance3Year: number;

  /**
   * A类4年库龄余额（对应对方 A-Balance(4Year)）
   */
  aBalance4Year: number;

  /**
   * A类5年库龄余额（对应对方 A-Balance(5Year)）
   */
  aBalance5Year: number;

  /**
   * A类6年库龄余额（对应对方 A-Balance(6Year)）
   */
  aBalance6Year: number;

  /**
   * A类7年库龄余额（对应对方 A-Balance(7Year)）
   */
  aBalance7Year: number;

  /**
   * A类8年库龄余额（对应对方 A-Balance(8Year)）
   */
  aBalance8Year: number;

  /**
   * A类9年库龄余额（对应对方 A-Balance(9Year)）
   */
  aBalance9Year: number;

  /**
   * A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
   */
  aBalance10Year: number;

  /**
   * B类余额（对应对方 B-Balance；B 类库存成本金额）
   */
  bBalance: number;

  /**
   * C类余额（对应对方 C-Balance；C 类库存成本金额）
   */
  cBalance: number;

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

