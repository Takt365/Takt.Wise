// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：TaktUserPasswordAutoResetService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：自动生成随机密码、邮件发送并写入：密码到期自动更新与用户找回密码共用
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Options;
using Takt.Domain.Entities.HumanResource.Personnel;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Application.Services.Identity;

/// <summary>
/// 密码自动重置服务
/// </summary>
public class TaktUserPasswordAutoResetService : TaktServiceBase, ITaktUserPasswordAutoResetService
{
    private readonly ITaktTenantRepository<TaktUser> _userRepository;
    private readonly ITaktTenantRepository<TaktUserPasswordHistory> _passwordHistoryRepository;
    private readonly ITaktUserAccountMailService _accountMailService;
    private readonly ITaktUserPasswordTemporaryService _passwordTemporaryService;
    private readonly TaktPasswordPolicyOptions _passwordPolicyOptions;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="passwordHistoryRepository">密码历史仓储</param>
    /// <param name="accountMailService">账号邮件服务</param>
    /// <param name="passwordTemporaryService">密码一次性链接服务</param>
    /// <param name="passwordPolicyOptions">密码策略配置</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktUserPasswordAutoResetService(
        ITaktTenantRepository<TaktUser> userRepository,
        ITaktTenantRepository<TaktUserPasswordHistory> passwordHistoryRepository,
        ITaktUserAccountMailService accountMailService,
        ITaktUserPasswordTemporaryService passwordTemporaryService,
        IOptions<TaktPasswordPolicyOptions> passwordPolicyOptions,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _userRepository = userRepository;
        _passwordHistoryRepository = passwordHistoryRepository;
        _accountMailService = accountMailService;
        _passwordTemporaryService = passwordTemporaryService;
        _passwordPolicyOptions = passwordPolicyOptions.Value;
    }

    /// <summary>
    /// 生成满足策略的随机密码，先邮件发送给员工邮箱，发送成功后再写入用户密码并记录密码历史。
    /// 邮箱无效或发信失败时不修改密码，避免用户被锁在不知道新密码的状态。
    /// </summary>
    /// <param name="user">要重置的用户（内置用户由调用方排除）</param>
    /// <param name="employee">用户关联的员工（取邮箱、姓名、公司）</param>
    /// <param name="isExpired">true=密码到期自动更新；false=用户找回密码</param>
    /// <returns>已发送并写入新密码为 true；否则 false</returns>
    public async Task<bool> ResetAndSendAsync(TaktUser user, TaktEmployeeHeader employee, bool isExpired)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(employee);
        var plainPassword = await GenerateUniquePasswordAsync(user);
        var displayName = string.IsNullOrWhiteSpace(employee.EmployeeName) ? user.NickName : employee.EmployeeName.Trim();
        // 邮件只发一次性链接（用户点击后自设新密码或一次性获取该系统生成密码），不含密码
        var (temporaryId, temporaryUrl) = await _passwordTemporaryService.CreateTemporaryAsync(
            user.Id,
            plainPassword,
            isExpired ? TaktPasswordChangeTypes.ExpiredAutoReset : TaktPasswordChangeTypes.ForgotReset);
        var sent = await _accountMailService.SendPasswordAutoResetAsync(
            user.UserName,
            temporaryUrl,
            isExpired,
            employee.Email,
            displayName,
            employee.CompanyCode);
        if (!sent)
        {
            await _passwordTemporaryService.RevokeTemporaryAsync(temporaryId);
            return false;
        }

        var now = DateTime.Now;
        user.PasswordHash = TaktEncryptHelper.HashPassword(plainPassword);
        user.PasswordChangedAt = now;
        user.LoginFailCount = 0;
        user.LockedUntil = null;
        user.UpdatedBy = CurrentUserId;
        user.UpdatedAt = now;
        await _userRepository.UpdateAsync(user);
        await _passwordHistoryRepository.CreateAsync(new TaktUserPasswordHistory
        {
            TenantCode = user.TenantCode,
            UserId = user.Id,
            PasswordHash = user.PasswordHash,
            ChangeType = isExpired ? TaktPasswordChangeTypes.ExpiredAutoReset : TaktPasswordChangeTypes.ForgotReset,
        });
        LogInformation("密码已自动重置并发送: UserId={UserId}, UserName={UserName}, Expired={Expired}", user.Id, user.UserName, isExpired);
        return true;
    }

    /// <summary>
    /// 生成按密码策略的 8 位随机密码，并保证不与本租户任何现有用户的当前密码相同，
    /// 也不与该用户近 ReuseForbiddenMonths 个月内用过的密码相同。
    /// 哈希带随机盐无法按值查找，只能逐个验证；用户数为租户内有限量，验证用并行并在命中后立即停止。
    /// </summary>
    /// <param name="user">要重置密码的用户</param>
    /// <returns>明文密码</returns>
    /// <exception cref="InvalidOperationException">多次尝试仍与现有密码重复</exception>
    private async Task<string> GenerateUniquePasswordAsync(TaktUser user)
    {
        var existingHashes = (await _userRepository.GetListAsync(u => u.PasswordHash != string.Empty))
            .Select(u => u.PasswordHash)
            .ToList();
        var months = _passwordPolicyOptions.ReuseForbiddenMonths;
        if (months > 0)
        {
            var since = DateTime.Now.AddMonths(-months);
            var userId = user.Id;
            var histories = await _passwordHistoryRepository.GetListAsync(h => h.UserId == userId && h.CreatedAt >= since);
            existingHashes.AddRange(histories.Select(h => h.PasswordHash));
        }

        for (var attempt = 0; attempt < 20; attempt++)
        {
            var candidate = TaktPasswordGeneratorHelper.Generate(_passwordPolicyOptions, new TaktPasswordUserContext(user.UserName));
            var used = existingHashes
                .AsParallel()
                .Any(hash => TaktEncryptHelper.VerifyPassword(candidate, hash));
            if (!used)
            {
                return candidate;
            }
        }

        throw new InvalidOperationException("多次生成的随机密码均与现有用户密码重复");
    }
}
