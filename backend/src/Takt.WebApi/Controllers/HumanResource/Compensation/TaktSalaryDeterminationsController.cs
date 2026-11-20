// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.HumanResource.Compensation
// 文件名称：TaktSalaryDeterminationsController.cs
// 创建时间：2026-06-23
// 创建人：Takt365(Cursor AI)
// 功能描述：员工薪酬控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.HumanResource.Compensation;
using Takt.Application.Services.HumanResource.Compensation;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.HumanResource.Compensation;

/// <summary>
/// 员工薪酬控制器
/// 提供员工薪酬的 REST API
/// </summary>
[ApiModule(5, "人力资源")]
[Route("api/[controller]", Name = "员工薪酬")]
public class TaktSalaryDeterminationsController : TaktControllerBase
{
    private readonly ITaktSalaryDeterminationService _salaryDeterminationService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salaryDeterminationService">员工薪酬服务</param>
    public TaktSalaryDeterminationsController(ITaktSalaryDeterminationService salaryDeterminationService)
    {
        _salaryDeterminationService = salaryDeterminationService;
    }

    /// <summary>
    /// 获取员工薪酬列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("human:resource:compensation:salary:determination:list", "员工薪酬列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetSalaryDeterminationListAsync([FromQuery] TaktSalaryDeterminationQueryDto queryDto)
    {
        try
        {
            var result = await _salaryDeterminationService.GetSalaryDeterminationListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取员工薪酬
    /// </summary>
    /// <param name="id">员工薪酬ID</param>
    /// <returns>员工薪酬DTO</returns>
    [TaktPermission("human:resource:compensation:salary:determination:query", "员工薪酬详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetSalaryDeterminationByIdAsync(long id)
    {
        try
        {
            var result = await _salaryDeterminationService.GetSalaryDeterminationByIdAsync(id);
            if (result == null)
            {
                return NotFound("员工薪酬不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取员工薪酬选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("human:resource:compensation:salary:determination:query", "员工薪酬选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetSalaryDeterminationOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _salaryDeterminationService.GetSalaryDeterminationOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建员工薪酬
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>员工薪酬DTO</returns>
    [TaktPermission("human:resource:compensation:salary:determination:create", "创建员工薪酬")]
    [HttpPost]
    public async Task<IActionResult> CreateSalaryDeterminationAsync([FromBody] TaktSalaryDeterminationCreateDto dto)
    {
        try
        {
            var result = await _salaryDeterminationService.CreateSalaryDeterminationAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新员工薪酬
    /// </summary>
    /// <param name="id">员工薪酬ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>员工薪酬DTO</returns>
    [TaktPermission("human:resource:compensation:salary:determination:update", "更新员工薪酬")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSalaryDeterminationAsync(long id, [FromBody] TaktSalaryDeterminationUpdateDto dto)
    {
        try
        {
            var result = await _salaryDeterminationService.UpdateSalaryDeterminationAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除员工薪酬
    /// </summary>
    /// <param name="id">员工薪酬ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:compensation:salary:determination:delete", "删除员工薪酬")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalaryDeterminationByIdAsync(long id)
    {
        try
        {
            await _salaryDeterminationService.DeleteSalaryDeterminationByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除员工薪酬
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("human:resource:compensation:salary:determination:delete", "批量删除员工薪酬")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteSalaryDeterminationBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _salaryDeterminationService.DeleteSalaryDeterminationBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新员工薪酬状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>员工薪酬DTO</returns>
    [TaktPermission("human:resource:compensation:salary:determination:update", "更新员工薪酬状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateSalaryDeterminationStatusAsync([FromBody] TaktSalaryDeterminationStatusDto dto)
    {
        try
        {
            var result = await _salaryDeterminationService.UpdateSalaryDeterminationStatusAsync(dto);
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
    [TaktPermission("human:resource:compensation:salary:determination:import", "获取员工薪酬导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetSalaryDeterminationTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _salaryDeterminationService.GetSalaryDeterminationTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入员工薪酬
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("human:resource:compensation:salary:determination:import", "导入员工薪酬")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportSalaryDeterminationAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _salaryDeterminationService.ImportSalaryDeterminationAsync(stream, sheetName);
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
    /// 导出员工薪酬
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("human:resource:compensation:salary:determination:export", "导出员工薪酬")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportSalaryDeterminationAsync([FromQuery] TaktSalaryDeterminationQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _salaryDeterminationService.ExportSalaryDeterminationAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
