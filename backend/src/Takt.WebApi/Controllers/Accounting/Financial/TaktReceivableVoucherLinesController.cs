// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Accounting.Financial
// 文件名称：TaktReceivableVoucherLinesController.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：应收凭证明细控制器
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
/// 应收凭证明细控制器
/// 提供应收凭证明细的 REST API
/// </summary>
[ApiModule(3, "财务核算")]
[Route("api/[controller]", Name = "应收凭证明细")]
public class TaktReceivableVoucherLinesController : TaktControllerBase
{
    private readonly ITaktReceivableVoucherLineService _receivableVoucherLineService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="receivableVoucherLineService">应收凭证明细服务</param>
    public TaktReceivableVoucherLinesController(ITaktReceivableVoucherLineService receivableVoucherLineService)
    {
        _receivableVoucherLineService = receivableVoucherLineService;
    }

    /// <summary>
    /// 获取应收凭证明细列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("accounting:financial:receivable:voucher:list", "应收凭证明细列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetReceivableVoucherLineListAsync([FromQuery] TaktReceivableVoucherLineQueryDto queryDto)
    {
        try
        {
            var result = await _receivableVoucherLineService.GetReceivableVoucherLineListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取应收凭证明细
    /// </summary>
    /// <param name="id">应收凭证明细ID</param>
    /// <returns>应收凭证明细DTO</returns>
    [TaktPermission("accounting:financial:receivable:voucher:query", "应收凭证明细详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetReceivableVoucherLineByIdAsync(long id)
    {
        try
        {
            var result = await _receivableVoucherLineService.GetReceivableVoucherLineByIdAsync(id);
            if (result == null)
            {
                return NotFound("应收凭证明细不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取应收凭证明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("accounting:financial:receivable:voucher:query", "应收凭证明细选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetReceivableVoucherLineOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _receivableVoucherLineService.GetReceivableVoucherLineOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建应收凭证明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>应收凭证明细DTO</returns>
    [TaktPermission("accounting:financial:receivable:voucher:create", "创建应收凭证明细")]
    [HttpPost]
    public async Task<IActionResult> CreateReceivableVoucherLineAsync([FromBody] TaktReceivableVoucherLineCreateDto dto)
    {
        try
        {
            var result = await _receivableVoucherLineService.CreateReceivableVoucherLineAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新应收凭证明细
    /// </summary>
    /// <param name="id">应收凭证明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>应收凭证明细DTO</returns>
    [TaktPermission("accounting:financial:receivable:voucher:update", "更新应收凭证明细")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReceivableVoucherLineAsync(long id, [FromBody] TaktReceivableVoucherLineUpdateDto dto)
    {
        try
        {
            var result = await _receivableVoucherLineService.UpdateReceivableVoucherLineAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除应收凭证明细
    /// </summary>
    /// <param name="id">应收凭证明细ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:receivable:voucher:delete", "删除应收凭证明细")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReceivableVoucherLineByIdAsync(long id)
    {
        try
        {
            await _receivableVoucherLineService.DeleteReceivableVoucherLineByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除应收凭证明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:receivable:voucher:delete", "批量删除应收凭证明细")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteReceivableVoucherLineBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _receivableVoucherLineService.DeleteReceivableVoucherLineBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新应收凭证明细作废状态
    /// </summary>
    /// <param name="dto">作废 DTO</param>
    /// <returns>应收凭证明细DTO</returns>
    [TaktPermission("accounting:financial:receivable:voucher:update", "更新应收凭证明细作废状态")]
    [HttpPut("obsolete")]
    public async Task<IActionResult> UpdateReceivableVoucherLineObsoleteAsync([FromBody] TaktReceivableVoucherLineObsoleteDto dto)
    {
        try
        {
            var result = await _receivableVoucherLineService.UpdateReceivableVoucherLineObsoleteAsync(dto);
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
    [TaktPermission("accounting:financial:receivable:voucher:import", "获取应收凭证明细导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetReceivableVoucherLineTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _receivableVoucherLineService.GetReceivableVoucherLineTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入应收凭证明细
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("accounting:financial:receivable:voucher:import", "导入应收凭证明细")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportReceivableVoucherLineAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _receivableVoucherLineService.ImportReceivableVoucherLineAsync(stream, sheetName);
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
    /// 导出应收凭证明细
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("accounting:financial:receivable:voucher:export", "导出应收凭证明细")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportReceivableVoucherLineAsync([FromQuery] TaktReceivableVoucherLineQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _receivableVoucherLineService.ExportReceivableVoucherLineAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
