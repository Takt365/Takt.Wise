// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：ITaktSalesQuotationHeaderService.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Sales;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售报价应用服务接口
/// </summary>
public interface ITaktSalesQuotationHeaderService
{
    /// <summary>
    /// 获取销售报价列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktSalesQuotationHeaderDto>> GetSalesQuotationListAsync(TaktSalesQuotationHeaderQueryDto queryDto);

    /// <summary>
    /// 根据ID获取销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <returns>DTO</returns>
    Task<TaktSalesQuotationHeaderDto?> GetSalesQuotationByIdAsync(long id);

    /// <summary>
    /// 获取销售报价选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetSalesQuotationOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建销售报价
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktSalesQuotationHeaderDto> CreateSalesQuotationAsync(TaktSalesQuotationHeaderCreateDto dto);

    /// <summary>
    /// 更新销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktSalesQuotationHeaderDto> UpdateSalesQuotationAsync(long id, TaktSalesQuotationHeaderUpdateDto dto);

    /// <summary>
    /// 删除销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <returns>任务</returns>
    Task DeleteSalesQuotationByIdAsync(long id);

    /// <summary>
    /// 批量删除销售报价
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteSalesQuotationBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新销售报价状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktSalesQuotationHeaderDto> UpdateSalesQuotationStatusAsync(TaktSalesQuotationHeaderStatusDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetSalesQuotationTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入销售报价
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportSalesQuotationAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出销售报价
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportSalesQuotationAsync(TaktSalesQuotationHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 按 BOM 构成 + 工艺路线/标准工时重算：写入 Component/Operation，汇总回填 Product（含模具装备）
    /// </summary>
    /// <param name="id">销售报价主表 Id</param>
    /// <returns>重算后的报价 DTO</returns>
    Task<TaktSalesQuotationHeaderDto> RecalculateSalesQuotationCostAsync(long id);

    /// <summary>
    /// 按成品/半成品行获取 BOM 构成明细快照
    /// </summary>
    /// <param name="salesQuotationProductId">成品/半成品行 Id</param>
    /// <returns>BOM 构成明细</returns>
    Task<List<TaktSalesQuotationComponentDto>> GetSalesQuotationComponentsByProductIdAsync(long salesQuotationProductId);

    /// <summary>
    /// 按成品行获取工序快照
    /// </summary>
    Task<List<TaktSalesQuotationOperationDto>> GetSalesQuotationOperationsByProductIdAsync(long salesQuotationProductId);

    /// <summary>
    /// 按成品行获取模具装备明细
    /// </summary>
    Task<List<TaktSalesQuotationToolingDto>> GetSalesQuotationToolingsByProductIdAsync(long salesQuotationProductId);

    /// <summary>
    /// 按工厂物料预览上月 BOM 构成、标准工时与模具装备清单（不落库）
    /// </summary>
    /// <param name="materialCode">物料编码（DictValue）</param>
    /// <param name="plantCode">工厂代码（ExtValue）</param>
    /// <param name="laborHourRate">人工小时费率</param>
    /// <param name="manufacturingHourRate">制造小时费率</param>
    /// <returns>构成、工序、模具装备</returns>
    Task<TaktSalesQuotationMaterialBreakdownDto> PreviewSalesQuotationMaterialBreakdownAsync(
        string materialCode,
        string plantCode,
        decimal laborHourRate,
        decimal manufacturingHourRate);

    /// <summary>
    /// 按机种预览上月成品/半成品行；includeBomDetails=true 时再带 BOM（分页）、工序和去重模具装备
    /// </summary>
    /// <param name="modelCode">机种编码</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="laborHourRate">人工小时费率</param>
    /// <param name="manufacturingHourRate">制造小时费率</param>
    /// <param name="includeBomDetails">是否返回构成/工序/模具装备（false 仅成品行）</param>
    /// <param name="componentPageIndex">构成页码（从 1）</param>
    /// <param name="componentPageSize">构成每页大小</param>
    /// <param name="shareJudgmentOnly">true=仅返回采购件 F 判定行（共通/专用详情用）</param>
    /// <returns>成品行、组件（当前页）、工序、模具装备</returns>
    Task<TaktSalesQuotationModelBreakdownDto> PreviewSalesQuotationModelBreakdownAsync(
        string modelCode,
        string plantCode,
        decimal laborHourRate,
        decimal manufacturingHourRate,
        bool includeBomDetails = true,
        int componentPageIndex = 1,
        int componentPageSize = 100,
        bool shareJudgmentOnly = false);

    /// <summary>
    /// 保存成品行模具装备明细（整表替换）并触发重算
    /// </summary>
    Task<TaktSalesQuotationHeaderDto> SaveSalesQuotationToolingsAsync(TaktSalesQuotationToolingSaveDto dto);

    /// <summary>
    /// 更新产品行利润率并触发重算
    /// </summary>
    Task<TaktSalesQuotationHeaderDto> UpdateSalesQuotationProductProfitRateAsync(TaktSalesQuotationProductProfitDto dto);

    /// <summary>
    /// 提交销售报价审批
    /// </summary>
    Task<TaktSalesQuotationHeaderDto> SubmitSalesQuotationForApprovalAsync(long id);

    /// <summary>
    /// 客户确认（报价状态→已接受）
    /// </summary>
    Task<TaktSalesQuotationHeaderDto> ConfirmSalesQuotationAsync(long id);

    /// <summary>
    /// 报价转销售订单
    /// </summary>
    Task<TaktSalesQuotationHeaderDto> ConvertSalesQuotationToOrderAsync(TaktSalesQuotationConvertToOrderDto dto);
}
