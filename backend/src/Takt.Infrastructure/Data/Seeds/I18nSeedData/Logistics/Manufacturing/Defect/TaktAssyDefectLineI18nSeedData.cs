// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect
// 文件名称：TaktAssyDefectLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktAssyDefectLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect;

/// <summary>
/// TaktAssyDefectLine 实体国际化翻译种子（键前缀 entity.assydefectline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktAssyDefectLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktAssyDefectLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 assydefectline 实体翻译...", tenantCode);

        foreach (var item in GetAssyDefectLineTranslations())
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

        TaktLogger.Information("TaktAssyDefectLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktAssyDefectLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.assydefectline._self / entity.assydefectline.{{field}}；ResourceGroup=Defect；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetAssyDefectLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.assydefectline._self
            new CultureLineSeedItem("entity.assydefectline._self", "en-US", "Assy Defect Line Information_us", "实体名称"),
            // entity.assydefectline._self
            new CultureLineSeedItem("entity.assydefectline._self", "ja-JP", "组立不良明细信息_jp", "实体名称"),
            // entity.assydefectline._self
            new CultureLineSeedItem("entity.assydefectline._self", "zh-CN", "组立不良明细信息", "实体名称"),
            // entity.assydefectline._self
            new CultureLineSeedItem("entity.assydefectline._self", "zh-HK", "组立不良明细信息_hk", "实体名称"),

            // entity.assydefectline.assydefectheaderid
            new CultureLineSeedItem("entity.assydefectline.assydefectheaderid", "en-US", "组立不良ID_us", "组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.assydefectline.assydefectheaderid
            new CultureLineSeedItem("entity.assydefectline.assydefectheaderid", "ja-JP", "组立不良ID_jp", "组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.assydefectline.assydefectheaderid
            new CultureLineSeedItem("entity.assydefectline.assydefectheaderid", "zh-CN", "组立不良ID", "组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.assydefectline.assydefectheaderid
            new CultureLineSeedItem("entity.assydefectline.assydefectheaderid", "zh-HK", "组立不良ID_hk", "组立不良日报ID（主表主键,序列化为string以避免Javascript精度问题）"),

            // entity.assydefectline.prodordercode
            new CultureLineSeedItem("entity.assydefectline.prodordercode", "en-US", "工单号_us", "工单号（冗余字段,便于查询）"),
            // entity.assydefectline.prodordercode
            new CultureLineSeedItem("entity.assydefectline.prodordercode", "ja-JP", "工单号_jp", "工单号（冗余字段,便于查询）"),
            // entity.assydefectline.prodordercode
            new CultureLineSeedItem("entity.assydefectline.prodordercode", "zh-CN", "工单号", "工单号（冗余字段,便于查询）"),
            // entity.assydefectline.prodordercode
            new CultureLineSeedItem("entity.assydefectline.prodordercode", "zh-HK", "工单号_hk", "工单号（冗余字段,便于查询）"),

            // entity.assydefectline.prodactualqty
            new CultureLineSeedItem("entity.assydefectline.prodactualqty", "en-US", "生实实绩_us", "生实实绩（冗余字段,便于统计/查询）"),
            // entity.assydefectline.prodactualqty
            new CultureLineSeedItem("entity.assydefectline.prodactualqty", "ja-JP", "生实实绩_jp", "生实实绩（冗余字段,便于统计/查询）"),
            // entity.assydefectline.prodactualqty
            new CultureLineSeedItem("entity.assydefectline.prodactualqty", "zh-CN", "生实实绩", "生实实绩（冗余字段,便于统计/查询）"),
            // entity.assydefectline.prodactualqty
            new CultureLineSeedItem("entity.assydefectline.prodactualqty", "zh-HK", "生实实绩_hk", "生实实绩（冗余字段,便于统计/查询）"),

            // entity.assydefectline.goodquantity
            new CultureLineSeedItem("entity.assydefectline.goodquantity", "en-US", "无不良数量_us", "无不良数量（冗余字段,便于统计/查询）"),
            // entity.assydefectline.goodquantity
            new CultureLineSeedItem("entity.assydefectline.goodquantity", "ja-JP", "无不良数量_jp", "无不良数量（冗余字段,便于统计/查询）"),
            // entity.assydefectline.goodquantity
            new CultureLineSeedItem("entity.assydefectline.goodquantity", "zh-CN", "无不良数量", "无不良数量（冗余字段,便于统计/查询）"),
            // entity.assydefectline.goodquantity
            new CultureLineSeedItem("entity.assydefectline.goodquantity", "zh-HK", "无不良数量_hk", "无不良数量（冗余字段,便于统计/查询）"),

            // entity.assydefectline.linenumber
            new CultureLineSeedItem("entity.assydefectline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.assydefectline.linenumber
            new CultureLineSeedItem("entity.assydefectline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.assydefectline.linenumber
            new CultureLineSeedItem("entity.assydefectline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.assydefectline.linenumber
            new CultureLineSeedItem("entity.assydefectline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.assydefectline.defectcategory
            new CultureLineSeedItem("entity.assydefectline.defectcategory", "en-US", "不良区分_us", "不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）"),
            // entity.assydefectline.defectcategory
            new CultureLineSeedItem("entity.assydefectline.defectcategory", "ja-JP", "不良区分_jp", "不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）"),
            // entity.assydefectline.defectcategory
            new CultureLineSeedItem("entity.assydefectline.defectcategory", "zh-CN", "不良区分", "不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）"),
            // entity.assydefectline.defectcategory
            new CultureLineSeedItem("entity.assydefectline.defectcategory", "zh-HK", "不良区分_hk", "不良区分（字典 logistics_manufacturing_defect_category；存 DictValue）"),

            // entity.assydefectline.defectqty
            new CultureLineSeedItem("entity.assydefectline.defectqty", "en-US", "不良数量_us", "不良数量"),
            // entity.assydefectline.defectqty
            new CultureLineSeedItem("entity.assydefectline.defectqty", "ja-JP", "不良数量_jp", "不良数量"),
            // entity.assydefectline.defectqty
            new CultureLineSeedItem("entity.assydefectline.defectqty", "zh-CN", "不良数量", "不良数量"),
            // entity.assydefectline.defectqty
            new CultureLineSeedItem("entity.assydefectline.defectqty", "zh-HK", "不良数量_hk", "不良数量"),

            // entity.assydefectline.cumulativedefectqty
            new CultureLineSeedItem("entity.assydefectline.cumulativedefectqty", "en-US", "累计不良_us", "累计不良"),
            // entity.assydefectline.cumulativedefectqty
            new CultureLineSeedItem("entity.assydefectline.cumulativedefectqty", "ja-JP", "累计不良_jp", "累计不良"),
            // entity.assydefectline.cumulativedefectqty
            new CultureLineSeedItem("entity.assydefectline.cumulativedefectqty", "zh-CN", "累计不良", "累计不良"),
            // entity.assydefectline.cumulativedefectqty
            new CultureLineSeedItem("entity.assydefectline.cumulativedefectqty", "zh-HK", "累计不良_hk", "累计不良"),

            // entity.assydefectline.randomcardcode
            new CultureLineSeedItem("entity.assydefectline.randomcardcode", "en-US", "随机卡号_us", "随机卡号"),
            // entity.assydefectline.randomcardcode
            new CultureLineSeedItem("entity.assydefectline.randomcardcode", "ja-JP", "随机卡号_jp", "随机卡号"),
            // entity.assydefectline.randomcardcode
            new CultureLineSeedItem("entity.assydefectline.randomcardcode", "zh-CN", "随机卡号", "随机卡号"),
            // entity.assydefectline.randomcardcode
            new CultureLineSeedItem("entity.assydefectline.randomcardcode", "zh-HK", "随机卡号_hk", "随机卡号"),

            // entity.assydefectline.occurrenceengineering
            new CultureLineSeedItem("entity.assydefectline.occurrenceengineering", "en-US", "发生工程_us", "发生工程"),
            // entity.assydefectline.occurrenceengineering
            new CultureLineSeedItem("entity.assydefectline.occurrenceengineering", "ja-JP", "发生工程_jp", "发生工程"),
            // entity.assydefectline.occurrenceengineering
            new CultureLineSeedItem("entity.assydefectline.occurrenceengineering", "zh-CN", "发生工程", "发生工程"),
            // entity.assydefectline.occurrenceengineering
            new CultureLineSeedItem("entity.assydefectline.occurrenceengineering", "zh-HK", "发生工程_hk", "发生工程"),

            // entity.assydefectline.teststep
            new CultureLineSeedItem("entity.assydefectline.teststep", "en-US", "测试步骤_us", "测试步骤"),
            // entity.assydefectline.teststep
            new CultureLineSeedItem("entity.assydefectline.teststep", "ja-JP", "测试步骤_jp", "测试步骤"),
            // entity.assydefectline.teststep
            new CultureLineSeedItem("entity.assydefectline.teststep", "zh-CN", "测试步骤", "测试步骤"),
            // entity.assydefectline.teststep
            new CultureLineSeedItem("entity.assydefectline.teststep", "zh-HK", "测试步骤_hk", "测试步骤"),

            // entity.assydefectline.defectsymptom
            new CultureLineSeedItem("entity.assydefectline.defectsymptom", "en-US", "不良症状_us", "不良症状"),
            // entity.assydefectline.defectsymptom
            new CultureLineSeedItem("entity.assydefectline.defectsymptom", "ja-JP", "不良症状_jp", "不良症状"),
            // entity.assydefectline.defectsymptom
            new CultureLineSeedItem("entity.assydefectline.defectsymptom", "zh-CN", "不良症状", "不良症状"),
            // entity.assydefectline.defectsymptom
            new CultureLineSeedItem("entity.assydefectline.defectsymptom", "zh-HK", "不良症状_hk", "不良症状"),

            // entity.assydefectline.defectlocation
            new CultureLineSeedItem("entity.assydefectline.defectlocation", "en-US", "不良个所_us", "不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）"),
            // entity.assydefectline.defectlocation
            new CultureLineSeedItem("entity.assydefectline.defectlocation", "ja-JP", "不良个所_jp", "不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）"),
            // entity.assydefectline.defectlocation
            new CultureLineSeedItem("entity.assydefectline.defectlocation", "zh-CN", "不良个所", "不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）"),
            // entity.assydefectline.defectlocation
            new CultureLineSeedItem("entity.assydefectline.defectlocation", "zh-HK", "不良个所_hk", "不良个所（字典 logistics_manufacturing_assy_location_category；存 DictValue）"),

            // entity.assydefectline.defectreason
            new CultureLineSeedItem("entity.assydefectline.defectreason", "en-US", "不良原因_us", "不良原因"),
            // entity.assydefectline.defectreason
            new CultureLineSeedItem("entity.assydefectline.defectreason", "ja-JP", "不良原因_jp", "不良原因"),
            // entity.assydefectline.defectreason
            new CultureLineSeedItem("entity.assydefectline.defectreason", "zh-CN", "不良原因", "不良原因"),
            // entity.assydefectline.defectreason
            new CultureLineSeedItem("entity.assydefectline.defectreason", "zh-HK", "不良原因_hk", "不良原因"),

            // entity.assydefectline.repairoperatorid
            new CultureLineSeedItem("entity.assydefectline.repairoperatorid", "en-US", "修理员ID_us", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.assydefectline.repairoperatorid
            new CultureLineSeedItem("entity.assydefectline.repairoperatorid", "ja-JP", "修理员ID_jp", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.assydefectline.repairoperatorid
            new CultureLineSeedItem("entity.assydefectline.repairoperatorid", "zh-CN", "修理员ID", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.assydefectline.repairoperatorid
            new CultureLineSeedItem("entity.assydefectline.repairoperatorid", "zh-HK", "修理员ID_hk", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.assydefectline.repairoperatorname
            new CultureLineSeedItem("entity.assydefectline.repairoperatorname", "en-US", "修理员名称_us", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.assydefectline.repairoperatorname
            new CultureLineSeedItem("entity.assydefectline.repairoperatorname", "ja-JP", "修理员名称_jp", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.assydefectline.repairoperatorname
            new CultureLineSeedItem("entity.assydefectline.repairoperatorname", "zh-CN", "修理员名称", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.assydefectline.repairoperatorname
            new CultureLineSeedItem("entity.assydefectline.repairoperatorname", "zh-HK", "修理员名称_hk", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.assydefectline.isobsolete
            new CultureLineSeedItem("entity.assydefectline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.assydefectline.isobsolete
            new CultureLineSeedItem("entity.assydefectline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.assydefectline.isobsolete
            new CultureLineSeedItem("entity.assydefectline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.assydefectline.isobsolete
            new CultureLineSeedItem("entity.assydefectline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.assydefectline.assydefectheader
            new CultureLineSeedItem("entity.assydefectline.assydefectheader", "en-US", "组立不良日报_us", "组立不良日报（主表）"),
            // entity.assydefectline.assydefectheader
            new CultureLineSeedItem("entity.assydefectline.assydefectheader", "ja-JP", "组立不良日报_jp", "组立不良日报（主表）"),
            // entity.assydefectline.assydefectheader
            new CultureLineSeedItem("entity.assydefectline.assydefectheader", "zh-CN", "组立不良日报", "组立不良日报（主表）"),
            // entity.assydefectline.assydefectheader
            new CultureLineSeedItem("entity.assydefectline.assydefectheader", "zh-HK", "组立不良日报_hk", "组立不良日报（主表）"),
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
        cultureLine.ResourceGroup = "Defect";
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
