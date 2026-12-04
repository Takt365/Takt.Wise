// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktSupplierEvaluationLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSupplierEvaluationLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint;

/// <summary>
/// TaktSupplierEvaluationLine 实体国际化翻译种子（键前缀 entity.supplierevaluationline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSupplierEvaluationLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSupplierEvaluationLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 supplierevaluationline 实体翻译...", tenantCode);

        foreach (var item in GetSupplierEvaluationLineTranslations())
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

        TaktLogger.Information("TaktSupplierEvaluationLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSupplierEvaluationLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.supplierevaluationline._self / entity.supplierevaluationline.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSupplierEvaluationLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.supplierevaluationline._self
            new CultureLineSeedItem("entity.supplierevaluationline._self", "en-US", "Supplier Evaluation Line Information_us", "实体名称"),
            // entity.supplierevaluationline._self
            new CultureLineSeedItem("entity.supplierevaluationline._self", "ja-JP", "供应商评价考核项目明细信息_jp", "实体名称"),
            // entity.supplierevaluationline._self
            new CultureLineSeedItem("entity.supplierevaluationline._self", "zh-CN", "供应商评价考核项目明细信息", "实体名称"),
            // entity.supplierevaluationline._self
            new CultureLineSeedItem("entity.supplierevaluationline._self", "zh-HK", "供应商评价考核项目明细信息_hk", "实体名称"),

            // entity.supplierevaluationline.supplierevaluationheaderid
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationheaderid", "en-US", "评价表ID_us", "评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）"),
            // entity.supplierevaluationline.supplierevaluationheaderid
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationheaderid", "ja-JP", "评价表ID_jp", "评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）"),
            // entity.supplierevaluationline.supplierevaluationheaderid
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationheaderid", "zh-CN", "评价表ID", "评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）"),
            // entity.supplierevaluationline.supplierevaluationheaderid
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationheaderid", "zh-HK", "评价表ID_hk", "评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）"),

            // entity.supplierevaluationline.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationcode", "en-US", "评价表编码_us", "评价表编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.supplierevaluationline.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationcode", "ja-JP", "评价表编码_jp", "评价表编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.supplierevaluationline.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationcode", "zh-CN", "评价表编码", "评价表编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.supplierevaluationline.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationline.supplierevaluationcode", "zh-HK", "评价表编码_hk", "评价表编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.supplierevaluationline.linenumber
            new CultureLineSeedItem("entity.supplierevaluationline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.supplierevaluationline.linenumber
            new CultureLineSeedItem("entity.supplierevaluationline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.supplierevaluationline.linenumber
            new CultureLineSeedItem("entity.supplierevaluationline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.supplierevaluationline.linenumber
            new CultureLineSeedItem("entity.supplierevaluationline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.supplierevaluationline.categorytype
            new CultureLineSeedItem("entity.supplierevaluationline.categorytype", "en-US", "评价类别_us", "评价类别类型（字典 logistics_quality_evaluation_category）"),
            // entity.supplierevaluationline.categorytype
            new CultureLineSeedItem("entity.supplierevaluationline.categorytype", "ja-JP", "评价类别_jp", "评价类别类型（字典 logistics_quality_evaluation_category）"),
            // entity.supplierevaluationline.categorytype
            new CultureLineSeedItem("entity.supplierevaluationline.categorytype", "zh-CN", "评价类别", "评价类别类型（字典 logistics_quality_evaluation_category）"),
            // entity.supplierevaluationline.categorytype
            new CultureLineSeedItem("entity.supplierevaluationline.categorytype", "zh-HK", "评价类别_hk", "评价类别类型（字典 logistics_quality_evaluation_category）"),

            // entity.supplierevaluationline.itemname
            new CultureLineSeedItem("entity.supplierevaluationline.itemname", "en-US", "评价项目_us", "评价项目名称"),
            // entity.supplierevaluationline.itemname
            new CultureLineSeedItem("entity.supplierevaluationline.itemname", "ja-JP", "评价项目_jp", "评价项目名称"),
            // entity.supplierevaluationline.itemname
            new CultureLineSeedItem("entity.supplierevaluationline.itemname", "zh-CN", "评价项目", "评价项目名称"),
            // entity.supplierevaluationline.itemname
            new CultureLineSeedItem("entity.supplierevaluationline.itemname", "zh-HK", "评价项目_hk", "评价项目名称"),

            // entity.supplierevaluationline.itemdescription
            new CultureLineSeedItem("entity.supplierevaluationline.itemdescription", "en-US", "项目说明_us", "评价项目说明"),
            // entity.supplierevaluationline.itemdescription
            new CultureLineSeedItem("entity.supplierevaluationline.itemdescription", "ja-JP", "项目说明_jp", "评价项目说明"),
            // entity.supplierevaluationline.itemdescription
            new CultureLineSeedItem("entity.supplierevaluationline.itemdescription", "zh-CN", "项目说明", "评价项目说明"),
            // entity.supplierevaluationline.itemdescription
            new CultureLineSeedItem("entity.supplierevaluationline.itemdescription", "zh-HK", "项目说明_hk", "评价项目说明"),

            // entity.supplierevaluationline.weight
            new CultureLineSeedItem("entity.supplierevaluationline.weight", "en-US", "权重_us", "权重（%）"),
            // entity.supplierevaluationline.weight
            new CultureLineSeedItem("entity.supplierevaluationline.weight", "ja-JP", "权重_jp", "权重（%）"),
            // entity.supplierevaluationline.weight
            new CultureLineSeedItem("entity.supplierevaluationline.weight", "zh-CN", "权重", "权重（%）"),
            // entity.supplierevaluationline.weight
            new CultureLineSeedItem("entity.supplierevaluationline.weight", "zh-HK", "权重_hk", "权重（%）"),

            // entity.supplierevaluationline.scoringstandard
            new CultureLineSeedItem("entity.supplierevaluationline.scoringstandard", "en-US", "评分标准_us", "评分标准"),
            // entity.supplierevaluationline.scoringstandard
            new CultureLineSeedItem("entity.supplierevaluationline.scoringstandard", "ja-JP", "评分标准_jp", "评分标准"),
            // entity.supplierevaluationline.scoringstandard
            new CultureLineSeedItem("entity.supplierevaluationline.scoringstandard", "zh-CN", "评分标准", "评分标准"),
            // entity.supplierevaluationline.scoringstandard
            new CultureLineSeedItem("entity.supplierevaluationline.scoringstandard", "zh-HK", "评分标准_hk", "评分标准"),

            // entity.supplierevaluationline.score
            new CultureLineSeedItem("entity.supplierevaluationline.score", "en-US", "评分_us", "评分（0-100分）"),
            // entity.supplierevaluationline.score
            new CultureLineSeedItem("entity.supplierevaluationline.score", "ja-JP", "评分_jp", "评分（0-100分）"),
            // entity.supplierevaluationline.score
            new CultureLineSeedItem("entity.supplierevaluationline.score", "zh-CN", "评分", "评分（0-100分）"),
            // entity.supplierevaluationline.score
            new CultureLineSeedItem("entity.supplierevaluationline.score", "zh-HK", "评分_hk", "评分（0-100分）"),

            // entity.supplierevaluationline.ratinglevel
            new CultureLineSeedItem("entity.supplierevaluationline.ratinglevel", "en-US", "评级_us", "评级（字典 logistics_quality_supplier_rating）"),
            // entity.supplierevaluationline.ratinglevel
            new CultureLineSeedItem("entity.supplierevaluationline.ratinglevel", "ja-JP", "评级_jp", "评级（字典 logistics_quality_supplier_rating）"),
            // entity.supplierevaluationline.ratinglevel
            new CultureLineSeedItem("entity.supplierevaluationline.ratinglevel", "zh-CN", "评级", "评级（字典 logistics_quality_supplier_rating）"),
            // entity.supplierevaluationline.ratinglevel
            new CultureLineSeedItem("entity.supplierevaluationline.ratinglevel", "zh-HK", "评级_hk", "评级（字典 logistics_quality_supplier_rating）"),

            // entity.supplierevaluationline.evaluationcomment
            new CultureLineSeedItem("entity.supplierevaluationline.evaluationcomment", "en-US", "评价说明_us", "评价说明/事实依据"),
            // entity.supplierevaluationline.evaluationcomment
            new CultureLineSeedItem("entity.supplierevaluationline.evaluationcomment", "ja-JP", "评价说明_jp", "评价说明/事实依据"),
            // entity.supplierevaluationline.evaluationcomment
            new CultureLineSeedItem("entity.supplierevaluationline.evaluationcomment", "zh-CN", "评价说明", "评价说明/事实依据"),
            // entity.supplierevaluationline.evaluationcomment
            new CultureLineSeedItem("entity.supplierevaluationline.evaluationcomment", "zh-HK", "评价说明_hk", "评价说明/事实依据"),

            // entity.supplierevaluationline.existingissues
            new CultureLineSeedItem("entity.supplierevaluationline.existingissues", "en-US", "存在问题_us", "存在问题"),
            // entity.supplierevaluationline.existingissues
            new CultureLineSeedItem("entity.supplierevaluationline.existingissues", "ja-JP", "存在问题_jp", "存在问题"),
            // entity.supplierevaluationline.existingissues
            new CultureLineSeedItem("entity.supplierevaluationline.existingissues", "zh-CN", "存在问题", "存在问题"),
            // entity.supplierevaluationline.existingissues
            new CultureLineSeedItem("entity.supplierevaluationline.existingissues", "zh-HK", "存在问题_hk", "存在问题"),

            // entity.supplierevaluationline.improvementrequirement
            new CultureLineSeedItem("entity.supplierevaluationline.improvementrequirement", "en-US", "改进要求_us", "改进要求"),
            // entity.supplierevaluationline.improvementrequirement
            new CultureLineSeedItem("entity.supplierevaluationline.improvementrequirement", "ja-JP", "改进要求_jp", "改进要求"),
            // entity.supplierevaluationline.improvementrequirement
            new CultureLineSeedItem("entity.supplierevaluationline.improvementrequirement", "zh-CN", "改进要求", "改进要求"),
            // entity.supplierevaluationline.improvementrequirement
            new CultureLineSeedItem("entity.supplierevaluationline.improvementrequirement", "zh-HK", "改进要求_hk", "改进要求"),

            // entity.supplierevaluationline.rectificationrequired
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationrequired", "en-US", "整改要求_us", "整改要求（0=无需整改，1=限期整改，2=重点整改）"),
            // entity.supplierevaluationline.rectificationrequired
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationrequired", "ja-JP", "整改要求_jp", "整改要求（0=无需整改，1=限期整改，2=重点整改）"),
            // entity.supplierevaluationline.rectificationrequired
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationrequired", "zh-CN", "整改要求", "整改要求（0=无需整改，1=限期整改，2=重点整改）"),
            // entity.supplierevaluationline.rectificationrequired
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationrequired", "zh-HK", "整改要求_hk", "整改要求（0=无需整改，1=限期整改，2=重点整改）"),

            // entity.supplierevaluationline.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationdeadline", "en-US", "整改期限_us", "整改期限"),
            // entity.supplierevaluationline.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationdeadline", "ja-JP", "整改期限_jp", "整改期限"),
            // entity.supplierevaluationline.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationdeadline", "zh-CN", "整改期限", "整改期限"),
            // entity.supplierevaluationline.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationdeadline", "zh-HK", "整改期限_hk", "整改期限"),

            // entity.supplierevaluationline.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationstatus", "en-US", "整改状态_us", "整改状态（字典 logistics_quality_rectification_status）"),
            // entity.supplierevaluationline.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationstatus", "ja-JP", "整改状态_jp", "整改状态（字典 logistics_quality_rectification_status）"),
            // entity.supplierevaluationline.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationstatus", "zh-CN", "整改状态", "整改状态（字典 logistics_quality_rectification_status）"),
            // entity.supplierevaluationline.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationline.rectificationstatus", "zh-HK", "整改状态_hk", "整改状态（字典 logistics_quality_rectification_status）"),

            // entity.supplierevaluationline.isobsolete
            new CultureLineSeedItem("entity.supplierevaluationline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.supplierevaluationline.isobsolete
            new CultureLineSeedItem("entity.supplierevaluationline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.supplierevaluationline.isobsolete
            new CultureLineSeedItem("entity.supplierevaluationline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.supplierevaluationline.isobsolete
            new CultureLineSeedItem("entity.supplierevaluationline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.supplierevaluationline.evaluation
            new CultureLineSeedItem("entity.supplierevaluationline.evaluation", "en-US", "评价表主表_us", "评价表主表"),
            // entity.supplierevaluationline.evaluation
            new CultureLineSeedItem("entity.supplierevaluationline.evaluation", "ja-JP", "评价表主表_jp", "评价表主表"),
            // entity.supplierevaluationline.evaluation
            new CultureLineSeedItem("entity.supplierevaluationline.evaluation", "zh-CN", "评价表主表", "评价表主表"),
            // entity.supplierevaluationline.evaluation
            new CultureLineSeedItem("entity.supplierevaluationline.evaluation", "zh-HK", "评价表主表_hk", "评价表主表"),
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
        cultureLine.ResourceGroup = "Complaint";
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
