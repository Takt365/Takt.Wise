// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Aps
// 文件名称：TaktApsOrderSplitMergesController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS订单拆分与合并控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Application.Services.Logistics.Manufacturing.Aps;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Aps;

/// <summary>
/// APS订单拆分与合并控制器
/// 提供APS订单拆分与合并的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "APS订单拆分与合并")]
public class TaktApsOrderSplitMergesController : TaktControllerBase
{
    private readonly ITaktApsOrderSplitMergeService _apsOrderSplitMergeService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsOrderSplitMergeService">APS订单拆分与合并服务</param>
    public TaktApsOrderSplitMergesController(ITaktApsOrderSplitMergeService apsOrderSplitMergeService)
    {
        _apsOrderSplitMergeService = apsOrderSplitMergeService;
    }

    /// <summary>
    /// 获取APS订单拆分与合并列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:list", "APS订单拆分与合并列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetApsOrderSplitMergeListAsync([FromQuery] TaktApsOrderSplitMergeQueryDto queryDto)
    {
        try
        {
            var result = await _apsOrderSplitMergeService.GetApsOrderSplitMergeListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取APS订单拆分与合并
    /// </summary>
    /// <param name="id">APS订单拆分与合并ID</param>
    /// <returns>APS订单拆分与合并DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:query", "APS订单拆分与合并详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetApsOrderSplitMergeByIdAsync(long id)
    {
        try
        {
            var result = await _apsOrderSplitMergeService.GetApsOrderSplitMergeByIdAsync(id);
            if (result == null)
            {
                return NotFound("APS订单拆分与合并不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取APS订单拆分与合并选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:query", "APS订单拆分与合并选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetApsOrderSplitMergeOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _apsOrderSplitMergeService.GetApsOrderSplitMergeOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建APS订单拆分与合并
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>APS订单拆分与合并DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:create", "创建APS订单拆分与合并")]
    [HttpPost]
    public async Task<IActionResult> CreateApsOrderSplitMergeAsync([FromBody] TaktApsOrderSplitMergeCreateDto dto)
    {
        try
        {
            var result = await _apsOrderSplitMergeService.CreateApsOrderSplitMergeAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS订单拆分与合并
    /// </summary>
    /// <param name="id">APS订单拆分与合并ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>APS订单拆分与合并DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:update", "更新APS订单拆分与合并")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateApsOrderSplitMergeAsync(long id, [FromBody] TaktApsOrderSplitMergeUpdateDto dto)
    {
        try
        {
            var result = await _apsOrderSplitMergeService.UpdateApsOrderSplitMergeAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除APS订单拆分与合并
    /// </summary>
    /// <param name="id">APS订单拆分与合并ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:delete", "删除APS订单拆分与合并")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApsOrderSplitMergeByIdAsync(long id)
    {
        try
        {
            await _apsOrderSplitMergeService.DeleteApsOrderSplitMergeByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除APS订单拆分与合并
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:delete", "批量删除APS订单拆分与合并")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteApsOrderSplitMergeBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _apsOrderSplitMergeService.DeleteApsOrderSplitMergeBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS订单拆分与合并状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>APS订单拆分与合并DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:update", "更新APS订单拆分与合并状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateApsOrderSplitMergeStatusAsync([FromBody] TaktApsOrderSplitMergeStatusDto dto)
    {
        try
        {
            var result = await _apsOrderSplitMergeService.UpdateApsOrderSplitMergeStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:import", "获取APS订单拆分与合并导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetApsOrderSplitMergeTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _apsOrderSplitMergeService.GetApsOrderSplitMergeTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入APS订单拆分与合并
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:import", "导入APS订单拆分与合并")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportApsOrderSplitMergeAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _apsOrderSplitMergeService.ImportApsOrderSplitMergeAsync(stream, sheetName);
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
    /// 导出APS订单拆分与合并
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:aps:order:split:merge:export", "导出APS订单拆分与合并")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportApsOrderSplitMergeAsync([FromQuery] TaktApsOrderSplitMergeQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _apsOrderSplitMergeService.ExportApsOrderSplitMergeAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
