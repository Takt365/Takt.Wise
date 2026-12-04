// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktMaterialRequirementsPlanningHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMaterialRequirementsPlanningHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp;

/// <summary>
/// TaktMaterialRequirementsPlanningHeader 实体国际化翻译种子（键前缀 entity.materialrequirementsplanningheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaterialRequirementsPlanningHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaterialRequirementsPlanningHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 materialrequirementsplanningheader 实体翻译...", tenantCode);

        foreach (var item in GetMaterialRequirementsPlanningHeaderTranslations())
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

        TaktLogger.Information("TaktMaterialRequirementsPlanningHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaterialRequirementsPlanningHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.materialrequirementsplanningheader._self / entity.materialrequirementsplanningheader.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaterialRequirementsPlanningHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.materialrequirementsplanningheader._self
            new CultureLineSeedItem("entity.materialrequirementsplanningheader._self", "en-US", "Material Requirements Planning Header Information_us", "实体名称"),
            // entity.materialrequirementsplanningheader._self
            new CultureLineSeedItem("entity.materialrequirementsplanningheader._self", "ja-JP", "物料需求计划 MRP 头表信息_jp", "实体名称"),
            // entity.materialrequirementsplanningheader._self
            new CultureLineSeedItem("entity.materialrequirementsplanningheader._self", "zh-CN", "物料需求计划 MRP 头表信息", "实体名称"),
            // entity.materialrequirementsplanningheader._self
            new CultureLineSeedItem("entity.materialrequirementsplanningheader._self", "zh-HK", "物料需求计划 MRP 头表信息_hk", "实体名称"),

            // entity.materialrequirementsplanningheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.materialrequirementsplanningcode", "en-US", "MRP编码_us", "MRP 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MRP编码规则生成并展示，非手输；单据类型菜单：MRP运算向导）"),
            // entity.materialrequirementsplanningheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.materialrequirementsplanningcode", "ja-JP", "MRP编码_jp", "MRP 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MRP编码规则生成并展示，非手输；单据类型菜单：MRP运算向导）"),
            // entity.materialrequirementsplanningheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.materialrequirementsplanningcode", "zh-CN", "MRP编码", "MRP 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MRP编码规则生成并展示，非手输；单据类型菜单：MRP运算向导）"),
            // entity.materialrequirementsplanningheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.materialrequirementsplanningcode", "zh-HK", "MRP编码_hk", "MRP 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MRP编码规则生成并展示，非手输；单据类型菜单：MRP运算向导）"),

            // entity.materialrequirementsplanningheader.masterproductionscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterproductionscheduleheaderid", "en-US", "来源MPS头表ID_us", "来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id）"),
            // entity.materialrequirementsplanningheader.masterproductionscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterproductionscheduleheaderid", "ja-JP", "来源MPS头表ID_jp", "来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id）"),
            // entity.materialrequirementsplanningheader.masterproductionscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterproductionscheduleheaderid", "zh-CN", "来源MPS头表ID", "来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id）"),
            // entity.materialrequirementsplanningheader.masterproductionscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterproductionscheduleheaderid", "zh-HK", "来源MPS头表ID_hk", "来源 MPS 头表 ID（Scheduling 层上游，关联 TaktMasterProductionScheduleHeader.Id）"),

            // entity.materialrequirementsplanningheader.mpscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mpscode", "en-US", "来源MPS编码_us", "来源 MPS 编码（冗余）"),
            // entity.materialrequirementsplanningheader.mpscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mpscode", "ja-JP", "来源MPS编码_jp", "来源 MPS 编码（冗余）"),
            // entity.materialrequirementsplanningheader.mpscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mpscode", "zh-CN", "来源MPS编码", "来源 MPS 编码（冗余）"),
            // entity.materialrequirementsplanningheader.mpscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mpscode", "zh-HK", "来源MPS编码_hk", "来源 MPS 编码（冗余）"),

            // entity.materialrequirementsplanningheader.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterdemandscheduleheaderid", "en-US", "来源MDS头表ID_us", "来源 MDS 头表 ID（Demand 层追溯，可选）"),
            // entity.materialrequirementsplanningheader.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterdemandscheduleheaderid", "ja-JP", "来源MDS头表ID_jp", "来源 MDS 头表 ID（Demand 层追溯，可选）"),
            // entity.materialrequirementsplanningheader.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterdemandscheduleheaderid", "zh-CN", "来源MDS头表ID", "来源 MDS 头表 ID（Demand 层追溯，可选）"),
            // entity.materialrequirementsplanningheader.masterdemandscheduleheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.masterdemandscheduleheaderid", "zh-HK", "来源MDS头表ID_hk", "来源 MDS 头表 ID（Demand 层追溯，可选）"),

            // entity.materialrequirementsplanningheader.mdscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mdscode", "en-US", "来源MDS编码_us", "来源 MDS 编码（冗余）"),
            // entity.materialrequirementsplanningheader.mdscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mdscode", "ja-JP", "来源MDS编码_jp", "来源 MDS 编码（冗余）"),
            // entity.materialrequirementsplanningheader.mdscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mdscode", "zh-CN", "来源MDS编码", "来源 MDS 编码（冗余）"),
            // entity.materialrequirementsplanningheader.mdscode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.mdscode", "zh-HK", "来源MDS编码_hk", "来源 MDS 编码（冗余）"),

            // entity.materialrequirementsplanningheader.plandate
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandate", "en-US", "计划编制日期_us", "计划编制日期"),
            // entity.materialrequirementsplanningheader.plandate
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandate", "ja-JP", "计划编制日期_jp", "计划编制日期"),
            // entity.materialrequirementsplanningheader.plandate
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandate", "zh-CN", "计划编制日期", "计划编制日期"),
            // entity.materialrequirementsplanningheader.plandate
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandate", "zh-HK", "计划编制日期_hk", "计划编制日期"),

            // entity.materialrequirementsplanningheader.planperiodstart
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodstart", "en-US", "计划周期开始日期_us", "计划周期开始日期"),
            // entity.materialrequirementsplanningheader.planperiodstart
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodstart", "ja-JP", "计划周期开始日期_jp", "计划周期开始日期"),
            // entity.materialrequirementsplanningheader.planperiodstart
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodstart", "zh-CN", "计划周期开始日期", "计划周期开始日期"),
            // entity.materialrequirementsplanningheader.planperiodstart
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodstart", "zh-HK", "计划周期开始日期_hk", "计划周期开始日期"),

            // entity.materialrequirementsplanningheader.planperiodend
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodend", "en-US", "计划周期结束日期_us", "计划周期结束日期"),
            // entity.materialrequirementsplanningheader.planperiodend
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodend", "ja-JP", "计划周期结束日期_jp", "计划周期结束日期"),
            // entity.materialrequirementsplanningheader.planperiodend
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodend", "zh-CN", "计划周期结束日期", "计划周期结束日期"),
            // entity.materialrequirementsplanningheader.planperiodend
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.planperiodend", "zh-HK", "计划周期结束日期_hk", "计划周期结束日期"),

            // entity.materialrequirementsplanningheader.plannergroupcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupcode", "en-US", "计划组编码_us", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.materialrequirementsplanningheader.plannergroupcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupcode", "ja-JP", "计划组编码_jp", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.materialrequirementsplanningheader.plannergroupcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupcode", "zh-CN", "计划组编码", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.materialrequirementsplanningheader.plannergroupcode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupcode", "zh-HK", "计划组编码_hk", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),

            // entity.materialrequirementsplanningheader.plannergroupname
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupname", "en-US", "计划组名称_us", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.materialrequirementsplanningheader.plannergroupname
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupname", "ja-JP", "计划组名称_jp", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.materialrequirementsplanningheader.plannergroupname
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupname", "zh-CN", "计划组名称", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.materialrequirementsplanningheader.plannergroupname
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plannergroupname", "zh-HK", "计划组名称_hk", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),

            // entity.materialrequirementsplanningheader.runstatus
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.runstatus", "en-US", "运算状态_us", "运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败）"),
            // entity.materialrequirementsplanningheader.runstatus
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.runstatus", "ja-JP", "运算状态_jp", "运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败）"),
            // entity.materialrequirementsplanningheader.runstatus
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.runstatus", "zh-CN", "运算状态", "运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败）"),
            // entity.materialrequirementsplanningheader.runstatus
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.runstatus", "zh-HK", "运算状态_hk", "运算状态（0=草稿，1=运算中，2=已运算，3=已发布，4=失败）"),

            // entity.materialrequirementsplanningheader.productionplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplanheaderid", "en-US", "产出生产计划ID_us", "产出生产计划 ID（运算完成后回写）"),
            // entity.materialrequirementsplanningheader.productionplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplanheaderid", "ja-JP", "产出生产计划ID_jp", "产出生产计划 ID（运算完成后回写）"),
            // entity.materialrequirementsplanningheader.productionplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplanheaderid", "zh-CN", "产出生产计划ID", "产出生产计划 ID（运算完成后回写）"),
            // entity.materialrequirementsplanningheader.productionplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplanheaderid", "zh-HK", "产出生产计划ID_hk", "产出生产计划 ID（运算完成后回写）"),

            // entity.materialrequirementsplanningheader.productionplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplancode", "en-US", "产出生产计划编码_us", "产出生产计划编码（冗余）"),
            // entity.materialrequirementsplanningheader.productionplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplancode", "ja-JP", "产出生产计划编码_jp", "产出生产计划编码（冗余）"),
            // entity.materialrequirementsplanningheader.productionplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplancode", "zh-CN", "产出生产计划编码", "产出生产计划编码（冗余）"),
            // entity.materialrequirementsplanningheader.productionplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.productionplancode", "zh-HK", "产出生产计划编码_hk", "产出生产计划编码（冗余）"),

            // entity.materialrequirementsplanningheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplanheaderid", "en-US", "产出采购计划ID_us", "产出采购计划 ID（运算完成后回写）"),
            // entity.materialrequirementsplanningheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplanheaderid", "ja-JP", "产出采购计划ID_jp", "产出采购计划 ID（运算完成后回写）"),
            // entity.materialrequirementsplanningheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplanheaderid", "zh-CN", "产出采购计划ID", "产出采购计划 ID（运算完成后回写）"),
            // entity.materialrequirementsplanningheader.purchaseplanheaderid
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplanheaderid", "zh-HK", "产出采购计划ID_hk", "产出采购计划 ID（运算完成后回写）"),

            // entity.materialrequirementsplanningheader.purchaseplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplancode", "en-US", "产出采购计划编码_us", "产出采购计划编码（冗余）"),
            // entity.materialrequirementsplanningheader.purchaseplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplancode", "ja-JP", "产出采购计划编码_jp", "产出采购计划编码（冗余）"),
            // entity.materialrequirementsplanningheader.purchaseplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplancode", "zh-CN", "产出采购计划编码", "产出采购计划编码（冗余）"),
            // entity.materialrequirementsplanningheader.purchaseplancode
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.purchaseplancode", "zh-HK", "产出采购计划编码_hk", "产出采购计划编码（冗余）"),

            // entity.materialrequirementsplanningheader.plandescription
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandescription", "en-US", "计划说明_us", "计划说明"),
            // entity.materialrequirementsplanningheader.plandescription
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandescription", "ja-JP", "计划说明_jp", "计划说明"),
            // entity.materialrequirementsplanningheader.plandescription
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandescription", "zh-CN", "计划说明", "计划说明"),
            // entity.materialrequirementsplanningheader.plandescription
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.plandescription", "zh-HK", "计划说明_hk", "计划说明"),

            // entity.materialrequirementsplanningheader.lines
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.lines", "en-US", "MRP 需求明细列表_us", "MRP 需求明细列表（主子表关系）"),
            // entity.materialrequirementsplanningheader.lines
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.lines", "ja-JP", "MRP 需求明细列表_jp", "MRP 需求明细列表（主子表关系）"),
            // entity.materialrequirementsplanningheader.lines
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.lines", "zh-CN", "MRP 需求明细列表", "MRP 需求明细列表（主子表关系）"),
            // entity.materialrequirementsplanningheader.lines
            new CultureLineSeedItem("entity.materialrequirementsplanningheader.lines", "zh-HK", "MRP 需求明细列表_hk", "MRP 需求明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Mrp";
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
