// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsPeriodSchemesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS周期方案控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Mps;
using Takt.Application.Services.Logistics.Manufacturing.Mps;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Mps;

/// <summary>
/// MPS周期方案控制器
/// 提供MPS周期方案的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MPS周期方案")]
public class TaktMpsPeriodSchemesController : TaktControllerBase
{
    private readonly ITaktMpsPeriodSchemeService _mpsPeriodSchemeService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsPeriodSchemeService">MPS周期方案服务</param>
    public TaktMpsPeriodSchemesController(ITaktMpsPeriodSchemeService mpsPeriodSchemeService)
    {
        _mpsPeriodSchemeService = mpsPeriodSchemeService;
    }

    /// <summary>
    /// 获取MPS周期方案列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:list", "MPS周期方案列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMpsPeriodSchemeListAsync([FromQuery] TaktMpsPeriodSchemeQueryDto queryDto)
    {
        try
        {
            var result = await _mpsPeriodSchemeService.GetMpsPeriodSchemeListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MPS周期方案
    /// </summary>
    /// <param name="id">MPS周期方案ID</param>
    /// <returns>MPS周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:query", "MPS周期方案详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMpsPeriodSchemeByIdAsync(long id)
    {
        try
        {
            var result = await _mpsPeriodSchemeService.GetMpsPeriodSchemeByIdAsync(id);
            if (result == null)
            {
                return NotFound("MPS周期方案不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MPS周期方案选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:query", "MPS周期方案选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMpsPeriodSchemeOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mpsPeriodSchemeService.GetMpsPeriodSchemeOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MPS周期方案
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MPS周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:create", "创建MPS周期方案")]
    [HttpPost]
    public async Task<IActionResult> CreateMpsPeriodSchemeAsync([FromBody] TaktMpsPeriodSchemeCreateDto dto)
    {
        try
        {
            var result = await _mpsPeriodSchemeService.CreateMpsPeriodSchemeAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS周期方案
    /// </summary>
    /// <param name="id">MPS周期方案ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MPS周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:update", "更新MPS周期方案")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMpsPeriodSchemeAsync(long id, [FromBody] TaktMpsPeriodSchemeUpdateDto dto)
    {
        try
        {
            var result = await _mpsPeriodSchemeService.UpdateMpsPeriodSchemeAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MPS周期方案
    /// </summary>
    /// <param name="id">MPS周期方案ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:delete", "删除MPS周期方案")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMpsPeriodSchemeByIdAsync(long id)
    {
        try
        {
            await _mpsPeriodSchemeService.DeleteMpsPeriodSchemeByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MPS周期方案
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:delete", "批量删除MPS周期方案")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMpsPeriodSchemeBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mpsPeriodSchemeService.DeleteMpsPeriodSchemeBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS周期方案状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MPS周期方案DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:update", "更新MPS周期方案状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMpsPeriodSchemeStatusAsync([FromBody] TaktMpsPeriodSchemeStatusDto dto)
    {
        try
        {
            var result = await _mpsPeriodSchemeService.UpdateMpsPeriodSchemeStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mps:period:scheme:import", "获取MPS周期方案导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMpsPeriodSchemeTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mpsPeriodSchemeService.GetMpsPeriodSchemeTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MPS周期方案
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:import", "导入MPS周期方案")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMpsPeriodSchemeAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mpsPeriodSchemeService.ImportMpsPeriodSchemeAsync(stream, sheetName);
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
    /// 导出MPS周期方案
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mps:period:scheme:export", "导出MPS周期方案")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMpsPeriodSchemeAsync([FromQuery] TaktMpsPeriodSchemeQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mpsPeriodSchemeService.ExportMpsPeriodSchemeAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
