// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Mrp
// 文件名称：TaktMaterialRequirementsPlanningHeadersController.cs
// 创建时间：2026-07-23
// 创建人：Takt365(Cursor AI)
// 功能描述：物料需求计划MRP头控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;
using Takt.Application.Services.Logistics.Manufacturing.Mrp;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Mrp;

/// <summary>
/// 物料需求计划MRP头控制器
/// 提供物料需求计划MRP头的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "物料需求计划MRP头")]
public class TaktMaterialRequirementsPlanningHeadersController : TaktControllerBase
{
    private readonly ITaktMaterialRequirementsPlanningHeaderService _materialRequirementsPlanningHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialRequirementsPlanningHeaderService">物料需求计划MRP头服务</param>
    public TaktMaterialRequirementsPlanningHeadersController(ITaktMaterialRequirementsPlanningHeaderService materialRequirementsPlanningHeaderService)
    {
        _materialRequirementsPlanningHeaderService = materialRequirementsPlanningHeaderService;
    }

    /// <summary>
    /// 获取物料需求计划MRP头列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:list", "物料需求计划MRP头列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetMaterialRequirementsPlanningHeaderListAsync([FromQuery] TaktMaterialRequirementsPlanningHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _materialRequirementsPlanningHeaderService.GetMaterialRequirementsPlanningHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取物料需求计划MRP头
    /// </summary>
    /// <param name="id">物料需求计划MRP头ID</param>
    /// <returns>物料需求计划MRP头DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:query", "物料需求计划MRP头详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetMaterialRequirementsPlanningHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _materialRequirementsPlanningHeaderService.GetMaterialRequirementsPlanningHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("物料需求计划MRP头不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取物料需求计划MRP头选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:query", "物料需求计划MRP头选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetMaterialRequirementsPlanningHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _materialRequirementsPlanningHeaderService.GetMaterialRequirementsPlanningHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建物料需求计划MRP头
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>物料需求计划MRP头DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:create", "创建物料需求计划MRP头")]
    [HttpPost]
    public async Task<IActionResult> CreateMaterialRequirementsPlanningHeaderAsync([FromBody] TaktMaterialRequirementsPlanningHeaderCreateDto dto)
    {
        try
        {
            var result = await _materialRequirementsPlanningHeaderService.CreateMaterialRequirementsPlanningHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新物料需求计划MRP头
    /// </summary>
    /// <param name="id">物料需求计划MRP头ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>物料需求计划MRP头DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:update", "更新物料需求计划MRP头")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMaterialRequirementsPlanningHeaderAsync(long id, [FromBody] TaktMaterialRequirementsPlanningHeaderUpdateDto dto)
    {
        try
        {
            var result = await _materialRequirementsPlanningHeaderService.UpdateMaterialRequirementsPlanningHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除物料需求计划MRP头
    /// </summary>
    /// <param name="id">物料需求计划MRP头ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:delete", "删除物料需求计划MRP头")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaterialRequirementsPlanningHeaderByIdAsync(long id)
    {
        try
        {
            await _materialRequirementsPlanningHeaderService.DeleteMaterialRequirementsPlanningHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除物料需求计划MRP头
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:delete", "批量删除物料需求计划MRP头")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteMaterialRequirementsPlanningHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _materialRequirementsPlanningHeaderService.DeleteMaterialRequirementsPlanningHeaderBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新物料需求计划MRP头状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>物料需求计划MRP头DTO</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:update", "更新物料需求计划MRP头状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateMaterialRequirementsPlanningHeaderStatusAsync([FromBody] TaktMaterialRequirementsPlanningHeaderStatusDto dto)
    {
        try
        {
            var result = await _materialRequirementsPlanningHeaderService.UpdateMaterialRequirementsPlanningHeaderStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:import", "获取物料需求计划MRP头导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetMaterialRequirementsPlanningHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _materialRequirementsPlanningHeaderService.GetMaterialRequirementsPlanningHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入物料需求计划MRP头
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:import", "导入物料需求计划MRP头")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportMaterialRequirementsPlanningHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _materialRequirementsPlanningHeaderService.ImportMaterialRequirementsPlanningHeaderAsync(stream, sheetName);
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
    /// 导出物料需求计划MRP头
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:mrp:material:requirements:planning:export", "导出物料需求计划MRP头")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportMaterialRequirementsPlanningHeaderAsync([FromQuery] TaktMaterialRequirementsPlanningHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _materialRequirementsPlanningHeaderService.ExportMaterialRequirementsPlanningHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
