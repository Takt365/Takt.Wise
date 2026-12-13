// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output
// 文件名称：TaktProductionChangeoverI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProductionChangeover 实体字段国际化种子（已对齐前端 locales：src/locales/logistics/manufacturing/output/production-changeover）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output;

/// <summary>
/// TaktProductionChangeover 实体国际化翻译种子（键前缀 entity.productionchangeover.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProductionChangeoverI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProductionChangeover 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 productionchangeover 实体翻译...", tenantCode);

        foreach (var item in GetProductionChangeoverTranslations())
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

        TaktLogger.Information("TaktProductionChangeover 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProductionChangeover 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.productionchangeover._self / entity.productionchangeover.{{field}}；ResourceGroup=Output；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProductionChangeoverTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.productionchangeover._self
            new CultureLineSeedItem("entity.productionchangeover._self", "en-US", "Production Changeover Information_us", "实体名称"),
            // entity.productionchangeover._self
            new CultureLineSeedItem("entity.productionchangeover._self", "ja-JP", "生产切换记录信息_jp", "实体名称"),
            // entity.productionchangeover._self
            new CultureLineSeedItem("entity.productionchangeover._self", "zh-CN", "生产切换记录信息", "实体名称"),
            // entity.productionchangeover._self
            new CultureLineSeedItem("entity.productionchangeover._self", "zh-HK", "生产切换记录信息_hk", "实体名称"),

            // entity.productionchangeover.prodcategory
            new CultureLineSeedItem("entity.productionchangeover.prodcategory", "en-US", "生产类别_us", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.prodcategory
            new CultureLineSeedItem("entity.productionchangeover.prodcategory", "ja-JP", "生产类别_jp", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.prodcategory
            new CultureLineSeedItem("entity.productionchangeover.prodcategory", "zh-CN", "生产类别", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.prodcategory
            new CultureLineSeedItem("entity.productionchangeover.prodcategory", "zh-HK", "生产类别_hk", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),

            // entity.productionchangeover.changeovercategory
            new CultureLineSeedItem("entity.productionchangeover.changeovercategory", "en-US", "切换类别_us", "切换类别（字典 logistics_manufacturing_changeover_category；存 DictValue：ASSY/PCBA；与租户、ProdCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.changeovercategory
            new CultureLineSeedItem("entity.productionchangeover.changeovercategory", "ja-JP", "切换类别_jp", "切换类别（字典 logistics_manufacturing_changeover_category；存 DictValue：ASSY/PCBA；与租户、ProdCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.changeovercategory
            new CultureLineSeedItem("entity.productionchangeover.changeovercategory", "zh-CN", "切换类别", "切换类别（字典 logistics_manufacturing_changeover_category；存 DictValue：ASSY/PCBA；与租户、ProdCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.changeovercategory
            new CultureLineSeedItem("entity.productionchangeover.changeovercategory", "zh-HK", "切换类别_hk", "切换类别（字典 logistics_manufacturing_changeover_category；存 DictValue：ASSY/PCBA；与租户、ProdCategory、ProdDate、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),

            // entity.productionchangeover.proddate
            new CultureLineSeedItem("entity.productionchangeover.proddate", "en-US", "生产日期_us", "生产日期（与 ProdCategory、ChangeoverCategory、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.proddate
            new CultureLineSeedItem("entity.productionchangeover.proddate", "ja-JP", "生产日期_jp", "生产日期（与 ProdCategory、ChangeoverCategory、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.proddate
            new CultureLineSeedItem("entity.productionchangeover.proddate", "zh-CN", "生产日期", "生产日期（与 ProdCategory、ChangeoverCategory、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.proddate
            new CultureLineSeedItem("entity.productionchangeover.proddate", "zh-HK", "生产日期_hk", "生产日期（与 ProdCategory、ChangeoverCategory、TeamCode、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),

            // entity.productionchangeover.teamcode
            new CultureLineSeedItem("entity.productionchangeover.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options，存 TeamCode，ExtValue=PlantCode 按工厂过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.teamcode
            new CultureLineSeedItem("entity.productionchangeover.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options，存 TeamCode，ExtValue=PlantCode 按工厂过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.teamcode
            new CultureLineSeedItem("entity.productionchangeover.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options，存 TeamCode，ExtValue=PlantCode 按工厂过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.teamcode
            new CultureLineSeedItem("entity.productionchangeover.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options，存 TeamCode，ExtValue=PlantCode 按工厂过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、CurrentProdOrderCode、ChangeoverProdOrderCode 组成唯一键）"),

            // entity.productionchangeover.currentprodordercode
            new CultureLineSeedItem("entity.productionchangeover.currentprodordercode", "en-US", "当前工单_us", "当前工单（可空，未填存空串；切换前工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.currentprodordercode
            new CultureLineSeedItem("entity.productionchangeover.currentprodordercode", "ja-JP", "当前工单_jp", "当前工单（可空，未填存空串；切换前工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.currentprodordercode
            new CultureLineSeedItem("entity.productionchangeover.currentprodordercode", "zh-CN", "当前工单", "当前工单（可空，未填存空串；切换前工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、ChangeoverProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.currentprodordercode
            new CultureLineSeedItem("entity.productionchangeover.currentprodordercode", "zh-HK", "当前工单_hk", "当前工单（可空，未填存空串；切换前工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、ChangeoverProdOrderCode 组成唯一键）"),

            // entity.productionchangeover.currentmodelcode
            new CultureLineSeedItem("entity.productionchangeover.currentmodelcode", "en-US", "当前机种_us", "当前机种（可空，未填存空串；回填：随工单）"),
            // entity.productionchangeover.currentmodelcode
            new CultureLineSeedItem("entity.productionchangeover.currentmodelcode", "ja-JP", "当前机种_jp", "当前机种（可空，未填存空串；回填：随工单）"),
            // entity.productionchangeover.currentmodelcode
            new CultureLineSeedItem("entity.productionchangeover.currentmodelcode", "zh-CN", "当前机种", "当前机种（可空，未填存空串；回填：随工单）"),
            // entity.productionchangeover.currentmodelcode
            new CultureLineSeedItem("entity.productionchangeover.currentmodelcode", "zh-HK", "当前机种_hk", "当前机种（可空，未填存空串；回填：随工单）"),

            // entity.productionchangeover.changeoverprodordercode
            new CultureLineSeedItem("entity.productionchangeover.changeoverprodordercode", "en-US", "切换后工单_us", "切换后工单（可空，未填存空串；切换目标工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.changeoverprodordercode
            new CultureLineSeedItem("entity.productionchangeover.changeoverprodordercode", "ja-JP", "切换后工单_jp", "切换后工单（可空，未填存空串；切换目标工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.changeoverprodordercode
            new CultureLineSeedItem("entity.productionchangeover.changeoverprodordercode", "zh-CN", "切换后工单", "切换后工单（可空，未填存空串；切换目标工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode 组成唯一键）"),
            // entity.productionchangeover.changeoverprodordercode
            new CultureLineSeedItem("entity.productionchangeover.changeoverprodordercode", "zh-HK", "切换后工单_hk", "切换后工单（可空，未填存空串；切换目标工单号，选项 TaktProductionOrders/options，按 PlantCode 过滤；与租户、ProdCategory、ChangeoverCategory、ProdDate、TeamCode、CurrentProdOrderCode 组成唯一键）"),

            // entity.productionchangeover.changeovermodelcode
            new CultureLineSeedItem("entity.productionchangeover.changeovermodelcode", "en-US", "切换后机种_us", "切换后机种（可空，未填存空串；回填：随工单）"),
            // entity.productionchangeover.changeovermodelcode
            new CultureLineSeedItem("entity.productionchangeover.changeovermodelcode", "ja-JP", "切换后机种_jp", "切换后机种（可空，未填存空串；回填：随工单）"),
            // entity.productionchangeover.changeovermodelcode
            new CultureLineSeedItem("entity.productionchangeover.changeovermodelcode", "zh-CN", "切换后机种", "切换后机种（可空，未填存空串；回填：随工单）"),
            // entity.productionchangeover.changeovermodelcode
            new CultureLineSeedItem("entity.productionchangeover.changeovermodelcode", "zh-HK", "切换后机种_hk", "切换后机种（可空，未填存空串；回填：随工单）"),

            // entity.productionchangeover.changeovercount
            new CultureLineSeedItem("entity.productionchangeover.changeovercount", "en-US", "切换次数_us", "切换次数"),
            // entity.productionchangeover.changeovercount
            new CultureLineSeedItem("entity.productionchangeover.changeovercount", "ja-JP", "切换次数_jp", "切换次数"),
            // entity.productionchangeover.changeovercount
            new CultureLineSeedItem("entity.productionchangeover.changeovercount", "zh-CN", "切换次数", "切换次数"),
            // entity.productionchangeover.changeovercount
            new CultureLineSeedItem("entity.productionchangeover.changeovercount", "zh-HK", "切换次数_hk", "切换次数"),

            // entity.productionchangeover.changeovertime
            new CultureLineSeedItem("entity.productionchangeover.changeovertime", "en-US", "切换时间_us", "切换时间（单次，单位：分钟）"),
            // entity.productionchangeover.changeovertime
            new CultureLineSeedItem("entity.productionchangeover.changeovertime", "ja-JP", "切换时间_jp", "切换时间（单次，单位：分钟）"),
            // entity.productionchangeover.changeovertime
            new CultureLineSeedItem("entity.productionchangeover.changeovertime", "zh-CN", "切换时间", "切换时间（单次，单位：分钟）"),
            // entity.productionchangeover.changeovertime
            new CultureLineSeedItem("entity.productionchangeover.changeovertime", "zh-HK", "切换时间_hk", "切换时间（单次，单位：分钟）"),

            // entity.productionchangeover.instrumentsetuptime
            new CultureLineSeedItem("entity.productionchangeover.instrumentsetuptime", "en-US", "仪设时间_us", "仪设时间（仅组立录入，单位：分钟）"),
            // entity.productionchangeover.instrumentsetuptime
            new CultureLineSeedItem("entity.productionchangeover.instrumentsetuptime", "ja-JP", "仪设时间_jp", "仪设时间（仅组立录入，单位：分钟）"),
            // entity.productionchangeover.instrumentsetuptime
            new CultureLineSeedItem("entity.productionchangeover.instrumentsetuptime", "zh-CN", "仪设时间", "仪设时间（仅组立录入，单位：分钟）"),
            // entity.productionchangeover.instrumentsetuptime
            new CultureLineSeedItem("entity.productionchangeover.instrumentsetuptime", "zh-HK", "仪设时间_hk", "仪设时间（仅组立录入，单位：分钟）"),

            // entity.productionchangeover.totalchangeovertime
            new CultureLineSeedItem("entity.productionchangeover.totalchangeovertime", "en-US", "切换总时间_us", "切换总时间（SMT、AI：切换时间；MI、RWC 与组立：人数×切换时间；单位：分钟）"),
            // entity.productionchangeover.totalchangeovertime
            new CultureLineSeedItem("entity.productionchangeover.totalchangeovertime", "ja-JP", "切换总时间_jp", "切换总时间（SMT、AI：切换时间；MI、RWC 与组立：人数×切换时间；单位：分钟）"),
            // entity.productionchangeover.totalchangeovertime
            new CultureLineSeedItem("entity.productionchangeover.totalchangeovertime", "zh-CN", "切换总时间", "切换总时间（SMT、AI：切换时间；MI、RWC 与组立：人数×切换时间；单位：分钟）"),
            // entity.productionchangeover.totalchangeovertime
            new CultureLineSeedItem("entity.productionchangeover.totalchangeovertime", "zh-HK", "切换总时间_hk", "切换总时间（SMT、AI：切换时间；MI、RWC 与组立：人数×切换时间；单位：分钟）"),

            // entity.productionchangeover.readsoptime
            new CultureLineSeedItem("entity.productionchangeover.readsoptime", "en-US", "读取SOP时间_us", "读取SOP时间（MI、RWC 固定 6 分钟，其余默认 0；组立不录入）"),
            // entity.productionchangeover.readsoptime
            new CultureLineSeedItem("entity.productionchangeover.readsoptime", "ja-JP", "读取SOP时间_jp", "读取SOP时间（MI、RWC 固定 6 分钟，其余默认 0；组立不录入）"),
            // entity.productionchangeover.readsoptime
            new CultureLineSeedItem("entity.productionchangeover.readsoptime", "zh-CN", "读取SOP时间", "读取SOP时间（MI、RWC 固定 6 分钟，其余默认 0；组立不录入）"),
            // entity.productionchangeover.readsoptime
            new CultureLineSeedItem("entity.productionchangeover.readsoptime", "zh-HK", "读取SOP时间_hk", "读取SOP时间（MI、RWC 固定 6 分钟，其余默认 0；组立不录入）"),

            // entity.productionchangeover.learningtime
            new CultureLineSeedItem("entity.productionchangeover.learningtime", "en-US", "学习时间_us", "学习时间（仅组立录入，单位：分钟）"),
            // entity.productionchangeover.learningtime
            new CultureLineSeedItem("entity.productionchangeover.learningtime", "ja-JP", "学习时间_jp", "学习时间（仅组立录入，单位：分钟）"),
            // entity.productionchangeover.learningtime
            new CultureLineSeedItem("entity.productionchangeover.learningtime", "zh-CN", "学习时间", "学习时间（仅组立录入，单位：分钟）"),
            // entity.productionchangeover.learningtime
            new CultureLineSeedItem("entity.productionchangeover.learningtime", "zh-HK", "学习时间_hk", "学习时间（仅组立录入，单位：分钟）"),

            // entity.productionchangeover.personcount
            new CultureLineSeedItem("entity.productionchangeover.personcount", "en-US", "人数_us", "人数（参与切换人数）"),
            // entity.productionchangeover.personcount
            new CultureLineSeedItem("entity.productionchangeover.personcount", "ja-JP", "人数_jp", "人数（参与切换人数）"),
            // entity.productionchangeover.personcount
            new CultureLineSeedItem("entity.productionchangeover.personcount", "zh-CN", "人数", "人数（参与切换人数）"),
            // entity.productionchangeover.personcount
            new CultureLineSeedItem("entity.productionchangeover.personcount", "zh-HK", "人数_hk", "人数（参与切换人数）"),

            // entity.productionchangeover.totallearningtime
            new CultureLineSeedItem("entity.productionchangeover.totallearningtime", "en-US", "学习总时间_us", "学习总时间（仅组立：学习时间×人数；单位：分钟）"),
            // entity.productionchangeover.totallearningtime
            new CultureLineSeedItem("entity.productionchangeover.totallearningtime", "ja-JP", "学习总时间_jp", "学习总时间（仅组立：学习时间×人数；单位：分钟）"),
            // entity.productionchangeover.totallearningtime
            new CultureLineSeedItem("entity.productionchangeover.totallearningtime", "zh-CN", "学习总时间", "学习总时间（仅组立：学习时间×人数；单位：分钟）"),
            // entity.productionchangeover.totallearningtime
            new CultureLineSeedItem("entity.productionchangeover.totallearningtime", "zh-HK", "学习总时间_hk", "学习总时间（仅组立：学习时间×人数；单位：分钟）"),

            // entity.productionchangeover.totalsoptime
            new CultureLineSeedItem("entity.productionchangeover.totalsoptime", "en-US", "SOP总时间_us", "SOP总时间（仅 PCBA：人数×读取SOP时间；MI、RWC 为人数×6，其余为 0；单位：分钟）"),
            // entity.productionchangeover.totalsoptime
            new CultureLineSeedItem("entity.productionchangeover.totalsoptime", "ja-JP", "SOP总时间_jp", "SOP总时间（仅 PCBA：人数×读取SOP时间；MI、RWC 为人数×6，其余为 0；单位：分钟）"),
            // entity.productionchangeover.totalsoptime
            new CultureLineSeedItem("entity.productionchangeover.totalsoptime", "zh-CN", "SOP总时间", "SOP总时间（仅 PCBA：人数×读取SOP时间；MI、RWC 为人数×6，其余为 0；单位：分钟）"),
            // entity.productionchangeover.totalsoptime
            new CultureLineSeedItem("entity.productionchangeover.totalsoptime", "zh-HK", "SOP总时间_hk", "SOP总时间（仅 PCBA：人数×读取SOP时间；MI、RWC 为人数×6，其余为 0；单位：分钟）"),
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
        cultureLine.ResourceGroup = "Output";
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
