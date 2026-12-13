// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：TaktUserPasswordExpiryService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：密码到期处理：到期前 7 天提醒一次；到期（含已逾期）自动更新密码并邮件发送新密码
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.HumanResource.Personnel;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Application.Services.Identity;

/// <summary>
/// 密码到期处理服务
/// </summary>
public class TaktUserPasswordExpiryService : TaktServiceBase, ITaktUserPasswordExpiryService
{
    /// <summary>
    /// 到期前提前提醒天数
    /// </summary>
    private const int AdvanceRemindDays = 7;

    private readonly ITaktTenantRepository<TaktUser> _userRepository;
    private readonly ITaktCompanyRepository<TaktEmployeeHeader> _employeeRepository;
    private readonly ITaktUserAccountMailService _accountMailService;
    private readonly ITaktUserPasswordAutoResetService _passwordAutoResetService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="employeeRepository">员工仓储</param>
    /// <param name="accountMailService">账号邮件服务</param>
    /// <param name="passwordAutoResetService">密码自动重置服务</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktUserPasswordExpiryService(
        ITaktTenantRepository<TaktUser> userRepository,
        ITaktCompanyRepository<TaktEmployeeHeader> employeeRepository,
        ITaktUserAccountMailService accountMailService,
        ITaktUserPasswordAutoResetService passwordAutoResetService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
        _accountMailService = accountMailService;
        _passwordAutoResetService = passwordAutoResetService;
    }

    /// <summary>
    /// 扫描当前租户下启用且设置了密码过期天数的用户，处理所属公司为指定公司的员工。
    /// 到期日 = 密码修改时间的日期 + PasswordExpireDays；距到期 7 天发提醒邮件；到期当天及已逾期的用户自动生成新密码并邮件发送。
    /// 密码修改时间为空的旧账号首次扫描时写入当前时间并从此起算。
    /// </summary>
    /// <param name="companyCode">公司代码（仅处理员工所属公司与之相同的用户，避免多公司任务重复发送）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>执行摘要</returns>
    public async Task<string> SendPasswordExpiryRemindersAsync(string companyCode, CancellationToken cancellationToken = default)
    {
        var company = companyCode?.Trim() ?? string.Empty;
        var now = DateTime.Now;
        var today = now.Date;
        var users = await _userRepository.GetListAsync(u =>
            u.PasswordExpireDays > 0 && u.UserStatus == 1 && u.EmployeeHeaderId > 0);

        // 尚无密码修改时间的旧账号：从首次扫描起算有效期，避免上线当天集中到期
        var stamped = 0;
        var due = new List<(TaktUser User, int DaysRemaining, DateTime ExpireDate)>();
        foreach (var user in users)
        {
            if (user.PasswordChangedAt == null)
            {
                user.PasswordChangedAt = now;
                await _userRepository.UpdateAsync(user);
                stamped++;
                continue;
            }

            var expireDate = user.PasswordChangedAt.Value.Date.AddDays(user.PasswordExpireDays);
            var daysRemaining = (expireDate - today).Days;
            if (daysRemaining == AdvanceRemindDays || daysRemaining <= 0)
            {
                due.Add((user, daysRemaining, expireDate));
            }
        }

        if (due.Count == 0)
        {
            return $"密码到期处理：无需处理（公司 {company}，启用且设置过期天数的用户 {users.Count} 个，首次起算 {stamped} 个）";
        }

        var employeeIds = due.Select(x => x.User.EmployeeHeaderId).Distinct().ToList();
        var employees = await _employeeRepository.GetListAsync(e =>
            employeeIds.Contains(e.Id) && e.CompanyCode == company);
        var employeeMap = employees.ToDictionary(e => e.Id);
        var reminded = 0;
        var reset = 0;
        var failed = 0;
        var skippedBuiltIn = 0;
        foreach (var item in due)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!employeeMap.TryGetValue(item.User.EmployeeHeaderId, out var employee))
            {
                continue;
            }

            if (item.DaysRemaining == AdvanceRemindDays)
            {
                var displayName = string.IsNullOrWhiteSpace(employee.EmployeeName)
                    ? item.User.NickName
                    : employee.EmployeeName.Trim();
                await _accountMailService.NotifyPasswordExpiringAsync(
                    item.User.UserName,
                    item.DaysRemaining,
                    item.ExpireDate,
                    employee.Email,
                    displayName,
                    employee.CompanyCode);
                reminded++;
                continue;
            }

            // 内置账号不自动改密（与手动重置一致），须本人或管理员处理
            if (item.User.IsBuiltIn == 1)
            {
                skippedBuiltIn++;
                continue;
            }

            if (await _passwordAutoResetService.ResetAndSendAsync(item.User, employee, true))
            {
                reset++;
            }
            else
            {
                failed++;
                LogWarning($"密码到期自动更新未执行（邮箱无效或发信失败，密码未变更）: UserName={item.User.UserName}");
            }
        }

        var message = $"密码到期处理：公司 {company}，提前{AdvanceRemindDays}天提醒 {reminded} 人，到期自动更新 {reset} 人，未更新 {failed} 人（邮箱无效或发信失败，次日重试），内置账号跳过 {skippedBuiltIn} 人，首次起算 {stamped} 人";
        LogInformation(message);
        return message;
    }
}
