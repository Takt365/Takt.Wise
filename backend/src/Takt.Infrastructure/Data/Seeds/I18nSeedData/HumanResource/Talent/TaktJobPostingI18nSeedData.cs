// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Talent
// 文件名称：TaktJobPostingI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktJobPosting 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Talent;

/// <summary>
/// TaktJobPosting 实体国际化翻译种子（键前缀 entity.jobposting.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktJobPostingI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktJobPosting 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 jobposting 实体翻译...", tenantCode);

        foreach (var item in GetJobPostingTranslations())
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

        TaktLogger.Information("TaktJobPosting 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktJobPosting 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.jobposting._self / entity.jobposting.{{field}}；ResourceGroup=Talent；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetJobPostingTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.jobposting._self
            new CultureLineSeedItem("entity.jobposting._self", "en-US", "Job Posting Information_us", "实体名称"),
            // entity.jobposting._self
            new CultureLineSeedItem("entity.jobposting._self", "ja-JP", "职位发布信息_jp", "实体名称"),
            // entity.jobposting._self
            new CultureLineSeedItem("entity.jobposting._self", "zh-CN", "职位发布信息", "实体名称"),
            // entity.jobposting._self
            new CultureLineSeedItem("entity.jobposting._self", "zh-HK", "职位发布信息_hk", "实体名称"),

            // entity.jobposting.staffingrequisitionid
            new CultureLineSeedItem("entity.jobposting.staffingrequisitionid", "en-US", "用人需求ID_us", "用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）"),
            // entity.jobposting.staffingrequisitionid
            new CultureLineSeedItem("entity.jobposting.staffingrequisitionid", "ja-JP", "用人需求ID_jp", "用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）"),
            // entity.jobposting.staffingrequisitionid
            new CultureLineSeedItem("entity.jobposting.staffingrequisitionid", "zh-CN", "用人需求ID", "用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）"),
            // entity.jobposting.staffingrequisitionid
            new CultureLineSeedItem("entity.jobposting.staffingrequisitionid", "zh-HK", "用人需求ID_hk", "用人需求（选项 TaktStaffingRequisitions/options；DictValue=Id）"),

            // entity.jobposting.postingcode
            new CultureLineSeedItem("entity.jobposting.postingcode", "en-US", "发布编码_us", "发布编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 发布编码规则生成并展示，非手输；单据类型菜单：职位发布）"),
            // entity.jobposting.postingcode
            new CultureLineSeedItem("entity.jobposting.postingcode", "ja-JP", "发布编码_jp", "发布编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 发布编码规则生成并展示，非手输；单据类型菜单：职位发布）"),
            // entity.jobposting.postingcode
            new CultureLineSeedItem("entity.jobposting.postingcode", "zh-CN", "发布编码", "发布编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 发布编码规则生成并展示，非手输；单据类型菜单：职位发布）"),
            // entity.jobposting.postingcode
            new CultureLineSeedItem("entity.jobposting.postingcode", "zh-HK", "发布编码_hk", "发布编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 发布编码规则生成并展示，非手输；单据类型菜单：职位发布）"),

            // entity.jobposting.title
            new CultureLineSeedItem("entity.jobposting.title", "en-US", "职位标题_us", "职位标题"),
            // entity.jobposting.title
            new CultureLineSeedItem("entity.jobposting.title", "ja-JP", "职位标题_jp", "职位标题"),
            // entity.jobposting.title
            new CultureLineSeedItem("entity.jobposting.title", "zh-CN", "职位标题", "职位标题"),
            // entity.jobposting.title
            new CultureLineSeedItem("entity.jobposting.title", "zh-HK", "职位标题_hk", "职位标题"),

            // entity.jobposting.publishdate
            new CultureLineSeedItem("entity.jobposting.publishdate", "en-US", "职位发布日期_us", "职位发布日期"),
            // entity.jobposting.publishdate
            new CultureLineSeedItem("entity.jobposting.publishdate", "ja-JP", "职位发布日期_jp", "职位发布日期"),
            // entity.jobposting.publishdate
            new CultureLineSeedItem("entity.jobposting.publishdate", "zh-CN", "职位发布日期", "职位发布日期"),
            // entity.jobposting.publishdate
            new CultureLineSeedItem("entity.jobposting.publishdate", "zh-HK", "职位发布日期_hk", "职位发布日期"),

            // entity.jobposting.opendate
            new CultureLineSeedItem("entity.jobposting.opendate", "en-US", "招聘开放日期_us", "招聘开放日期"),
            // entity.jobposting.opendate
            new CultureLineSeedItem("entity.jobposting.opendate", "ja-JP", "招聘开放日期_jp", "招聘开放日期"),
            // entity.jobposting.opendate
            new CultureLineSeedItem("entity.jobposting.opendate", "zh-CN", "招聘开放日期", "招聘开放日期"),
            // entity.jobposting.opendate
            new CultureLineSeedItem("entity.jobposting.opendate", "zh-HK", "招聘开放日期_hk", "招聘开放日期"),

            // entity.jobposting.closedate
            new CultureLineSeedItem("entity.jobposting.closedate", "en-US", "招聘关闭日期_us", "招聘关闭日期"),
            // entity.jobposting.closedate
            new CultureLineSeedItem("entity.jobposting.closedate", "ja-JP", "招聘关闭日期_jp", "招聘关闭日期"),
            // entity.jobposting.closedate
            new CultureLineSeedItem("entity.jobposting.closedate", "zh-CN", "招聘关闭日期", "招聘关闭日期"),
            // entity.jobposting.closedate
            new CultureLineSeedItem("entity.jobposting.closedate", "zh-HK", "招聘关闭日期_hk", "招聘关闭日期"),

            // entity.jobposting.publishchannel
            new CultureLineSeedItem("entity.jobposting.publishchannel", "en-US", "发布渠道_us", "发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）"),
            // entity.jobposting.publishchannel
            new CultureLineSeedItem("entity.jobposting.publishchannel", "ja-JP", "发布渠道_jp", "发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）"),
            // entity.jobposting.publishchannel
            new CultureLineSeedItem("entity.jobposting.publishchannel", "zh-CN", "发布渠道", "发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）"),
            // entity.jobposting.publishchannel
            new CultureLineSeedItem("entity.jobposting.publishchannel", "zh-HK", "发布渠道_hk", "发布渠道（字典 humanresource_talent_publish_channel；0=官网 1=招聘网站 2=内推 3=校园 9=其他）"),

            // entity.jobposting.reason
            new CultureLineSeedItem("entity.jobposting.reason", "en-US", "发布说明_us", "发布说明"),
            // entity.jobposting.reason
            new CultureLineSeedItem("entity.jobposting.reason", "ja-JP", "发布说明_jp", "发布说明"),
            // entity.jobposting.reason
            new CultureLineSeedItem("entity.jobposting.reason", "zh-CN", "发布说明", "发布说明"),
            // entity.jobposting.reason
            new CultureLineSeedItem("entity.jobposting.reason", "zh-HK", "发布说明_hk", "发布说明"),

            // entity.jobposting.postingstatus
            new CultureLineSeedItem("entity.jobposting.postingstatus", "en-US", "发布状态_us", "发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）"),
            // entity.jobposting.postingstatus
            new CultureLineSeedItem("entity.jobposting.postingstatus", "ja-JP", "发布状态_jp", "发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）"),
            // entity.jobposting.postingstatus
            new CultureLineSeedItem("entity.jobposting.postingstatus", "zh-CN", "发布状态", "发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）"),
            // entity.jobposting.postingstatus
            new CultureLineSeedItem("entity.jobposting.postingstatus", "zh-HK", "发布状态_hk", "发布状态（字典 humanresource_talent_job_posting_status；0=草稿 1=招聘中 2=已暂停 3=已关闭）"),

            // entity.jobposting.staffingrequisition
            new CultureLineSeedItem("entity.jobposting.staffingrequisition", "en-US", "用人需求_us", "用人需求"),
            // entity.jobposting.staffingrequisition
            new CultureLineSeedItem("entity.jobposting.staffingrequisition", "ja-JP", "用人需求_jp", "用人需求"),
            // entity.jobposting.staffingrequisition
            new CultureLineSeedItem("entity.jobposting.staffingrequisition", "zh-CN", "用人需求", "用人需求"),
            // entity.jobposting.staffingrequisition
            new CultureLineSeedItem("entity.jobposting.staffingrequisition", "zh-HK", "用人需求_hk", "用人需求"),

            // entity.jobposting.talenthirings
            new CultureLineSeedItem("entity.jobposting.talenthirings", "en-US", "正式录用_us", "正式录用"),
            // entity.jobposting.talenthirings
            new CultureLineSeedItem("entity.jobposting.talenthirings", "ja-JP", "正式录用_jp", "正式录用"),
            // entity.jobposting.talenthirings
            new CultureLineSeedItem("entity.jobposting.talenthirings", "zh-CN", "正式录用", "正式录用"),
            // entity.jobposting.talenthirings
            new CultureLineSeedItem("entity.jobposting.talenthirings", "zh-HK", "正式录用_hk", "正式录用"),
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
        cultureLine.ResourceGroup = "Talent";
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
