// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Accounting.Controlling
// 文件名称：TaktMaterialCostsController.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：材料费控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Accounting.Controlling;
using Takt.Application.Services.Accounting.Controlling;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Accounting.Controlling;

/// <summary>
/// 材料费控制器
/// 提供材料费的 REST API
/// </summary>
[ApiModule(3, "管控会计")]
[Route("api/[controller]", Name = "材料费")]
public class TaktMaterialCostsController : TaktControllerBase
{
    private readonly ITaktMaterialCostService _materialCostService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialCostService">材料费服务</param>
    public TaktMaterialCostsController(ITaktMaterialCostService materialCostService)
    {
        _materialCostService = materialCostService;
    }

    /// <summary>
    /// 获取材料费列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("accounting:controlling:material:cost:list", "材料费列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMaterialCostListAsync([FromQuery] TaktMaterialCostQueryDto queryDto)
    {
        try
        {
            var result = await _materialCostService.GetMaterialCostListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <returns>材料费DTO</returns>
    [TaktPermission("accounting:controlling:material:cost:query", "材料费详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMaterialCostByIdAsync(long id)
    {
        try
        {
            var result = await _materialCostService.GetMaterialCostByIdAsync(id);
            if (result == null)
            {
                return NotFound("材料费不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取材料费选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("accounting:controlling:material:cost:query", "材料费选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMaterialCostOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _materialCostService.GetMaterialCostOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建材料费
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>材料费DTO</returns>
    [TaktPermission("accounting:controlling:material:cost:create", "创建材料费")]
    [HttpPost]
    public async Task<IActionResult> CreateMaterialCostAsync([FromBody] TaktMaterialCostCreateDto dto)
    {
        try
        {
            var result = await _materialCostService.CreateMaterialCostAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>材料费DTO</returns>
    [TaktPermission("accounting:controlling:material:cost:update", "更新材料费")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMaterialCostAsync(long id, [FromBody] TaktMaterialCostUpdateDto dto)
    {
        try
        {
            var result = await _materialCostService.UpdateMaterialCostAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:controlling:material:cost:delete", "删除材料费")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaterialCostByIdAsync(long id)
    {
        try
        {
            await _materialCostService.DeleteMaterialCostByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除材料费
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:controlling:material:cost:delete", "批量删除材料费")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMaterialCostBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _materialCostService.DeleteMaterialCostBatchAsync(ids);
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
    [TaktPermission("accounting:controlling:material:cost:import", "获取材料费导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMaterialCostTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _materialCostService.GetMaterialCostTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入材料费
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("accounting:controlling:material:cost:import", "导入材料费")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMaterialCostAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _materialCostService.ImportMaterialCostAsync(stream, sheetName);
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
    /// 导出材料费
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("accounting:controlling:material:cost:export", "导出材料费")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMaterialCostAsync([FromQuery] TaktMaterialCostQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _materialCostService.ExportMaterialCostAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
