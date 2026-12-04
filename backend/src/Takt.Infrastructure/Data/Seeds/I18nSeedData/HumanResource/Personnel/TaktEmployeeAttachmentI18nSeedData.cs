// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeAttachmentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeAttachment 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel;

/// <summary>
/// TaktEmployeeAttachment 实体国际化翻译种子（键前缀 entity.employeeattachment.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeAttachmentI18nSeedData : ITaktSeedDataCoordinator
{
    /// <summary>
    /// 执行顺序（实体翻译种子，位于部门翻译之后）
    /// </summary>
    public int Order => 52;

    /// <summary>
    /// 初始化实体字段翻译种子
    /// </summary>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(IServiceProvider serviceProvider, string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化 TaktEmployeeAttachment 实体国际化翻译种子...");

        if (string.IsNullOrEmpty(tenantCode))
        {
            TaktLogger.Warning("租户编码为空，跳过实体国际化翻译种子初始化");
            return (0, 0);
        }

        var repository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureLine>>();
        var cultureHeaderRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureHeader>>();
        var cultureHeaderIdByCode = (await cultureHeaderRepository.GetListAsync(c => c.TenantCode == tenantCode))
            .ToDictionary(c => c.CultureCode, c => c.Id);
        int insertCount = 0;
        int updateCount = 0;

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeeattachment 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeAttachmentTranslations())
        {
            if (!cultureHeaderIdByCode.TryGetValue(item.CultureCode, out var cultureHeaderId))
            {
                TaktLogger.Warning("未找到区域文化 {CultureCode}，跳过翻译 {I18nKey}", item.CultureCode, item.I18nKey);
                continue;
            }

            var (cultureLine, i, u) = await CreateOrUpdateCultureLineAsync(
                repository,
                tenantCode,
                cultureHeaderId,
                item);
            insertCount += i;
            updateCount += u;
        }

        TaktLogger.Information("TaktEmployeeAttachment 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeAttachment 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeeattachment._self / entity.employeeattachment.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeAttachmentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeeattachment._self
            new CultureLineSeedItem("entity.employeeattachment._self", "en-US", "Employee Attachment Information_us", "实体名称"),
            // entity.employeeattachment._self
            new CultureLineSeedItem("entity.employeeattachment._self", "ja-JP", "员工档案附件信息_jp", "实体名称"),
            // entity.employeeattachment._self
            new CultureLineSeedItem("entity.employeeattachment._self", "zh-CN", "员工档案附件信息", "实体名称"),
            // entity.employeeattachment._self
            new CultureLineSeedItem("entity.employeeattachment._self", "zh-HK", "员工档案附件信息_hk", "实体名称"),

            // entity.employeeattachment.employeeid
            new CultureLineSeedItem("entity.employeeattachment.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeeattachment.employeeid
            new CultureLineSeedItem("entity.employeeattachment.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeeattachment.employeeid
            new CultureLineSeedItem("entity.employeeattachment.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeeattachment.employeeid
            new CultureLineSeedItem("entity.employeeattachment.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeeattachment.employeecode
            new CultureLineSeedItem("entity.employeeattachment.employeecode", "en-US", "员工编码_us", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeeattachment.employeecode
            new CultureLineSeedItem("entity.employeeattachment.employeecode", "ja-JP", "员工编码_jp", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeeattachment.employeecode
            new CultureLineSeedItem("entity.employeeattachment.employeecode", "zh-CN", "员工编码", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeeattachment.employeecode
            new CultureLineSeedItem("entity.employeeattachment.employeecode", "zh-HK", "员工编码_hk", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),

            // entity.employeeattachment.employeename
            new CultureLineSeedItem("entity.employeeattachment.employeename", "en-US", "员工姓名_us", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeeattachment.employeename
            new CultureLineSeedItem("entity.employeeattachment.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeeattachment.employeename
            new CultureLineSeedItem("entity.employeeattachment.employeename", "zh-CN", "员工姓名", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeeattachment.employeename
            new CultureLineSeedItem("entity.employeeattachment.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),

            // entity.employeeattachment.filename
            new CultureLineSeedItem("entity.employeeattachment.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.employeeattachment.filename
            new CultureLineSeedItem("entity.employeeattachment.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.employeeattachment.filename
            new CultureLineSeedItem("entity.employeeattachment.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.employeeattachment.filename
            new CultureLineSeedItem("entity.employeeattachment.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.employeeattachment.accessurl
            new CultureLineSeedItem("entity.employeeattachment.accessurl", "en-US", "访问地址_us", "访问地址（关联 TaktFile.AccessUrl）"),
            // entity.employeeattachment.accessurl
            new CultureLineSeedItem("entity.employeeattachment.accessurl", "ja-JP", "访问地址_jp", "访问地址（关联 TaktFile.AccessUrl）"),
            // entity.employeeattachment.accessurl
            new CultureLineSeedItem("entity.employeeattachment.accessurl", "zh-CN", "访问地址", "访问地址（关联 TaktFile.AccessUrl）"),
            // entity.employeeattachment.accessurl
            new CultureLineSeedItem("entity.employeeattachment.accessurl", "zh-HK", "访问地址_hk", "访问地址（关联 TaktFile.AccessUrl）"),

            // entity.employeeattachment.employeeheader
            new CultureLineSeedItem("entity.employeeattachment.employeeheader", "en-US", "员工主档_us", "员工主档（多对一）"),
            // entity.employeeattachment.employeeheader
            new CultureLineSeedItem("entity.employeeattachment.employeeheader", "ja-JP", "员工主档_jp", "员工主档（多对一）"),
            // entity.employeeattachment.employeeheader
            new CultureLineSeedItem("entity.employeeattachment.employeeheader", "zh-CN", "员工主档", "员工主档（多对一）"),
            // entity.employeeattachment.employeeheader
            new CultureLineSeedItem("entity.employeeattachment.employeeheader", "zh-HK", "员工主档_hk", "员工主档（多对一）"),
        };
    }

    /// <summary>
    /// 填充 TaktCultureLine 全部业务字段（含租户基类字段）
    /// </summary>
    private static void ApplyCultureLineFields(
        TaktCultureLine cultureLine,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        cultureLine.TenantCode = tenantCode;
        cultureLine.CultureHeaderId = cultureHeaderId;
        cultureLine.CultureCode = item.CultureCode;
        cultureLine.I18nKey = item.I18nKey;
        cultureLine.CultureLineText = item.CultureLineText;
        cultureLine.ResourceGroup = "Personnel";
        cultureLine.ResourceType = "frontend";
        cultureLine.ContextNote = item.ContextNote;
        cultureLine.ExtField = null;
        cultureLine.Remark = null;
        cultureLine.IsDeleted = 0;
        cultureLine.DeletedBy = null;
        cultureLine.DeletedAt = null;
    }

    private static async Task<(TaktCultureLine CultureLine, int InsertCount, int UpdateCount)> CreateOrUpdateCultureLineAsync(
        ITaktTenantSeedRepository<TaktCultureLine> repository,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        var cultureLine = await repository.FirstAsync(t =>
            t.TenantCode == tenantCode &&
            t.I18nKey == item.I18nKey &&
            t.CultureCode == item.CultureCode);

        if (cultureLine == null)
        {
            cultureLine = new TaktCultureLine();
            ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
            cultureLine = await repository.CreateAsync(cultureLine);
            return (cultureLine, 1, 0);
        }

        ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
        await repository.UpdateAsync(cultureLine);
        return (cultureLine, 0, 1);
    }

    /// <summary>
    /// 翻译种子项（对应 TaktCultureLine 全部可写字段，CultureHeaderId 由 SeedAsync 解析）
    /// </summary>
    private sealed record CultureLineSeedItem(
        string I18nKey,
        string CultureCode,
        string CultureLineText,
        string? ContextNote);
}
