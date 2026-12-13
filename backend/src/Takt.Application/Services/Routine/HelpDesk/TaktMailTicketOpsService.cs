// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.HelpDesk
// 文件名称：TaktMailTicketOpsService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件工单扩展能力（密码策略/重置/一次性链接/历史；手工维护，generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Security.Cryptography;
using Mapster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Application.Services.Identity;
using Takt.Domain.Entities.HumanResource.Organization;
using Takt.Domain.Entities.HumanResource.Personnel;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Entities.Routine.HelpDesk;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Routine.HelpDesk;

/// <summary>
/// 邮件工单扩展能力服务（非标准 CRUD）
/// </summary>
public class TaktMailTicketOpsService : TaktServiceBase, ITaktMailTicketOpsService
{
    private readonly ITaktCompanyRepository<TaktMailTicket> _mailTicketRepository;
    private readonly ITaktCompanyRepository<TaktMailTicketHistory> _mailTicketHistoryRepository;
    private readonly ITaktCompanyRepository<TaktMailTicketTemporary> _temporaryRepository;
    private readonly TaktPasswordPolicyOptions _passwordPolicyOptions;
    private readonly ITaktCompanyRepository<TaktEmployeeHeader> _employeeRepository;
    private readonly ITaktCompanyRepository<TaktEmployeeDept> _employeeDeptRepository;
    private readonly ITaktCompanyRepository<TaktEmployeePost> _employeePostRepository;
    private readonly ITaktCompanyRepository<TaktDept> _deptRepository;
    private readonly ITaktCompanyRepository<TaktPost> _postRepository;
    private readonly ITaktUserAccountMailService _accountMailService;
    private readonly IConfiguration _configuration;
    private readonly ITaktTenantRepository<TaktUser> _userRepository;
    private const int MaxResetAllCount = 1000;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TaktMailTicketOpsService(
        ITaktCompanyRepository<TaktMailTicket> mailTicketRepository,
        ITaktCompanyRepository<TaktMailTicketHistory> mailTicketHistoryRepository,
        ITaktCompanyRepository<TaktMailTicketTemporary> temporaryRepository,
        IOptions<TaktPasswordPolicyOptions> passwordPolicyOptions,
        ITaktCompanyRepository<TaktEmployeeHeader> employeeRepository,
        ITaktCompanyRepository<TaktEmployeeDept> employeeDeptRepository,
        ITaktCompanyRepository<TaktEmployeePost> employeePostRepository,
        ITaktCompanyRepository<TaktDept> deptRepository,
        ITaktCompanyRepository<TaktPost> postRepository,
        ITaktUserAccountMailService accountMailService,
        IConfiguration configuration,
        ITaktTenantRepository<TaktUser> userRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mailTicketRepository = mailTicketRepository;
        _mailTicketHistoryRepository = mailTicketHistoryRepository;
        _temporaryRepository = temporaryRepository;
        var mailLength = Math.Max(6, passwordPolicyOptions.Value.MailPasswordLength);
        _passwordPolicyOptions = passwordPolicyOptions.Value.WithLength(mailLength, mailLength);
        _employeeRepository = employeeRepository;
        _employeeDeptRepository = employeeDeptRepository;
        _employeePostRepository = employeePostRepository;
        _deptRepository = deptRepository;
        _postRepository = postRepository;
        _accountMailService = accountMailService;
        _configuration = configuration;
        _userRepository = userRepository;
    }

/// <summary>
    /// 获取邮件密码复杂度策略
    /// </summary>
    /// <returns>密码策略 DTO</returns>
    public TaktMailTicketPolicyDto GetMailTicketPolicy()
    {
        return new TaktMailTicketPolicyDto
        {
            MinLength = Math.Max(6, _passwordPolicyOptions.MinLength),
            MaxLength = Math.Min(TaktPasswordPolicyHelper.DefaultMaxLength, Math.Max(_passwordPolicyOptions.MaxLength, _passwordPolicyOptions.MinLength)),
            MaxRepeatedCharacters = _passwordPolicyOptions.MaxRepeatedCharacters,
            MinDistinctCharacters = _passwordPolicyOptions.MinDistinctCharacters,
            MinLetterCharacters = _passwordPolicyOptions.MinLetterCharacters,
            MinDigitCharacters = _passwordPolicyOptions.MinDigitCharacters,
            ForbiddenCharacters = _passwordPolicyOptions.ForbiddenCharacters,
            RequiredCharacters = _passwordPolicyOptions.RequiredCharacters,
            AllowedCharacters = _passwordPolicyOptions.AllowedCharacters,
            MustStartWith = _passwordPolicyOptions.MustStartWith,
            RequireDigit = _passwordPolicyOptions.RequireDigit,
            RequireLowercase = _passwordPolicyOptions.RequireLowercase,
            RequireUppercase = _passwordPolicyOptions.RequireUppercase,
            RequireSpecialCharacter = _passwordPolicyOptions.RequireSpecialCharacter,
            MinCategoryCount = _passwordPolicyOptions.MinCategoryCount,
            MaxSpecialCharacters = _passwordPolicyOptions.MaxSpecialCharacters,
            ForbidSequentialCharacters = _passwordPolicyOptions.ForbidSequentialCharacters,
            ForbidUserName = _passwordPolicyOptions.ForbidUserName || _passwordPolicyOptions.ForbidUserNameIgnoreCase,
            ForbidUserId = _passwordPolicyOptions.ForbidUserId || _passwordPolicyOptions.ForbidUserIdIgnoreCase,
            ForbidInDictionary = _passwordPolicyOptions.ForbidInDictionary,
        };
    }

/// <summary>
    /// 检查明文密码强度
    /// </summary>
    /// <param name="dto">检查DTO</param>
    /// <returns>检查结果</returns>
    public TaktMailTicketCheckResultDto CheckMailTicketPassword(TaktMailTicketCheckDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var violations = TaktPasswordPolicyHelper.Check(dto.Password, _passwordPolicyOptions, BuildPasswordUser(dto.Email));
        return new TaktMailTicketCheckResultDto { Violations = violations.ToList() };
    }

/// <returns>明文密码</returns>
    public async Task<TaktMailTicketGenerateResultDto> GenerateMailTicketPasswordAsync(long? id = null, string? email = null)
    {
        TaktMailTicket? row = null;
        if (id.HasValue && id.Value > 0)
        {
            row = await _mailTicketRepository.GetByIdAsync(id.Value);
        }

        var plain = row == null
            ? TaktPasswordGeneratorHelper.Generate(_passwordPolicyOptions, BuildPasswordUser(email))
            : await GenerateMailPasswordAsync(row, new HashSet<string>(StringComparer.Ordinal));
        return new TaktMailTicketGenerateResultDto { Password = plain };
    }

/// <returns>（邮件是否发送成功，成功时的明文新密码；失败时链接已作废、密码保持不变，明文为空）</returns>
    private async Task<(bool Sent, string PlainPassword)> TryIssuePasswordAsync(
        TaktMailTicket row,
        HashSet<string> batchPlainPasswords,
        DateTime effectiveAt,
        TaktEmployeeHeader? employee,
        string? deptName,
        string? postName)
    {
        var email = row.EmailAddr?.Trim() ?? string.Empty;
        var plain = await GenerateMailPasswordAsync(row, batchPlainPasswords);
        var (temporaryId, retrieveUrl) = await IssueMailTicketTemporaryLinkAsync(row.Id, plain);
        var sent = await _accountMailService.SendMailboxPasswordResetAsync(
            email,
            retrieveUrl,
            effectiveAt,
            employee?.EmployeeName,
            deptName,
            postName,
            CurrentCompanyCode);
        if (!sent)
        {
            await BurnMailTicketTemporaryByIdAsync(temporaryId);
            return (false, string.Empty);
        }

        row.EmailPasswordHash = TaktEncryptHelper.HashPassword(plain);
        row.EmailEffectiveAt = effectiveAt;
        await _mailTicketRepository.UpdateAsync(row);
        await RecordMailTicketHistoryAsync(row.Id, row.EmailAddr ?? string.Empty, row.EmailPasswordHash);
        await InvalidateOtherMailTicketTemporariesAsync(row.Id, temporaryId);
        return (true, plain);
    }

/// <summary>
    /// 重置全部邮件密码并发信
    /// </summary>
    /// <param name="dto">重置请求</param>
    /// <returns>处理结果（总数、成功数、失败数、失败明细、重置清单文件）</returns>
    public async Task<TaktMailTicketResetResultDto> ResetAllMailTicketAsync(TaktMailTicketResetDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        await EnsureAdministratorAsync();
        var effectiveAt = dto.EffectiveAt;
        if (effectiveAt <= DateTime.Now)
        {
            ThrowBusinessException("新密码生效时间必须晚于当前时间");
        }

        var (rows, total) = await _mailTicketRepository.GetPagedAsync(1, MaxResetAllCount, x => x.Id > 0);
        if (total > MaxResetAllCount)
        {
            ThrowBusinessException($"邮件账号共 {total} 条，超过单次重置上限 {MaxResetAllCount} 条，请分批处理");
        }

        var result = new TaktMailTicketResetResultDto { TotalCount = rows.Count };
        if (rows.Count == 0)
        {
            return result;
        }

        var emails = rows.Select(x => x.EmailAddr).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        var employeeByEmail = await LoadEmployeesByEmailAsync(emails);
        var (deptNames, postNames) = await LoadDeptAndPostNamesAsync(employeeByEmail.Values.Select(x => x.Id).ToList());
        var batchPlainPasswords = new HashSet<string>(StringComparer.Ordinal);

        var items = new List<TaktMailTicketResetItemDto>(rows.Count);
        foreach (var row in rows)
        {
            var email = row.EmailAddr?.Trim() ?? string.Empty;
            employeeByEmail.TryGetValue(email, out var employee);
            var employeeId = employee?.Id ?? 0;
            deptNames.TryGetValue(employeeId, out var deptName);
            postNames.TryGetValue(employeeId, out var postName);
            var item = new TaktMailTicketResetItemDto
            {
                PlantCode = row.PlantCode ?? string.Empty,
                Email = email,
                EmployeeName = employee?.EmployeeName ?? string.Empty,
                DeptName = deptName ?? string.Empty,
                PostName = postName ?? string.Empty,
                EffectiveAt = effectiveAt,
            };
            try
            {
                var (sent, plainPassword) = await TryIssuePasswordAsync(row, batchPlainPasswords, effectiveAt, employee, deptName, postName);
                if (!sent)
                {
                    item.FailReason = "邮件发送失败，密码未更新";
                    result.FailCount++;
                    result.Errors.Add($"{email}：{item.FailReason}");
                }
                else
                {
                    // 清单作为凭证：收件人未取回时由管理员凭清单手工告知
                    item.Password = plainPassword;
                    result.SuccessCount++;
                }
            }
            catch (Exception ex)
            {
                item.FailReason = ex.Message;
                result.FailCount++;
                result.Errors.Add($"{email}：{ex.Message}");
            }

            item.ResultText = string.IsNullOrEmpty(item.FailReason) ? "成功" : "失败";
            item.ProcessedAt = DateTime.Now;
            items.Add(item);
        }

        // 完成后随结果返回重置清单（凭证记录：含明文新密码，供收件人未取回时手工告知；仅返回给当前授权管理员，不落库、不写日志）
        // 文件名：工厂_邮件密码清单_时间（时间戳由导出帮助类追加）；本次涉及多个工厂时以「-」连接
        var plantPrefix = string.Join("-", items.Select(x => x.PlantCode).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct());
        var fileBase = string.IsNullOrEmpty(plantPrefix) ? "邮件密码清单" : $"{plantPrefix}_邮件密码清单";
        var (fileName, content) = await TaktExcelHelper.ExportAsync(items, "MailTicketReset", fileBase);
        result.FileName = fileName;
        result.FileContent = content;
        return result;
    }

/// <returns>任务</returns>
    private async Task EnsureAdministratorAsync()
    {
        var userId = CurrentUserId ?? 0;
        if (userId <= 0)
        {
            throw new TaktBusinessException("未登录，无法重置邮件密码");
        }

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || (user.UserType != 1 && user.UserType != 2))
        {
            throw new TaktBusinessException("仅管理员可重置邮件密码");
        }
    }

/// <returns>邮箱地址 → 员工主档</returns>
    private async Task<Dictionary<string, TaktEmployeeHeader>> LoadEmployeesByEmailAsync(List<string> emails)
    {
        var map = new Dictionary<string, TaktEmployeeHeader>(StringComparer.OrdinalIgnoreCase);
        foreach (var chunk in emails.Chunk(200))
        {
            var part = chunk.ToList();
            var employees = await _employeeRepository.GetListAsync(e => part.Contains(e.Email!));
            foreach (var employee in employees)
            {
                var key = employee.Email?.Trim();
                if (!string.IsNullOrEmpty(key) && !map.ContainsKey(key))
                {
                    map[key] = employee;
                }
            }
        }

        return map;
    }

/// <returns>（员工Id → 部门名称，员工Id → 岗位名称）</returns>
    private async Task<(Dictionary<long, string> DeptNames, Dictionary<long, string> PostNames)> LoadDeptAndPostNamesAsync(List<long> employeeIds)
    {
        var deptNames = new Dictionary<long, string>();
        var postNames = new Dictionary<long, string>();
        foreach (var chunk in employeeIds.Chunk(200))
        {
            var ids = chunk.ToList();
            var employeeDepts = await _employeeDeptRepository.GetListAsync(x => ids.Contains(x.EmployeeHeaderId));
            var deptIds = employeeDepts.Select(x => x.DeptId).Distinct().ToList();
            var depts = deptIds.Count == 0
                ? new List<TaktDept>()
                : await _deptRepository.GetListAsync(d => deptIds.Contains(d.Id));
            var deptNameById = depts.ToDictionary(d => d.Id, d => d.DeptName1);
            foreach (var group in employeeDepts.GroupBy(x => x.EmployeeHeaderId))
            {
                deptNames[group.Key] = JoinNames(group.Select(x => deptNameById.GetValueOrDefault(x.DeptId)));
            }

            var employeePosts = await _employeePostRepository.GetListAsync(x => ids.Contains(x.EmployeeHeaderId));
            var postIds = employeePosts.Select(x => x.PostId).Distinct().ToList();
            var posts = postIds.Count == 0
                ? new List<TaktPost>()
                : await _postRepository.GetListAsync(p => postIds.Contains(p.Id));
            var postNameById = posts.ToDictionary(p => p.Id, p => p.PostName);
            foreach (var group in employeePosts.GroupBy(x => x.EmployeeHeaderId))
            {
                postNames[group.Key] = JoinNames(group.Select(x => postNameById.GetValueOrDefault(x.PostId)));
            }
        }

        return (deptNames, postNames);
    }

/// <returns>连接后的名称；无有效名称时为空串</returns>
    private static string JoinNames(IEnumerable<string?> names)
    {
        return string.Join("、", names.Where(n => !string.IsNullOrWhiteSpace(n)).Select(n => n!.Trim()).Distinct());
    }

/// <returns>明文新密码</returns>
    private async Task<string> GenerateMailPasswordAsync(TaktMailTicket row, HashSet<string> batchPlainPasswords)
    {
        var months = _passwordPolicyOptions.ReuseForbiddenMonths;
        var since = DateTime.Now.AddMonths(-Math.Max(months, 0));
        var hashes = new List<string>();
        if (!string.IsNullOrEmpty(row.EmailPasswordHash))
        {
            hashes.Add(row.EmailPasswordHash);
        }

        if (months > 0)
        {
            hashes.AddRange(await GetMailTicketHistoryPasswordHashesSinceAsync(row.Id, since));
        }

        for (var attempt = 0; attempt < 20; attempt++)
        {
            var candidate = TaktPasswordGeneratorHelper.Generate(_passwordPolicyOptions, BuildPasswordUser(row.EmailAddr));
            if (batchPlainPasswords.Contains(candidate))
            {
                continue;
            }

            if (hashes.Any(hash => TaktEncryptHelper.VerifyPassword(candidate, hash)))
            {
                continue;
            }

            batchPlainPasswords.Add(candidate);
            return candidate;
        }

        throw new InvalidOperationException("无法生成满足规则且不重复的新密码，请重试");
    }

/// <summary>
    /// 按策略校验明文密码，失败抛业务异常
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="email">邮箱地址（账号上下文：@ 前为用户名，完整地址为用户标识）</param>
    public void ValidateMailTicketPasswordPolicy(string? password, string? email)
    {
        if (!TaktPasswordPolicyHelper.TryValidate(password, _passwordPolicyOptions, out var i18nKey, BuildPasswordUser(email)))
        {
            ThrowBusinessExceptionLocalized(i18nKey);
        }
    }

/// <summary>
    /// 由邮箱构造密码策略账号上下文
    /// </summary>
    /// <param name="email">邮箱地址</param>
    /// <returns>账号上下文；邮箱为空返回 null</returns>
    private static TaktPasswordUserContext? BuildPasswordUser(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var trimmed = email.Trim();
        var at = trimmed.IndexOf('@');
        return new TaktPasswordUserContext(at > 0 ? trimmed[..at] : trimmed, trimmed);
    }

/// <returns>任务</returns>
    public async Task EnsureMailTicketPasswordNotReusedAsync(long mailTicketId, string currentPasswordHash, string plainPassword)
    {
        if (!string.IsNullOrEmpty(currentPasswordHash) && TaktEncryptHelper.VerifyPassword(plainPassword, currentPasswordHash))
        {
            ThrowBusinessException("新密码不能与当前密码相同");
        }
        var months = _passwordPolicyOptions.ReuseForbiddenMonths;
        if (months <= 0)
        {
            return;
        }
        var since = DateTime.Now.AddMonths(-months);
        var hashes = await GetMailTicketHistoryPasswordHashesSinceAsync(mailTicketId, since);
        if (hashes.Any(h => TaktEncryptHelper.VerifyPassword(plainPassword, h)))
        {
            ThrowBusinessException($"新密码不能与近{months}个月内使用过的密码相同");
        }
    }

/// <returns>任务</returns>
    public async Task RecordMailTicketHistoryAsync(long mailTicketId, string emailAddr, string emailPasswordHash)
    {
        if (mailTicketId <= 0) throw new ArgumentOutOfRangeException(nameof(mailTicketId));
        ArgumentException.ThrowIfNullOrWhiteSpace(emailAddr);
        ArgumentException.ThrowIfNullOrWhiteSpace(emailPasswordHash);
        await _mailTicketHistoryRepository.CreateAsync(new TaktMailTicketHistory
        {
            MailTicketId = mailTicketId,
            EmailAddr = emailAddr.Trim(),
            EmailPasswordHash = emailPasswordHash,
        });
    }

/// <returns>临时记录 Id 与取回 URL</returns>
    public async Task<(long TemporaryId, string RetrieveUrl)> IssueMailTicketTemporaryLinkAsync(long mailTicketId, string plainPassword)
    {
        if (mailTicketId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(mailTicketId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(plainPassword);
        var token = TaktTemporarySecretHelper.GenerateToken();
        var link = await _temporaryRepository.CreateAsync(new TaktMailTicketTemporary
        {
            MailTicketId = mailTicketId,
            TokenLookup = TaktTemporarySecretHelper.ComputeLookup(token),
            CipherPassword = TaktTemporarySecretHelper.Encrypt(plainPassword, token),
            RetrieveStatus = 0,
        });
        return (link.Id, BuildRetrieveUrl(token));
    }

/// <returns>任务</returns>
    public async Task BurnMailTicketTemporaryByIdAsync(long temporaryId)
    {
        var record = await _temporaryRepository.GetByIdAsync(temporaryId);
        if (record == null)
        {
            return;
        }

        record.UsedAt = DateTime.Now;
        record.CipherPassword = string.Empty;
        await _temporaryRepository.UpdateAsync(record);
    }

/// <returns>任务</returns>
    public async Task InvalidateOtherMailTicketTemporariesAsync(long mailTicketId, long keepId)
    {
        var olds = await _temporaryRepository.GetListAsync(x => x.MailTicketId == mailTicketId && x.UsedAt == null && x.Id != keepId);
        foreach (var old in olds)
        {
            await BurnMailTicketTemporaryByIdAsync(old.Id);
        }
    }

/// <returns>邮箱与明文密码</returns>
    public async Task<TaktMailTicketRetrieveResultDto> RetrieveMailTicketTemporaryAsync(TaktMailTicketRetrieveDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        const string invalidMessage = "The link is invalid or has expired.\n链接无效或已失效\nリンクが無効、または有効期限が切れています。";
        const string usedMessage =
            "Notice: This password link has already been used. Please keep your password safe.\n"
            + "温馨提示：该密码链接已使用完毕，请妥善保管您的密码。\n"
            + "ご注意：このパスワードリンクは既に使用済みです。パスワードを大切に保管してください。";
        var token = dto.Token?.Trim() ?? string.Empty;
        if (token.Length != 64)
        {
            ThrowBusinessException(invalidMessage);
        }

        var lookup = TaktTemporarySecretHelper.ComputeLookup(token);
        var record = await _temporaryRepository.FirstAsync(x => x.TokenLookup == lookup);
        if (record == null)
        {
            ThrowBusinessException(invalidMessage);
        }

        if (record!.RetrieveStatus == 2
            || record.UsedAt != null
            || string.IsNullOrEmpty(record.CipherPassword))
        {
            ThrowBusinessException(usedMessage);
        }

        var mailbox = await _mailTicketRepository.GetByIdAsync(record.MailTicketId);
        if (mailbox == null)
        {
            ThrowBusinessException(invalidMessage);
        }

        if (!string.Equals(mailbox!.EmailAddr?.Trim(), dto.Email?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            ThrowBusinessException("Incorrect email address. Please enter the address that received this message.\n邮箱地址不正确，请输入收到此邮件的邮箱地址\nメールアドレスが正しくありません。このメールを受信したアドレスを入力してください。");
        }

        string plain;
        try
        {
            plain = TaktTemporarySecretHelper.Decrypt(record.CipherPassword, token);
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            ThrowBusinessException(invalidMessage);
            throw;
        }

        return new TaktMailTicketRetrieveResultDto
        {
            Email = mailbox.EmailAddr ?? string.Empty,
            Password = plain,
        };
    }

    /// <summary>
    /// 确认已复制并作废链接（匿名）
    /// </summary>
    /// <param name="dto">确认请求</param>
    /// <returns>任务</returns>
    public async Task ConfirmMailTicketTemporaryCopiedAsync(TaktMailTicketCopyConfirmDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        const string invalidMessage = "The link is invalid or has expired.\n链接无效或已失效\nリンクが無効、または有効期限が切れています。";
        var token = dto.Token?.Trim() ?? string.Empty;
        if (token.Length != 64)
        {
            ThrowBusinessException(invalidMessage);
        }

        var lookup = TaktTemporarySecretHelper.ComputeLookup(token);
        var record = await _temporaryRepository.FirstAsync(x => x.TokenLookup == lookup);
        if (record == null)
        {
            ThrowBusinessException(invalidMessage);
        }

        if (record!.RetrieveStatus == 2 && record.CopiedAt != null)
        {
            return;
        }

        if (string.IsNullOrEmpty(record.CipherPassword))
        {
            ThrowBusinessException(invalidMessage);
        }

        record.UsedAt = DateTime.Now;
        record.CipherPassword = string.Empty;
        record.CopiedAt = DateTime.Now;
        record.RetrieveStatus = 2;
        await _temporaryRepository.UpdateAsync(record);
    }

/// <returns>获取密码链接</returns>
    private string BuildRetrieveUrl(string token)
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

        return $"{baseUrl}/help-desk/mail-ticket/retrieve?token={Uri.EscapeDataString(token)}"
            + $"&tenant={Uri.EscapeDataString(CurrentTenantCode)}&company={Uri.EscapeDataString(CurrentCompanyCode)}";
    }


    /// <summary>
    /// 取指定工单自 since 以来的历史密码哈希
    /// </summary>
    public async Task<List<string>> GetMailTicketHistoryPasswordHashesSinceAsync(long mailTicketId, DateTime since)
    {
        if (mailTicketId <= 0) return new List<string>();
        var histories = await _mailTicketHistoryRepository.GetListAsync(h => h.MailTicketId == mailTicketId && h.CreatedAt >= since);
        return histories.Select(h => h.EmailPasswordHash).Where(h => !string.IsNullOrEmpty(h)).ToList();
    }

}
