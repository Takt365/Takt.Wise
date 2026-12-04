// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRunWizardsController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS运算向导控制器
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
/// MPS运算向导控制器
/// 提供MPS运算向导的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "MPS运算向导")]
public class TaktMpsRunWizardsController : TaktControllerBase
{
    private readonly ITaktMpsRunWizardService _mpsRunWizardService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsRunWizardService">MPS运算向导服务</param>
    public TaktMpsRunWizardsController(ITaktMpsRunWizardService mpsRunWizardService)
    {
        _mpsRunWizardService = mpsRunWizardService;
    }

    /// <summary>
    /// 获取MPS运算向导列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:list", "MPS运算向导列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMpsRunWizardListAsync([FromQuery] TaktMpsRunWizardQueryDto queryDto)
    {
        try
        {
            var result = await _mpsRunWizardService.GetMpsRunWizardListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取MPS运算向导
    /// </summary>
    /// <param name="id">MPS运算向导ID</param>
    /// <returns>MPS运算向导DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:query", "MPS运算向导详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMpsRunWizardByIdAsync(long id)
    {
        try
        {
            var result = await _mpsRunWizardService.GetMpsRunWizardByIdAsync(id);
            if (result == null)
            {
                return NotFound("MPS运算向导不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取MPS运算向导选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:query", "MPS运算向导选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMpsRunWizardOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _mpsRunWizardService.GetMpsRunWizardOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建MPS运算向导
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>MPS运算向导DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:create", "创建MPS运算向导")]
    [HttpPost]
    public async Task<IActionResult> CreateMpsRunWizardAsync([FromBody] TaktMpsRunWizardCreateDto dto)
    {
        try
        {
            var result = await _mpsRunWizardService.CreateMpsRunWizardAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS运算向导
    /// </summary>
    /// <param name="id">MPS运算向导ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>MPS运算向导DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:update", "更新MPS运算向导")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMpsRunWizardAsync(long id, [FromBody] TaktMpsRunWizardUpdateDto dto)
    {
        try
        {
            var result = await _mpsRunWizardService.UpdateMpsRunWizardAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除MPS运算向导
    /// </summary>
    /// <param name="id">MPS运算向导ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:delete", "删除MPS运算向导")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMpsRunWizardByIdAsync(long id)
    {
        try
        {
            await _mpsRunWizardService.DeleteMpsRunWizardByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除MPS运算向导
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:delete", "批量删除MPS运算向导")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMpsRunWizardBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _mpsRunWizardService.DeleteMpsRunWizardBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新MPS运算向导状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>MPS运算向导DTO</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:update", "更新MPS运算向导状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMpsRunWizardStatusAsync([FromBody] TaktMpsRunWizardStatusDto dto)
    {
        try
        {
            var result = await _mpsRunWizardService.UpdateMpsRunWizardStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mps:run:wizard:import", "获取MPS运算向导导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMpsRunWizardTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _mpsRunWizardService.GetMpsRunWizardTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入MPS运算向导
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:import", "导入MPS运算向导")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMpsRunWizardAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _mpsRunWizardService.ImportMpsRunWizardAsync(stream, sheetName);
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
    /// 导出MPS运算向导
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mps:run:wizard:export", "导出MPS运算向导")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMpsRunWizardAsync([FromQuery] TaktMpsRunWizardQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _mpsRunWizardService.ExportMpsRunWizardAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
