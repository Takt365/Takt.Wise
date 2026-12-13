// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Sales
// 文件名称：TaktSalesQuotationHeadersController.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价控制器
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
/// 销售报价控制器
/// 提供销售报价的 REST API
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "销售报价")]
public class TaktSalesQuotationHeadersController : TaktControllerBase
{
    private readonly ITaktSalesQuotationHeaderService _salesQuotationHeaderService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesQuotationHeaderService">销售报价服务</param>
    public TaktSalesQuotationHeadersController(ITaktSalesQuotationHeaderService salesQuotationHeaderService)
    {
        _salesQuotationHeaderService = salesQuotationHeaderService;
    }

    /// <summary>
    /// 获取销售报价列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    [TaktPermission("logistics:sales:quotation:list", "销售报价列表")]
    [HttpGet("list")]
    public async Task<IActionResult> GetSalesQuotationListAsync([FromQuery] TaktSalesQuotationHeaderQueryDto queryDto)
    {
        try
        {
            var result = await _salesQuotationHeaderService.GetSalesQuotationListAsync(queryDto);
            return Success(result.Data, result.Total, result.PageIndex, result.PageSize, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 根据ID获取销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <returns>销售报价DTO</returns>
    [TaktPermission("logistics:sales:quotation:query", "销售报价详情")]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetSalesQuotationByIdAsync(long id)
    {
        try
        {
            var result = await _salesQuotationHeaderService.GetSalesQuotationByIdAsync(id);
            if (result == null)
            {
                return NotFound("销售报价不存在");
            }
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 获取销售报价选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    [TaktPermission("logistics:sales:quotation:query", "销售报价选项")]
    [HttpGet("options")]
    public async Task<IActionResult> GetSalesQuotationOptionsAsync([FromQuery] string? plantCode = null, [FromQuery] string? keyword = null)
    {
        try
        {
            var result = await _salesQuotationHeaderService.GetSalesQuotationOptionsAsync(plantCode, keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 创建销售报价
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>销售报价DTO</returns>
    [TaktPermission("logistics:sales:quotation:create", "创建销售报价")]
    [HttpPost]
    public async Task<IActionResult> CreateSalesQuotationAsync([FromBody] TaktSalesQuotationHeaderCreateDto dto)
    {
        try
        {
            var result = await _salesQuotationHeaderService.CreateSalesQuotationAsync(dto);
            return Success(result, "创建成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>销售报价DTO</returns>
    [TaktPermission("logistics:sales:quotation:update", "更新销售报价")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSalesQuotationAsync(long id, [FromBody] TaktSalesQuotationHeaderUpdateDto dto)
    {
        try
        {
            var result = await _salesQuotationHeaderService.UpdateSalesQuotationAsync(id, dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// BOM 驱动重算销售报价成本
    /// </summary>
    /// <param name="id">销售报价主表 Id</param>
    /// <returns>重算后的报价</returns>
    [TaktPermission("logistics:sales:quotation:update", "重算销售报价成本")]
    [HttpPost("{id}/recalculate-cost")]
    public async Task<IActionResult> RecalculateSalesQuotationCostAsync(long id)
    {
        try
        {
            var result = await _salesQuotationHeaderService.RecalculateSalesQuotationCostAsync(id);
            return Success(result, "重算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 按工厂物料预览上月 BOM 构成、标准工时与模具装备清单
    /// </summary>
    /// <param name="materialCode">物料编码</param>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="laborHourRate">人工小时费率</param>
    /// <param name="manufacturingHourRate">制造小时费率</param>
    /// <returns>构成、工序、模具装备</returns>
    [TaktPermission("logistics:sales:quotation:query", "销售报价物料分解预览")]
    [HttpGet("material-breakdown")]
    public async Task<IActionResult> PreviewSalesQuotationMaterialBreakdownAsync(
        [FromQuery] string materialCode,
        [FromQuery] string plantCode,
        [FromQuery] decimal laborHourRate = 0,
        [FromQuery] decimal manufacturingHourRate = 0)
    {
        try
        {
            var result = await _salesQuotationHeaderService.PreviewSalesQuotationMaterialBreakdownAsync(
                materialCode,
                plantCode,
                laborHourRate,
                manufacturingHourRate);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 按机种预览上月成品/半成品、各自 BOM、工序和去重模具装备
    /// </summary>
    /// <param name="modelCode">机种编码</param>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="laborHourRate">人工小时费率</param>
    /// <param name="manufacturingHourRate">制造小时费率</param>
    /// <param name="includeBomDetails">是否返回构成/工序/模具装备；false 仅成品行</param>
    /// <param name="componentPageIndex">构成页码（从 1）</param>
    /// <param name="componentPageSize">构成每页大小（clamp）</param>
    /// <param name="shareJudgmentOnly">true=仅采购件 F 判定行</param>
    /// <returns>成品行、组件（当前页）、工序、模具装备</returns>
    [TaktPermission("logistics:sales:quotation:query", "销售报价机种分解预览")]
    [HttpGet("model-breakdown")]
    public async Task<IActionResult> PreviewSalesQuotationModelBreakdownAsync(
        [FromQuery] string modelCode,
        [FromQuery] string plantCode,
        [FromQuery] decimal laborHourRate = 0,
        [FromQuery] decimal manufacturingHourRate = 0,
        [FromQuery] bool includeBomDetails = true,
        [FromQuery] int componentPageIndex = 1,
        [FromQuery] int componentPageSize = 100,
        [FromQuery] bool shareJudgmentOnly = false)
    {
        try
        {
            var result = await _salesQuotationHeaderService.PreviewSalesQuotationModelBreakdownAsync(
                modelCode,
                plantCode,
                laborHourRate,
                manufacturingHourRate,
                includeBomDetails,
                componentPageIndex,
                componentPageSize,
                shareJudgmentOnly);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 按成品/半成品行获取 BOM 构成明细快照
    /// </summary>
    /// <param name="lineId">成品/半成品行 Id</param>
    /// <returns>BOM 构成明细列表</returns>
    [TaktPermission("logistics:sales:quotation:query", "销售报价BOM构成明细")]
    [HttpGet("components")]
    public async Task<IActionResult> GetSalesQuotationComponentsByProductIdAsync([FromQuery] long productId)
    {
        try
        {
            var result = await _salesQuotationHeaderService.GetSalesQuotationComponentsByProductIdAsync(productId);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 按成品行获取工序快照
    /// </summary>
    [TaktPermission("logistics:sales:quotation:query", "销售报价工序明细")]
    [HttpGet("operations")]
    public async Task<IActionResult> GetSalesQuotationOperationsByProductIdAsync([FromQuery] long productId)
    {
        try
        {
            var result = await _salesQuotationHeaderService.GetSalesQuotationOperationsByProductIdAsync(productId);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 按成品行获取模具装备明细
    /// </summary>
    [TaktPermission("logistics:sales:quotation:query", "销售报价模具装备明细")]
    [HttpGet("toolings")]
    public async Task<IActionResult> GetSalesQuotationToolingsByProductIdAsync([FromQuery] long productId)
    {
        try
        {
            var result = await _salesQuotationHeaderService.GetSalesQuotationToolingsByProductIdAsync(productId);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 保存成品行模具装备明细并重算
    /// </summary>
    [TaktPermission("logistics:sales:quotation:update", "保存销售报价模具装备明细")]
    [HttpPut("toolings")]
    public async Task<IActionResult> SaveSalesQuotationToolingsAsync([FromBody] TaktSalesQuotationToolingSaveDto dto)
    {
        try
        {
            var result = await _salesQuotationHeaderService.SaveSalesQuotationToolingsAsync(dto);
            return Success(result, "保存成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新产品行利润率并重算（汇总落在 Product）
    /// </summary>
    [TaktPermission("logistics:sales:quotation:update", "更新报价利润率")]
    [HttpPut("profit-rate")]
    public async Task<IActionResult> UpdateSalesQuotationProductProfitRateAsync([FromBody] TaktSalesQuotationProductProfitDto dto)
    {
        try
        {
            var result = await _salesQuotationHeaderService.UpdateSalesQuotationProductProfitRateAsync(dto);
            return Success(result, "更新成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 提交销售报价审批
    /// </summary>
    [TaktPermission("logistics:sales:quotation:submit", "提交销售报价审批")]
    [HttpPost("{id}/submit")]
    public async Task<IActionResult> SubmitSalesQuotationForApprovalAsync(long id)
    {
        try
        {
            var result = await _salesQuotationHeaderService.SubmitSalesQuotationForApprovalAsync(id);
            return Success(result, "提交成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 客户确认销售报价
    /// </summary>
    [TaktPermission("logistics:sales:quotation:confirm", "客户确认销售报价")]
    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> ConfirmSalesQuotationAsync(long id)
    {
        try
        {
            var result = await _salesQuotationHeaderService.ConfirmSalesQuotationAsync(id);
            return Success(result, "确认成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 报价转销售订单
    /// </summary>
    [TaktPermission("logistics:sales:quotation:convert", "报价转销售订单")]
    [HttpPost("convert-to-order")]
    public async Task<IActionResult> ConvertSalesQuotationToOrderAsync([FromBody] TaktSalesQuotationConvertToOrderDto dto)
    {
        try
        {
            var result = await _salesQuotationHeaderService.ConvertSalesQuotationToOrderAsync(dto);
            return Success(result, "转单成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 删除销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:sales:quotation:delete", "删除销售报价")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalesQuotationByIdAsync(long id)
    {
        try
        {
            await _salesQuotationHeaderService.DeleteSalesQuotationByIdAsync(id);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 批量删除销售报价
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>操作结果</returns>
    [TaktPermission("logistics:sales:quotation:delete", "批量删除销售报价")]
    [HttpDelete("batch")]
    public async Task<IActionResult> DeleteSalesQuotationBatchAsync([FromBody] IEnumerable<long> ids)
    {
        try
        {
            await _salesQuotationHeaderService.DeleteSalesQuotationBatchAsync(ids);
            return Success("删除成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 更新销售报价状态
    /// </summary>
    /// <param name="dto">状态 DTO</param>
    /// <returns>销售报价DTO</returns>
    [TaktPermission("logistics:sales:quotation:update", "更新销售报价状态")]
    [HttpPut("status")]
    public async Task<IActionResult> UpdateSalesQuotationStatusAsync([FromBody] TaktSalesQuotationHeaderStatusDto dto)
    {
        try
        {
            var result = await _salesQuotationHeaderService.UpdateSalesQuotationStatusAsync(dto);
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
    [TaktPermission("logistics:sales:quotation:import", "获取销售报价导入模板")]
    [HttpGet("template")]
    public async Task<IActionResult> GetSalesQuotationTemplateAsync([FromQuery] string? sheetName = null, [FromQuery] string? templateName = null)
    {
        try
        {
            var (resultFileName, content) = await _salesQuotationHeaderService.GetSalesQuotationTemplateAsync(sheetName, templateName);
            return File(content, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 导入销售报价
    /// </summary>
    /// <param name="file">Excel文件</param>
    /// <returns>导入结果</returns>
    [TaktPermission("logistics:sales:quotation:import", "导入销售报价")]
    [HttpPost("import")]
    public async Task<IActionResult> ImportSalesQuotationAsync(IFormFile file, [FromQuery] string? sheetName = null)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("请选择要导入的文件");
            }

            await using var stream = file.OpenReadStream();
            var (success, fail, errors) = await _salesQuotationHeaderService.ImportSalesQuotationAsync(stream, sheetName);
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
    /// 导出销售报价
    /// </summary>
    /// <returns>Excel文件</returns>
    [TaktPermission("logistics:sales:quotation:export", "导出销售报价")]
    [HttpGet("export")]
    public async Task<IActionResult> ExportSalesQuotationAsync([FromQuery] TaktSalesQuotationHeaderQueryDto? query = null, [FromQuery] string? sheetName = null, [FromQuery] string? exportName = null)
    {
        try
        {
            var (resultFileName, fileContent) = await _salesQuotationHeaderService.ExportSalesQuotationAsync(query, sheetName, exportName);
            return File(fileContent, TaktExcelHelper.ExcelContentType, resultFileName);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
