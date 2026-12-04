// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：ITaktProcurementRoundingService.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：采购舍入服务接口。合并采购申请、采购询价、采购订单的税码舍入
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.Logistics.Procurement;

namespace Takt.Application.Services.Logistics.Procurement;

/// <summary>
/// 采购舍入服务。采购申请、采购询价、采购订单共用这一套税码舍入。
/// </summary>
public interface ITaktProcurementRoundingService
{
    /// <summary>
    /// 解析税码对应的百分比。同一税码各语言 ExtValue 必须一致。
    /// </summary>
    /// <param name="taxCode">税码，如 J2</param>
    /// <returns>百分比整数</returns>
    Task<int> ResolveRatePercentAsync(string? taxCode);

    /// <summary>
    /// 按税码计算采购申请表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    Task<TaktPurchaseRequestRoundingResultDto> CalculatePurchaseRequestRoundingAsync(TaktPurchaseRequestRoundingRequestDto dto);

    /// <summary>
    /// 按税码计算采购询价表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    Task<TaktPurchaseInquiryRoundingResultDto> CalculatePurchaseInquiryRoundingAsync(TaktPurchaseInquiryRoundingRequestDto dto);

    /// <summary>
    /// 按税码计算采购订单表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    Task<TaktPurchaseOrderRoundingResultDto> CalculatePurchaseOrderRoundingAsync(TaktPurchaseOrderRoundingRequestDto dto);

    /// <summary>
    /// 校验采购订单税码。总数量、总金额、税费总金额、实付金额由明细回填，此处先清零。
    /// </summary>
    /// <param name="header">采购订单</param>
    /// <returns>任务</returns>
    Task ApplyPurchaseHeaderAsync(TaktPurchaseOrderHeader header);

    /// <summary>
    /// 按数量、单价、价格单位和税码百分比回填采购订单行税码与金额。
    /// </summary>
    /// <param name="line">采购订单行</param>
    /// <param name="taxCode">主表税码</param>
    /// <param name="ratePercent">百分比整数</param>
    void ApplyPurchaseLine(TaktPurchaseOrderLine line, string taxCode, int ratePercent);

    /// <summary>
    /// 回填采购申请行的未税金额、税费、含税金额、请购金额。
    /// </summary>
    /// <param name="line">采购申请行</param>
    /// <param name="ratePercent">税码百分比</param>
    void ApplyPurchaseRequestLine(TaktPurchaseRequestLine line, int ratePercent);

    /// <summary>
    /// 按未作废明细回填申请总数量、申请总金额、税费总金额。
    /// </summary>
    /// <param name="header">采购申请</param>
    /// <param name="lines">明细，含已作废行</param>
    void ApplyPurchaseRequestHeader(TaktPurchaseRequestHeader header, IEnumerable<TaktPurchaseRequestLine> lines);

    /// <summary>
    /// 回填采购询价行的未税金额、税费、含税金额、询价金额。
    /// </summary>
    /// <param name="line">采购询价行</param>
    /// <param name="ratePercent">税码百分比</param>
    void ApplyPurchaseInquiryLine(TaktPurchaseInquiryLine line, int ratePercent);

    /// <summary>
    /// 按未作废明细回填询价总数量、询价总金额、税费总金额。
    /// </summary>
    /// <param name="header">采购询价</param>
    /// <param name="lines">明细，含已作废行</param>
    void ApplyPurchaseInquiryHeader(TaktPurchaseInquiryHeader header, IEnumerable<TaktPurchaseInquiryLine> lines);

    /// <summary>
    /// 按未作废明细回填采购订单总数量、订单总金额、税费总金额、实付金额。实付金额 = 订单总金额 + 税费总金额。
    /// </summary>
    /// <param name="header">采购订单</param>
    /// <param name="lines">明细，含已作废行</param>
    void ApplyPurchaseOrderHeader(TaktPurchaseOrderHeader header, IEnumerable<TaktPurchaseOrderLine> lines);
}
