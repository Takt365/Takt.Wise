// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.HumanResource.Attendance
// 文件名称：TaktTripHeadersController.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：出差信息控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.HumanResource.Attendance;
using Takt.Application.Services.HumanResource.Attendance;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.HumanResource.Attendance;

/// <summary>
/// 出差信息控制器
/// 提供出差信息的 REST API
/// </summary>
[ApiModule(5, "考勤管理")]
[Route("api/[controller]", Name = "出差信息")]
public class TaktTripHeadersController : TaktControllerBase
{
    private readonly ITaktTripHeaderService _tripHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tripHeaderService">出差信息服务</param>
    public TaktTripHeadersController(ITaktTripHeaderService tripHeaderService)
    {
        _tripHeaderService = tripHeaderService;
    }

    /// <summary>
    /// 获取出差信息列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("human:resource:attendance:trip:list", "出差信息列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetTripHeaderListAsync([FromQuery] TaktTripHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _tripHeaderService.GetTripHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取出差信息
    /// </summary>
    /// <param name="id">出差信息ID</param>
    /// <returns>出差信息DTO</returns>
    [TaktPermission("human:resource:attendance:trip:query", "出差信息详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetTripHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _tripHeaderService.GetTripHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("出差信息不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取出差信息选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("human:resource:attendance:trip:query", "出差信息选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetTripHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _tripHeaderService.GetTripHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建出差信息
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>出差信息DTO</returns>
    [TaktPermission("human:resource:attendance:trip:create", "创建出差信息")]
    [HttpPost]
    public async Task<IActionResult> CreateTripHeaderAsync([FromBody] TaktTripHeaderCreateDto dto)
    {
        try
        {
            var result = await _tripHeaderService.CreateTripHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新出差信息
    /// </summary>
    /// <param name="id">出差信息ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>出差信息DTO</returns>
    [TaktPermission("human:resource:attendance:trip:update", "更新出差信息")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTripHeaderAsync(long id, [FromBody] TaktTripHeaderUpdateDto dto)
    {
        try
        {
            var result = await _tripHeaderService.UpdateTripHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除出差信息
    /// </summary>
    /// <param name="id">出差信息ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:attendance:trip:delete", "删除出差信息")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTripHeaderByIdAsync(long id)
    {
        try
        {
            await _tripHeaderService.DeleteTripHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除出差信息
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:attendance:trip:delete", "批量删除出差信息")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteTripHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _tripHeaderService.DeleteTripHeaderBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新出差信息状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>出差信息DTO</returns>
    [TaktPermission("human:resource:attendance:trip:update", "更新出差信息状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateTripHeaderStatusAsync([FromBody] TaktTripHeaderStatusDto dto)
    {
        try
        {
            var result = await _tripHeaderService.UpdateTripHeaderStatusAsync(dto);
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
    [TaktPermission("human:resource:attendance:trip:import", "获取出差信息导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetTripHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _tripHeaderService.GetTripHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入出差信息
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("human:resource:attendance:trip:import", "导入出差信息")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportTripHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _tripHeaderService.ImportTripHeaderAsync(stream, sheetName);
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
    /// 导出出差信息
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("human:resource:attendance:trip:export", "导出出差信息")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportTripHeaderAsync([FromQuery] TaktTripHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _tripHeaderService.ExportTripHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
