// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostLinesController.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：材料成本明细控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Bom;

/// <summary>
/// 材料成本明细控制器
/// 提供材料成本明细的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "材料成本明细")]
public class TaktBomMaterialCostLinesController : TaktControllerBase
{
    private readonly ITaktBomMaterialCostLineService _bomMaterialCostLineService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="bomMaterialCostLineService">材料成本明细服务</param>
    public TaktBomMaterialCostLinesController(ITaktBomMaterialCostLineService bomMaterialCostLineService)
    {
        _bomMaterialCostLineService = bomMaterialCostLineService;
    }

    /// <summary>
    /// 获取材料成本明细列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:list", "材料成本明细列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetBomMaterialCostLineListAsync([FromQuery] TaktBomMaterialCostLineQueryDto queryDto)
    {
        try
        {
            var result = await _bomMaterialCostLineService.GetBomMaterialCostLineListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取材料成本明细
    /// </summary>
    /// <param name="id">材料成本明细ID</param>
    /// <returns>材料成本明细DTO</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:query", "材料成本明细详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetBomMaterialCostLineByIdAsync(long id)
    {
        try
        {
            var result = await _bomMaterialCostLineService.GetBomMaterialCostLineByIdAsync(id);
            if (result == null)
            {
                return NotFound("材料成本明细不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取材料成本选项列表（按产品编码去重，可选按工厂过滤）
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:query", "材料成本明细选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetBomMaterialCostLineOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _bomMaterialCostLineService.GetBomMaterialCostLineOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建材料成本明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>材料成本明细DTO</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:create", "创建材料成本明细")]
    [HttpPost]
    public async Task<IActionResult> CreateBomMaterialCostLineAsync([FromBody] TaktBomMaterialCostLineCreateDto dto)
    {
        try
        {
            var result = await _bomMaterialCostLineService.CreateBomMaterialCostLineAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新材料成本明细
    /// </summary>
    /// <param name="id">材料成本明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>材料成本明细DTO</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:update", "更新材料成本明细")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBomMaterialCostLineAsync(long id, [FromBody] TaktBomMaterialCostLineUpdateDto dto)
    {
        try
        {
            var result = await _bomMaterialCostLineService.UpdateBomMaterialCostLineAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除材料成本明细
    /// </summary>
    /// <param name="id">材料成本明细ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:delete", "删除材料成本明细")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBomMaterialCostLineByIdAsync(long id)
    {
        try
        {
            await _bomMaterialCostLineService.DeleteBomMaterialCostLineByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除材料成本明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:delete", "批量删除材料成本明细")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteBomMaterialCostLineBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _bomMaterialCostLineService.DeleteBomMaterialCostLineBatchAsync(ids);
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
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:import", "获取材料成本明细导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetBomMaterialCostLineTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _bomMaterialCostLineService.GetBomMaterialCostLineTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入材料成本明细
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:import", "导入材料成本明细")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportBomMaterialCostLineAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _bomMaterialCostLineService.ImportBomMaterialCostLineAsync(stream, sheetName);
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
    /// 导出材料成本明细
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:bom:material:cost:line:export", "导出材料成本明细")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportBomMaterialCostLineAsync([FromQuery] TaktBomMaterialCostLineQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _bomMaterialCostLineService.ExportBomMaterialCostLineAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
