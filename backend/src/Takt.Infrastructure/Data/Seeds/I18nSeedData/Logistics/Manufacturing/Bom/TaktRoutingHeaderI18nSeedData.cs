// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom
// 文件名称：TaktRoutingHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：RoutingHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom;

/// <summary>
/// TaktRoutingHeader 实体国际化翻译种子（键前缀 entity.routingheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktRoutingHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktRoutingHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 routingheader 实体翻译...", tenantCode);

        foreach (var item in GetRoutingHeaderTranslations())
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

        TaktLogger.Information("TaktRoutingHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktRoutingHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.routingheader._self / entity.routingheader.{{field}}；ResourceGroup=Bom；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetRoutingHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.routingheader._self
            new CultureLineSeedItem("entity.routingheader._self", "en-US", "Routing Header Information_us", "实体名称"),
            // entity.routingheader._self
            new CultureLineSeedItem("entity.routingheader._self", "ja-JP", "工艺路线主表信息_jp", "实体名称"),
            // entity.routingheader._self
            new CultureLineSeedItem("entity.routingheader._self", "zh-CN", "工艺路线主表信息", "实体名称"),
            // entity.routingheader._self
            new CultureLineSeedItem("entity.routingheader._self", "zh-HK", "工艺路线主表信息_hk", "实体名称"),

            // entity.routingheader.workcenter
            new CultureLineSeedItem("entity.routingheader.workcenter", "en-US", "工作中心_us", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode，ExtValue=PlantCode）"),
            // entity.routingheader.workcenter
            new CultureLineSeedItem("entity.routingheader.workcenter", "ja-JP", "工作中心_jp", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode，ExtValue=PlantCode）"),
            // entity.routingheader.workcenter
            new CultureLineSeedItem("entity.routingheader.workcenter", "zh-CN", "工作中心", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode，ExtValue=PlantCode）"),
            // entity.routingheader.workcenter
            new CultureLineSeedItem("entity.routingheader.workcenter", "zh-HK", "工作中心_hk", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode，ExtValue=PlantCode）"),

            // entity.routingheader.routingcode
            new CultureLineSeedItem("entity.routingheader.routingcode", "en-US", "工艺路线编码_us", "工艺路线编码（前端表单选择编码规则后自动通过 TaktNumbering 工艺路线编码规则生成并展示，非手输；单据类型菜单：工艺路线）"),
            // entity.routingheader.routingcode
            new CultureLineSeedItem("entity.routingheader.routingcode", "ja-JP", "工艺路线编码_jp", "工艺路线编码（前端表单选择编码规则后自动通过 TaktNumbering 工艺路线编码规则生成并展示，非手输；单据类型菜单：工艺路线）"),
            // entity.routingheader.routingcode
            new CultureLineSeedItem("entity.routingheader.routingcode", "zh-CN", "工艺路线编码", "工艺路线编码（前端表单选择编码规则后自动通过 TaktNumbering 工艺路线编码规则生成并展示，非手输；单据类型菜单：工艺路线）"),
            // entity.routingheader.routingcode
            new CultureLineSeedItem("entity.routingheader.routingcode", "zh-HK", "工艺路线编码_hk", "工艺路线编码（前端表单选择编码规则后自动通过 TaktNumbering 工艺路线编码规则生成并展示，非手输；单据类型菜单：工艺路线）"),

            // entity.routingheader.routingname
            new CultureLineSeedItem("entity.routingheader.routingname", "en-US", "工艺路线名称_us", "工艺路线名称"),
            // entity.routingheader.routingname
            new CultureLineSeedItem("entity.routingheader.routingname", "ja-JP", "工艺路线名称_jp", "工艺路线名称"),
            // entity.routingheader.routingname
            new CultureLineSeedItem("entity.routingheader.routingname", "zh-CN", "工艺路线名称", "工艺路线名称"),
            // entity.routingheader.routingname
            new CultureLineSeedItem("entity.routingheader.routingname", "zh-HK", "工艺路线名称_hk", "工艺路线名称"),

            // entity.routingheader.routinggroupcode
            new CultureLineSeedItem("entity.routingheader.routinggroupcode", "en-US", "工艺路线组编码_us", "工艺路线组编码（选项 TaktBomGroups/options?bomGroupCategory=2；DictValue=BomGroupCode）"),
            // entity.routingheader.routinggroupcode
            new CultureLineSeedItem("entity.routingheader.routinggroupcode", "ja-JP", "工艺路线组编码_jp", "工艺路线组编码（选项 TaktBomGroups/options?bomGroupCategory=2；DictValue=BomGroupCode）"),
            // entity.routingheader.routinggroupcode
            new CultureLineSeedItem("entity.routingheader.routinggroupcode", "zh-CN", "工艺路线组编码", "工艺路线组编码（选项 TaktBomGroups/options?bomGroupCategory=2；DictValue=BomGroupCode）"),
            // entity.routingheader.routinggroupcode
            new CultureLineSeedItem("entity.routingheader.routinggroupcode", "zh-HK", "工艺路线组编码_hk", "工艺路线组编码（选项 TaktBomGroups/options?bomGroupCategory=2；DictValue=BomGroupCode）"),

            // entity.routingheader.routinggroupname
            new CultureLineSeedItem("entity.routingheader.routinggroupname", "en-US", "工艺路线组名称_us", "工艺路线组名称（冗余：按 RoutingGroupCode 取 TaktBomGroups.BomGroupName 联动）"),
            // entity.routingheader.routinggroupname
            new CultureLineSeedItem("entity.routingheader.routinggroupname", "ja-JP", "工艺路线组名称_jp", "工艺路线组名称（冗余：按 RoutingGroupCode 取 TaktBomGroups.BomGroupName 联动）"),
            // entity.routingheader.routinggroupname
            new CultureLineSeedItem("entity.routingheader.routinggroupname", "zh-CN", "工艺路线组名称", "工艺路线组名称（冗余：按 RoutingGroupCode 取 TaktBomGroups.BomGroupName 联动）"),
            // entity.routingheader.routinggroupname
            new CultureLineSeedItem("entity.routingheader.routinggroupname", "zh-HK", "工艺路线组名称_hk", "工艺路线组名称（冗余：按 RoutingGroupCode 取 TaktBomGroups.BomGroupName 联动）"),

            // entity.routingheader.purpose
            new CultureLineSeedItem("entity.routingheader.purpose", "en-US", "用途_us", "用途（字典 logistics_manufacturing_routing_purpose：1=生产，2=工程/设计，3=万能，4=工厂维护）"),
            // entity.routingheader.purpose
            new CultureLineSeedItem("entity.routingheader.purpose", "ja-JP", "用途_jp", "用途（字典 logistics_manufacturing_routing_purpose：1=生产，2=工程/设计，3=万能，4=工厂维护）"),
            // entity.routingheader.purpose
            new CultureLineSeedItem("entity.routingheader.purpose", "zh-CN", "用途", "用途（字典 logistics_manufacturing_routing_purpose：1=生产，2=工程/设计，3=万能，4=工厂维护）"),
            // entity.routingheader.purpose
            new CultureLineSeedItem("entity.routingheader.purpose", "zh-HK", "用途_hk", "用途（字典 logistics_manufacturing_routing_purpose：1=生产，2=工程/设计，3=万能，4=工厂维护）"),

            // entity.routingheader.materialcode
            new CultureLineSeedItem("entity.routingheader.materialcode", "en-US", "物料编码_us", "适用物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.routingheader.materialcode
            new CultureLineSeedItem("entity.routingheader.materialcode", "ja-JP", "物料编码_jp", "适用物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.routingheader.materialcode
            new CultureLineSeedItem("entity.routingheader.materialcode", "zh-CN", "物料编码", "适用物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.routingheader.materialcode
            new CultureLineSeedItem("entity.routingheader.materialcode", "zh-HK", "物料编码_hk", "适用物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.routingheader.version
            new CultureLineSeedItem("entity.routingheader.version", "en-US", "版本号_us", "版本号"),
            // entity.routingheader.version
            new CultureLineSeedItem("entity.routingheader.version", "ja-JP", "版本号_jp", "版本号"),
            // entity.routingheader.version
            new CultureLineSeedItem("entity.routingheader.version", "zh-CN", "版本号", "版本号"),
            // entity.routingheader.version
            new CultureLineSeedItem("entity.routingheader.version", "zh-HK", "版本号_hk", "版本号"),

            // entity.routingheader.routingstatus
            new CultureLineSeedItem("entity.routingheader.routingstatus", "en-US", "状态_us", "状态（字典 logistics_manufacturing_routing_status：1=生成的，2=对订单下达，3=对成本核算下达，4=下达的）"),
            // entity.routingheader.routingstatus
            new CultureLineSeedItem("entity.routingheader.routingstatus", "ja-JP", "状态_jp", "状态（字典 logistics_manufacturing_routing_status：1=生成的，2=对订单下达，3=对成本核算下达，4=下达的）"),
            // entity.routingheader.routingstatus
            new CultureLineSeedItem("entity.routingheader.routingstatus", "zh-CN", "状态", "状态（字典 logistics_manufacturing_routing_status：1=生成的，2=对订单下达，3=对成本核算下达，4=下达的）"),
            // entity.routingheader.routingstatus
            new CultureLineSeedItem("entity.routingheader.routingstatus", "zh-HK", "状态_hk", "状态（字典 logistics_manufacturing_routing_status：1=生成的，2=对订单下达，3=对成本核算下达，4=下达的）"),

            // entity.routingheader.effectivedate
            new CultureLineSeedItem("entity.routingheader.effectivedate", "en-US", "生效日期_us", "生效日期"),
            // entity.routingheader.effectivedate
            new CultureLineSeedItem("entity.routingheader.effectivedate", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.routingheader.effectivedate
            new CultureLineSeedItem("entity.routingheader.effectivedate", "zh-CN", "生效日期", "生效日期"),
            // entity.routingheader.effectivedate
            new CultureLineSeedItem("entity.routingheader.effectivedate", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.routingheader.expirydate
            new CultureLineSeedItem("entity.routingheader.expirydate", "en-US", "失效日期_us", "失效日期"),
            // entity.routingheader.expirydate
            new CultureLineSeedItem("entity.routingheader.expirydate", "ja-JP", "失效日期_jp", "失效日期"),
            // entity.routingheader.expirydate
            new CultureLineSeedItem("entity.routingheader.expirydate", "zh-CN", "失效日期", "失效日期"),
            // entity.routingheader.expirydate
            new CultureLineSeedItem("entity.routingheader.expirydate", "zh-HK", "失效日期_hk", "失效日期"),

            // entity.routingheader.routingdescription
            new CultureLineSeedItem("entity.routingheader.routingdescription", "en-US", "工艺路线说明_us", "工艺路线说明"),
            // entity.routingheader.routingdescription
            new CultureLineSeedItem("entity.routingheader.routingdescription", "ja-JP", "工艺路线说明_jp", "工艺路线说明"),
            // entity.routingheader.routingdescription
            new CultureLineSeedItem("entity.routingheader.routingdescription", "zh-CN", "工艺路线说明", "工艺路线说明"),
            // entity.routingheader.routingdescription
            new CultureLineSeedItem("entity.routingheader.routingdescription", "zh-HK", "工艺路线说明_hk", "工艺路线说明"),

            // entity.routingheader.lines
            new CultureLineSeedItem("entity.routingheader.lines", "en-US", "工艺路线明细列表_us", "工艺路线明细列表（主子表关系）"),
            // entity.routingheader.lines
            new CultureLineSeedItem("entity.routingheader.lines", "ja-JP", "工艺路线明细列表_jp", "工艺路线明细列表（主子表关系）"),
            // entity.routingheader.lines
            new CultureLineSeedItem("entity.routingheader.lines", "zh-CN", "工艺路线明细列表", "工艺路线明细列表（主子表关系）"),
            // entity.routingheader.lines
            new CultureLineSeedItem("entity.routingheader.lines", "zh-HK", "工艺路线明细列表_hk", "工艺路线明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Bom";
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
