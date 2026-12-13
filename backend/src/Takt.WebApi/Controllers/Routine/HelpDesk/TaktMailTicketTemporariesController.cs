// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Routine.HelpDesk
// 文件名称：TaktMailTicketTemporariesController.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码一次性链接控制器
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
/// 邮件密码一次性链接控制器
/// 提供邮件密码一次性链接的 REST API
/// </summary>
[ApiModule(2, "日常事务")]
[Route("api/[controller]", Name = "邮件密码一次性链接")]
public class TaktMailTicketTemporariesController : TaktControllerBase
{
    private readonly ITaktMailTicketTemporaryService _mailTicketTemporaryService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mailTicketTemporaryService">邮件密码一次性链接服务</param>
    public TaktMailTicketTemporariesController(ITaktMailTicketTemporaryService mailTicketTemporaryService)
    {
        _mailTicketTemporaryService = mailTicketTemporaryService;
    }

    /// <summary>
    /// 获取邮件密码一次性链接列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:list", "邮件密码一次性链接列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMailTicketTemporaryListAsync([FromQuery] TaktMailTicketTemporaryQueryDto queryDto)
    {
        try
        {
            var result = await _mailTicketTemporaryService.GetMailTicketTemporaryListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取邮件密码一次性链接
    /// </summary>
    /// <param name="id">邮件密码一次性链接ID</param>
    /// <returns>邮件密码一次性链接DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:query", "邮件密码一次性链接详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMailTicketTemporaryByIdAsync(long id)
    {
        try
        {
            var result = await _mailTicketTemporaryService.GetMailTicketTemporaryByIdAsync(id);
            if (result == null)
            {
                return NotFound("邮件密码一次性链接不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取邮件密码一次性链接选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:query", "邮件密码一次性链接选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMailTicketTemporaryOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mailTicketTemporaryService.GetMailTicketTemporaryOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建邮件密码一次性链接
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>邮件密码一次性链接DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:create", "创建邮件密码一次性链接")]
    [HttpPost]
    public async Task<IActionResult> CreateMailTicketTemporaryAsync([FromBody] TaktMailTicketTemporaryCreateDto dto)
    {
        try
        {
            var result = await _mailTicketTemporaryService.CreateMailTicketTemporaryAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新邮件密码一次性链接
    /// </summary>
    /// <param name="id">邮件密码一次性链接ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>邮件密码一次性链接DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:update", "更新邮件密码一次性链接")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMailTicketTemporaryAsync(long id, [FromBody] TaktMailTicketTemporaryUpdateDto dto)
    {
        try
        {
            var result = await _mailTicketTemporaryService.UpdateMailTicketTemporaryAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除邮件密码一次性链接
    /// </summary>
    /// <param name="id">邮件密码一次性链接ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:delete", "删除邮件密码一次性链接")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMailTicketTemporaryByIdAsync(long id)
    {
        try
        {
            await _mailTicketTemporaryService.DeleteMailTicketTemporaryByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除邮件密码一次性链接
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:delete", "批量删除邮件密码一次性链接")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMailTicketTemporaryBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mailTicketTemporaryService.DeleteMailTicketTemporaryBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新邮件密码一次性链接状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>邮件密码一次性链接DTO</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:update", "更新邮件密码一次性链接状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMailTicketTemporaryStatusAsync([FromBody] TaktMailTicketTemporaryStatusDto dto)
    {
        try
        {
            var result = await _mailTicketTemporaryService.UpdateMailTicketTemporaryStatusAsync(dto);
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
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:import", "获取邮件密码一次性链接导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMailTicketTemporaryTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mailTicketTemporaryService.GetMailTicketTemporaryTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入邮件密码一次性链接
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:import", "导入邮件密码一次性链接")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMailTicketTemporaryAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mailTicketTemporaryService.ImportMailTicketTemporaryAsync(stream, sheetName);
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
    /// 导出邮件密码一次性链接
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:help:desk:mail:ticket:temporary:export", "导出邮件密码一次性链接")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMailTicketTemporaryAsync([FromQuery] TaktMailTicketTemporaryQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mailTicketTemporaryService.ExportMailTicketTemporaryAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
