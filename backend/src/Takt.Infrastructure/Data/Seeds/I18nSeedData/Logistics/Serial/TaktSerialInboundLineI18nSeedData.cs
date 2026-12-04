// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Serial
// 文件名称：TaktSerialInboundLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSerialInboundLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Serial;

/// <summary>
/// TaktSerialInboundLine 实体国际化翻译种子（键前缀 entity.serialinboundline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSerialInboundLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSerialInboundLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 serialinboundline 实体翻译...", tenantCode);

        foreach (var item in GetSerialInboundLineTranslations())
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

        TaktLogger.Information("TaktSerialInboundLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSerialInboundLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.serialinboundline._self / entity.serialinboundline.{{field}}；ResourceGroup=Serial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSerialInboundLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.serialinboundline._self
            new CultureLineSeedItem("entity.serialinboundline._self", "en-US", "Serial Inbound Line Information_us", "实体名称"),
            // entity.serialinboundline._self
            new CultureLineSeedItem("entity.serialinboundline._self", "ja-JP", "序列号入库明细信息_jp", "实体名称"),
            // entity.serialinboundline._self
            new CultureLineSeedItem("entity.serialinboundline._self", "zh-CN", "序列号入库明细信息", "实体名称"),
            // entity.serialinboundline._self
            new CultureLineSeedItem("entity.serialinboundline._self", "zh-HK", "序列号入库明细信息_hk", "实体名称"),

            // entity.serialinboundline.serialinboundheaderid
            new CultureLineSeedItem("entity.serialinboundline.serialinboundheaderid", "en-US", "入库ID_us", "入库主表 ID（选项 TaktSerialInboundHeaders/options；DictValue=Id）"),
            // entity.serialinboundline.serialinboundheaderid
            new CultureLineSeedItem("entity.serialinboundline.serialinboundheaderid", "ja-JP", "入库ID_jp", "入库主表 ID（选项 TaktSerialInboundHeaders/options；DictValue=Id）"),
            // entity.serialinboundline.serialinboundheaderid
            new CultureLineSeedItem("entity.serialinboundline.serialinboundheaderid", "zh-CN", "入库ID", "入库主表 ID（选项 TaktSerialInboundHeaders/options；DictValue=Id）"),
            // entity.serialinboundline.serialinboundheaderid
            new CultureLineSeedItem("entity.serialinboundline.serialinboundheaderid", "zh-HK", "入库ID_hk", "入库主表 ID（选项 TaktSerialInboundHeaders/options；DictValue=Id）"),

            // entity.serialinboundline.inboundcode
            new CultureLineSeedItem("entity.serialinboundline.inboundcode", "en-US", "入库单号_us", "入库单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.serialinboundline.inboundcode
            new CultureLineSeedItem("entity.serialinboundline.inboundcode", "ja-JP", "入库单号_jp", "入库单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.serialinboundline.inboundcode
            new CultureLineSeedItem("entity.serialinboundline.inboundcode", "zh-CN", "入库单号", "入库单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.serialinboundline.inboundcode
            new CultureLineSeedItem("entity.serialinboundline.inboundcode", "zh-HK", "入库单号_hk", "入库单号（冗余：按对应 Id 取主数据名称联动）"),

            // entity.serialinboundline.linenumber
            new CultureLineSeedItem("entity.serialinboundline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.serialinboundline.linenumber
            new CultureLineSeedItem("entity.serialinboundline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.serialinboundline.linenumber
            new CultureLineSeedItem("entity.serialinboundline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.serialinboundline.linenumber
            new CultureLineSeedItem("entity.serialinboundline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.serialinboundline.inboundserialcode
            new CultureLineSeedItem("entity.serialinboundline.inboundserialcode", "en-US", "入库序列号_us", "入库序列号（租户+公司内唯一）"),
            // entity.serialinboundline.inboundserialcode
            new CultureLineSeedItem("entity.serialinboundline.inboundserialcode", "ja-JP", "入库序列号_jp", "入库序列号（租户+公司内唯一）"),
            // entity.serialinboundline.inboundserialcode
            new CultureLineSeedItem("entity.serialinboundline.inboundserialcode", "zh-CN", "入库序列号", "入库序列号（租户+公司内唯一）"),
            // entity.serialinboundline.inboundserialcode
            new CultureLineSeedItem("entity.serialinboundline.inboundserialcode", "zh-HK", "入库序列号_hk", "入库序列号（租户+公司内唯一）"),

            // entity.serialinboundline.isobsolete
            new CultureLineSeedItem("entity.serialinboundline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.serialinboundline.isobsolete
            new CultureLineSeedItem("entity.serialinboundline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.serialinboundline.isobsolete
            new CultureLineSeedItem("entity.serialinboundline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.serialinboundline.isobsolete
            new CultureLineSeedItem("entity.serialinboundline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.serialinboundline.inbound
            new CultureLineSeedItem("entity.serialinboundline.inbound", "en-US", "入库主表_us", "入库主表"),
            // entity.serialinboundline.inbound
            new CultureLineSeedItem("entity.serialinboundline.inbound", "ja-JP", "入库主表_jp", "入库主表"),
            // entity.serialinboundline.inbound
            new CultureLineSeedItem("entity.serialinboundline.inbound", "zh-CN", "入库主表", "入库主表"),
            // entity.serialinboundline.inbound
            new CultureLineSeedItem("entity.serialinboundline.inbound", "zh-HK", "入库主表_hk", "入库主表"),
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
        cultureLine.ResourceGroup = "Serial";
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
