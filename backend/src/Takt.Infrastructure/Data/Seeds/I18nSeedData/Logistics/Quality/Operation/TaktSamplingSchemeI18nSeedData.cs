// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktSamplingSchemeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSamplingScheme 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation;

/// <summary>
/// TaktSamplingScheme 实体国际化翻译种子（键前缀 entity.samplingscheme.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSamplingSchemeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSamplingScheme 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 samplingscheme 实体翻译...", tenantCode);

        foreach (var item in GetSamplingSchemeTranslations())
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

        TaktLogger.Information("TaktSamplingScheme 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSamplingScheme 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.samplingscheme._self / entity.samplingscheme.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSamplingSchemeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.samplingscheme._self
            new CultureLineSeedItem("entity.samplingscheme._self", "en-US", "Sampling Scheme Information_us", "实体名称"),
            // entity.samplingscheme._self
            new CultureLineSeedItem("entity.samplingscheme._self", "ja-JP", "抽样方案信息_jp", "实体名称"),
            // entity.samplingscheme._self
            new CultureLineSeedItem("entity.samplingscheme._self", "zh-CN", "抽样方案信息", "实体名称"),
            // entity.samplingscheme._self
            new CultureLineSeedItem("entity.samplingscheme._self", "zh-HK", "抽样方案信息_hk", "实体名称"),

            // entity.samplingscheme.code
            new CultureLineSeedItem("entity.samplingscheme.code", "en-US", "抽样方案编码_us", "抽样方案编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 抽样方案编码规则生成并展示，非手输；单据类型菜单：抽样方案）"),
            // entity.samplingscheme.code
            new CultureLineSeedItem("entity.samplingscheme.code", "ja-JP", "抽样方案编码_jp", "抽样方案编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 抽样方案编码规则生成并展示，非手输；单据类型菜单：抽样方案）"),
            // entity.samplingscheme.code
            new CultureLineSeedItem("entity.samplingscheme.code", "zh-CN", "抽样方案编码", "抽样方案编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 抽样方案编码规则生成并展示，非手输；单据类型菜单：抽样方案）"),
            // entity.samplingscheme.code
            new CultureLineSeedItem("entity.samplingscheme.code", "zh-HK", "抽样方案编码_hk", "抽样方案编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 抽样方案编码规则生成并展示，非手输；单据类型菜单：抽样方案）"),

            // entity.samplingscheme.name
            new CultureLineSeedItem("entity.samplingscheme.name", "en-US", "抽样方案名称_us", "抽样方案名称"),
            // entity.samplingscheme.name
            new CultureLineSeedItem("entity.samplingscheme.name", "ja-JP", "抽样方案名称_jp", "抽样方案名称"),
            // entity.samplingscheme.name
            new CultureLineSeedItem("entity.samplingscheme.name", "zh-CN", "抽样方案名称", "抽样方案名称"),
            // entity.samplingscheme.name
            new CultureLineSeedItem("entity.samplingscheme.name", "zh-HK", "抽样方案名称_hk", "抽样方案名称"),

            // entity.samplingscheme.type
            new CultureLineSeedItem("entity.samplingscheme.type", "en-US", "抽样方案类型_us", "抽样方案类型（0=计数型 1=计量型 2=计数调整型 3=计量调整型；非字典，表单静态选项）"),
            // entity.samplingscheme.type
            new CultureLineSeedItem("entity.samplingscheme.type", "ja-JP", "抽样方案类型_jp", "抽样方案类型（0=计数型 1=计量型 2=计数调整型 3=计量调整型；非字典，表单静态选项）"),
            // entity.samplingscheme.type
            new CultureLineSeedItem("entity.samplingscheme.type", "zh-CN", "抽样方案类型", "抽样方案类型（0=计数型 1=计量型 2=计数调整型 3=计量调整型；非字典，表单静态选项）"),
            // entity.samplingscheme.type
            new CultureLineSeedItem("entity.samplingscheme.type", "zh-HK", "抽样方案类型_hk", "抽样方案类型（0=计数型 1=计量型 2=计数调整型 3=计量调整型；非字典，表单静态选项）"),

            // entity.samplingscheme.samplingstandard
            new CultureLineSeedItem("entity.samplingscheme.samplingstandard", "en-US", "抽样标准_us", "抽样标准（标准名称全文，如 GB/T 2828.1-2012、ISO 2859-1:2026；存业务表非字典）"),
            // entity.samplingscheme.samplingstandard
            new CultureLineSeedItem("entity.samplingscheme.samplingstandard", "ja-JP", "抽样标准_jp", "抽样标准（标准名称全文，如 GB/T 2828.1-2012、ISO 2859-1:2026；存业务表非字典）"),
            // entity.samplingscheme.samplingstandard
            new CultureLineSeedItem("entity.samplingscheme.samplingstandard", "zh-CN", "抽样标准", "抽样标准（标准名称全文，如 GB/T 2828.1-2012、ISO 2859-1:2026；存业务表非字典）"),
            // entity.samplingscheme.samplingstandard
            new CultureLineSeedItem("entity.samplingscheme.samplingstandard", "zh-HK", "抽样标准_hk", "抽样标准（标准名称全文，如 GB/T 2828.1-2012、ISO 2859-1:2026；存业务表非字典）"),

            // entity.samplingscheme.inspectionlevel
            new CultureLineSeedItem("entity.samplingscheme.inspectionlevel", "en-US", "检验水平_us", "检验水平（字典 logistics_quality_inspection_level）"),
            // entity.samplingscheme.inspectionlevel
            new CultureLineSeedItem("entity.samplingscheme.inspectionlevel", "ja-JP", "检验水平_jp", "检验水平（字典 logistics_quality_inspection_level）"),
            // entity.samplingscheme.inspectionlevel
            new CultureLineSeedItem("entity.samplingscheme.inspectionlevel", "zh-CN", "检验水平", "检验水平（字典 logistics_quality_inspection_level）"),
            // entity.samplingscheme.inspectionlevel
            new CultureLineSeedItem("entity.samplingscheme.inspectionlevel", "zh-HK", "检验水平_hk", "检验水平（字典 logistics_quality_inspection_level）"),

            // entity.samplingscheme.aqlvalue
            new CultureLineSeedItem("entity.samplingscheme.aqlvalue", "en-US", "AQL值_us", "AQL值（可接受质量水平，0.010-1000，存储为小数）"),
            // entity.samplingscheme.aqlvalue
            new CultureLineSeedItem("entity.samplingscheme.aqlvalue", "ja-JP", "AQL值_jp", "AQL值（可接受质量水平，0.010-1000，存储为小数）"),
            // entity.samplingscheme.aqlvalue
            new CultureLineSeedItem("entity.samplingscheme.aqlvalue", "zh-CN", "AQL值", "AQL值（可接受质量水平，0.010-1000，存储为小数）"),
            // entity.samplingscheme.aqlvalue
            new CultureLineSeedItem("entity.samplingscheme.aqlvalue", "zh-HK", "AQL值_hk", "AQL值（可接受质量水平，0.010-1000，存储为小数）"),

            // entity.samplingscheme.lotsizemin
            new CultureLineSeedItem("entity.samplingscheme.lotsizemin", "en-US", "批量范围最小值_us", "批量范围最小值"),
            // entity.samplingscheme.lotsizemin
            new CultureLineSeedItem("entity.samplingscheme.lotsizemin", "ja-JP", "批量范围最小值_jp", "批量范围最小值"),
            // entity.samplingscheme.lotsizemin
            new CultureLineSeedItem("entity.samplingscheme.lotsizemin", "zh-CN", "批量范围最小值", "批量范围最小值"),
            // entity.samplingscheme.lotsizemin
            new CultureLineSeedItem("entity.samplingscheme.lotsizemin", "zh-HK", "批量范围最小值_hk", "批量范围最小值"),

            // entity.samplingscheme.lotsizemax
            new CultureLineSeedItem("entity.samplingscheme.lotsizemax", "en-US", "批量范围最大值_us", "批量范围最大值（0表示无上限）"),
            // entity.samplingscheme.lotsizemax
            new CultureLineSeedItem("entity.samplingscheme.lotsizemax", "ja-JP", "批量范围最大值_jp", "批量范围最大值（0表示无上限）"),
            // entity.samplingscheme.lotsizemax
            new CultureLineSeedItem("entity.samplingscheme.lotsizemax", "zh-CN", "批量范围最大值", "批量范围最大值（0表示无上限）"),
            // entity.samplingscheme.lotsizemax
            new CultureLineSeedItem("entity.samplingscheme.lotsizemax", "zh-HK", "批量范围最大值_hk", "批量范围最大值（0表示无上限）"),

            // entity.samplingscheme.samplesize
            new CultureLineSeedItem("entity.samplingscheme.samplesize", "en-US", "样本量_us", "样本量（抽样数量）"),
            // entity.samplingscheme.samplesize
            new CultureLineSeedItem("entity.samplingscheme.samplesize", "ja-JP", "样本量_jp", "样本量（抽样数量）"),
            // entity.samplingscheme.samplesize
            new CultureLineSeedItem("entity.samplingscheme.samplesize", "zh-CN", "样本量", "样本量（抽样数量）"),
            // entity.samplingscheme.samplesize
            new CultureLineSeedItem("entity.samplingscheme.samplesize", "zh-HK", "样本量_hk", "样本量（抽样数量）"),

            // entity.samplingscheme.acceptancenumber
            new CultureLineSeedItem("entity.samplingscheme.acceptancenumber", "en-US", "接收数_us", "接收数（Ac，Acceptance Number）"),
            // entity.samplingscheme.acceptancenumber
            new CultureLineSeedItem("entity.samplingscheme.acceptancenumber", "ja-JP", "接收数_jp", "接收数（Ac，Acceptance Number）"),
            // entity.samplingscheme.acceptancenumber
            new CultureLineSeedItem("entity.samplingscheme.acceptancenumber", "zh-CN", "接收数", "接收数（Ac，Acceptance Number）"),
            // entity.samplingscheme.acceptancenumber
            new CultureLineSeedItem("entity.samplingscheme.acceptancenumber", "zh-HK", "接收数_hk", "接收数（Ac，Acceptance Number）"),

            // entity.samplingscheme.rejectionnumber
            new CultureLineSeedItem("entity.samplingscheme.rejectionnumber", "en-US", "拒收数_us", "拒收数（Re，Rejection Number）"),
            // entity.samplingscheme.rejectionnumber
            new CultureLineSeedItem("entity.samplingscheme.rejectionnumber", "ja-JP", "拒收数_jp", "拒收数（Re，Rejection Number）"),
            // entity.samplingscheme.rejectionnumber
            new CultureLineSeedItem("entity.samplingscheme.rejectionnumber", "zh-CN", "拒收数", "拒收数（Re，Rejection Number）"),
            // entity.samplingscheme.rejectionnumber
            new CultureLineSeedItem("entity.samplingscheme.rejectionnumber", "zh-HK", "拒收数_hk", "拒收数（Re，Rejection Number）"),

            // entity.samplingscheme.inspectionstrictness
            new CultureLineSeedItem("entity.samplingscheme.inspectionstrictness", "en-US", "检验严格度_us", "检验严格度（字典 logistics_quality_inspection_strictness）"),
            // entity.samplingscheme.inspectionstrictness
            new CultureLineSeedItem("entity.samplingscheme.inspectionstrictness", "ja-JP", "检验严格度_jp", "检验严格度（字典 logistics_quality_inspection_strictness）"),
            // entity.samplingscheme.inspectionstrictness
            new CultureLineSeedItem("entity.samplingscheme.inspectionstrictness", "zh-CN", "检验严格度", "检验严格度（字典 logistics_quality_inspection_strictness）"),
            // entity.samplingscheme.inspectionstrictness
            new CultureLineSeedItem("entity.samplingscheme.inspectionstrictness", "zh-HK", "检验严格度_hk", "检验严格度（字典 logistics_quality_inspection_strictness）"),

            // entity.samplingscheme.istransferruleenabled
            new CultureLineSeedItem("entity.samplingscheme.istransferruleenabled", "en-US", "是否支持转移规则_us", "是否支持转移规则（0=否，1=是）"),
            // entity.samplingscheme.istransferruleenabled
            new CultureLineSeedItem("entity.samplingscheme.istransferruleenabled", "ja-JP", "是否支持转移规则_jp", "是否支持转移规则（0=否，1=是）"),
            // entity.samplingscheme.istransferruleenabled
            new CultureLineSeedItem("entity.samplingscheme.istransferruleenabled", "zh-CN", "是否支持转移规则", "是否支持转移规则（0=否，1=是）"),
            // entity.samplingscheme.istransferruleenabled
            new CultureLineSeedItem("entity.samplingscheme.istransferruleenabled", "zh-HK", "是否支持转移规则_hk", "是否支持转移规则（0=否，1=是）"),

            // entity.samplingscheme.transferruleconfig
            new CultureLineSeedItem("entity.samplingscheme.transferruleconfig", "en-US", "转移规则配置_us", "转移规则配置（JSON格式，存储正常/加严/放宽检验的转移条件）"),
            // entity.samplingscheme.transferruleconfig
            new CultureLineSeedItem("entity.samplingscheme.transferruleconfig", "ja-JP", "转移规则配置_jp", "转移规则配置（JSON格式，存储正常/加严/放宽检验的转移条件）"),
            // entity.samplingscheme.transferruleconfig
            new CultureLineSeedItem("entity.samplingscheme.transferruleconfig", "zh-CN", "转移规则配置", "转移规则配置（JSON格式，存储正常/加严/放宽检验的转移条件）"),
            // entity.samplingscheme.transferruleconfig
            new CultureLineSeedItem("entity.samplingscheme.transferruleconfig", "zh-HK", "转移规则配置_hk", "转移规则配置（JSON格式，存储正常/加严/放宽检验的转移条件）"),

            // entity.samplingscheme.schemedescription
            new CultureLineSeedItem("entity.samplingscheme.schemedescription", "en-US", "抽样方案描述_us", "抽样方案描述"),
            // entity.samplingscheme.schemedescription
            new CultureLineSeedItem("entity.samplingscheme.schemedescription", "ja-JP", "抽样方案描述_jp", "抽样方案描述"),
            // entity.samplingscheme.schemedescription
            new CultureLineSeedItem("entity.samplingscheme.schemedescription", "zh-CN", "抽样方案描述", "抽样方案描述"),
            // entity.samplingscheme.schemedescription
            new CultureLineSeedItem("entity.samplingscheme.schemedescription", "zh-HK", "抽样方案描述_hk", "抽样方案描述"),

            // entity.samplingscheme.status
            new CultureLineSeedItem("entity.samplingscheme.status", "en-US", "抽样方案状态_us", "抽样方案状态（字典 logistics_quality_standard_status）"),
            // entity.samplingscheme.status
            new CultureLineSeedItem("entity.samplingscheme.status", "ja-JP", "抽样方案状态_jp", "抽样方案状态（字典 logistics_quality_standard_status）"),
            // entity.samplingscheme.status
            new CultureLineSeedItem("entity.samplingscheme.status", "zh-CN", "抽样方案状态", "抽样方案状态（字典 logistics_quality_standard_status）"),
            // entity.samplingscheme.status
            new CultureLineSeedItem("entity.samplingscheme.status", "zh-HK", "抽样方案状态_hk", "抽样方案状态（字典 logistics_quality_standard_status）"),

            // entity.samplingscheme.inspectionstandards
            new CultureLineSeedItem("entity.samplingscheme.inspectionstandards", "en-US", "检验标准列表_us", "检验标准列表（主子表关系）"),
            // entity.samplingscheme.inspectionstandards
            new CultureLineSeedItem("entity.samplingscheme.inspectionstandards", "ja-JP", "检验标准列表_jp", "检验标准列表（主子表关系）"),
            // entity.samplingscheme.inspectionstandards
            new CultureLineSeedItem("entity.samplingscheme.inspectionstandards", "zh-CN", "检验标准列表", "检验标准列表（主子表关系）"),
            // entity.samplingscheme.inspectionstandards
            new CultureLineSeedItem("entity.samplingscheme.inspectionstandards", "zh-HK", "检验标准列表_hk", "检验标准列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Operation";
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
