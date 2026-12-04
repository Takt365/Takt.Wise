// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleRulesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程规则控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Application.Services.Logistics.Manufacturing.Aps;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Aps;

/// <summary>
/// APS排程规则控制器
/// 提供APS排程规则的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "APS排程规则")]
public class TaktApsScheduleRulesController : TaktControllerBase
{
    private readonly ITaktApsScheduleRuleService _apsScheduleRuleService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsScheduleRuleService">APS排程规则服务</param>
    public TaktApsScheduleRulesController(ITaktApsScheduleRuleService apsScheduleRuleService)
    {
        _apsScheduleRuleService = apsScheduleRuleService;
    }

    /// <summary>
    /// 获取APS排程规则列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:list", "APS排程规则列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetApsScheduleRuleListAsync([FromQuery] TaktApsScheduleRuleQueryDto queryDto)
    {
        try
        {
            var result = await _apsScheduleRuleService.GetApsScheduleRuleListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <returns>APS排程规则DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:query", "APS排程规则详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetApsScheduleRuleByIdAsync(long id)
    {
        try
        {
            var result = await _apsScheduleRuleService.GetApsScheduleRuleByIdAsync(id);
            if (result == null)
            {
                return NotFound("APS排程规则不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取APS排程规则选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:query", "APS排程规则选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetApsScheduleRuleOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _apsScheduleRuleService.GetApsScheduleRuleOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建APS排程规则
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>APS排程规则DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:create", "创建APS排程规则")]
    [HttpPost]
    public async Task<IActionResult> CreateApsScheduleRuleAsync([FromBody] TaktApsScheduleRuleCreateDto dto)
    {
        try
        {
            var result = await _apsScheduleRuleService.CreateApsScheduleRuleAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>APS排程规则DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:update", "更新APS排程规则")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateApsScheduleRuleAsync(long id, [FromBody] TaktApsScheduleRuleUpdateDto dto)
    {
        try
        {
            var result = await _apsScheduleRuleService.UpdateApsScheduleRuleAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:delete", "删除APS排程规则")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApsScheduleRuleByIdAsync(long id)
    {
        try
        {
            await _apsScheduleRuleService.DeleteApsScheduleRuleByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除APS排程规则
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:delete", "批量删除APS排程规则")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteApsScheduleRuleBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _apsScheduleRuleService.DeleteApsScheduleRuleBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS排程规则状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>APS排程规则DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:update", "更新APS排程规则状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateApsScheduleRuleStatusAsync([FromBody] TaktApsScheduleRuleStatusDto dto)
    {
        try
        {
            var result = await _apsScheduleRuleService.UpdateApsScheduleRuleStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:import", "获取APS排程规则导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetApsScheduleRuleTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _apsScheduleRuleService.GetApsScheduleRuleTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入APS排程规则
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:import", "导入APS排程规则")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportApsScheduleRuleAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _apsScheduleRuleService.ImportApsScheduleRuleAsync(stream, sheetName);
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
    /// 导出APS排程规则
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:aps:schedule:rule:export", "导出APS排程规则")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportApsScheduleRuleAsync([FromQuery] TaktApsScheduleRuleQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _apsScheduleRuleService.ExportApsScheduleRuleAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
