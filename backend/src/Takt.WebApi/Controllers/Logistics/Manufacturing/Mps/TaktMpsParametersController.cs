// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsParametersController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS参数设置控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Mps;
using Takt.Application.Services.Logistics.Manufacturing.Mps;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Mps;

/// <summary>
/// MPS参数设置控制器
/// 提供MPS参数设置的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MPS参数设置")]
public class TaktMpsParametersController : TaktControllerBase
{
    private readonly ITaktMpsParameterService _mpsParameterService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsParameterService">MPS参数设置服务</param>
    public TaktMpsParametersController(ITaktMpsParameterService mpsParameterService)
    {
        _mpsParameterService = mpsParameterService;
    }

    /// <summary>
    /// 获取MPS参数设置列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:list", "MPS参数设置列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMpsParameterListAsync([FromQuery] TaktMpsParameterQueryDto queryDto)
    {
        try
        {
            var result = await _mpsParameterService.GetMpsParameterListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MPS参数设置
    /// </summary>
    /// <param name="id">MPS参数设置ID</param>
    /// <returns>MPS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:query", "MPS参数设置详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMpsParameterByIdAsync(long id)
    {
        try
        {
            var result = await _mpsParameterService.GetMpsParameterByIdAsync(id);
            if (result == null)
            {
                return NotFound("MPS参数设置不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MPS参数设置选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:query", "MPS参数设置选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMpsParameterOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mpsParameterService.GetMpsParameterOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MPS参数设置
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MPS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:create", "创建MPS参数设置")]
    [HttpPost]
    public async Task<IActionResult> CreateMpsParameterAsync([FromBody] TaktMpsParameterCreateDto dto)
    {
        try
        {
            var result = await _mpsParameterService.CreateMpsParameterAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS参数设置
    /// </summary>
    /// <param name="id">MPS参数设置ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MPS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:update", "更新MPS参数设置")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMpsParameterAsync(long id, [FromBody] TaktMpsParameterUpdateDto dto)
    {
        try
        {
            var result = await _mpsParameterService.UpdateMpsParameterAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MPS参数设置
    /// </summary>
    /// <param name="id">MPS参数设置ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:delete", "删除MPS参数设置")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMpsParameterByIdAsync(long id)
    {
        try
        {
            await _mpsParameterService.DeleteMpsParameterByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MPS参数设置
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:delete", "批量删除MPS参数设置")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMpsParameterBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mpsParameterService.DeleteMpsParameterBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS参数设置状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MPS参数设置DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:update", "更新MPS参数设置状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMpsParameterStatusAsync([FromBody] TaktMpsParameterStatusDto dto)
    {
        try
        {
            var result = await _mpsParameterService.UpdateMpsParameterStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mps:parameter:import", "获取MPS参数设置导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMpsParameterTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mpsParameterService.GetMpsParameterTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MPS参数设置
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:import", "导入MPS参数设置")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMpsParameterAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mpsParameterService.ImportMpsParameterAsync(stream, sheetName);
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
    /// 导出MPS参数设置
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mps:parameter:export", "导出MPS参数设置")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMpsParameterAsync([FromQuery] TaktMpsParameterQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mpsParameterService.ExportMpsParameterAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
