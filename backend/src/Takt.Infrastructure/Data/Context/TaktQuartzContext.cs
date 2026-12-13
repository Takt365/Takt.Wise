// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Context
// 文件名称：TaktQuartzContext.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：任务数据库上下文（按选中库连接，不套用业务的租户与公司隔离）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using SqlSugar;
using Takt.Application.Services.Foundation;
using Takt.Infrastructure.Quartz;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Infrastructure.Data.Context;

/// <summary>
/// 任务数据库上下文。激活后，同一异步流内的业务客户端改为本连接，并去掉租户、公司隔离条件。
/// </summary>
public sealed class TaktQuartzContext : IDisposable
{
    private static readonly AsyncLocal<TaktQuartzContext?> Ambient = new();
    private const string SessionColumn =
        @"(?:[A-Za-z_][A-Za-z0-9_]*\.)?(?:\[(?:tenant_code|company_code)\]|\b(?:tenant_code|company_code)\b)";
    private const string SessionEquals = SessionColumn + @"\s*=\s*@[A-Za-z0-9_]+";
    // 右括号只与谓词自己的左括号成对删除。DECLARE @x = (SELECT … WHERE tenant_code = @tenant_code); 的外层 ) 必须留下。
    private static readonly Regex AndSessionPredicate = new(
        @"\s+AND\s+(?:\(\s*" + SessionEquals + @"\s*\)|" + SessionEquals + @")",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex WhereSessionPredicate = new(
        @"\bWHERE\s+(?:\(\s*" + SessionEquals + @"\s*\)\s+AND\b|" + SessionEquals + @"\s+AND\b)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex LoneWhereSessionPredicate = new(
        @"\bWHERE\s+(?:\(\s*" + SessionEquals + @"\s*\)|" + SessionEquals + @")(?=\s*(?:$|GROUP\b|ORDER\b|HAVING\b|OFFSET\b|;|\)))",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private readonly SqlSugarClient _client;
    private bool _disposed;

    /// <summary>
    /// 当前异步流中的任务上下文；未执行任务时为 null
    /// </summary>
    public static TaktQuartzContext? Current => Ambient.Value;

    /// <summary>
    /// 任务库客户端
    /// </summary>
    public ISqlSugarClient Db => _client;

    /// <summary>
    /// 当前连接的数据库名
    /// </summary>
    public string DatabaseName { get; }

    /// <summary>
    /// 库名对应的租户。只用于写入和日志，不作为查询隔离条件。
    /// </summary>
    public string TenantCode { get; }

    private TaktQuartzContext(SqlSugarClient client, string databaseName, string tenantCode)
    {
        _client = client;
        DatabaseName = databaseName;
        TenantCode = tenantCode;
    }

    /// <summary>
    /// 按库名打开任务上下文。租户取库名中间三位，并与 Tenant_* 连接核对。
    /// </summary>
    /// <param name="configuration">应用配置</param>
    /// <param name="databaseName">库名，如 zTakt_000_Dev</param>
    /// <returns>未激活的任务上下文</returns>
    public static TaktQuartzContext OpenDatabase(IConfiguration configuration, string databaseName)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var (connectionTenant, connectionString) = ResolveConnection(configuration, databaseName);
        var tenantCode = TaktQuartzTargetTenant.Require(databaseName, connectionTenant);
        return Create(configuration, connectionString, databaseName.Trim(), tenantCode);
    }

    /// <summary>
    /// 按任务所属租户打开该租户库，仍然不套公司隔离
    /// </summary>
    /// <param name="configuration">应用配置</param>
    /// <param name="tenantCode">三位租户</param>
    /// <returns>未激活的任务上下文</returns>
    public static TaktQuartzContext OpenTenant(IConfiguration configuration, string tenantCode)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantCode);
        var code = tenantCode.Trim();
        var connectionString = configuration.GetConnectionString("Tenant_" + code);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException($"未找到租户 {code} 的连接字符串配置。");
        }
        var databaseName = ReadDatabaseName(connectionString, code);
        return Create(configuration, connectionString, databaseName, code);
    }

    /// <summary>
    /// 激活到当前异步流。Dispose 后恢复外层任务上下文。
    /// </summary>
    /// <returns>激活范围</returns>
    public IDisposable Activate()
    {
        var previous = Ambient.Value;
        Ambient.Value = this;
        return new Activation(previous);
    }

    /// <summary>
    /// 释放任务库连接
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        if (ReferenceEquals(Ambient.Value, this))
        {
            Ambient.Value = null;
        }
        _client.Close();
        _client.Dispose();
    }

    /// <summary>
    /// 去掉 SQL 里的租户、公司等值条件。列与列的关联保持不变。
    /// </summary>
    /// <param name="sql">原 SQL</param>
    /// <returns>去掉隔离条件后的 SQL</returns>
    public static string OmitTenantCompanyPredicates(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            return sql;
        }
        var next = ReplaceOutsideLiteral(sql, AndSessionPredicate, string.Empty);
        next = ReplaceOutsideLiteral(next, WhereSessionPredicate, "WHERE");
        return ReplaceOutsideLiteral(next, LoneWhereSessionPredicate, string.Empty);
    }

    private static string ReplaceOutsideLiteral(string sql, Regex pattern, string replacement)
    {
        return pattern.Replace(sql, match =>
            IsInsideSqlString(sql, match.Index) || IsLineComment(sql, match.Index)
                ? match.Value
                : replacement);
    }

    /// <summary>
    /// 下标是否落在 SQL 字符串字面量内。动态 SQL 里的引号加倍，不切换字符串状态。
    /// </summary>
    private static bool IsInsideSqlString(string sql, int index)
    {
        var inString = false;
        for (var i = 0; i < index && i < sql.Length; i++)
        {
            if (sql[i] != '\'')
            {
                continue;
            }
            if (inString && i + 1 < sql.Length && sql[i + 1] == '\'')
            {
                i++;
                continue;
            }
            inString = !inString;
        }
        return inString;
    }

    /// <summary>
    /// 下标是否落在本行 -- 注释内
    /// </summary>
    private static bool IsLineComment(string sql, int index)
    {
        var lineStart = sql.LastIndexOf('\n', Math.Max(0, index - 1));
        var comment = sql.LastIndexOf("--", index, index - lineStart, StringComparison.Ordinal);
        return comment >= 0 && !IsInsideSqlString(sql, comment);
    }

    private static TaktQuartzContext Create(
        IConfiguration configuration,
        string connectionString,
        string databaseName,
        string tenantCode)
    {
        var client = TaktSqlSugarConnectionHelper.CreateClient(
            configuration.GetSugarDbType(),
            tenantCode,
            connectionString,
            configId: "quartz_" + databaseName);
        TaktSqlSugarAuditAop.ConfigureClient(client, httpContextAccessor: null, configuration);
        client.Aop.OnExecutingChangeSql = (sql, pars) =>
        {
            var omitted = OmitTenantCompanyPredicates(sql);
            return new KeyValuePair<string, SugarParameter[]>(omitted, pars);
        };
        return new TaktQuartzContext(client, databaseName, tenantCode);
    }

    private static (string TenantCode, string ConnectionString) ResolveConnection(
        IConfiguration configuration,
        string databaseName)
    {
        TaktQuartzSyncExecuteParamsHelper.ValidateDatabaseName(databaseName);
        var wanted = databaseName.Trim();
        foreach (var (tenantCode, connectionString) in configuration.GetTenantConnections())
        {
            if (string.Equals(ReadDatabaseName(connectionString, tenantCode), wanted, StringComparison.OrdinalIgnoreCase))
            {
                return (tenantCode, connectionString);
            }
        }
        foreach (var child in configuration.GetSection("ConnectionStrings").GetChildren())
        {
            if (!child.Key.StartsWith("Tenant_", StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(child.Value))
            {
                continue;
            }
            var tenantCode = child.Key["Tenant_".Length..].Trim();
            if (tenantCode.Length == 0)
            {
                continue;
            }
            if (string.Equals(ReadDatabaseName(child.Value, tenantCode), wanted, StringComparison.OrdinalIgnoreCase))
            {
                return (tenantCode, child.Value);
            }
        }
        throw new InvalidOperationException($"未找到 Database={wanted} 对应的 ConnectionStrings:Tenant_* 配置");
    }

    private static string ReadDatabaseName(string connectionString, string tenantCode)
    {
        const string key = "Database=";
        var index = connectionString.IndexOf(key, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return "Takt_" + tenantCode;
        }
        var start = index + key.Length;
        var end = connectionString.IndexOf(';', start);
        var name = end > start ? connectionString[start..end] : connectionString[start..];
        return string.IsNullOrWhiteSpace(name) ? "Takt_" + tenantCode : name.Trim();
    }

    private sealed class Activation : IDisposable
    {
        private readonly TaktQuartzContext? _previous;
        private bool _disposed;

        public Activation(TaktQuartzContext? previous)
        {
            _previous = previous;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            Ambient.Value = _previous;
        }
    }
}
