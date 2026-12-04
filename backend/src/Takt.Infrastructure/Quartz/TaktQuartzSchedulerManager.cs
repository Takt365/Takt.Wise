// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Quartz
// 文件名称：TaktQuartzSchedulerManager.cs
// 创建时间：2026-06-11
// 创建人：Takt365(Cursor AI)
// 功能描述：Quartz 调度管理器实现（注册/暂停/立即执行/启动加载）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Quartz;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Infrastructure.Data.Context;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Infrastructure.Quartz;

/// <summary>
/// Quartz 调度管理器实现
/// </summary>
public sealed class TaktQuartzSchedulerManager : ITaktQuartzSchedulerManager
{
    private const int TaskStatusNormal = 0;
    private const int TaskStatusPaused = 1;
    private const int TriggerTypeSimple = 0;
    private const int TriggerTypeCron = 1;
    private const int MisfireIgnore = 1;
    private const int MisfireFireAndProceed = 2;
    private const int MisfireDoNothing = 3;

    /// <summary>
    /// 立即执行使用的 Job 分组后缀。与周期任务分组隔开，暂停/恢复/覆盖周期触发器不会作用到立即执行。
    /// </summary>
    private const string ManualGroupSuffix = "_manual";
    private readonly IConfiguration _configuration;
    private readonly TaktQuartzOptions _options;
    private readonly ISchedulerFactory _schedulerFactory;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="schedulerFactory">Quartz 调度器工厂</param>
    /// <param name="configuration">应用配置</param>
    /// <param name="options">Quartz 配置</param>
    public TaktQuartzSchedulerManager(
        ISchedulerFactory schedulerFactory,
        IConfiguration configuration,
        IOptions<TaktQuartzOptions> options)
    {
        ArgumentNullException.ThrowIfNull(schedulerFactory);
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(options);
        _schedulerFactory = schedulerFactory;
        _configuration = configuration;
        _options = options.Value;
    }

    /// <summary>
    /// 调度周期任务（只覆盖该任务自己的 JobKey；不碰立即执行分组）
    /// </summary>
    /// <param name="task">定时任务实体</param>
    /// <param name="UserName">触发/创建用户（写入 JobDataMap）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task ScheduleQuartzTaskAsync(
        TaktQuartzTask task,
        string? UserName = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        EnsureEnabled();
        var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
        var jobKey = BuildJobKey(task);
        var triggerKey = BuildTriggerKey(task);
        var jobDetail = BuildJobDetail(task, UserName);
        var trigger = BuildTrigger(task, triggerKey);
        var scheduleOptions = new ScheduleJobOptions
        {
            Replace = true,
            Paused = task.TaskStatus == TaskStatusPaused,
        };
        await scheduler.ScheduleJob(jobDetail, trigger, scheduleOptions, cancellationToken);
        TaktLogger.Information("[Quartz] 已调度任务 {TaskCode} Job={JobKey}", task.TaskCode, jobKey);
    }

    /// <summary>
    /// 从调度器移除定时任务
    /// </summary>
    /// <param name="task">定时任务实体</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task RemoveQuartzTaskAsync(TaktQuartzTask task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (!_options.Enabled)
        {
            return;
        }
        var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
        var jobKey = BuildJobKey(task);
        if (await scheduler.GetJobDetail(jobKey, cancellationToken) != null)
        {
            await scheduler.DeleteJob(jobKey, cancellationToken);
            TaktLogger.Information("[Quartz] 已移除任务 {TaskCode} Job={JobKey}", task.TaskCode, jobKey);
        }
    }

    /// <summary>
    /// 启动（恢复）定时任务调度
    /// </summary>
    /// <remarks>
    /// 必须重新 Schedule，不能仅 Resume：应用启动时 LoadAll 只装载 TaskStatus=正常 的任务；
    /// 原先「暂停」任务不在内存调度器中，若只 Resume 会出现「库中已是正常、调度器却无 Job」而永不触发。
    /// </remarks>
    /// <param name="task">定时任务实体</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task StartQuartzTaskAsync(TaktQuartzTask task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        EnsureEnabled();
        await ScheduleQuartzTaskAsync(task, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 暂停周期触发器（只暂停该 JobKey；立即执行在独立分组，不受影响）
    /// </summary>
    /// <param name="task">定时任务实体</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task PauseQuartzTaskAsync(TaktQuartzTask task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        if (!_options.Enabled)
        {
            return;
        }
        var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
        var jobKey = BuildJobKey(task);
        if (await scheduler.GetJobDetail(jobKey, cancellationToken) != null)
        {
            await scheduler.PauseJob(jobKey, cancellationToken);
        }
    }

    /// <summary>
    /// 立即执行一次定时任务（独立一次性 Job，暂停的周期触发器不会挡住它）
    /// </summary>
    /// <param name="task">定时任务实体</param>
    /// <param name="UserName">触发用户</param>
    /// <param name="executeParams">本次触发执行参数（非空则覆盖任务配置 ExecuteParams）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task RunQuartzTaskNowAsync(
        TaktQuartzTask task,
        string? UserName = null,
        string? executeParams = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        EnsureEnabled();
        var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
        var jobKey = BuildJobKey(task);
        var manualGroup = jobKey.Group + ManualGroupSuffix;
        var effectiveParams = !string.IsNullOrWhiteSpace(executeParams)
            ? executeParams.Trim()
            : (task.ExecuteParams ?? string.Empty);
        var periodicRunning = await scheduler.QueryFireInstances(
            new FireInstanceQuery { Job = jobKey },
            cancellationToken);
        if (periodicRunning.Items.Count > 0)
        {
            TaktLogger.Information(
                "[Quartz] 周期任务正在执行，立即执行使用独立分组，互不暂停 TaskId={TaskId}, Code={TaskCode}, PeriodicJob={JobKey}",
                task.Id,
                task.TaskCode,
                jobKey);
        }
        // 不挂在周期 Job 上：周期任务暂停时，同组的一次性触发会被存成暂停，Job 体不会进 Execute。
        // 立即执行使用独立分组 + 非持久并发 Job，不 Resume/Pause 周期触发器。
        var manualKey = new JobKey($"{jobKey.Name}_now_{DateTime.UtcNow.Ticks}", manualGroup);
        var manualJob = JobBuilder.Create<TaktQuartzConcurrentJob>()
            .WithIdentity(manualKey)
            .StoreDurably(false)
            .UsingJobData(TaktQuartzJobDataKeys.TenantCode, task.TenantCode ?? string.Empty)
            .UsingJobData(TaktQuartzJobDataKeys.CompanyCode, task.CompanyCode ?? string.Empty)
            .UsingJobData(TaktQuartzJobDataKeys.QuartzTaskId, task.Id)
            .UsingJobData(TaktQuartzJobDataKeys.UserName, UserName ?? string.Empty)
            .UsingJobData(TaktQuartzJobDataKeys.ManualTrigger, 1)
            .UsingJobData(TaktQuartzJobDataKeys.ExecuteParams, effectiveParams)
            .Build();
        var manualTrigger = TriggerBuilder.Create()
            .WithIdentity(new TriggerKey(manualKey.Name, manualKey.Group))
            .ForJob(manualJob)
            .StartNow()
            .WithSimpleSchedule(schedule => schedule
                .WithRepeatCount(0)
                .WithMisfireInstruction(SimpleTriggerMisfireInstruction.FireNow))
            .Build();
        TaktQuartzJobExecutionLogger.LogManualTrigger(task, UserName, manualKey.ToString(), effectiveParams);
        await scheduler.ScheduleJob(manualJob, manualTrigger, default, cancellationToken);
    }

    /// <summary>
    /// 启动时加载所有租户的正常状态任务
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task LoadAllQuartzTasksAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled || !_options.LoadTasksOnStartup)
        {
            return;
        }
        var tenantConnections = _configuration.GetTenantConnections();
        var loadedCount = 0;
        foreach (var (tenantCode, _) in tenantConnections)
        {
            using var seedContext = new TaktSeedContext(_configuration, tenantCode);
            var tasks = await seedContext.Db.Queryable<TaktQuartzTask>()
                .Where(x => x.IsDeleted == 0 && x.TaskStatus == TaskStatusNormal)
                .ToListAsync(cancellationToken);
            foreach (var task in tasks)
            {
                await ScheduleQuartzTaskAsync(task, cancellationToken: cancellationToken);
                loadedCount++;
            }
        }
        TaktLogger.Information("[Quartz] 启动加载完成，共调度 {Count} 个正常状态任务", loadedCount);
    }

    /// <summary>
    /// 校验 Quartz 已启用
    /// </summary>
    private void EnsureEnabled()
    {
        if (!_options.Enabled)
        {
            throw new InvalidOperationException("Quartz 调度未启用，请在配置 Quartz:Enabled 后重试");
        }
    }

    /// <summary>
    /// 构建 JobKey（租户+公司+分组隔离）
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <returns>JobKey</returns>
    private static JobKey BuildJobKey(TaktQuartzTask task)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(task.JobName);
        ArgumentException.ThrowIfNullOrWhiteSpace(task.JobGroup);
        var group = $"{task.TenantCode}_{task.CompanyCode}_{task.JobGroup}";
        return new JobKey(task.JobName, group);
    }

    /// <summary>
    /// 构建 TriggerKey
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <returns>TriggerKey</returns>
    private static TriggerKey BuildTriggerKey(TaktQuartzTask task)
    {
        var jobKey = BuildJobKey(task);
        return new TriggerKey($"{jobKey.Name}_trigger", jobKey.Group);
    }

    /// <summary>
    /// 构建 JobDetail
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <returns>JobDetail</returns>
    private static IJobDetail BuildJobDetail(TaktQuartzTask task, string? UserName = null)
    {
        var jobKey = BuildJobKey(task);
        if (task.Concurrent == 1)
        {
            return JobBuilder.Create<TaktQuartzConcurrentJob>()
                .WithIdentity(jobKey)
                .UsingJobData(TaktQuartzJobDataKeys.TenantCode, task.TenantCode ?? string.Empty)
                .UsingJobData(TaktQuartzJobDataKeys.CompanyCode, task.CompanyCode ?? string.Empty)
                .UsingJobData(TaktQuartzJobDataKeys.QuartzTaskId, task.Id)
                .UsingJobData(TaktQuartzJobDataKeys.UserName, UserName ?? string.Empty)
                .UsingJobData(TaktQuartzJobDataKeys.ExecuteParams, task.ExecuteParams ?? string.Empty)
                .Build();
        }
        return JobBuilder.Create<TaktQuartzSequentialJob>()
            .WithIdentity(jobKey)
            .UsingJobData(TaktQuartzJobDataKeys.TenantCode, task.TenantCode ?? string.Empty)
            .UsingJobData(TaktQuartzJobDataKeys.CompanyCode, task.CompanyCode ?? string.Empty)
            .UsingJobData(TaktQuartzJobDataKeys.QuartzTaskId, task.Id)
            .UsingJobData(TaktQuartzJobDataKeys.UserName, UserName ?? string.Empty)
            .UsingJobData(TaktQuartzJobDataKeys.ExecuteParams, task.ExecuteParams ?? string.Empty)
            .Build();
    }

    /// <summary>
    /// 构建 Trigger
    /// </summary>
    /// <param name="task">定时任务</param>
    /// <param name="triggerKey">触发器键</param>
    /// <returns>Trigger</returns>
    private static ITrigger BuildTrigger(TaktQuartzTask task, TriggerKey triggerKey)
    {
        var builder = TriggerBuilder.Create()
            .WithIdentity(triggerKey)
            .ForJob(BuildJobKey(task));
        if (task.FirstRunAt.HasValue && task.FirstRunAt.Value > DateTime.Now)
        {
            builder = builder.StartAt(task.FirstRunAt.Value);
        }
        else
        {
            builder = builder.StartNow();
        }
        if (task.TriggerType == TriggerTypeCron)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(task.CronExpression);
            if (!CronExpression.TryParse(task.CronExpression, out _))
            {
                throw new ArgumentException($"Cron 表达式无效：{task.CronExpression}");
            }
            var cronBuilder = CronScheduleBuilder.Create(task.CronExpression);
            cronBuilder = ApplyCronMisfirePolicy(cronBuilder, task.MisfirePolicy);
            return builder.WithSchedule(cronBuilder).Build();
        }
        // IntervalSeconds<=0：一次性触发（用于后台备份等按 FirstRunAt 单次执行）
        if (task.IntervalSeconds <= 0)
        {
            var oneShotBuilder = SimpleScheduleBuilder.Create().WithRepeatCount(0);
            oneShotBuilder = ApplySimpleMisfirePolicy(oneShotBuilder, task.MisfirePolicy);
            return builder.WithSchedule(oneShotBuilder).Build();
        }
        var interval = Math.Max(1, task.IntervalSeconds);
        var simpleBuilder = SimpleScheduleBuilder.Create()
            .WithInterval(TimeSpan.FromSeconds(interval))
            .RepeatForever();
        simpleBuilder = ApplySimpleMisfirePolicy(simpleBuilder, task.MisfirePolicy);
        return builder.WithSchedule(simpleBuilder).Build();
    }

    /// <summary>
    /// 应用 Cron Misfire 策略
    /// </summary>
    /// <param name="builder">Cron 调度构建器</param>
    /// <param name="misfirePolicy">Misfire 策略</param>
    /// <returns>构建器</returns>
    private static CronScheduleBuilder ApplyCronMisfirePolicy(CronScheduleBuilder builder, int misfirePolicy)
    {
        return misfirePolicy switch
        {
            MisfireIgnore => builder.WithMisfireInstruction(CronTriggerMisfireInstruction.IgnoreMisfires),
            MisfireFireAndProceed => builder.WithMisfireInstruction(CronTriggerMisfireInstruction.FireAndProceed),
            MisfireDoNothing => builder.WithMisfireInstruction(CronTriggerMisfireInstruction.DoNothing),
            _ => builder,
        };
    }

    /// <summary>
    /// 应用 Simple Misfire 策略
    /// </summary>
    /// <param name="builder">Simple 调度构建器</param>
    /// <param name="misfirePolicy">Misfire 策略</param>
    /// <returns>构建器</returns>
    private static SimpleScheduleBuilder ApplySimpleMisfirePolicy(SimpleScheduleBuilder builder, int misfirePolicy)
    {
        return misfirePolicy switch
        {
            MisfireIgnore => builder.WithMisfireInstruction(SimpleTriggerMisfireInstruction.IgnoreMisfires),
            MisfireFireAndProceed => builder.WithMisfireInstruction(SimpleTriggerMisfireInstruction.NowWithExistingCount),
            MisfireDoNothing => builder.WithMisfireInstruction(SimpleTriggerMisfireInstruction.NextWithExistingCount),
            _ => builder,
        };
    }
}
