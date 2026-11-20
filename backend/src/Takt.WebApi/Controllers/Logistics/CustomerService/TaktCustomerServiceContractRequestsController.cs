// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.CustomerService
// 文件名称：TaktCustomerServiceContractRequestsController.cs
// 创建时间：2026-08-28
// 创建人：Takt365(Cursor AI)
// 功能描述：服务请求控制器
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.CustomerService;
using Takt.Application.Services.Logistics.CustomerService;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.CustomerService;

/// <summary>
/// 服务请求控制器
/// 提供服务请求的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "服务请求")]
public class TaktCustomerServiceContractRequestsController : TaktControllerBase
{
    private readonly ITaktCustomerServiceContractRequestService _customerServiceContractRequestService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="customerServiceContractRequestService">服务请求服务</param>
    public TaktCustomerServiceContractRequestsController(ITaktCustomerServiceContractRequestService customerServiceContractRequestService)
    {
        _customerServiceContractRequestService = customerServiceContractRequestService;
    }

    /// <summary>
    /// 获取服务请求列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:customer:service:request:list", "服务请求列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetCustomerServiceRequestListAsync([FromQuery] TaktCustomerServiceContractRequestQueryDto queryDto)
    {
        try
        {
            var result = await _customerServiceContractRequestService.GetCustomerServiceRequestListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取服务请求
    /// </summary>
    /// <param name="id">服务请求ID</param>
    /// <returns>服务请求DTO</returns>
    [TaktPermission("logistics:customer:service:request:query", "服务请求详情")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomerServiceRequestByIdAsync(long id)
    {
        try
        {
            var result = await _customerServiceContractRequestService.GetCustomerServiceRequestByIdAsync(id);
            if (result == null)
            {
                return NotFound("服务请求不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取服务请求选项列表
    /// </summary>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:customer:service:request:query", "服务请求选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetCustomerServiceRequestOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _customerServiceContractRequestService.GetCustomerServiceRequestOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建服务请求
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>服务请求DTO</returns>
    [TaktPermission("logistics:customer:service:request:create", "创建服务请求")]
    [HttpPost]
    public async Task<IActionResult> CreateCustomerServiceRequestAsync([FromBody] TaktCustomerServiceContractRequestCreateDto dto)
    {
        try
        {
            var result = await _customerServiceContractRequestService.CreateCustomerServiceRequestAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新服务请求
    /// </summary>
    /// <param name="id">服务请求ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>服务请求DTO</returns>
    [TaktPermission("logistics:customer:service:request:update", "更新服务请求")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomerServiceRequestAsync(long id, [FromBody] TaktCustomerServiceContractRequestUpdateDto dto)
    {
        try
        {
            var result = await _customerServiceContractRequestService.UpdateCustomerServiceRequestAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除服务请求
    /// </summary>
    /// <param name="id">服务请求ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:customer:service:request:delete", "删除服务请求")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomerServiceRequestByIdAsync(long id)
    {
        try
        {
            await _customerServiceContractRequestService.DeleteCustomerServiceRequestByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除服务请求
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:customer:service:request:delete", "批量删除服务请求")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteCustomerServiceRequestBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _customerServiceContractRequestService.DeleteCustomerServiceRequestBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新服务请求状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>服务请求DTO</returns>
    [TaktPermission("logistics:customer:service:request:update", "更新服务请求状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateCustomerServiceRequestStatusAsync([FromBody] TaktCustomerServiceContractRequestStatusDto dto)
    {
        try
        {
            var result = await _customerServiceContractRequestService.UpdateCustomerServiceRequestStatusAsync(dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新服务请求排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>服务请求DTO</returns>
    [TaktPermission("logistics:customer:service:request:update", "更新服务请求排序")]
    [HttpPut("sort")]
    public async Task<IActionResult> UpdateCustomerServiceRequestSortAsync([FromBody] TaktCustomerServiceRequestSortDto dto)
    {
        try
        {
            var result = await _customerServiceContractRequestService.UpdateCustomerServiceRequestSortAsync(dto);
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
    [TaktPermission("logistics:customer:service:request:import", "获取服务请求导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetCustomerServiceRequestTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _customerServiceContractRequestService.GetCustomerServiceRequestTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入服务请求
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:customer:service:request:import", "导入服务请求")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportCustomerServiceRequestAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _customerServiceContractRequestService.ImportCustomerServiceRequestAsync(stream, sheetName);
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
    /// 导出服务请求
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:customer:service:request:export", "导出服务请求")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportCustomerServiceRequestAsync([FromQuery] TaktCustomerServiceContractRequestQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _customerServiceContractRequestService.ExportCustomerServiceRequestAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
