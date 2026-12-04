// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesQuotationMoldDtos.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价模具明细 DTO
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Sales;

/// <summary>
/// 销售报价模具明细 DTO
/// </summary>
public class TaktSalesQuotationMoldDto : TaktCompanyDtoBase
{
    /// <summary>模具明细 Id</summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationMoldId { get; set; }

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

    /// <summary>所属成品行号（预览归属；模具按编码去重后挂在首个成品行）</summary>
    public int ProductLineNumber { get; set; }

    /// <summary>模具编码</summary>
    public string MoldCode { get; set; } = string.Empty;

    /// <summary>模具描述</summary>
    public string? MoldDescription { get; set; }

    /// <summary>模具数量</summary>
    public decimal MoldQuantity { get; set; }

    /// <summary>模具单价</summary>
    public decimal MoldUnitPrice { get; set; }

    /// <summary>模具金额</summary>
    public decimal MoldAmount { get; set; }

    /// <summary>分摊产量</summary>
    public decimal AmortizationQuantity { get; set; }

    /// <summary>单件模具费</summary>
    public decimal UnitMoldCost { get; set; }

    /// <summary>核算日期（必填；默认当天）</summary>
    public DateTime CostingDate { get; set; }
}

/// <summary>
/// 保存成品行模具明细（整表替换）
/// </summary>
public class TaktSalesQuotationMoldSaveDto
{
    /// <summary>销售报价成品行 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>模具明细行</summary>
    public List<TaktSalesQuotationMoldItemDto> Items { get; set; } = new();
}

/// <summary>
/// 模具明细保存行
/// </summary>
public class TaktSalesQuotationMoldItemDto
{
    /// <summary>模具编码</summary>
    public string MoldCode { get; set; } = string.Empty;

    /// <summary>模具描述</summary>
    public string? MoldDescription { get; set; }

    /// <summary>行号（来自 BOM 成本行；手工新增时按步长 10 生成）</summary>
    public int LineNumber { get; set; }

    /// <summary>模具数量</summary>
    public decimal MoldQuantity { get; set; }

    /// <summary>模具单价（手填，小于 0 按 0 保存）</summary>
    public decimal MoldUnitPrice { get; set; }

    /// <summary>模具金额（手填，小于 0 按 0 保存）</summary>
    public decimal MoldAmount { get; set; }

    /// <summary>分摊产量（小于 0 按 0 保存）</summary>
    public decimal AmortizationQuantity { get; set; }

    /// <summary>单件模具费（手填，小于 0 按 0 保存）</summary>
    public decimal UnitMoldCost { get; set; }

    /// <summary>核算日期（未传则落库时用成品行核算日）</summary>
    public DateTime? CostingDate { get; set; }
}

/// <summary>
/// 报价保存时随主表提交的模具行（按成品行号归属，数量固定为 1）
/// </summary>
public class TaktSalesQuotationMoldSubmitDto
{
    /// <summary>成品行号</summary>
    public int ProductLineNumber { get; set; }

    /// <summary>模具行号（来自 BOM 成本行）</summary>
    public int LineNumber { get; set; }

    /// <summary>模具编码</summary>
    public string MoldCode { get; set; } = string.Empty;

    /// <summary>模具描述</summary>
    public string? MoldDescription { get; set; }

    /// <summary>模具单价（手填，小于 0 按 0 保存）</summary>
    public decimal MoldUnitPrice { get; set; }

    /// <summary>模具金额（手填，小于 0 按 0 保存）</summary>
    public decimal MoldAmount { get; set; }

    /// <summary>分摊产量（小于 0 按 0 保存）</summary>
    public decimal AmortizationQuantity { get; set; }

    /// <summary>单件模具费（手填，小于 0 按 0 保存）</summary>
    public decimal UnitMoldCost { get; set; }

    /// <summary>核算日期（未传则落库时用成品行核算日）</summary>
    public DateTime? CostingDate { get; set; }
}
