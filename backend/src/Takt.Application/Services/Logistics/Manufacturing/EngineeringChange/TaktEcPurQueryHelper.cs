// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcPurQueryHelper.cs
// 创建时间：2026-08-27
// 创建人：Takt365(Cursor AI)
// 功能描述：采购课主表/子表可见明细：采购类型 F 按设变单号去重（保留最大 Id；新物料聚合进编码组）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using SqlSugar;
using Takt.Domain.Entities.Logistics.Manufacturing.EngineeringChange;
using Takt.Shared.Constants;

namespace Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 采购课列表可见设变明细条件
/// </summary>
internal static class TaktEcPurQueryHelper
{
    /// <summary>
    /// 新采购类型为 F，且同设变单号仅保留最大 Id 一行（其余明细新物料写入该行编码组）
    /// </summary>
    /// <returns>明细过滤表达式</returns>
    internal static Expression<Func<TaktEcDetail, bool>> VisibleDetailExpression()
    {
        var purchaseTypeF = TaktEcScopeConstants.PurchaseTypeExternal;
        var exp = Expressionable.Create<TaktEcDetail>();
        exp = exp.And(x => x.EcNewPurchaseType == purchaseTypeF);
        exp = exp.And(x =>
            !SqlFunc.Subqueryable<TaktEcDetail>()
                .Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0
                    && s.EcCode == x.EcCode
                    && s.EcNewPurchaseType == purchaseTypeF
                    && s.Id > x.Id)
                .Any());
        return exp.ToExpression();
    }

    /// <summary>
    /// 采购执行列表可见：计划物料且 ExecContent 不含 EOL/HALB/ROH；采购类型 F，同设变单号仅保留最大 Id 一行
    /// </summary>
    /// <returns>执行表过滤表达式</returns>
    internal static Expression<Func<TaktEcPur, bool>> VisibleExecExpression()
    {
        var purchaseTypeF = TaktEcScopeConstants.PurchaseTypeExternal;
        var exp = Expressionable.Create<TaktEcPur>();
        exp = exp.And(TaktEcFertPlannedFilter.ForPur());
        exp = exp.And(x =>
            x.EcNewPurchaseType == purchaseTypeF
            && !SqlFunc.Subqueryable<TaktEcPur>()
                .Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0
                    && s.EcNewPurchaseType == purchaseTypeF
                    && s.EcCode == x.EcCode
                    && s.Id > x.Id)
                .Any());
        return exp.ToExpression();
    }
}
