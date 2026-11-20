// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktSourceEcHeadersController.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：设变来源主控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.EngineeringChange;
using Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 设变来源主控制器
/// 提供设变来源主的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "设变来源主")]
public class TaktSourceEcHeadersController : TaktControllerBase
{
    private readonly ITaktSourceEcHeaderService _sourceEcHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="sourceEcHeaderService">设变来源主服务</param>
    public TaktSourceEcHeadersController(ITaktSourceEcHeaderService sourceEcHeaderService)
    {
        _sourceEcHeaderService = sourceEcHeaderService;
    }

    /// <summary>
    /// 获取设变来源主列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:list", "设变来源主列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetSourceEcHeaderListAsync([FromQuery] TaktSourceEcHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _sourceEcHeaderService.GetSourceEcHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取设变来源主
    /// </summary>
    /// <param name="id">设变来源主ID</param>
    /// <returns>设变来源主DTO</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:query", "设变来源主详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetSourceEcHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _sourceEcHeaderService.GetSourceEcHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("设变来源主不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取设变来源主选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:query", "设变来源主选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetSourceEcHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _sourceEcHeaderService.GetSourceEcHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建设变来源主
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>设变来源主DTO</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:create", "创建设变来源主")]
    [HttpPost]
    public async Task<IActionResult> CreateSourceEcHeaderAsync([FromBody] TaktSourceEcHeaderCreateDto dto)
    {
        try
        {
            var result = await _sourceEcHeaderService.CreateSourceEcHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新设变来源主
    /// </summary>
    /// <param name="id">设变来源主ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>设变来源主DTO</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:update", "更新设变来源主")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSourceEcHeaderAsync(long id, [FromBody] TaktSourceEcHeaderUpdateDto dto)
    {
        try
        {
            var result = await _sourceEcHeaderService.UpdateSourceEcHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除设变来源主
    /// </summary>
    /// <param name="id">设变来源主ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:delete", "删除设变来源主")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSourceEcHeaderByIdAsync(long id)
    {
        try
        {
            await _sourceEcHeaderService.DeleteSourceEcHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除设变来源主
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:delete", "批量删除设变来源主")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteSourceEcHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _sourceEcHeaderService.DeleteSourceEcHeaderBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新设变来源主状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>设变来源主DTO</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:update", "更新设变来源主状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateSourceEcHeaderStatusAsync([FromBody] TaktSourceEcHeaderStatusDto dto)
    {
        try
        {
            var result = await _sourceEcHeaderService.UpdateSourceEcHeaderStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:import", "获取设变来源主导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetSourceEcHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _sourceEcHeaderService.GetSourceEcHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入设变来源主
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:import", "导入设变来源主")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportSourceEcHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _sourceEcHeaderService.ImportSourceEcHeaderAsync(stream, sheetName);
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
    /// 导出设变来源主
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:engineering:change:source:ec:export", "导出设变来源主")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportSourceEcHeaderAsync([FromQuery] TaktSourceEcHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _sourceEcHeaderService.ExportSourceEcHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
