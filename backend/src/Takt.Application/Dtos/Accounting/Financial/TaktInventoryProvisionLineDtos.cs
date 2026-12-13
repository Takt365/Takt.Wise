// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktInventoryProvisionLineDtos.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：InventoryProvisionLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktInventoryProvisionLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Accounting.Financial;

// ========================================
// InventoryProvisionLine 响应 DTO
// ========================================

/// <summary>
/// 存货跌价准备明细（参照业界跌价明细列：物料分类 + 库存/成本/售价 + A/B/C 库存与比例 + 库龄准备/NRV 准备/最终准备/调整准备 + A 类 1～10 年数量与余额 + B/C 余额； 计量仍服从 IAS 2 / CAS《存货》成本与可变现净值孰低；库龄分档仅作呆滞辅助）
/// 对应前端 TaktInventoryProvisionLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktInventoryProvisionLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// InventoryProvisionLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionLineId { get; set; }

    /// <summary>
    /// 存货跌价准备主表ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 存货跌价准备主表名称（填充字段）
    /// </summary>
    public string? InventoryProvisionHeaderName { get; set; }

    /// <summary>
    /// 跌价准备编码（冗余，便于查询）
    /// </summary>
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
    /// </summary>
    public string? ItemType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组（对应对方 Division；与销售产品组同长 Length=2）
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 品类（对应对方 Category）
    /// </summary>
    public string? Category { get; set; } = string.Empty;

    /// <summary>
    /// 机种组（对应对方 Model Group）
    /// </summary>
    public string? ModelGroup { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种（对应对方 Model；Length=40）
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存数量（对应对方 Inventory Qty；基本单位期末结存）
    /// </summary>
    public decimal StockQuantity { get; set; }

    /// <summary>
    /// 单位成本（对应对方 Unit Cost）
    /// </summary>
    public decimal UnitCost { get; set; }

    /// <summary>
    /// 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
    /// </summary>
    public decimal ExtendedCost { get; set; }

    /// <summary>
    /// 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
    /// </summary>
    public decimal SellablePrice { get; set; }

    /// <summary>
    /// 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
    /// </summary>
    public decimal NormalQty { get; set; }

    /// <summary>
    /// B类库存数量（对应对方 B-Stock Qty）
    /// </summary>
    public decimal BStockQty { get; set; }

    /// <summary>
    /// B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
    /// </summary>
    public decimal BReserveRatio { get; set; }

    /// <summary>
    /// C类库存数量（对应对方 C-Stock Qty）
    /// </summary>
    public decimal CStockQty { get; set; }

    /// <summary>
    /// C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
    /// </summary>
    public decimal CReserveRatio { get; set; }

    /// <summary>
    /// 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
    /// </summary>
    public decimal AgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
    /// </summary>
    public decimal NrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
    /// </summary>
    public decimal FinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备（对应对方 Adjustments Reserve）
    /// </summary>
    public decimal AdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
    /// </summary>
    public decimal BStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
    /// </summary>
    public decimal CStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（对应对方 Total Reserve）
    /// </summary>
    public decimal TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
    /// </summary>
    public decimal CurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
    /// </summary>
    public decimal AddReserveRequired { get; set; }

    /// <summary>
    /// A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
    /// </summary>
    public decimal AStockQty1Year { get; set; }

    /// <summary>
    /// A类2年库龄数量（对应对方 A-StockQty(2 Year)）
    /// </summary>
    public decimal AStockQty2Year { get; set; }

    /// <summary>
    /// A类3年库龄数量（对应对方 A-StockQty(3 Year)）
    /// </summary>
    public decimal AStockQty3Year { get; set; }

    /// <summary>
    /// A类4年库龄数量（对应对方 A-StockQty(4 Year)）
    /// </summary>
    public decimal AStockQty4Year { get; set; }

    /// <summary>
    /// A类5年库龄数量（对应对方 A-StockQty(5 Year)）
    /// </summary>
    public decimal AStockQty5Year { get; set; }

    /// <summary>
    /// A类6年库龄数量（对应对方 A-StockQty(6 Year)）
    /// </summary>
    public decimal AStockQty6Year { get; set; }

    /// <summary>
    /// A类7年库龄数量（对应对方 A-StockQty(7 Year)）
    /// </summary>
    public decimal AStockQty7Year { get; set; }

    /// <summary>
    /// A类8年库龄数量（对应对方 A-StockQty(8 Year)）
    /// </summary>
    public decimal AStockQty8Year { get; set; }

    /// <summary>
    /// A类9年库龄数量（对应对方 A-StockQty(9 Year)）
    /// </summary>
    public decimal AStockQty9Year { get; set; }

    /// <summary>
    /// A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
    /// </summary>
    public decimal AStockQty10Year { get; set; }

    /// <summary>
    /// 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
    /// </summary>
    public decimal ReserveAmount { get; set; }

    /// <summary>
    /// A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
    /// </summary>
    public decimal ABalance1Year { get; set; }

    /// <summary>
    /// A类2年库龄余额（对应对方 A-Balance(2Year)）
    /// </summary>
    public decimal ABalance2Year { get; set; }

    /// <summary>
    /// A类3年库龄余额（对应对方 A-Balance(3Year)）
    /// </summary>
    public decimal ABalance3Year { get; set; }

    /// <summary>
    /// A类4年库龄余额（对应对方 A-Balance(4Year)）
    /// </summary>
    public decimal ABalance4Year { get; set; }

    /// <summary>
    /// A类5年库龄余额（对应对方 A-Balance(5Year)）
    /// </summary>
    public decimal ABalance5Year { get; set; }

    /// <summary>
    /// A类6年库龄余额（对应对方 A-Balance(6Year)）
    /// </summary>
    public decimal ABalance6Year { get; set; }

    /// <summary>
    /// A类7年库龄余额（对应对方 A-Balance(7Year)）
    /// </summary>
    public decimal ABalance7Year { get; set; }

    /// <summary>
    /// A类8年库龄余额（对应对方 A-Balance(8Year)）
    /// </summary>
    public decimal ABalance8Year { get; set; }

    /// <summary>
    /// A类9年库龄余额（对应对方 A-Balance(9Year)）
    /// </summary>
    public decimal ABalance9Year { get; set; }

    /// <summary>
    /// A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
    /// </summary>
    public decimal ABalance10Year { get; set; }

    /// <summary>
    /// B类余额（对应对方 B-Balance；B 类库存成本金额）
    /// </summary>
    public decimal BBalance { get; set; }

    /// <summary>
    /// C类余额（对应对方 C-Balance；C 类库存成本金额）
    /// </summary>
    public decimal CBalance { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 存货跌价准备主表
    /// （主表：TaktInventoryProvisionHeader）
    /// </summary>
    public TaktInventoryProvisionHeaderDto? InventoryProvisionHeader { get; set; }

}

// ========================================
// InventoryProvisionLine 查询 DTO
// ========================================

/// <summary>
/// InventoryProvisionLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktInventoryProvisionLineQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货跌价准备主表ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备编码（冗余，便于查询）
    /// </summary>
    public string? InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
    /// </summary>
    public string? ItemType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组（对应对方 Division；与销售产品组同长 Length=2）
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 品类（对应对方 Category）
    /// </summary>
    public string? Category { get; set; } = string.Empty;

    /// <summary>
    /// 机种组（对应对方 Model Group）
    /// </summary>
    public string? ModelGroup { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种（对应对方 Model；Length=40）
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存数量（对应对方 Inventory Qty；基本单位期末结存）
    /// </summary>
    public decimal? StockQuantity { get; set; }

    /// <summary>
    /// 单位成本（对应对方 Unit Cost）
    /// </summary>
    public decimal? UnitCost { get; set; }

    /// <summary>
    /// 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
    /// </summary>
    public decimal? ExtendedCost { get; set; }

    /// <summary>
    /// 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
    /// </summary>
    public decimal? SellablePrice { get; set; }

    /// <summary>
    /// 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
    /// </summary>
    public decimal? NormalQty { get; set; }

    /// <summary>
    /// B类库存数量（对应对方 B-Stock Qty）
    /// </summary>
    public decimal? BStockQty { get; set; }

    /// <summary>
    /// B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
    /// </summary>
    public decimal? BReserveRatio { get; set; }

    /// <summary>
    /// C类库存数量（对应对方 C-Stock Qty）
    /// </summary>
    public decimal? CStockQty { get; set; }

    /// <summary>
    /// C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
    /// </summary>
    public decimal? CReserveRatio { get; set; }

    /// <summary>
    /// 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
    /// </summary>
    public decimal? AgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
    /// </summary>
    public decimal? NrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
    /// </summary>
    public decimal? FinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备（对应对方 Adjustments Reserve）
    /// </summary>
    public decimal? AdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
    /// </summary>
    public decimal? BStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
    /// </summary>
    public decimal? CStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（对应对方 Total Reserve）
    /// </summary>
    public decimal? TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
    /// </summary>
    public decimal? CurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
    /// </summary>
    public decimal? AddReserveRequired { get; set; }

    /// <summary>
    /// A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
    /// </summary>
    public decimal? AStockQty1Year { get; set; }

    /// <summary>
    /// A类2年库龄数量（对应对方 A-StockQty(2 Year)）
    /// </summary>
    public decimal? AStockQty2Year { get; set; }

    /// <summary>
    /// A类3年库龄数量（对应对方 A-StockQty(3 Year)）
    /// </summary>
    public decimal? AStockQty3Year { get; set; }

    /// <summary>
    /// A类4年库龄数量（对应对方 A-StockQty(4 Year)）
    /// </summary>
    public decimal? AStockQty4Year { get; set; }

    /// <summary>
    /// A类5年库龄数量（对应对方 A-StockQty(5 Year)）
    /// </summary>
    public decimal? AStockQty5Year { get; set; }

    /// <summary>
    /// A类6年库龄数量（对应对方 A-StockQty(6 Year)）
    /// </summary>
    public decimal? AStockQty6Year { get; set; }

    /// <summary>
    /// A类7年库龄数量（对应对方 A-StockQty(7 Year)）
    /// </summary>
    public decimal? AStockQty7Year { get; set; }

    /// <summary>
    /// A类8年库龄数量（对应对方 A-StockQty(8 Year)）
    /// </summary>
    public decimal? AStockQty8Year { get; set; }

    /// <summary>
    /// A类9年库龄数量（对应对方 A-StockQty(9 Year)）
    /// </summary>
    public decimal? AStockQty9Year { get; set; }

    /// <summary>
    /// A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
    /// </summary>
    public decimal? AStockQty10Year { get; set; }

    /// <summary>
    /// 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
    /// </summary>
    public decimal? ReserveAmount { get; set; }

    /// <summary>
    /// A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
    /// </summary>
    public decimal? ABalance1Year { get; set; }

    /// <summary>
    /// A类2年库龄余额（对应对方 A-Balance(2Year)）
    /// </summary>
    public decimal? ABalance2Year { get; set; }

    /// <summary>
    /// A类3年库龄余额（对应对方 A-Balance(3Year)）
    /// </summary>
    public decimal? ABalance3Year { get; set; }

    /// <summary>
    /// A类4年库龄余额（对应对方 A-Balance(4Year)）
    /// </summary>
    public decimal? ABalance4Year { get; set; }

    /// <summary>
    /// A类5年库龄余额（对应对方 A-Balance(5Year)）
    /// </summary>
    public decimal? ABalance5Year { get; set; }

    /// <summary>
    /// A类6年库龄余额（对应对方 A-Balance(6Year)）
    /// </summary>
    public decimal? ABalance6Year { get; set; }

    /// <summary>
    /// A类7年库龄余额（对应对方 A-Balance(7Year)）
    /// </summary>
    public decimal? ABalance7Year { get; set; }

    /// <summary>
    /// A类8年库龄余额（对应对方 A-Balance(8Year)）
    /// </summary>
    public decimal? ABalance8Year { get; set; }

    /// <summary>
    /// A类9年库龄余额（对应对方 A-Balance(9Year)）
    /// </summary>
    public decimal? ABalance9Year { get; set; }

    /// <summary>
    /// A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
    /// </summary>
    public decimal? ABalance10Year { get; set; }

    /// <summary>
    /// B类余额（对应对方 B-Balance；B 类库存成本金额）
    /// </summary>
    public decimal? BBalance { get; set; }

    /// <summary>
    /// C类余额（对应对方 C-Balance；C 类库存成本金额）
    /// </summary>
    public decimal? CBalance { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 创建时间（范围查询-开始）
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间（范围查询-结束）
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注（模糊查询）
    /// </summary>
    public string? Remark { get; set; }
}

// ========================================
// 创建InventoryProvisionLine DTO
// ========================================

/// <summary>
/// 创建InventoryProvisionLine DTO
/// </summary>
public class TaktInventoryProvisionLineCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货跌价准备主表ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备编码（冗余，便于查询）
    /// </summary>
    [Required(ErrorMessage = "跌价准备编码（冗余，便于查询）不能为空")]
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
    /// </summary>
    public string? ItemType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组（对应对方 Division；与销售产品组同长 Length=2）
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 品类（对应对方 Category）
    /// </summary>
    public string? Category { get; set; } = string.Empty;

    /// <summary>
    /// 机种组（对应对方 Model Group）
    /// </summary>
    public string? ModelGroup { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [Required(ErrorMessage = "物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种（对应对方 Model；Length=40）
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [Required(ErrorMessage = "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）不能为空")]
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存数量（对应对方 Inventory Qty；基本单位期末结存）
    /// </summary>
    public decimal StockQuantity { get; set; }

    /// <summary>
    /// 单位成本（对应对方 Unit Cost）
    /// </summary>
    public decimal UnitCost { get; set; }

    /// <summary>
    /// 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
    /// </summary>
    public decimal ExtendedCost { get; set; }

    /// <summary>
    /// 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
    /// </summary>
    public decimal SellablePrice { get; set; }

    /// <summary>
    /// 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
    /// </summary>
    public decimal NormalQty { get; set; }

    /// <summary>
    /// B类库存数量（对应对方 B-Stock Qty）
    /// </summary>
    public decimal BStockQty { get; set; }

    /// <summary>
    /// B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
    /// </summary>
    public decimal BReserveRatio { get; set; }

    /// <summary>
    /// C类库存数量（对应对方 C-Stock Qty）
    /// </summary>
    public decimal CStockQty { get; set; }

    /// <summary>
    /// C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
    /// </summary>
    public decimal CReserveRatio { get; set; }

    /// <summary>
    /// 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
    /// </summary>
    public decimal AgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
    /// </summary>
    public decimal NrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
    /// </summary>
    public decimal FinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备（对应对方 Adjustments Reserve）
    /// </summary>
    public decimal AdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
    /// </summary>
    public decimal BStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
    /// </summary>
    public decimal CStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（对应对方 Total Reserve）
    /// </summary>
    public decimal TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
    /// </summary>
    public decimal CurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
    /// </summary>
    public decimal AddReserveRequired { get; set; }

    /// <summary>
    /// A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
    /// </summary>
    public decimal AStockQty1Year { get; set; }

    /// <summary>
    /// A类2年库龄数量（对应对方 A-StockQty(2 Year)）
    /// </summary>
    public decimal AStockQty2Year { get; set; }

    /// <summary>
    /// A类3年库龄数量（对应对方 A-StockQty(3 Year)）
    /// </summary>
    public decimal AStockQty3Year { get; set; }

    /// <summary>
    /// A类4年库龄数量（对应对方 A-StockQty(4 Year)）
    /// </summary>
    public decimal AStockQty4Year { get; set; }

    /// <summary>
    /// A类5年库龄数量（对应对方 A-StockQty(5 Year)）
    /// </summary>
    public decimal AStockQty5Year { get; set; }

    /// <summary>
    /// A类6年库龄数量（对应对方 A-StockQty(6 Year)）
    /// </summary>
    public decimal AStockQty6Year { get; set; }

    /// <summary>
    /// A类7年库龄数量（对应对方 A-StockQty(7 Year)）
    /// </summary>
    public decimal AStockQty7Year { get; set; }

    /// <summary>
    /// A类8年库龄数量（对应对方 A-StockQty(8 Year)）
    /// </summary>
    public decimal AStockQty8Year { get; set; }

    /// <summary>
    /// A类9年库龄数量（对应对方 A-StockQty(9 Year)）
    /// </summary>
    public decimal AStockQty9Year { get; set; }

    /// <summary>
    /// A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
    /// </summary>
    public decimal AStockQty10Year { get; set; }

    /// <summary>
    /// 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
    /// </summary>
    public decimal ReserveAmount { get; set; }

    /// <summary>
    /// A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
    /// </summary>
    public decimal ABalance1Year { get; set; }

    /// <summary>
    /// A类2年库龄余额（对应对方 A-Balance(2Year)）
    /// </summary>
    public decimal ABalance2Year { get; set; }

    /// <summary>
    /// A类3年库龄余额（对应对方 A-Balance(3Year)）
    /// </summary>
    public decimal ABalance3Year { get; set; }

    /// <summary>
    /// A类4年库龄余额（对应对方 A-Balance(4Year)）
    /// </summary>
    public decimal ABalance4Year { get; set; }

    /// <summary>
    /// A类5年库龄余额（对应对方 A-Balance(5Year)）
    /// </summary>
    public decimal ABalance5Year { get; set; }

    /// <summary>
    /// A类6年库龄余额（对应对方 A-Balance(6Year)）
    /// </summary>
    public decimal ABalance6Year { get; set; }

    /// <summary>
    /// A类7年库龄余额（对应对方 A-Balance(7Year)）
    /// </summary>
    public decimal ABalance7Year { get; set; }

    /// <summary>
    /// A类8年库龄余额（对应对方 A-Balance(8Year)）
    /// </summary>
    public decimal ABalance8Year { get; set; }

    /// <summary>
    /// A类9年库龄余额（对应对方 A-Balance(9Year)）
    /// </summary>
    public decimal ABalance9Year { get; set; }

    /// <summary>
    /// A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
    /// </summary>
    public decimal ABalance10Year { get; set; }

    /// <summary>
    /// B类余额（对应对方 B-Balance；B 类库存成本金额）
    /// </summary>
    public decimal BBalance { get; set; }

    /// <summary>
    /// C类余额（对应对方 C-Balance；C 类库存成本金额）
    /// </summary>
    public decimal CBalance { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

// ========================================
// 更新InventoryProvisionLine DTO
// ========================================

/// <summary>
/// 更新InventoryProvisionLine DTO
/// 继承 TaktInventoryProvisionLineCreateDto，添加 InventoryProvisionLineId 字段
/// </summary>
public class TaktInventoryProvisionLineUpdateDto : TaktInventoryProvisionLineCreateDto
{
    /// <summary>
    /// InventoryProvisionLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionLineId { get; set; }

}

// ========================================
// InventoryProvisionLine 作废 DTO
// ========================================

/// <summary>
/// InventoryProvisionLine 作废/撤销作废 DTO
/// </summary>
public class TaktInventoryProvisionLineObsoleteDto
{
    /// <summary>
    /// InventoryProvisionLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// InventoryProvisionLine 导入模板行 DTO
/// </summary>
public class TaktInventoryProvisionLineTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货跌价准备主表ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备编码（冗余，便于查询）
    /// </summary>
    public string? InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
    /// </summary>
    public string? ItemType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组（对应对方 Division；与销售产品组同长 Length=2）
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 品类（对应对方 Category）
    /// </summary>
    public string? Category { get; set; } = string.Empty;

    /// <summary>
    /// 机种组（对应对方 Model Group）
    /// </summary>
    public string? ModelGroup { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种（对应对方 Model；Length=40）
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存数量（对应对方 Inventory Qty；基本单位期末结存）
    /// </summary>
    public decimal? StockQuantity { get; set; }

    /// <summary>
    /// 单位成本（对应对方 Unit Cost）
    /// </summary>
    public decimal? UnitCost { get; set; }

    /// <summary>
    /// 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
    /// </summary>
    public decimal? ExtendedCost { get; set; }

    /// <summary>
    /// 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
    /// </summary>
    public decimal? SellablePrice { get; set; }

    /// <summary>
    /// 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
    /// </summary>
    public decimal? NormalQty { get; set; }

    /// <summary>
    /// B类库存数量（对应对方 B-Stock Qty）
    /// </summary>
    public decimal? BStockQty { get; set; }

    /// <summary>
    /// B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
    /// </summary>
    public decimal? BReserveRatio { get; set; }

    /// <summary>
    /// C类库存数量（对应对方 C-Stock Qty）
    /// </summary>
    public decimal? CStockQty { get; set; }

    /// <summary>
    /// C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
    /// </summary>
    public decimal? CReserveRatio { get; set; }

    /// <summary>
    /// 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
    /// </summary>
    public decimal? AgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
    /// </summary>
    public decimal? NrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
    /// </summary>
    public decimal? FinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备（对应对方 Adjustments Reserve）
    /// </summary>
    public decimal? AdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
    /// </summary>
    public decimal? BStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
    /// </summary>
    public decimal? CStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（对应对方 Total Reserve）
    /// </summary>
    public decimal? TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
    /// </summary>
    public decimal? CurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
    /// </summary>
    public decimal? AddReserveRequired { get; set; }

    /// <summary>
    /// A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
    /// </summary>
    public decimal? AStockQty1Year { get; set; }

    /// <summary>
    /// A类2年库龄数量（对应对方 A-StockQty(2 Year)）
    /// </summary>
    public decimal? AStockQty2Year { get; set; }

    /// <summary>
    /// A类3年库龄数量（对应对方 A-StockQty(3 Year)）
    /// </summary>
    public decimal? AStockQty3Year { get; set; }

    /// <summary>
    /// A类4年库龄数量（对应对方 A-StockQty(4 Year)）
    /// </summary>
    public decimal? AStockQty4Year { get; set; }

    /// <summary>
    /// A类5年库龄数量（对应对方 A-StockQty(5 Year)）
    /// </summary>
    public decimal? AStockQty5Year { get; set; }

    /// <summary>
    /// A类6年库龄数量（对应对方 A-StockQty(6 Year)）
    /// </summary>
    public decimal? AStockQty6Year { get; set; }

    /// <summary>
    /// A类7年库龄数量（对应对方 A-StockQty(7 Year)）
    /// </summary>
    public decimal? AStockQty7Year { get; set; }

    /// <summary>
    /// A类8年库龄数量（对应对方 A-StockQty(8 Year)）
    /// </summary>
    public decimal? AStockQty8Year { get; set; }

    /// <summary>
    /// A类9年库龄数量（对应对方 A-StockQty(9 Year)）
    /// </summary>
    public decimal? AStockQty9Year { get; set; }

    /// <summary>
    /// A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
    /// </summary>
    public decimal? AStockQty10Year { get; set; }

    /// <summary>
    /// 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
    /// </summary>
    public decimal? ReserveAmount { get; set; }

    /// <summary>
    /// A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
    /// </summary>
    public decimal? ABalance1Year { get; set; }

    /// <summary>
    /// A类2年库龄余额（对应对方 A-Balance(2Year)）
    /// </summary>
    public decimal? ABalance2Year { get; set; }

    /// <summary>
    /// A类3年库龄余额（对应对方 A-Balance(3Year)）
    /// </summary>
    public decimal? ABalance3Year { get; set; }

    /// <summary>
    /// A类4年库龄余额（对应对方 A-Balance(4Year)）
    /// </summary>
    public decimal? ABalance4Year { get; set; }

    /// <summary>
    /// A类5年库龄余额（对应对方 A-Balance(5Year)）
    /// </summary>
    public decimal? ABalance5Year { get; set; }

    /// <summary>
    /// A类6年库龄余额（对应对方 A-Balance(6Year)）
    /// </summary>
    public decimal? ABalance6Year { get; set; }

    /// <summary>
    /// A类7年库龄余额（对应对方 A-Balance(7Year)）
    /// </summary>
    public decimal? ABalance7Year { get; set; }

    /// <summary>
    /// A类8年库龄余额（对应对方 A-Balance(8Year)）
    /// </summary>
    public decimal? ABalance8Year { get; set; }

    /// <summary>
    /// A类9年库龄余额（对应对方 A-Balance(9Year)）
    /// </summary>
    public decimal? ABalance9Year { get; set; }

    /// <summary>
    /// A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
    /// </summary>
    public decimal? ABalance10Year { get; set; }

    /// <summary>
    /// B类余额（对应对方 B-Balance；B 类库存成本金额）
    /// </summary>
    public decimal? BBalance { get; set; }

    /// <summary>
    /// C类余额（对应对方 C-Balance；C 类库存成本金额）
    /// </summary>
    public decimal? CBalance { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

/// <summary>
/// InventoryProvisionLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktInventoryProvisionLineImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货跌价准备主表ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备编码（冗余，便于查询）
    /// </summary>
    public string? InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
    /// </summary>
    public string? ItemType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组（对应对方 Division；与销售产品组同长 Length=2）
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 品类（对应对方 Category）
    /// </summary>
    public string? Category { get; set; } = string.Empty;

    /// <summary>
    /// 机种组（对应对方 Model Group）
    /// </summary>
    public string? ModelGroup { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种（对应对方 Model；Length=40）
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存数量（对应对方 Inventory Qty；基本单位期末结存）
    /// </summary>
    public decimal? StockQuantity { get; set; }

    /// <summary>
    /// 单位成本（对应对方 Unit Cost）
    /// </summary>
    public decimal? UnitCost { get; set; }

    /// <summary>
    /// 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
    /// </summary>
    public decimal? ExtendedCost { get; set; }

    /// <summary>
    /// 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
    /// </summary>
    public decimal? SellablePrice { get; set; }

    /// <summary>
    /// 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
    /// </summary>
    public decimal? NormalQty { get; set; }

    /// <summary>
    /// B类库存数量（对应对方 B-Stock Qty）
    /// </summary>
    public decimal? BStockQty { get; set; }

    /// <summary>
    /// B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
    /// </summary>
    public decimal? BReserveRatio { get; set; }

    /// <summary>
    /// C类库存数量（对应对方 C-Stock Qty）
    /// </summary>
    public decimal? CStockQty { get; set; }

    /// <summary>
    /// C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
    /// </summary>
    public decimal? CReserveRatio { get; set; }

    /// <summary>
    /// 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
    /// </summary>
    public decimal? AgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
    /// </summary>
    public decimal? NrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
    /// </summary>
    public decimal? FinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备（对应对方 Adjustments Reserve）
    /// </summary>
    public decimal? AdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
    /// </summary>
    public decimal? BStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
    /// </summary>
    public decimal? CStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（对应对方 Total Reserve）
    /// </summary>
    public decimal? TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
    /// </summary>
    public decimal? CurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
    /// </summary>
    public decimal? AddReserveRequired { get; set; }

    /// <summary>
    /// A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
    /// </summary>
    public decimal? AStockQty1Year { get; set; }

    /// <summary>
    /// A类2年库龄数量（对应对方 A-StockQty(2 Year)）
    /// </summary>
    public decimal? AStockQty2Year { get; set; }

    /// <summary>
    /// A类3年库龄数量（对应对方 A-StockQty(3 Year)）
    /// </summary>
    public decimal? AStockQty3Year { get; set; }

    /// <summary>
    /// A类4年库龄数量（对应对方 A-StockQty(4 Year)）
    /// </summary>
    public decimal? AStockQty4Year { get; set; }

    /// <summary>
    /// A类5年库龄数量（对应对方 A-StockQty(5 Year)）
    /// </summary>
    public decimal? AStockQty5Year { get; set; }

    /// <summary>
    /// A类6年库龄数量（对应对方 A-StockQty(6 Year)）
    /// </summary>
    public decimal? AStockQty6Year { get; set; }

    /// <summary>
    /// A类7年库龄数量（对应对方 A-StockQty(7 Year)）
    /// </summary>
    public decimal? AStockQty7Year { get; set; }

    /// <summary>
    /// A类8年库龄数量（对应对方 A-StockQty(8 Year)）
    /// </summary>
    public decimal? AStockQty8Year { get; set; }

    /// <summary>
    /// A类9年库龄数量（对应对方 A-StockQty(9 Year)）
    /// </summary>
    public decimal? AStockQty9Year { get; set; }

    /// <summary>
    /// A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
    /// </summary>
    public decimal? AStockQty10Year { get; set; }

    /// <summary>
    /// 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
    /// </summary>
    public decimal? ReserveAmount { get; set; }

    /// <summary>
    /// A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
    /// </summary>
    public decimal? ABalance1Year { get; set; }

    /// <summary>
    /// A类2年库龄余额（对应对方 A-Balance(2Year)）
    /// </summary>
    public decimal? ABalance2Year { get; set; }

    /// <summary>
    /// A类3年库龄余额（对应对方 A-Balance(3Year)）
    /// </summary>
    public decimal? ABalance3Year { get; set; }

    /// <summary>
    /// A类4年库龄余额（对应对方 A-Balance(4Year)）
    /// </summary>
    public decimal? ABalance4Year { get; set; }

    /// <summary>
    /// A类5年库龄余额（对应对方 A-Balance(5Year)）
    /// </summary>
    public decimal? ABalance5Year { get; set; }

    /// <summary>
    /// A类6年库龄余额（对应对方 A-Balance(6Year)）
    /// </summary>
    public decimal? ABalance6Year { get; set; }

    /// <summary>
    /// A类7年库龄余额（对应对方 A-Balance(7Year)）
    /// </summary>
    public decimal? ABalance7Year { get; set; }

    /// <summary>
    /// A类8年库龄余额（对应对方 A-Balance(8Year)）
    /// </summary>
    public decimal? ABalance8Year { get; set; }

    /// <summary>
    /// A类9年库龄余额（对应对方 A-Balance(9Year)）
    /// </summary>
    public decimal? ABalance9Year { get; set; }

    /// <summary>
    /// A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
    /// </summary>
    public decimal? ABalance10Year { get; set; }

    /// <summary>
    /// B类余额（对应对方 B-Balance；B 类库存成本金额）
    /// </summary>
    public decimal? BBalance { get; set; }

    /// <summary>
    /// C类余额（对应对方 C-Balance；C 类库存成本金额）
    /// </summary>
    public decimal? CBalance { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

// ========================================
// 导出 DTO
// ========================================

/// <summary>
/// InventoryProvisionLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktInventoryProvisionLineExportDto
{
    /// <summary>
    /// InventoryProvisionLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionLineId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货跌价准备主表ID（主子表关系）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备编码（冗余，便于查询）
    /// </summary>
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 物料类型（对应对方 Item Type；如 RM=原材料、SP=备件等；Length=40）
    /// </summary>
    public string? ItemType { get; set; } = string.Empty;

    /// <summary>
    /// 产品组（对应对方 Division；与销售产品组同长 Length=2）
    /// </summary>
    public string? Division { get; set; } = string.Empty;

    /// <summary>
    /// 品类（对应对方 Category）
    /// </summary>
    public string? Category { get; set; } = string.Empty;

    /// <summary>
    /// 机种组（对应对方 Model Group）
    /// </summary>
    public string? ModelGroup { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（对应对方 Item Number；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种（对应对方 Model；Length=40）
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存数量（对应对方 Inventory Qty；基本单位期末结存）
    /// </summary>
    public decimal StockQuantity { get; set; }

    /// <summary>
    /// 单位成本（对应对方 Unit Cost）
    /// </summary>
    public decimal UnitCost { get; set; }

    /// <summary>
    /// 存货成本金额（对应对方 Extended Cost；通常≈库存数量×单位成本）
    /// </summary>
    public decimal ExtendedCost { get; set; }

    /// <summary>
    /// 可变现售价（对应对方 Sellable Price；IAS 2 估计售价口径）
    /// </summary>
    public decimal SellablePrice { get; set; }

    /// <summary>
    /// 正常库存数量（对应对方 Normal Qty；A 类可售/正常库存）
    /// </summary>
    public decimal NormalQty { get; set; }

    /// <summary>
    /// B类库存数量（对应对方 B-Stock Qty）
    /// </summary>
    public decimal BStockQty { get; set; }

    /// <summary>
    /// B类计提比例（对应对方 B-Reserve Ratio(%)；百分数，如 30 表示 30%）
    /// </summary>
    public decimal BReserveRatio { get; set; }

    /// <summary>
    /// C类库存数量（对应对方 C-Stock Qty）
    /// </summary>
    public decimal CStockQty { get; set; }

    /// <summary>
    /// C类计提比例（对应对方 C-Reserve Ratio(%)；百分数）
    /// </summary>
    public decimal CReserveRatio { get; set; }

    /// <summary>
    /// 库龄跌价准备（对应对方 Aging Reserve；按 A 类库龄规则计提）
    /// </summary>
    public decimal AgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备（对应对方 NRV Reserve；IAS 2 成本与 NRV 孰低）
    /// </summary>
    public decimal NrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备（对应对方 Final Reserve；业务审定后的最终准备）
    /// </summary>
    public decimal FinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备（对应对方 Adjustments Reserve）
    /// </summary>
    public decimal AdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备（对应对方 B-Stock Reserve；通常≈ B 余额×B 比例）
    /// </summary>
    public decimal BStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备（对应对方 C-Stock Reserve；通常≈ C 余额×C 比例）
    /// </summary>
    public decimal CStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（对应对方 Total Reserve）
    /// </summary>
    public decimal TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备（对应对方 Current Reserve；期初/账面已有准备）
    /// </summary>
    public decimal CurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备（对应对方 AddReserveRequired；合计准备 − 现有准备，&lt;0 时可转回）
    /// </summary>
    public decimal AddReserveRequired { get; set; }

    /// <summary>
    /// A类1年库龄数量（对应对方 A-StockQty(1 Year)；A 类各年数量之和应等于正常库存数量）
    /// </summary>
    public decimal AStockQty1Year { get; set; }

    /// <summary>
    /// A类2年库龄数量（对应对方 A-StockQty(2 Year)）
    /// </summary>
    public decimal AStockQty2Year { get; set; }

    /// <summary>
    /// A类3年库龄数量（对应对方 A-StockQty(3 Year)）
    /// </summary>
    public decimal AStockQty3Year { get; set; }

    /// <summary>
    /// A类4年库龄数量（对应对方 A-StockQty(4 Year)）
    /// </summary>
    public decimal AStockQty4Year { get; set; }

    /// <summary>
    /// A类5年库龄数量（对应对方 A-StockQty(5 Year)）
    /// </summary>
    public decimal AStockQty5Year { get; set; }

    /// <summary>
    /// A类6年库龄数量（对应对方 A-StockQty(6 Year)）
    /// </summary>
    public decimal AStockQty6Year { get; set; }

    /// <summary>
    /// A类7年库龄数量（对应对方 A-StockQty(7 Year)）
    /// </summary>
    public decimal AStockQty7Year { get; set; }

    /// <summary>
    /// A类8年库龄数量（对应对方 A-StockQty(8 Year)）
    /// </summary>
    public decimal AStockQty8Year { get; set; }

    /// <summary>
    /// A类9年库龄数量（对应对方 A-StockQty(9 Year)）
    /// </summary>
    public decimal AStockQty9Year { get; set; }

    /// <summary>
    /// A类10年库龄数量（对应对方 A-StockQty(10 Year)；含 10 年及以上）
    /// </summary>
    public decimal AStockQty10Year { get; set; }

    /// <summary>
    /// 库龄准备金额（对应对方 ReserveAmt；A 类库龄规则计算出的准备金额）
    /// </summary>
    public decimal ReserveAmount { get; set; }

    /// <summary>
    /// A类1年库龄余额（对应对方 A-Balance(1Year)；A 类各年余额之和应等于正常库存对应成本）
    /// </summary>
    public decimal ABalance1Year { get; set; }

    /// <summary>
    /// A类2年库龄余额（对应对方 A-Balance(2Year)）
    /// </summary>
    public decimal ABalance2Year { get; set; }

    /// <summary>
    /// A类3年库龄余额（对应对方 A-Balance(3Year)）
    /// </summary>
    public decimal ABalance3Year { get; set; }

    /// <summary>
    /// A类4年库龄余额（对应对方 A-Balance(4Year)）
    /// </summary>
    public decimal ABalance4Year { get; set; }

    /// <summary>
    /// A类5年库龄余额（对应对方 A-Balance(5Year)）
    /// </summary>
    public decimal ABalance5Year { get; set; }

    /// <summary>
    /// A类6年库龄余额（对应对方 A-Balance(6Year)）
    /// </summary>
    public decimal ABalance6Year { get; set; }

    /// <summary>
    /// A类7年库龄余额（对应对方 A-Balance(7Year)）
    /// </summary>
    public decimal ABalance7Year { get; set; }

    /// <summary>
    /// A类8年库龄余额（对应对方 A-Balance(8Year)）
    /// </summary>
    public decimal ABalance8Year { get; set; }

    /// <summary>
    /// A类9年库龄余额（对应对方 A-Balance(9Year)）
    /// </summary>
    public decimal ABalance9Year { get; set; }

    /// <summary>
    /// A类10年库龄余额（对应对方 A-Balance(10Year)；含 10 年及以上）
    /// </summary>
    public decimal ABalance10Year { get; set; }

    /// <summary>
    /// B类余额（对应对方 B-Balance；B 类库存成本金额）
    /// </summary>
    public decimal BBalance { get; set; }

    /// <summary>
    /// C类余额（对应对方 C-Balance；C 类库存成本金额）
    /// </summary>
    public decimal CBalance { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
