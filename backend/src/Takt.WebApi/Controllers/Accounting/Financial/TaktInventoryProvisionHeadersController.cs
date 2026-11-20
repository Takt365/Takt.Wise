// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Accounting.Financial
// 文件名称：TaktInventoryProvisionHeadersController.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：存货跌价准备控制器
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
/// 存货跌价准备控制器
/// 提供存货跌价准备的 REST API
/// </summary>
[ApiModule(3, "财务核算")]
[Route("api/[controller]", Name = "存货跌价准备")]
public class TaktInventoryProvisionHeadersController : TaktControllerBase
{
    private readonly ITaktInventoryProvisionHeaderService _inventoryProvisionHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="inventoryProvisionHeaderService">存货跌价准备服务</param>
    public TaktInventoryProvisionHeadersController(ITaktInventoryProvisionHeaderService inventoryProvisionHeaderService)
    {
        _inventoryProvisionHeaderService = inventoryProvisionHeaderService;
    }

    /// <summary>
    /// 获取存货跌价准备列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:list", "存货跌价准备列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetInventoryProvisionHeaderListAsync([FromQuery] TaktInventoryProvisionHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _inventoryProvisionHeaderService.GetInventoryProvisionHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取存货跌价准备
    /// </summary>
    /// <param name="id">存货跌价准备ID</param>
    /// <returns>存货跌价准备DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:query", "存货跌价准备详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetInventoryProvisionHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _inventoryProvisionHeaderService.GetInventoryProvisionHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("存货跌价准备不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取存货跌价准备选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("accounting:financial:inventory:provision:query", "存货跌价准备选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetInventoryProvisionHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _inventoryProvisionHeaderService.GetInventoryProvisionHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建存货跌价准备
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>存货跌价准备DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:create", "创建存货跌价准备")]
    [HttpPost]
    public async Task<IActionResult> CreateInventoryProvisionHeaderAsync([FromBody] TaktInventoryProvisionHeaderCreateDto dto)
    {
        try
        {
            var result = await _inventoryProvisionHeaderService.CreateInventoryProvisionHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新存货跌价准备
    /// </summary>
    /// <param name="id">存货跌价准备ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>存货跌价准备DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:update", "更新存货跌价准备")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInventoryProvisionHeaderAsync(long id, [FromBody] TaktInventoryProvisionHeaderUpdateDto dto)
    {
        try
        {
            var result = await _inventoryProvisionHeaderService.UpdateInventoryProvisionHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除存货跌价准备
    /// </summary>
    /// <param name="id">存货跌价准备ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:delete", "删除存货跌价准备")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInventoryProvisionHeaderByIdAsync(long id)
    {
        try
        {
            await _inventoryProvisionHeaderService.DeleteInventoryProvisionHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除存货跌价准备
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:delete", "批量删除存货跌价准备")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteInventoryProvisionHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _inventoryProvisionHeaderService.DeleteInventoryProvisionHeaderBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新存货跌价准备状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>存货跌价准备DTO</returns>
    [TaktPermission("accounting:financial:inventory:provision:update", "更新存货跌价准备状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateInventoryProvisionHeaderStatusAsync([FromBody] TaktInventoryProvisionHeaderStatusDto dto)
    {
        try
        {
            var result = await _inventoryProvisionHeaderService.UpdateInventoryProvisionHeaderStatusAsync(dto);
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
    [TaktPermission("accounting:financial:inventory:provision:import", "获取存货跌价准备导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetInventoryProvisionHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _inventoryProvisionHeaderService.GetInventoryProvisionHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入存货跌价准备
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("accounting:financial:inventory:provision:import", "导入存货跌价准备")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportInventoryProvisionHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _inventoryProvisionHeaderService.ImportInventoryProvisionHeaderAsync(stream, sheetName);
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
    /// 导出存货跌价准备
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("accounting:financial:inventory:provision:export", "导出存货跌价准备")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportInventoryProvisionHeaderAsync([FromQuery] TaktInventoryProvisionHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _inventoryProvisionHeaderService.ExportInventoryProvisionHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
