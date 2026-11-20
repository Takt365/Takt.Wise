// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Routine.DocumentCenter
// 文件名称：TaktDocumentRevisionsController.cs
// 创建时间：2026-11-09
// 创建人：Takt365(Cursor AI)
// 功能描述：文管文档修订历史控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Routine.DocumentCenter;
using Takt.Application.Services.Routine.DocumentCenter;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Routine.DocumentCenter;

/// <summary>
/// 文管文档修订历史控制器
/// 提供文管文档修订历史的 REST API
/// </summary>
[ApiModule(2, "日常事务")]
[Route("api/[controller]", Name = "文管文档修订历史")]
public class TaktDocumentRevisionsController : TaktControllerBase
{
    private readonly ITaktDocumentRevisionService _documentRevisionService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="documentRevisionService">文管文档修订历史服务</param>
    public TaktDocumentRevisionsController(ITaktDocumentRevisionService documentRevisionService)
    {
        _documentRevisionService = documentRevisionService;
    }

    /// <summary>
    /// 获取文管文档修订历史列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("routine:document:center:list", "文管文档修订历史列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetDocumentRevisionListAsync([FromQuery] TaktDocumentRevisionQueryDto queryDto)
    {
        try
        {
            var result = await _documentRevisionService.GetDocumentRevisionListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取文管文档修订历史
    /// </summary>
    /// <param name="id">文管文档修订历史ID</param>
    /// <returns>文管文档修订历史DTO</returns>
    [TaktPermission("routine:document:center:query", "文管文档修订历史详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetDocumentRevisionByIdAsync(long id)
    {
        try
        {
            var result = await _documentRevisionService.GetDocumentRevisionByIdAsync(id);
            if (result == null)
            {
                return NotFound("文管文档修订历史不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取文管文档修订历史选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("routine:document:center:query", "文管文档修订历史选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetDocumentRevisionOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _documentRevisionService.GetDocumentRevisionOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建文管文档修订历史
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>文管文档修订历史DTO</returns>
    [TaktPermission("routine:document:center:create", "创建文管文档修订历史")]
    [HttpPost]
    public async Task<IActionResult> CreateDocumentRevisionAsync([FromBody] TaktDocumentRevisionCreateDto dto)
    {
        try
        {
            var result = await _documentRevisionService.CreateDocumentRevisionAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新文管文档修订历史
    /// </summary>
    /// <param name="id">文管文档修订历史ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>文管文档修订历史DTO</returns>
    [TaktPermission("routine:document:center:update", "更新文管文档修订历史")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDocumentRevisionAsync(long id, [FromBody] TaktDocumentRevisionUpdateDto dto)
    {
        try
        {
            var result = await _documentRevisionService.UpdateDocumentRevisionAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除文管文档修订历史
    /// </summary>
    /// <param name="id">文管文档修订历史ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:document:center:delete", "删除文管文档修订历史")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDocumentRevisionByIdAsync(long id)
    {
        try
        {
            await _documentRevisionService.DeleteDocumentRevisionByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除文管文档修订历史
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("routine:document:center:delete", "批量删除文管文档修订历史")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteDocumentRevisionBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _documentRevisionService.DeleteDocumentRevisionBatchAsync(ids);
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
    [TaktPermission("routine:document:center:import", "获取文管文档修订历史导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetDocumentRevisionTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _documentRevisionService.GetDocumentRevisionTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入文管文档修订历史
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("routine:document:center:import", "导入文管文档修订历史")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportDocumentRevisionAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _documentRevisionService.ImportDocumentRevisionAsync(stream, sheetName);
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
    /// 导出文管文档修订历史
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("routine:document:center:export", "导出文管文档修订历史")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportDocumentRevisionAsync([FromQuery] TaktDocumentRevisionQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _documentRevisionService.ExportDocumentRevisionAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
