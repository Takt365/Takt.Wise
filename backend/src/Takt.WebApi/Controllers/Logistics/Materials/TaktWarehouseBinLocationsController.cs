// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Materials
// 文件名称：TaktWarehouseBinLocationsController.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：仓库库位控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Application.Services.Logistics.Materials;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Materials;

/// <summary>
/// 仓库库位控制器
/// 提供仓库库位的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "仓库库位")]
public class TaktWarehouseBinLocationsController : TaktControllerBase
{
    private readonly ITaktWarehouseBinLocationService _warehouseBinLocationService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="warehouseBinLocationService">仓库库位服务</param>
    public TaktWarehouseBinLocationsController(ITaktWarehouseBinLocationService warehouseBinLocationService)
    {
        _warehouseBinLocationService = warehouseBinLocationService;
    }

    /// <summary>
    /// 获取仓库库位列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:materials:warehouse:list", "仓库库位列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetWarehouseBinLocationListAsync([FromQuery] TaktWarehouseBinLocationQueryDto queryDto)
    {
        try
        {
            var result = await _warehouseBinLocationService.GetWarehouseBinLocationListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <returns>仓库库位DTO</returns>
    [TaktPermission("logistics:materials:warehouse:query", "仓库库位详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetWarehouseBinLocationByIdAsync(long id)
    {
        try
        {
            var result = await _warehouseBinLocationService.GetWarehouseBinLocationByIdAsync(id);
            if (result == null)
            {
                return NotFound("仓库库位不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取仓库库位选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:materials:warehouse:query", "仓库库位选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetWarehouseBinLocationOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _warehouseBinLocationService.GetWarehouseBinLocationOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建仓库库位
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>仓库库位DTO</returns>
    [TaktPermission("logistics:materials:warehouse:create", "创建仓库库位")]
    [HttpPost]
    public async Task<IActionResult> CreateWarehouseBinLocationAsync([FromBody] TaktWarehouseBinLocationCreateDto dto)
    {
        try
        {
            var result = await _warehouseBinLocationService.CreateWarehouseBinLocationAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>仓库库位DTO</returns>
    [TaktPermission("logistics:materials:warehouse:update", "更新仓库库位")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateWarehouseBinLocationAsync(long id, [FromBody] TaktWarehouseBinLocationUpdateDto dto)
    {
        try
        {
            var result = await _warehouseBinLocationService.UpdateWarehouseBinLocationAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:materials:warehouse:delete", "删除仓库库位")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWarehouseBinLocationByIdAsync(long id)
    {
        try
        {
            await _warehouseBinLocationService.DeleteWarehouseBinLocationByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除仓库库位
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:materials:warehouse:delete", "批量删除仓库库位")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteWarehouseBinLocationBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _warehouseBinLocationService.DeleteWarehouseBinLocationBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新仓库库位作废状态
    /// </summary>
    /// <param name="dto">作废 DTO</param>
    /// <returns>仓库库位DTO</returns>
    [TaktPermission("logistics:materials:warehouse:update", "更新仓库库位作废状态")]
    [HttpPut("obsolete")]
    public async Task<IActionResult> UpdateWarehouseBinLocationObsoleteAsync([FromBody] TaktWarehouseBinLocationObsoleteDto dto)
    {
        try
        {
            var result = await _warehouseBinLocationService.UpdateWarehouseBinLocationObsoleteAsync(dto);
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
    [TaktPermission("logistics:materials:warehouse:import", "获取仓库库位导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetWarehouseBinLocationTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _warehouseBinLocationService.GetWarehouseBinLocationTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入仓库库位
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:materials:warehouse:import", "导入仓库库位")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportWarehouseBinLocationAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _warehouseBinLocationService.ImportWarehouseBinLocationAsync(stream, sheetName);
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
    /// 导出仓库库位
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:materials:warehouse:export", "导出仓库库位")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportWarehouseBinLocationAsync([FromQuery] TaktWarehouseBinLocationQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _warehouseBinLocationService.ExportWarehouseBinLocationAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
