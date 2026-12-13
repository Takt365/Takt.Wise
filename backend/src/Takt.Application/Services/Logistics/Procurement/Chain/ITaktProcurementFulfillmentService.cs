// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement.Chain
// 文件名称：ITaktProcurementFulfillmentService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：采购后半段编排接口（PO 收货 101 / IQC / 三单匹配 / 应付 / 核销）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Procurement;

namespace Takt.Application.Services.Logistics.Procurement.Chain;

/// <summary>
/// 采购履约编排：物料凭证收货、IQC、三单匹配、应付生成与核销（复用现有实体，无新表）
/// </summary>
public interface ITaktProcurementFulfillmentService
{
    /// <summary>
    /// 按采购订单生成物料凭证（移动类型 101）；未指定行则按未收差额收货；禁止超收
    /// </summary>
    /// <param name="request">收货请求</param>
    /// <returns>物料凭证结果</returns>
    Task<TaktGoodsReceiptResultDto> PostGoodsReceiptFromPurchaseOrderAsync(TaktGoodsReceiptFromPurchaseOrderRequestDto request);

    /// <summary>
    /// 按物料凭证（101）生成 IQC 草稿（复用 CreateIqcOrderHeaderAsync）
    /// </summary>
    /// <param name="materialDocumentHeaderId">物料凭证主键</param>
    /// <returns>IQC 结果</returns>
    Task<TaktIqcFromGoodsReceiptResultDto> CreateIqcFromGoodsReceiptAsync(long materialDocumentHeaderId);

    /// <summary>
    /// 三单匹配（PO / 101 收货 / 发票）；只读聚合，不改表
    /// </summary>
    /// <param name="purchaseOrderCode">采购订单编码</param>
    /// <returns>匹配结果</returns>
    Task<TaktThreeWayMatchResultDto> MatchThreeWayAsync(string purchaseOrderCode);

    /// <summary>
    /// 采购发票校验通过后生成应付凭证（写入 InvoiceReference*）
    /// </summary>
    /// <param name="purchaseInvoiceHeaderId">采购发票主键</param>
    /// <returns>应付凭证结果</returns>
    Task<TaktPayableFromInvoiceResultDto> CreatePayableFromPurchaseInvoiceAsync(long purchaseInvoiceHeaderId);

    /// <summary>
    /// 应付核销：写行级 ClearingDate / ClearingVoucherCode
    /// </summary>
    /// <param name="payableVoucherHeaderId">应付凭证主键</param>
    /// <param name="request">核销请求</param>
    /// <returns>异步任务</returns>
    Task ClearPayableVoucherAsync(long payableVoucherHeaderId, TaktClearPayableVoucherRequestDto? request);
}
