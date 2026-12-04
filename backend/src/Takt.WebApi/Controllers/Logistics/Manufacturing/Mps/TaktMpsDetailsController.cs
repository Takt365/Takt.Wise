// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsDetailsController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS明细控制器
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
/// MPS明细控制器
/// 提供MPS明细的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MPS明细")]
public class TaktMpsDetailsController : TaktControllerBase
{
    private readonly ITaktMpsDetailService _mpsDetailService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsDetailService">MPS明细服务</param>
    public TaktMpsDetailsController(ITaktMpsDetailService mpsDetailService)
    {
        _mpsDetailService = mpsDetailService;
    }

    /// <summary>
    /// 获取MPS明细列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:list", "MPS明细列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMpsDetailListAsync([FromQuery] TaktMpsDetailQueryDto queryDto)
    {
        try
        {
            var result = await _mpsDetailService.GetMpsDetailListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MPS明细
    /// </summary>
    /// <param name="id">MPS明细ID</param>
    /// <returns>MPS明细DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:query", "MPS明细详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMpsDetailByIdAsync(long id)
    {
        try
        {
            var result = await _mpsDetailService.GetMpsDetailByIdAsync(id);
            if (result == null)
            {
                return NotFound("MPS明细不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MPS明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:query", "MPS明细选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMpsDetailOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mpsDetailService.GetMpsDetailOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MPS明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MPS明细DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:create", "创建MPS明细")]
    [HttpPost]
    public async Task<IActionResult> CreateMpsDetailAsync([FromBody] TaktMpsDetailCreateDto dto)
    {
        try
        {
            var result = await _mpsDetailService.CreateMpsDetailAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS明细
    /// </summary>
    /// <param name="id">MPS明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MPS明细DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:update", "更新MPS明细")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMpsDetailAsync(long id, [FromBody] TaktMpsDetailUpdateDto dto)
    {
        try
        {
            var result = await _mpsDetailService.UpdateMpsDetailAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MPS明细
    /// </summary>
    /// <param name="id">MPS明细ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:delete", "删除MPS明细")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMpsDetailByIdAsync(long id)
    {
        try
        {
            await _mpsDetailService.DeleteMpsDetailByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MPS明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:delete", "批量删除MPS明细")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMpsDetailBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mpsDetailService.DeleteMpsDetailBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS明细状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MPS明细DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:update", "更新MPS明细状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMpsDetailStatusAsync([FromBody] TaktMpsDetailStatusDto dto)
    {
        try
        {
            var result = await _mpsDetailService.UpdateMpsDetailStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mps:detail:import", "获取MPS明细导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMpsDetailTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mpsDetailService.GetMpsDetailTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MPS明细
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:import", "导入MPS明细")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMpsDetailAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mpsDetailService.ImportMpsDetailAsync(stream, sheetName);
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
    /// 导出MPS明细
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mps:detail:export", "导出MPS明细")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMpsDetailAsync([FromQuery] TaktMpsDetailQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mpsDetailService.ExportMpsDetailAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
