// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost
// 文件名称：TaktQualityIssueAssyReworkI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktQualityIssueAssyRework 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Cost;

/// <summary>
/// TaktQualityIssueAssyRework 实体国际化翻译种子（键前缀 entity.qualityissueassyrework.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktQualityIssueAssyReworkI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktQualityIssueAssyRework 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 qualityissueassyrework 实体翻译...", tenantCode);

        foreach (var item in GetQualityIssueAssyReworkTranslations())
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

        TaktLogger.Information("TaktQualityIssueAssyRework 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktQualityIssueAssyRework 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.qualityissueassyrework._self / entity.qualityissueassyrework.{{field}}；ResourceGroup=Cost；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetQualityIssueAssyReworkTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.qualityissueassyrework._self
            new CultureLineSeedItem("entity.qualityissueassyrework._self", "en-US", "Quality Issue Assy Rework Information_us", "实体名称"),
            // entity.qualityissueassyrework._self
            new CultureLineSeedItem("entity.qualityissueassyrework._self", "ja-JP", "品质问题应对明细 - 组装不良改修应对信息_jp", "实体名称"),
            // entity.qualityissueassyrework._self
            new CultureLineSeedItem("entity.qualityissueassyrework._self", "zh-CN", "品质问题应对明细 - 组装不良改修应对信息", "实体名称"),
            // entity.qualityissueassyrework._self
            new CultureLineSeedItem("entity.qualityissueassyrework._self", "zh-HK", "品质问题应对明细 - 组装不良改修应对信息_hk", "实体名称"),

            // entity.qualityissueassyrework.qualityissueheaderid
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissueheaderid", "en-US", "品质问题主表ID_us", "品质问题主表 ID（选项 TaktQualityIssueHeaders/options；DictValue=Id）"),
            // entity.qualityissueassyrework.qualityissueheaderid
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissueheaderid", "ja-JP", "品质问题主表ID_jp", "品质问题主表 ID（选项 TaktQualityIssueHeaders/options；DictValue=Id）"),
            // entity.qualityissueassyrework.qualityissueheaderid
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissueheaderid", "zh-CN", "品质问题主表ID", "品质问题主表 ID（选项 TaktQualityIssueHeaders/options；DictValue=Id）"),
            // entity.qualityissueassyrework.qualityissueheaderid
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissueheaderid", "zh-HK", "品质问题主表ID_hk", "品质问题主表 ID（选项 TaktQualityIssueHeaders/options；DictValue=Id）"),

            // entity.qualityissueassyrework.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissuecode", "en-US", "品质问题编码_us", "品质问题编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.qualityissueassyrework.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissuecode", "ja-JP", "品质问题编码_jp", "品质问题编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.qualityissueassyrework.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissuecode", "zh-CN", "品质问题编码", "品质问题编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.qualityissueassyrework.qualityissuecode
            new CultureLineSeedItem("entity.qualityissueassyrework.qualityissuecode", "zh-HK", "品质问题编码_hk", "品质问题编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.qualityissueassyrework.linenumber
            new CultureLineSeedItem("entity.qualityissueassyrework.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.qualityissueassyrework.linenumber
            new CultureLineSeedItem("entity.qualityissueassyrework.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.qualityissueassyrework.linenumber
            new CultureLineSeedItem("entity.qualityissueassyrework.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.qualityissueassyrework.linenumber
            new CultureLineSeedItem("entity.qualityissueassyrework.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.qualityissueassyrework.assydefectparts
            new CultureLineSeedItem("entity.qualityissueassyrework.assydefectparts", "en-US", "组装不良内容_us", "组装不良内容(Parts/Components)"),
            // entity.qualityissueassyrework.assydefectparts
            new CultureLineSeedItem("entity.qualityissueassyrework.assydefectparts", "ja-JP", "组装不良内容_jp", "组装不良内容(Parts/Components)"),
            // entity.qualityissueassyrework.assydefectparts
            new CultureLineSeedItem("entity.qualityissueassyrework.assydefectparts", "zh-CN", "组装不良内容", "组装不良内容(Parts/Components)"),
            // entity.qualityissueassyrework.assydefectparts
            new CultureLineSeedItem("entity.qualityissueassyrework.assydefectparts", "zh-HK", "组装不良内容_hk", "组装不良内容(Parts/Components)"),

            // entity.qualityissueassyrework.assyreworkcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworkcost", "en-US", "组装选别改修费用_us", "组装选别・改修费用(元)"),
            // entity.qualityissueassyrework.assyreworkcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworkcost", "ja-JP", "组装选别改修费用_jp", "组装选别・改修费用(元)"),
            // entity.qualityissueassyrework.assyreworkcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworkcost", "zh-CN", "组装选别改修费用", "组装选别・改修费用(元)"),
            // entity.qualityissueassyrework.assyreworkcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworkcost", "zh-HK", "组装选别改修费用_hk", "组装选别・改修费用(元)"),

            // entity.qualityissueassyrework.assyreworktimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworktimeminutes", "en-US", "组装选别改修时间_us", "组装选别・改修时间(分钟)"),
            // entity.qualityissueassyrework.assyreworktimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworktimeminutes", "ja-JP", "组装选别改修时间_jp", "组装选别・改修时间(分钟)"),
            // entity.qualityissueassyrework.assyreworktimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworktimeminutes", "zh-CN", "组装选别改修时间", "组装选别・改修时间(分钟)"),
            // entity.qualityissueassyrework.assyreworktimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworktimeminutes", "zh-HK", "组装选别改修时间_hk", "组装选别・改修时间(分钟)"),

            // entity.qualityissueassyrework.assyreinspectiontimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreinspectiontimeminutes", "en-US", "组装再检查时间_us", "组装再检查时间(分钟)"),
            // entity.qualityissueassyrework.assyreinspectiontimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreinspectiontimeminutes", "ja-JP", "组装再检查时间_jp", "组装再检查时间(分钟)"),
            // entity.qualityissueassyrework.assyreinspectiontimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreinspectiontimeminutes", "zh-CN", "组装再检查时间", "组装再检查时间(分钟)"),
            // entity.qualityissueassyrework.assyreinspectiontimeminutes
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreinspectiontimeminutes", "zh-HK", "组装再检查时间_hk", "组装再检查时间(分钟)"),

            // entity.qualityissueassyrework.assytravelcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assytravelcost", "en-US", "组装交通费旅费_us", "组装交通费、旅费(元)"),
            // entity.qualityissueassyrework.assytravelcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assytravelcost", "ja-JP", "组装交通费旅费_jp", "组装交通费、旅费(元)"),
            // entity.qualityissueassyrework.assytravelcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assytravelcost", "zh-CN", "组装交通费旅费", "组装交通费、旅费(元)"),
            // entity.qualityissueassyrework.assytravelcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assytravelcost", "zh-HK", "组装交通费旅费_hk", "组装交通费、旅费(元)"),

            // entity.qualityissueassyrework.assywarehousecost
            new CultureLineSeedItem("entity.qualityissueassyrework.assywarehousecost", "en-US", "组装仓库管理费_us", "组装仓库管理费(元)"),
            // entity.qualityissueassyrework.assywarehousecost
            new CultureLineSeedItem("entity.qualityissueassyrework.assywarehousecost", "ja-JP", "组装仓库管理费_jp", "组装仓库管理费(元)"),
            // entity.qualityissueassyrework.assywarehousecost
            new CultureLineSeedItem("entity.qualityissueassyrework.assywarehousecost", "zh-CN", "组装仓库管理费", "组装仓库管理费(元)"),
            // entity.qualityissueassyrework.assywarehousecost
            new CultureLineSeedItem("entity.qualityissueassyrework.assywarehousecost", "zh-HK", "组装仓库管理费_hk", "组装仓库管理费(元)"),

            // entity.qualityissueassyrework.assyotherexpenses
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses", "en-US", "组装选别改修其他费用_us", "组装选别・改修其他费用(元)"),
            // entity.qualityissueassyrework.assyotherexpenses
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses", "ja-JP", "组装选别改修其他费用_jp", "组装选别・改修其他费用(元)"),
            // entity.qualityissueassyrework.assyotherexpenses
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses", "zh-CN", "组装选别改修其他费用", "组装选别・改修其他费用(元)"),
            // entity.qualityissueassyrework.assyotherexpenses
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses", "zh-HK", "组装选别改修其他费用_hk", "组装选别・改修其他费用(元)"),

            // entity.qualityissueassyrework.assyreworknote
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworknote", "en-US", "组装选别改修备注_us", "组装选别・改修备注"),
            // entity.qualityissueassyrework.assyreworknote
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworknote", "ja-JP", "组装选别改修备注_jp", "组装选别・改修备注"),
            // entity.qualityissueassyrework.assyreworknote
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworknote", "zh-CN", "组装选别改修备注", "组装选别・改修备注"),
            // entity.qualityissueassyrework.assyreworknote
            new CultureLineSeedItem("entity.qualityissueassyrework.assyreworknote", "zh-HK", "组装选别改修备注_hk", "组装选别・改修备注"),

            // entity.qualityissueassyrework.assyscrapcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyscrapcost", "en-US", "组装向顾客费用请求_us", "组装向顾客的费用请求(元)"),
            // entity.qualityissueassyrework.assyscrapcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyscrapcost", "ja-JP", "组装向顾客费用请求_jp", "组装向顾客的费用请求(元)"),
            // entity.qualityissueassyrework.assyscrapcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyscrapcost", "zh-CN", "组装向顾客费用请求", "组装向顾客的费用请求(元)"),
            // entity.qualityissueassyrework.assyscrapcost
            new CultureLineSeedItem("entity.qualityissueassyrework.assyscrapcost", "zh-HK", "组装向顾客费用请求_hk", "组装向顾客的费用请求(元)"),

            // entity.qualityissueassyrework.assycustomername1
            new CultureLineSeedItem("entity.qualityissueassyrework.assycustomername1", "en-US", "组装顾客名1_us", "组装顾客名"),
            // entity.qualityissueassyrework.assycustomername1
            new CultureLineSeedItem("entity.qualityissueassyrework.assycustomername1", "ja-JP", "组装顾客名1_jp", "组装顾客名"),
            // entity.qualityissueassyrework.assycustomername1
            new CultureLineSeedItem("entity.qualityissueassyrework.assycustomername1", "zh-CN", "组装顾客名1", "组装顾客名"),
            // entity.qualityissueassyrework.assycustomername1
            new CultureLineSeedItem("entity.qualityissueassyrework.assycustomername1", "zh-HK", "组装顾客名1_hk", "组装顾客名"),

            // entity.qualityissueassyrework.assydebitnotecode
            new CultureLineSeedItem("entity.qualityissueassyrework.assydebitnotecode", "en-US", "组装 Debit Note No_us", "组装 Debit Note No"),
            // entity.qualityissueassyrework.assydebitnotecode
            new CultureLineSeedItem("entity.qualityissueassyrework.assydebitnotecode", "ja-JP", "组装 Debit Note No_jp", "组装 Debit Note No"),
            // entity.qualityissueassyrework.assydebitnotecode
            new CultureLineSeedItem("entity.qualityissueassyrework.assydebitnotecode", "zh-CN", "组装 Debit Note No", "组装 Debit Note No"),
            // entity.qualityissueassyrework.assydebitnotecode
            new CultureLineSeedItem("entity.qualityissueassyrework.assydebitnotecode", "zh-HK", "组装 Debit Note No_hk", "组装 Debit Note No"),

            // entity.qualityissueassyrework.assyotherexpenses2
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses2", "en-US", "组装其他费用_us", "组装其他费用(元)"),
            // entity.qualityissueassyrework.assyotherexpenses2
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses2", "ja-JP", "组装其他费用_jp", "组装其他费用(元)"),
            // entity.qualityissueassyrework.assyotherexpenses2
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses2", "zh-CN", "组装其他费用", "组装其他费用(元)"),
            // entity.qualityissueassyrework.assyotherexpenses2
            new CultureLineSeedItem("entity.qualityissueassyrework.assyotherexpenses2", "zh-HK", "组装其他费用_hk", "组装其他费用(元)"),

            // entity.qualityissueassyrework.assynote
            new CultureLineSeedItem("entity.qualityissueassyrework.assynote", "en-US", "组装备注_us", "组装备注"),
            // entity.qualityissueassyrework.assynote
            new CultureLineSeedItem("entity.qualityissueassyrework.assynote", "ja-JP", "组装备注_jp", "组装备注"),
            // entity.qualityissueassyrework.assynote
            new CultureLineSeedItem("entity.qualityissueassyrework.assynote", "zh-CN", "组装备注", "组装备注"),
            // entity.qualityissueassyrework.assynote
            new CultureLineSeedItem("entity.qualityissueassyrework.assynote", "zh-HK", "组装备注_hk", "组装备注"),

            // entity.qualityissueassyrework.responsegroupcode
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupcode", "en-US", "对应组编码_us", "对应组编码（选项 TaktCostGroups/options?costGroupCategory=3；DictValue=CostGroupCode）"),
            // entity.qualityissueassyrework.responsegroupcode
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupcode", "ja-JP", "对应组编码_jp", "对应组编码（选项 TaktCostGroups/options?costGroupCategory=3；DictValue=CostGroupCode）"),
            // entity.qualityissueassyrework.responsegroupcode
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupcode", "zh-CN", "对应组编码", "对应组编码（选项 TaktCostGroups/options?costGroupCategory=3；DictValue=CostGroupCode）"),
            // entity.qualityissueassyrework.responsegroupcode
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupcode", "zh-HK", "对应组编码_hk", "对应组编码（选项 TaktCostGroups/options?costGroupCategory=3；DictValue=CostGroupCode）"),

            // entity.qualityissueassyrework.responsegroupname
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupname", "en-US", "对应组名称_us", "对应组名称（冗余：按 ResponseGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityissueassyrework.responsegroupname
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupname", "ja-JP", "对应组名称_jp", "对应组名称（冗余：按 ResponseGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityissueassyrework.responsegroupname
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupname", "zh-CN", "对应组名称", "对应组名称（冗余：按 ResponseGroupCode 取 TaktCostGroups.CostGroupName 联动）"),
            // entity.qualityissueassyrework.responsegroupname
            new CultureLineSeedItem("entity.qualityissueassyrework.responsegroupname", "zh-HK", "对应组名称_hk", "对应组名称（冗余：按 ResponseGroupCode 取 TaktCostGroups.CostGroupName 联动）"),

            // entity.qualityissueassyrework.isobsolete
            new CultureLineSeedItem("entity.qualityissueassyrework.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityissueassyrework.isobsolete
            new CultureLineSeedItem("entity.qualityissueassyrework.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityissueassyrework.isobsolete
            new CultureLineSeedItem("entity.qualityissueassyrework.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.qualityissueassyrework.isobsolete
            new CultureLineSeedItem("entity.qualityissueassyrework.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.qualityissueassyrework.issue
            new CultureLineSeedItem("entity.qualityissueassyrework.issue", "en-US", "品质问题主表_us", "品质问题主表(导航属性)"),
            // entity.qualityissueassyrework.issue
            new CultureLineSeedItem("entity.qualityissueassyrework.issue", "ja-JP", "品质问题主表_jp", "品质问题主表(导航属性)"),
            // entity.qualityissueassyrework.issue
            new CultureLineSeedItem("entity.qualityissueassyrework.issue", "zh-CN", "品质问题主表", "品质问题主表(导航属性)"),
            // entity.qualityissueassyrework.issue
            new CultureLineSeedItem("entity.qualityissueassyrework.issue", "zh-HK", "品质问题主表_hk", "品质问题主表(导航属性)"),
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
        cultureLine.ResourceGroup = "Cost";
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
