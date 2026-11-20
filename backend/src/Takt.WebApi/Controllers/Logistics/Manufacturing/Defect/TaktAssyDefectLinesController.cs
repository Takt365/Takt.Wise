// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Defect
// 文件名称：TaktAssyDefectLinesController.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：组立不良明细控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Defect;
using Takt.Application.Services.Logistics.Manufacturing.Defect;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Defect;

/// <summary>
/// 组立不良明细控制器
/// 提供组立不良明细的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "组立不良明细")]
public class TaktAssyDefectLinesController : TaktControllerBase
{
    private readonly ITaktAssyDefectLineService _assyDefectLineService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="assyDefectLineService">组立不良明细服务</param>
    public TaktAssyDefectLinesController(ITaktAssyDefectLineService assyDefectLineService)
    {
        _assyDefectLineService = assyDefectLineService;
    }

    /// <summary>
    /// 获取组立不良明细列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:list", "组立不良明细列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetAssyDefectLineListAsync([FromQuery] TaktAssyDefectLineQueryDto queryDto)
    {
        try
        {
            var result = await _assyDefectLineService.GetAssyDefectLineListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取组立不良明细
    /// </summary>
    /// <param name="id">组立不良明细ID</param>
    /// <returns>组立不良明细DTO</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:query", "组立不良明细详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAssyDefectLineByIdAsync(long id)
    {
        try
        {
            var result = await _assyDefectLineService.GetAssyDefectLineByIdAsync(id);
            if (result == null)
            {
                return NotFound("组立不良明细不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取组立不良明细选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:query", "组立不良明细选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetAssyDefectLineOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _assyDefectLineService.GetAssyDefectLineOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建组立不良明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>组立不良明细DTO</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:create", "创建组立不良明细")]
    [HttpPost]
    public async Task<IActionResult> CreateAssyDefectLineAsync([FromBody] TaktAssyDefectLineCreateDto dto)
    {
        try
        {
            var result = await _assyDefectLineService.CreateAssyDefectLineAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新组立不良明细
    /// </summary>
    /// <param name="id">组立不良明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>组立不良明细DTO</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:update", "更新组立不良明细")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAssyDefectLineAsync(long id, [FromBody] TaktAssyDefectLineUpdateDto dto)
    {
        try
        {
            var result = await _assyDefectLineService.UpdateAssyDefectLineAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除组立不良明细
    /// </summary>
    /// <param name="id">组立不良明细ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:delete", "删除组立不良明细")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAssyDefectLineByIdAsync(long id)
    {
        try
        {
            await _assyDefectLineService.DeleteAssyDefectLineByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除组立不良明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:delete", "批量删除组立不良明细")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteAssyDefectLineBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _assyDefectLineService.DeleteAssyDefectLineBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新组立不良明细作废状态
    /// </summary>
    /// <param name="dto">作废 DTO</param>
    /// <returns>组立不良明细DTO</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:update", "更新组立不良明细作废状态")]
    [HttpPut("obsolete")]
    public async Task<IActionResult> UpdateAssyDefectLineObsoleteAsync([FromBody] TaktAssyDefectLineObsoleteDto dto)
    {
        try
        {
            var result = await _assyDefectLineService.UpdateAssyDefectLineObsoleteAsync(dto);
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
    [TaktPermission("logistics:manufacturing:defect:mfg1:import", "获取组立不良明细导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetAssyDefectLineTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _assyDefectLineService.GetAssyDefectLineTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入组立不良明细
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:import", "导入组立不良明细")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportAssyDefectLineAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _assyDefectLineService.ImportAssyDefectLineAsync(stream, sheetName);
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
    /// 导出组立不良明细
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:defect:mfg1:export", "导出组立不良明细")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportAssyDefectLineAsync([FromQuery] TaktAssyDefectLineQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _assyDefectLineService.ExportAssyDefectLineAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
