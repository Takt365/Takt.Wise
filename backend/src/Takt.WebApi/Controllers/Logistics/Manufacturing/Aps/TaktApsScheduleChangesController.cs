// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleChangesController.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程变更履历控制器（查询、调整、插单、移除）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Services.Logistics.Manufacturing.Aps;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 排程变更履历。插单与调整提交后进入审批，通过前不改明细、不升版本。
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "APS排程变更")]
public class TaktApsScheduleChangesController : TaktControllerBase
{
    private readonly ITaktApsScheduleChangeService _apsScheduleChangeService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsScheduleChangeService">变更履历服务</param>
    public TaktApsScheduleChangesController(ITaktApsScheduleChangeService apsScheduleChangeService)
    {
        _apsScheduleChangeService = apsScheduleChangeService;
    }

    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:query", "APS排程变更履历")]
    [HttpGet("list")]
    public async Task<IActionResult> GetApsScheduleChangeListAsync([FromQuery] TaktApsScheduleChangeQueryDto queryDto)
    {
        try
        {
            var result = await _apsScheduleChangeService.GetApsScheduleChangeListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 提交数量、时间或优先级调整并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:update", "提交APS排程变更")]
    [HttpPost]
    public async Task<IActionResult> CreateApsScheduleChangeAsync([FromBody] TaktApsScheduleChangeCreateDto dto)
    {
        try
        {
            var result = await _apsScheduleChangeService.CreateApsScheduleChangeAsync(dto);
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
    [TaktPermission("logistics:manufacturing:aps:schedule:update", "提交APS排程插单")]
    [HttpPost("insert")]
    public async Task<IActionResult> CreateApsScheduleInsertAsync([FromBody] TaktApsScheduleInsertCreateDto dto)
    {
        try
        {
            var result = await _apsScheduleChangeService.CreateApsScheduleInsertAsync(dto);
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
    [TaktPermission("logistics:manufacturing:aps:schedule:update", "提交APS排程移除")]
    [HttpPost("remove")]
    public async Task<IActionResult> CreateApsScheduleRemoveAsync([FromBody] TaktApsScheduleRemoveCreateDto dto)
    {
        try
        {
            var result = await _apsScheduleChangeService.CreateApsScheduleRemoveAsync(dto);
            return Success(result, "已提交审批");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
