// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Sales
// 文件名称：TaktSalesController.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：销售领域控制器。销售订单、销售报价金额计算
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Services.Logistics.Sales;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Sales;

/// <summary>
/// 销售领域控制器
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "销售")]
public class TaktSalesController : TaktControllerBase
{
    private readonly ITaktSalesRoundingService _salesService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesService">销售领域服务</param>
    public TaktSalesController(ITaktSalesRoundingService salesService)
    {
        _salesService = salesService;
    }

    /// <summary>
    /// 计算销售订单总数量、总金额、税费总金额，以及明细未税、税费、含税、销售金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:sales:order:query", "计算销售订单金额")]
    [HttpPost("order")]
    public async Task<IActionResult> CalculateSalesOrderRoundingAsync([FromBody] TaktSalesOrderRoundingRequestDto dto)
    {
        try
        {
            var result = await _salesService.CalculateSalesOrderRoundingAsync(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 计算销售报价总数量、税费总金额、三套报价金额，以及明细未税、税费、含税
    /// </summary>
    /// <param name="dto">税码、主表折扣与明细数量、单价、折扣</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:sales:quotation:query", "计算销售报价金额")]
    [HttpPost("quotation")]
    public async Task<IActionResult> CalculateSalesQuotationRoundingAsync([FromBody] TaktSalesQuotationRoundingRequestDto dto)
    {
        try
        {
            var result = await _salesService.CalculateSalesQuotationRoundingAsync(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
