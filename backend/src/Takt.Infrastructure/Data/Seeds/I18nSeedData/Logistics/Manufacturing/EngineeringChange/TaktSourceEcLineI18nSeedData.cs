// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktSourceEcLineI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：SourceEcLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// TaktSourceEcLine 实体国际化翻译种子（键前缀 entity.sourceecline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSourceEcLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSourceEcLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sourceecline 实体翻译...", tenantCode);

        foreach (var item in GetSourceEcLineTranslations())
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

        TaktLogger.Information("TaktSourceEcLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSourceEcLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sourceecline._self / entity.sourceecline.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSourceEcLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sourceecline._self
            new CultureLineSeedItem("entity.sourceecline._self", "en-US", "Source Ec Line Information_us", "实体名称"),
            // entity.sourceecline._self
            new CultureLineSeedItem("entity.sourceecline._self", "ja-JP", "设变来源子表信息_jp", "实体名称"),
            // entity.sourceecline._self
            new CultureLineSeedItem("entity.sourceecline._self", "zh-CN", "设变来源子表信息", "实体名称"),
            // entity.sourceecline._self
            new CultureLineSeedItem("entity.sourceecline._self", "zh-HK", "设变来源子表信息_hk", "实体名称"),

            // entity.sourceecline.sourceecheaderid
            new CultureLineSeedItem("entity.sourceecline.sourceecheaderid", "en-US", "主ID_us", "主ID（选项 TaktSourceEcHeaders/options；DictValue=Id）"),
            // entity.sourceecline.sourceecheaderid
            new CultureLineSeedItem("entity.sourceecline.sourceecheaderid", "ja-JP", "主ID_jp", "主ID（选项 TaktSourceEcHeaders/options；DictValue=Id）"),
            // entity.sourceecline.sourceecheaderid
            new CultureLineSeedItem("entity.sourceecline.sourceecheaderid", "zh-CN", "主ID", "主ID（选项 TaktSourceEcHeaders/options；DictValue=Id）"),
            // entity.sourceecline.sourceecheaderid
            new CultureLineSeedItem("entity.sourceecline.sourceecheaderid", "zh-HK", "主ID_hk", "主ID（选项 TaktSourceEcHeaders/options；DictValue=Id）"),

            // entity.sourceecline.sourceeccode
            new CultureLineSeedItem("entity.sourceecline.sourceeccode", "en-US", "设变号码_us", "设变号码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.sourceecline.sourceeccode
            new CultureLineSeedItem("entity.sourceecline.sourceeccode", "ja-JP", "设变号码_jp", "设变号码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.sourceecline.sourceeccode
            new CultureLineSeedItem("entity.sourceecline.sourceeccode", "zh-CN", "设变号码", "设变号码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.sourceecline.sourceeccode
            new CultureLineSeedItem("entity.sourceecline.sourceeccode", "zh-HK", "设变号码_hk", "设变号码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.sourceecline.linenumber
            new CultureLineSeedItem("entity.sourceecline.linenumber", "en-US", "行号_us", "行号（固定步长=10）"),
            // entity.sourceecline.linenumber
            new CultureLineSeedItem("entity.sourceecline.linenumber", "ja-JP", "行号_jp", "行号（固定步长=10）"),
            // entity.sourceecline.linenumber
            new CultureLineSeedItem("entity.sourceecline.linenumber", "zh-CN", "行号", "行号（固定步长=10）"),
            // entity.sourceecline.linenumber
            new CultureLineSeedItem("entity.sourceecline.linenumber", "zh-HK", "行号_hk", "行号（固定步长=10）"),

            // entity.sourceecline.sourcerootmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcerootmaterialcode", "en-US", "根物料编码_us", "根物料编码"),
            // entity.sourceecline.sourcerootmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcerootmaterialcode", "ja-JP", "根物料编码_jp", "根物料编码"),
            // entity.sourceecline.sourcerootmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcerootmaterialcode", "zh-CN", "根物料编码", "根物料编码"),
            // entity.sourceecline.sourcerootmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcerootmaterialcode", "zh-HK", "根物料编码_hk", "根物料编码"),

            // entity.sourceecline.sourceparentmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceparentmaterialcode", "en-US", "上阶物料编码_us", "上阶物料编码"),
            // entity.sourceecline.sourceparentmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceparentmaterialcode", "ja-JP", "上阶物料编码_jp", "上阶物料编码"),
            // entity.sourceecline.sourceparentmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceparentmaterialcode", "zh-CN", "上阶物料编码", "上阶物料编码"),
            // entity.sourceecline.sourceparentmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceparentmaterialcode", "zh-HK", "上阶物料编码_hk", "上阶物料编码"),

            // entity.sourceecline.sourceoldmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialcode", "en-US", "旧物料编码_us", "旧物料编码"),
            // entity.sourceecline.sourceoldmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialcode", "ja-JP", "旧物料编码_jp", "旧物料编码"),
            // entity.sourceecline.sourceoldmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialcode", "zh-CN", "旧物料编码", "旧物料编码"),
            // entity.sourceecline.sourceoldmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialcode", "zh-HK", "旧物料编码_hk", "旧物料编码"),

            // entity.sourceecline.sourceoldmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialdescription", "en-US", "旧物料描述_us", "旧物料描述"),
            // entity.sourceecline.sourceoldmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialdescription", "ja-JP", "旧物料描述_jp", "旧物料描述"),
            // entity.sourceecline.sourceoldmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialdescription", "zh-CN", "旧物料描述", "旧物料描述"),
            // entity.sourceecline.sourceoldmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourceoldmaterialdescription", "zh-HK", "旧物料描述_hk", "旧物料描述"),

            // entity.sourceecline.sourceoldusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourceoldusagequantity", "en-US", "旧物料用量_us", "旧物料用量"),
            // entity.sourceecline.sourceoldusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourceoldusagequantity", "ja-JP", "旧物料用量_jp", "旧物料用量"),
            // entity.sourceecline.sourceoldusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourceoldusagequantity", "zh-CN", "旧物料用量", "旧物料用量"),
            // entity.sourceecline.sourceoldusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourceoldusagequantity", "zh-HK", "旧物料用量_hk", "旧物料用量"),

            // entity.sourceecline.sourceolditemposition
            new CultureLineSeedItem("entity.sourceecline.sourceolditemposition", "en-US", "旧物料安装位置_us", "旧物料安装位置"),
            // entity.sourceecline.sourceolditemposition
            new CultureLineSeedItem("entity.sourceecline.sourceolditemposition", "ja-JP", "旧物料安装位置_jp", "旧物料安装位置"),
            // entity.sourceecline.sourceolditemposition
            new CultureLineSeedItem("entity.sourceecline.sourceolditemposition", "zh-CN", "旧物料安装位置", "旧物料安装位置"),
            // entity.sourceecline.sourceolditemposition
            new CultureLineSeedItem("entity.sourceecline.sourceolditemposition", "zh-HK", "旧物料安装位置_hk", "旧物料安装位置"),

            // entity.sourceecline.sourcenewmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialcode", "en-US", "新物料编码_us", "新物料编码"),
            // entity.sourceecline.sourcenewmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialcode", "ja-JP", "新物料编码_jp", "新物料编码"),
            // entity.sourceecline.sourcenewmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialcode", "zh-CN", "新物料编码", "新物料编码"),
            // entity.sourceecline.sourcenewmaterialcode
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialcode", "zh-HK", "新物料编码_hk", "新物料编码"),

            // entity.sourceecline.sourcenewmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialdescription", "en-US", "新物料描述_us", "新物料描述"),
            // entity.sourceecline.sourcenewmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialdescription", "ja-JP", "新物料描述_jp", "新物料描述"),
            // entity.sourceecline.sourcenewmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialdescription", "zh-CN", "新物料描述", "新物料描述"),
            // entity.sourceecline.sourcenewmaterialdescription
            new CultureLineSeedItem("entity.sourceecline.sourcenewmaterialdescription", "zh-HK", "新物料描述_hk", "新物料描述"),

            // entity.sourceecline.sourcenewusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourcenewusagequantity", "en-US", "新物料用量_us", "新物料用量"),
            // entity.sourceecline.sourcenewusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourcenewusagequantity", "ja-JP", "新物料用量_jp", "新物料用量"),
            // entity.sourceecline.sourcenewusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourcenewusagequantity", "zh-CN", "新物料用量", "新物料用量"),
            // entity.sourceecline.sourcenewusagequantity
            new CultureLineSeedItem("entity.sourceecline.sourcenewusagequantity", "zh-HK", "新物料用量_hk", "新物料用量"),

            // entity.sourceecline.sourcenewitemposition
            new CultureLineSeedItem("entity.sourceecline.sourcenewitemposition", "en-US", "新物料安装位置_us", "新物料安装位置"),
            // entity.sourceecline.sourcenewitemposition
            new CultureLineSeedItem("entity.sourceecline.sourcenewitemposition", "ja-JP", "新物料安装位置_jp", "新物料安装位置"),
            // entity.sourceecline.sourcenewitemposition
            new CultureLineSeedItem("entity.sourceecline.sourcenewitemposition", "zh-CN", "新物料安装位置", "新物料安装位置"),
            // entity.sourceecline.sourcenewitemposition
            new CultureLineSeedItem("entity.sourceecline.sourcenewitemposition", "zh-HK", "新物料安装位置_hk", "新物料安装位置"),

            // entity.sourceecline.sourcebomcode
            new CultureLineSeedItem("entity.sourceecline.sourcebomcode", "en-US", "BOM番号_us", "BOM番号"),
            // entity.sourceecline.sourcebomcode
            new CultureLineSeedItem("entity.sourceecline.sourcebomcode", "ja-JP", "BOM番号_jp", "BOM番号"),
            // entity.sourceecline.sourcebomcode
            new CultureLineSeedItem("entity.sourceecline.sourcebomcode", "zh-CN", "BOM番号", "BOM番号"),
            // entity.sourceecline.sourcebomcode
            new CultureLineSeedItem("entity.sourceecline.sourcebomcode", "zh-HK", "BOM番号_hk", "BOM番号"),

            // entity.sourceecline.sourcecompatibility
            new CultureLineSeedItem("entity.sourceecline.sourcecompatibility", "en-US", "兼容性_us", "兼容性（两位码第1位 A=有 B=→ C=← D=无；第2位 1～9=同时变更 *=无同时变更）"),
            // entity.sourceecline.sourcecompatibility
            new CultureLineSeedItem("entity.sourceecline.sourcecompatibility", "ja-JP", "兼容性_jp", "兼容性（两位码第1位 A=有 B=→ C=← D=无；第2位 1～9=同时变更 *=无同时变更）"),
            // entity.sourceecline.sourcecompatibility
            new CultureLineSeedItem("entity.sourceecline.sourcecompatibility", "zh-CN", "兼容性", "兼容性（两位码第1位 A=有 B=→ C=← D=无；第2位 1～9=同时变更 *=无同时变更）"),
            // entity.sourceecline.sourcecompatibility
            new CultureLineSeedItem("entity.sourceecline.sourcecompatibility", "zh-HK", "兼容性_hk", "兼容性（两位码第1位 A=有 B=→ C=← D=无；第2位 1～9=同时变更 *=无同时变更）"),

            // entity.sourceecline.source2ndvendor
            new CultureLineSeedItem("entity.sourceecline.source2ndvendor", "en-US", "第二供应商_us", "第二供应商（字典 logistics_manufacturing_ec_2nd_vendor；1=有 2=优先 3=无）"),
            // entity.sourceecline.source2ndvendor
            new CultureLineSeedItem("entity.sourceecline.source2ndvendor", "ja-JP", "第二供应商_jp", "第二供应商（字典 logistics_manufacturing_ec_2nd_vendor；1=有 2=优先 3=无）"),
            // entity.sourceecline.source2ndvendor
            new CultureLineSeedItem("entity.sourceecline.source2ndvendor", "zh-CN", "第二供应商", "第二供应商（字典 logistics_manufacturing_ec_2nd_vendor；1=有 2=优先 3=无）"),
            // entity.sourceecline.source2ndvendor
            new CultureLineSeedItem("entity.sourceecline.source2ndvendor", "zh-HK", "第二供应商_hk", "第二供应商（字典 logistics_manufacturing_ec_2nd_vendor；1=有 2=优先 3=无）"),

            // entity.sourceecline.sourceinstruction
            new CultureLineSeedItem("entity.sourceecline.sourceinstruction", "en-US", "安排指示_us", "安排指示（字典 logistics_manufacturing_ec_source_instruction；1=已出货成品，2=在线半成品，3=库存零件，4=外协在制品，5=新下达订单，9=未定）"),
            // entity.sourceecline.sourceinstruction
            new CultureLineSeedItem("entity.sourceecline.sourceinstruction", "ja-JP", "安排指示_jp", "安排指示（字典 logistics_manufacturing_ec_source_instruction；1=已出货成品，2=在线半成品，3=库存零件，4=外协在制品，5=新下达订单，9=未定）"),
            // entity.sourceecline.sourceinstruction
            new CultureLineSeedItem("entity.sourceecline.sourceinstruction", "zh-CN", "安排指示", "安排指示（字典 logistics_manufacturing_ec_source_instruction；1=已出货成品，2=在线半成品，3=库存零件，4=外协在制品，5=新下达订单，9=未定）"),
            // entity.sourceecline.sourceinstruction
            new CultureLineSeedItem("entity.sourceecline.sourceinstruction", "zh-HK", "安排指示_hk", "安排指示（字典 logistics_manufacturing_ec_source_instruction；1=已出货成品，2=在线半成品，3=库存零件，4=外协在制品，5=新下达订单，9=未定）"),

            // entity.sourceecline.sourceoldpartdisposition
            new CultureLineSeedItem("entity.sourceecline.sourceoldpartdisposition", "en-US", "旧物料处理_us", "旧物料处理（字典 logistics_manufacturing_ec_old_part_disposition；1=转用，2=废弃，3=返工，4=消耗，5=无处理，9=未定）"),
            // entity.sourceecline.sourceoldpartdisposition
            new CultureLineSeedItem("entity.sourceecline.sourceoldpartdisposition", "ja-JP", "旧物料处理_jp", "旧物料处理（字典 logistics_manufacturing_ec_old_part_disposition；1=转用，2=废弃，3=返工，4=消耗，5=无处理，9=未定）"),
            // entity.sourceecline.sourceoldpartdisposition
            new CultureLineSeedItem("entity.sourceecline.sourceoldpartdisposition", "zh-CN", "旧物料处理", "旧物料处理（字典 logistics_manufacturing_ec_old_part_disposition；1=转用，2=废弃，3=返工，4=消耗，5=无处理，9=未定）"),
            // entity.sourceecline.sourceoldpartdisposition
            new CultureLineSeedItem("entity.sourceecline.sourceoldpartdisposition", "zh-HK", "旧物料处理_hk", "旧物料处理（字典 logistics_manufacturing_ec_old_part_disposition；1=转用，2=废弃，3=返工，4=消耗，5=无处理，9=未定）"),

            // entity.sourceecline.sourcebomeffectivedate
            new CultureLineSeedItem("entity.sourceecline.sourcebomeffectivedate", "en-US", "BOM生效日期_us", "BOM生效日期"),
            // entity.sourceecline.sourcebomeffectivedate
            new CultureLineSeedItem("entity.sourceecline.sourcebomeffectivedate", "ja-JP", "BOM生效日期_jp", "BOM生效日期"),
            // entity.sourceecline.sourcebomeffectivedate
            new CultureLineSeedItem("entity.sourceecline.sourcebomeffectivedate", "zh-CN", "BOM生效日期", "BOM生效日期"),
            // entity.sourceecline.sourcebomeffectivedate
            new CultureLineSeedItem("entity.sourceecline.sourcebomeffectivedate", "zh-HK", "BOM生效日期_hk", "BOM生效日期"),

            // entity.sourceecline.isobsolete
            new CultureLineSeedItem("entity.sourceecline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.sourceecline.isobsolete
            new CultureLineSeedItem("entity.sourceecline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.sourceecline.isobsolete
            new CultureLineSeedItem("entity.sourceecline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.sourceecline.isobsolete
            new CultureLineSeedItem("entity.sourceecline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.sourceecline.sourceecheader
            new CultureLineSeedItem("entity.sourceecline.sourceecheader", "en-US", "设变来源主表_us", "设变来源主表"),
            // entity.sourceecline.sourceecheader
            new CultureLineSeedItem("entity.sourceecline.sourceecheader", "ja-JP", "设变来源主表_jp", "设变来源主表"),
            // entity.sourceecline.sourceecheader
            new CultureLineSeedItem("entity.sourceecline.sourceecheader", "zh-CN", "设变来源主表", "设变来源主表"),
            // entity.sourceecline.sourceecheader
            new CultureLineSeedItem("entity.sourceecline.sourceecheader", "zh-HK", "设变来源主表_hk", "设变来源主表"),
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
        cultureLine.ResourceGroup = "EngineeringChange";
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
