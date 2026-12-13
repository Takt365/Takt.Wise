// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation.Chain
// 文件名称：ITaktQualityChainOrchestrator.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：品质编排接口（工单→IPQC、销售订单→FQC）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Quality.Operation;

namespace Takt.Application.Services.Logistics.Quality.Operation.Chain;

/// <summary>
/// 品质编排：IPQC 手工可选；FQC 发货必须有（幂等确保）
/// </summary>
public interface ITaktQualityChainOrchestrator
{
    /// <summary>
    /// 按生产工单手工生成 IPQC 制程检验草稿（非必须）
    /// </summary>
    /// <param name="request">请求</param>
    /// <returns>IPQC 结果</returns>
    Task<TaktIpqcFromProductionOrderResultDto> CreateIpqcFromProductionOrderAsync(TaktIpqcFromProductionOrderRequestDto request);

    /// <summary>
    /// 按销售订单确保 FQC（已存在则返回现有；发货编排强制调用）
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    /// <returns>FQC 结果</returns>
    Task<TaktFqcFromSalesOrderResultDto> CreateFqcFromSalesOrderAsync(long salesOrderHeaderId);
}
