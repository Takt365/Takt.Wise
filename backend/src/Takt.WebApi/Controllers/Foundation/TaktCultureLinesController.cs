// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Foundation
// 文件名称：TaktCultureLinesController.cs
// 创建时间：2026-08-12
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Foundation;
using Takt.Application.Services.Foundation;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Foundation;

/// <summary>
/// 翻译控制器
/// 提供翻译的 REST API
/// </summary>
[ApiModule(8, "基础设置")]
[Route("api/[controller]", Name = "翻译")]
public class TaktCultureLinesController : TaktControllerBase
{
    private readonly ITaktCultureLineService _cultureLineService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="cultureLineService">翻译服务</param>
    public TaktCultureLinesController(ITaktCultureLineService cultureLineService)
    {
        _cultureLineService = cultureLineService;
    }

    /// <summary>
    /// 获取指定文化下的前端动态翻译键值（登录页/SPA 合并 vue-i18n，允许匿名）
    /// </summary>
    /// <param name="cultureCode">区域文化编码（BCP47，如 zh-CN）</param>
    /// <returns>扁平 messages 包</returns>
    [AllowAnonymous]
    [HttpGet("messages")]
    public async Task<IActionResult> GetCultureLineMessagesAsync([FromQuery] string cultureCode)
    {
        try
        {
            var result = await _cultureLineService.GetCultureLineMessagesAsync(cultureCode);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取翻译列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("foundation:i18n:list", "翻译列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetCultureLineListAsync([FromQuery] TaktCultureLineQueryDto queryDto)
    {
        try
        {
            var result = await _cultureLineService.GetCultureLineListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取翻译
    /// </summary>
    /// <param name="id">翻译ID</param>
    /// <returns>翻译DTO</returns>
    [TaktPermission("foundation:i18n:query", "翻译详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCultureLineByIdAsync(long id)
    {
        try
        {
            var result = await _cultureLineService.GetCultureLineByIdAsync(id);
            if (result == null)
            {
                return NotFound("翻译不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取翻译选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("foundation:i18n:query", "翻译选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetCultureLineOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _cultureLineService.GetCultureLineOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建翻译
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>翻译DTO</returns>
    [TaktPermission("foundation:i18n:create", "创建翻译")]
    [HttpPost]
    public async Task<IActionResult> CreateCultureLineAsync([FromBody] TaktCultureLineCreateDto dto)
    {
        try
        {
            var result = await _cultureLineService.CreateCultureLineAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新翻译
    /// </summary>
    /// <param name="id">翻译ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>翻译DTO</returns>
    [TaktPermission("foundation:i18n:update", "更新翻译")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCultureLineAsync(long id, [FromBody] TaktCultureLineUpdateDto dto)
    {
        try
        {
            var result = await _cultureLineService.UpdateCultureLineAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除翻译
    /// </summary>
    /// <param name="id">翻译ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("foundation:i18n:delete", "删除翻译")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCultureLineByIdAsync(long id)
    {
        try
        {
            await _cultureLineService.DeleteCultureLineByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除翻译
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("foundation:i18n:delete", "批量删除翻译")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteCultureLineBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _cultureLineService.DeleteCultureLineBatchAsync(ids);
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
    [TaktPermission("foundation:i18n:import", "获取翻译导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetCultureLineTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _cultureLineService.GetCultureLineTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入翻译
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("foundation:i18n:import", "导入翻译")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportCultureLineAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _cultureLineService.ImportCultureLineAsync(stream, sheetName);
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
    /// 导出翻译
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("foundation:i18n:export", "导出翻译")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportCultureLineAsync([FromQuery] TaktCultureLineQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _cultureLineService.ExportCultureLineAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取翻译转置列表（分页）
    /// </summary>
    [TaktPermission("foundation:i18n:query", "查询翻译转置列表")]
    [HttpGet("transposed")]
    public async Task<IActionResult> GetCultureLineTransposedListAsync([FromQuery] TaktCultureLineTransposedQueryDto queryDto)
    {
        try
        {
            var result = await _cultureLineService.GetCultureLineTransposedListAsync(queryDto);
            return Success(result);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量保存翻译转置数据
    /// </summary>
    [TaktPermission("foundation:i18n:edit", "保存翻译转置数据")]
    [HttpPost("transposed/batch")]
    public async Task<IActionResult> SaveCultureLineTransposedBatchAsync([FromBody] TaktCultureLineTransposedBatchDto dto)
    {
        try
        {
            var count = await _cultureLineService.SaveCultureLineTransposedBatchAsync(dto);
            return Success(count, $"已保存 {count} 条");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
