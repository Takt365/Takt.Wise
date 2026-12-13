// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Routine.HelpDesk
// 文件名称：TaktMailTicketHistoriesController.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码历史控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Application.Services.Routine.HelpDesk;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Routine.HelpDesk;

/// <summary>
/// 邮件密码历史控制器
/// 提供邮件密码历史的 REST API
/// </summary>
[ApiModule(2, "日常事务")]
[Route("api/[controller]", Name = "邮件密码历史")]
public class TaktMailTicketHistoriesController : TaktControllerBase
{
    private readonly ITaktMailTicketHistoryService _mailTicketHistoryService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mailTicketHistoryService">邮件密码历史服务</param>
    public TaktMailTicketHistoriesController(ITaktMailTicketHistoryService mailTicketHistoryService)
    {
        _mailTicketHistoryService = mailTicketHistoryService;
    }

    /// <summary>
    /// 获取邮件密码历史列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:list", "邮件密码历史列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMailTicketHistoryListAsync([FromQuery] TaktMailTicketHistoryQueryDto queryDto)
    {
        try
        {
            var result = await _mailTicketHistoryService.GetMailTicketHistoryListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取邮件密码历史
    /// </summary>
    /// <param name="id">邮件密码历史ID</param>
    /// <returns>邮件密码历史DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:query", "邮件密码历史详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMailTicketHistoryByIdAsync(long id)
    {
        try
        {
            var result = await _mailTicketHistoryService.GetMailTicketHistoryByIdAsync(id);
            if (result == null)
            {
                return NotFound("邮件密码历史不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取邮件密码历史选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:query", "邮件密码历史选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMailTicketHistoryOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mailTicketHistoryService.GetMailTicketHistoryOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建邮件密码历史
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>邮件密码历史DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:create", "创建邮件密码历史")]
    [HttpPost]
    public async Task<IActionResult> CreateMailTicketHistoryAsync([FromBody] TaktMailTicketHistoryCreateDto dto)
    {
        try
        {
            var result = await _mailTicketHistoryService.CreateMailTicketHistoryAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新邮件密码历史
    /// </summary>
    /// <param name="id">邮件密码历史ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>邮件密码历史DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:update", "更新邮件密码历史")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMailTicketHistoryAsync(long id, [FromBody] TaktMailTicketHistoryUpdateDto dto)
    {
        try
        {
            var result = await _mailTicketHistoryService.UpdateMailTicketHistoryAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除邮件密码历史
    /// </summary>
    /// <param name="id">邮件密码历史ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:delete", "删除邮件密码历史")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMailTicketHistoryByIdAsync(long id)
    {
        try
        {
            await _mailTicketHistoryService.DeleteMailTicketHistoryByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除邮件密码历史
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:delete", "批量删除邮件密码历史")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMailTicketHistoryBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mailTicketHistoryService.DeleteMailTicketHistoryBatchAsync(ids);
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
    [TaktPermission("routine:help:desk:mail:ticket:history:import", "获取邮件密码历史导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMailTicketHistoryTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mailTicketHistoryService.GetMailTicketHistoryTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入邮件密码历史
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:import", "导入邮件密码历史")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMailTicketHistoryAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mailTicketHistoryService.ImportMailTicketHistoryAsync(stream, sheetName);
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
    /// 导出邮件密码历史
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:help:desk:mail:ticket:history:export", "导出邮件密码历史")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMailTicketHistoryAsync([FromQuery] TaktMailTicketHistoryQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mailTicketHistoryService.ExportMailTicketHistoryAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
