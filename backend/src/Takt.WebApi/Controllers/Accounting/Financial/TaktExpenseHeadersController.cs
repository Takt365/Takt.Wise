// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Accounting.Financial
// 文件名称：TaktExpenseHeadersController.cs
// 创建时间：2026-07-23
// 创建人：Takt365(Cursor AI)
// 功能描述：费用单控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Application.Services.Accounting.Financial;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Accounting.Financial;

/// <summary>
/// 费用单控制器
/// 提供费用单的 REST API
/// </summary>
[ApiModule(3, "财务核算")]
[Route("api/[controller]", Name = "费用单")]
public class TaktExpenseHeadersController : TaktControllerBase
{
    private readonly ITaktExpenseHeaderService _expenseService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="expenseService">费用单服务</param>
    public TaktExpenseHeadersController(ITaktExpenseHeaderService expenseService)
    {
        _expenseService = expenseService;
    }

    /// <summary>
    /// 获取费用单列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("accounting:financial:expense:list", "费用单列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetExpenseHeaderListAsync([FromQuery] TaktExpenseHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _expenseService.GetExpenseHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取费用单
    /// </summary>
    /// <param name="id">费用单ID</param>
    /// <returns>费用单DTO</returns>
    [TaktPermission("accounting:financial:expense:query", "费用单详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetExpenseHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _expenseService.GetExpenseHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("费用单不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取费用单选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("accounting:financial:expense:query", "费用单选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetExpenseHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _expenseService.GetExpenseHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建费用单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>费用单DTO</returns>
    [TaktPermission("accounting:financial:expense:create", "创建费用单")]
    [HttpPost]
    public async Task<IActionResult> CreateExpenseHeaderAsync([FromBody] TaktExpenseHeaderCreateDto dto)
    {
        try
        {
            var result = await _expenseService.CreateExpenseHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新费用单
    /// </summary>
    /// <param name="id">费用单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>费用单DTO</returns>
    [TaktPermission("accounting:financial:expense:update", "更新费用单")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExpenseHeaderAsync(long id, [FromBody] TaktExpenseHeaderUpdateDto dto)
    {
        try
        {
            var result = await _expenseService.UpdateExpenseHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除费用单
    /// </summary>
    /// <param name="id">费用单ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:expense:delete", "删除费用单")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExpenseHeaderByIdAsync(long id)
    {
        try
        {
            await _expenseService.DeleteExpenseHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除费用单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:expense:delete", "批量删除费用单")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteExpenseHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _expenseService.DeleteExpenseHeaderBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新费用单状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>费用单DTO</returns>
    [TaktPermission("accounting:financial:expense:update", "更新费用单状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateExpenseHeaderStatusAsync([FromBody] TaktExpenseHeaderStatusDto dto)
    {
        try
        {
            var result = await _expenseService.UpdateExpenseHeaderStatusAsync(dto);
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
    [TaktPermission("accounting:financial:expense:import", "获取费用单导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetExpenseHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _expenseService.GetExpenseHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入费用单
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("accounting:financial:expense:import", "导入费用单")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportExpenseHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _expenseService.ImportExpenseHeaderAsync(stream, sheetName);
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
    /// 导出费用单
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("accounting:financial:expense:export", "导出费用单")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportExpenseHeaderAsync([FromQuery] TaktExpenseHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _expenseService.ExportExpenseHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 提交费用单审批
    /// </summary>
    /// <param name="id">费用单主键</param>
    /// <returns>提交结果</returns>
    [TaktPermission("accounting:financial:expense:submit", "提交费用单审批")]
    [HttpPost("{id}/submit")]
    public async Task<IActionResult> SubmitExpenseHeaderForApprovalAsync(long id)
    {
        try
        {
            var result = await _expenseService.SubmitExpenseHeaderForApprovalAsync(id);
            return Success(result, "提交成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 撤回费用单审批
    /// </summary>
    /// <param name="id">费用单主键</param>
    /// <returns>撤回结果</returns>
    [TaktPermission("accounting:financial:expense:withdraw", "撤回费用单审批")]
    [HttpPost("{id}/withdraw")]
    public async Task<IActionResult> WithdrawExpenseHeaderAsync(long id)
    {
        try
        {
            var result = await _expenseService.WithdrawExpenseHeaderAsync(id);
            return Success(result, "已撤回为草稿");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
