// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Code.Generator
// 文件名称：TaktGenLinesController.cs
// 创建时间：2026-08-12
// 创建人：Takt365(Cursor AI)
// 功能描述：代码生成数据表列配置控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Code.Generator;
using Takt.Application.Services.Code.Generator;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Code.Generator;

/// <summary>
/// 代码生成数据表列配置控制器
/// 提供代码生成数据表列配置的 REST API
/// </summary>
[ApiModule(7, "代码管理")]
[Route("api/[controller]", Name = "代码生成数据表列配置")]
public class TaktGenLinesController : TaktControllerBase
{
    private readonly ITaktGenLineService _genLineService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="genLineService">代码生成数据表列配置服务</param>
    public TaktGenLinesController(ITaktGenLineService genLineService)
    {
        _genLineService = genLineService;
    }

    /// <summary>
    /// 获取代码生成数据表列配置列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("code:generator:gen:header:list", "代码生成数据表列配置列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetGenLineListAsync([FromQuery] TaktGenLineQueryDto queryDto)
    {
        try
        {
            var result = await _genLineService.GetGenLineListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取代码生成数据表列配置
    /// </summary>
    /// <param name="id">代码生成数据表列配置ID</param>
    /// <returns>代码生成数据表列配置DTO</returns>
    [TaktPermission("code:generator:gen:header:query", "代码生成数据表列配置详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetGenLineByIdAsync(long id)
    {
        try
        {
            var result = await _genLineService.GetGenLineByIdAsync(id);
            if (result == null)
            {
                return NotFound("代码生成数据表列配置不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取代码生成字段配置选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("code:generator:gen:header:query", "代码生成数据表列配置选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetGenLineOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _genLineService.GetGenLineOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建代码生成数据表列配置
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>代码生成数据表列配置DTO</returns>
    [TaktPermission("code:generator:gen:header:create", "创建代码生成数据表列配置")]
    [HttpPost]
    public async Task<IActionResult> CreateGenLineAsync([FromBody] TaktGenLineCreateDto dto)
    {
        try
        {
            var result = await _genLineService.CreateGenLineAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新代码生成数据表列配置
    /// </summary>
    /// <param name="id">代码生成数据表列配置ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>代码生成数据表列配置DTO</returns>
    [TaktPermission("code:generator:gen:header:update", "更新代码生成数据表列配置")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGenLineAsync(long id, [FromBody] TaktGenLineUpdateDto dto)
    {
        try
        {
            var result = await _genLineService.UpdateGenLineAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除代码生成数据表列配置
    /// </summary>
    /// <param name="id">代码生成数据表列配置ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("code:generator:gen:header:delete", "删除代码生成数据表列配置")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGenLineByIdAsync(long id)
    {
        try
        {
            await _genLineService.DeleteGenLineByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除代码生成数据表列配置
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("code:generator:gen:header:delete", "批量删除代码生成数据表列配置")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteGenLineBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _genLineService.DeleteGenLineBatchAsync(ids);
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
    [TaktPermission("code:generator:gen:header:import", "获取代码生成数据表列配置导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetGenLineTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _genLineService.GetGenLineTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入代码生成数据表列配置
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("code:generator:gen:header:import", "导入代码生成数据表列配置")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportGenLineAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _genLineService.ImportGenLineAsync(stream, sheetName);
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
    /// 导出代码生成数据表列配置
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("code:generator:gen:header:export", "导出代码生成数据表列配置")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportGenLineAsync([FromQuery] TaktGenLineQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _genLineService.ExportGenLineAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
