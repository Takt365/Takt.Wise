// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Sales
// 文件名称：TaktSalesChainController.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：销售履约编排 API（发货/POD/开票/应收/核销；非 CRUD）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Application.Services.Logistics.Sales.Chain;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Sales;

/// <summary>
/// 销售履约编排控制器（仅编排动作）
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "销售履约编排")]
public class TaktSalesChainController : TaktControllerBase
{
    private readonly ITaktSalesChainOrchestrator _salesChainOrchestrator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesChainOrchestrator">销售履约编排服务</param>
    public TaktSalesChainController(ITaktSalesChainOrchestrator salesChainOrchestrator)
    {
        _salesChainOrchestrator = salesChainOrchestrator;
    }

    /// <summary>
    /// 销售订单发货（生成物料凭证 601）
    /// </summary>
    /// <param name="request">发货请求</param>
    /// <returns>物料凭证</returns>
    [TaktPermission("logistics:sales:order:shipping", "销售发货")]
    [HttpPost("delivery")]
    public async Task<IActionResult> PostDeliveryFromSalesOrderAsync([FromBody] TaktDeliveryFromSalesOrderRequestDto request)
    {
        try
        {
            var result = await _salesChainOrchestrator.PostDeliveryFromSalesOrderAsync(request);
            return Success(result, "发货成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// POD 签收
    /// </summary>
    /// <param name="request">签收请求</param>
    /// <returns>成功</returns>
    [TaktPermission("logistics:sales:order:confirm", "签收确认")]
    [HttpPost("proof-of-delivery")]
    public async Task<IActionResult> ConfirmProofOfDeliveryAsync([FromBody] TaktProofOfDeliveryRequestDto request)
    {
        try
        {
            await _salesChainOrchestrator.ConfirmProofOfDeliveryAsync(request);
            return Success("签收成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 销售订单生成开票
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    /// <returns>开票</returns>
    [TaktPermission("logistics:sales:order:generate", "生成开票")]
    [HttpPost("billing-from-order/{salesOrderHeaderId:long}")]
    public async Task<IActionResult> CreateBillingFromSalesOrderAsync(long salesOrderHeaderId)
    {
        try
        {
            var result = await _salesChainOrchestrator.CreateBillingFromSalesOrderAsync(salesOrderHeaderId);
            return Success(result, "开票成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 销售开票生成应收
    /// </summary>
    /// <param name="salesBillingHeaderId">销售开票主键</param>
    /// <returns>应收凭证</returns>
    [TaktPermission("logistics:sales:billing:generate", "生成应收")]
    [HttpPost("receivable-from-billing/{salesBillingHeaderId:long}")]
    public async Task<IActionResult> CreateReceivableFromBillingAsync(long salesBillingHeaderId)
    {
        try
        {
            var result = await _salesChainOrchestrator.CreateReceivableFromBillingAsync(salesBillingHeaderId);
            return Success(result, "生成应收成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 应收凭证核销
    /// </summary>
    /// <param name="receivableVoucherHeaderId">应收凭证主键</param>
    /// <param name="request">核销请求</param>
    /// <returns>成功</returns>
    [TaktPermission("accounting:financial:receivable:voucher:payment", "应收核销")]
    [HttpPost("clear-receivable/{receivableVoucherHeaderId:long}")]
    public async Task<IActionResult> ClearReceivableAsync(
        long receivableVoucherHeaderId,
        [FromBody] TaktClearReceivableVoucherRequestDto? request)
    {
        try
        {
            await _salesChainOrchestrator.ClearReceivableAsync(receivableVoucherHeaderId, request);
            return Success("核销成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
