// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesQuotationToolingDtos.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价模具装备明细 DTO
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Sales;

/// <summary>
/// 销售报价模具装备明细 DTO
/// </summary>
public class TaktSalesQuotationToolingDto : TaktCompanyDtoBase
{
    /// <summary>模具装备明细 Id</summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationToolingId { get; set; }

    /// <summary>销售报价主表 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>销售报价成品行 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>销售报价编码</summary>
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>行号</summary>
    public int LineNumber { get; set; }

    /// <summary>所属成品行号（预览归属；模具装备按编码去重后挂在首个成品行）</summary>
    public int ProductLineNumber { get; set; }

    /// <summary>模具装备编码</summary>
    public string ToolingCode { get; set; } = string.Empty;

    /// <summary>模具装备描述</summary>
    public string? ToolingDescription { get; set; }

    /// <summary>模具装备数量</summary>
    public decimal ToolingQuantity { get; set; }

    /// <summary>模具装备单价</summary>
    public decimal ToolingUnitPrice { get; set; }

    /// <summary>模具装备金额</summary>
    public decimal ToolingAmount { get; set; }

    /// <summary>分摊产量</summary>
    public decimal AmortizationQuantity { get; set; }

    /// <summary>单件模具装备费</summary>
    public decimal UnitToolingCost { get; set; }

    /// <summary>核算日期（必填；默认当天）</summary>
    public DateTime CostingDate { get; set; }
}

/// <summary>
/// 保存成品行模具装备明细（整表替换）
/// </summary>
public class TaktSalesQuotationToolingSaveDto
{
    /// <summary>销售报价成品行 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>模具装备明细行</summary>
    public List<TaktSalesQuotationToolingItemDto> Items { get; set; } = new();
}

/// <summary>
/// 模具装备明细保存行
/// </summary>
public class TaktSalesQuotationToolingItemDto
{
    /// <summary>模具装备编码</summary>
    public string ToolingCode { get; set; } = string.Empty;

    /// <summary>模具装备描述</summary>
    public string? ToolingDescription { get; set; }

    /// <summary>行号（来自 BOM 成本行；手工新增时按步长 10 生成）</summary>
    public int LineNumber { get; set; }

    /// <summary>模具装备数量</summary>
    public decimal ToolingQuantity { get; set; }

    /// <summary>模具装备单价（手填，小于 0 按 0 保存）</summary>
    public decimal ToolingUnitPrice { get; set; }

    /// <summary>模具装备金额（手填，小于 0 按 0 保存）</summary>
    public decimal ToolingAmount { get; set; }

    /// <summary>分摊产量（小于 0 按 0 保存）</summary>
    public decimal AmortizationQuantity { get; set; }

    /// <summary>单件模具装备费（手填，小于 0 按 0 保存）</summary>
    public decimal UnitToolingCost { get; set; }

    /// <summary>核算日期（未传则落库时用成品行核算日）</summary>
    public DateTime? CostingDate { get; set; }
}

/// <summary>
/// 报价保存时随主表提交的模具装备行（按成品行号归属，数量固定为 1）
/// </summary>
public class TaktSalesQuotationToolingSubmitDto
{
    /// <summary>成品行号</summary>
    public int ProductLineNumber { get; set; }

    /// <summary>模具装备行号（来自 BOM 成本行）</summary>
    public int LineNumber { get; set; }

    /// <summary>模具装备编码</summary>
    public string ToolingCode { get; set; } = string.Empty;

    /// <summary>模具装备描述</summary>
    public string? ToolingDescription { get; set; }

    /// <summary>模具装备单价（手填，小于 0 按 0 保存）</summary>
    public decimal ToolingUnitPrice { get; set; }

    /// <summary>模具装备金额（手填，小于 0 按 0 保存）</summary>
    public decimal ToolingAmount { get; set; }

    /// <summary>分摊产量（小于 0 按 0 保存）</summary>
    public decimal AmortizationQuantity { get; set; }

    /// <summary>单件模具装备费（手填，小于 0 按 0 保存）</summary>
    public decimal UnitToolingCost { get; set; }

    /// <summary>核算日期（未传则落库时用成品行核算日）</summary>
    public DateTime? CostingDate { get; set; }
}
