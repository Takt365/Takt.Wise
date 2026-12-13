// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Procurement
// 文件名称：TaktProcurementChainController.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：采购履约编排 API（收货/IQC/三单匹配/应付/核销；非 CRUD）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Application.Services.Logistics.Procurement.Chain;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Procurement;

/// <summary>
/// 采购履约编排控制器（仅编排动作）
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "采购履约编排")]
public class TaktProcurementChainController : TaktControllerBase
{
    private readonly ITaktProcurementFulfillmentService _fulfillmentService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="fulfillmentService">采购履约编排服务</param>
    public TaktProcurementChainController(ITaktProcurementFulfillmentService fulfillmentService)
    {
        _fulfillmentService = fulfillmentService;
    }

    /// <summary>
    /// 采购订单收货（生成物料凭证 101）
    /// </summary>
    /// <param name="request">收货请求</param>
    /// <returns>物料凭证</returns>
    [TaktPermission("logistics:procurement:purchase:order:receive", "采购收货")]
    [HttpPost("goods-receipt")]
    public async Task<IActionResult> PostGoodsReceiptFromPurchaseOrderAsync([FromBody] TaktGoodsReceiptFromPurchaseOrderRequestDto request)
    {
        try
        {
            var result = await _fulfillmentService.PostGoodsReceiptFromPurchaseOrderAsync(request);
            return Success(result, "收货成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 按收货物料凭证生成 IQC
    /// </summary>
    /// <param name="materialDocumentHeaderId">物料凭证主键</param>
    /// <returns>IQC</returns>
    [TaktPermission("logistics:procurement:purchase:order:generate", "生成进货检验")]
    [HttpPost("iqc-from-goods-receipt/{materialDocumentHeaderId:long}")]
    public async Task<IActionResult> CreateIqcFromGoodsReceiptAsync(long materialDocumentHeaderId)
    {
        try
        {
            var result = await _fulfillmentService.CreateIqcFromGoodsReceiptAsync(materialDocumentHeaderId);
            return Success(result, "生成 IQC 成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 三单匹配（PO / 收货 / 发票）
    /// </summary>
    /// <param name="purchaseOrderCode">采购订单编码</param>
    /// <returns>匹配结果</returns>
    [TaktPermission("logistics:procurement:purchase:invoice:run", "三单匹配")]
    [HttpGet("three-way-match")]
    public async Task<IActionResult> MatchThreeWayAsync([FromQuery] string purchaseOrderCode)
    {
        try
        {
            var result = await _fulfillmentService.MatchThreeWayAsync(purchaseOrderCode);
            return Success(result, "匹配完成");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 采购发票生成应付凭证
    /// </summary>
    /// <param name="purchaseInvoiceHeaderId">采购发票主键</param>
    /// <returns>应付凭证</returns>
    [TaktPermission("logistics:procurement:purchase:invoice:generate", "生成应付")]
    [HttpPost("payable-from-invoice/{purchaseInvoiceHeaderId:long}")]
    public async Task<IActionResult> CreatePayableFromPurchaseInvoiceAsync(long purchaseInvoiceHeaderId)
    {
        try
        {
            var result = await _fulfillmentService.CreatePayableFromPurchaseInvoiceAsync(purchaseInvoiceHeaderId);
            return Success(result, "生成应付成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 应付凭证核销
    /// </summary>
    /// <param name="payableVoucherHeaderId">应付凭证主键</param>
    /// <param name="request">核销请求</param>
    /// <returns>成功</returns>
    [TaktPermission("accounting:financial:payable:voucher:payment", "应付核销")]
    [HttpPost("clear-payable/{payableVoucherHeaderId:long}")]
    public async Task<IActionResult> ClearPayableVoucherAsync(
        long payableVoucherHeaderId,
        [FromBody] TaktClearPayableVoucherRequestDto? request)
    {
        try
        {
            await _fulfillmentService.ClearPayableVoucherAsync(payableVoucherHeaderId, request);
            return Success("核销成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
