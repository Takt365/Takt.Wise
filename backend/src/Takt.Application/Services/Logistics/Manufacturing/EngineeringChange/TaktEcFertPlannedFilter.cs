// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcFertPlannedFilter.cs
// 创建时间：2026-11-23
// 创建人：Takt365(Cursor AI)
// 功能描述：实施管控/各部门执行可见行：计划物料 + ExecContent 排除 EOL/HALB/ROH（本表字段，禁止再查明细表）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Takt.Domain.Entities.Logistics.Manufacturing.EngineeringChange;
using Takt.Shared.Constants;

namespace Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 执行行可见：停产=计划物料，且 ExecContent 不含 EOL / HALB/ROH 标识（落行时已写入，无需再查明细）
/// </summary>
internal static class TaktEcFertPlannedFilter
{
    /// <summary>生管</summary>
    internal static Expression<Func<TaktEcPc, bool>> ForPc()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>制一</summary>
    internal static Expression<Func<TaktEcMfg1, bool>> ForMfg1()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>制二</summary>
    internal static Expression<Func<TaktEcMfg2, bool>> ForMfg2()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>品管</summary>
    internal static Expression<Func<TaktEcQc, bool>> ForQc()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>制技</summary>
    internal static Expression<Func<TaktEcMe, bool>> ForMe()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>采购</summary>
    internal static Expression<Func<TaktEcPur, bool>> ForPur()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>受检</summary>
    internal static Expression<Func<TaktEcIqc, bool>> ForIqc()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>部管</summary>
    internal static Expression<Func<TaktEcMc, bool>> ForMc()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }

    /// <summary>SMT</summary>
    internal static Expression<Func<TaktEcMtl, bool>> ForMtl()
    {
        var planned = TaktEcScopeConstants.PlannedMaterialStatus;
        var eol = TaktEcScopeConstants.EolExecContent;
        var halbRoh = TaktEcScopeConstants.NonFertBatchMarker;
        return x =>
            (x.DiscontinuedStatus == null || x.DiscontinuedStatus == "" || x.DiscontinuedStatus == planned)
            && (x.ExecContent == null
                || x.ExecContent == ""
                || (!x.ExecContent.Contains(eol)
                    && !x.ExecContent.Contains(halbRoh)
                    && !x.ExecContent.Contains("HALB")
                    && !x.ExecContent.Contains("ROH")));
    }
}
