// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRoughCutCapacitiesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS粗能力计划控制器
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
/// MPS粗能力计划控制器
/// 提供MPS粗能力计划的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MPS粗能力计划")]
public class TaktMpsRoughCutCapacitiesController : TaktControllerBase
{
    private readonly ITaktMpsRoughCutCapacityService _mpsRoughCutCapacityService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsRoughCutCapacityService">MPS粗能力计划服务</param>
    public TaktMpsRoughCutCapacitiesController(ITaktMpsRoughCutCapacityService mpsRoughCutCapacityService)
    {
        _mpsRoughCutCapacityService = mpsRoughCutCapacityService;
    }

    /// <summary>
    /// 获取MPS粗能力计划列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:list", "MPS粗能力计划列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMpsRoughCutCapacityListAsync([FromQuery] TaktMpsRoughCutCapacityQueryDto queryDto)
    {
        try
        {
            var result = await _mpsRoughCutCapacityService.GetMpsRoughCutCapacityListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MPS粗能力计划
    /// </summary>
    /// <param name="id">MPS粗能力计划ID</param>
    /// <returns>MPS粗能力计划DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:query", "MPS粗能力计划详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMpsRoughCutCapacityByIdAsync(long id)
    {
        try
        {
            var result = await _mpsRoughCutCapacityService.GetMpsRoughCutCapacityByIdAsync(id);
            if (result == null)
            {
                return NotFound("MPS粗能力计划不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MPS粗能力计划选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:query", "MPS粗能力计划选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMpsRoughCutCapacityOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mpsRoughCutCapacityService.GetMpsRoughCutCapacityOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MPS粗能力计划
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MPS粗能力计划DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:create", "创建MPS粗能力计划")]
    [HttpPost]
    public async Task<IActionResult> CreateMpsRoughCutCapacityAsync([FromBody] TaktMpsRoughCutCapacityCreateDto dto)
    {
        try
        {
            var result = await _mpsRoughCutCapacityService.CreateMpsRoughCutCapacityAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS粗能力计划
    /// </summary>
    /// <param name="id">MPS粗能力计划ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MPS粗能力计划DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:update", "更新MPS粗能力计划")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMpsRoughCutCapacityAsync(long id, [FromBody] TaktMpsRoughCutCapacityUpdateDto dto)
    {
        try
        {
            var result = await _mpsRoughCutCapacityService.UpdateMpsRoughCutCapacityAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MPS粗能力计划
    /// </summary>
    /// <param name="id">MPS粗能力计划ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:delete", "删除MPS粗能力计划")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMpsRoughCutCapacityByIdAsync(long id)
    {
        try
        {
            await _mpsRoughCutCapacityService.DeleteMpsRoughCutCapacityByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MPS粗能力计划
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:delete", "批量删除MPS粗能力计划")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMpsRoughCutCapacityBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mpsRoughCutCapacityService.DeleteMpsRoughCutCapacityBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS粗能力计划状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MPS粗能力计划DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:update", "更新MPS粗能力计划状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMpsRoughCutCapacityStatusAsync([FromBody] TaktMpsRoughCutCapacityStatusDto dto)
    {
        try
        {
            var result = await _mpsRoughCutCapacityService.UpdateMpsRoughCutCapacityStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:import", "获取MPS粗能力计划导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMpsRoughCutCapacityTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mpsRoughCutCapacityService.GetMpsRoughCutCapacityTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MPS粗能力计划
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:import", "导入MPS粗能力计划")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMpsRoughCutCapacityAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mpsRoughCutCapacityService.ImportMpsRoughCutCapacityAsync(stream, sheetName);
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
    /// 导出MPS粗能力计划
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mps:rough:cut:capacity:export", "导出MPS粗能力计划")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMpsRoughCutCapacityAsync([FromQuery] TaktMpsRoughCutCapacityQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mpsRoughCutCapacityService.ExportMpsRoughCutCapacityAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
