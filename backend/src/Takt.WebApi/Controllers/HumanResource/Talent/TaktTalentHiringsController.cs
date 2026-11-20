// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.HumanResource.Talent
// 文件名称：TaktTalentHiringsController.cs
// 创建时间：2026-06-27
// 创建人：Takt365(Cursor AI)
// 功能描述：正式录用控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.HumanResource.Talent;
using Takt.Application.Services.HumanResource.Talent;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.HumanResource.Talent;

/// <summary>
/// 正式录用控制器
/// 提供正式录用的 REST API
/// </summary>
[ApiModule(5, "人力资源")]
[Route("api/[controller]", Name = "正式录用")]
public class TaktTalentHiringsController : TaktControllerBase
{
    private readonly ITaktTalentHiringService _talentHiringService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="talentHiringService">正式录用服务</param>
    public TaktTalentHiringsController(ITaktTalentHiringService talentHiringService)
    {
        _talentHiringService = talentHiringService;
    }

    /// <summary>
    /// 获取正式录用列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("human:resource:talent:hiring:list", "正式录用列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetTalentHiringListAsync([FromQuery] TaktTalentHiringQueryDto queryDto)
    {
        try
        {
            var result = await _talentHiringService.GetTalentHiringListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取正式录用
    /// </summary>
    /// <param name="id">正式录用ID</param>
    /// <returns>正式录用DTO</returns>
    [TaktPermission("human:resource:talent:hiring:query", "正式录用详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTalentHiringByIdAsync(long id)
    {
        try
        {
            var result = await _talentHiringService.GetTalentHiringByIdAsync(id);
            if (result == null)
            {
                return NotFound("正式录用不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取正式录用选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("human:resource:talent:hiring:query", "正式录用选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetTalentHiringOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _talentHiringService.GetTalentHiringOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建正式录用
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>正式录用DTO</returns>
    [TaktPermission("human:resource:talent:hiring:create", "创建正式录用")]
    [HttpPost]
    public async Task<IActionResult> CreateTalentHiringAsync([FromBody] TaktTalentHiringCreateDto dto)
    {
        try
        {
            var result = await _talentHiringService.CreateTalentHiringAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新正式录用
    /// </summary>
    /// <param name="id">正式录用ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>正式录用DTO</returns>
    [TaktPermission("human:resource:talent:hiring:update", "更新正式录用")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTalentHiringAsync(long id, [FromBody] TaktTalentHiringUpdateDto dto)
    {
        try
        {
            var result = await _talentHiringService.UpdateTalentHiringAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除正式录用
    /// </summary>
    /// <param name="id">正式录用ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:talent:hiring:delete", "删除正式录用")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTalentHiringByIdAsync(long id)
    {
        try
        {
            await _talentHiringService.DeleteTalentHiringByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除正式录用
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:talent:hiring:delete", "批量删除正式录用")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteTalentHiringBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _talentHiringService.DeleteTalentHiringBatchAsync(ids);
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
    [TaktPermission("human:resource:talent:hiring:import", "获取正式录用导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetTalentHiringTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _talentHiringService.GetTalentHiringTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入正式录用
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("human:resource:talent:hiring:import", "导入正式录用")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportTalentHiringAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _talentHiringService.ImportTalentHiringAsync(stream, sheetName);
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
    /// 导出正式录用
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("human:resource:talent:hiring:export", "导出正式录用")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportTalentHiringAsync([FromQuery] TaktTalentHiringQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _talentHiringService.ExportTalentHiringAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
