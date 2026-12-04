// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Code.Database
// 文件名称：TaktDataCloneI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktDataClone 实体字段国际化种子（已对齐前端 locales：src/locales/code/database/data-clone）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Code.Database;

/// <summary>
/// TaktDataClone 实体国际化翻译种子（键前缀 entity.dataclone.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktDataCloneI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktDataClone 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 dataclone 实体翻译...", tenantCode);

        foreach (var item in GetDataCloneTranslations())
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

        TaktLogger.Information("TaktDataClone 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktDataClone 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.dataclone._self / entity.dataclone.{{field}}；ResourceGroup=Database；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetDataCloneTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.dataclone._self
            new CultureLineSeedItem("entity.dataclone._self", "en-US", "Data Clone Information_us", "实体名称"),
            // entity.dataclone._self
            new CultureLineSeedItem("entity.dataclone._self", "ja-JP", "公司级数据克隆信息_jp", "实体名称"),
            // entity.dataclone._self
            new CultureLineSeedItem("entity.dataclone._self", "zh-CN", "公司级数据克隆信息", "实体名称"),
            // entity.dataclone._self
            new CultureLineSeedItem("entity.dataclone._self", "zh-HK", "公司级数据克隆信息_hk", "实体名称"),

            // entity.dataclone.sourcetenantcode
            new CultureLineSeedItem("entity.dataclone.sourcetenantcode", "en-US", "源租户编码_us", "源租户编码（3 位）"),
            // entity.dataclone.sourcetenantcode
            new CultureLineSeedItem("entity.dataclone.sourcetenantcode", "ja-JP", "源租户编码_jp", "源租户编码（3 位）"),
            // entity.dataclone.sourcetenantcode
            new CultureLineSeedItem("entity.dataclone.sourcetenantcode", "zh-CN", "源租户编码", "源租户编码（3 位）"),
            // entity.dataclone.sourcetenantcode
            new CultureLineSeedItem("entity.dataclone.sourcetenantcode", "zh-HK", "源租户编码_hk", "源租户编码（3 位）"),

            // entity.dataclone.sourcedatabasename
            new CultureLineSeedItem("entity.dataclone.sourcedatabasename", "en-US", "源数据库_us", "源数据库展示名"),
            // entity.dataclone.sourcedatabasename
            new CultureLineSeedItem("entity.dataclone.sourcedatabasename", "ja-JP", "源数据库_jp", "源数据库展示名"),
            // entity.dataclone.sourcedatabasename
            new CultureLineSeedItem("entity.dataclone.sourcedatabasename", "zh-CN", "源数据库", "源数据库展示名"),
            // entity.dataclone.sourcedatabasename
            new CultureLineSeedItem("entity.dataclone.sourcedatabasename", "zh-HK", "源数据库_hk", "源数据库展示名"),

            // entity.dataclone.sourcetablename
            new CultureLineSeedItem("entity.dataclone.sourcetablename", "en-US", "源数据表_us", "源物理表名"),
            // entity.dataclone.sourcetablename
            new CultureLineSeedItem("entity.dataclone.sourcetablename", "ja-JP", "源数据表_jp", "源物理表名"),
            // entity.dataclone.sourcetablename
            new CultureLineSeedItem("entity.dataclone.sourcetablename", "zh-CN", "源数据表", "源物理表名"),
            // entity.dataclone.sourcetablename
            new CultureLineSeedItem("entity.dataclone.sourcetablename", "zh-HK", "源数据表_hk", "源物理表名"),

            // entity.dataclone.sourcecompanycode
            new CultureLineSeedItem("entity.dataclone.sourcecompanycode", "en-US", "源公司编码_us", "源公司编码（4 位）"),
            // entity.dataclone.sourcecompanycode
            new CultureLineSeedItem("entity.dataclone.sourcecompanycode", "ja-JP", "源公司编码_jp", "源公司编码（4 位）"),
            // entity.dataclone.sourcecompanycode
            new CultureLineSeedItem("entity.dataclone.sourcecompanycode", "zh-CN", "源公司编码", "源公司编码（4 位）"),
            // entity.dataclone.sourcecompanycode
            new CultureLineSeedItem("entity.dataclone.sourcecompanycode", "zh-HK", "源公司编码_hk", "源公司编码（4 位）"),

            // entity.dataclone.targettenantcode
            new CultureLineSeedItem("entity.dataclone.targettenantcode", "en-US", "目标租户_us", "目标租户（3 位）"),
            // entity.dataclone.targettenantcode
            new CultureLineSeedItem("entity.dataclone.targettenantcode", "ja-JP", "目标租户_jp", "目标租户（3 位）"),
            // entity.dataclone.targettenantcode
            new CultureLineSeedItem("entity.dataclone.targettenantcode", "zh-CN", "目标租户", "目标租户（3 位）"),
            // entity.dataclone.targettenantcode
            new CultureLineSeedItem("entity.dataclone.targettenantcode", "zh-HK", "目标租户_hk", "目标租户（3 位）"),

            // entity.dataclone.targetdatabasename
            new CultureLineSeedItem("entity.dataclone.targetdatabasename", "en-US", "目标数据库_us", "目标数据库展示名"),
            // entity.dataclone.targetdatabasename
            new CultureLineSeedItem("entity.dataclone.targetdatabasename", "ja-JP", "目标数据库_jp", "目标数据库展示名"),
            // entity.dataclone.targetdatabasename
            new CultureLineSeedItem("entity.dataclone.targetdatabasename", "zh-CN", "目标数据库", "目标数据库展示名"),
            // entity.dataclone.targetdatabasename
            new CultureLineSeedItem("entity.dataclone.targetdatabasename", "zh-HK", "目标数据库_hk", "目标数据库展示名"),

            // entity.dataclone.targettablename
            new CultureLineSeedItem("entity.dataclone.targettablename", "en-US", "目标数据表_us", "目标物理表名"),
            // entity.dataclone.targettablename
            new CultureLineSeedItem("entity.dataclone.targettablename", "ja-JP", "目标数据表_jp", "目标物理表名"),
            // entity.dataclone.targettablename
            new CultureLineSeedItem("entity.dataclone.targettablename", "zh-CN", "目标数据表", "目标物理表名"),
            // entity.dataclone.targettablename
            new CultureLineSeedItem("entity.dataclone.targettablename", "zh-HK", "目标数据表_hk", "目标物理表名"),

            // entity.dataclone.targetcompanycode
            new CultureLineSeedItem("entity.dataclone.targetcompanycode", "en-US", "目标公司编码_us", "目标公司编码（4 位）"),
            // entity.dataclone.targetcompanycode
            new CultureLineSeedItem("entity.dataclone.targetcompanycode", "ja-JP", "目标公司编码_jp", "目标公司编码（4 位）"),
            // entity.dataclone.targetcompanycode
            new CultureLineSeedItem("entity.dataclone.targetcompanycode", "zh-CN", "目标公司编码", "目标公司编码（4 位）"),
            // entity.dataclone.targetcompanycode
            new CultureLineSeedItem("entity.dataclone.targetcompanycode", "zh-HK", "目标公司编码_hk", "目标公司编码（4 位）"),

            // entity.dataclone.backuptablename
            new CultureLineSeedItem("entity.dataclone.backuptablename", "en-US", "目标备份表名_us", "目标备份表名（克隆前 SELECT INTO 生成的物理表）"),
            // entity.dataclone.backuptablename
            new CultureLineSeedItem("entity.dataclone.backuptablename", "ja-JP", "目标备份表名_jp", "目标备份表名（克隆前 SELECT INTO 生成的物理表）"),
            // entity.dataclone.backuptablename
            new CultureLineSeedItem("entity.dataclone.backuptablename", "zh-CN", "目标备份表名", "目标备份表名（克隆前 SELECT INTO 生成的物理表）"),
            // entity.dataclone.backuptablename
            new CultureLineSeedItem("entity.dataclone.backuptablename", "zh-HK", "目标备份表名_hk", "目标备份表名（克隆前 SELECT INTO 生成的物理表）"),

            // entity.dataclone.targetbackupdatabasename
            new CultureLineSeedItem("entity.dataclone.targetbackupdatabasename", "en-US", "目标备份所在库_us", "目标备份所在数据库展示名（备份位置）"),
            // entity.dataclone.targetbackupdatabasename
            new CultureLineSeedItem("entity.dataclone.targetbackupdatabasename", "ja-JP", "目标备份所在库_jp", "目标备份所在数据库展示名（备份位置）"),
            // entity.dataclone.targetbackupdatabasename
            new CultureLineSeedItem("entity.dataclone.targetbackupdatabasename", "zh-CN", "目标备份所在库", "目标备份所在数据库展示名（备份位置）"),
            // entity.dataclone.targetbackupdatabasename
            new CultureLineSeedItem("entity.dataclone.targetbackupdatabasename", "zh-HK", "目标备份所在库_hk", "目标备份所在数据库展示名（备份位置）"),

            // entity.dataclone.backeduprowcount
            new CultureLineSeedItem("entity.dataclone.backeduprowcount", "en-US", "目标备份行数_us", "目标备份行数"),
            // entity.dataclone.backeduprowcount
            new CultureLineSeedItem("entity.dataclone.backeduprowcount", "ja-JP", "目标备份行数_jp", "目标备份行数"),
            // entity.dataclone.backeduprowcount
            new CultureLineSeedItem("entity.dataclone.backeduprowcount", "zh-CN", "目标备份行数", "目标备份行数"),
            // entity.dataclone.backeduprowcount
            new CultureLineSeedItem("entity.dataclone.backeduprowcount", "zh-HK", "目标备份行数_hk", "目标备份行数"),

            // entity.dataclone.clearedrowcount
            new CultureLineSeedItem("entity.dataclone.clearedrowcount", "en-US", "目标清空行数_us", "目标清空行数（备份后删除/TRUNCATE 的行数）"),
            // entity.dataclone.clearedrowcount
            new CultureLineSeedItem("entity.dataclone.clearedrowcount", "ja-JP", "目标清空行数_jp", "目标清空行数（备份后删除/TRUNCATE 的行数）"),
            // entity.dataclone.clearedrowcount
            new CultureLineSeedItem("entity.dataclone.clearedrowcount", "zh-CN", "目标清空行数", "目标清空行数（备份后删除/TRUNCATE 的行数）"),
            // entity.dataclone.clearedrowcount
            new CultureLineSeedItem("entity.dataclone.clearedrowcount", "zh-HK", "目标清空行数_hk", "目标清空行数（备份后删除/TRUNCATE 的行数）"),

            // entity.dataclone.sourcerowcount
            new CultureLineSeedItem("entity.dataclone.sourcerowcount", "en-US", "源公司匹配行数_us", "源公司匹配行数"),
            // entity.dataclone.sourcerowcount
            new CultureLineSeedItem("entity.dataclone.sourcerowcount", "ja-JP", "源公司匹配行数_jp", "源公司匹配行数"),
            // entity.dataclone.sourcerowcount
            new CultureLineSeedItem("entity.dataclone.sourcerowcount", "zh-CN", "源公司匹配行数", "源公司匹配行数"),
            // entity.dataclone.sourcerowcount
            new CultureLineSeedItem("entity.dataclone.sourcerowcount", "zh-HK", "源公司匹配行数_hk", "源公司匹配行数"),

            // entity.dataclone.clonedrowcount
            new CultureLineSeedItem("entity.dataclone.clonedrowcount", "en-US", "克隆行数_us", "实际写入目标表行数"),
            // entity.dataclone.clonedrowcount
            new CultureLineSeedItem("entity.dataclone.clonedrowcount", "ja-JP", "克隆行数_jp", "实际写入目标表行数"),
            // entity.dataclone.clonedrowcount
            new CultureLineSeedItem("entity.dataclone.clonedrowcount", "zh-CN", "克隆行数", "实际写入目标表行数"),
            // entity.dataclone.clonedrowcount
            new CultureLineSeedItem("entity.dataclone.clonedrowcount", "zh-HK", "克隆行数_hk", "实际写入目标表行数"),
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
        cultureLine.ResourceGroup = "Database";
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
