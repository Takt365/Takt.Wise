// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktPurchaseSalesInventoryDtos.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseSalesInventory 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktPurchaseSalesInventory 生成，请按需审阅）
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
// PurchaseSalesInventory 响应 DTO
// ========================================

/// <summary>
/// 进销存表（存货数量金额账；IAS 2 Inventories / CAS《企业会计准则第1号——存货》成本流转） 主勾稽：期末量/额 = 期初 + 本期入库 − 本期出库； 入库可拆采购入库/工单入库；出库可拆销货/领料/调拨出/调整出等； 净量/净额为对应方向轧差；差异列用于采购/生产/销货/其他成本差异分析。 唯一键：租户 + 公司 + 工厂 + 期间 + 物料 + 评估类 + 库存地点
/// 对应前端 TaktPurchaseSalesInventoryDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktPurchaseSalesInventoryDto : TaktCompanyDtoBase
{
    /// <summary>
    /// PurchaseSalesInventoryID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseSalesInventoryId { get; set; }

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
    /// </summary>
    public string? WarehouseDescription { get; set; } = string.Empty;

    /// <summary>
    /// 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
    /// </summary>
    public string? BinLocation { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
    /// </summary>
    public string? ProfitCenter { get; set; } = string.Empty;

    /// <summary>
    /// 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 评估类描述（冗余：按 Valuation 取字典标签联动）
    /// </summary>
    public string? ValuationDescription { get; set; } = string.Empty;

    /// <summary>
    /// 期初库存量
    /// </summary>
    public decimal OpeningQty { get; set; }

    /// <summary>
    /// 期初库存额（IAS 2 / CAS 成本口径）
    /// </summary>
    public decimal OpeningAmount { get; set; }

    /// <summary>
    /// 本期入库量（各类入库合计）
    /// </summary>
    public decimal InboundQty { get; set; }

    /// <summary>
    /// 本期入库额
    /// </summary>
    public decimal InboundAmount { get; set; }

    /// <summary>
    /// 本期出库量（各类出库合计）
    /// </summary>
    public decimal OutboundQty { get; set; }

    /// <summary>
    /// 本期出库额（结转成本合计）
    /// </summary>
    public decimal OutboundAmount { get; set; }

    /// <summary>
    /// 本期销货量
    /// </summary>
    public decimal SalesQty { get; set; }

    /// <summary>
    /// 本期销货额（销货出库结转成本）
    /// </summary>
    public decimal SalesAmount { get; set; }

    /// <summary>
    /// 本期销退量
    /// </summary>
    public decimal SalesReturnQty { get; set; }

    /// <summary>
    /// 本期销退额
    /// </summary>
    public decimal SalesReturnAmount { get; set; }

    /// <summary>
    /// 本期领料量
    /// </summary>
    public decimal IssueQty { get; set; }

    /// <summary>
    /// 本期领料额
    /// </summary>
    public decimal IssueAmount { get; set; }

    /// <summary>
    /// 本期退料量
    /// </summary>
    public decimal IssueReturnQty { get; set; }

    /// <summary>
    /// 本期退料额
    /// </summary>
    public decimal IssueReturnAmount { get; set; }

    /// <summary>
    /// 本期调拨（入）量
    /// </summary>
    public decimal TransferInQty { get; set; }

    /// <summary>
    /// 本期调拨（入）额
    /// </summary>
    public decimal TransferInAmount { get; set; }

    /// <summary>
    /// 本期调拨（出）量
    /// </summary>
    public decimal TransferOutQty { get; set; }

    /// <summary>
    /// 本期调拨（出）额
    /// </summary>
    public decimal TransferOutAmount { get; set; }

    /// <summary>
    /// 本期调整（入）量
    /// </summary>
    public decimal AdjustInQty { get; set; }

    /// <summary>
    /// 本期调整（入）额
    /// </summary>
    public decimal AdjustInAmount { get; set; }

    /// <summary>
    /// 本期调整（出）量
    /// </summary>
    public decimal AdjustOutQty { get; set; }

    /// <summary>
    /// 本期调整（出）额
    /// </summary>
    public decimal AdjustOutAmount { get; set; }

    /// <summary>
    /// 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
    /// </summary>
    public decimal ClosingQty { get; set; }

    /// <summary>
    /// 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
    /// </summary>
    public decimal ClosingAmount { get; set; }

    /// <summary>
    /// 本期入库净量（入库相关轧差）
    /// </summary>
    public decimal NetInboundQty { get; set; }

    /// <summary>
    /// 本期入库净额
    /// </summary>
    public decimal NetInboundAmount { get; set; }

    /// <summary>
    /// 本期销货净量（= 本期销货量 − 本期销退量）
    /// </summary>
    public decimal NetSalesQty { get; set; }

    /// <summary>
    /// 本期销货净额（= 本期销货额 − 本期销退额）
    /// </summary>
    public decimal NetSalesAmount { get; set; }

    /// <summary>
    /// 本期领料净量（= 本期领料量 − 本期退料量）
    /// </summary>
    public decimal NetIssueQty { get; set; }

    /// <summary>
    /// 本期领料净额（= 本期领料额 − 本期退料额）
    /// </summary>
    public decimal NetIssueAmount { get; set; }

    /// <summary>
    /// 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
    /// </summary>
    public decimal NetTransferQty { get; set; }

    /// <summary>
    /// 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
    /// </summary>
    public decimal NetTransferAmount { get; set; }

    /// <summary>
    /// 本期调整净量（= 本期调整入量 − 本期调整出量）
    /// </summary>
    public decimal NetAdjustQty { get; set; }

    /// <summary>
    /// 本期调整净额（= 本期调整入额 − 本期调整出额）
    /// </summary>
    public decimal NetAdjustAmount { get; set; }

    /// <summary>
    /// 本期库存净量（= 期末库存量 − 期初库存量）
    /// </summary>
    public decimal NetInventoryQty { get; set; }

    /// <summary>
    /// 本期库存净额（= 期末库存额 − 期初库存额）
    /// </summary>
    public decimal NetInventoryAmount { get; set; }

    /// <summary>
    /// 本期采购净量
    /// </summary>
    public decimal NetPurchaseQty { get; set; }

    /// <summary>
    /// 本期采购净额
    /// </summary>
    public decimal NetPurchaseAmount { get; set; }

    /// <summary>
    /// 本期采购入库量
    /// </summary>
    public decimal PurchaseInboundQty { get; set; }

    /// <summary>
    /// 本期采购入库额
    /// </summary>
    public decimal PurchaseInboundAmount { get; set; }

    /// <summary>
    /// 本期工单入库量
    /// </summary>
    public decimal ProductionInboundQty { get; set; }

    /// <summary>
    /// 本期工单入库额
    /// </summary>
    public decimal ProductionInboundAmount { get; set; }

    /// <summary>
    /// 本期库存领料量
    /// </summary>
    public decimal StockIssueQty { get; set; }

    /// <summary>
    /// 本期库存领料额
    /// </summary>
    public decimal StockIssueAmount { get; set; }

    /// <summary>
    /// 本期工单领料量
    /// </summary>
    public decimal ProductionIssueQty { get; set; }

    /// <summary>
    /// 本期工单领料额
    /// </summary>
    public decimal ProductionIssueAmount { get; set; }

    /// <summary>
    /// 采购差异（采购价格/数量成本差异）
    /// </summary>
    public decimal PurchaseVariance { get; set; }

    /// <summary>
    /// 生产差异（工单入库/领用成本差异）
    /// </summary>
    public decimal ProductionVariance { get; set; }

    /// <summary>
    /// 销货差异（销货出库成本差异）
    /// </summary>
    public decimal SalesVariance { get; set; }

    /// <summary>
    /// 其他差异
    /// </summary>
    public decimal OtherVariance { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 排序号（回填；越小越靠前）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    public int PsiStatus { get; set; } = 0;

}

// ========================================
// PurchaseSalesInventory 查询 DTO
// ========================================

/// <summary>
/// PurchaseSalesInventory 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktPurchaseSalesInventoryQueryDto : TaktPagedQuery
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
    /// </summary>
    public string? WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
    /// </summary>
    public string? WarehouseDescription { get; set; } = string.Empty;

    /// <summary>
    /// 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
    /// </summary>
    public string? BinLocation { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
    /// </summary>
    public string? ProfitCenter { get; set; } = string.Empty;

    /// <summary>
    /// 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 评估类描述（冗余：按 Valuation 取字典标签联动）
    /// </summary>
    public string? ValuationDescription { get; set; } = string.Empty;

    /// <summary>
    /// 期初库存量
    /// </summary>
    public decimal? OpeningQty { get; set; }

    /// <summary>
    /// 期初库存额（IAS 2 / CAS 成本口径）
    /// </summary>
    public decimal? OpeningAmount { get; set; }

    /// <summary>
    /// 本期入库量（各类入库合计）
    /// </summary>
    public decimal? InboundQty { get; set; }

    /// <summary>
    /// 本期入库额
    /// </summary>
    public decimal? InboundAmount { get; set; }

    /// <summary>
    /// 本期出库量（各类出库合计）
    /// </summary>
    public decimal? OutboundQty { get; set; }

    /// <summary>
    /// 本期出库额（结转成本合计）
    /// </summary>
    public decimal? OutboundAmount { get; set; }

    /// <summary>
    /// 本期销货量
    /// </summary>
    public decimal? SalesQty { get; set; }

    /// <summary>
    /// 本期销货额（销货出库结转成本）
    /// </summary>
    public decimal? SalesAmount { get; set; }

    /// <summary>
    /// 本期销退量
    /// </summary>
    public decimal? SalesReturnQty { get; set; }

    /// <summary>
    /// 本期销退额
    /// </summary>
    public decimal? SalesReturnAmount { get; set; }

    /// <summary>
    /// 本期领料量
    /// </summary>
    public decimal? IssueQty { get; set; }

    /// <summary>
    /// 本期领料额
    /// </summary>
    public decimal? IssueAmount { get; set; }

    /// <summary>
    /// 本期退料量
    /// </summary>
    public decimal? IssueReturnQty { get; set; }

    /// <summary>
    /// 本期退料额
    /// </summary>
    public decimal? IssueReturnAmount { get; set; }

    /// <summary>
    /// 本期调拨（入）量
    /// </summary>
    public decimal? TransferInQty { get; set; }

    /// <summary>
    /// 本期调拨（入）额
    /// </summary>
    public decimal? TransferInAmount { get; set; }

    /// <summary>
    /// 本期调拨（出）量
    /// </summary>
    public decimal? TransferOutQty { get; set; }

    /// <summary>
    /// 本期调拨（出）额
    /// </summary>
    public decimal? TransferOutAmount { get; set; }

    /// <summary>
    /// 本期调整（入）量
    /// </summary>
    public decimal? AdjustInQty { get; set; }

    /// <summary>
    /// 本期调整（入）额
    /// </summary>
    public decimal? AdjustInAmount { get; set; }

    /// <summary>
    /// 本期调整（出）量
    /// </summary>
    public decimal? AdjustOutQty { get; set; }

    /// <summary>
    /// 本期调整（出）额
    /// </summary>
    public decimal? AdjustOutAmount { get; set; }

    /// <summary>
    /// 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
    /// </summary>
    public decimal? ClosingQty { get; set; }

    /// <summary>
    /// 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
    /// </summary>
    public decimal? ClosingAmount { get; set; }

    /// <summary>
    /// 本期入库净量（入库相关轧差）
    /// </summary>
    public decimal? NetInboundQty { get; set; }

    /// <summary>
    /// 本期入库净额
    /// </summary>
    public decimal? NetInboundAmount { get; set; }

    /// <summary>
    /// 本期销货净量（= 本期销货量 − 本期销退量）
    /// </summary>
    public decimal? NetSalesQty { get; set; }

    /// <summary>
    /// 本期销货净额（= 本期销货额 − 本期销退额）
    /// </summary>
    public decimal? NetSalesAmount { get; set; }

    /// <summary>
    /// 本期领料净量（= 本期领料量 − 本期退料量）
    /// </summary>
    public decimal? NetIssueQty { get; set; }

    /// <summary>
    /// 本期领料净额（= 本期领料额 − 本期退料额）
    /// </summary>
    public decimal? NetIssueAmount { get; set; }

    /// <summary>
    /// 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
    /// </summary>
    public decimal? NetTransferQty { get; set; }

    /// <summary>
    /// 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
    /// </summary>
    public decimal? NetTransferAmount { get; set; }

    /// <summary>
    /// 本期调整净量（= 本期调整入量 − 本期调整出量）
    /// </summary>
    public decimal? NetAdjustQty { get; set; }

    /// <summary>
    /// 本期调整净额（= 本期调整入额 − 本期调整出额）
    /// </summary>
    public decimal? NetAdjustAmount { get; set; }

    /// <summary>
    /// 本期库存净量（= 期末库存量 − 期初库存量）
    /// </summary>
    public decimal? NetInventoryQty { get; set; }

    /// <summary>
    /// 本期库存净额（= 期末库存额 − 期初库存额）
    /// </summary>
    public decimal? NetInventoryAmount { get; set; }

    /// <summary>
    /// 本期采购净量
    /// </summary>
    public decimal? NetPurchaseQty { get; set; }

    /// <summary>
    /// 本期采购净额
    /// </summary>
    public decimal? NetPurchaseAmount { get; set; }

    /// <summary>
    /// 本期采购入库量
    /// </summary>
    public decimal? PurchaseInboundQty { get; set; }

    /// <summary>
    /// 本期采购入库额
    /// </summary>
    public decimal? PurchaseInboundAmount { get; set; }

    /// <summary>
    /// 本期工单入库量
    /// </summary>
    public decimal? ProductionInboundQty { get; set; }

    /// <summary>
    /// 本期工单入库额
    /// </summary>
    public decimal? ProductionInboundAmount { get; set; }

    /// <summary>
    /// 本期库存领料量
    /// </summary>
    public decimal? StockIssueQty { get; set; }

    /// <summary>
    /// 本期库存领料额
    /// </summary>
    public decimal? StockIssueAmount { get; set; }

    /// <summary>
    /// 本期工单领料量
    /// </summary>
    public decimal? ProductionIssueQty { get; set; }

    /// <summary>
    /// 本期工单领料额
    /// </summary>
    public decimal? ProductionIssueAmount { get; set; }

    /// <summary>
    /// 采购差异（采购价格/数量成本差异）
    /// </summary>
    public decimal? PurchaseVariance { get; set; }

    /// <summary>
    /// 生产差异（工单入库/领用成本差异）
    /// </summary>
    public decimal? ProductionVariance { get; set; }

    /// <summary>
    /// 销货差异（销货出库成本差异）
    /// </summary>
    public decimal? SalesVariance { get; set; }

    /// <summary>
    /// 其他差异
    /// </summary>
    public decimal? OtherVariance { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 排序号（回填；越小越靠前）
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    public int? PsiStatus { get; set; }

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
// 创建PurchaseSalesInventory DTO
// ========================================

/// <summary>
/// 创建PurchaseSalesInventory DTO
/// </summary>
public class TaktPurchaseSalesInventoryCreateDto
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM；Length=7）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [Required(ErrorMessage = "物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    [Required(ErrorMessage = "物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
    /// </summary>
    [Required(ErrorMessage = "库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）不能为空")]
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
    /// </summary>
    public string? WarehouseDescription { get; set; } = string.Empty;

    /// <summary>
    /// 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
    /// </summary>
    public string? BinLocation { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
    /// </summary>
    public string? ProfitCenter { get; set; } = string.Empty;

    /// <summary>
    /// 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [Required(ErrorMessage = "评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）不能为空")]
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 评估类描述（冗余：按 Valuation 取字典标签联动）
    /// </summary>
    public string? ValuationDescription { get; set; } = string.Empty;

    /// <summary>
    /// 期初库存量
    /// </summary>
    public decimal OpeningQty { get; set; }

    /// <summary>
    /// 期初库存额（IAS 2 / CAS 成本口径）
    /// </summary>
    public decimal OpeningAmount { get; set; }

    /// <summary>
    /// 本期入库量（各类入库合计）
    /// </summary>
    public decimal InboundQty { get; set; }

    /// <summary>
    /// 本期入库额
    /// </summary>
    public decimal InboundAmount { get; set; }

    /// <summary>
    /// 本期出库量（各类出库合计）
    /// </summary>
    public decimal OutboundQty { get; set; }

    /// <summary>
    /// 本期出库额（结转成本合计）
    /// </summary>
    public decimal OutboundAmount { get; set; }

    /// <summary>
    /// 本期销货量
    /// </summary>
    public decimal SalesQty { get; set; }

    /// <summary>
    /// 本期销货额（销货出库结转成本）
    /// </summary>
    public decimal SalesAmount { get; set; }

    /// <summary>
    /// 本期销退量
    /// </summary>
    public decimal SalesReturnQty { get; set; }

    /// <summary>
    /// 本期销退额
    /// </summary>
    public decimal SalesReturnAmount { get; set; }

    /// <summary>
    /// 本期领料量
    /// </summary>
    public decimal IssueQty { get; set; }

    /// <summary>
    /// 本期领料额
    /// </summary>
    public decimal IssueAmount { get; set; }

    /// <summary>
    /// 本期退料量
    /// </summary>
    public decimal IssueReturnQty { get; set; }

    /// <summary>
    /// 本期退料额
    /// </summary>
    public decimal IssueReturnAmount { get; set; }

    /// <summary>
    /// 本期调拨（入）量
    /// </summary>
    public decimal TransferInQty { get; set; }

    /// <summary>
    /// 本期调拨（入）额
    /// </summary>
    public decimal TransferInAmount { get; set; }

    /// <summary>
    /// 本期调拨（出）量
    /// </summary>
    public decimal TransferOutQty { get; set; }

    /// <summary>
    /// 本期调拨（出）额
    /// </summary>
    public decimal TransferOutAmount { get; set; }

    /// <summary>
    /// 本期调整（入）量
    /// </summary>
    public decimal AdjustInQty { get; set; }

    /// <summary>
    /// 本期调整（入）额
    /// </summary>
    public decimal AdjustInAmount { get; set; }

    /// <summary>
    /// 本期调整（出）量
    /// </summary>
    public decimal AdjustOutQty { get; set; }

    /// <summary>
    /// 本期调整（出）额
    /// </summary>
    public decimal AdjustOutAmount { get; set; }

    /// <summary>
    /// 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
    /// </summary>
    public decimal ClosingQty { get; set; }

    /// <summary>
    /// 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
    /// </summary>
    public decimal ClosingAmount { get; set; }

    /// <summary>
    /// 本期入库净量（入库相关轧差）
    /// </summary>
    public decimal NetInboundQty { get; set; }

    /// <summary>
    /// 本期入库净额
    /// </summary>
    public decimal NetInboundAmount { get; set; }

    /// <summary>
    /// 本期销货净量（= 本期销货量 − 本期销退量）
    /// </summary>
    public decimal NetSalesQty { get; set; }

    /// <summary>
    /// 本期销货净额（= 本期销货额 − 本期销退额）
    /// </summary>
    public decimal NetSalesAmount { get; set; }

    /// <summary>
    /// 本期领料净量（= 本期领料量 − 本期退料量）
    /// </summary>
    public decimal NetIssueQty { get; set; }

    /// <summary>
    /// 本期领料净额（= 本期领料额 − 本期退料额）
    /// </summary>
    public decimal NetIssueAmount { get; set; }

    /// <summary>
    /// 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
    /// </summary>
    public decimal NetTransferQty { get; set; }

    /// <summary>
    /// 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
    /// </summary>
    public decimal NetTransferAmount { get; set; }

    /// <summary>
    /// 本期调整净量（= 本期调整入量 − 本期调整出量）
    /// </summary>
    public decimal NetAdjustQty { get; set; }

    /// <summary>
    /// 本期调整净额（= 本期调整入额 − 本期调整出额）
    /// </summary>
    public decimal NetAdjustAmount { get; set; }

    /// <summary>
    /// 本期库存净量（= 期末库存量 − 期初库存量）
    /// </summary>
    public decimal NetInventoryQty { get; set; }

    /// <summary>
    /// 本期库存净额（= 期末库存额 − 期初库存额）
    /// </summary>
    public decimal NetInventoryAmount { get; set; }

    /// <summary>
    /// 本期采购净量
    /// </summary>
    public decimal NetPurchaseQty { get; set; }

    /// <summary>
    /// 本期采购净额
    /// </summary>
    public decimal NetPurchaseAmount { get; set; }

    /// <summary>
    /// 本期采购入库量
    /// </summary>
    public decimal PurchaseInboundQty { get; set; }

    /// <summary>
    /// 本期采购入库额
    /// </summary>
    public decimal PurchaseInboundAmount { get; set; }

    /// <summary>
    /// 本期工单入库量
    /// </summary>
    public decimal ProductionInboundQty { get; set; }

    /// <summary>
    /// 本期工单入库额
    /// </summary>
    public decimal ProductionInboundAmount { get; set; }

    /// <summary>
    /// 本期库存领料量
    /// </summary>
    public decimal StockIssueQty { get; set; }

    /// <summary>
    /// 本期库存领料额
    /// </summary>
    public decimal StockIssueAmount { get; set; }

    /// <summary>
    /// 本期工单领料量
    /// </summary>
    public decimal ProductionIssueQty { get; set; }

    /// <summary>
    /// 本期工单领料额
    /// </summary>
    public decimal ProductionIssueAmount { get; set; }

    /// <summary>
    /// 采购差异（采购价格/数量成本差异）
    /// </summary>
    public decimal PurchaseVariance { get; set; }

    /// <summary>
    /// 生产差异（工单入库/领用成本差异）
    /// </summary>
    public decimal ProductionVariance { get; set; }

    /// <summary>
    /// 销货差异（销货出库成本差异）
    /// </summary>
    public decimal SalesVariance { get; set; }

    /// <summary>
    /// 其他差异
    /// </summary>
    public decimal OtherVariance { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    [Required(ErrorMessage = "币种（字典 accounting_financial_currency_code；ISO 4217）不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    public int PsiStatus { get; set; } = 0;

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
// 更新PurchaseSalesInventory DTO
// ========================================

/// <summary>
/// 更新PurchaseSalesInventory DTO
/// 继承 TaktPurchaseSalesInventoryCreateDto，添加 PurchaseSalesInventoryId 字段
/// </summary>
public class TaktPurchaseSalesInventoryUpdateDto : TaktPurchaseSalesInventoryCreateDto
{
    /// <summary>
    /// PurchaseSalesInventoryID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseSalesInventoryId { get; set; }

}

// ========================================
// PurchaseSalesInventory 状态 DTO
// ========================================

/// <summary>
/// PurchaseSalesInventory 状态更新 DTO
/// </summary>
public class TaktPurchaseSalesInventoryStatusDto
{
    /// <summary>
    /// PurchaseSalesInventoryID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseSalesInventoryId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；1=启用，0=停用）不能为空")]
    public int PsiStatus { get; set; } = 0;
}

// ========================================
// PurchaseSalesInventory 排序 DTO
// ========================================

/// <summary>
/// PurchaseSalesInventory 排序更新 DTO
/// </summary>
public class TaktPurchaseSalesInventorySortDto
{
    /// <summary>
    /// PurchaseSalesInventoryID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseSalesInventoryId { get; set; }

    /// <summary>
    /// 排序号（回填；越小越靠前）
    /// </summary>
    [Required(ErrorMessage = "排序号（回填；越小越靠前）不能为空")]
    public int SortOrder { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// PurchaseSalesInventory 导入模板行 DTO
/// </summary>
public class TaktPurchaseSalesInventoryTemplateDto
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
    /// </summary>
    public string? WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
    /// </summary>
    public string? WarehouseDescription { get; set; } = string.Empty;

    /// <summary>
    /// 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
    /// </summary>
    public string? BinLocation { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
    /// </summary>
    public string? ProfitCenter { get; set; } = string.Empty;

    /// <summary>
    /// 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 评估类描述（冗余：按 Valuation 取字典标签联动）
    /// </summary>
    public string? ValuationDescription { get; set; } = string.Empty;

    /// <summary>
    /// 期初库存量
    /// </summary>
    public decimal? OpeningQty { get; set; }

    /// <summary>
    /// 期初库存额（IAS 2 / CAS 成本口径）
    /// </summary>
    public decimal? OpeningAmount { get; set; }

    /// <summary>
    /// 本期入库量（各类入库合计）
    /// </summary>
    public decimal? InboundQty { get; set; }

    /// <summary>
    /// 本期入库额
    /// </summary>
    public decimal? InboundAmount { get; set; }

    /// <summary>
    /// 本期出库量（各类出库合计）
    /// </summary>
    public decimal? OutboundQty { get; set; }

    /// <summary>
    /// 本期出库额（结转成本合计）
    /// </summary>
    public decimal? OutboundAmount { get; set; }

    /// <summary>
    /// 本期销货量
    /// </summary>
    public decimal? SalesQty { get; set; }

    /// <summary>
    /// 本期销货额（销货出库结转成本）
    /// </summary>
    public decimal? SalesAmount { get; set; }

    /// <summary>
    /// 本期销退量
    /// </summary>
    public decimal? SalesReturnQty { get; set; }

    /// <summary>
    /// 本期销退额
    /// </summary>
    public decimal? SalesReturnAmount { get; set; }

    /// <summary>
    /// 本期领料量
    /// </summary>
    public decimal? IssueQty { get; set; }

    /// <summary>
    /// 本期领料额
    /// </summary>
    public decimal? IssueAmount { get; set; }

    /// <summary>
    /// 本期退料量
    /// </summary>
    public decimal? IssueReturnQty { get; set; }

    /// <summary>
    /// 本期退料额
    /// </summary>
    public decimal? IssueReturnAmount { get; set; }

    /// <summary>
    /// 本期调拨（入）量
    /// </summary>
    public decimal? TransferInQty { get; set; }

    /// <summary>
    /// 本期调拨（入）额
    /// </summary>
    public decimal? TransferInAmount { get; set; }

    /// <summary>
    /// 本期调拨（出）量
    /// </summary>
    public decimal? TransferOutQty { get; set; }

    /// <summary>
    /// 本期调拨（出）额
    /// </summary>
    public decimal? TransferOutAmount { get; set; }

    /// <summary>
    /// 本期调整（入）量
    /// </summary>
    public decimal? AdjustInQty { get; set; }

    /// <summary>
    /// 本期调整（入）额
    /// </summary>
    public decimal? AdjustInAmount { get; set; }

    /// <summary>
    /// 本期调整（出）量
    /// </summary>
    public decimal? AdjustOutQty { get; set; }

    /// <summary>
    /// 本期调整（出）额
    /// </summary>
    public decimal? AdjustOutAmount { get; set; }

    /// <summary>
    /// 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
    /// </summary>
    public decimal? ClosingQty { get; set; }

    /// <summary>
    /// 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
    /// </summary>
    public decimal? ClosingAmount { get; set; }

    /// <summary>
    /// 本期入库净量（入库相关轧差）
    /// </summary>
    public decimal? NetInboundQty { get; set; }

    /// <summary>
    /// 本期入库净额
    /// </summary>
    public decimal? NetInboundAmount { get; set; }

    /// <summary>
    /// 本期销货净量（= 本期销货量 − 本期销退量）
    /// </summary>
    public decimal? NetSalesQty { get; set; }

    /// <summary>
    /// 本期销货净额（= 本期销货额 − 本期销退额）
    /// </summary>
    public decimal? NetSalesAmount { get; set; }

    /// <summary>
    /// 本期领料净量（= 本期领料量 − 本期退料量）
    /// </summary>
    public decimal? NetIssueQty { get; set; }

    /// <summary>
    /// 本期领料净额（= 本期领料额 − 本期退料额）
    /// </summary>
    public decimal? NetIssueAmount { get; set; }

    /// <summary>
    /// 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
    /// </summary>
    public decimal? NetTransferQty { get; set; }

    /// <summary>
    /// 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
    /// </summary>
    public decimal? NetTransferAmount { get; set; }

    /// <summary>
    /// 本期调整净量（= 本期调整入量 − 本期调整出量）
    /// </summary>
    public decimal? NetAdjustQty { get; set; }

    /// <summary>
    /// 本期调整净额（= 本期调整入额 − 本期调整出额）
    /// </summary>
    public decimal? NetAdjustAmount { get; set; }

    /// <summary>
    /// 本期库存净量（= 期末库存量 − 期初库存量）
    /// </summary>
    public decimal? NetInventoryQty { get; set; }

    /// <summary>
    /// 本期库存净额（= 期末库存额 − 期初库存额）
    /// </summary>
    public decimal? NetInventoryAmount { get; set; }

    /// <summary>
    /// 本期采购净量
    /// </summary>
    public decimal? NetPurchaseQty { get; set; }

    /// <summary>
    /// 本期采购净额
    /// </summary>
    public decimal? NetPurchaseAmount { get; set; }

    /// <summary>
    /// 本期采购入库量
    /// </summary>
    public decimal? PurchaseInboundQty { get; set; }

    /// <summary>
    /// 本期采购入库额
    /// </summary>
    public decimal? PurchaseInboundAmount { get; set; }

    /// <summary>
    /// 本期工单入库量
    /// </summary>
    public decimal? ProductionInboundQty { get; set; }

    /// <summary>
    /// 本期工单入库额
    /// </summary>
    public decimal? ProductionInboundAmount { get; set; }

    /// <summary>
    /// 本期库存领料量
    /// </summary>
    public decimal? StockIssueQty { get; set; }

    /// <summary>
    /// 本期库存领料额
    /// </summary>
    public decimal? StockIssueAmount { get; set; }

    /// <summary>
    /// 本期工单领料量
    /// </summary>
    public decimal? ProductionIssueQty { get; set; }

    /// <summary>
    /// 本期工单领料额
    /// </summary>
    public decimal? ProductionIssueAmount { get; set; }

    /// <summary>
    /// 采购差异（采购价格/数量成本差异）
    /// </summary>
    public decimal? PurchaseVariance { get; set; }

    /// <summary>
    /// 生产差异（工单入库/领用成本差异）
    /// </summary>
    public decimal? ProductionVariance { get; set; }

    /// <summary>
    /// 销货差异（销货出库成本差异）
    /// </summary>
    public decimal? SalesVariance { get; set; }

    /// <summary>
    /// 其他差异
    /// </summary>
    public decimal? OtherVariance { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    public int? PsiStatus { get; set; }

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
/// PurchaseSalesInventory 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktPurchaseSalesInventoryImportDto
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
    /// </summary>
    public string? WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
    /// </summary>
    public string? WarehouseDescription { get; set; } = string.Empty;

    /// <summary>
    /// 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
    /// </summary>
    public string? BinLocation { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
    /// </summary>
    public string? ProfitCenter { get; set; } = string.Empty;

    /// <summary>
    /// 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 评估类描述（冗余：按 Valuation 取字典标签联动）
    /// </summary>
    public string? ValuationDescription { get; set; } = string.Empty;

    /// <summary>
    /// 期初库存量
    /// </summary>
    public decimal? OpeningQty { get; set; }

    /// <summary>
    /// 期初库存额（IAS 2 / CAS 成本口径）
    /// </summary>
    public decimal? OpeningAmount { get; set; }

    /// <summary>
    /// 本期入库量（各类入库合计）
    /// </summary>
    public decimal? InboundQty { get; set; }

    /// <summary>
    /// 本期入库额
    /// </summary>
    public decimal? InboundAmount { get; set; }

    /// <summary>
    /// 本期出库量（各类出库合计）
    /// </summary>
    public decimal? OutboundQty { get; set; }

    /// <summary>
    /// 本期出库额（结转成本合计）
    /// </summary>
    public decimal? OutboundAmount { get; set; }

    /// <summary>
    /// 本期销货量
    /// </summary>
    public decimal? SalesQty { get; set; }

    /// <summary>
    /// 本期销货额（销货出库结转成本）
    /// </summary>
    public decimal? SalesAmount { get; set; }

    /// <summary>
    /// 本期销退量
    /// </summary>
    public decimal? SalesReturnQty { get; set; }

    /// <summary>
    /// 本期销退额
    /// </summary>
    public decimal? SalesReturnAmount { get; set; }

    /// <summary>
    /// 本期领料量
    /// </summary>
    public decimal? IssueQty { get; set; }

    /// <summary>
    /// 本期领料额
    /// </summary>
    public decimal? IssueAmount { get; set; }

    /// <summary>
    /// 本期退料量
    /// </summary>
    public decimal? IssueReturnQty { get; set; }

    /// <summary>
    /// 本期退料额
    /// </summary>
    public decimal? IssueReturnAmount { get; set; }

    /// <summary>
    /// 本期调拨（入）量
    /// </summary>
    public decimal? TransferInQty { get; set; }

    /// <summary>
    /// 本期调拨（入）额
    /// </summary>
    public decimal? TransferInAmount { get; set; }

    /// <summary>
    /// 本期调拨（出）量
    /// </summary>
    public decimal? TransferOutQty { get; set; }

    /// <summary>
    /// 本期调拨（出）额
    /// </summary>
    public decimal? TransferOutAmount { get; set; }

    /// <summary>
    /// 本期调整（入）量
    /// </summary>
    public decimal? AdjustInQty { get; set; }

    /// <summary>
    /// 本期调整（入）额
    /// </summary>
    public decimal? AdjustInAmount { get; set; }

    /// <summary>
    /// 本期调整（出）量
    /// </summary>
    public decimal? AdjustOutQty { get; set; }

    /// <summary>
    /// 本期调整（出）额
    /// </summary>
    public decimal? AdjustOutAmount { get; set; }

    /// <summary>
    /// 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
    /// </summary>
    public decimal? ClosingQty { get; set; }

    /// <summary>
    /// 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
    /// </summary>
    public decimal? ClosingAmount { get; set; }

    /// <summary>
    /// 本期入库净量（入库相关轧差）
    /// </summary>
    public decimal? NetInboundQty { get; set; }

    /// <summary>
    /// 本期入库净额
    /// </summary>
    public decimal? NetInboundAmount { get; set; }

    /// <summary>
    /// 本期销货净量（= 本期销货量 − 本期销退量）
    /// </summary>
    public decimal? NetSalesQty { get; set; }

    /// <summary>
    /// 本期销货净额（= 本期销货额 − 本期销退额）
    /// </summary>
    public decimal? NetSalesAmount { get; set; }

    /// <summary>
    /// 本期领料净量（= 本期领料量 − 本期退料量）
    /// </summary>
    public decimal? NetIssueQty { get; set; }

    /// <summary>
    /// 本期领料净额（= 本期领料额 − 本期退料额）
    /// </summary>
    public decimal? NetIssueAmount { get; set; }

    /// <summary>
    /// 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
    /// </summary>
    public decimal? NetTransferQty { get; set; }

    /// <summary>
    /// 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
    /// </summary>
    public decimal? NetTransferAmount { get; set; }

    /// <summary>
    /// 本期调整净量（= 本期调整入量 − 本期调整出量）
    /// </summary>
    public decimal? NetAdjustQty { get; set; }

    /// <summary>
    /// 本期调整净额（= 本期调整入额 − 本期调整出额）
    /// </summary>
    public decimal? NetAdjustAmount { get; set; }

    /// <summary>
    /// 本期库存净量（= 期末库存量 − 期初库存量）
    /// </summary>
    public decimal? NetInventoryQty { get; set; }

    /// <summary>
    /// 本期库存净额（= 期末库存额 − 期初库存额）
    /// </summary>
    public decimal? NetInventoryAmount { get; set; }

    /// <summary>
    /// 本期采购净量
    /// </summary>
    public decimal? NetPurchaseQty { get; set; }

    /// <summary>
    /// 本期采购净额
    /// </summary>
    public decimal? NetPurchaseAmount { get; set; }

    /// <summary>
    /// 本期采购入库量
    /// </summary>
    public decimal? PurchaseInboundQty { get; set; }

    /// <summary>
    /// 本期采购入库额
    /// </summary>
    public decimal? PurchaseInboundAmount { get; set; }

    /// <summary>
    /// 本期工单入库量
    /// </summary>
    public decimal? ProductionInboundQty { get; set; }

    /// <summary>
    /// 本期工单入库额
    /// </summary>
    public decimal? ProductionInboundAmount { get; set; }

    /// <summary>
    /// 本期库存领料量
    /// </summary>
    public decimal? StockIssueQty { get; set; }

    /// <summary>
    /// 本期库存领料额
    /// </summary>
    public decimal? StockIssueAmount { get; set; }

    /// <summary>
    /// 本期工单领料量
    /// </summary>
    public decimal? ProductionIssueQty { get; set; }

    /// <summary>
    /// 本期工单领料额
    /// </summary>
    public decimal? ProductionIssueAmount { get; set; }

    /// <summary>
    /// 采购差异（采购价格/数量成本差异）
    /// </summary>
    public decimal? PurchaseVariance { get; set; }

    /// <summary>
    /// 生产差异（工单入库/领用成本差异）
    /// </summary>
    public decimal? ProductionVariance { get; set; }

    /// <summary>
    /// 销货差异（销货出库成本差异）
    /// </summary>
    public decimal? SalesVariance { get; set; }

    /// <summary>
    /// 其他差异
    /// </summary>
    public decimal? OtherVariance { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    public int? PsiStatus { get; set; }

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
/// PurchaseSalesInventory 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktPurchaseSalesInventoryExportDto
{
    /// <summary>
    /// PurchaseSalesInventoryID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseSalesInventoryId { get; set; }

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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（品号；选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（品名；冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计量单位
    /// </summary>
    public string? UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点（选项 TaktWarehouseHeaders/options；DictValue=WarehouseCode）
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 库存地点描述（冗余：按 WarehouseCode 取 TaktWarehouseHeader.WarehouseName 联动）
    /// </summary>
    public string? WarehouseDescription { get; set; } = string.Empty;

    /// <summary>
    /// 库位（Bin Location；选项 TaktWarehouseBinLocations/options；DictValue=LocationCode；Length=40）
    /// </summary>
    public string? BinLocation { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（对应对方物料 BU；选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；与 TaktMaterialPlant.ProfitCenter 同长）
    /// </summary>
    public string? ProfitCenter { get; set; } = string.Empty;

    /// <summary>
    /// 评估类（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string Valuation { get; set; } = string.Empty;

    /// <summary>
    /// 评估类描述（冗余：按 Valuation 取字典标签联动）
    /// </summary>
    public string? ValuationDescription { get; set; } = string.Empty;

    /// <summary>
    /// 期初库存量
    /// </summary>
    public decimal OpeningQty { get; set; }

    /// <summary>
    /// 期初库存额（IAS 2 / CAS 成本口径）
    /// </summary>
    public decimal OpeningAmount { get; set; }

    /// <summary>
    /// 本期入库量（各类入库合计）
    /// </summary>
    public decimal InboundQty { get; set; }

    /// <summary>
    /// 本期入库额
    /// </summary>
    public decimal InboundAmount { get; set; }

    /// <summary>
    /// 本期出库量（各类出库合计）
    /// </summary>
    public decimal OutboundQty { get; set; }

    /// <summary>
    /// 本期出库额（结转成本合计）
    /// </summary>
    public decimal OutboundAmount { get; set; }

    /// <summary>
    /// 本期销货量
    /// </summary>
    public decimal SalesQty { get; set; }

    /// <summary>
    /// 本期销货额（销货出库结转成本）
    /// </summary>
    public decimal SalesAmount { get; set; }

    /// <summary>
    /// 本期销退量
    /// </summary>
    public decimal SalesReturnQty { get; set; }

    /// <summary>
    /// 本期销退额
    /// </summary>
    public decimal SalesReturnAmount { get; set; }

    /// <summary>
    /// 本期领料量
    /// </summary>
    public decimal IssueQty { get; set; }

    /// <summary>
    /// 本期领料额
    /// </summary>
    public decimal IssueAmount { get; set; }

    /// <summary>
    /// 本期退料量
    /// </summary>
    public decimal IssueReturnQty { get; set; }

    /// <summary>
    /// 本期退料额
    /// </summary>
    public decimal IssueReturnAmount { get; set; }

    /// <summary>
    /// 本期调拨（入）量
    /// </summary>
    public decimal TransferInQty { get; set; }

    /// <summary>
    /// 本期调拨（入）额
    /// </summary>
    public decimal TransferInAmount { get; set; }

    /// <summary>
    /// 本期调拨（出）量
    /// </summary>
    public decimal TransferOutQty { get; set; }

    /// <summary>
    /// 本期调拨（出）额
    /// </summary>
    public decimal TransferOutAmount { get; set; }

    /// <summary>
    /// 本期调整（入）量
    /// </summary>
    public decimal AdjustInQty { get; set; }

    /// <summary>
    /// 本期调整（入）额
    /// </summary>
    public decimal AdjustInAmount { get; set; }

    /// <summary>
    /// 本期调整（出）量
    /// </summary>
    public decimal AdjustOutQty { get; set; }

    /// <summary>
    /// 本期调整（出）额
    /// </summary>
    public decimal AdjustOutAmount { get; set; }

    /// <summary>
    /// 期末库存量（= 期初库存量 + 本期入库量 − 本期出库量）
    /// </summary>
    public decimal ClosingQty { get; set; }

    /// <summary>
    /// 期末库存额（= 期初库存额 + 本期入库额 − 本期出库额）
    /// </summary>
    public decimal ClosingAmount { get; set; }

    /// <summary>
    /// 本期入库净量（入库相关轧差）
    /// </summary>
    public decimal NetInboundQty { get; set; }

    /// <summary>
    /// 本期入库净额
    /// </summary>
    public decimal NetInboundAmount { get; set; }

    /// <summary>
    /// 本期销货净量（= 本期销货量 − 本期销退量）
    /// </summary>
    public decimal NetSalesQty { get; set; }

    /// <summary>
    /// 本期销货净额（= 本期销货额 − 本期销退额）
    /// </summary>
    public decimal NetSalesAmount { get; set; }

    /// <summary>
    /// 本期领料净量（= 本期领料量 − 本期退料量）
    /// </summary>
    public decimal NetIssueQty { get; set; }

    /// <summary>
    /// 本期领料净额（= 本期领料额 − 本期退料额）
    /// </summary>
    public decimal NetIssueAmount { get; set; }

    /// <summary>
    /// 本期调拨净量（= 本期调拨入量 − 本期调拨出量）
    /// </summary>
    public decimal NetTransferQty { get; set; }

    /// <summary>
    /// 本期调拨净额（= 本期调拨入额 − 本期调拨出额）
    /// </summary>
    public decimal NetTransferAmount { get; set; }

    /// <summary>
    /// 本期调整净量（= 本期调整入量 − 本期调整出量）
    /// </summary>
    public decimal NetAdjustQty { get; set; }

    /// <summary>
    /// 本期调整净额（= 本期调整入额 − 本期调整出额）
    /// </summary>
    public decimal NetAdjustAmount { get; set; }

    /// <summary>
    /// 本期库存净量（= 期末库存量 − 期初库存量）
    /// </summary>
    public decimal NetInventoryQty { get; set; }

    /// <summary>
    /// 本期库存净额（= 期末库存额 − 期初库存额）
    /// </summary>
    public decimal NetInventoryAmount { get; set; }

    /// <summary>
    /// 本期采购净量
    /// </summary>
    public decimal NetPurchaseQty { get; set; }

    /// <summary>
    /// 本期采购净额
    /// </summary>
    public decimal NetPurchaseAmount { get; set; }

    /// <summary>
    /// 本期采购入库量
    /// </summary>
    public decimal PurchaseInboundQty { get; set; }

    /// <summary>
    /// 本期采购入库额
    /// </summary>
    public decimal PurchaseInboundAmount { get; set; }

    /// <summary>
    /// 本期工单入库量
    /// </summary>
    public decimal ProductionInboundQty { get; set; }

    /// <summary>
    /// 本期工单入库额
    /// </summary>
    public decimal ProductionInboundAmount { get; set; }

    /// <summary>
    /// 本期库存领料量
    /// </summary>
    public decimal StockIssueQty { get; set; }

    /// <summary>
    /// 本期库存领料额
    /// </summary>
    public decimal StockIssueAmount { get; set; }

    /// <summary>
    /// 本期工单领料量
    /// </summary>
    public decimal ProductionIssueQty { get; set; }

    /// <summary>
    /// 本期工单领料额
    /// </summary>
    public decimal ProductionIssueAmount { get; set; }

    /// <summary>
    /// 采购差异（采购价格/数量成本差异）
    /// </summary>
    public decimal PurchaseVariance { get; set; }

    /// <summary>
    /// 生产差异（工单入库/领用成本差异）
    /// </summary>
    public decimal ProductionVariance { get; set; }

    /// <summary>
    /// 销货差异（销货出库成本差异）
    /// </summary>
    public decimal SalesVariance { get; set; }

    /// <summary>
    /// 其他差异
    /// </summary>
    public decimal OtherVariance { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 排序号（回填；越小越靠前）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=停用）
    /// </summary>
    public int PsiStatus { get; set; } = 0;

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
