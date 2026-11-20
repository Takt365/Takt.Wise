// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.HumanResource.Talent
// 文件名称：TaktJobPostingsController.cs
// 创建时间：2026-06-27
// 创建人：Takt365(Cursor AI)
// 功能描述：职位发布控制器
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
/// 职位发布控制器
/// 提供职位发布的 REST API
/// </summary>
[ApiModule(5, "人力资源")]
[Route("api/[controller]", Name = "职位发布")]
public class TaktJobPostingsController : TaktControllerBase
{
    private readonly ITaktJobPostingService _jobPostingService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="jobPostingService">职位发布服务</param>
    public TaktJobPostingsController(ITaktJobPostingService jobPostingService)
    {
        _jobPostingService = jobPostingService;
    }

    /// <summary>
    /// 获取职位发布列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:list", "职位发布列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetJobPostingListAsync([FromQuery] TaktJobPostingQueryDto queryDto)
    {
        try
        {
            var result = await _jobPostingService.GetJobPostingListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取职位发布
    /// </summary>
    /// <param name="id">职位发布ID</param>
    /// <returns>职位发布DTO</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:query", "职位发布详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetJobPostingByIdAsync(long id)
    {
        try
        {
            var result = await _jobPostingService.GetJobPostingByIdAsync(id);
            if (result == null)
            {
                return NotFound("职位发布不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取职位发布选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:query", "职位发布选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetJobPostingOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _jobPostingService.GetJobPostingOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建职位发布
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>职位发布DTO</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:create", "创建职位发布")]
    [HttpPost]
    public async Task<IActionResult> CreateJobPostingAsync([FromBody] TaktJobPostingCreateDto dto)
    {
        try
        {
            var result = await _jobPostingService.CreateJobPostingAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新职位发布
    /// </summary>
    /// <param name="id">职位发布ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>职位发布DTO</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:update", "更新职位发布")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJobPostingAsync(long id, [FromBody] TaktJobPostingUpdateDto dto)
    {
        try
        {
            var result = await _jobPostingService.UpdateJobPostingAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除职位发布
    /// </summary>
    /// <param name="id">职位发布ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:delete", "删除职位发布")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJobPostingByIdAsync(long id)
    {
        try
        {
            await _jobPostingService.DeleteJobPostingByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除职位发布
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:delete", "批量删除职位发布")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteJobPostingBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _jobPostingService.DeleteJobPostingBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新职位发布状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>职位发布DTO</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:update", "更新职位发布状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateJobPostingStatusAsync([FromBody] TaktJobPostingStatusDto dto)
    {
        try
        {
            var result = await _jobPostingService.UpdateJobPostingStatusAsync(dto);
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
    [TaktPermission("human:resource:talent:staffing:requisition:import", "获取职位发布导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetJobPostingTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _jobPostingService.GetJobPostingTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入职位发布
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:import", "导入职位发布")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportJobPostingAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _jobPostingService.ImportJobPostingAsync(stream, sheetName);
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
    /// 导出职位发布
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("human:resource:talent:staffing:requisition:export", "导出职位发布")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportJobPostingAsync([FromQuery] TaktJobPostingQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _jobPostingService.ExportJobPostingAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
