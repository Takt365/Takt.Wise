// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Sales
// 文件名称：TaktSalesGrossProfitsController.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：销售毛利控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Application.Services.Logistics.Sales;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Sales;

/// <summary>
/// 销售毛利控制器
/// 提供销售毛利的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "销售毛利")]
public class TaktSalesGrossProfitsController : TaktControllerBase
{
    private readonly ITaktSalesGrossProfitService _salesGrossProfitService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesGrossProfitService">销售毛利服务</param>
    public TaktSalesGrossProfitsController(ITaktSalesGrossProfitService salesGrossProfitService)
    {
        _salesGrossProfitService = salesGrossProfitService;
    }

    /// <summary>
    /// 获取销售毛利列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:sales:gross:profit:list", "销售毛利列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetSalesGrossProfitListAsync([FromQuery] TaktSalesGrossProfitQueryDto queryDto)
    {
        try
        {
            var result = await _salesGrossProfitService.GetSalesGrossProfitListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取销售毛利
    /// </summary>
    /// <param name="id">销售毛利ID</param>
    /// <returns>销售毛利DTO</returns>
    [TaktPermission("logistics:sales:gross:profit:query", "销售毛利详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetSalesGrossProfitByIdAsync(long id)
    {
        try
        {
            var result = await _salesGrossProfitService.GetSalesGrossProfitByIdAsync(id);
            if (result == null)
            {
                return NotFound("销售毛利不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取销售毛利选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:sales:gross:profit:query", "销售毛利选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetSalesGrossProfitOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _salesGrossProfitService.GetSalesGrossProfitOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建销售毛利
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>销售毛利DTO</returns>
    [TaktPermission("logistics:sales:gross:profit:create", "创建销售毛利")]
    [HttpPost]
    public async Task<IActionResult> CreateSalesGrossProfitAsync([FromBody] TaktSalesGrossProfitCreateDto dto)
    {
        try
        {
            var result = await _salesGrossProfitService.CreateSalesGrossProfitAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新销售毛利
    /// </summary>
    /// <param name="id">销售毛利ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>销售毛利DTO</returns>
    [TaktPermission("logistics:sales:gross:profit:update", "更新销售毛利")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSalesGrossProfitAsync(long id, [FromBody] TaktSalesGrossProfitUpdateDto dto)
    {
        try
        {
            var result = await _salesGrossProfitService.UpdateSalesGrossProfitAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除销售毛利
    /// </summary>
    /// <param name="id">销售毛利ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:sales:gross:profit:delete", "删除销售毛利")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalesGrossProfitByIdAsync(long id)
    {
        try
        {
            await _salesGrossProfitService.DeleteSalesGrossProfitByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除销售毛利
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:sales:gross:profit:delete", "批量删除销售毛利")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteSalesGrossProfitBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _salesGrossProfitService.DeleteSalesGrossProfitBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新销售毛利状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>销售毛利DTO</returns>
    [TaktPermission("logistics:sales:gross:profit:update", "更新销售毛利状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateSalesGrossProfitStatusAsync([FromBody] TaktSalesGrossProfitStatusDto dto)
    {
        try
        {
            var result = await _salesGrossProfitService.UpdateSalesGrossProfitStatusAsync(dto);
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
    [TaktPermission("logistics:sales:gross:profit:import", "获取销售毛利导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetSalesGrossProfitTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _salesGrossProfitService.GetSalesGrossProfitTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入销售毛利
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:sales:gross:profit:import", "导入销售毛利")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportSalesGrossProfitAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _salesGrossProfitService.ImportSalesGrossProfitAsync(stream, sheetName);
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
    /// 导出销售毛利
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:sales:gross:profit:export", "导出销售毛利")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportSalesGrossProfitAsync([FromQuery] TaktSalesGrossProfitQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _salesGrossProfitService.ExportSalesGrossProfitAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
