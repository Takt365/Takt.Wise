// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Services.Accounting.Controlling.Quartz
// 文件名称：TaktMaterialCostBackfillJobHandler.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：Quartz 按会计期间新增材料费（ExecuteParams 指定 sourceDatabase 与 costingPeriod；空期间则当月）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services.Accounting.Controlling;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Interfaces;

namespace Takt.Infrastructure.Services.Accounting.Controlling.Quartz;

/// <summary>
/// Quartz：按会计期间新增材料费（源库由执行器切库；同键已存在则跳过）
/// </summary>
public sealed class TaktMaterialCostBackfillJobHandler : ITaktQuartzJobHandler
{
    private readonly ITaktMaterialCostBackfillService _backfillService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="backfillService">按期间新增材料费服务</param>
    public TaktMaterialCostBackfillJobHandler(ITaktMaterialCostBackfillService backfillService)
    {
        ArgumentNullException.ThrowIfNull(backfillService);
        _backfillService = backfillService;
    }

    /// <summary>
    /// 与任务 ClassName 一致
    /// </summary>
    public string HandlerKey => nameof(TaktMaterialCostBackfillJobHandler);

    /// <summary>
    /// 按所选会计期间新增材料费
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
        var period = TaktBomQuartzExecuteParamsHelper.TryResolveCostingPeriodKey(context.ExecuteParams, out var periodKey)
            ? periodKey
            : TaktBomQuartzExecuteParamsHelper.ResolveAsOfDate(context.ExecuteParams).ToString("yyyy-MM");
        var source = TaktQuartzRunScope.TargetDatabase ?? string.Empty;
        var result = await _backfillService.BackfillMaterialCostAsync(period);
        context.ExecuteMessage =
            $"按期间新增材料费完成（源库 {source}，期间 {result.PeriodCode}）：扫描凭证 {result.ScannedVoucherCount}，新增 {result.InsertedCount}，已存在跳过 {result.SkippedExistingCount}，无 BOM 成本 {result.MissingBomCostCount}";
        TaktLogger.Information(
            "[MaterialCost] Quartz 按期间新增完成 Source={Source} Period={Period} Scanned={Scanned} Inserted={Inserted} SkippedExisting={SkippedExisting} MissingBom={MissingBom} Tenant={Tenant} Company={Company}",
            source,
            result.PeriodCode,
            result.ScannedVoucherCount,
            result.InsertedCount,
            result.SkippedExistingCount,
            result.MissingBomCostCount,
            task.TenantCode,
            task.CompanyCode);
    }
}
