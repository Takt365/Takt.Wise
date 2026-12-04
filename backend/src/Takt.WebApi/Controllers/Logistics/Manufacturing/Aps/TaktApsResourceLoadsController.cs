// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Aps
// 文件名称：TaktApsResourceLoadsController.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS资源负载控制器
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
/// APS资源负载控制器
/// 提供APS资源负载的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "APS资源负载")]
public class TaktApsResourceLoadsController : TaktControllerBase
{
    private readonly ITaktApsResourceLoadService _apsResourceLoadService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsResourceLoadService">APS资源负载服务</param>
    public TaktApsResourceLoadsController(ITaktApsResourceLoadService apsResourceLoadService)
    {
        _apsResourceLoadService = apsResourceLoadService;
    }

    /// <summary>
    /// 获取APS资源负载列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:list", "APS资源负载列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetApsResourceLoadListAsync([FromQuery] TaktApsResourceLoadQueryDto queryDto)
    {
        try
        {
            var result = await _apsResourceLoadService.GetApsResourceLoadListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取APS资源负载
    /// </summary>
    /// <param name="id">APS资源负载ID</param>
    /// <returns>APS资源负载DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:query", "APS资源负载详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetApsResourceLoadByIdAsync(long id)
    {
        try
        {
            var result = await _apsResourceLoadService.GetApsResourceLoadByIdAsync(id);
            if (result == null)
            {
                return NotFound("APS资源负载不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取APS资源负载选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:query", "APS资源负载选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetApsResourceLoadOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _apsResourceLoadService.GetApsResourceLoadOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建APS资源负载
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>APS资源负载DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:create", "创建APS资源负载")]
    [HttpPost]
    public async Task<IActionResult> CreateApsResourceLoadAsync([FromBody] TaktApsResourceLoadCreateDto dto)
    {
        try
        {
            var result = await _apsResourceLoadService.CreateApsResourceLoadAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS资源负载
    /// </summary>
    /// <param name="id">APS资源负载ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>APS资源负载DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:update", "更新APS资源负载")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateApsResourceLoadAsync(long id, [FromBody] TaktApsResourceLoadUpdateDto dto)
    {
        try
        {
            var result = await _apsResourceLoadService.UpdateApsResourceLoadAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除APS资源负载
    /// </summary>
    /// <param name="id">APS资源负载ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:delete", "删除APS资源负载")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteApsResourceLoadByIdAsync(long id)
    {
        try
        {
            await _apsResourceLoadService.DeleteApsResourceLoadByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除APS资源负载
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:delete", "批量删除APS资源负载")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteApsResourceLoadBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _apsResourceLoadService.DeleteApsResourceLoadBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新APS资源负载状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>APS资源负载DTO</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:update", "更新APS资源负载状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateApsResourceLoadStatusAsync([FromBody] TaktApsResourceLoadStatusDto dto)
    {
        try
        {
            var result = await _apsResourceLoadService.UpdateApsResourceLoadStatusAsync(dto);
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
    [TaktPermission("logistics:manufacturing:aps:resource:load:import", "获取APS资源负载导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetApsResourceLoadTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _apsResourceLoadService.GetApsResourceLoadTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入APS资源负载
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:import", "导入APS资源负载")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportApsResourceLoadAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _apsResourceLoadService.ImportApsResourceLoadAsync(stream, sheetName);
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
    /// 导出APS资源负载
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:manufacturing:aps:resource:load:export", "导出APS资源负载")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportApsResourceLoadAsync([FromQuery] TaktApsResourceLoadQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _apsResourceLoadService.ExportApsResourceLoadAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
