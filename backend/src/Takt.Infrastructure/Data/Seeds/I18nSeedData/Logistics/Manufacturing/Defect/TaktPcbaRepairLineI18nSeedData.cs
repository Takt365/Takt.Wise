// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect
// 文件名称：TaktPcbaRepairLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaRepairLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPcbaRepairLine 实体国际化翻译种子（键前缀 entity.pcbarepairline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaRepairLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaRepairLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbarepairline 实体翻译...", tenantCode);

        foreach (var item in GetPcbaRepairLineTranslations())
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

        TaktLogger.Information("TaktPcbaRepairLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaRepairLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbarepairline._self / entity.pcbarepairline.{{field}}；ResourceGroup=Defect；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaRepairLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbarepairline._self
            new CultureLineSeedItem("entity.pcbarepairline._self", "en-US", "Pcba Repair Line Information_us", "实体名称"),
            // entity.pcbarepairline._self
            new CultureLineSeedItem("entity.pcbarepairline._self", "ja-JP", "PCBA改修明细信息_jp", "实体名称"),
            // entity.pcbarepairline._self
            new CultureLineSeedItem("entity.pcbarepairline._self", "zh-CN", "PCBA改修明细信息", "实体名称"),
            // entity.pcbarepairline._self
            new CultureLineSeedItem("entity.pcbarepairline._self", "zh-HK", "PCBA改修明细信息_hk", "实体名称"),

            // entity.pcbarepairline.pcbarepairheaderid
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheaderid", "en-US", "PCBA改修ID_us", "PCBA改修日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.pcbarepairline.pcbarepairheaderid
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheaderid", "ja-JP", "PCBA改修ID_jp", "PCBA改修日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.pcbarepairline.pcbarepairheaderid
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheaderid", "zh-CN", "PCBA改修ID", "PCBA改修日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.pcbarepairline.pcbarepairheaderid
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheaderid", "zh-HK", "PCBA改修ID_hk", "PCBA改修日报ID（主表主键,序列化为string以避免Javascript精度问题）"),

            // entity.pcbarepairline.prodordercode
            new CultureLineSeedItem("entity.pcbarepairline.prodordercode", "en-US", "工单号_us", "工单号（冗余字段,便于查询）"),
            // entity.pcbarepairline.prodordercode
            new CultureLineSeedItem("entity.pcbarepairline.prodordercode", "ja-JP", "工单号_jp", "工单号（冗余字段,便于查询）"),
            // entity.pcbarepairline.prodordercode
            new CultureLineSeedItem("entity.pcbarepairline.prodordercode", "zh-CN", "工单号", "工单号（冗余字段,便于查询）"),
            // entity.pcbarepairline.prodordercode
            new CultureLineSeedItem("entity.pcbarepairline.prodordercode", "zh-HK", "工单号_hk", "工单号（冗余字段,便于查询）"),

            // entity.pcbarepairline.linenumber
            new CultureLineSeedItem("entity.pcbarepairline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.pcbarepairline.linenumber
            new CultureLineSeedItem("entity.pcbarepairline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.pcbarepairline.linenumber
            new CultureLineSeedItem("entity.pcbarepairline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.pcbarepairline.linenumber
            new CultureLineSeedItem("entity.pcbarepairline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.pcbarepairline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbarepairline.pcbaboardtype", "en-US", "PCBA板别_us", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),
            // entity.pcbarepairline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbarepairline.pcbaboardtype", "ja-JP", "PCBA板别_jp", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),
            // entity.pcbarepairline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbarepairline.pcbaboardtype", "zh-CN", "PCBA板别", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),
            // entity.pcbarepairline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbarepairline.pcbaboardtype", "zh-HK", "PCBA板别_hk", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),

            // entity.pcbarepairline.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairline.prodactualqty", "en-US", "生产实绩_us", "生产实绩"),
            // entity.pcbarepairline.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairline.prodactualqty", "ja-JP", "生产实绩_jp", "生产实绩"),
            // entity.pcbarepairline.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairline.prodactualqty", "zh-CN", "生产实绩", "生产实绩"),
            // entity.pcbarepairline.prodactualqty
            new CultureLineSeedItem("entity.pcbarepairline.prodactualqty", "zh-HK", "生产实绩_hk", "生产实绩"),

            // entity.pcbarepairline.teamcode
            new CultureLineSeedItem("entity.pcbarepairline.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairline.teamcode
            new CultureLineSeedItem("entity.pcbarepairline.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairline.teamcode
            new CultureLineSeedItem("entity.pcbarepairline.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbarepairline.teamcode
            new CultureLineSeedItem("entity.pcbarepairline.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),

            // entity.pcbarepairline.cardcode
            new CultureLineSeedItem("entity.pcbarepairline.cardcode", "en-US", "卡号_us", "卡号"),
            // entity.pcbarepairline.cardcode
            new CultureLineSeedItem("entity.pcbarepairline.cardcode", "ja-JP", "卡号_jp", "卡号"),
            // entity.pcbarepairline.cardcode
            new CultureLineSeedItem("entity.pcbarepairline.cardcode", "zh-CN", "卡号", "卡号"),
            // entity.pcbarepairline.cardcode
            new CultureLineSeedItem("entity.pcbarepairline.cardcode", "zh-HK", "卡号_hk", "卡号"),

            // entity.pcbarepairline.defectsymptom
            new CultureLineSeedItem("entity.pcbarepairline.defectsymptom", "en-US", "不良症状_us", "不良症状"),
            // entity.pcbarepairline.defectsymptom
            new CultureLineSeedItem("entity.pcbarepairline.defectsymptom", "ja-JP", "不良症状_jp", "不良症状"),
            // entity.pcbarepairline.defectsymptom
            new CultureLineSeedItem("entity.pcbarepairline.defectsymptom", "zh-CN", "不良症状", "不良症状"),
            // entity.pcbarepairline.defectsymptom
            new CultureLineSeedItem("entity.pcbarepairline.defectsymptom", "zh-HK", "不良症状_hk", "不良症状"),

            // entity.pcbarepairline.defectengineering
            new CultureLineSeedItem("entity.pcbarepairline.defectengineering", "en-US", "检出工程_us", "检出工程（字典 logistics_manufacturing_defect_category；存 DictValue，与组立不良区分共用）"),
            // entity.pcbarepairline.defectengineering
            new CultureLineSeedItem("entity.pcbarepairline.defectengineering", "ja-JP", "检出工程_jp", "检出工程（字典 logistics_manufacturing_defect_category；存 DictValue，与组立不良区分共用）"),
            // entity.pcbarepairline.defectengineering
            new CultureLineSeedItem("entity.pcbarepairline.defectengineering", "zh-CN", "检出工程", "检出工程（字典 logistics_manufacturing_defect_category；存 DictValue，与组立不良区分共用）"),
            // entity.pcbarepairline.defectengineering
            new CultureLineSeedItem("entity.pcbarepairline.defectengineering", "zh-HK", "检出工程_hk", "检出工程（字典 logistics_manufacturing_defect_category；存 DictValue，与组立不良区分共用）"),

            // entity.pcbarepairline.defectreason
            new CultureLineSeedItem("entity.pcbarepairline.defectreason", "en-US", "不良原因_us", "不良原因"),
            // entity.pcbarepairline.defectreason
            new CultureLineSeedItem("entity.pcbarepairline.defectreason", "ja-JP", "不良原因_jp", "不良原因"),
            // entity.pcbarepairline.defectreason
            new CultureLineSeedItem("entity.pcbarepairline.defectreason", "zh-CN", "不良原因", "不良原因"),
            // entity.pcbarepairline.defectreason
            new CultureLineSeedItem("entity.pcbarepairline.defectreason", "zh-HK", "不良原因_hk", "不良原因"),

            // entity.pcbarepairline.defectqty
            new CultureLineSeedItem("entity.pcbarepairline.defectqty", "en-US", "不良数量_us", "不良数量"),
            // entity.pcbarepairline.defectqty
            new CultureLineSeedItem("entity.pcbarepairline.defectqty", "ja-JP", "不良数量_jp", "不良数量"),
            // entity.pcbarepairline.defectqty
            new CultureLineSeedItem("entity.pcbarepairline.defectqty", "zh-CN", "不良数量", "不良数量"),
            // entity.pcbarepairline.defectqty
            new CultureLineSeedItem("entity.pcbarepairline.defectqty", "zh-HK", "不良数量_hk", "不良数量"),

            // entity.pcbarepairline.defectresponsibility
            new CultureLineSeedItem("entity.pcbarepairline.defectresponsibility", "en-US", "责任归属_us", "责任归属（字典 logistics_manufacturing_defect_responsibility_category；存 DictValue）"),
            // entity.pcbarepairline.defectresponsibility
            new CultureLineSeedItem("entity.pcbarepairline.defectresponsibility", "ja-JP", "责任归属_jp", "责任归属（字典 logistics_manufacturing_defect_responsibility_category；存 DictValue）"),
            // entity.pcbarepairline.defectresponsibility
            new CultureLineSeedItem("entity.pcbarepairline.defectresponsibility", "zh-CN", "责任归属", "责任归属（字典 logistics_manufacturing_defect_responsibility_category；存 DictValue）"),
            // entity.pcbarepairline.defectresponsibility
            new CultureLineSeedItem("entity.pcbarepairline.defectresponsibility", "zh-HK", "责任归属_hk", "责任归属（字典 logistics_manufacturing_defect_responsibility_category；存 DictValue）"),

            // entity.pcbarepairline.defectnature
            new CultureLineSeedItem("entity.pcbarepairline.defectnature", "en-US", "不良性质_us", "不良性质（字典 logistics_manufacturing_defect_nature；存 DictValue）"),
            // entity.pcbarepairline.defectnature
            new CultureLineSeedItem("entity.pcbarepairline.defectnature", "ja-JP", "不良性质_jp", "不良性质（字典 logistics_manufacturing_defect_nature；存 DictValue）"),
            // entity.pcbarepairline.defectnature
            new CultureLineSeedItem("entity.pcbarepairline.defectnature", "zh-CN", "不良性质", "不良性质（字典 logistics_manufacturing_defect_nature；存 DictValue）"),
            // entity.pcbarepairline.defectnature
            new CultureLineSeedItem("entity.pcbarepairline.defectnature", "zh-HK", "不良性质_hk", "不良性质（字典 logistics_manufacturing_defect_nature；存 DictValue）"),

            // entity.pcbarepairline.repairoperatorid
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorid", "en-US", "修理员ID_us", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbarepairline.repairoperatorid
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorid", "ja-JP", "修理员ID_jp", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbarepairline.repairoperatorid
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorid", "zh-CN", "修理员ID", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbarepairline.repairoperatorid
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorid", "zh-HK", "修理员ID_hk", "修理员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.pcbarepairline.repairoperatorname
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorname", "en-US", "修理员名称_us", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbarepairline.repairoperatorname
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorname", "ja-JP", "修理员名称_jp", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbarepairline.repairoperatorname
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorname", "zh-CN", "修理员名称", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbarepairline.repairoperatorname
            new CultureLineSeedItem("entity.pcbarepairline.repairoperatorname", "zh-HK", "修理员名称_hk", "修理员名称（冗余：按 RepairOperatorId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.pcbarepairline.isobsolete
            new CultureLineSeedItem("entity.pcbarepairline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbarepairline.isobsolete
            new CultureLineSeedItem("entity.pcbarepairline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbarepairline.isobsolete
            new CultureLineSeedItem("entity.pcbarepairline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbarepairline.isobsolete
            new CultureLineSeedItem("entity.pcbarepairline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.pcbarepairline.pcbarepairheader
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheader", "en-US", "PCBA改修日报_us", "PCBA改修日报（主表）"),
            // entity.pcbarepairline.pcbarepairheader
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheader", "ja-JP", "PCBA改修日报_jp", "PCBA改修日报（主表）"),
            // entity.pcbarepairline.pcbarepairheader
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheader", "zh-CN", "PCBA改修日报", "PCBA改修日报（主表）"),
            // entity.pcbarepairline.pcbarepairheader
            new CultureLineSeedItem("entity.pcbarepairline.pcbarepairheader", "zh-HK", "PCBA改修日报_hk", "PCBA改修日报（主表）"),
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
