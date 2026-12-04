// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopExecArgumentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopExecArgument 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop;

/// <summary>
/// TaktSopExecArgument 实体国际化翻译种子（键前缀 entity.sopexecargument.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopExecArgumentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopExecArgument 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopexecargument 实体翻译...", tenantCode);

        foreach (var item in GetSopExecArgumentTranslations())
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

        TaktLogger.Information("TaktSopExecArgument 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopExecArgument 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopexecargument._self / entity.sopexecargument.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopExecArgumentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopexecargument._self
            new CultureLineSeedItem("entity.sopexecargument._self", "en-US", "Sop Exec Argument Information_us", "实体名称"),
            // entity.sopexecargument._self
            new CultureLineSeedItem("entity.sopexecargument._self", "ja-JP", "SOP 执行作业参数信息_jp", "实体名称"),
            // entity.sopexecargument._self
            new CultureLineSeedItem("entity.sopexecargument._self", "zh-CN", "SOP 执行作业参数信息", "实体名称"),
            // entity.sopexecargument._self
            new CultureLineSeedItem("entity.sopexecargument._self", "zh-HK", "SOP 执行作业参数信息_hk", "实体名称"),

            // entity.sopexecargument.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecargument.sopexecheaderid", "en-US", "执行追溯ID_us", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),
            // entity.sopexecargument.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecargument.sopexecheaderid", "ja-JP", "执行追溯ID_jp", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),
            // entity.sopexecargument.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecargument.sopexecheaderid", "zh-CN", "执行追溯ID", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),
            // entity.sopexecargument.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecargument.sopexecheaderid", "zh-HK", "执行追溯ID_hk", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),

            // entity.sopexecargument.execstepid
            new CultureLineSeedItem("entity.sopexecargument.execstepid", "en-US", "工步执行明细ID_us", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),
            // entity.sopexecargument.execstepid
            new CultureLineSeedItem("entity.sopexecargument.execstepid", "ja-JP", "工步执行明细ID_jp", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),
            // entity.sopexecargument.execstepid
            new CultureLineSeedItem("entity.sopexecargument.execstepid", "zh-CN", "工步执行明细ID", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),
            // entity.sopexecargument.execstepid
            new CultureLineSeedItem("entity.sopexecargument.execstepid", "zh-HK", "工步执行明细ID_hk", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),

            // entity.sopexecargument.routinglineargumentid
            new CultureLineSeedItem("entity.sopexecargument.routinglineargumentid", "en-US", "工序参数定义ID_us", "工序参数定义 ID（选项 TaktRoutingLineArguments/options；DictValue=Id）"),
            // entity.sopexecargument.routinglineargumentid
            new CultureLineSeedItem("entity.sopexecargument.routinglineargumentid", "ja-JP", "工序参数定义ID_jp", "工序参数定义 ID（选项 TaktRoutingLineArguments/options；DictValue=Id）"),
            // entity.sopexecargument.routinglineargumentid
            new CultureLineSeedItem("entity.sopexecargument.routinglineargumentid", "zh-CN", "工序参数定义ID", "工序参数定义 ID（选项 TaktRoutingLineArguments/options；DictValue=Id）"),
            // entity.sopexecargument.routinglineargumentid
            new CultureLineSeedItem("entity.sopexecargument.routinglineargumentid", "zh-HK", "工序参数定义ID_hk", "工序参数定义 ID（选项 TaktRoutingLineArguments/options；DictValue=Id）"),

            // entity.sopexecargument.paramcode
            new CultureLineSeedItem("entity.sopexecargument.paramcode", "en-US", "参数编码_us", "参数编码"),
            // entity.sopexecargument.paramcode
            new CultureLineSeedItem("entity.sopexecargument.paramcode", "ja-JP", "参数编码_jp", "参数编码"),
            // entity.sopexecargument.paramcode
            new CultureLineSeedItem("entity.sopexecargument.paramcode", "zh-CN", "参数编码", "参数编码"),
            // entity.sopexecargument.paramcode
            new CultureLineSeedItem("entity.sopexecargument.paramcode", "zh-HK", "参数编码_hk", "参数编码"),

            // entity.sopexecargument.actualvalue
            new CultureLineSeedItem("entity.sopexecargument.actualvalue", "en-US", "实际值_us", "实际值"),
            // entity.sopexecargument.actualvalue
            new CultureLineSeedItem("entity.sopexecargument.actualvalue", "ja-JP", "实际值_jp", "实际值"),
            // entity.sopexecargument.actualvalue
            new CultureLineSeedItem("entity.sopexecargument.actualvalue", "zh-CN", "实际值", "实际值"),
            // entity.sopexecargument.actualvalue
            new CultureLineSeedItem("entity.sopexecargument.actualvalue", "zh-HK", "实际值_hk", "实际值"),

            // entity.sopexecargument.isoutofrange
            new CultureLineSeedItem("entity.sopexecargument.isoutofrange", "en-US", "是否超差_us", "是否超差（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopexecargument.isoutofrange
            new CultureLineSeedItem("entity.sopexecargument.isoutofrange", "ja-JP", "是否超差_jp", "是否超差（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopexecargument.isoutofrange
            new CultureLineSeedItem("entity.sopexecargument.isoutofrange", "zh-CN", "是否超差", "是否超差（字典 sys_yes_no；0=否，1=是）"),
            // entity.sopexecargument.isoutofrange
            new CultureLineSeedItem("entity.sopexecargument.isoutofrange", "zh-HK", "是否超差_hk", "是否超差（字典 sys_yes_no；0=否，1=是）"),

            // entity.sopexecargument.recordedat
            new CultureLineSeedItem("entity.sopexecargument.recordedat", "en-US", "记录时间_us", "记录时间"),
            // entity.sopexecargument.recordedat
            new CultureLineSeedItem("entity.sopexecargument.recordedat", "ja-JP", "记录时间_jp", "记录时间"),
            // entity.sopexecargument.recordedat
            new CultureLineSeedItem("entity.sopexecargument.recordedat", "zh-CN", "记录时间", "记录时间"),
            // entity.sopexecargument.recordedat
            new CultureLineSeedItem("entity.sopexecargument.recordedat", "zh-HK", "记录时间_hk", "记录时间"),

            // entity.sopexecargument.sopexecheader
            new CultureLineSeedItem("entity.sopexecargument.sopexecheader", "en-US", "执行追溯_us", "执行追溯"),
            // entity.sopexecargument.sopexecheader
            new CultureLineSeedItem("entity.sopexecargument.sopexecheader", "ja-JP", "执行追溯_jp", "执行追溯"),
            // entity.sopexecargument.sopexecheader
            new CultureLineSeedItem("entity.sopexecargument.sopexecheader", "zh-CN", "执行追溯", "执行追溯"),
            // entity.sopexecargument.sopexecheader
            new CultureLineSeedItem("entity.sopexecargument.sopexecheader", "zh-HK", "执行追溯_hk", "执行追溯"),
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
        cultureLine.ResourceGroup = "Sop";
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
