// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：TaktUserPasswordTemporaryService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：用户密码一次性链接服务实现：令牌摘要 + 令牌派生密钥加密密文，邮件不含密码
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Takt.Application.Dtos.Identity;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Application.Services.Identity;

/// <summary>
/// 用户密码一次性链接服务
/// </summary>
public class TaktUserPasswordTemporaryService : TaktServiceBase, ITaktUserPasswordTemporaryService
{
    private const string InvalidMessage = "链接无效或已失效";
    private readonly ITaktTenantRepository<TaktUserPasswordTemporary> _temporaryRepository;
    private readonly ITaktTenantRepository<TaktUser> _userRepository;
    private readonly ITaktTenantRepository<TaktUserPasswordHistory> _passwordHistoryRepository;
    private readonly IConfiguration _configuration;
    private readonly TaktPasswordPolicyOptions _passwordPolicyOptions;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="temporaryRepository">一次性链接仓储</param>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="passwordHistoryRepository">密码历史仓储</param>
    /// <param name="configuration">应用配置（推导前端链接根地址）</param>
    /// <param name="passwordPolicyOptions">密码策略配置</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktUserPasswordTemporaryService(
        ITaktTenantRepository<TaktUserPasswordTemporary> temporaryRepository,
        ITaktTenantRepository<TaktUser> userRepository,
        ITaktTenantRepository<TaktUserPasswordHistory> passwordHistoryRepository,
        IConfiguration configuration,
        IOptions<TaktPasswordPolicyOptions> passwordPolicyOptions,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _temporaryRepository = temporaryRepository;
        _userRepository = userRepository;
        _passwordHistoryRepository = passwordHistoryRepository;
        _configuration = configuration;
        _passwordPolicyOptions = passwordPolicyOptions.Value;
    }

    /// <summary>
    /// 为用户创建一次性链接（同时作废该用户此前未使用的旧链接）
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="plainPassword">当前已生效或即将生效的明文密码（以令牌派生密钥加密保存，供「获取密码」）</param>
    /// <param name="changeType">链接用途（TaktPasswordChangeTypes；用户自设密码时作为历史来源）</param>
    /// <returns>链接记录ID与完整链接 URL</returns>
    public async Task<(long TemporaryId, string Url)> CreateTemporaryAsync(long userId, string plainPassword, int changeType)
    {
        ArgumentException.ThrowIfNullOrEmpty(plainPassword);
        var token = TaktTemporarySecretHelper.GenerateToken();
        var link = await _temporaryRepository.CreateAsync(new TaktUserPasswordTemporary
        {
            UserId = userId,
            TokenLookup = TaktTemporarySecretHelper.ComputeLookup(token),
            CipherPassword = TaktTemporarySecretHelper.Encrypt(plainPassword, token),
            ChangeType = changeType,
        });
        var olds = await _temporaryRepository.GetListAsync(x => x.UserId == userId && x.UsedAt == null && x.Id != link.Id);
        foreach (var old in olds)
        {
            await BurnAsync(old);
        }

        return (link.Id, BuildUrl(token));
    }

    /// <summary>
    /// 作废链接（邮件发送失败时调用）
    /// </summary>
    /// <param name="temporaryId">链接记录ID</param>
    /// <returns>任务</returns>
    public async Task RevokeTemporaryAsync(long temporaryId)
    {
        var link = await _temporaryRepository.GetByIdAsync(temporaryId);
        if (link != null && link.UsedAt == null)
        {
            await BurnAsync(link);
        }
    }

    /// <summary>
    /// 凭令牌一次性获取密码（匿名；取回即作废）
    /// </summary>
    /// <param name="dto">令牌请求 DTO</param>
    /// <returns>登录名与密码</returns>
    public async Task<TaktUserPasswordTemporaryRetrieveResultDto> RetrieveAsync(TaktUserPasswordTemporaryRetrieveDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var token = NormalizeToken(dto.Token);
        var link = await FindUsableTemporaryAsync(token);
        // 先验证登录名：不一致直接拒绝，链接保持有效
        var user = await LoadVerifiedUserAsync(link, dto.UserName);
        string plain;
        try
        {
            plain = TaktTemporarySecretHelper.Decrypt(link.CipherPassword, token);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            ThrowBusinessException(InvalidMessage);
            throw;
        }

        // 先作废再返回明文：作废失败则抛错，不泄露密码
        await BurnAsync(link);
        return new TaktUserPasswordTemporaryRetrieveResultDto
        {
            UserName = user.UserName,
            Password = plain,
        };
    }

    /// <summary>
    /// 凭令牌设置自己的新密码（匿名；设置成功即作废）
    /// </summary>
    /// <param name="dto">令牌与新密码 DTO</param>
    /// <returns>登录名</returns>
    public async Task<TaktUserPasswordTemporarySetResultDto> SetPasswordAsync(TaktUserPasswordTemporarySetDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var token = NormalizeToken(dto.Token);
        var link = await FindUsableTemporaryAsync(token);
        // 先验证登录名：不一致直接拒绝，链接保持有效
        var user = await LoadVerifiedUserAsync(link, dto.UserName);
        if (dto.NewPassword != dto.ConfirmPassword)
        {
            ThrowBusinessException("两次输入的新密码不一致");
        }

        if (!TaktPasswordPolicyHelper.TryValidate(dto.NewPassword, _passwordPolicyOptions, out var i18nKey, new TaktPasswordUserContext(user.UserName)))
        {
            ThrowBusinessExceptionLocalized(i18nKey);
        }

        await EnsurePasswordNotReusedAsync(user, dto.NewPassword);
        var now = DateTime.Now;
        user.PasswordHash = TaktEncryptHelper.HashPassword(dto.NewPassword);
        user.PasswordChangedAt = now;
        user.LoginFailCount = 0;
        user.LockedUntil = null;
        user.UpdatedAt = now;
        await _userRepository.UpdateAsync(user);
        await _passwordHistoryRepository.CreateAsync(new TaktUserPasswordHistory
        {
            TenantCode = user.TenantCode,
            UserId = user.Id,
            PasswordHash = user.PasswordHash,
            ChangeType = link.ChangeType,
        });
        await BurnAsync(link);
        LogInformation("用户通过一次性链接设置了新密码: UserId={UserId}", user.Id);
        return new TaktUserPasswordTemporarySetResultDto { UserName = user.UserName };
    }

    /// <summary>
    /// 加载链接所属用户并验证用户输入的登录名（忽略大小写）；验证失败抛业务异常，链接不作废
    /// </summary>
    /// <param name="link">链接记录</param>
    /// <param name="inputUserName">用户输入的登录名</param>
    /// <returns>链接所属用户</returns>
    private async Task<TaktUser> LoadVerifiedUserAsync(TaktUserPasswordTemporary link, string? inputUserName)
    {
        var user = await _userRepository.GetByIdAsync(link.UserId);
        if (user == null)
        {
            ThrowBusinessException(InvalidMessage);
        }

        if (!string.Equals(user!.UserName?.Trim(), inputUserName?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            ThrowBusinessException("登录名不正确，请输入收到此邮件的账号登录名");
        }

        return user;
    }

    /// <summary>
    /// 校验令牌格式并返回去空白令牌
    /// </summary>
    /// <param name="token">原始令牌</param>
    /// <returns>64 位令牌</returns>
    private string NormalizeToken(string? token)
    {
        var value = token?.Trim() ?? string.Empty;
        if (value.Length != 64)
        {
            ThrowBusinessException(InvalidMessage);
        }

        return value;
    }

    /// <summary>
    /// 按令牌查找仍可用的链接（未使用、密文未清空；无时间期限）
    /// </summary>
    /// <param name="token">64 位令牌</param>
    /// <returns>链接记录</returns>
    private async Task<TaktUserPasswordTemporary> FindUsableTemporaryAsync(string token)
    {
        var lookup = TaktTemporarySecretHelper.ComputeLookup(token);
        var link = await _temporaryRepository.FirstAsync(x => x.TokenLookup == lookup);
        if (link == null
            || link.UsedAt != null
            || string.IsNullOrEmpty(link.CipherPassword))
        {
            ThrowBusinessException(InvalidMessage);
        }

        return link!;
    }

    /// <summary>
    /// 作废链接：标记已使用并清空密文
    /// </summary>
    /// <param name="link">链接记录</param>
    /// <returns>任务</returns>
    private async Task BurnAsync(TaktUserPasswordTemporary link)
    {
        link.UsedAt = DateTime.Now;
        link.CipherPassword = string.Empty;
        await _temporaryRepository.UpdateAsync(link);
    }

    /// <summary>
    /// 校验新密码不得与当前密码、禁止期内历史密码相同
    /// </summary>
    /// <param name="user">用户（含当前密码哈希）</param>
    /// <param name="plainPassword">新明文密码</param>
    /// <returns>任务</returns>
    private async Task EnsurePasswordNotReusedAsync(TaktUser user, string plainPassword)
    {
        if (TaktEncryptHelper.VerifyPassword(plainPassword, user.PasswordHash))
        {
            ThrowBusinessException("新密码不能与当前密码相同");
        }

        var months = _passwordPolicyOptions.ReuseForbiddenMonths;
        if (months <= 0)
        {
            return;
        }

        var since = DateTime.Now.AddMonths(-months);
        var userId = user.Id;
        var histories = await _passwordHistoryRepository.GetListAsync(h => h.UserId == userId && h.CreatedAt >= since);
        if (histories.Any(h => TaktEncryptHelper.VerifyPassword(plainPassword, h.PasswordHash)))
        {
            ThrowBusinessException($"新密码不能与近{months}个月内使用过的密码相同");
        }
    }

    /// <summary>
    /// 构建一次性链接页 URL（前端根地址由 OpenIddict FrontendLoginUrl 推导；附租户编码供匿名请求定位数据）
    /// </summary>
    /// <param name="token">链接令牌</param>
    /// <returns>链接 URL</returns>
    private string BuildUrl(string token)
    {
        var openIddict = _configuration.BindOptions<TaktOpenIddictOptions>(TaktOpenIddictOptions.SectionName);
        var loginUrl = openIddict.FrontendLoginUrl?.Trim() ?? string.Empty;
        var baseUrl = loginUrl.EndsWith("/login", StringComparison.OrdinalIgnoreCase)
            ? loginUrl[..^"/login".Length]
            : loginUrl.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            baseUrl = "https://localhost:60081";
        }

        return $"{baseUrl}/password-temporary?token={Uri.EscapeDataString(token)}&tenant={Uri.EscapeDataString(CurrentTenantCode)}";
    }
}
