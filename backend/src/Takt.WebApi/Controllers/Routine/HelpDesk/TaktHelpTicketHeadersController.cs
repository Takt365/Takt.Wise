// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Routine.HelpDesk
// 文件名称：TaktHelpTicketHeadersController.cs
// 创建时间：2026-08-28
// 创建人：Takt365(Cursor AI)
// 功能描述：工单 CRUD 控制器（ITSM 工作流见 TaktHelpTicketWorkflowsController）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Application.Services.Routine.HelpDesk;
using Takt.Shared.Constants;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.WebApi.Controllers.Routine.HelpDesk;

/// <summary>
/// 工单 CRUD 控制器
/// </summary>
[ApiModule(2, "日常事务")]
[Route("api/[controller]", Name = "工单")]
public class TaktHelpTicketHeadersController : TaktControllerBase
{
    private readonly ITaktHelpTicketHeaderService _helpTicketHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="helpTicketHeaderService">工单服务</param>
    public TaktHelpTicketHeadersController(ITaktHelpTicketHeaderService helpTicketHeaderService)
    {
        _helpTicketHeaderService = helpTicketHeaderService;
    }

    /// <summary>
    /// 获取工单列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:help:desk:ticket:list", "工单列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetTicketListAsync([FromQuery] TaktHelpTicketHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _helpTicketHeaderService.GetTicketListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取服务台工单件数统计（数据看板）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>工单件数统计</returns>
    [TaktPermission("routine:help:desk:ticket:list", "服务台工单件数统计")]
    [HttpGet("ticket-stat")]
    public async Task<IActionResult> GetTicketStatAsync([FromQuery] TaktHelpTicketStatQueryDto queryDto)
    {
        try
        {
            var result = await _helpTicketHeaderService.GetTicketStatAsync(queryDto);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取工单
    /// </summary>
    /// <param name="id">工单ID</param>
    /// <returns>工单DTO</returns>
    [TaktPermission("routine:help:desk:ticket:query", "工单详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetTicketByIdAsync(long id)
    {
        try
        {
            var result = await _helpTicketHeaderService.GetTicketByIdAsync(id);
            if (result == null)
            {
                return NotFound("工单不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取工单选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="keyword">关键字</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("routine:help:desk:ticket:query", "工单选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetTicketOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _helpTicketHeaderService.GetTicketOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建工单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>工单DTO</returns>
    [TaktPermission("routine:help:desk:ticket:create", "创建工单")]
    [HttpPost]
    public async Task<IActionResult> CreateTicketAsync([FromBody] TaktHelpTicketHeaderCreateDto dto)
    {
        try
        {
            var result = await _helpTicketHeaderService.CreateTicketAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新工单
    /// </summary>
    /// <param name="id">工单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>工单DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "更新工单")]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateTicketAsync(long id, [FromBody] TaktHelpTicketHeaderUpdateDto dto)
    {
        try
        {
            var result = await _helpTicketHeaderService.UpdateTicketAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除工单
    /// </summary>
    /// <param name="id">工单ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:ticket:delete", "删除工单")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteTicketByIdAsync(long id)
    {
        try
        {
            await _helpTicketHeaderService.DeleteTicketByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除工单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:ticket:delete", "批量删除工单")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteTicketBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _helpTicketHeaderService.DeleteTicketBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新工单状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>工单DTO</returns>
    [TaktPermission("routine:help:desk:ticket:update", "更新工单状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateTicketStatusAsync([FromBody] TaktHelpTicketHeaderStatusDto dto)
    {
        try
        {
            var result = await _helpTicketHeaderService.UpdateTicketStatusAsync(dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="templateName">模板文件名</param>
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:help:desk:ticket:import", "获取工单导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetTicketTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _helpTicketHeaderService.GetTicketTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入工单
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    [TaktPermission("routine:help:desk:ticket:import", "导入工单")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportTicketAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _helpTicketHeaderService.ImportTicketAsync(stream, sheetName);
            return Success(new
            {
                SuccessCount = success,
                FailCount = fail,
                Errors = errors
            }, $"导入完成：成功{success}条，失败{fail}条");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导出工单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="exportName">导出文件名</param>
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:help:desk:ticket:export", "导出工单")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportTicketAsync([FromQuery] TaktHelpTicketHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _helpTicketHeaderService.ExportTicketAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
