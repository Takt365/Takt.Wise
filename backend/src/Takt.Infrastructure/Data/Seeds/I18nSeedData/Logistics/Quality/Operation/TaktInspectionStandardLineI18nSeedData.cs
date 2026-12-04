// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktInspectionStandardLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktInspectionStandardLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktInspectionStandardLine 实体国际化翻译种子（键前缀 entity.inspectionstandardline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktInspectionStandardLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktInspectionStandardLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 inspectionstandardline 实体翻译...", tenantCode);

        foreach (var item in GetInspectionStandardLineTranslations())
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

        TaktLogger.Information("TaktInspectionStandardLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktInspectionStandardLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.inspectionstandardline._self / entity.inspectionstandardline.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetInspectionStandardLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.inspectionstandardline._self
            new CultureLineSeedItem("entity.inspectionstandardline._self", "en-US", "Inspection Standard Line Information_us", "实体名称"),
            // entity.inspectionstandardline._self
            new CultureLineSeedItem("entity.inspectionstandardline._self", "ja-JP", "检验标准明细信息_jp", "实体名称"),
            // entity.inspectionstandardline._self
            new CultureLineSeedItem("entity.inspectionstandardline._self", "zh-CN", "检验标准明细信息", "实体名称"),
            // entity.inspectionstandardline._self
            new CultureLineSeedItem("entity.inspectionstandardline._self", "zh-HK", "检验标准明细信息_hk", "实体名称"),

            // entity.inspectionstandardline.inspectionstandardheaderid
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionstandardheaderid", "en-US", "检验标准ID_us", "检验标准 ID（选项 TaktInspectionStandardHeaders/options；DictValue=Id）"),
            // entity.inspectionstandardline.inspectionstandardheaderid
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionstandardheaderid", "ja-JP", "检验标准ID_jp", "检验标准 ID（选项 TaktInspectionStandardHeaders/options；DictValue=Id）"),
            // entity.inspectionstandardline.inspectionstandardheaderid
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionstandardheaderid", "zh-CN", "检验标准ID", "检验标准 ID（选项 TaktInspectionStandardHeaders/options；DictValue=Id）"),
            // entity.inspectionstandardline.inspectionstandardheaderid
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionstandardheaderid", "zh-HK", "检验标准ID_hk", "检验标准 ID（选项 TaktInspectionStandardHeaders/options；DictValue=Id）"),

            // entity.inspectionstandardline.linenumber
            new CultureLineSeedItem("entity.inspectionstandardline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.inspectionstandardline.linenumber
            new CultureLineSeedItem("entity.inspectionstandardline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.inspectionstandardline.linenumber
            new CultureLineSeedItem("entity.inspectionstandardline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.inspectionstandardline.linenumber
            new CultureLineSeedItem("entity.inspectionstandardline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.inspectionstandardline.itemcode
            new CultureLineSeedItem("entity.inspectionstandardline.itemcode", "en-US", "检验项目编码_us", "检验项目编码（前端表单选择编码规则后自动通过 TaktNumbering 检验项目编码规则生成并展示，非手输；单据类型菜单：检验标准）"),
            // entity.inspectionstandardline.itemcode
            new CultureLineSeedItem("entity.inspectionstandardline.itemcode", "ja-JP", "检验项目编码_jp", "检验项目编码（前端表单选择编码规则后自动通过 TaktNumbering 检验项目编码规则生成并展示，非手输；单据类型菜单：检验标准）"),
            // entity.inspectionstandardline.itemcode
            new CultureLineSeedItem("entity.inspectionstandardline.itemcode", "zh-CN", "检验项目编码", "检验项目编码（前端表单选择编码规则后自动通过 TaktNumbering 检验项目编码规则生成并展示，非手输；单据类型菜单：检验标准）"),
            // entity.inspectionstandardline.itemcode
            new CultureLineSeedItem("entity.inspectionstandardline.itemcode", "zh-HK", "检验项目编码_hk", "检验项目编码（前端表单选择编码规则后自动通过 TaktNumbering 检验项目编码规则生成并展示，非手输；单据类型菜单：检验标准）"),

            // entity.inspectionstandardline.itemname
            new CultureLineSeedItem("entity.inspectionstandardline.itemname", "en-US", "检验项目名称_us", "检验项目名称"),
            // entity.inspectionstandardline.itemname
            new CultureLineSeedItem("entity.inspectionstandardline.itemname", "ja-JP", "检验项目名称_jp", "检验项目名称"),
            // entity.inspectionstandardline.itemname
            new CultureLineSeedItem("entity.inspectionstandardline.itemname", "zh-CN", "检验项目名称", "检验项目名称"),
            // entity.inspectionstandardline.itemname
            new CultureLineSeedItem("entity.inspectionstandardline.itemname", "zh-HK", "检验项目名称_hk", "检验项目名称"),

            // entity.inspectionstandardline.itemtype
            new CultureLineSeedItem("entity.inspectionstandardline.itemtype", "en-US", "检验项目类型_us", "检验项目类型（字典 logistics_quality_inspection_item_type）"),
            // entity.inspectionstandardline.itemtype
            new CultureLineSeedItem("entity.inspectionstandardline.itemtype", "ja-JP", "检验项目类型_jp", "检验项目类型（字典 logistics_quality_inspection_item_type）"),
            // entity.inspectionstandardline.itemtype
            new CultureLineSeedItem("entity.inspectionstandardline.itemtype", "zh-CN", "检验项目类型", "检验项目类型（字典 logistics_quality_inspection_item_type）"),
            // entity.inspectionstandardline.itemtype
            new CultureLineSeedItem("entity.inspectionstandardline.itemtype", "zh-HK", "检验项目类型_hk", "检验项目类型（字典 logistics_quality_inspection_item_type）"),

            // entity.inspectionstandardline.defectlevel
            new CultureLineSeedItem("entity.inspectionstandardline.defectlevel", "en-US", "缺点等级_us", "缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）"),
            // entity.inspectionstandardline.defectlevel
            new CultureLineSeedItem("entity.inspectionstandardline.defectlevel", "ja-JP", "缺点等级_jp", "缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）"),
            // entity.inspectionstandardline.defectlevel
            new CultureLineSeedItem("entity.inspectionstandardline.defectlevel", "zh-CN", "缺点等级", "缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）"),
            // entity.inspectionstandardline.defectlevel
            new CultureLineSeedItem("entity.inspectionstandardline.defectlevel", "zh-HK", "缺点等级_hk", "缺点等级（字典 logistics_quality_defect_severity_code；CR/MA/MI）"),

            // entity.inspectionstandardline.inspectionmode
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmode", "en-US", "检验方式_us", "检验方式（字典 logistics_quality_inspection_mode）"),
            // entity.inspectionstandardline.inspectionmode
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmode", "ja-JP", "检验方式_jp", "检验方式（字典 logistics_quality_inspection_mode）"),
            // entity.inspectionstandardline.inspectionmode
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmode", "zh-CN", "检验方式", "检验方式（字典 logistics_quality_inspection_mode）"),
            // entity.inspectionstandardline.inspectionmode
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmode", "zh-HK", "检验方式_hk", "检验方式（字典 logistics_quality_inspection_mode）"),

            // entity.inspectionstandardline.standardvalue
            new CultureLineSeedItem("entity.inspectionstandardline.standardvalue", "en-US", "检验标准值_us", "检验标准值"),
            // entity.inspectionstandardline.standardvalue
            new CultureLineSeedItem("entity.inspectionstandardline.standardvalue", "ja-JP", "检验标准值_jp", "检验标准值"),
            // entity.inspectionstandardline.standardvalue
            new CultureLineSeedItem("entity.inspectionstandardline.standardvalue", "zh-CN", "检验标准值", "检验标准值"),
            // entity.inspectionstandardline.standardvalue
            new CultureLineSeedItem("entity.inspectionstandardline.standardvalue", "zh-HK", "检验标准值_hk", "检验标准值"),

            // entity.inspectionstandardline.upperlimit
            new CultureLineSeedItem("entity.inspectionstandardline.upperlimit", "en-US", "检验上限值_us", "检验上限值"),
            // entity.inspectionstandardline.upperlimit
            new CultureLineSeedItem("entity.inspectionstandardline.upperlimit", "ja-JP", "检验上限值_jp", "检验上限值"),
            // entity.inspectionstandardline.upperlimit
            new CultureLineSeedItem("entity.inspectionstandardline.upperlimit", "zh-CN", "检验上限值", "检验上限值"),
            // entity.inspectionstandardline.upperlimit
            new CultureLineSeedItem("entity.inspectionstandardline.upperlimit", "zh-HK", "检验上限值_hk", "检验上限值"),

            // entity.inspectionstandardline.lowerlimit
            new CultureLineSeedItem("entity.inspectionstandardline.lowerlimit", "en-US", "检验下限值_us", "检验下限值"),
            // entity.inspectionstandardline.lowerlimit
            new CultureLineSeedItem("entity.inspectionstandardline.lowerlimit", "ja-JP", "检验下限值_jp", "检验下限值"),
            // entity.inspectionstandardline.lowerlimit
            new CultureLineSeedItem("entity.inspectionstandardline.lowerlimit", "zh-CN", "检验下限值", "检验下限值"),
            // entity.inspectionstandardline.lowerlimit
            new CultureLineSeedItem("entity.inspectionstandardline.lowerlimit", "zh-HK", "检验下限值_hk", "检验下限值"),

            // entity.inspectionstandardline.inspectiontool
            new CultureLineSeedItem("entity.inspectionstandardline.inspectiontool", "en-US", "检验工具_us", "检验工具（手输名称）"),
            // entity.inspectionstandardline.inspectiontool
            new CultureLineSeedItem("entity.inspectionstandardline.inspectiontool", "ja-JP", "检验工具_jp", "检验工具（手输名称）"),
            // entity.inspectionstandardline.inspectiontool
            new CultureLineSeedItem("entity.inspectionstandardline.inspectiontool", "zh-CN", "检验工具", "检验工具（手输名称）"),
            // entity.inspectionstandardline.inspectiontool
            new CultureLineSeedItem("entity.inspectionstandardline.inspectiontool", "zh-HK", "检验工具_hk", "检验工具（手输名称）"),

            // entity.inspectionstandardline.inspectionmethoddescription
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmethoddescription", "en-US", "检验方法说明_us", "检验方法说明"),
            // entity.inspectionstandardline.inspectionmethoddescription
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmethoddescription", "ja-JP", "检验方法说明_jp", "检验方法说明"),
            // entity.inspectionstandardline.inspectionmethoddescription
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmethoddescription", "zh-CN", "检验方法说明", "检验方法说明"),
            // entity.inspectionstandardline.inspectionmethoddescription
            new CultureLineSeedItem("entity.inspectionstandardline.inspectionmethoddescription", "zh-HK", "检验方法说明_hk", "检验方法说明"),

            // entity.inspectionstandardline.acceptancecriteria
            new CultureLineSeedItem("entity.inspectionstandardline.acceptancecriteria", "en-US", "接收标准(AC值)_us", "接收标准（AC值）"),
            // entity.inspectionstandardline.acceptancecriteria
            new CultureLineSeedItem("entity.inspectionstandardline.acceptancecriteria", "ja-JP", "接收标准(AC值)_jp", "接收标准（AC值）"),
            // entity.inspectionstandardline.acceptancecriteria
            new CultureLineSeedItem("entity.inspectionstandardline.acceptancecriteria", "zh-CN", "接收标准(AC值)", "接收标准（AC值）"),
            // entity.inspectionstandardline.acceptancecriteria
            new CultureLineSeedItem("entity.inspectionstandardline.acceptancecriteria", "zh-HK", "接收标准(AC值)_hk", "接收标准（AC值）"),

            // entity.inspectionstandardline.rejectioncriteria
            new CultureLineSeedItem("entity.inspectionstandardline.rejectioncriteria", "en-US", "拒收标准(RE值)_us", "拒收标准（RE值）"),
            // entity.inspectionstandardline.rejectioncriteria
            new CultureLineSeedItem("entity.inspectionstandardline.rejectioncriteria", "ja-JP", "拒收标准(RE值)_jp", "拒收标准（RE值）"),
            // entity.inspectionstandardline.rejectioncriteria
            new CultureLineSeedItem("entity.inspectionstandardline.rejectioncriteria", "zh-CN", "拒收标准(RE值)", "拒收标准（RE值）"),
            // entity.inspectionstandardline.rejectioncriteria
            new CultureLineSeedItem("entity.inspectionstandardline.rejectioncriteria", "zh-HK", "拒收标准(RE值)_hk", "拒收标准（RE值）"),

            // entity.inspectionstandardline.isqualifiedbasis
            new CultureLineSeedItem("entity.inspectionstandardline.isqualifiedbasis", "en-US", "是否合格判定项目_us", "是否合格判定项目（字典 sys_yes_no）"),
            // entity.inspectionstandardline.isqualifiedbasis
            new CultureLineSeedItem("entity.inspectionstandardline.isqualifiedbasis", "ja-JP", "是否合格判定项目_jp", "是否合格判定项目（字典 sys_yes_no）"),
            // entity.inspectionstandardline.isqualifiedbasis
            new CultureLineSeedItem("entity.inspectionstandardline.isqualifiedbasis", "zh-CN", "是否合格判定项目", "是否合格判定项目（字典 sys_yes_no）"),
            // entity.inspectionstandardline.isqualifiedbasis
            new CultureLineSeedItem("entity.inspectionstandardline.isqualifiedbasis", "zh-HK", "是否合格判定项目_hk", "是否合格判定项目（字典 sys_yes_no）"),

            // entity.inspectionstandardline.isobsolete
            new CultureLineSeedItem("entity.inspectionstandardline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.inspectionstandardline.isobsolete
            new CultureLineSeedItem("entity.inspectionstandardline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.inspectionstandardline.isobsolete
            new CultureLineSeedItem("entity.inspectionstandardline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.inspectionstandardline.isobsolete
            new CultureLineSeedItem("entity.inspectionstandardline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.inspectionstandardline.standard
            new CultureLineSeedItem("entity.inspectionstandardline.standard", "en-US", "检验标准_us", "检验标准（主表）"),
            // entity.inspectionstandardline.standard
            new CultureLineSeedItem("entity.inspectionstandardline.standard", "ja-JP", "检验标准_jp", "检验标准（主表）"),
            // entity.inspectionstandardline.standard
            new CultureLineSeedItem("entity.inspectionstandardline.standard", "zh-CN", "检验标准", "检验标准（主表）"),
            // entity.inspectionstandardline.standard
            new CultureLineSeedItem("entity.inspectionstandardline.standard", "zh-HK", "检验标准_hk", "检验标准（主表）"),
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
