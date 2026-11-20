// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation
// 文件名称：TaktDictLineI18nSeedData.cs
// 创建时间：2026-11-06
// 创建人：Takt365(Auto Generated)
// 功能描述：DictLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation;

/// <summary>
/// TaktDictLine 实体国际化翻译种子（键前缀 entity.dictline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktDictLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktDictLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 dictdata 实体翻译...", tenantCode);

        foreach (var item in GetDictLineTranslations())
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

        TaktLogger.Information("TaktDictLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktDictLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.dictline._self / entity.dictline.{{field}}；ResourceGroup=Foundation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetDictLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.dictline._self
            new CultureLineSeedItem("entity.dictline._self", "en-US", "Dict Data Information_us", "实体名称"),
            // entity.dictline._self
            new CultureLineSeedItem("entity.dictline._self", "ja-JP", "字典数据信息_jp", "实体名称"),
            // entity.dictline._self
            new CultureLineSeedItem("entity.dictline._self", "zh-CN", "字典数据信息", "实体名称"),
            // entity.dictline._self
            new CultureLineSeedItem("entity.dictline._self", "zh-HK", "字典数据信息_hk", "实体名称"),

            // entity.dictline.dicttypeid
            new CultureLineSeedItem("entity.dictline.dicttypeid", "en-US", "字典类型ID_us", "字典类型（选项 TaktDictHeaders/options；DictValue=Id）"),
            // entity.dictline.dicttypeid
            new CultureLineSeedItem("entity.dictline.dicttypeid", "ja-JP", "字典类型ID_jp", "字典类型（选项 TaktDictHeaders/options；DictValue=Id）"),
            // entity.dictline.dicttypeid
            new CultureLineSeedItem("entity.dictline.dicttypeid", "zh-CN", "字典类型ID", "字典类型（选项 TaktDictHeaders/options；DictValue=Id）"),
            // entity.dictline.dicttypeid
            new CultureLineSeedItem("entity.dictline.dicttypeid", "zh-HK", "字典类型ID_hk", "字典类型（选项 TaktDictHeaders/options；DictValue=Id）"),

            // entity.dictline.dicttypecode
            new CultureLineSeedItem("entity.dictline.dicttypecode", "en-US", "字典类型编码_us", "字典类型编码（冗余，与 TaktDictHeader.DictHeaderCode 对齐；varchar Length=140）"),
            // entity.dictline.dicttypecode
            new CultureLineSeedItem("entity.dictline.dicttypecode", "ja-JP", "字典类型编码_jp", "字典类型编码（冗余，与 TaktDictHeader.DictHeaderCode 对齐；varchar Length=140）"),
            // entity.dictline.dicttypecode
            new CultureLineSeedItem("entity.dictline.dicttypecode", "zh-CN", "字典类型编码", "字典类型编码（冗余，与 TaktDictHeader.DictHeaderCode 对齐；varchar Length=140）"),
            // entity.dictline.dicttypecode
            new CultureLineSeedItem("entity.dictline.dicttypecode", "zh-HK", "字典类型编码_hk", "字典类型编码（冗余，与 TaktDictHeader.DictHeaderCode 对齐；varchar Length=140）"),

            // entity.dictline.dictlabel
            new CultureLineSeedItem("entity.dictline.dictlabel", "en-US", "字典项标签_us", "字典项标签（唯一索引：租户内 DictHeaderId+CultureCode+DictLabel+I18nKey 唯一；nvarchar Length=40；sys_culture_code 等区域文化项用本族语，同语言多地区才加括号，如 English (US)、中文 (简体)）"),
            // entity.dictline.dictlabel
            new CultureLineSeedItem("entity.dictline.dictlabel", "ja-JP", "字典项标签_jp", "字典项标签（唯一索引：租户内 DictHeaderId+CultureCode+DictLabel+I18nKey 唯一；nvarchar Length=40；sys_culture_code 等区域文化项用本族语，同语言多地区才加括号，如 English (US)、中文 (简体)）"),
            // entity.dictline.dictlabel
            new CultureLineSeedItem("entity.dictline.dictlabel", "zh-CN", "字典项标签", "字典项标签（唯一索引：租户内 DictHeaderId+CultureCode+DictLabel+I18nKey 唯一；nvarchar Length=40；sys_culture_code 等区域文化项用本族语，同语言多地区才加括号，如 English (US)、中文 (简体)）"),
            // entity.dictline.dictlabel
            new CultureLineSeedItem("entity.dictline.dictlabel", "zh-HK", "字典项标签_hk", "字典项标签（唯一索引：租户内 DictHeaderId+CultureCode+DictLabel+I18nKey 唯一；nvarchar Length=40；sys_culture_code 等区域文化项用本族语，同语言多地区才加括号，如 English (US)、中文 (简体)）"),

            // entity.dictline.dictvalue
            new CultureLineSeedItem("entity.dictline.dictvalue", "en-US", "字典项值_us", "字典项值（实际存储值，如：0, 1, 2；varchar Length=40）"),
            // entity.dictline.dictvalue
            new CultureLineSeedItem("entity.dictline.dictvalue", "ja-JP", "字典项值_jp", "字典项值（实际存储值，如：0, 1, 2；varchar Length=40）"),
            // entity.dictline.dictvalue
            new CultureLineSeedItem("entity.dictline.dictvalue", "zh-CN", "字典项值", "字典项值（实际存储值，如：0, 1, 2；varchar Length=40）"),
            // entity.dictline.dictvalue
            new CultureLineSeedItem("entity.dictline.dictvalue", "zh-HK", "字典项值_hk", "字典项值（实际存储值，如：0, 1, 2；varchar Length=40）"),

            // entity.dictline.i18nkey
            new CultureLineSeedItem("entity.dictline.i18nkey", "en-US", "国际化键_us", "国际化键（与 DictHeaderCode 段对应，如 dict.accounting.controlling.cost.center.type.f；varchar Length=140）"),
            // entity.dictline.i18nkey
            new CultureLineSeedItem("entity.dictline.i18nkey", "ja-JP", "国际化键_jp", "国际化键（与 DictHeaderCode 段对应，如 dict.accounting.controlling.cost.center.type.f；varchar Length=140）"),
            // entity.dictline.i18nkey
            new CultureLineSeedItem("entity.dictline.i18nkey", "zh-CN", "国际化键", "国际化键（与 DictHeaderCode 段对应，如 dict.accounting.controlling.cost.center.type.f；varchar Length=140）"),
            // entity.dictline.i18nkey
            new CultureLineSeedItem("entity.dictline.i18nkey", "zh-HK", "国际化键_hk", "国际化键（与 DictHeaderCode 段对应，如 dict.accounting.controlling.cost.center.type.f；varchar Length=140）"),

            // entity.dictline.extlabel
            new CultureLineSeedItem("entity.dictline.extlabel", "en-US", "扩展标签_us", "扩展标签（用于存储额外的显示文本，如：副标题、简短描述等；nvarchar Length=140）"),
            // entity.dictline.extlabel
            new CultureLineSeedItem("entity.dictline.extlabel", "ja-JP", "扩展标签_jp", "扩展标签（用于存储额外的显示文本，如：副标题、简短描述等；nvarchar Length=140）"),
            // entity.dictline.extlabel
            new CultureLineSeedItem("entity.dictline.extlabel", "zh-CN", "扩展标签", "扩展标签（用于存储额外的显示文本，如：副标题、简短描述等；nvarchar Length=140）"),
            // entity.dictline.extlabel
            new CultureLineSeedItem("entity.dictline.extlabel", "zh-HK", "扩展标签_hk", "扩展标签（用于存储额外的显示文本，如：副标题、简短描述等；nvarchar Length=140）"),

            // entity.dictline.extvalue
            new CultureLineSeedItem("entity.dictline.extvalue", "en-US", "扩展值_us", "扩展值（用于存储额外的业务数据，如：编码、标识符等；varchar Length=140）"),
            // entity.dictline.extvalue
            new CultureLineSeedItem("entity.dictline.extvalue", "ja-JP", "扩展值_jp", "扩展值（用于存储额外的业务数据，如：编码、标识符等；varchar Length=140）"),
            // entity.dictline.extvalue
            new CultureLineSeedItem("entity.dictline.extvalue", "zh-CN", "扩展值", "扩展值（用于存储额外的业务数据，如：编码、标识符等；varchar Length=140）"),
            // entity.dictline.extvalue
            new CultureLineSeedItem("entity.dictline.extvalue", "zh-HK", "扩展值_hk", "扩展值（用于存储额外的业务数据，如：编码、标识符等；varchar Length=140）"),

            // entity.dictline.dictgroup
            new CultureLineSeedItem("entity.dictline.dictgroup", "en-US", "字典组_us", "字典组（同 DictHeaderCode 下的内部分类；取值由各业务字典自行约定，用于过滤下拉；无字典组时为空串；varchar Length=4）"),
            // entity.dictline.dictgroup
            new CultureLineSeedItem("entity.dictline.dictgroup", "ja-JP", "字典组_jp", "字典组（同 DictHeaderCode 下的内部分类；取值由各业务字典自行约定，用于过滤下拉；无字典组时为空串；varchar Length=4）"),
            // entity.dictline.dictgroup
            new CultureLineSeedItem("entity.dictline.dictgroup", "zh-CN", "字典组", "字典组（同 DictHeaderCode 下的内部分类；取值由各业务字典自行约定，用于过滤下拉；无字典组时为空串；varchar Length=4）"),
            // entity.dictline.dictgroup
            new CultureLineSeedItem("entity.dictline.dictgroup", "zh-HK", "字典组_hk", "字典组（同 DictHeaderCode 下的内部分类；取值由各业务字典自行约定，用于过滤下拉；无字典组时为空串；varchar Length=4）"),

            // entity.dictline.listclass
            new CultureLineSeedItem("entity.dictline.listclass", "en-US", "列表样式类_us", "列表样式类（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于下拉列表选项中显示的颜色标识"),
            // entity.dictline.listclass
            new CultureLineSeedItem("entity.dictline.listclass", "ja-JP", "列表样式类_jp", "列表样式类（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于下拉列表选项中显示的颜色标识"),
            // entity.dictline.listclass
            new CultureLineSeedItem("entity.dictline.listclass", "zh-CN", "列表样式类", "列表样式类（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于下拉列表选项中显示的颜色标识"),
            // entity.dictline.listclass
            new CultureLineSeedItem("entity.dictline.listclass", "zh-HK", "列表样式类_hk", "列表样式类（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于下拉列表选项中显示的颜色标识"),

            // entity.dictline.cssclass
            new CultureLineSeedItem("entity.dictline.cssclass", "en-US", "CSS类名_us", "CSS 类名（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于数据表格中字典值显示的颜色标签"),
            // entity.dictline.cssclass
            new CultureLineSeedItem("entity.dictline.cssclass", "ja-JP", "CSS类名_jp", "CSS 类名（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于数据表格中字典值显示的颜色标签"),
            // entity.dictline.cssclass
            new CultureLineSeedItem("entity.dictline.cssclass", "zh-CN", "CSS类名", "CSS 类名（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于数据表格中字典值显示的颜色标签"),
            // entity.dictline.cssclass
            new CultureLineSeedItem("entity.dictline.cssclass", "zh-HK", "CSS类名_hk", "CSS 类名（0=默认, 1=primary, 2=success, 3=warning, 4=danger, 5=info） 用于数据表格中字典值显示的颜色标签"),

            // entity.dictline.isdefault
            new CultureLineSeedItem("entity.dictline.isdefault", "en-US", "是否默认项_us", "是否默认项（1=是，0=否）"),
            // entity.dictline.isdefault
            new CultureLineSeedItem("entity.dictline.isdefault", "ja-JP", "是否默认项_jp", "是否默认项（1=是，0=否）"),
            // entity.dictline.isdefault
            new CultureLineSeedItem("entity.dictline.isdefault", "zh-CN", "是否默认项", "是否默认项（1=是，0=否）"),
            // entity.dictline.isdefault
            new CultureLineSeedItem("entity.dictline.isdefault", "zh-HK", "是否默认项_hk", "是否默认项（1=是，0=否）"),

            // entity.dictline.sortorder
            new CultureLineSeedItem("entity.dictline.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.dictline.sortorder
            new CultureLineSeedItem("entity.dictline.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.dictline.sortorder
            new CultureLineSeedItem("entity.dictline.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.dictline.sortorder
            new CultureLineSeedItem("entity.dictline.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.dictline.dicttype
            new CultureLineSeedItem("entity.dictline.dicttype", "en-US", "字典类型_us", "字典类型（多对一关联）"),
            // entity.dictline.dicttype
            new CultureLineSeedItem("entity.dictline.dicttype", "ja-JP", "字典类型_jp", "字典类型（多对一关联）"),
            // entity.dictline.dicttype
            new CultureLineSeedItem("entity.dictline.dicttype", "zh-CN", "字典类型", "字典类型（多对一关联）"),
            // entity.dictline.dicttype
            new CultureLineSeedItem("entity.dictline.dicttype", "zh-HK", "字典类型_hk", "字典类型（多对一关联）"),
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
        cultureLine.ResourceGroup = "Foundation";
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
