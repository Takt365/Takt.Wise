// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Accounting.Financial
// 文件名称：TaktInventoryProvisionLinesController.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：存货跌价准备明细控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Application.Services.Accounting.Financial;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Accounting.Financial;

/// <summary>
/// 存货跌价准备明细控制器
/// 提供存货跌价准备明细的 REST API
/// </summary>
[ApiModule(3, "财务核算")]
[Route("api/[controller]", Name = "存货跌价准备明细")]
public class TaktInventoryProvisionLinesController : TaktControllerBase
{
    private readonly ITaktInventoryProvisionLineService _inventoryProvisionLineService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="inventoryProvisionLineService">存货跌价准备明细服务</param>
    public TaktInventoryProvisionLinesController(ITaktInventoryProvisionLineService inventoryProvisionLineService)
    {
        _inventoryProvisionLineService = inventoryProvisionLineService;
    }

    /// <summary>
    /// 获取存货跌价准备明细列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:list", "存货跌价准备明细列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetInventoryProvisionLineListAsync([FromQuery] TaktInventoryProvisionLineQueryDto queryDto)
    {
        try
        {
            var result = await _inventoryProvisionLineService.GetInventoryProvisionLineListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取存货跌价准备明细
    /// </summary>
    /// <param name="id">存货跌价准备明细ID</param>
    /// <returns>存货跌价准备明细DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:query", "存货跌价准备明细详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetInventoryProvisionLineByIdAsync(long id)
    {
        try
        {
            var result = await _inventoryProvisionLineService.GetInventoryProvisionLineByIdAsync(id);
            if (result == null)
            {
                return NotFound("存货跌价准备明细不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取存货跌价准备明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("accounting:financial:inventory:provision:query", "存货跌价准备明细选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetInventoryProvisionLineOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _inventoryProvisionLineService.GetInventoryProvisionLineOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建存货跌价准备明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>存货跌价准备明细DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:create", "创建存货跌价准备明细")]
    [HttpPost]
    public async Task<IActionResult> CreateInventoryProvisionLineAsync([FromBody] TaktInventoryProvisionLineCreateDto dto)
    {
        try
        {
            var result = await _inventoryProvisionLineService.CreateInventoryProvisionLineAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新存货跌价准备明细
    /// </summary>
    /// <param name="id">存货跌价准备明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>存货跌价准备明细DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:update", "更新存货跌价准备明细")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInventoryProvisionLineAsync(long id, [FromBody] TaktInventoryProvisionLineUpdateDto dto)
    {
        try
        {
            var result = await _inventoryProvisionLineService.UpdateInventoryProvisionLineAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除存货跌价准备明细
    /// </summary>
    /// <param name="id">存货跌价准备明细ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:delete", "删除存货跌价准备明细")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInventoryProvisionLineByIdAsync(long id)
    {
        try
        {
            await _inventoryProvisionLineService.DeleteInventoryProvisionLineByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除存货跌价准备明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:delete", "批量删除存货跌价准备明细")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteInventoryProvisionLineBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _inventoryProvisionLineService.DeleteInventoryProvisionLineBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新存货跌价准备明细作废状态
    /// </summary>
    /// <param name="dto">作废 DTO</param>
    /// <returns>存货跌价准备明细DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:update", "更新存货跌价准备明细作废状态")]
    [HttpPut("obsolete")]
    public async Task<IActionResult> UpdateInventoryProvisionLineObsoleteAsync([FromBody] TaktInventoryProvisionLineObsoleteDto dto)
    {
        try
        {
            var result = await _inventoryProvisionLineService.UpdateInventoryProvisionLineObsoleteAsync(dto);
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
    [TaktPermission("accounting:financial:inventory:provision:import", "获取存货跌价准备明细导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetInventoryProvisionLineTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _inventoryProvisionLineService.GetInventoryProvisionLineTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入存货跌价准备明细
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:import", "导入存货跌价准备明细")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportInventoryProvisionLineAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _inventoryProvisionLineService.ImportInventoryProvisionLineAsync(stream, sheetName);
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
    /// 导出存货跌价准备明细
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("accounting:financial:inventory:provision:export", "导出存货跌价准备明细")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportInventoryProvisionLineAsync([FromQuery] TaktInventoryProvisionLineQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _inventoryProvisionLineService.ExportInventoryProvisionLineAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
