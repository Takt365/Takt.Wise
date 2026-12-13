// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Identity
// 文件名称：TaktUserAccountMailService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：账号邮件：开通信用 InitialPassword，密码更新用 ForgotPassword；失败不回滚已写入的账号或密码
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Application.Services.Identity;

/// <summary>
/// 账号开通与密码更新邮件
/// </summary>
public class TaktUserAccountMailService : TaktServiceBase, ITaktUserAccountMailService
{
    private readonly ITaktTenantRepository<TaktCompany> _companyRepository;
    private readonly IConfiguration _configuration;
    private readonly TaktEmailOptions _emailOptions;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="configuration">应用配置</param>
    /// <param name="emailOptions">邮件配置</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktUserAccountMailService(
        ITaktTenantRepository<TaktCompany> companyRepository,
        IConfiguration configuration,
        IOptions<TaktEmailOptions> emailOptions,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _companyRepository = companyRepository;
        _configuration = configuration;
        _emailOptions = emailOptions.Value;
    }

    /// <summary>
    /// 账号写入成功后发送开通信。邮箱无效或发信失败时只记录日志，不抛出。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="passwordTemporaryUrl">一次性链接（邮件只含链接，不含密码）</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <returns>任务</returns>
    public async Task NotifyAccountCreatedAsync(
        string userName,
        string passwordTemporaryUrl,
        string? recipientEmail,
        string? displayName,
        string? companyCode)
    {
        var loginName = userName?.Trim() ?? string.Empty;
        await SendAsync(
            loginName,
            string.Empty,
            recipientEmail,
            displayName,
            companyCode,
            "账号开通信",
            companyName => $"{companyName}系统账号已创建",
            (subject, name) => BuildPasswordTemporaryVariables(
                subject,
                name,
                $"您的公司系统账号已创建。登录名：{loginName}",
                passwordTemporaryUrl),
            TaktEmailTemplateNames.Generic,
            false);
    }

    /// <summary>
    /// 密码更新成功后发送通知。邮箱无效或发信失败时只记录日志，不抛出。
    /// 管理员重置：邮件只含一次性链接；本人修改：仅发安全通知（不含链接）。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="passwordTemporaryUrl">一次性链接（本人修改时不使用）</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <param name="byAdministrator">true=管理员重置；false=用户本人修改</param>
    /// <returns>任务</returns>
    public async Task NotifyPasswordUpdatedAsync(
        string userName,
        string passwordTemporaryUrl,
        string? recipientEmail,
        string? displayName,
        string? companyCode,
        bool byAdministrator)
    {
        var loginName = userName?.Trim() ?? string.Empty;
        if (byAdministrator)
        {
            await SendAsync(
                loginName,
                string.Empty,
                recipientEmail,
                displayName,
                companyCode,
                "管理员重置密码通知",
                companyName => $"{companyName}系统密码已被管理员重置",
                (subject, name) => BuildPasswordTemporaryVariables(
                    subject,
                    name,
                    $"系统管理员已重置您的公司系统账号密码。登录名：{loginName}",
                    passwordTemporaryUrl),
                TaktEmailTemplateNames.Generic,
                false);
            return;
        }

        // 本人修改：邮件不含密码，仅作安全通知
        await SendAsync(
            loginName,
            string.Empty,
            recipientEmail,
            displayName,
            companyCode,
            "密码修改通知",
            companyName => $"{companyName}系统密码已修改",
            (subject, name) => BuildPasswordSelfChangedVariables(subject, name, loginName),
            TaktEmailTemplateNames.Generic,
            false);
    }

    /// <summary>
    /// 发送自动更新/找回密码邮件（只含一次性链接）。返回是否发送成功，调用方据此决定是否写入新密码。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="passwordTemporaryUrl">一次性链接</param>
    /// <param name="isExpired">true=密码到期自动更新；false=用户找回密码</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <returns>已成功发送为 true；邮箱无效或发信失败为 false</returns>
    public async Task<bool> SendPasswordAutoResetAsync(
        string userName,
        string passwordTemporaryUrl,
        bool isExpired,
        string? recipientEmail,
        string? displayName,
        string? companyCode)
    {
        var loginName = userName?.Trim() ?? string.Empty;
        return await SendAsync(
            loginName,
            string.Empty,
            recipientEmail,
            displayName,
            companyCode,
            isExpired ? "密码到期自动更新通知" : "找回密码通知",
            companyName => isExpired ? $"{companyName}系统密码已到期并自动更新" : $"{companyName}系统密码已重置",
            (subject, name) => BuildPasswordTemporaryVariables(
                subject,
                name,
                isExpired
                    ? $"您的公司系统账号密码已到期，系统已自动为您更新密码。登录名：{loginName}"
                    : $"根据您的找回密码申请，系统已为您重置密码。登录名：{loginName}",
                passwordTemporaryUrl),
            TaktEmailTemplateNames.Generic,
            false);
    }

    /// <summary>
    /// 发送密码到期提前提醒（不含密码）。邮箱无效或发信失败时只记录日志，不抛出。
    /// </summary>
    /// <param name="userName">登录名</param>
    /// <param name="daysRemaining">距到期天数（提前提醒为 7）</param>
    /// <param name="expireDate">密码到期日</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">员工所属公司代码</param>
    /// <returns>任务</returns>
    public async Task NotifyPasswordExpiringAsync(
        string userName,
        int daysRemaining,
        DateTime expireDate,
        string? recipientEmail,
        string? displayName,
        string? companyCode)
    {
        var loginName = userName?.Trim() ?? string.Empty;
        await SendAsync(
            loginName,
            string.Empty,
            recipientEmail,
            displayName,
            companyCode,
            "密码到期预警",
            companyName => $"{companyName}系统密码将于{daysRemaining}天后到期",
            (subject, name) => BuildPasswordExpiringVariables(subject, name, loginName, daysRemaining, expireDate),
            TaktEmailTemplateNames.Generic,
            false);
    }

    /// <summary>
    /// 发送服务台邮件账号「邮件密码更新通知」：称呼为「部门 姓名 岗位」，正文为英、中、日说明，全文仅一处一次性获取链接，不含密码。
    /// 返回是否发送成功，调用方据此决定是否写入新密码。
    /// </summary>
    /// <param name="mailAddress">邮箱地址（同时作为收件人）</param>
    /// <param name="retrieveUrl">一次性获取密码链接</param>
    /// <param name="effectiveAt">新密码生效时间（邮件内提示「新密码生效时间：xxxx（CST）起分批更新」）</param>
    /// <param name="displayName">员工姓名（取自员工档案；为空则用邮箱地址）</param>
    /// <param name="deptName">部门名称（多个用顿号分隔；可为空）</param>
    /// <param name="postName">岗位名称（多个用顿号分隔；可为空）</param>
    /// <param name="companyCode">公司代码（用于邮件标题中的公司名称）</param>
    /// <returns>已成功发送为 true；邮箱无效或发信失败为 false</returns>
    public async Task<bool> SendMailboxPasswordResetAsync(
        string mailAddress,
        string retrieveUrl,
        DateTime effectiveAt,
        string? displayName,
        string? deptName,
        string? postName,
        string? companyCode)
    {
        var mailbox = mailAddress?.Trim() ?? string.Empty;
        // 称呼：部门 姓名 岗位（如「电脑课 张三 主任」）；缺项自动省略
        var greetingParts = new[] { deptName, string.IsNullOrWhiteSpace(displayName) ? mailbox : displayName, postName }
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!.Trim());
        var who = string.Join(" ", greetingParts);
        // 收件人语言不可知：英/中/日各一块完整结构；链接仅一处，在正文末尾（模板 Logo 之前）
        var content = BuildMailboxPasswordResetContent(who, mailbox, retrieveUrl, effectiveAt);
        return await SendAsync(
            mailbox,
            string.Empty,
            mailbox,
            displayName,
            companyCode,
            "邮件密码更新通知",
            _ => string.Join("/", MailboxResetSubjects),
            (_, _) => new Dictionary<string, string?>
            {
                // 仅用于 HTML head 的 title；正文不再重复显示主题
                ["Title"] = WebUtility.HtmlEncode(string.Join("/", MailboxResetSubjects)),
                ["Content"] = content,
                ["LabelDate"] = "Date：",
                ["Date"] = DateTime.Now.ToString("yyyy-MM-dd"),
                ["Footer"] = "This email was sent automatically. Please do not reply.<br>"
                    + "此邮件由系统自动发送，请勿直接回复。<br>"
                    + "このメールはシステムから自動送信されています。返信しないでください。",
                ["Copyright"] = "Copyright (c) 2026 Takt",
            },
            TaktEmailTemplateNames.MailboxPasswordReset,
            false,
            true);
    }

    /// <summary>星期名称（索引与 DayOfWeek 一致，周日=0）：英文</summary>
    private static readonly string[] EnglishWeekdays = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };

    /// <summary>星期名称（索引与 DayOfWeek 一致，周日=0）：中文</summary>
    private static readonly string[] ChineseWeekdays = { "周日", "周一", "周二", "周三", "周四", "周五", "周六" };

    /// <summary>星期名称（索引与 DayOfWeek 一致，日曜=0）：日文</summary>
    private static readonly string[] JapaneseWeekdays = { "日", "月", "火", "水", "木", "金", "土" };

    /// <summary>邮件密码更新通知主题（英、中、日；发信时 TaktMailHelper 统一加前缀 [ TaktWise ]，邮件内标题不含前缀）</summary>
    private static readonly string[] MailboxResetSubjects =
    {
        "DTA IT: Email Password Update",
        "DTA电脑课：邮件密码更新的通知",
        "DTA IT部：メールパスワード更新のお知らせ",
    };

    /// <summary>
    /// 拼装邮件密码更新通知正文（HTML）：英/中/日各一块完整结构（问候→说明→生效与重点提示→安全说明→联系人），全文仅一处链接置于三语之后、Logo 之前
    /// </summary>
    /// <param name="who">收件人称呼（部门 姓名 岗位）</param>
    /// <param name="mailbox">邮件账号</param>
    /// <param name="retrieveUrl">一次性获取链接</param>
    /// <param name="effectiveAt">新密码生效时间（三语各写一句「新密码生效时间：xxxx（CST）起分批更新」）</param>
    /// <returns>三语完整区块 + 文末唯一链接的 HTML（文本均已编码）</returns>
    private static string BuildMailboxPasswordResetContent(string who, string mailbox, string retrieveUrl, DateTime effectiveAt)
    {
        // 生效时间按公司所在时区（CST）书写：日期 + 星期 + 时间 + 时区，三语星期各自本地化
        var dayIndex = (int)effectiveAt.DayOfWeek;
        var date = effectiveAt.ToString("yyyy年M月d日", CultureInfo.InvariantCulture);
        var time = effectiveAt.ToString("HH:mm", CultureInfo.InvariantCulture);
        var effectiveEn = $"{effectiveAt.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)} ({EnglishWeekdays[dayIndex]}) {time} (CST)";
        var effectiveZh = $"{date}（{ChineseWeekdays[dayIndex]}）{time}（CST）";
        var effectiveJa = $"{date}（{JapaneseWeekdays[dayIndex]}）{time}（CST）";
        var english = BuildLanguageBlock(
            $"{who}\nHello,",
            $"The password of your mailbox {mailbox} has been updated.\n"
            + "Please click the one-time link at the end of this email to get your new password:",
            $"New password effective time: updated in batches from {effectiveEn}.",
            "When sending or receiving email, if a password prompt appears, enter this new password. You may need to enter it multiple times.",
            "This link can be used only once and expires as soon as the password is retrieved (it stays valid if not opened).\n"
            + "Do not forward it or share it with anyone. If you did not request this change, please contact the administrator.",
            "If you have any questions, please contact us.\nEmail: DTA IT Dept. - PWMS Contact [ itsup@teac.com.cn ]\nExtension: 696");
        var chinese = BuildLanguageBlock(
            $"{who}\n您好",
            $"您的邮件账号 {mailbox} 密码已更新。\n"
            + "请点击本邮件末尾的一次性链接获取新密码：",
            $"新密码生效时间：{effectiveZh}起分批更新。",
            "当收发邮件时弹出要求输入密码时请输入此密码，可能需输入多次。",
            "该链接只能使用一次，点击获取后即失效（未点击则不会失效）。\n"
            + "请勿转发或告知他人，如非本人操作请联系管理员。",
            "如有疑问，请联系。\n邮件地址：DTA IT部 - PWMS负责人 [ itsup@teac.com.cn ]\n内线：696");
        var japanese = BuildLanguageBlock(
            $"{who} 様\nこんにちは",
            $"メールアカウント {mailbox} のパスワードを更新しました。\n"
            + "本メール末尾の一回限りのリンクから新しいパスワードを取得してください：",
            $"新パスワード有効開始時間：{effectiveJa}より順次更新します。",
            "送受信時にパスワード入力を求められた場合は、この新しいパスワードを入力してください。複数回入力を求められることがあります。",
            "このリンクは一度のみ有効で、パスワードを取得した時点で失効します（開いていない場合は有効のままです）。\n"
            + "転送や他人への共有はしないでください。お心当たりがない場合は管理者にご連絡ください。",
            "ご不明な点等ございましたらご連絡ください。\nメールアドレス：DTA IT部 - PWMS 担当 [ itsup@teac.com.cn ]\n内線：696");
        // 模板顺序为 Content → Logo；链接放在 Content 末尾即 Logo 之前，且全文仅一处
        return english + chinese + japanese + BuildRetrieveLinkBlock(retrieveUrl);
    }

    /// <summary>
    /// 拼装单个语言完整区块 HTML（问候→说明→生效时间→重点提示→安全说明→联系人；不含链接）
    /// </summary>
    /// <param name="greeting">问候语（\n 分行）</param>
    /// <param name="intro">说明段（\n 分行）</param>
    /// <param name="effectiveLine">新密码生效时间行</param>
    /// <param name="emphasisLine">重点提示（强调色）</param>
    /// <param name="restNotice">其余安全说明（\n 分行）</param>
    /// <param name="contact">联系说明</param>
    /// <returns>区块 HTML</returns>
    private static string BuildLanguageBlock(
        string greeting,
        string intro,
        string effectiveLine,
        string emphasisLine,
        string restNotice,
        string contact)
    {
        static string Enc(string text) => WebUtility.HtmlEncode(text).Replace("\n", "<br>");
        return "<div style=\"margin-top:20px;padding:16px;border:1px solid #f0f0f0;border-radius:6px;\">"
            + $"<p style=\"margin:0 0 12px;\">{Enc(greeting)}</p>"
            + $"<p style=\"margin:0 0 12px;\">{Enc(intro)}</p>"
            + $"<p style=\"margin:0 0 12px;\">{Enc(effectiveLine)}</p>"
            + $"<p style=\"margin:0 0 12px;color:#cf1322;font-weight:600;\">{Enc(emphasisLine)}</p>"
            + $"<p style=\"margin:0 0 12px;\">{Enc(restNotice)}</p>"
            + $"<p style=\"margin:0;\">{Enc(contact)}</p>"
            + "</div>";
    }

    /// <summary>
    /// 拼装全文唯一的一次性获取链接区块（置于三语正文之后、模板 Logo 之前）
    /// </summary>
    /// <param name="url">一次性链接</param>
    /// <returns>链接区块 HTML</returns>
    private static string BuildRetrieveLinkBlock(string url)
    {
        var href = WebUtility.HtmlEncode(url);
        return "<div style=\"margin-top:20px;padding:16px;border:1px solid #1677ff;border-radius:6px;background:#f0f5ff;\">"
            + $"<p style=\"margin:0;word-break:break-all;\"><a href=\"{href}\" style=\"color:#1677ff;\">{href}</a></p>"
            + "</div>";
    }

    /// <summary>
    /// 校验收件信息、套用模板并发送。失败只记日志。
    /// </summary>
    /// <param name="loginName">登录名</param>
    /// <param name="plainPassword">明文密码</param>
    /// <param name="recipientEmail">员工邮箱</param>
    /// <param name="displayName">员工姓名</param>
    /// <param name="companyCode">公司代码</param>
    /// <param name="mailName">日志中的邮件名称</param>
    /// <param name="buildSubject">按公司名称生成主题</param>
    /// <param name="buildVariables">按主题和姓名生成模板变量</param>
    /// <param name="templateName">模板名</param>
    /// <param name="requirePassword">是否要求明文密码非空（到期提醒不含密码，传 false）</param>
    /// <param name="isHtml">是否 HTML 邮件（.html 模板 + 内嵌 PNG Logo）；默认纯文本</param>
    /// <returns>已成功发送为 true；校验不通过或发信失败为 false</returns>
    private async Task<bool> SendAsync(
        string loginName,
        string plainPassword,
        string? recipientEmail,
        string? displayName,
        string? companyCode,
        string mailName,
        Func<string, string> buildSubject,
        Func<string, string, Dictionary<string, string?>> buildVariables,
        string templateName,
        bool requirePassword = true,
        bool isHtml = false)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(loginName) || (requirePassword && string.IsNullOrWhiteSpace(plainPassword)))
            {
                LogWarning($"{mailName}跳过：登录名或密码为空 UserName={loginName}");
                return false;
            }

            var email = recipientEmail?.Trim() ?? string.Empty;
            if (!TaktRegexHelper.IsValidEmail(email))
            {
                LogWarning($"{mailName}跳过：员工邮箱无效 UserName={loginName}");
                return false;
            }

            var companyName = await ResolveCompanyNameAsync(companyCode);
            var subject = buildSubject(companyName);
            var name = string.IsNullOrWhiteSpace(displayName) ? loginName : displayName.Trim();
            // 账号开通、密码更新、到期预警均走「密码更新」发信配置
            // PNG Logo 与主题前缀由 TaktMailHelper 统一处理
            var variables = buildVariables(subject, name);
            var body = isHtml
                ? await TaktEmailTemplateHelper.GetFilledHtmlBodyAsync(templateName, variables, _emailOptions.TemplatesPath)
                : await TaktEmailTemplateHelper.GetFilledBodyAsync(templateName, variables, _emailOptions.TemplatesPath);
            await TaktMailHelper.SendEmailAsync(_configuration, email, subject, body, isHtml, TaktEmailProfiles.PasswordUpdate);

            LogInformation("{MailName}已发送: UserName={UserName}", mailName, loginName);
            return true;
        }
        catch (Exception ex)
        {
            LogWarning($"{mailName}发送失败: UserName={loginName}, Error={ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 按员工所属公司取公司名称
    /// </summary>
    /// <param name="companyCode">公司代码</param>
    /// <returns>公司名称；查不到时用公司代码，仍为空则为「系统」</returns>
    private async Task<string> ResolveCompanyNameAsync(string? companyCode)
    {
        var code = companyCode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(CurrentTenantCode))
        {
            return string.IsNullOrWhiteSpace(code) ? "系统" : code;
        }

        var company = await _companyRepository.FirstAsync(x =>
            x.TenantCode == CurrentTenantCode && x.CompanyCode == code);
        var name1 = company?.CompanyName1?.Trim();
        if (!string.IsNullOrWhiteSpace(name1))
        {
            return name1;
        }

        var shortName = company?.CompanyShortName?.Trim();
        if (!string.IsNullOrWhiteSpace(shortName))
        {
            return shortName;
        }

        return code;
    }

    /// <summary>
    /// 填充 Generic 模板占位符（密码相关邮件：只含一次性链接，不含密码）
    /// </summary>
    /// <param name="title">邮件标题</param>
    /// <param name="displayName">收件人姓名</param>
    /// <param name="intro">开头说明（账号创建/重置/到期更新等原因）</param>
    /// <param name="passwordTemporaryUrl">一次性链接</param>
    /// <returns>模板变量</returns>
    private static Dictionary<string, string?> BuildPasswordTemporaryVariables(
        string title,
        string displayName,
        string intro,
        string passwordTemporaryUrl)
    {
        return new Dictionary<string, string?>
        {
            ["Title"] = title,
            ["Greeting"] = $"{displayName}，您好",
            ["Content"] = $"{intro}\r\n"
                + $"为保障安全，邮件中不直接包含密码，请点击下方一次性链接，设置自己的新密码，或获取系统生成的密码：\r\n"
                + $"{passwordTemporaryUrl}\r\n"
                + "该链接只能使用一次，点击使用后即失效（未点击则不会失效）；请勿转发或告知他人。如非本人操作，请立即联系系统管理员。",
            ["LabelDate"] = "Date：",
            ["Date"] = DateTime.Now.ToString("yyyy-MM-dd"),
            ["Footer"] = "此邮件由系统自动发送，请勿直接回复。",
            ["Copyright"] = "Copyright (c) 2026 Takt",
        };
    }

    /// <summary>
    /// 填充 Generic 模板占位符（本人修改密码的安全通知，不含密码）
    /// </summary>
    /// <param name="title">邮件标题</param>
    /// <param name="displayName">收件人姓名</param>
    /// <param name="userName">登录名</param>
    /// <returns>模板变量</returns>
    private static Dictionary<string, string?> BuildPasswordSelfChangedVariables(
        string title,
        string displayName,
        string userName)
    {
        return new Dictionary<string, string?>
        {
            ["Title"] = title,
            ["Greeting"] = $"{displayName}，您好",
            ["Content"] = $"您的公司系统账号（登录名：{userName}）密码已于 {DateTime.Now:yyyy-MM-dd HH:mm} 修改成功。\r\n如非本人操作，请立即联系系统管理员。",
            ["LabelDate"] = "Date：",
            ["Date"] = DateTime.Now.ToString("yyyy-MM-dd"),
            ["Footer"] = "此邮件由系统自动发送，请勿直接回复。",
            ["Copyright"] = "Copyright (c) 2026 Takt",
        };
    }

    /// <summary>
    /// 填充 Generic 模板占位符（密码到期提醒，不含密码）
    /// </summary>
    /// <param name="title">邮件标题</param>
    /// <param name="displayName">收件人姓名</param>
    /// <param name="userName">登录名</param>
    /// <param name="daysRemaining">距到期天数</param>
    /// <param name="expireDate">到期日</param>
    /// <returns>模板变量</returns>
    private static Dictionary<string, string?> BuildPasswordExpiringVariables(
        string title,
        string displayName,
        string userName,
        int daysRemaining,
        DateTime expireDate)
    {
        var expireText = expireDate.ToString("yyyy-MM-dd");
        var intro = $"您的公司系统账号（登录名：{userName}）密码将于 {expireText} 到期，距今还有 {daysRemaining} 天。";
        return new Dictionary<string, string?>
        {
            ["Title"] = title,
            ["Greeting"] = $"{displayName}，您好",
            ["Content"] = $"{intro}\r\n到期当天系统会自动为您更新密码，并将新密码发送到您的员工邮箱；您也可以提前登录系统自行修改密码。\r\n如非本人账号或有疑问，请联系系统管理员。",
            ["LabelDate"] = "Date：",
            ["Date"] = DateTime.Now.ToString("yyyy-MM-dd"),
            ["Footer"] = "此邮件由系统自动发送，请勿直接回复。",
            ["Copyright"] = "Copyright (c) 2026 Takt",
        };
    }

}
