// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.HelpDesk
// 文件名称：ITaktMailTicketOpsService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件工单扩展能力接口（密码策略/重置/一次性链接/历史写入；手工维护，generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Routine.HelpDesk;

namespace Takt.Application.Services.Routine.HelpDesk;

/// <summary>
/// 邮件工单扩展能力（非标准 CRUD；独立于 TaktMailTicketService）
/// </summary>
public interface ITaktMailTicketOpsService
{
    /// <summary>获取邮件密码复杂度策略</summary>
    TaktMailTicketPolicyDto GetMailTicketPolicy();

    /// <summary>按规则生成明文密码（不落库）</summary>
    Task<TaktMailTicketGenerateResultDto> GenerateMailTicketPasswordAsync(long? id = null, string? email = null);

    /// <summary>检查明文密码强度</summary>
    TaktMailTicketCheckResultDto CheckMailTicketPassword(TaktMailTicketCheckDto dto);

    /// <summary>重置全部邮件密码并发信</summary>
    Task<TaktMailTicketResetResultDto> ResetAllMailTicketAsync(TaktMailTicketResetDto dto);

    /// <summary>凭一次性链接取回密码（匿名）</summary>
    Task<TaktMailTicketRetrieveResultDto> RetrieveMailTicketTemporaryAsync(TaktMailTicketRetrieveDto dto);

    /// <summary>确认已复制并作废链接（匿名）</summary>
    Task ConfirmMailTicketTemporaryCopiedAsync(TaktMailTicketCopyConfirmDto dto);

    /// <summary>写入密码历史（供主档 Create/Update 调用）</summary>
    Task RecordMailTicketHistoryAsync(long mailTicketId, string emailAddr, string emailPasswordHash);

    /// <summary>取禁止期内历史密码哈希</summary>
    Task<List<string>> GetMailTicketHistoryPasswordHashesSinceAsync(long mailTicketId, DateTime since);

    /// <summary>签发一次性取回链接</summary>
    Task<(long TemporaryId, string RetrieveUrl)> IssueMailTicketTemporaryLinkAsync(long mailTicketId, string plainPassword);

    /// <summary>作废一次性链接</summary>
    Task BurnMailTicketTemporaryByIdAsync(long temporaryId);

    /// <summary>作废同工单其它未使用链接</summary>
    Task InvalidateOtherMailTicketTemporariesAsync(long mailTicketId, long keepId);

    /// <summary>校验新密码未在禁止期重用</summary>
    Task EnsureMailTicketPasswordNotReusedAsync(long mailTicketId, string currentPasswordHash, string plainPassword);

    /// <summary>按策略校验明文密码，失败抛业务异常</summary>
    void ValidateMailTicketPasswordPolicy(string? password, string? email);
}
