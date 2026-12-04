// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Services.Accounting.Controlling.Quartz
// 文件名称：TaktMaterialCostRecalculateJobHandler.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：Quartz 按会计期间重算材料费（覆盖前把改前、改后完整字段写入 ExtField）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services.Accounting.Controlling;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Interfaces;

namespace Takt.Infrastructure.Services.Accounting.Controlling.Quartz;

/// <summary>
/// Quartz：按会计期间重算材料费（源库由执行器切库；已有行写入 ExtField 完整履历后覆盖）
/// </summary>
public sealed class TaktMaterialCostRecalculateJobHandler : ITaktQuartzJobHandler
{
    private readonly ITaktMaterialCostBackfillService _materialCostService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialCostService">按期间新增或重算材料费服务</param>
    public TaktMaterialCostRecalculateJobHandler(ITaktMaterialCostBackfillService materialCostService)
    {
        ArgumentNullException.ThrowIfNull(materialCostService);
        _materialCostService = materialCostService;
    }

    /// <summary>
    /// 与任务 ClassName 一致
    /// </summary>
    public string HandlerKey => nameof(TaktMaterialCostRecalculateJobHandler);

    /// <summary>
    /// 按所选会计期间重算材料费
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
        var result = await _materialCostService.RecalculateMaterialCostAsync(period);
        context.ExecuteMessage =
            $"按期间重算材料费完成（源库 {source}，期间 {result.PeriodCode}）：扫描凭证 {result.ScannedVoucherCount}，新增 {result.InsertedCount}，覆盖 {result.UpdatedCount}，无 BOM 成本 {result.MissingBomCostCount}；已有行的改前、改后完整字段已追加到 ExtField";
        TaktLogger.Information(
            "[MaterialCost] Quartz 按期间重算完成 Source={Source} Period={Period} Scanned={Scanned} Inserted={Inserted} Updated={Updated} MissingBom={MissingBom} Tenant={Tenant} Company={Company}",
            source,
            result.PeriodCode,
            result.ScannedVoucherCount,
            result.InsertedCount,
            result.UpdatedCount,
            result.MissingBomCostCount,
            task.TenantCode,
            task.CompanyCode);
    }
}
