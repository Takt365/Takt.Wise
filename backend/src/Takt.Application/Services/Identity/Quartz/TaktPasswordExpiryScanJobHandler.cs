// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity.Quartz
// 文件名称：TaktPasswordExpiryScanJobHandler.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：Quartz 每日扫描密码到期用户，到期前 7 天与到期当天各发一次提醒邮件
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Interfaces;
using Takt.Shared.Constants;

namespace Takt.Application.Services.Identity.Quartz;

/// <summary>
/// 密码到期提醒扫描处理器
/// </summary>
public sealed class TaktPasswordExpiryScanJobHandler : ITaktQuartzJobHandler
{
    private readonly ITaktUserPasswordExpiryService _passwordExpiryService;

    /// <summary>
    /// 初始化扫描处理器
    /// </summary>
    /// <param name="passwordExpiryService">密码到期提醒服务</param>
    public TaktPasswordExpiryScanJobHandler(ITaktUserPasswordExpiryService passwordExpiryService)
    {
        _passwordExpiryService = passwordExpiryService;
    }

    /// <summary>
    /// 处理器键（与 TaktQuartzTask.ClassName 匹配）
    /// </summary>
    public string HandlerKey => TaktQuartzConstants.HandlerPasswordExpiryScan;

    /// <summary>
    /// 执行任务逻辑
    /// </summary>
    /// <param name="context">执行上下文</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task ExecuteAsync(TaktQuartzJobContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.ExecuteMessage = await _passwordExpiryService.SendPasswordExpiryRemindersAsync(
            context.Task.CompanyCode ?? string.Empty,
            cancellationToken);
    }
}
