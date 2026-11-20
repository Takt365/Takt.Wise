// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Foundation
// 文件名称：TaktDictHeadersController.cs
// 创建时间：2026-06-02
// 创建人：Takt365(Cursor AI)
// 功能描述：字典类型控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Foundation;
using Takt.Application.Services.Foundation;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Foundation;

/// <summary>
/// 字典类型控制器
/// 提供字典类型的 REST API
/// </summary>
[ApiModule(8, "基础设置")]
[Route("api/[controller]", Name = "字典类型")]
public class TaktDictHeadersController : TaktControllerBase
{
    private readonly ITaktDictHeaderService _dictHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dictHeaderService">字典类型服务</param>
    public TaktDictHeadersController(ITaktDictHeaderService dictHeaderService)
    {
        _dictHeaderService = dictHeaderService;
    }

    /// <summary>
    /// 获取字典类型列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("foundation:dict:list", "字典类型列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetDictHeaderListAsync([FromQuery] TaktDictHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _dictHeaderService.GetDictHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取字典类型
    /// </summary>
    /// <param name="id">字典类型ID</param>
    /// <returns>字典类型DTO</returns>
    [TaktPermission("foundation:dict:query", "字典类型详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDictHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _dictHeaderService.GetDictHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("字典类型不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取字典类型选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("foundation:dict:query", "字典类型选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetDictHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _dictHeaderService.GetDictHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建字典类型
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>字典类型DTO</returns>
    [TaktPermission("foundation:dict:create", "创建字典类型")]
    [HttpPost]
    public async Task<IActionResult> CreateDictHeaderAsync([FromBody] TaktDictHeaderCreateDto dto)
    {
        try
        {
            var result = await _dictHeaderService.CreateDictHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新字典类型
    /// </summary>
    /// <param name="id">字典类型ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>字典类型DTO</returns>
    [TaktPermission("foundation:dict:update", "更新字典类型")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDictHeaderAsync(long id, [FromBody] TaktDictHeaderUpdateDto dto)
    {
        try
        {
            var result = await _dictHeaderService.UpdateDictHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除字典类型
    /// </summary>
    /// <param name="id">字典类型ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("foundation:dict:delete", "删除字典类型")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDictHeaderByIdAsync(long id)
    {
        try
        {
            await _dictHeaderService.DeleteDictHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除字典类型
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("foundation:dict:delete", "批量删除字典类型")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteDictHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _dictHeaderService.DeleteDictHeaderBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新字典类型状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>字典类型DTO</returns>
    [TaktPermission("foundation:dict:update", "更新字典类型状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateDictHeaderStatusAsync([FromBody] TaktDictHeaderStatusDto dto)
    {
        try
        {
            var result = await _dictHeaderService.UpdateDictHeaderStatusAsync(dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新字典类型内置
    /// </summary>
    /// <param name="dto">内置 DTO</param>
    /// <returns>字典类型DTO</returns>
    [TaktPermission("foundation:dict:update", "更新字典类型内置")]
    [HttpPut("built-in")]
    public async Task<IActionResult> UpdateDictHeaderBuiltInAsync([FromBody] TaktDictHeaderBuiltInDto dto)
    {
        try
        {
            var result = await _dictHeaderService.UpdateDictHeaderBuiltInAsync(dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新字典类型排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>字典类型DTO</returns>
    [TaktPermission("foundation:dict:update", "更新字典类型排序")]
    [HttpPut("sort")]
    public async Task<IActionResult> UpdateDictHeaderSortAsync([FromBody] TaktDictHeaderSortDto dto)
    {
        try
        {
            var result = await _dictHeaderService.UpdateDictHeaderSortAsync(dto);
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
    [TaktPermission("foundation:dict:import", "获取字典类型导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetDictHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _dictHeaderService.GetDictHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入字典类型
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("foundation:dict:import", "导入字典类型")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportDictHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _dictHeaderService.ImportDictHeaderAsync(stream, sheetName);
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
    /// 导出字典类型
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("foundation:dict:export", "导出字典类型")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportDictHeaderAsync([FromQuery] TaktDictHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _dictHeaderService.ExportDictHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
