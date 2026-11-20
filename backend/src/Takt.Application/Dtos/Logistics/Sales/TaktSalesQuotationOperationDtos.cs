// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesQuotationOperationDtos.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价工序快照 DTO
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Sales;

/// <summary>
/// 销售报价工序快照 DTO
/// </summary>
public class TaktSalesQuotationOperationDto : TaktCompanyDtoBase
{
    /// <summary>工序快照 Id</summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationOperationId { get; set; }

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

    /// <summary>所属成品行号（预览归属；不落库）</summary>
    public int ProductLineNumber { get; set; }

    /// <summary>工艺路线编码</summary>
    public string? RoutingCode { get; set; }

    /// <summary>工作中心</summary>
    public string WorkCenter { get; set; } = string.Empty;

    /// <summary>工序描述</summary>
    public string? OperationDesc { get; set; }

    /// <summary>标准工时（分钟）</summary>
    public decimal StandardMinutes { get; set; }

    /// <summary>标准点数</summary>
    public int StandardShorts { get; set; }

    /// <summary>转换工时（分钟）</summary>
    public decimal ConvertedMinutes { get; set; }

    /// <summary>人工费</summary>
    public decimal LaborCost { get; set; }

    /// <summary>制造费</summary>
    public decimal ManufacturingCost { get; set; }
}
