// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Quartz
// 文件名称：TaktQuartzJobExecutor.cs
// 创建时间：2026-06-11
// 创建人：Takt365(Cursor AI)
// 功能描述：Quartz 任务执行器（按 TaktQuartzTask 全字段执行、写日志并 SignalR 推送执行结果）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Quartz;
using SqlSugar;
using Takt.Application.Services.Foundation;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Entities.Statistics.Logging;
using Takt.Domain.Interfaces;
using Takt.Infrastructure.Data.Context;
using Takt.Infrastructure.Extensions;
using Takt.Infrastructure.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Enums;
using Takt.Shared.Helpers;
using Takt.Shared.Options;
using Takt.Shared.Validation;

namespace Takt.Infrastructure.Quartz;

/// <summary>
/// Quartz 任务执行器（按任务类型分发并写执行日志）
/// </summary>
public sealed class TaktQuartzJobExecutor
{
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IEnumerable<ITaktQuartzJobHandler> _handlers;
    private readonly ITaktQuartzJobSignalRPushService _quartzJobSignalRPushService;
    private readonly ITaktQuartzRelationIssueService _relationIssueService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly TaktTenantContextOptions _tenantOptions;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="configuration">应用配置</param>
    /// <param name="httpClientFactory">HTTP 客户端工厂</param>
    /// <param name="handlers">程序集任务处理器集合</param>
    /// <param name="quartzJobSignalRPushService">Quartz Job 执行 SignalR 推送</param>
    /// <param name="relationIssueService">同步关系校验</param>
    /// <param name="httpContextAccessor">HTTP 上下文（任务库激活后改写写入租户）</param>
    /// <param name="tenantOptions">租户请求头配置</param>
    public TaktQuartzJobExecutor(
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        IEnumerable<ITaktQuartzJobHandler> handlers,
        ITaktQuartzJobSignalRPushService quartzJobSignalRPushService,
        ITaktQuartzRelationIssueService relationIssueService,
        IHttpContextAccessor httpContextAccessor,
        IOptions<TaktTenantContextOptions> tenantOptions)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(httpClientFactory);
        ArgumentNullException.ThrowIfNull(handlers);
        ArgumentNullException.ThrowIfNull(quartzJobSignalRPushService);
        ArgumentNullException.ThrowIfNull(relationIssueService);
        ArgumentNullException.ThrowIfNull(httpContextAccessor);
        ArgumentNullException.ThrowIfNull(tenantOptions);
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
        _handlers = handlers;
        _quartzJobSignalRPushService = quartzJobSignalRPushService;
        _relationIssueService = relationIssueService;
        _httpContextAccessor = httpContextAccessor;
        _tenantOptions = tenantOptions.Value;
    }

    /// <summary>
    /// 执行 Quartz Job
    /// </summary>
    /// <param name="context">Quartz 执行上下文</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task ExecuteAsync(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        var data = context.MergedJobDataMap;
        var tenantCode = TaktQuartzJobDataMapHelper.GetStringOrNull(data, TaktQuartzJobDataKeys.TenantCode) ?? string.Empty;
        var companyCode = TaktQuartzJobDataMapHelper.GetStringOrNull(data, TaktQuartzJobDataKeys.CompanyCode) ?? string.Empty;
        var taskId = TaktQuartzJobDataMapHelper.GetLongOrDefault(data, TaktQuartzJobDataKeys.QuartzTaskId);
        var UserName = TaktQuartzJobDataMapHelper.GetStringOrNull(data, TaktQuartzJobDataKeys.UserName);
        var triggerExecuteParams = TaktQuartzJobDataMapHelper.GetStringOrNull(data, TaktQuartzJobDataKeys.ExecuteParams);
        var manualTrigger = TaktQuartzJobDataMapHelper.GetIntOrDefault(data, TaktQuartzJobDataKeys.ManualTrigger) == 1;
        if (string.IsNullOrWhiteSpace(tenantCode) || string.IsNullOrWhiteSpace(companyCode) || taskId <= 0)
        {
            var mapEx = new InvalidOperationException("Quartz JobDataMap 缺少 TenantCode/CompanyCode/QuartzTaskId");
            TaktQuartzJobExecutionLogger.LogInfrastructureFailure(mapEx, tenantCode, companyCode, taskId);
            throw mapEx;
        }
        using var seedContext = new TaktSeedContext(_configuration, tenantCode);
        var task = await seedContext.Db.Queryable<TaktQuartzTask>()
            .Where(x => x.Id == taskId
                && x.TenantCode == tenantCode
                && x.CompanyCode == companyCode
                && x.IsDeleted == 0)
            .FirstAsync(cancellationToken);
        if (task == null)
        {
            var missingEx = new InvalidOperationException(
                $"定时任务不存在：Id={taskId}, Tenant={tenantCode}, Company={companyCode}");
            TaktQuartzJobExecutionLogger.LogInfrastructureFailure(missingEx, tenantCode, companyCode, taskId);
            throw missingEx;
        }
        using (TaktQuartzJobExecutionLogger.BeginExecutionScope(
            tenantCode,
            companyCode,
            task.Id,
            task.TaskCode,
            task.TaskType,
            UserName,
            manualTrigger))
        using (TaktSqlSugarAuditAop.BeginSuppressDiffLog())
        {
            var stopwatch = Stopwatch.StartNew();
            var executeTime = DateTime.Now;
            var executeMessage = string.Empty;
            var errorInfo = string.Empty;
            var executeStatus = TaktExecuteStatus.Success;
            var effectiveExecuteParams = TaktQuartzSchedulingHelper.ResolveEffectiveExecuteParams(task, triggerExecuteParams);
            Exception? executionException = null;
            TaktQuartzLog? executionLog = null;
            TaktQuartzJobExecutionLogger.LogStarted(task, manualTrigger, UserName);
            try
            {
                TaktQuartzSchedulingHelper.ValidateQuartzTaskForExecution(task, manualTrigger);
                executeMessage = await DispatchAsync(
                    task,
                    effectiveExecuteParams,
                    UserName,
                    seedContext,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                executeStatus = TaktExecuteStatus.Failed;
                errorInfo = TaktQuartzJobExecutionLogger.FormatErrorInfoForPersist(ex);
                executeMessage = string.IsNullOrWhiteSpace(executeMessage) ? "执行失败" : executeMessage;
                executionException = ex;
                TaktQuartzJobExecutionLogger.LogFailed(ex, task, stopwatch.ElapsedMilliseconds);
            }
            finally
            {
                stopwatch.Stop();
                executeMessage = TaktQuartzSqlResultReader.PrefixSummarySubject(task.TaskName, executeMessage);
                try
                {
                    executionLog = await PersistExecutionResultAsync(
                        seedContext,
                        task,
                        executeTime,
                        stopwatch.ElapsedMilliseconds,
                        effectiveExecuteParams,
                        executeMessage,
                        errorInfo,
                        executeStatus,
                        context,
                        cancellationToken);
                }
                catch (Exception persistEx)
                {
                    TaktQuartzJobExecutionLogger.LogFailed(persistEx, task, stopwatch.ElapsedMilliseconds);
                    executionException ??= persistEx;
                }
            }
            if (executionLog != null)
            {
                TaktQuartzJobExecutionLogger.LogCompleted(
                    task,
                    executeStatus,
                    executionLog.ExecuteDuration,
                    executionLog.Id,
                    executeMessage,
                    errorInfo);
                await _quartzJobSignalRPushService.PushTaskExecutedAsync(task, executionLog, UserName);
            }
            if (executionException != null)
            {
                throw new JobExecutionException(executionException) { RefireImmediately = false };
            }
        }
    }

    /// <summary>
    /// 按任务类型分发执行逻辑
    /// </summary>
    /// <param name="task">定时任务实体</param>
    /// <param name="executeParams">有效执行参数</param>
    /// <param name="UserName">触发用户</param>
    /// <param name="seedContext">租户种子上下文</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行摘要消息</returns>
    private async Task<string> DispatchAsync(
        TaktQuartzTask task,
        string? executeParams,
        string? UserName,
        TaktSeedContext seedContext,
        CancellationToken cancellationToken)
    {
        var taskType = (task.TaskType ?? string.Empty).Trim().ToLowerInvariant();
        return taskType switch
        {
            "assembly" => await ExecuteAssemblyAsync(
                task, executeParams, UserName, cancellationToken),
            "http" => await ExecuteHttpAsync(task, executeParams, cancellationToken),
            "sql" => await ExecuteSqlAsync(task, executeParams, seedContext, cancellationToken),
            _ => throw new InvalidOperationException($"不支持的任务类型：{task.TaskType}"),
        };
    }

    /// <summary>
    /// 执行程序集任务。选中库时连该库，否则连任务所属租户库。查询不套租户和公司隔离。
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <param name="executeParams">执行参数</param>
    /// <param name="UserName">触发用户</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行摘要</returns>
    private async Task<string> ExecuteAssemblyAsync(
        TaktQuartzTask task,
        string? executeParams,
        string? UserName,
        CancellationToken cancellationToken)
    {
        TaktQuartzContext? quartz = null;
        IDisposable? quartzScope = null;
        IDisposable? runScope = null;
        var loginTenant = RequireLoginTenantCode(task);
        try
        {
            var (sourceDatabase, targetDatabase) = TaktQuartzSyncExecuteParamsHelper.Parse(executeParams);
            var selectedDatabase = !string.IsNullOrWhiteSpace(targetDatabase)
                ? targetDatabase.Trim()
                : sourceDatabase?.Trim();
            quartz = string.IsNullOrWhiteSpace(selectedDatabase)
                ? TaktQuartzContext.OpenTenant(_configuration, loginTenant)
                : TaktQuartzContext.OpenDatabase(_configuration, selectedDatabase);
            quartzScope = quartz.Activate();
            var liveDatabase = await EnsureSessionDatabaseAsync(
                quartz.Db,
                quartz.DatabaseName,
                cancellationToken);
            TaktQuartzAmbientHttpContext.Configure(
                _httpContextAccessor,
                _tenantOptions,
                quartz.TenantCode,
                task.CompanyCode,
                UserName);
            TaktQuartzJobExecutionLogger.LogProgress(
                $"Assembly 已连接到任务库 {liveDatabase}，查询不按租户和公司隔离，写入租户={quartz.TenantCode}，Company={task.CompanyCode}",
                task.Id);
            var costingPeriod = TaktBomQuartzExecuteParamsHelper.TryResolveCostingPeriodKey(
                executeParams,
                out var periodKey)
                ? periodKey
                : null;
            var targetName = quartz.DatabaseName;
            runScope = TaktQuartzRunScope.Begin(null, targetName, costingPeriod);
            var handler = _handlers.FirstOrDefault(x =>
                string.Equals(x.HandlerKey, task.ClassName, StringComparison.OrdinalIgnoreCase));
            if (handler == null)
            {
                throw new InvalidOperationException($"未找到 Quartz 任务处理器：{task.ClassName}");
            }
            TaktQuartzSchedulingHelper.EnsureAssemblyNameMatchesHandler(task, handler);
            var jobContext = new TaktQuartzJobContext
            {
                Task = task,
                ExecuteParams = executeParams,
                UserName = UserName,
            };
            await handler.ExecuteAsync(jobContext, cancellationToken);
            var assemblyHint = string.IsNullOrWhiteSpace(task.AssemblyName)
                ? handler.GetType().Assembly.GetName().Name
                : task.AssemblyName;
            var message = string.IsNullOrWhiteSpace(jobContext.ExecuteMessage)
                ? $"程序集任务已执行：{assemblyHint}/{handler.HandlerKey}"
                : jobContext.ExecuteMessage.Trim();
            if (!string.IsNullOrWhiteSpace(selectedDatabase)
                && message.IndexOf("Target=", StringComparison.Ordinal) < 0
                && message.IndexOf("目标库", StringComparison.Ordinal) < 0
                && message.IndexOf("源库", StringComparison.Ordinal) < 0)
            {
                var databaseLabel = string.IsNullOrWhiteSpace(targetDatabase) ? "源库" : "目标库";
                message = $"{message}，{databaseLabel}={selectedDatabase}";
            }
            TaktQuartzJobExecutionLogger.LogProgress(message, task.Id);
            return message;
        }
        finally
        {
            runScope?.Dispose();
            quartzScope?.Dispose();
            quartz?.Dispose();
        }
    }

    /// <summary>
    /// 执行 HTTP 任务（携带租户/公司请求头）
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <param name="executeParams">执行参数（请求体）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行摘要</returns>
    private async Task<string> ExecuteHttpAsync(
        TaktQuartzTask task,
        string? executeParams,
        CancellationToken cancellationToken)
    {
        var method = string.IsNullOrWhiteSpace(task.RequestMethod) ? "GET" : task.RequestMethod.Trim().ToUpperInvariant();
        using var request = new HttpRequestMessage(new HttpMethod(method), task.ApiUrl);
        request.Headers.TryAddWithoutValidation("X-Tenant-Code", task.TenantCode);
        request.Headers.TryAddWithoutValidation("X-Company-Code", task.CompanyCode);
        if (!string.IsNullOrWhiteSpace(executeParams)
            && method is "POST" or "PUT" or "PATCH")
        {
            request.Content = new StringContent(executeParams);
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
        }
        var client = _httpClientFactory.CreateClient(TaktQuartzConstants.HttpClientName);
        using var response = await client.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"HTTP 任务失败：{(int)response.StatusCode} {response.ReasonPhrase}，URL={task.ApiUrl}");
        }
        var message =
            $"HTTP {method} 成功，状态码 {(int)response.StatusCode}，URL={task.ApiUrl}，响应长度 {body.Length}";
        TaktQuartzJobExecutionLogger.LogProgress(message, task.Id);
        return message;
    }

    /// <summary>
    /// 执行 SQL 任务：只读 SELECT → 查询；含 MERGE/DML 的脚本 → ExecuteCommand
    /// 同步脚本须提供 targetDatabase。单库连选中库。有源库时先连源库做关联查询和回填，再把未加库名的写入改到目标库。
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <param name="executeParams">有效执行参数</param>
    /// <param name="seedContext">任务所属租户上下文（写日志仍用此库）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行摘要</returns>
    private async Task<string> ExecuteSqlAsync(
        TaktQuartzTask task,
        string? executeParams,
        TaktSeedContext seedContext,
        CancellationToken cancellationToken)
    {
        var (sourceDatabase, targetDatabase) = TaktQuartzSyncExecuteParamsHelper.Parse(executeParams);
        var costingPeriod = TaktBomQuartzExecuteParamsHelper.TryResolveCostingPeriodKey(
            executeParams,
            out var periodKey)
            ? periodKey
            : null;
        var salesForecastCode = TaktQuartzSyncExecuteParamsHelper.TryReadSalesForecastCode(executeParams);
        using var runScope = TaktQuartzRunScope.Begin(sourceDatabase, targetDatabase, costingPeriod);
        var isSyncScript = IsQuartzSyncSqlScript(task.SqlScript);
        if (isSyncScript)
        {
            if (string.IsNullOrWhiteSpace(targetDatabase))
            {
                throw new InvalidOperationException(
                    "同步 SQL 任务 ExecuteParams 须提供 targetDatabase（如 {\"targetDatabase\":\"zTakt_000_Dev\"}）");
            }
            TaktQuartzSyncExecuteParamsHelper.ValidateDatabaseName(targetDatabase);
            await _relationIssueService.ThrowIfBrokenAsync(sourceDatabase, task.SqlScript, cancellationToken);
        }
        var database = _configuration.RequireDatabase();
        // 优先任务自身 PlantCode；空则按 Database:CompanyCodes↔PlantCodes 映射（与种子一致）
        var plantCode = !string.IsNullOrWhiteSpace(task.PlantCode)
            ? task.PlantCode.Trim()
            : database.GetPlantCodeForCompanyCode(task.CompanyCode);
        var cultureCode = string.IsNullOrWhiteSpace(task.CultureCode)
            ? database.GetCultureCodeForCompanyCode(task.CompanyCode)
            : task.CultureCode.Trim();
        string? selectedConnectionString = null;
        var singleDatabase = string.IsNullOrWhiteSpace(sourceDatabase);
        var sqlTenantCode = RequireLoginTenantCode(task);
        if (isSyncScript && !string.IsNullOrWhiteSpace(targetDatabase))
        {
            var (connectionTenant, connectionString) = ResolveTenantConnectionByDatabaseName(targetDatabase);
            sqlTenantCode = TaktQuartzTargetTenant.Require(targetDatabase, connectionTenant);
            selectedConnectionString = connectionString;
        }
        if (isSyncScript && !singleDatabase)
        {
            var sourceName = sourceDatabase ?? string.Empty;
            TaktQuartzSyncExecuteParamsHelper.ValidateDatabaseName(sourceName);
        }
        var sql = await TaktQuartzSqlScriptHelper.ResolveExecutableSqlAsync(
            task.SqlScript,
            sqlTenantCode,
            task.CompanyCode,
            cultureCode,
            plantCode,
            sourceDatabase,
            targetDatabase,
            costingPeriod,
            salesForecastCode,
            cancellationToken);
        if (isSyncScript && !string.IsNullOrWhiteSpace(targetDatabase))
        {
            sql = TaktQuartzSqlScriptHelper.StampWrittenTenant(sql, sqlTenantCode);
        }
        if (!singleDatabase && !string.IsNullOrWhiteSpace(targetDatabase))
        {
            // 脚本里未写库名的对象原来落在当前连接（目标库）。会话改到源库后，这些写入必须显式指向目标库。
            sql = QualifyUnqualifiedTargetObjects(sql, targetDatabase);
        }
        // 任务脚本不按租户、公司隔离。原始命令不走 TaktQuartzContext 的 OnExecutingChangeSql，执行前去掉这两类等值条件。
        sql = TaktQuartzContext.OmitTenantCompanyPredicates(sql);
        var dbHint = FormatRunDatabaseHint(sourceDatabase, targetDatabase, costingPeriod);
        TaktQuartzJobExecutionLogger.LogProgress(
            $"SQL 已解析，路径={task.SqlScript}，SqlLength={sql.Length}，Tenant={sqlTenantCode}，Company={task.CompanyCode}",
            task.Id);
        ISqlSugarClient executeDb = seedContext.Db;
        TaktQuartzContext? quartz = null;
        IDisposable? quartzScope = null;
        try
        {
            if (isSyncScript && !string.IsNullOrWhiteSpace(targetDatabase) && selectedConnectionString != null)
            {
                var sessionDatabase = singleDatabase ? targetDatabase.Trim() : sourceDatabase!.Trim();
                quartz = TaktQuartzContext.OpenDatabase(_configuration, sessionDatabase);
                quartzScope = quartz.Activate();
                executeDb = quartz.Db;
                var liveDatabase = await EnsureSessionDatabaseAsync(executeDb, sessionDatabase, cancellationToken);
                var connected = singleDatabase
                    ? $"SQL 已连接到选中库 {liveDatabase}，查询不按租户和公司隔离，写入租户={sqlTenantCode}，Company={task.CompanyCode}"
                    : $"SQL 已连接到源库 {liveDatabase}，查询不按租户和公司隔离，同步写入目标库 {targetDatabase.Trim()}，写入租户={sqlTenantCode}，Company={task.CompanyCode}";
                TaktQuartzJobExecutionLogger.LogProgress(connected, task.Id);
            }
            if (IsReadOnlySelectScript(sql))
            {
                TaktSqlExecutorValidator.Validate(sql, TaktSqlExecuteOptions.ReadOnlyDefault);
                var rows = await TaktRepositoryReadOnlySql.QueryAsync(executeDb, sql, null, cancellationToken);
                var message = $"SQL 查询成功，路径={task.SqlScript}，返回 {rows.Count} 行";
                TaktQuartzJobExecutionLogger.LogProgress(message, task.Id);
                return message + dbHint;
            }
            TaktSqlExecutorValidator.Validate(sql, TaktSqlExecuteOptions.NonQueryDefault);
            var previousTimeout = executeDb.Ado.CommandTimeOut;
            executeDb.Ado.CommandTimeOut = ResolveSqlCommandTimeoutSeconds();
            try
            {
                var message = await TaktQuartzSqlResultReader.ExecuteAndFormatSummaryAsync(
                    executeDb,
                    sql,
                    task.SqlScript,
                    progress => TaktQuartzJobExecutionLogger.LogProgress(progress, task.Id),
                    cancellationToken);
                TaktQuartzJobExecutionLogger.LogProgress(message, task.Id);
                return message + dbHint;
            }
            finally
            {
                executeDb.Ado.CommandTimeOut = previousTimeout;
            }
        }
        finally
        {
            quartzScope?.Dispose();
            quartz?.Dispose();
        }
    }

    /// <summary>
    /// 任务所属登录租户。同步写入租户另按目标库名解析，不使用本值。
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <returns>登录租户编码</returns>
    private static string RequireLoginTenantCode(TaktQuartzTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        var tenantCode = task.TenantCode?.Trim() ?? string.Empty;
        if (tenantCode.Length == 0)
        {
            throw new InvalidOperationException("当前登录租户为空");
        }
        return tenantCode;
    }

    /// <summary>
    /// 有源库时会话在源库。把脚本里未带库名的目标对象改成目标库三段名，源库三段名保持不动。
    /// </summary>
    /// <param name="sql">已替换占位符的 SQL</param>
    /// <param name="targetDatabase">目标库名</param>
    /// <returns>写入指向目标库的 SQL</returns>
    private static string QualifyUnqualifiedTargetObjects(string sql, string targetDatabase)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sql);
        TaktQuartzSyncExecuteParamsHelper.ValidateDatabaseName(targetDatabase);
        var target = targetDatabase.Trim();
        var qualifiedDbo = "[" + target + "].[dbo].";
        var bareTakt = new Regex(@"(?<!\.)\[takt_", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var bareDbo = new Regex(@"(?<!\]\.)\[dbo\]\.", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var dboLiteral = new Regex(@"N'dbo\.", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        sql = bareTakt.Replace(sql, match => qualifiedDbo + match.Value);
        sql = bareDbo.Replace(sql, qualifiedDbo);
        sql = dboLiteral.Replace(sql, "N'" + target + ".dbo.");
        return sql;
    }

    /// <summary>
    /// 执行结果附带本次选中的源库、目标库、核算月
    /// </summary>
    /// <param name="sourceDatabase">源库</param>
    /// <param name="targetDatabase">目标库</param>
    /// <param name="costingPeriod">核算月 yyyy-MM</param>
    /// <returns>前导中文逗号的说明；都空则空串</returns>
    private static string FormatRunDatabaseHint(
        string? sourceDatabase,
        string? targetDatabase,
        string? costingPeriod)
    {
        var parts = new List<string>(3);
        if (!string.IsNullOrWhiteSpace(sourceDatabase))
        {
            parts.Add("Source=" + sourceDatabase.Trim());
        }
        if (!string.IsNullOrWhiteSpace(targetDatabase))
        {
            parts.Add("Target=" + targetDatabase.Trim());
        }
        if (!string.IsNullOrWhiteSpace(costingPeriod))
        {
            parts.Add("Period=" + costingPeriod.Trim());
        }
        return parts.Count == 0 ? string.Empty : "，" + string.Join("，", parts);
    }

    /// <summary>
    /// 是否为 Quartz 同步脚本（Quartz/sync_*.sql，不含 sync_data_create_tables）
    /// </summary>
    /// <param name="sqlScript">SqlScript 路径</param>
    /// <returns>是同步脚本则为 true</returns>
    private static bool IsQuartzSyncSqlScript(string? sqlScript)
    {
        if (string.IsNullOrWhiteSpace(sqlScript))
        {
            return false;
        }
        var normalized = sqlScript.Trim().Replace('\\', '/');
        if (!normalized.StartsWith("Quartz/sync_", StringComparison.OrdinalIgnoreCase)
            || !normalized.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        return !normalized.EndsWith("sync_data_create_tables.sql", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 读取 Quartz:SqlCommandTimeoutSeconds（缺省 7200；0=无限制；负值回退默认）
    /// </summary>
    /// <returns>命令超时秒数</returns>
    private int ResolveSqlCommandTimeoutSeconds()
    {
        var configured = _configuration.GetValue<int?>("Quartz:SqlCommandTimeoutSeconds");
        if (!configured.HasValue)
        {
            return TaktQuartzConstants.DefaultSqlCommandTimeoutSeconds;
        }
        return configured.Value < 0
            ? TaktQuartzConstants.DefaultSqlCommandTimeoutSeconds
            : configured.Value;
    }

    /// <summary>
    /// 把已打开的会话切到选中库。查询和回填都走这条连接，不能留在请求租户库。
    /// </summary>
    /// <param name="db">目标库客户端</param>
    /// <param name="databaseName">选中的数据库名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>切换后的会话库名</returns>
    private static async Task<string> EnsureSessionDatabaseAsync(
        ISqlSugarClient db,
        string databaseName,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentException.ThrowIfNullOrWhiteSpace(databaseName);
        var connection = db.Ado.Connection as DbConnection
            ?? throw new InvalidOperationException("无法打开选中库连接");
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        }
        if (!string.Equals(connection.Database, databaseName, StringComparison.OrdinalIgnoreCase))
        {
            await connection.ChangeDatabaseAsync(databaseName, cancellationToken).ConfigureAwait(false);
        }
        if (!string.Equals(connection.Database, databaseName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"选中库未生效：要求 {databaseName}，实际 {connection.Database}");
        }
        return connection.Database;
    }

    /// <summary>
    /// 按连接串 Database= 段匹配已配置 Tenant_* 连接
    /// </summary>
    /// <param name="databaseName">目标库展示名</param>
    /// <returns>租户编码与连接字符串</returns>
    private (string TenantCode, string ConnectionString) ResolveTenantConnectionByDatabaseName(string databaseName)
    {
        TaktQuartzSyncExecuteParamsHelper.ValidateDatabaseName(databaseName);
        var wanted = databaseName.Trim();
        foreach (var (tenantCode, connectionString) in _configuration.GetTenantConnections())
        {
            var displayName = ExtractDatabaseDisplayName(connectionString, tenantCode);
            if (string.Equals(displayName, wanted, StringComparison.OrdinalIgnoreCase))
            {
                return (tenantCode, connectionString);
            }
        }
        // TenantCodes 未含 900 等时，仍允许按 ConnectionStrings:Tenant_* 全量匹配
        foreach (var child in _configuration.GetSection("ConnectionStrings").GetChildren())
        {
            if (!child.Key.StartsWith("Tenant_", StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(child.Value))
            {
                continue;
            }
            var tenantCode = child.Key["Tenant_".Length..].Trim();
            if (string.IsNullOrEmpty(tenantCode))
            {
                continue;
            }
            var displayName = ExtractDatabaseDisplayName(child.Value, tenantCode);
            if (string.Equals(displayName, wanted, StringComparison.OrdinalIgnoreCase))
            {
                return (tenantCode, child.Value);
            }
        }
        throw new InvalidOperationException(
            $"未找到 Database={wanted} 对应的 ConnectionStrings:Tenant_* 配置");
    }

    /// <summary>
    /// 从连接字符串提取 Database= 段
    /// </summary>
    /// <param name="connectionString">连接字符串</param>
    /// <param name="tenantCode">回退展示用租户编码</param>
    /// <returns>数据库名</returns>
    private static string ExtractDatabaseDisplayName(string connectionString, string tenantCode)
    {
        const string key = "Database=";
        var idx = connectionString.IndexOf(key, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
        {
            return $"Takt_{tenantCode}";
        }
        var start = idx + key.Length;
        var end = connectionString.IndexOf(';', start);
        var dbName = end > start
            ? connectionString[start..end]
            : connectionString[start..];
        return string.IsNullOrWhiteSpace(dbName) ? $"Takt_{tenantCode}" : dbName.Trim();
    }

    /// <summary>
    /// 是否为只读 SELECT/WITH 查询（无 DML/DDL 关键字）
    /// </summary>
    /// <param name="sql">SQL 文本</param>
    /// <returns>是则走查询路径</returns>
    private static bool IsReadOnlySelectScript(string sql)
    {
        var trimmed = sql.TrimStart();
        while (trimmed.StartsWith("/*", StringComparison.Ordinal))
        {
            var end = trimmed.IndexOf("*/", StringComparison.Ordinal);
            if (end < 0)
            {
                break;
            }
            trimmed = trimmed[(end + 2)..].TrimStart();
        }
        if (!trimmed.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)
            && !trimmed.StartsWith("WITH", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        return !System.Text.RegularExpressions.Regex.IsMatch(
            sql,
            @"\b(INSERT|UPDATE|DELETE|DROP|ALTER|TRUNCATE|EXEC|EXECUTE|MERGE|CREATE|GRANT|REVOKE)\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
            | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    }

    /// <summary>
    /// 持久化执行日志并更新任务统计字段
    /// </summary>
    /// <param name="seedContext">租户上下文</param>
    /// <param name="task">定时任务</param>
    /// <param name="executeTime">执行时间</param>
    /// <param name="durationMs">耗时毫秒</param>
    /// <param name="executeParams">执行参数快照</param>
    /// <param name="executeMessage">执行消息</param>
    /// <param name="errorInfo">错误信息</param>
    /// <param name="executeStatus">执行状态</param>
    /// <param name="context">Quartz 上下文</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>写入后的执行日志</returns>
    private async Task<TaktQuartzLog> PersistExecutionResultAsync(
        TaktSeedContext seedContext,
        TaktQuartzTask task,
        DateTime executeTime,
        long durationMs,
        string? executeParams,
        string executeMessage,
        string errorInfo,
        TaktExecuteStatus executeStatus,
        IJobExecutionContext context,
        CancellationToken cancellationToken)
    {
        var (executeIp, executeHost) = TaktServerHostHelper.ResolveQuartzExecuteEndpoint();
        var log = TaktQuartzSchedulingHelper.BuildQuartzLog(
            task,
            executeTime,
            durationMs,
            executeParams,
            executeMessage,
            string.IsNullOrWhiteSpace(errorInfo) ? null : errorInfo,
            executeStatus,
            executeIp,
            executeHost);
        TaktCompanyScopeFillHelper.ApplyCompanyScopeFromConfiguration(
            log,
            log.TenantCode,
            log.CompanyCode,
            _configuration);
        log.Id = await TaktPrimaryKeyInsertHelper.InsertEntityReturnInt64Async(
            seedContext.Db,
            log,
            TaktPrimaryKeyInsertHelper.RuntimeOptions,
            cancellationToken);
        task.ExecuteCount = checked(task.ExecuteCount + 1);
        task.LastRunAt = executeTime;
        task.NextRunAt = TaktQuartzSchedulingHelper.ResolveNextRunAt(context);
        await seedContext.Db.Updateable(task)
            .UpdateColumns(x => new { x.ExecuteCount, x.LastRunAt, x.NextRunAt })
            .ExecuteCommandAsync(cancellationToken);
        return log;
    }
}
