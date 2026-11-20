// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Sales
// 文件名称：TaktSalesBillingHeadersController.cs
// 创建时间：2026-11-09
// 创建人：Takt365(Cursor AI)
// 功能描述：销售开票控制器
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
/// 销售开票控制器
/// 提供销售开票的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "销售开票")]
public class TaktSalesBillingHeadersController : TaktControllerBase
{
    private readonly ITaktSalesBillingHeaderService _salesBillingHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesBillingHeaderService">销售开票服务</param>
    public TaktSalesBillingHeadersController(ITaktSalesBillingHeaderService salesBillingHeaderService)
    {
        _salesBillingHeaderService = salesBillingHeaderService;
    }

    /// <summary>
    /// 获取销售开票列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:sales:billing:list", "销售开票列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetSalesBillingHeaderListAsync([FromQuery] TaktSalesBillingHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _salesBillingHeaderService.GetSalesBillingHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取销售开票
    /// </summary>
    /// <param name="id">销售开票ID</param>
    /// <returns>销售开票DTO</returns>
    [TaktPermission("logistics:sales:billing:query", "销售开票详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetSalesBillingHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _salesBillingHeaderService.GetSalesBillingHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("销售开票不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取销售开票选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:sales:billing:query", "销售开票选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetSalesBillingHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _salesBillingHeaderService.GetSalesBillingHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建销售开票
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>销售开票DTO</returns>
    [TaktPermission("logistics:sales:billing:create", "创建销售开票")]
    [HttpPost]
    public async Task<IActionResult> CreateSalesBillingHeaderAsync([FromBody] TaktSalesBillingHeaderCreateDto dto)
    {
        try
        {
            var result = await _salesBillingHeaderService.CreateSalesBillingHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新销售开票
    /// </summary>
    /// <param name="id">销售开票ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>销售开票DTO</returns>
    [TaktPermission("logistics:sales:billing:update", "更新销售开票")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSalesBillingHeaderAsync(long id, [FromBody] TaktSalesBillingHeaderUpdateDto dto)
    {
        try
        {
            var result = await _salesBillingHeaderService.UpdateSalesBillingHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除销售开票
    /// </summary>
    /// <param name="id">销售开票ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:sales:billing:delete", "删除销售开票")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalesBillingHeaderByIdAsync(long id)
    {
        try
        {
            await _salesBillingHeaderService.DeleteSalesBillingHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除销售开票
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:sales:billing:delete", "批量删除销售开票")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteSalesBillingHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _salesBillingHeaderService.DeleteSalesBillingHeaderBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新销售开票状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>销售开票DTO</returns>
    [TaktPermission("logistics:sales:billing:update", "更新销售开票状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateSalesBillingHeaderStatusAsync([FromBody] TaktSalesBillingHeaderStatusDto dto)
    {
        try
        {
            var result = await _salesBillingHeaderService.UpdateSalesBillingHeaderStatusAsync(dto);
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
    [TaktPermission("logistics:sales:billing:import", "获取销售开票导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetSalesBillingHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _salesBillingHeaderService.GetSalesBillingHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入销售开票
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:sales:billing:import", "导入销售开票")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportSalesBillingHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _salesBillingHeaderService.ImportSalesBillingHeaderAsync(stream, sheetName);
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
    /// 导出销售开票
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:sales:billing:export", "导出销售开票")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportSalesBillingHeaderAsync([FromQuery] TaktSalesBillingHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _salesBillingHeaderService.ExportSalesBillingHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
