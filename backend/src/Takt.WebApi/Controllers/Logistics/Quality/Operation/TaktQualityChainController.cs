// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Quality.Operation
// 文件名称：TaktQualityChainController.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：品质编排 API（工单→IPQC、销售订单→FQC；非 CRUD）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Quality.Operation;
using Takt.Application.Services.Logistics.Quality.Operation.Chain;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Quality.Operation;

/// <summary>
/// 品质编排控制器（仅编排动作）
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "品质编排")]
public class TaktQualityChainController : TaktControllerBase
{
    private readonly ITaktQualityChainOrchestrator _qualityChainOrchestrator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="qualityChainOrchestrator">品质编排服务</param>
    public TaktQualityChainController(ITaktQualityChainOrchestrator qualityChainOrchestrator)
    {
        _qualityChainOrchestrator = qualityChainOrchestrator;
    }

    /// <summary>
    /// 生产工单生成 IPQC
    /// </summary>
    /// <param name="request">请求</param>
    /// <returns>IPQC</returns>
    [TaktPermission("logistics:manufacturing:aps:production:order:generate", "生成制程检验")]
    [HttpPost("ipqc-from-production-order")]
    public async Task<IActionResult> CreateIpqcFromProductionOrderAsync(
        [FromBody] TaktIpqcFromProductionOrderRequestDto request)
    {
        try
        {
            var result = await _qualityChainOrchestrator.CreateIpqcFromProductionOrderAsync(request);
            return Success(result, "生成 IPQC 成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 销售订单生成 FQC
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    /// <returns>FQC</returns>
    [TaktPermission("logistics:quality:operation:fqc:order:create", "生成出货检验")]
    [HttpPost("fqc-from-sales-order/{salesOrderHeaderId:long}")]
    public async Task<IActionResult> CreateFqcFromSalesOrderAsync(long salesOrderHeaderId)
    {
        try
        {
            var result = await _qualityChainOrchestrator.CreateFqcFromSalesOrderAsync(salesOrderHeaderId);
            return Success(result, "生成 FQC 成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
