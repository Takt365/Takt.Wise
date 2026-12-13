// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Procurement
// 文件名称：TaktProcurementFulfillmentDtos.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：采购后半段编排 DTO（收货/三单匹配/应付核销；无新表）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;

namespace Takt.Application.Dtos.Logistics.Procurement;

/// <summary>
/// 采购订单收货请求（按 PO 生成物料凭证 101）
/// </summary>
public class TaktGoodsReceiptFromPurchaseOrderRequestDto
{
    /// <summary>
    /// 采购订单主键
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    [Required]
    public long PurchaseOrderHeaderId { get; set; }

    /// <summary>
    /// 可选：指定行与收货数量；空则按未收差额全量收货
    /// </summary>
    public List<TaktGoodsReceiptLineRequestDto>? Lines { get; set; }
}

/// <summary>
/// 收货行请求
/// </summary>
public class TaktGoodsReceiptLineRequestDto
{
    /// <summary>
    /// 采购订单行号
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// 本次收货数量（基本单位）
    /// </summary>
    public decimal Quantity { get; set; }
}

/// <summary>
/// 三单匹配结果
/// </summary>
public class TaktThreeWayMatchResultDto
{
    /// <summary>
    /// 采购订单编码
    /// </summary>
    public string PurchaseOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 匹配状态：matched / qtyVariance / amountVariance
    /// </summary>
    public string MatchStatus { get; set; } = "matched";

    /// <summary>
    /// 行级匹配明细
    /// </summary>
    public List<TaktThreeWayMatchLineDto> Lines { get; set; } = new();
}

/// <summary>
/// 三单匹配行
/// </summary>
public class TaktThreeWayMatchLineDto
{
    /// <summary>
    /// 采购订单行号
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// PO 订购数量
    /// </summary>
    public decimal PoQuantity { get; set; }

    /// <summary>
    /// 101 收货累计数量
    /// </summary>
    public decimal GoodsReceiptQuantity { get; set; }

    /// <summary>
    /// 发票累计数量
    /// </summary>
    public decimal InvoiceQuantity { get; set; }

    /// <summary>
    /// PO 行金额（订购数量×单价）
    /// </summary>
    public decimal PoAmount { get; set; }

    /// <summary>
    /// 发票累计金额
    /// </summary>
    public decimal InvoiceAmount { get; set; }

    /// <summary>
    /// 数量差（发票-收货）
    /// </summary>
    public decimal QtyVariance { get; set; }

    /// <summary>
    /// 金额差（发票-PO）
    /// </summary>
    public decimal AmountVariance { get; set; }

    /// <summary>
    /// 行匹配状态：matched / qtyVariance / amountVariance
    /// </summary>
    public string LineMatchStatus { get; set; } = "matched";
}

/// <summary>
/// 应付核销请求
/// </summary>
public class TaktClearPayableVoucherRequestDto
{
    /// <summary>
    /// 核销凭证号（可选；空则自动生成 CLR+时间戳）
    /// </summary>
    public string? ClearingVoucherCode { get; set; }
}

/// <summary>
/// 收货结果（物料凭证；若收货行物料 RequiresInspection=1 则自动带 IQC）
/// </summary>
public class TaktGoodsReceiptResultDto
{
    /// <summary>
    /// 物料凭证头
    /// </summary>
    public TaktMaterialDocumentHeaderDto MaterialDocument { get; set; } = new();

    /// <summary>
    /// 按「是否需检验」自动生成的 IQC（无需检验或已存在时为 null）
    /// </summary>
    public TaktIqcOrderHeaderDto? IqcOrder { get; set; }
}

/// <summary>
/// 从收货生成 IQC 结果
/// </summary>
public class TaktIqcFromGoodsReceiptResultDto
{
    /// <summary>
    /// IQC 头
    /// </summary>
    public TaktIqcOrderHeaderDto IqcOrder { get; set; } = new();
}

/// <summary>
/// 发票生成应付结果
/// </summary>
public class TaktPayableFromInvoiceResultDto
{
    /// <summary>
    /// 应付凭证头
    /// </summary>
    public TaktPayableVoucherHeaderDto PayableVoucher { get; set; } = new();
}
