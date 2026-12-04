// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastChangesController.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测变更履历控制器（查询与提交审批）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Mds;
using Takt.Application.Services.Logistics.Manufacturing.Mds;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Mds;

/// <summary>
/// 销售预测变更履历。提交后进入审批，通过前不改预测数量。
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "销售预测变更")]
public class TaktSalesForecastChangesController : TaktControllerBase
{
    private readonly ITaktSalesForecastChangeService _salesForecastChangeService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesForecastChangeService">变更履历服务</param>
    public TaktSalesForecastChangesController(ITaktSalesForecastChangeService salesForecastChangeService)
    {
        _salesForecastChangeService = salesForecastChangeService;
    }

    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mds:sales:forecast:query", "销售预测变更履历")]
    [HttpGet("list")]
    public async Task<IActionResult> GetSalesForecastChangeListAsync([FromQuery] TaktSalesForecastChangeQueryDto queryDto)
    {
        try
        {
            var result = await _salesForecastChangeService.GetSalesForecastChangeListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 提交数量变更并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    [TaktPermission("logistics:manufacturing:mds:sales:forecast:update", "提交销售预测变更")]
    [HttpPost]
    public async Task<IActionResult> CreateSalesForecastChangeAsync([FromBody] TaktSalesForecastChangeCreateDto dto)
    {
        try
        {
            var result = await _salesForecastChangeService.CreateSalesForecastChangeAsync(dto);
            return Success(result, "已提交审批");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
