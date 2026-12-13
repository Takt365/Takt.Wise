// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales.Chain
// 文件名称：ITaktSalesChainOrchestrator.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：销售履约编排接口（发货 601 / POD / 开票 / 应收 / 核销）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Sales;

namespace Takt.Application.Services.Logistics.Sales.Chain;

/// <summary>
/// 销售履约编排：物料凭证发货、POD 签收、开票、应收与核销（复用现有实体；报价审批/转单不在此重写）
/// </summary>
public interface ITaktSalesChainOrchestrator
{
    /// <summary>
    /// 按销售订单生成物料凭证（移动类型 601）；关联 SO 写入 ReferenceDocument*
    /// </summary>
    /// <param name="request">发货请求</param>
    /// <returns>物料凭证结果</returns>
    Task<TaktDeliveryResultDto> PostDeliveryFromSalesOrderAsync(TaktDeliveryFromSalesOrderRequestDto request);

    /// <summary>
    /// POD 签收：更新销售订单 DeliveryStatus=2（全部交货）
    /// </summary>
    /// <param name="request">签收请求</param>
    /// <returns>异步任务</returns>
    Task ConfirmProofOfDeliveryAsync(TaktProofOfDeliveryRequestDto request);

    /// <summary>
    /// 按销售订单生成销售开票
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    /// <returns>开票结果</returns>
    Task<TaktBillingFromSalesOrderResultDto> CreateBillingFromSalesOrderAsync(long salesOrderHeaderId);

    /// <summary>
    /// 按销售开票生成应收凭证
    /// </summary>
    /// <param name="salesBillingHeaderId">销售开票主键</param>
    /// <returns>应收结果</returns>
    Task<TaktReceivableFromBillingResultDto> CreateReceivableFromBillingAsync(long salesBillingHeaderId);

    /// <summary>
    /// 应收核销：写行级 ClearingDate / ClearingVoucherCode
    /// </summary>
    /// <param name="receivableVoucherHeaderId">应收凭证主键</param>
    /// <param name="request">核销请求</param>
    /// <returns>异步任务</returns>
    Task ClearReceivableAsync(long receivableVoucherHeaderId, TaktClearReceivableVoucherRequestDto? request);
}
