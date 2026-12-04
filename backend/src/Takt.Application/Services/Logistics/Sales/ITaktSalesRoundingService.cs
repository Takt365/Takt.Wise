// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：ITaktSalesRoundingService.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：销售舍入服务接口。合并销售订单、销售报价的税码舍入
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.Logistics.Sales;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售舍入服务。销售订单、销售报价共用这一套税码舍入。
/// </summary>
public interface ITaktSalesRoundingService
{
    /// <summary>
    /// 解析税码对应的百分比。同一税码各语言 ExtValue 必须一致。
    /// </summary>
    /// <param name="taxCode">税码，如 J2</param>
    /// <returns>百分比整数</returns>
    Task<int> ResolveRatePercentAsync(string? taxCode);

    /// <summary>
    /// 按税码计算销售订单表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    Task<TaktSalesOrderRoundingResultDto> CalculateSalesOrderRoundingAsync(TaktSalesOrderRoundingRequestDto dto);

    /// <summary>
    /// 按税码计算销售报价表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码、主表折扣与明细数量、单价、折扣</param>
    /// <returns>计算结果</returns>
    Task<TaktSalesQuotationRoundingResultDto> CalculateSalesQuotationRoundingAsync(TaktSalesQuotationRoundingRequestDto dto);

    /// <summary>
    /// 校验销售订单税码。总数量、总金额、税费总金额、实付金额由明细回填，此处先清零。
    /// </summary>
    /// <param name="header">销售订单</param>
    /// <returns>任务</returns>
    Task ApplySalesHeaderAsync(TaktSalesOrderHeader header);

    /// <summary>
    /// 按数量、单价、价格单位和税码百分比回填销售订单行金额。
    /// </summary>
    /// <param name="line">销售订单行</param>
    /// <param name="ratePercent">百分比整数</param>
    void ApplySalesLine(TaktSalesOrderLine line, int ratePercent);

    /// <summary>
    /// 按未作废明细回填销售订单总数量、订单总金额、税费总金额、实付金额。实付金额 = 订单总金额 + 税费总金额。
    /// </summary>
    /// <param name="header">销售订单</param>
    /// <param name="lines">明细，含已作废行</param>
    void ApplySalesOrderHeader(TaktSalesOrderHeader header, IEnumerable<TaktSalesOrderLine> lines);

    /// <summary>
    /// 回填销售报价行的折扣、未税、税费、含税和三套报价金额。
    /// </summary>
    /// <param name="line">销售报价成品行</param>
    /// <param name="ratePercent">税码百分比</param>
    void ApplySalesQuotationLine(TaktSalesQuotationProduct line, int ratePercent);

    /// <summary>
    /// 按未作废明细回填报价总数量、税费总金额和三套报价总金额、实付金额。
    /// </summary>
    /// <param name="header">销售报价</param>
    /// <param name="lines">明细，含已作废行</param>
    /// <param name="ratePercent">税码百分比</param>
    void ApplySalesQuotationHeader(TaktSalesQuotationHeader header, IEnumerable<TaktSalesQuotationProduct> lines, int ratePercent);
}
