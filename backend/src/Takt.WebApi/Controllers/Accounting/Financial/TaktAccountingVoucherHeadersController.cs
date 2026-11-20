// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Accounting.Financial
// 文件名称：TaktAccountingVoucherHeadersController.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：会计凭证控制器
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
/// 会计凭证控制器
/// 提供会计凭证的 REST API
/// </summary>
[ApiModule(3, "财务核算")]
[Route("api/[controller]", Name = "会计凭证")]
public class TaktAccountingVoucherHeadersController : TaktControllerBase
{
    private readonly ITaktAccountingVoucherHeaderService _accountingVoucherHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="accountingVoucherHeaderService">会计凭证服务</param>
    public TaktAccountingVoucherHeadersController(ITaktAccountingVoucherHeaderService accountingVoucherHeaderService)
    {
        _accountingVoucherHeaderService = accountingVoucherHeaderService;
    }

    /// <summary>
    /// 获取会计凭证列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("accounting:financial:voucher:list", "会计凭证列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetAccountingVoucherHeaderListAsync([FromQuery] TaktAccountingVoucherHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _accountingVoucherHeaderService.GetAccountingVoucherHeaderListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取会计凭证
    /// </summary>
    /// <param name="id">会计凭证ID</param>
    /// <returns>会计凭证DTO</returns>
    [TaktPermission("accounting:financial:voucher:query", "会计凭证详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetAccountingVoucherHeaderByIdAsync(long id)
    {
        try
        {
            var result = await _accountingVoucherHeaderService.GetAccountingVoucherHeaderByIdAsync(id);
            if (result == null)
            {
                return NotFound("会计凭证不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取会计凭证选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("accounting:financial:voucher:query", "会计凭证选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetAccountingVoucherHeaderOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _accountingVoucherHeaderService.GetAccountingVoucherHeaderOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建会计凭证
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>会计凭证DTO</returns>
    [TaktPermission("accounting:financial:voucher:create", "创建会计凭证")]
    [HttpPost]
    public async Task<IActionResult> CreateAccountingVoucherHeaderAsync([FromBody] TaktAccountingVoucherHeaderCreateDto dto)
    {
        try
        {
            var result = await _accountingVoucherHeaderService.CreateAccountingVoucherHeaderAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新会计凭证
    /// </summary>
    /// <param name="id">会计凭证ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>会计凭证DTO</returns>
    [TaktPermission("accounting:financial:voucher:update", "更新会计凭证")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAccountingVoucherHeaderAsync(long id, [FromBody] TaktAccountingVoucherHeaderUpdateDto dto)
    {
        try
        {
            var result = await _accountingVoucherHeaderService.UpdateAccountingVoucherHeaderAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除会计凭证
    /// </summary>
    /// <param name="id">会计凭证ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:voucher:delete", "删除会计凭证")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAccountingVoucherHeaderByIdAsync(long id)
    {
        try
        {
            await _accountingVoucherHeaderService.DeleteAccountingVoucherHeaderByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除会计凭证
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("accounting:financial:voucher:delete", "批量删除会计凭证")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteAccountingVoucherHeaderBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _accountingVoucherHeaderService.DeleteAccountingVoucherHeaderBatchAsync(ids);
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
    [TaktPermission("accounting:financial:voucher:import", "获取会计凭证导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetAccountingVoucherHeaderTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _accountingVoucherHeaderService.GetAccountingVoucherHeaderTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入会计凭证
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("accounting:financial:voucher:import", "导入会计凭证")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportAccountingVoucherHeaderAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _accountingVoucherHeaderService.ImportAccountingVoucherHeaderAsync(stream, sheetName);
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
    /// 导出会计凭证
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("accounting:financial:voucher:export", "导出会计凭证")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportAccountingVoucherHeaderAsync([FromQuery] TaktAccountingVoucherHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _accountingVoucherHeaderService.ExportAccountingVoucherHeaderAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
