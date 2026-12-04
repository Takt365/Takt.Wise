// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Procurement
// 文件名称：TaktProcurementsController.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：采购领域控制器。采购申请、采购询价、采购订单金额计算
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Services.Logistics.Procurement;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Procurement;

/// <summary>
/// 采购领域控制器
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "采购")]
public class TaktProcurementsController : TaktControllerBase
{
    private readonly ITaktProcurementRoundingService _procurementService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="procurementService">采购领域服务</param>
    public TaktProcurementsController(ITaktProcurementRoundingService procurementService)
    {
        _procurementService = procurementService;
    }

    /// <summary>
    /// 计算采购申请总数量、总金额、税费总金额，以及明细未税、税费、含税、请购金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:procurement:purchase:request:query", "计算采购申请金额")]
    [HttpPost("purchase-request")]
    public async Task<IActionResult> CalculatePurchaseRequestRoundingAsync([FromBody] TaktPurchaseRequestRoundingRequestDto dto)
    {
        try
        {
            var result = await _procurementService.CalculatePurchaseRequestRoundingAsync(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 计算采购询价总数量、总金额、税费总金额，以及明细未税、税费、含税、询价金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:procurement:purchase:inquiry:query", "计算采购询价金额")]
    [HttpPost("purchase-inquiry")]
    public async Task<IActionResult> CalculatePurchaseInquiryRoundingAsync([FromBody] TaktPurchaseInquiryRoundingRequestDto dto)
    {
        try
        {
            var result = await _procurementService.CalculatePurchaseInquiryRoundingAsync(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 计算采购订单总数量、总金额、税费总金额，以及明细未税、税费、含税、采购金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:procurement:purchase:order:query", "计算采购订单金额")]
    [HttpPost("purchase-order")]
    public async Task<IActionResult> CalculatePurchaseOrderRoundingAsync([FromBody] TaktPurchaseOrderRoundingRequestDto dto)
    {
        try
        {
            var result = await _procurementService.CalculatePurchaseOrderRoundingAsync(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
