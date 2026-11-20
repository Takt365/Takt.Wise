// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktPurchasePlanHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchasePlanHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPurchasePlanHeader 实体国际化翻译种子（键前缀 entity.purchaseplanheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPurchasePlanHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPurchasePlanHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 purchaseplanheader 实体翻译...", tenantCode);

        foreach (var item in GetPurchasePlanHeaderTranslations())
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

        TaktLogger.Information("TaktPurchasePlanHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPurchasePlanHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.purchaseplanheader._self / entity.purchaseplanheader.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPurchasePlanHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.purchaseplanheader._self
            new CultureLineSeedItem("entity.purchaseplanheader._self", "en-US", "Purchase Plan Header Information_us", "实体名称"),
            // entity.purchaseplanheader._self
            new CultureLineSeedItem("entity.purchaseplanheader._self", "ja-JP", "Takt采购计划信息_jp", "实体名称"),
            // entity.purchaseplanheader._self
            new CultureLineSeedItem("entity.purchaseplanheader._self", "zh-CN", "Takt采购计划信息", "实体名称"),
            // entity.purchaseplanheader._self
            new CultureLineSeedItem("entity.purchaseplanheader._self", "zh-HK", "Takt采购计划信息_hk", "实体名称"),

            // entity.purchaseplanheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanheader.purchaseplancode", "en-US", "采购计划编码_us", "采购计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购计划编码规则生成并展示，非手输；单据类型菜单：采购计划）"),
            // entity.purchaseplanheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanheader.purchaseplancode", "ja-JP", "采购计划编码_jp", "采购计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购计划编码规则生成并展示，非手输；单据类型菜单：采购计划）"),
            // entity.purchaseplanheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanheader.purchaseplancode", "zh-CN", "采购计划编码", "采购计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购计划编码规则生成并展示，非手输；单据类型菜单：采购计划）"),
            // entity.purchaseplanheader.purchaseplancode
            new CultureLineSeedItem("entity.purchaseplanheader.purchaseplancode", "zh-HK", "采购计划编码_hk", "采购计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购计划编码规则生成并展示，非手输；单据类型菜单：采购计划）"),

            // entity.purchaseplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningheaderid", "en-US", "来源MRP头表ID_us", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningheaderid", "ja-JP", "来源MRP头表ID_jp", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningheaderid", "zh-CN", "来源MRP头表ID", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningheaderid", "zh-HK", "来源MRP头表ID_hk", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.purchaseplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningcode", "en-US", "来源MRP编码_us", "来源 MRP 编码（冗余）"),
            // entity.purchaseplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningcode", "ja-JP", "来源MRP编码_jp", "来源 MRP 编码（冗余）"),
            // entity.purchaseplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningcode", "zh-CN", "来源MRP编码", "来源 MRP 编码（冗余）"),
            // entity.purchaseplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.purchaseplanheader.materialrequirementsplanningcode", "zh-HK", "来源MRP编码_hk", "来源 MRP 编码（冗余）"),

            // entity.purchaseplanheader.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.productionplanheaderid", "en-US", "来源生产计划ID_us", "来源生产计划ID（产出追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanheader.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.productionplanheaderid", "ja-JP", "来源生产计划ID_jp", "来源生产计划ID（产出追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanheader.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.productionplanheaderid", "zh-CN", "来源生产计划ID", "来源生产计划ID（产出追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.purchaseplanheader.productionplanheaderid
            new CultureLineSeedItem("entity.purchaseplanheader.productionplanheaderid", "zh-HK", "来源生产计划ID_hk", "来源生产计划ID（产出追溯，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.purchaseplanheader.productionplancode
            new CultureLineSeedItem("entity.purchaseplanheader.productionplancode", "en-US", "来源生产计划编码_us", "来源生产计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseplanheader.productionplancode
            new CultureLineSeedItem("entity.purchaseplanheader.productionplancode", "ja-JP", "来源生产计划编码_jp", "来源生产计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseplanheader.productionplancode
            new CultureLineSeedItem("entity.purchaseplanheader.productionplancode", "zh-CN", "来源生产计划编码", "来源生产计划编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.purchaseplanheader.productionplancode
            new CultureLineSeedItem("entity.purchaseplanheader.productionplancode", "zh-HK", "来源生产计划编码_hk", "来源生产计划编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.purchaseplanheader.plandate
            new CultureLineSeedItem("entity.purchaseplanheader.plandate", "en-US", "计划编制日期_us", "计划编制日期"),
            // entity.purchaseplanheader.plandate
            new CultureLineSeedItem("entity.purchaseplanheader.plandate", "ja-JP", "计划编制日期_jp", "计划编制日期"),
            // entity.purchaseplanheader.plandate
            new CultureLineSeedItem("entity.purchaseplanheader.plandate", "zh-CN", "计划编制日期", "计划编制日期"),
            // entity.purchaseplanheader.plandate
            new CultureLineSeedItem("entity.purchaseplanheader.plandate", "zh-HK", "计划编制日期_hk", "计划编制日期"),

            // entity.purchaseplanheader.planperiodstart
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodstart", "en-US", "计划周期开始日期_us", "计划周期开始日期"),
            // entity.purchaseplanheader.planperiodstart
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodstart", "ja-JP", "计划周期开始日期_jp", "计划周期开始日期"),
            // entity.purchaseplanheader.planperiodstart
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodstart", "zh-CN", "计划周期开始日期", "计划周期开始日期"),
            // entity.purchaseplanheader.planperiodstart
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodstart", "zh-HK", "计划周期开始日期_hk", "计划周期开始日期"),

            // entity.purchaseplanheader.planperiodend
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodend", "en-US", "计划周期结束日期_us", "计划周期结束日期"),
            // entity.purchaseplanheader.planperiodend
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodend", "ja-JP", "计划周期结束日期_jp", "计划周期结束日期"),
            // entity.purchaseplanheader.planperiodend
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodend", "zh-CN", "计划周期结束日期", "计划周期结束日期"),
            // entity.purchaseplanheader.planperiodend
            new CultureLineSeedItem("entity.purchaseplanheader.planperiodend", "zh-HK", "计划周期结束日期_hk", "计划周期结束日期"),

            // entity.purchaseplanheader.purchasegroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.purchasegroupcode", "en-US", "采购组编码_us", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.purchaseplanheader.purchasegroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.purchasegroupcode", "ja-JP", "采购组编码_jp", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.purchaseplanheader.purchasegroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.purchasegroupcode", "zh-CN", "采购组编码", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),
            // entity.purchaseplanheader.purchasegroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.purchasegroupcode", "zh-HK", "采购组编码_hk", "采购组编码（选项 TaktPurchaseGroups/options；DictValue=PurchaseGroupCode）"),

            // entity.purchaseplanheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupcode", "en-US", "计划组编码_us", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.purchaseplanheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupcode", "ja-JP", "计划组编码_jp", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.purchaseplanheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupcode", "zh-CN", "计划组编码", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.purchaseplanheader.plannergroupcode
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupcode", "zh-HK", "计划组编码_hk", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),

            // entity.purchaseplanheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupname", "en-US", "计划组名称_us", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.purchaseplanheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupname", "ja-JP", "计划组名称_jp", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.purchaseplanheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupname", "zh-CN", "计划组名称", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.purchaseplanheader.plannergroupname
            new CultureLineSeedItem("entity.purchaseplanheader.plannergroupname", "zh-HK", "计划组名称_hk", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),

            // entity.purchaseplanheader.totalquantity
            new CultureLineSeedItem("entity.purchaseplanheader.totalquantity", "en-US", "计划总数量_us", "计划总数量（基本单位数量）"),
            // entity.purchaseplanheader.totalquantity
            new CultureLineSeedItem("entity.purchaseplanheader.totalquantity", "ja-JP", "计划总数量_jp", "计划总数量（基本单位数量）"),
            // entity.purchaseplanheader.totalquantity
            new CultureLineSeedItem("entity.purchaseplanheader.totalquantity", "zh-CN", "计划总数量", "计划总数量（基本单位数量）"),
            // entity.purchaseplanheader.totalquantity
            new CultureLineSeedItem("entity.purchaseplanheader.totalquantity", "zh-HK", "计划总数量_hk", "计划总数量（基本单位数量）"),

            // entity.purchaseplanheader.totalamount
            new CultureLineSeedItem("entity.purchaseplanheader.totalamount", "en-US", "计划总金额_us", "计划总金额"),
            // entity.purchaseplanheader.totalamount
            new CultureLineSeedItem("entity.purchaseplanheader.totalamount", "ja-JP", "计划总金额_jp", "计划总金额"),
            // entity.purchaseplanheader.totalamount
            new CultureLineSeedItem("entity.purchaseplanheader.totalamount", "zh-CN", "计划总金额", "计划总金额"),
            // entity.purchaseplanheader.totalamount
            new CultureLineSeedItem("entity.purchaseplanheader.totalamount", "zh-HK", "计划总金额_hk", "计划总金额"),

            // entity.purchaseplanheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanheader.convertedquantity", "en-US", "已转申请订单数量_us", "已转申请/订单数量（基本单位数量）"),
            // entity.purchaseplanheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanheader.convertedquantity", "ja-JP", "已转申请订单数量_jp", "已转申请/订单数量（基本单位数量）"),
            // entity.purchaseplanheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanheader.convertedquantity", "zh-CN", "已转申请订单数量", "已转申请/订单数量（基本单位数量）"),
            // entity.purchaseplanheader.convertedquantity
            new CultureLineSeedItem("entity.purchaseplanheader.convertedquantity", "zh-HK", "已转申请订单数量_hk", "已转申请/订单数量（基本单位数量）"),

            // entity.purchaseplanheader.convertedamount
            new CultureLineSeedItem("entity.purchaseplanheader.convertedamount", "en-US", "已转申请订单金额_us", "已转申请/订单金额"),
            // entity.purchaseplanheader.convertedamount
            new CultureLineSeedItem("entity.purchaseplanheader.convertedamount", "ja-JP", "已转申请订单金额_jp", "已转申请/订单金额"),
            // entity.purchaseplanheader.convertedamount
            new CultureLineSeedItem("entity.purchaseplanheader.convertedamount", "zh-CN", "已转申请订单金额", "已转申请/订单金额"),
            // entity.purchaseplanheader.convertedamount
            new CultureLineSeedItem("entity.purchaseplanheader.convertedamount", "zh-HK", "已转申请订单金额_hk", "已转申请/订单金额"),

            // entity.purchaseplanheader.planstatus
            new CultureLineSeedItem("entity.purchaseplanheader.planstatus", "en-US", "计划状态_us", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.purchaseplanheader.planstatus
            new CultureLineSeedItem("entity.purchaseplanheader.planstatus", "ja-JP", "计划状态_jp", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.purchaseplanheader.planstatus
            new CultureLineSeedItem("entity.purchaseplanheader.planstatus", "zh-CN", "计划状态", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.purchaseplanheader.planstatus
            new CultureLineSeedItem("entity.purchaseplanheader.planstatus", "zh-HK", "计划状态_hk", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),

            // entity.purchaseplanheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseplanheader.convertedstatus", "en-US", "转单状态_us", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseplanheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseplanheader.convertedstatus", "ja-JP", "转单状态_jp", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseplanheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseplanheader.convertedstatus", "zh-CN", "转单状态", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.purchaseplanheader.convertedstatus
            new CultureLineSeedItem("entity.purchaseplanheader.convertedstatus", "zh-HK", "转单状态_hk", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),

            // entity.purchaseplanheader.plandescription
            new CultureLineSeedItem("entity.purchaseplanheader.plandescription", "en-US", "计划说明_us", "计划说明"),
            // entity.purchaseplanheader.plandescription
            new CultureLineSeedItem("entity.purchaseplanheader.plandescription", "ja-JP", "计划说明_jp", "计划说明"),
            // entity.purchaseplanheader.plandescription
            new CultureLineSeedItem("entity.purchaseplanheader.plandescription", "zh-CN", "计划说明", "计划说明"),
            // entity.purchaseplanheader.plandescription
            new CultureLineSeedItem("entity.purchaseplanheader.plandescription", "zh-HK", "计划说明_hk", "计划说明"),

            // entity.purchaseplanheader.lines
            new CultureLineSeedItem("entity.purchaseplanheader.lines", "en-US", "采购计划明细列表_us", "采购计划明细列表（主子表关系，一个计划可有多个明细行）"),
            // entity.purchaseplanheader.lines
            new CultureLineSeedItem("entity.purchaseplanheader.lines", "ja-JP", "采购计划明细列表_jp", "采购计划明细列表（主子表关系，一个计划可有多个明细行）"),
            // entity.purchaseplanheader.lines
            new CultureLineSeedItem("entity.purchaseplanheader.lines", "zh-CN", "采购计划明细列表", "采购计划明细列表（主子表关系，一个计划可有多个明细行）"),
            // entity.purchaseplanheader.lines
            new CultureLineSeedItem("entity.purchaseplanheader.lines", "zh-HK", "采购计划明细列表_hk", "采购计划明细列表（主子表关系，一个计划可有多个明细行）"),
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
