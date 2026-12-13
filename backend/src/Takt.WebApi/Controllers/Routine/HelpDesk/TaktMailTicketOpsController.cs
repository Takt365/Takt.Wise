// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Routine.HelpDesk
// 文件名称：TaktMailTicketOpsController.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件工单扩展 API（密码策略/重置/一次性取回；手工维护，generate-all 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Application.Services.Routine.HelpDesk;
using Takt.Infrastructure.Services;
using Takt.Shared.Constants;
using Takt.Shared.Options;

namespace Takt.WebApi.Controllers.Routine.HelpDesk;

/// <summary>
/// 邮件工单扩展能力控制器
/// </summary>
[ApiModule(2, "日常事务")]
[Route("api/[controller]", Name = "邮件工单扩展")]
public class TaktMailTicketOpsController : TaktControllerBase
{
    private readonly ITaktMailTicketOpsService _mailTicketOpsService;
    private readonly TaktTenantContextOptions _tenantContextOptions;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TaktMailTicketOpsController(
        ITaktMailTicketOpsService mailTicketOpsService,
        IOptions<TaktTenantContextOptions> tenantContextOptions)
    {
        _mailTicketOpsService = mailTicketOpsService;
        _tenantContextOptions = tenantContextOptions.Value;
    }

    /// <summary>邮件密码复杂度策略</summary>
    [TaktPermission("routine:help:desk:mail:ticket:query", "邮件密码策略")]
    [HttpGet("password-policy")]
    public IActionResult GetMailTicketPolicy()
    {
        try { return Success(_mailTicketOpsService.GetMailTicketPolicy(), "查询成功"); }
        catch (Exception ex) { return HandleException(ex); }
    }

    /// <summary>生成邮件密码（不落库）</summary>
    [TaktPermission("routine:help:desk:mail:ticket:query", "生成邮件密码")]
    [HttpGet("generate-password")]
    public async Task<IActionResult> GenerateMailTicketPasswordAsync([FromQuery] long? id = null, [FromQuery] string? email = null)
    {
        try { return Success(await _mailTicketOpsService.GenerateMailTicketPasswordAsync(id, email), "生成成功"); }
        catch (Exception ex) { return HandleException(ex); }
    }

    /// <summary>检查邮件密码强度</summary>
    [TaktPermission("routine:help:desk:mail:ticket:query", "检查邮件密码强度")]
    [HttpPost("check-password")]
    public IActionResult CheckMailTicketPassword([FromBody] TaktMailTicketCheckDto dto)
    {
        try { return Success(_mailTicketOpsService.CheckMailTicketPassword(dto), "检查成功"); }
        catch (Exception ex) { return HandleException(ex); }
    }

    /// <summary>重置全部邮件密码</summary>
    [TaktPermission("routine:help:desk:mail:ticket:reset", "重置全部邮件密码")]
    [HttpPost("reset-all")]
    public async Task<IActionResult> ResetAllMailTicketAsync([FromBody] TaktMailTicketResetDto dto)
    {
        try { return Success(await _mailTicketOpsService.ResetAllMailTicketAsync(dto), "重置完成"); }
        catch (Exception ex) { return HandleException(ex); }
    }

    /// <summary>一次性链接取回密码（匿名）</summary>
    [AllowAnonymous]
    [EnableRateLimiting(TaktRateLimitPolicyNames.Login)]
    [HttpPost("retrieve")]
    public async Task<IActionResult> RetrieveMailTicketTemporaryAsync([FromBody] TaktMailTicketRetrieveDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.TenantCode) || string.IsNullOrWhiteSpace(dto.CompanyCode))
                return BadRequest("链接无效或已失效");
            TaktUserContext.ApplyRequestTenantCompanyHeaders(HttpContext, dto.TenantCode, dto.CompanyCode, _tenantContextOptions);
            return Success(await _mailTicketOpsService.RetrieveMailTicketTemporaryAsync(dto), "获取成功");
        }
        catch (Exception ex) { return HandleException(ex); }
    }

    /// <summary>确认已复制并作废链接（匿名）</summary>
    [AllowAnonymous]
    [EnableRateLimiting(TaktRateLimitPolicyNames.Login)]
    [HttpPost("retrieve/copy-confirm")]
    public async Task<IActionResult> ConfirmMailTicketTemporaryCopiedAsync([FromBody] TaktMailTicketCopyConfirmDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.TenantCode) || string.IsNullOrWhiteSpace(dto.CompanyCode))
                return BadRequest("链接无效或已失效");
            TaktUserContext.ApplyRequestTenantCompanyHeaders(HttpContext, dto.TenantCode, dto.CompanyCode, _tenantContextOptions);
            await _mailTicketOpsService.ConfirmMailTicketTemporaryCopiedAsync(dto);
            return Success("确认成功");
        }
        catch (Exception ex) { return HandleException(ex); }
    }
}
