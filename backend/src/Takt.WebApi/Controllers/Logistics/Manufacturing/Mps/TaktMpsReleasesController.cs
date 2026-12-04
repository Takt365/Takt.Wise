// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsReleasesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS下达控制器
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
/// MPS下达控制器
/// 提供MPS下达的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MPS下达")]
public class TaktMpsReleasesController : TaktControllerBase
{
    private readonly ITaktMpsReleaseService _mpsReleaseService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsReleaseService">MPS下达服务</param>
    public TaktMpsReleasesController(ITaktMpsReleaseService mpsReleaseService)
    {
        _mpsReleaseService = mpsReleaseService;
    }

    /// <summary>
    /// 获取MPS下达列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mps:release:list", "MPS下达列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMpsReleaseListAsync([FromQuery] TaktMpsReleaseQueryDto queryDto)
    {
        try
        {
            var result = await _mpsReleaseService.GetMpsReleaseListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MPS下达
    /// </summary>
    /// <param name="id">MPS下达ID</param>
    /// <returns>MPS下达DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:release:query", "MPS下达详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMpsReleaseByIdAsync(long id)
    {
        try
        {
            var result = await _mpsReleaseService.GetMpsReleaseByIdAsync(id);
            if (result == null)
            {
                return NotFound("MPS下达不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MPS下达选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mps:release:query", "MPS下达选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMpsReleaseOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mpsReleaseService.GetMpsReleaseOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MPS下达
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MPS下达DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:release:create", "创建MPS下达")]
    [HttpPost]
    public async Task<IActionResult> CreateMpsReleaseAsync([FromBody] TaktMpsReleaseCreateDto dto)
    {
        try
        {
            var result = await _mpsReleaseService.CreateMpsReleaseAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS下达
    /// </summary>
    /// <param name="id">MPS下达ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MPS下达DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:release:update", "更新MPS下达")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMpsReleaseAsync(long id, [FromBody] TaktMpsReleaseUpdateDto dto)
    {
        try
        {
            var result = await _mpsReleaseService.UpdateMpsReleaseAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MPS下达
    /// </summary>
    /// <param name="id">MPS下达ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:release:delete", "删除MPS下达")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMpsReleaseByIdAsync(long id)
    {
        try
        {
            await _mpsReleaseService.DeleteMpsReleaseByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MPS下达
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:release:delete", "批量删除MPS下达")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMpsReleaseBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mpsReleaseService.DeleteMpsReleaseBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS下达状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MPS下达DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:release:update", "更新MPS下达状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMpsReleaseStatusAsync([FromBody] TaktMpsReleaseStatusDto dto)
    {
        try
        {
            var result = await _mpsReleaseService.UpdateMpsReleaseStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mps:release:import", "获取MPS下达导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMpsReleaseTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mpsReleaseService.GetMpsReleaseTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MPS下达
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mps:release:import", "导入MPS下达")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMpsReleaseAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mpsReleaseService.ImportMpsReleaseAsync(stream, sheetName);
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
    /// 导出MPS下达
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mps:release:export", "导出MPS下达")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMpsReleaseAsync([FromQuery] TaktMpsReleaseQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mpsReleaseService.ExportMpsReleaseAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
