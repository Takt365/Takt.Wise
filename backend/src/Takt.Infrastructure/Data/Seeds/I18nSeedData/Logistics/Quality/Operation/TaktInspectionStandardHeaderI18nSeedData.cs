// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktInspectionStandardHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktInspectionStandardHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktInspectionStandardHeader 实体国际化翻译种子（键前缀 entity.inspectionstandardheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktInspectionStandardHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktInspectionStandardHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 inspectionstandardheader 实体翻译...", tenantCode);

        foreach (var item in GetInspectionStandardHeaderTranslations())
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

        TaktLogger.Information("TaktInspectionStandardHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktInspectionStandardHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.inspectionstandardheader._self / entity.inspectionstandardheader.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetInspectionStandardHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.inspectionstandardheader._self
            new CultureLineSeedItem("entity.inspectionstandardheader._self", "en-US", "Inspection Standard Header Information_us", "实体名称"),
            // entity.inspectionstandardheader._self
            new CultureLineSeedItem("entity.inspectionstandardheader._self", "ja-JP", "检验标准信息_jp", "实体名称"),
            // entity.inspectionstandardheader._self
            new CultureLineSeedItem("entity.inspectionstandardheader._self", "zh-CN", "检验标准信息", "实体名称"),
            // entity.inspectionstandardheader._self
            new CultureLineSeedItem("entity.inspectionstandardheader._self", "zh-HK", "检验标准信息_hk", "实体名称"),

            // entity.inspectionstandardheader.standardcode
            new CultureLineSeedItem("entity.inspectionstandardheader.standardcode", "en-US", "检验标准编码_us", "检验标准编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 检验标准编码规则生成并展示，非手输；单据类型菜单：检验标准）"),
            // entity.inspectionstandardheader.standardcode
            new CultureLineSeedItem("entity.inspectionstandardheader.standardcode", "ja-JP", "检验标准编码_jp", "检验标准编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 检验标准编码规则生成并展示，非手输；单据类型菜单：检验标准）"),
            // entity.inspectionstandardheader.standardcode
            new CultureLineSeedItem("entity.inspectionstandardheader.standardcode", "zh-CN", "检验标准编码", "检验标准编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 检验标准编码规则生成并展示，非手输；单据类型菜单：检验标准）"),
            // entity.inspectionstandardheader.standardcode
            new CultureLineSeedItem("entity.inspectionstandardheader.standardcode", "zh-HK", "检验标准编码_hk", "检验标准编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 检验标准编码规则生成并展示，非手输；单据类型菜单：检验标准）"),

            // entity.inspectionstandardheader.standardname
            new CultureLineSeedItem("entity.inspectionstandardheader.standardname", "en-US", "检验标准名称_us", "检验标准名称"),
            // entity.inspectionstandardheader.standardname
            new CultureLineSeedItem("entity.inspectionstandardheader.standardname", "ja-JP", "检验标准名称_jp", "检验标准名称"),
            // entity.inspectionstandardheader.standardname
            new CultureLineSeedItem("entity.inspectionstandardheader.standardname", "zh-CN", "检验标准名称", "检验标准名称"),
            // entity.inspectionstandardheader.standardname
            new CultureLineSeedItem("entity.inspectionstandardheader.standardname", "zh-HK", "检验标准名称_hk", "检验标准名称"),

            // entity.inspectionstandardheader.inspectiontype
            new CultureLineSeedItem("entity.inspectionstandardheader.inspectiontype", "en-US", "检验类型_us", "检验类型（字典 logistics_quality_inspection_type）"),
            // entity.inspectionstandardheader.inspectiontype
            new CultureLineSeedItem("entity.inspectionstandardheader.inspectiontype", "ja-JP", "检验类型_jp", "检验类型（字典 logistics_quality_inspection_type）"),
            // entity.inspectionstandardheader.inspectiontype
            new CultureLineSeedItem("entity.inspectionstandardheader.inspectiontype", "zh-CN", "检验类型", "检验类型（字典 logistics_quality_inspection_type）"),
            // entity.inspectionstandardheader.inspectiontype
            new CultureLineSeedItem("entity.inspectionstandardheader.inspectiontype", "zh-HK", "检验类型_hk", "检验类型（字典 logistics_quality_inspection_type）"),

            // entity.inspectionstandardheader.materialcategorycode
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategorycode", "en-US", "物料类别编码_us", "物料类别编码"),
            // entity.inspectionstandardheader.materialcategorycode
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategorycode", "ja-JP", "物料类别编码_jp", "物料类别编码"),
            // entity.inspectionstandardheader.materialcategorycode
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategorycode", "zh-CN", "物料类别编码", "物料类别编码"),
            // entity.inspectionstandardheader.materialcategorycode
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategorycode", "zh-HK", "物料类别编码_hk", "物料类别编码"),

            // entity.inspectionstandardheader.materialcategoryname
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategoryname", "en-US", "物料类别名称_us", "物料类别名称"),
            // entity.inspectionstandardheader.materialcategoryname
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategoryname", "ja-JP", "物料类别名称_jp", "物料类别名称"),
            // entity.inspectionstandardheader.materialcategoryname
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategoryname", "zh-CN", "物料类别名称", "物料类别名称"),
            // entity.inspectionstandardheader.materialcategoryname
            new CultureLineSeedItem("entity.inspectionstandardheader.materialcategoryname", "zh-HK", "物料类别名称_hk", "物料类别名称"),

            // entity.inspectionstandardheader.samplingschemecode
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemecode", "en-US", "抽样方案编码_us", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.inspectionstandardheader.samplingschemecode
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemecode", "ja-JP", "抽样方案编码_jp", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.inspectionstandardheader.samplingschemecode
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemecode", "zh-CN", "抽样方案编码", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.inspectionstandardheader.samplingschemecode
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemecode", "zh-HK", "抽样方案编码_hk", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),

            // entity.inspectionstandardheader.samplingschemename
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemename", "en-US", "抽样方案名称_us", "抽样方案名称"),
            // entity.inspectionstandardheader.samplingschemename
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemename", "ja-JP", "抽样方案名称_jp", "抽样方案名称"),
            // entity.inspectionstandardheader.samplingschemename
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemename", "zh-CN", "抽样方案名称", "抽样方案名称"),
            // entity.inspectionstandardheader.samplingschemename
            new CultureLineSeedItem("entity.inspectionstandardheader.samplingschemename", "zh-HK", "抽样方案名称_hk", "抽样方案名称"),

            // entity.inspectionstandardheader.standarddescription
            new CultureLineSeedItem("entity.inspectionstandardheader.standarddescription", "en-US", "检验标准描述_us", "检验标准描述"),
            // entity.inspectionstandardheader.standarddescription
            new CultureLineSeedItem("entity.inspectionstandardheader.standarddescription", "ja-JP", "检验标准描述_jp", "检验标准描述"),
            // entity.inspectionstandardheader.standarddescription
            new CultureLineSeedItem("entity.inspectionstandardheader.standarddescription", "zh-CN", "检验标准描述", "检验标准描述"),
            // entity.inspectionstandardheader.standarddescription
            new CultureLineSeedItem("entity.inspectionstandardheader.standarddescription", "zh-HK", "检验标准描述_hk", "检验标准描述"),

            // entity.inspectionstandardheader.standardstatus
            new CultureLineSeedItem("entity.inspectionstandardheader.standardstatus", "en-US", "检验标准状态_us", "检验标准状态（字典 logistics_quality_standard_status）"),
            // entity.inspectionstandardheader.standardstatus
            new CultureLineSeedItem("entity.inspectionstandardheader.standardstatus", "ja-JP", "检验标准状态_jp", "检验标准状态（字典 logistics_quality_standard_status）"),
            // entity.inspectionstandardheader.standardstatus
            new CultureLineSeedItem("entity.inspectionstandardheader.standardstatus", "zh-CN", "检验标准状态", "检验标准状态（字典 logistics_quality_standard_status）"),
            // entity.inspectionstandardheader.standardstatus
            new CultureLineSeedItem("entity.inspectionstandardheader.standardstatus", "zh-HK", "检验标准状态_hk", "检验标准状态（字典 logistics_quality_standard_status）"),

            // entity.inspectionstandardheader.lines
            new CultureLineSeedItem("entity.inspectionstandardheader.lines", "en-US", "检验标准明细列表_us", "检验标准明细列表（主子表关系）"),
            // entity.inspectionstandardheader.lines
            new CultureLineSeedItem("entity.inspectionstandardheader.lines", "ja-JP", "检验标准明细列表_jp", "检验标准明细列表（主子表关系）"),
            // entity.inspectionstandardheader.lines
            new CultureLineSeedItem("entity.inspectionstandardheader.lines", "zh-CN", "检验标准明细列表", "检验标准明细列表（主子表关系）"),
            // entity.inspectionstandardheader.lines
            new CultureLineSeedItem("entity.inspectionstandardheader.lines", "zh-HK", "检验标准明细列表_hk", "检验标准明细列表（主子表关系）"),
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
