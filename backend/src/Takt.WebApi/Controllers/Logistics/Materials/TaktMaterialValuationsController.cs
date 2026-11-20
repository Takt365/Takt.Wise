// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Materials
// 文件名称：TaktMaterialValuationsController.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：物料评估控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Application.Services.Logistics.Materials;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Materials;

/// <summary>
/// 物料评估控制器
/// 提供物料评估的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "物料评估")]
public class TaktMaterialValuationsController : TaktControllerBase
{
    private readonly ITaktMaterialValuationService _materialValuationService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialValuationService">物料评估服务</param>
    public TaktMaterialValuationsController(ITaktMaterialValuationService materialValuationService)
    {
        _materialValuationService = materialValuationService;
    }

    /// <summary>
    /// 获取物料评估列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:materials:material:valuation:list", "物料评估列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMaterialValuationListAsync([FromQuery] TaktMaterialValuationQueryDto queryDto)
    {
        try
        {
            var result = await _materialValuationService.GetMaterialValuationListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <returns>物料评估DTO</returns>
    [TaktPermission("logistics:materials:material:valuation:query", "物料评估详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetMaterialValuationByIdAsync(long id)
    {
        try
        {
            var result = await _materialValuationService.GetMaterialValuationByIdAsync(id);
            if (result == null)
            {
                return NotFound("物料评估不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取物料评估选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:materials:material:valuation:query", "物料评估选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMaterialValuationOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _materialValuationService.GetMaterialValuationOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建物料评估
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>物料评估DTO</returns>
    [TaktPermission("logistics:materials:material:valuation:create", "创建物料评估")]
    [HttpPost]
    public async Task<IActionResult> CreateMaterialValuationAsync([FromBody] TaktMaterialValuationCreateDto dto)
    {
        try
        {
            var result = await _materialValuationService.CreateMaterialValuationAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>物料评估DTO</returns>
    [TaktPermission("logistics:materials:material:valuation:update", "更新物料评估")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMaterialValuationAsync(long id, [FromBody] TaktMaterialValuationUpdateDto dto)
    {
        try
        {
            var result = await _materialValuationService.UpdateMaterialValuationAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:materials:material:valuation:delete", "删除物料评估")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaterialValuationByIdAsync(long id)
    {
        try
        {
            await _materialValuationService.DeleteMaterialValuationByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除物料评估
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:materials:material:valuation:delete", "批量删除物料评估")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMaterialValuationBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _materialValuationService.DeleteMaterialValuationBatchAsync(ids);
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
    [TaktPermission("logistics:materials:material:valuation:import", "获取物料评估导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMaterialValuationTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _materialValuationService.GetMaterialValuationTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入物料评估
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:materials:material:valuation:import", "导入物料评估")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMaterialValuationAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _materialValuationService.ImportMaterialValuationAsync(stream, sheetName);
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
    /// 导出物料评估
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:materials:material:valuation:export", "导出物料评估")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMaterialValuationAsync([FromQuery] TaktMaterialValuationQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _materialValuationService.ExportMaterialValuationAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 在库金额统计（数据看板；按会计期间汇总总价值）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>在库金额统计</returns>
    [TaktPermission("logistics:materials:material:valuation:list", "物料评估在库金额")]
    [HttpGet("stock-stat")]
    public async Task<IActionResult> GetMaterialValuationStatAsync([FromQuery] TaktMaterialMovingPriceStatQueryDto queryDto)
    {
        try
        {
            var result = await _materialValuationService.GetMaterialValuationStatAsync(queryDto);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
