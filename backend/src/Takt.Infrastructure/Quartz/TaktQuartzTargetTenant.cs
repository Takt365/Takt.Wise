// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Quartz
// 文件名称：TaktQuartzTargetTenant.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：按目标库名固定同步租户（zTakt_000_Dev=000，zTakt_900_Dev=900）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;

namespace Takt.Infrastructure.Quartz;

/// <summary>
/// 同步写入的租户取目标库名。zTakt_000_Dev 为 000，zTakt_100_Dev 为 100，zTakt_500_Dev 为 500，zTakt_900_Dev 为 900。
/// </summary>
public static class TaktQuartzTargetTenant
{
    private static readonly Regex DatabaseTenant = new(
        @"^zTakt_(\d{3})_",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    /// <summary>
    /// 从库名解析三位租户，并与连接键 Tenant_* 核对
    /// </summary>
    /// <param name="databaseName">目标库名，如 zTakt_000_Dev</param>
    /// <param name="connectionTenant">ConnectionStrings:Tenant_* 的租户段</param>
    /// <returns>三位租户</returns>
    public static string Require(string databaseName, string connectionTenant)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databaseName);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionTenant);
        var name = databaseName.Trim();
        var match = DatabaseTenant.Match(name);
        if (!match.Success)
        {
            throw new InvalidOperationException(
                $"目标库 {name} 无法确定租户。库名须为 zTakt_三位租户_环境，例如 zTakt_000_Dev、zTakt_900_Dev。");
        }
        var tenantCode = match.Groups[1].Value;
        var configured = connectionTenant.Trim();
        if (!string.Equals(tenantCode, configured, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"目标库 {name} 的租户是 {tenantCode}，连接配置 Tenant_{configured} 不一致。");
        }
        return tenantCode;
    }
}
