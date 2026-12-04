// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Output
// 文件名称：TaktPcbaOutputLineDerivedFieldsHelper.cs
// 创建时间：2026-07-06
// 创建人：Takt365(Cursor AI)
// 功能描述：PCBA日报明细派生字段；累计完成数按同一工单+PCB板别+面板别合计当日完成数（保存时刷新）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.Logistics.Manufacturing.Output;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Application.Services.Logistics.Manufacturing.Output;

/// <summary>
/// PCBA日报明细派生字段计算辅助（服务层编排，含仓储查询）
/// </summary>
internal static class TaktPcbaOutputLineDerivedFieldsHelper
{
    /// <summary>
    /// 写入明细投入工数、实际工时与达成率（基于明细人员标准产能）
    /// </summary>
    /// <param name="detail">PCBA日报明细</param>
    public static void ApplyLaborDerivedFields(TaktPcbaOutputLine detail)
    {
        ArgumentNullException.ThrowIfNull(detail);
        detail.InputMinutes = detail.DirectLabor > 0 ? detail.DirectLabor * 60m : 0m;
        if (detail.MixedProd == 0)
        {
            detail.ActualMinutes = Math.Max(0m, detail.InputMinutes - detail.DowntimeMinutes);
        }
        else
        {
            detail.ActualMinutes = Math.Max(0m, detail.ConfirmMinutes - detail.DowntimeMinutes);
        }
        detail.AchievementRate = TaktProductionStatHelper.CalculateAchievementRatePercent(
            detail.DailyCompletedQty,
            detail.StdLaborCapacity);
    }

    /// <summary>
    /// 按桶内当日完成数合计写入单条明细累计完成数（完成状态由用户选择，不在此覆盖）
    /// </summary>
    /// <param name="detail">PCBA日报明细</param>
    /// <param name="bucketTotalCompletedQty">桶内累计完成数</param>
    public static void ApplyTotalCompletedFields(TaktPcbaOutputLine detail, decimal bucketTotalCompletedQty)
    {
        ArgumentNullException.ThrowIfNull(detail);
        detail.TotalCompletedQty = bucketTotalCompletedQty;
    }

    /// <summary>
    /// 刷新同一工单、PCB板别、面板别桶内全部未作废明细的累计完成数（合计当日完成数）
    /// </summary>
    /// <param name="detailRepository">PCBA日报明细仓储</param>
    /// <param name="tenantCode">租户编码</param>
    /// <param name="companyCode">公司编码</param>
    /// <param name="prodOrderCode">工单号</param>
    /// <param name="pcbBoardType">PCB板别</param>
    /// <param name="panelSide">面板别</param>
    /// <returns>任务</returns>
    public static async Task RefreshTotalCompletedBucketAsync(
        ITaktCompanyRepository<TaktPcbaOutputLine> detailRepository,
        string tenantCode,
        string companyCode,
        string prodOrderCode,
        string pcbBoardType,
        string panelSide)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(companyCode);
        if (string.IsNullOrWhiteSpace(prodOrderCode)
            || string.IsNullOrWhiteSpace(pcbBoardType)
            || string.IsNullOrWhiteSpace(panelSide))
        {
            return;
        }
        var orderCode = prodOrderCode.Trim();
        var boardType = pcbBoardType.Trim();
        var side = panelSide.Trim();
        var details = await detailRepository.GetListAsync(d =>
            d.TenantCode == tenantCode
            && d.CompanyCode == companyCode
            && d.ProdOrderCode == orderCode
            && d.PcbBoardType == boardType
            && d.PanelSide == side
            && d.IsObsolete == 0);
        if (details.Count == 0)
        {
            return;
        }
        var bucketTotal = TaktProductionStatHelper.CalculatePcbaTotalCompletedQty(
            details.Select(d => d.DailyCompletedQty));
        foreach (var detail in details)
        {
            ApplyTotalCompletedFields(detail, bucketTotal);
        }
        await detailRepository.UpdateRangeAsync(details);
    }

    /// <summary>
    /// 按明细集合去重刷新多个累计完成数统计桶（工单+PCB板别+面板别）
    /// </summary>
    /// <param name="detailRepository">PCBA日报明细仓储</param>
    /// <param name="tenantCode">租户编码</param>
    /// <param name="companyCode">公司编码</param>
    /// <param name="details">明细集合（仅用于解析桶键，含变更前旧键）</param>
    /// <returns>任务</returns>
    public static async Task RefreshTotalCompletedBucketsForDetailsAsync(
        ITaktCompanyRepository<TaktPcbaOutputLine> detailRepository,
        string tenantCode,
        string companyCode,
        IEnumerable<TaktPcbaOutputLine> details)
    {
        ArgumentNullException.ThrowIfNull(details);
        var seenBuckets = new HashSet<string>(StringComparer.Ordinal);
        foreach (var detail in details)
        {
            var bucketKey = TryGetCompletionBucketKey(detail);
            if (bucketKey == null)
            {
                continue;
            }
            var key = bucketKey.Value;
            var token = $"{key.ProdOrderCode}|{key.PcbBoardType}|{key.PanelSide}";
            if (!seenBuckets.Add(token))
            {
                continue;
            }
            await RefreshTotalCompletedBucketAsync(
                detailRepository,
                tenantCode,
                companyCode,
                key.ProdOrderCode,
                key.PcbBoardType,
                key.PanelSide);
        }
    }

    /// <summary>
    /// 从明细行解析累计完成数统计桶键（工单+PCB板别+面板别）
    /// </summary>
    /// <param name="detail">PCBA日报明细</param>
    /// <returns>桶键；工单号或板别/面板别为空时返回 null</returns>
    public static PcbaCompletionBucketKey? TryGetCompletionBucketKey(TaktPcbaOutputLine detail)
    {
        ArgumentNullException.ThrowIfNull(detail);
        if (string.IsNullOrWhiteSpace(detail.ProdOrderCode)
            || string.IsNullOrWhiteSpace(detail.PcbBoardType)
            || string.IsNullOrWhiteSpace(detail.PanelSide))
        {
            return null;
        }
        return new PcbaCompletionBucketKey(
            detail.ProdOrderCode.Trim(),
            detail.PcbBoardType.Trim(),
            detail.PanelSide.Trim());
    }

    /// <summary>
    /// 复制明细的累计完成数桶身份（变更板别/面板别前保留旧键用）
    /// </summary>
    /// <param name="detail">源明细</param>
    /// <returns>仅含桶键字段的浅拷贝</returns>
    public static TaktPcbaOutputLine CloneCompletionBucketIdentity(TaktPcbaOutputLine detail)
    {
        ArgumentNullException.ThrowIfNull(detail);
        return new TaktPcbaOutputLine
        {
            ProdOrderCode = detail.ProdOrderCode ?? string.Empty,
            PcbBoardType = detail.PcbBoardType ?? string.Empty,
            PanelSide = detail.PanelSide ?? string.Empty,
        };
    }

    /// <summary>
    /// PCBA 累计完成数统计桶键（工单号+PCB板别+面板别）
    /// </summary>
    /// <param name="ProdOrderCode">工单号</param>
    /// <param name="PcbBoardType">PCB板别</param>
    /// <param name="PanelSide">面板别</param>
    internal readonly record struct PcbaCompletionBucketKey(
        string ProdOrderCode,
        string PcbBoardType,
        string PanelSide);
}
