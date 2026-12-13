// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesChainDtos.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：销售履约编排 DTO（发货 601 / POD / 开票应收核销）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Application.Dtos.Logistics.Quality.Operation;

namespace Takt.Application.Dtos.Logistics.Sales;

/// <summary>
/// 销售订单发货请求（生成物料凭证 601）
/// </summary>
public class TaktDeliveryFromSalesOrderRequestDto
{
    /// <summary>
    /// 销售订单主键
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    [Required]
    public long SalesOrderHeaderId { get; set; }

    /// <summary>
    /// 可选：指定行与发货数量；空则按未发差额全量发货
    /// </summary>
    public List<TaktDeliveryLineRequestDto>? Lines { get; set; }
}

/// <summary>
/// 发货行请求
/// </summary>
public class TaktDeliveryLineRequestDto
{
    /// <summary>
    /// 销售订单行号
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// 本次发货数量
    /// </summary>
    public decimal Quantity { get; set; }
}

/// <summary>
/// 发货结果（物料凭证 + 必有 FQC）
/// </summary>
public class TaktDeliveryResultDto
{
    /// <summary>
    /// 物料凭证头
    /// </summary>
    public TaktMaterialDocumentHeaderDto MaterialDocument { get; set; } = new();

    /// <summary>
    /// 发货时自动确保的 FQC（已存在则返回现有）
    /// </summary>
    public TaktFqcOrderHeaderDto FqcOrder { get; set; } = new();
}

/// <summary>
/// POD 签收请求
/// </summary>
public class TaktProofOfDeliveryRequestDto
{
    /// <summary>
    /// 销售订单主键（与物料凭证二选一，优先销售订单）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesOrderHeaderId { get; set; }

    /// <summary>
    /// 发货物料凭证主键（可选）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialDocumentHeaderId { get; set; }
}

/// <summary>
/// 应收核销请求
/// </summary>
public class TaktClearReceivableVoucherRequestDto
{
    /// <summary>
    /// 核销凭证号（可选）
    /// </summary>
    public string? ClearingVoucherCode { get; set; }
}

/// <summary>
/// 开票结果
/// </summary>
public class TaktBillingFromSalesOrderResultDto
{
    /// <summary>
    /// 销售开票头
    /// </summary>
    public TaktSalesBillingHeaderDto Billing { get; set; } = new();
}

/// <summary>
/// 应收生成结果
/// </summary>
public class TaktReceivableFromBillingResultDto
{
    /// <summary>
    /// 应收凭证头
    /// </summary>
    public TaktReceivableVoucherHeaderDto ReceivableVoucher { get; set; } = new();
}
