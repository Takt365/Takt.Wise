// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpPeriodSchemesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP周期方案控制器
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
/// MRP周期方案控制器
/// 提供MRP周期方案的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MRP周期方案")]
public class TaktMrpPeriodSchemesController : TaktControllerBase
{
    private readonly ITaktMrpPeriodSchemeService _mrpPeriodSchemeService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mrpPeriodSchemeService">MRP周期方案服务</param>
    public TaktMrpPeriodSchemesController(ITaktMrpPeriodSchemeService mrpPeriodSchemeService)
    {
        _mrpPeriodSchemeService = mrpPeriodSchemeService;
    }

    /// <summary>
    /// 获取MRP周期方案列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:list", "MRP周期方案列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMrpPeriodSchemeListAsync([FromQuery] TaktMrpPeriodSchemeQueryDto queryDto)
    {
        try
        {
            var result = await _mrpPeriodSchemeService.GetMrpPeriodSchemeListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MRP周期方案
    /// </summary>
    /// <param name="id">MRP周期方案ID</param>
    /// <returns>MRP周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:query", "MRP周期方案详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMrpPeriodSchemeByIdAsync(long id)
    {
        try
        {
            var result = await _mrpPeriodSchemeService.GetMrpPeriodSchemeByIdAsync(id);
            if (result == null)
            {
                return NotFound("MRP周期方案不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MRP周期方案选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:query", "MRP周期方案选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMrpPeriodSchemeOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mrpPeriodSchemeService.GetMrpPeriodSchemeOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MRP周期方案
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MRP周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:create", "创建MRP周期方案")]
    [HttpPost]
    public async Task<IActionResult> CreateMrpPeriodSchemeAsync([FromBody] TaktMrpPeriodSchemeCreateDto dto)
    {
        try
        {
            var result = await _mrpPeriodSchemeService.CreateMrpPeriodSchemeAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MRP周期方案
    /// </summary>
    /// <param name="id">MRP周期方案ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MRP周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:update", "更新MRP周期方案")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMrpPeriodSchemeAsync(long id, [FromBody] TaktMrpPeriodSchemeUpdateDto dto)
    {
        try
        {
            var result = await _mrpPeriodSchemeService.UpdateMrpPeriodSchemeAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MRP周期方案
    /// </summary>
    /// <param name="id">MRP周期方案ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:delete", "删除MRP周期方案")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMrpPeriodSchemeByIdAsync(long id)
    {
        try
        {
            await _mrpPeriodSchemeService.DeleteMrpPeriodSchemeByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MRP周期方案
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:delete", "批量删除MRP周期方案")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMrpPeriodSchemeBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mrpPeriodSchemeService.DeleteMrpPeriodSchemeBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MRP周期方案状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MRP周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:update", "更新MRP周期方案状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMrpPeriodSchemeStatusAsync([FromBody] TaktMrpPeriodSchemeStatusDto dto)
    {
        try
        {
            var result = await _mrpPeriodSchemeService.UpdateMrpPeriodSchemeStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:import", "获取MRP周期方案导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMrpPeriodSchemeTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mrpPeriodSchemeService.GetMrpPeriodSchemeTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MRP周期方案
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:import", "导入MRP周期方案")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMrpPeriodSchemeAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mrpPeriodSchemeService.ImportMrpPeriodSchemeAsync(stream, sheetName);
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
    /// 导出MRP周期方案
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mrp:period:scheme:export", "导出MRP周期方案")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMrpPeriodSchemeAsync([FromQuery] TaktMrpPeriodSchemeQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mrpPeriodSchemeService.ExportMrpPeriodSchemeAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
