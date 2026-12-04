// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcMfg1QueryHelper.cs
// 创建时间：2026-08-27
// 创建人：Takt365(Cursor AI)
// 功能描述：制一课主表/子表可见明细：设变单号+机种+根物料编码去重
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using SqlSugar;
using Takt.Domain.Entities.Logistics.Manufacturing.EngineeringChange;

namespace Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 制一课列表可见设变明细条件
/// </summary>
internal static class TaktEcMfg1QueryHelper
{
    /// <summary>
    /// 制一课明细可见条件（设变+机种+根物料编码去重）
    /// </summary>
    /// <returns>明细过滤表达式</returns>
    internal static Expression<Func<TaktEcDetail, bool>> VisibleDetailExpression() =>
        TaktEcExecModelRootMaterialDedup.VisibleDetailExpression();

    /// <summary>
    /// 制一执行列表可见：计划物料且 ExecContent 不含 EOL/HALB/ROH；同一设变单号、机种编码组、根物料编码组只留 Id 最大的一行。机种只看编码组。
    /// </summary>
    /// <returns>执行表过滤表达式</returns>
    internal static Expression<Func<TaktEcMfg1, bool>> VisibleExecExpression()
    {
        var exp = Expressionable.Create<TaktEcMfg1>();
        exp = exp.And(TaktEcFertPlannedFilter.ForMfg1());
        exp = exp.And(x => !SqlFunc.Subqueryable<TaktEcMfg1>()
            .Where(s =>
                s.TenantCode == x.TenantCode
                && s.CompanyCode == x.CompanyCode
                && s.IsDeleted == 0
                && s.IsObsolete == 0
                && s.EcCode == x.EcCode
                && SqlFunc.ToString(s.EcModelCodeGroup) == SqlFunc.ToString(x.EcModelCodeGroup)
                && SqlFunc.ToString(s.EcRootMaterialCodeGroup) == SqlFunc.ToString(x.EcRootMaterialCodeGroup)
                && s.Id > x.Id)
            .Any());
        return exp.ToExpression();
    }
}
