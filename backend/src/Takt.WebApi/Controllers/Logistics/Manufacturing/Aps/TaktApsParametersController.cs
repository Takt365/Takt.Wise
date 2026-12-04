// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Aps
// 文件名称：TaktApsParametersController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS参数设置控制器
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
/// APS参数设置控制器
/// 提供APS参数设置的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "APS参数设置")]
public class TaktApsParametersController : TaktControllerBase
{
    private readonly ITaktApsParameterService _apsParameterService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsParameterService">APS参数设置服务</param>
    public TaktApsParametersController(ITaktApsParameterService apsParameterService)
    {
        _apsParameterService = apsParameterService;
    }

    /// <summary>
    /// 获取APS参数设置列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:list", "APS参数设置列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetApsParameterListAsync([FromQuery] TaktApsParameterQueryDto queryDto)
    {
        try
        {
            var result = await _apsParameterService.GetApsParameterListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取APS参数设置
    /// </summary>
    /// <param name="id">APS参数设置ID</param>
    /// <returns>APS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:query", "APS参数设置详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetApsParameterByIdAsync(long id)
    {
        try
        {
            var result = await _apsParameterService.GetApsParameterByIdAsync(id);
            if (result == null)
            {
                return NotFound("APS参数设置不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取APS参数设置选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:query", "APS参数设置选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetApsParameterOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _apsParameterService.GetApsParameterOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建APS参数设置
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>APS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:create", "创建APS参数设置")]
    [HttpPost]
    public async Task<IActionResult> CreateApsParameterAsync([FromBody] TaktApsParameterCreateDto dto)
    {
        try
        {
            var result = await _apsParameterService.CreateApsParameterAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS参数设置
    /// </summary>
    /// <param name="id">APS参数设置ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>APS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:update", "更新APS参数设置")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateApsParameterAsync(long id, [FromBody] TaktApsParameterUpdateDto dto)
    {
        try
        {
            var result = await _apsParameterService.UpdateApsParameterAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除APS参数设置
    /// </summary>
    /// <param name="id">APS参数设置ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:delete", "删除APS参数设置")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApsParameterByIdAsync(long id)
    {
        try
        {
            await _apsParameterService.DeleteApsParameterByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除APS参数设置
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:delete", "批量删除APS参数设置")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteApsParameterBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _apsParameterService.DeleteApsParameterBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS参数设置状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>APS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:update", "更新APS参数设置状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateApsParameterStatusAsync([FromBody] TaktApsParameterStatusDto dto)
    {
        try
        {
            var result = await _apsParameterService.UpdateApsParameterStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:aps:parameter:import", "获取APS参数设置导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetApsParameterTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _apsParameterService.GetApsParameterTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入APS参数设置
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:import", "导入APS参数设置")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportApsParameterAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _apsParameterService.ImportApsParameterAsync(stream, sheetName);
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
    /// 导出APS参数设置
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:aps:parameter:export", "导出APS参数设置")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportApsParameterAsync([FromQuery] TaktApsParameterQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _apsParameterService.ExportApsParameterAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
