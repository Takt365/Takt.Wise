// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpHistoriesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP历史记录控制器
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
/// MRP历史记录控制器
/// 提供MRP历史记录的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MRP历史记录")]
public class TaktMrpHistoriesController : TaktControllerBase
{
    private readonly ITaktMrpHistoryService _mrpHistoryService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mrpHistoryService">MRP历史记录服务</param>
    public TaktMrpHistoriesController(ITaktMrpHistoryService mrpHistoryService)
    {
        _mrpHistoryService = mrpHistoryService;
    }

    /// <summary>
    /// 获取MRP历史记录列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:list", "MRP历史记录列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMrpHistoryListAsync([FromQuery] TaktMrpHistoryQueryDto queryDto)
    {
        try
        {
            var result = await _mrpHistoryService.GetMrpHistoryListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MRP历史记录
    /// </summary>
    /// <param name="id">MRP历史记录ID</param>
    /// <returns>MRP历史记录DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:query", "MRP历史记录详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMrpHistoryByIdAsync(long id)
    {
        try
        {
            var result = await _mrpHistoryService.GetMrpHistoryByIdAsync(id);
            if (result == null)
            {
                return NotFound("MRP历史记录不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MRP历史记录选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:query", "MRP历史记录选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMrpHistoryOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mrpHistoryService.GetMrpHistoryOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MRP历史记录
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MRP历史记录DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:create", "创建MRP历史记录")]
    [HttpPost]
    public async Task<IActionResult> CreateMrpHistoryAsync([FromBody] TaktMrpHistoryCreateDto dto)
    {
        try
        {
            var result = await _mrpHistoryService.CreateMrpHistoryAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MRP历史记录
    /// </summary>
    /// <param name="id">MRP历史记录ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MRP历史记录DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:update", "更新MRP历史记录")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMrpHistoryAsync(long id, [FromBody] TaktMrpHistoryUpdateDto dto)
    {
        try
        {
            var result = await _mrpHistoryService.UpdateMrpHistoryAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MRP历史记录
    /// </summary>
    /// <param name="id">MRP历史记录ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:delete", "删除MRP历史记录")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMrpHistoryByIdAsync(long id)
    {
        try
        {
            await _mrpHistoryService.DeleteMrpHistoryByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MRP历史记录
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:delete", "批量删除MRP历史记录")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMrpHistoryBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mrpHistoryService.DeleteMrpHistoryBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MRP历史记录状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MRP历史记录DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:update", "更新MRP历史记录状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMrpHistoryStatusAsync([FromBody] TaktMrpHistoryStatusDto dto)
    {
        try
        {
            var result = await _mrpHistoryService.UpdateMrpHistoryStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mrp:history:import", "获取MRP历史记录导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMrpHistoryTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mrpHistoryService.GetMrpHistoryTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MRP历史记录
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:import", "导入MRP历史记录")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMrpHistoryAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mrpHistoryService.ImportMrpHistoryAsync(stream, sheetName);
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
    /// 导出MRP历史记录
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mrp:history:export", "导出MRP历史记录")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMrpHistoryAsync([FromQuery] TaktMrpHistoryQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mrpHistoryService.ExportMrpHistoryAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
