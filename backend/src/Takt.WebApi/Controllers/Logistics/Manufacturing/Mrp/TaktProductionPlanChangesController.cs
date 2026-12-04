// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanChangesController.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：生产计划变更履历控制器（查询、调整、插单、移除）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;
using Takt.Application.Services.Logistics.Manufacturing.Mrp;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Mrp;

/// <summary>
/// 生产计划变更履历。提交后进入审批，通过前不改明细、不升版本。
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "生产计划变更")]
public class TaktProductionPlanChangesController : TaktControllerBase
{
    private readonly ITaktProductionPlanChangeService _productionPlanChangeService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="productionPlanChangeService">变更履历服务</param>
    public TaktProductionPlanChangesController(ITaktProductionPlanChangeService productionPlanChangeService)
    {
        _productionPlanChangeService = productionPlanChangeService;
    }

    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:production:plan:query", "生产计划变更履历")]
    [HttpGet("list")]
    public async Task<IActionResult> GetProductionPlanChangeListAsync([FromQuery] TaktProductionPlanChangeQueryDto queryDto)
    {
        try
        {
            var result = await _productionPlanChangeService.GetProductionPlanChangeListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 提交数量或日期调整并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    [TaktPermission("logistics:manufacturing:mrp:production:plan:update", "提交生产计划变更")]
    [HttpPost]
    public async Task<IActionResult> CreateProductionPlanChangeAsync([FromBody] TaktProductionPlanChangeCreateDto dto)
    {
        try
        {
            var result = await _productionPlanChangeService.CreateProductionPlanChangeAsync(dto);
            return Success(result, "已提交审批");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 提交插单并发起审批
    /// </summary>
    /// <param name="dto">插单内容</param>
    /// <returns>履历</returns>
    [TaktPermission("logistics:manufacturing:mrp:production:plan:update", "提交生产计划插单")]
    [HttpPost("insert")]
    public async Task<IActionResult> CreateProductionPlanInsertAsync([FromBody] TaktProductionPlanInsertCreateDto dto)
    {
        try
        {
            var result = await _productionPlanChangeService.CreateProductionPlanInsertAsync(dto);
            return Success(result, "已提交审批");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 提交移除并发起审批
    /// </summary>
    /// <param name="dto">移除内容</param>
    /// <returns>履历</returns>
    [TaktPermission("logistics:manufacturing:mrp:production:plan:update", "提交生产计划移除")]
    [HttpPost("remove")]
    public async Task<IActionResult> CreateProductionPlanRemoveAsync([FromBody] TaktProductionPlanRemoveCreateDto dto)
    {
        try
        {
            var result = await _productionPlanChangeService.CreateProductionPlanRemoveAsync(dto);
            return Success(result, "已提交审批");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
