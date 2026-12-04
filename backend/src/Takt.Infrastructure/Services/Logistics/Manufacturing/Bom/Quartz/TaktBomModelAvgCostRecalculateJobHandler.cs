// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Services.Logistics.Manufacturing.Bom.Quartz
// 文件名称：TaktBomModelAvgCostRecalculateJobHandler.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：Quartz 重算机种平均成本（已有月均与月均为 0 都重算写回）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Interfaces;

namespace Takt.Infrastructure.Services.Logistics.Manufacturing.Bom.Quartz;

/// <summary>
/// Quartz：重算机种平均成本（targetDatabase 由执行器切库；已有月均和月均为 0 都写回）
/// </summary>
public sealed class TaktBomModelAvgCostRecalculateJobHandler : ITaktQuartzJobHandler
{
    private readonly ITaktBomCalculateService _bomCalculateService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="bomCalculateService">BOM 计算服务</param>
    public TaktBomModelAvgCostRecalculateJobHandler(ITaktBomCalculateService bomCalculateService)
    {
        ArgumentNullException.ThrowIfNull(bomCalculateService);
        _bomCalculateService = bomCalculateService;
    }

    /// <summary>
    /// nameof
    /// </summary>
    public string HandlerKey => nameof(TaktBomModelAvgCostRecalculateJobHandler);

    /// <summary>
    /// 执行任务逻辑
    /// </summary>
    /// <param name="context">执行上下文</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task ExecuteAsync(TaktQuartzJobContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        var task = context.Task;
        ArgumentException.ThrowIfNullOrWhiteSpace(task.TenantCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(task.CompanyCode);
        var asOfDate = TaktBomQuartzExecuteParamsHelper.ResolveAsOfDate(context.ExecuteParams);
        var target = TaktQuartzRunScope.TargetDatabase ?? string.Empty;
        var result = await _bomCalculateService.RunScheduledBomCalculateAverageRecalculateAsync(asOfDate);
        if (result == null)
        {
            context.ExecuteMessage = $"重算机种平均成本无结果（目标库 {target}，目标月无主表行或上下文无效）";
            TaktLogger.Warning(
                "[BomModelAvgCostRecal] Quartz 无结果 Target={Target} Plant={Plant} TaskCode={TaskCode} Tenant={Tenant} Company={Company}",
                target,
                string.Empty,
                task.TaskCode,
                task.TenantCode,
                task.CompanyCode);
            return;
        }
        var plants = result.ProcessedPlants ?? string.Empty;
        context.ExecuteMessage =
            $"重算机种平均成本完成（目标库 {target}，工厂 {plants}，期间 {result.PeriodCode}）：扫描 {result.ScannedRowCount}（产品月成本>0共 {result.PositiveProductCostRowCount}），机种更新 {result.ModelCodeUpdatedCount}，物料类型更新 {result.MaterialTypeUpdatedCount}，月均更新 {result.AverageUpdatedCount}，有成本组 {result.GroupsWithProductCostCount}/{result.ModelGroupCount}，无成本组 {result.GroupsWithoutProductCostCount}";
        TaktLogger.Information(
            "[BomModelAvgCostRecal] Quartz 完成 Target={Target} Plant={Plant} Period={Period} Scanned={Scanned} PositivePc={PositivePc} ModelUpdated={ModelUpdated} TypeUpdated={TypeUpdated} AvgUpdated={AvgUpdated} GroupsWithCost={GroupsWithCost}/{Groups} NoCost={NoCost} Tenant={Tenant} Company={Company}",
            target,
            plants,
            result.PeriodCode,
            result.ScannedRowCount,
            result.PositiveProductCostRowCount,
            result.ModelCodeUpdatedCount,
            result.MaterialTypeUpdatedCount,
            result.AverageUpdatedCount,
            result.GroupsWithProductCostCount,
            result.ModelGroupCount,
            result.GroupsWithoutProductCostCount,
            task.TenantCode,
            task.CompanyCode);
    }
}
