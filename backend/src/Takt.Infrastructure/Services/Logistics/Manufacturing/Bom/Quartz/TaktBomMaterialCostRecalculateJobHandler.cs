// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Services.Logistics.Manufacturing.Bom.Quartz
// 文件名称：TaktBomMaterialCostHeaderRecalculateJobHandler.cs
// 创建时间：2026-07-16
// 创建人：Takt365(Cursor AI)
// 功能描述：Quartz 重算成本（ExecuteParams 可指定 costingPeriod；空则当月）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Interfaces;

namespace Takt.Infrastructure.Services.Logistics.Manufacturing.Bom.Quartz;

/// <summary>
/// Quartz：BOM 物料成本重算处理器（依赖 Job 入口已注入的租户/公司上下文）
/// </summary>
public sealed class TaktBomMaterialCostHeaderRecalculateJobHandler : ITaktQuartzJobHandler
{
    private readonly ITaktBomCalculateService _bomCalculateService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="bomCalculateService">BOM 计算服务</param>
    public TaktBomMaterialCostHeaderRecalculateJobHandler(ITaktBomCalculateService bomCalculateService)
    {
        ArgumentNullException.ThrowIfNull(bomCalculateService);
        _bomCalculateService = bomCalculateService;
    }

    /// <summary>
    /// nameof
    /// </summary>
    public string HandlerKey => nameof(TaktBomMaterialCostHeaderRecalculateJobHandler);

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
        var result = await _bomCalculateService.RunScheduledBomCalculateRecalculateAsync(asOfDate);
        if (result == null)
        {
            context.ExecuteMessage = $"重算材料成本无结果（目标库 {target}，目标月无明细或上下文无效）";
            TaktLogger.Warning(
                "[BomMaterialCostHeader] Quartz 重算无结果 Target={Target} Plant={Plant} TaskCode={TaskCode} Tenant={Tenant} Company={Company}",
                target,
                string.Empty,
                task.TaskCode,
                task.TenantCode,
                task.CompanyCode);
            return;
        }
        var plants = result.ProcessedPlants ?? string.Empty;
        context.ExecuteMessage =
            $"重算材料成本完成（目标库 {target}，工厂 {plants}，月份 {result.ProcessedMonth}）：扫描 {result.ScannedRowCount}，刷新 {result.RefreshedGroupCount}，跳过 {result.SkippedGroupCount}，重置 {result.ResetGroupCount}";
        TaktLogger.Information(
            "[BomMaterialCostHeader] Quartz 重算完成 Target={Target} Plant={Plant} Period={Period} Scanned={Scanned} Refreshed={Refreshed} Skipped={Skipped} Reset={Reset} Tenant={Tenant} Company={Company}",
            target,
            plants,
            result.ProcessedMonth,
            result.ScannedRowCount,
            result.RefreshedGroupCount,
            result.SkippedGroupCount,
            result.ResetGroupCount,
            task.TenantCode,
            task.CompanyCode);
    }
}
