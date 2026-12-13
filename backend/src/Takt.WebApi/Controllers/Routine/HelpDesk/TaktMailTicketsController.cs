// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Routine.HelpDesk
// 文件名称：TaktMailTicketsController.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件工单 CRUD 控制器（密码策略/重置/取回见 TaktMailTicketOpsController）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Application.Services.Routine.HelpDesk;
using Takt.Shared.Constants;
using Takt.Shared.Helpers;

namespace Takt.WebApi.Controllers.Routine.HelpDesk;

/// <summary>
/// 邮件工单 CRUD 控制器
/// </summary>
[ApiModule(2, "日常事务")]
[Route("api/[controller]", Name = "邮件工单")]
public class TaktMailTicketsController : TaktControllerBase
{
    private readonly ITaktMailTicketService _mailTicketService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mailTicketService">邮件工单服务</param>
    public TaktMailTicketsController(ITaktMailTicketService mailTicketService)
    {
        _mailTicketService = mailTicketService;
    }

    /// <summary>
    /// 获取邮件工单列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:list", "邮件工单列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMailTicketListAsync([FromQuery] TaktMailTicketQueryDto queryDto)
    {
        try
        {
            var result = await _mailTicketService.GetMailTicketListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取邮件工单
    /// </summary>
    /// <param name="id">邮件工单ID</param>
    /// <returns>邮件工单DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:query", "邮件工单详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMailTicketByIdAsync(long id)
    {
        try
        {
            var result = await _mailTicketService.GetMailTicketByIdAsync(id);
            if (result == null)
            {
                return NotFound("邮件工单不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取邮件工单选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="keyword">搜索关键字（可选）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("routine:help:desk:mail:ticket:query", "邮件工单选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMailTicketOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mailTicketService.GetMailTicketOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建邮件工单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>邮件工单DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:create", "创建邮件工单")]
    [HttpPost]
    public async Task<IActionResult> CreateMailTicketAsync([FromBody] TaktMailTicketCreateDto dto)
    {
        try
        {
            var result = await _mailTicketService.CreateMailTicketAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新邮件工单
    /// </summary>
    /// <param name="id">邮件工单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>邮件工单DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:update", "更新邮件工单")]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateMailTicketAsync(long id, [FromBody] TaktMailTicketUpdateDto dto)
    {
        try
        {
            var result = await _mailTicketService.UpdateMailTicketAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除邮件工单
    /// </summary>
    /// <param name="id">邮件工单ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:delete", "删除邮件工单")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteMailTicketByIdAsync(long id)
    {
        try
        {
            await _mailTicketService.DeleteMailTicketByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除邮件工单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:delete", "批量删除邮件工单")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMailTicketBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mailTicketService.DeleteMailTicketBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:help:desk:mail:ticket:import", "获取邮件工单导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMailTicketTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mailTicketService.GetMailTicketTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入邮件工单
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:import", "导入邮件工单")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMailTicketAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mailTicketService.ImportMailTicketAsync(stream, sheetName);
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
    /// 导出邮件工单
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:help:desk:mail:ticket:export", "导出邮件工单")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMailTicketAsync([FromQuery] TaktMailTicketQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mailTicketService.ExportMailTicketAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
