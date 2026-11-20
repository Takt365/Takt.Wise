// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Maintenance
// 文件名称：TaktMaintenanceTicketLaborsController.cs
// 创建时间：2026-07-09
// 创建人：Takt365(Cursor AI)
// 功能描述：维护工单报工控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Maintenance;
using Takt.Application.Services.Logistics.Maintenance;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Maintenance;

/// <summary>
/// 维护工单报工控制器
/// 提供维护工单报工的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "维护工单报工")]
public class TaktMaintenanceTicketLaborsController : TaktControllerBase
{
    private readonly ITaktMaintenanceTicketLaborService _maintenanceTicketLaborService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="maintenanceTicketLaborService">维护工单报工服务</param>
    public TaktMaintenanceTicketLaborsController(ITaktMaintenanceTicketLaborService maintenanceTicketLaborService)
    {
        _maintenanceTicketLaborService = maintenanceTicketLaborService;
    }

    /// <summary>
    /// 获取维护工单报工列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:maintenance:equipment:list", "维护工单报工列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMaintenanceTicketLaborListAsync([FromQuery] TaktMaintenanceTicketLaborQueryDto queryDto)
    {
        try
        {
            var result = await _maintenanceTicketLaborService.GetMaintenanceTicketLaborListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取维护工单报工
    /// </summary>
    /// <param name="id">维护工单报工ID</param>
    /// <returns>维护工单报工DTO</returns>
    [TaktPermission("logistics:maintenance:equipment:query", "维护工单报工详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMaintenanceTicketLaborByIdAsync(long id)
    {
        try
        {
            var result = await _maintenanceTicketLaborService.GetMaintenanceTicketLaborByIdAsync(id);
            if (result == null)
            {
                return NotFound("维护工单报工不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取维护工单报工选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:maintenance:equipment:query", "维护工单报工选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMaintenanceTicketLaborOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _maintenanceTicketLaborService.GetMaintenanceTicketLaborOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建维护工单报工
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>维护工单报工DTO</returns>
    [TaktPermission("logistics:maintenance:equipment:create", "创建维护工单报工")]
    [HttpPost]
    public async Task<IActionResult> CreateMaintenanceTicketLaborAsync([FromBody] TaktMaintenanceTicketLaborCreateDto dto)
    {
        try
        {
            var result = await _maintenanceTicketLaborService.CreateMaintenanceTicketLaborAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新维护工单报工
    /// </summary>
    /// <param name="id">维护工单报工ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>维护工单报工DTO</returns>
    [TaktPermission("logistics:maintenance:equipment:update", "更新维护工单报工")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMaintenanceTicketLaborAsync(long id, [FromBody] TaktMaintenanceTicketLaborUpdateDto dto)
    {
        try
        {
            var result = await _maintenanceTicketLaborService.UpdateMaintenanceTicketLaborAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除维护工单报工
    /// </summary>
    /// <param name="id">维护工单报工ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:maintenance:equipment:delete", "删除维护工单报工")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaintenanceTicketLaborByIdAsync(long id)
    {
        try
        {
            await _maintenanceTicketLaborService.DeleteMaintenanceTicketLaborByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除维护工单报工
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:maintenance:equipment:delete", "批量删除维护工单报工")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMaintenanceTicketLaborBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _maintenanceTicketLaborService.DeleteMaintenanceTicketLaborBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新维护工单报工状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>维护工单报工DTO</returns>
    [TaktPermission("logistics:maintenance:equipment:update", "更新维护工单报工状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMaintenanceTicketLaborStatusAsync([FromBody] TaktMaintenanceTicketLaborStatusDto dto)
    {
        try
        {
            var result = await _maintenanceTicketLaborService.UpdateMaintenanceTicketLaborStatusAsync(dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新维护工单报工作废状态
    /// </summary>
    /// <param name="dto">作废 DTO</param>
    /// <returns>维护工单报工DTO</returns>
    [TaktPermission("logistics:maintenance:equipment:update", "更新维护工单报工作废状态")]
    [HttpPut("obsolete")]
    public async Task<IActionResult> UpdateMaintenanceTicketLaborObsoleteAsync([FromBody] TaktMaintenanceTicketLaborObsoleteDto dto)
    {
        try
        {
            var result = await _maintenanceTicketLaborService.UpdateMaintenanceTicketLaborObsoleteAsync(dto);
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
    [TaktPermission("logistics:maintenance:equipment:import", "获取维护工单报工导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMaintenanceTicketLaborTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _maintenanceTicketLaborService.GetMaintenanceTicketLaborTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入维护工单报工
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:maintenance:equipment:import", "导入维护工单报工")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMaintenanceTicketLaborAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _maintenanceTicketLaborService.ImportMaintenanceTicketLaborAsync(stream, sheetName);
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
    /// 导出维护工单报工
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:maintenance:equipment:export", "导出维护工单报工")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMaintenanceTicketLaborAsync([FromQuery] TaktMaintenanceTicketLaborQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _maintenanceTicketLaborService.ExportMaintenanceTicketLaborAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
