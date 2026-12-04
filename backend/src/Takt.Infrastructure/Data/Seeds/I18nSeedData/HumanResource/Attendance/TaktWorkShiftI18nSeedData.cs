// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance
// 文件名称：TaktWorkShiftI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktWorkShift 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance;

/// <summary>
/// TaktWorkShift 实体国际化翻译种子（键前缀 entity.workshift.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktWorkShiftI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktWorkShift 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 workshift 实体翻译...", tenantCode);

        foreach (var item in GetWorkShiftTranslations())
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

        TaktLogger.Information("TaktWorkShift 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktWorkShift 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.workshift._self / entity.workshift.{{field}}；ResourceGroup=Attendance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetWorkShiftTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.workshift._self
            new CultureLineSeedItem("entity.workshift._self", "en-US", "Work Shift Information_us", "实体名称"),
            // entity.workshift._self
            new CultureLineSeedItem("entity.workshift._self", "ja-JP", "班次定义信息_jp", "实体名称"),
            // entity.workshift._self
            new CultureLineSeedItem("entity.workshift._self", "zh-CN", "班次定义信息", "实体名称"),
            // entity.workshift._self
            new CultureLineSeedItem("entity.workshift._self", "zh-HK", "班次定义信息_hk", "实体名称"),

            // entity.workshift.shiftcode
            new CultureLineSeedItem("entity.workshift.shiftcode", "en-US", "班次编码_us", "班次编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 班次编码规则生成并展示，非手输；单据类型菜单：班次管理）"),
            // entity.workshift.shiftcode
            new CultureLineSeedItem("entity.workshift.shiftcode", "ja-JP", "班次编码_jp", "班次编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 班次编码规则生成并展示，非手输；单据类型菜单：班次管理）"),
            // entity.workshift.shiftcode
            new CultureLineSeedItem("entity.workshift.shiftcode", "zh-CN", "班次编码", "班次编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 班次编码规则生成并展示，非手输；单据类型菜单：班次管理）"),
            // entity.workshift.shiftcode
            new CultureLineSeedItem("entity.workshift.shiftcode", "zh-HK", "班次编码_hk", "班次编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 班次编码规则生成并展示，非手输；单据类型菜单：班次管理）"),

            // entity.workshift.shiftname
            new CultureLineSeedItem("entity.workshift.shiftname", "en-US", "班次名称_us", "班次名称"),
            // entity.workshift.shiftname
            new CultureLineSeedItem("entity.workshift.shiftname", "ja-JP", "班次名称_jp", "班次名称"),
            // entity.workshift.shiftname
            new CultureLineSeedItem("entity.workshift.shiftname", "zh-CN", "班次名称", "班次名称"),
            // entity.workshift.shiftname
            new CultureLineSeedItem("entity.workshift.shiftname", "zh-HK", "班次名称_hk", "班次名称"),

            // entity.workshift.starttime
            new CultureLineSeedItem("entity.workshift.starttime", "en-US", "开始时间_us", "当班开始时间（HH:mm）"),
            // entity.workshift.starttime
            new CultureLineSeedItem("entity.workshift.starttime", "ja-JP", "开始时间_jp", "当班开始时间（HH:mm）"),
            // entity.workshift.starttime
            new CultureLineSeedItem("entity.workshift.starttime", "zh-CN", "开始时间", "当班开始时间（HH:mm）"),
            // entity.workshift.starttime
            new CultureLineSeedItem("entity.workshift.starttime", "zh-HK", "开始时间_hk", "当班开始时间（HH:mm）"),

            // entity.workshift.endtime
            new CultureLineSeedItem("entity.workshift.endtime", "en-US", "结束时间_us", "当班结束时间（HH:mm）"),
            // entity.workshift.endtime
            new CultureLineSeedItem("entity.workshift.endtime", "ja-JP", "结束时间_jp", "当班结束时间（HH:mm）"),
            // entity.workshift.endtime
            new CultureLineSeedItem("entity.workshift.endtime", "zh-CN", "结束时间", "当班结束时间（HH:mm）"),
            // entity.workshift.endtime
            new CultureLineSeedItem("entity.workshift.endtime", "zh-HK", "结束时间_hk", "当班结束时间（HH:mm）"),

            // entity.workshift.crossmidnight
            new CultureLineSeedItem("entity.workshift.crossmidnight", "en-US", "是否跨日_us", "是否跨自然日（字典 sys_yes_no；0=否 1=是）"),
            // entity.workshift.crossmidnight
            new CultureLineSeedItem("entity.workshift.crossmidnight", "ja-JP", "是否跨日_jp", "是否跨自然日（字典 sys_yes_no；0=否 1=是）"),
            // entity.workshift.crossmidnight
            new CultureLineSeedItem("entity.workshift.crossmidnight", "zh-CN", "是否跨日", "是否跨自然日（字典 sys_yes_no；0=否 1=是）"),
            // entity.workshift.crossmidnight
            new CultureLineSeedItem("entity.workshift.crossmidnight", "zh-HK", "是否跨日_hk", "是否跨自然日（字典 sys_yes_no；0=否 1=是）"),

            // entity.workshift.sortorder
            new CultureLineSeedItem("entity.workshift.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.workshift.sortorder
            new CultureLineSeedItem("entity.workshift.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.workshift.sortorder
            new CultureLineSeedItem("entity.workshift.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.workshift.sortorder
            new CultureLineSeedItem("entity.workshift.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),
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
        cultureLine.ResourceGroup = "Attendance";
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
