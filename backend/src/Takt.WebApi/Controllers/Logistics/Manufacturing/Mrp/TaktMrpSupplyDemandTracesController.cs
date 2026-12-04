// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpSupplyDemandTracesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP供需追溯控制器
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
/// MRP供需追溯控制器
/// 提供MRP供需追溯的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MRP供需追溯")]
public class TaktMrpSupplyDemandTracesController : TaktControllerBase
{
    private readonly ITaktMrpSupplyDemandTraceService _mrpSupplyDemandTraceService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mrpSupplyDemandTraceService">MRP供需追溯服务</param>
    public TaktMrpSupplyDemandTracesController(ITaktMrpSupplyDemandTraceService mrpSupplyDemandTraceService)
    {
        _mrpSupplyDemandTraceService = mrpSupplyDemandTraceService;
    }

    /// <summary>
    /// 获取MRP供需追溯列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:list", "MRP供需追溯列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMrpSupplyDemandTraceListAsync([FromQuery] TaktMrpSupplyDemandTraceQueryDto queryDto)
    {
        try
        {
            var result = await _mrpSupplyDemandTraceService.GetMrpSupplyDemandTraceListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <returns>MRP供需追溯DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:query", "MRP供需追溯详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMrpSupplyDemandTraceByIdAsync(long id)
    {
        try
        {
            var result = await _mrpSupplyDemandTraceService.GetMrpSupplyDemandTraceByIdAsync(id);
            if (result == null)
            {
                return NotFound("MRP供需追溯不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MRP供需追溯选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:query", "MRP供需追溯选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMrpSupplyDemandTraceOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mrpSupplyDemandTraceService.GetMrpSupplyDemandTraceOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MRP供需追溯
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MRP供需追溯DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:create", "创建MRP供需追溯")]
    [HttpPost]
    public async Task<IActionResult> CreateMrpSupplyDemandTraceAsync([FromBody] TaktMrpSupplyDemandTraceCreateDto dto)
    {
        try
        {
            var result = await _mrpSupplyDemandTraceService.CreateMrpSupplyDemandTraceAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MRP供需追溯DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:update", "更新MRP供需追溯")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMrpSupplyDemandTraceAsync(long id, [FromBody] TaktMrpSupplyDemandTraceUpdateDto dto)
    {
        try
        {
            var result = await _mrpSupplyDemandTraceService.UpdateMrpSupplyDemandTraceAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:delete", "删除MRP供需追溯")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMrpSupplyDemandTraceByIdAsync(long id)
    {
        try
        {
            await _mrpSupplyDemandTraceService.DeleteMrpSupplyDemandTraceByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MRP供需追溯
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:delete", "批量删除MRP供需追溯")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMrpSupplyDemandTraceBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mrpSupplyDemandTraceService.DeleteMrpSupplyDemandTraceBatchAsync(ids);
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
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:import", "获取MRP供需追溯导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMrpSupplyDemandTraceTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mrpSupplyDemandTraceService.GetMrpSupplyDemandTraceTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MRP供需追溯
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:import", "导入MRP供需追溯")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMrpSupplyDemandTraceAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mrpSupplyDemandTraceService.ImportMrpSupplyDemandTraceAsync(stream, sheetName);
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
    /// 导出MRP供需追溯
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mrp:supply:demand:trace:export", "导出MRP供需追溯")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMrpSupplyDemandTraceAsync([FromQuery] TaktMrpSupplyDemandTraceQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mrpSupplyDemandTraceService.ExportMrpSupplyDemandTraceAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
