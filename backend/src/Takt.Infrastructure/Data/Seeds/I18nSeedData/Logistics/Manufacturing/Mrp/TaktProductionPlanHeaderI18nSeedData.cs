// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProductionPlanHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktProductionPlanHeader 实体国际化翻译种子（键前缀 entity.productionplanheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProductionPlanHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProductionPlanHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 productionplanheader 实体翻译...", tenantCode);

        foreach (var item in GetProductionPlanHeaderTranslations())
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

        TaktLogger.Information("TaktProductionPlanHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProductionPlanHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.productionplanheader._self / entity.productionplanheader.{{field}}；ResourceGroup=Mrp；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProductionPlanHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.productionplanheader._self
            new CultureLineSeedItem("entity.productionplanheader._self", "en-US", "Production Plan Header Information_us", "实体名称"),
            // entity.productionplanheader._self
            new CultureLineSeedItem("entity.productionplanheader._self", "ja-JP", "生产计划信息_jp", "实体名称"),
            // entity.productionplanheader._self
            new CultureLineSeedItem("entity.productionplanheader._self", "zh-CN", "生产计划信息", "实体名称"),
            // entity.productionplanheader._self
            new CultureLineSeedItem("entity.productionplanheader._self", "zh-HK", "生产计划信息_hk", "实体名称"),

            // entity.productionplanheader.productionplancode
            new CultureLineSeedItem("entity.productionplanheader.productionplancode", "en-US", "生产计划编码_us", "生产计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 生产计划编码规则生成并展示，非手输；单据类型菜单：生产计划）"),
            // entity.productionplanheader.productionplancode
            new CultureLineSeedItem("entity.productionplanheader.productionplancode", "ja-JP", "生产计划编码_jp", "生产计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 生产计划编码规则生成并展示，非手输；单据类型菜单：生产计划）"),
            // entity.productionplanheader.productionplancode
            new CultureLineSeedItem("entity.productionplanheader.productionplancode", "zh-CN", "生产计划编码", "生产计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 生产计划编码规则生成并展示，非手输；单据类型菜单：生产计划）"),
            // entity.productionplanheader.productionplancode
            new CultureLineSeedItem("entity.productionplanheader.productionplancode", "zh-HK", "生产计划编码_hk", "生产计划编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 生产计划编码规则生成并展示，非手输；单据类型菜单：生产计划）"),

            // entity.productionplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningheaderid", "en-US", "来源MRP头表ID_us", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningheaderid", "ja-JP", "来源MRP头表ID_jp", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningheaderid", "zh-CN", "来源MRP头表ID", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanheader.materialrequirementsplanningheaderid
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningheaderid", "zh-HK", "来源MRP头表ID_hk", "来源物料需求计划 ID（Planning 层 MRP 上游，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.productionplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningcode", "en-US", "来源MRP编码_us", "来源 MRP 编码（冗余）"),
            // entity.productionplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningcode", "ja-JP", "来源MRP编码_jp", "来源 MRP 编码（冗余）"),
            // entity.productionplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningcode", "zh-CN", "来源MRP编码", "来源 MRP 编码（冗余）"),
            // entity.productionplanheader.materialrequirementsplanningcode
            new CultureLineSeedItem("entity.productionplanheader.materialrequirementsplanningcode", "zh-HK", "来源MRP编码_hk", "来源 MRP 编码（冗余）"),

            // entity.productionplanheader.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanheader.salesforecastheaderid", "en-US", "来源销售预测ID_us", "来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanheader.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanheader.salesforecastheaderid", "ja-JP", "来源销售预测ID_jp", "来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanheader.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanheader.salesforecastheaderid", "zh-CN", "来源销售预测ID", "来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题）"),
            // entity.productionplanheader.salesforecastheaderid
            new CultureLineSeedItem("entity.productionplanheader.salesforecastheaderid", "zh-HK", "来源销售预测ID_hk", "来源销售预测ID（Demand 层追溯，序列化为 string 以避免 Javascript 精度问题）"),

            // entity.productionplanheader.salesforecastcode
            new CultureLineSeedItem("entity.productionplanheader.salesforecastcode", "en-US", "来源销售预测编码_us", "来源销售预测编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.productionplanheader.salesforecastcode
            new CultureLineSeedItem("entity.productionplanheader.salesforecastcode", "ja-JP", "来源销售预测编码_jp", "来源销售预测编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.productionplanheader.salesforecastcode
            new CultureLineSeedItem("entity.productionplanheader.salesforecastcode", "zh-CN", "来源销售预测编码", "来源销售预测编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.productionplanheader.salesforecastcode
            new CultureLineSeedItem("entity.productionplanheader.salesforecastcode", "zh-HK", "来源销售预测编码_hk", "来源销售预测编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.productionplanheader.plandate
            new CultureLineSeedItem("entity.productionplanheader.plandate", "en-US", "计划编制日期_us", "计划编制日期"),
            // entity.productionplanheader.plandate
            new CultureLineSeedItem("entity.productionplanheader.plandate", "ja-JP", "计划编制日期_jp", "计划编制日期"),
            // entity.productionplanheader.plandate
            new CultureLineSeedItem("entity.productionplanheader.plandate", "zh-CN", "计划编制日期", "计划编制日期"),
            // entity.productionplanheader.plandate
            new CultureLineSeedItem("entity.productionplanheader.plandate", "zh-HK", "计划编制日期_hk", "计划编制日期"),

            // entity.productionplanheader.planperiodstart
            new CultureLineSeedItem("entity.productionplanheader.planperiodstart", "en-US", "计划周期开始日期_us", "计划周期开始日期"),
            // entity.productionplanheader.planperiodstart
            new CultureLineSeedItem("entity.productionplanheader.planperiodstart", "ja-JP", "计划周期开始日期_jp", "计划周期开始日期"),
            // entity.productionplanheader.planperiodstart
            new CultureLineSeedItem("entity.productionplanheader.planperiodstart", "zh-CN", "计划周期开始日期", "计划周期开始日期"),
            // entity.productionplanheader.planperiodstart
            new CultureLineSeedItem("entity.productionplanheader.planperiodstart", "zh-HK", "计划周期开始日期_hk", "计划周期开始日期"),

            // entity.productionplanheader.planperiodend
            new CultureLineSeedItem("entity.productionplanheader.planperiodend", "en-US", "计划周期结束日期_us", "计划周期结束日期"),
            // entity.productionplanheader.planperiodend
            new CultureLineSeedItem("entity.productionplanheader.planperiodend", "ja-JP", "计划周期结束日期_jp", "计划周期结束日期"),
            // entity.productionplanheader.planperiodend
            new CultureLineSeedItem("entity.productionplanheader.planperiodend", "zh-CN", "计划周期结束日期", "计划周期结束日期"),
            // entity.productionplanheader.planperiodend
            new CultureLineSeedItem("entity.productionplanheader.planperiodend", "zh-HK", "计划周期结束日期_hk", "计划周期结束日期"),

            // entity.productionplanheader.plannergroupcode
            new CultureLineSeedItem("entity.productionplanheader.plannergroupcode", "en-US", "计划组编码_us", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.productionplanheader.plannergroupcode
            new CultureLineSeedItem("entity.productionplanheader.plannergroupcode", "ja-JP", "计划组编码_jp", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.productionplanheader.plannergroupcode
            new CultureLineSeedItem("entity.productionplanheader.plannergroupcode", "zh-CN", "计划组编码", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),
            // entity.productionplanheader.plannergroupcode
            new CultureLineSeedItem("entity.productionplanheader.plannergroupcode", "zh-HK", "计划组编码_hk", "计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）"),

            // entity.productionplanheader.plannergroupname
            new CultureLineSeedItem("entity.productionplanheader.plannergroupname", "en-US", "计划组名称_us", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.productionplanheader.plannergroupname
            new CultureLineSeedItem("entity.productionplanheader.plannergroupname", "ja-JP", "计划组名称_jp", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.productionplanheader.plannergroupname
            new CultureLineSeedItem("entity.productionplanheader.plannergroupname", "zh-CN", "计划组名称", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),
            // entity.productionplanheader.plannergroupname
            new CultureLineSeedItem("entity.productionplanheader.plannergroupname", "zh-HK", "计划组名称_hk", "计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）"),

            // entity.productionplanheader.totalquantity
            new CultureLineSeedItem("entity.productionplanheader.totalquantity", "en-US", "计划总数量_us", "计划总数量（基本单位数量）"),
            // entity.productionplanheader.totalquantity
            new CultureLineSeedItem("entity.productionplanheader.totalquantity", "ja-JP", "计划总数量_jp", "计划总数量（基本单位数量）"),
            // entity.productionplanheader.totalquantity
            new CultureLineSeedItem("entity.productionplanheader.totalquantity", "zh-CN", "计划总数量", "计划总数量（基本单位数量）"),
            // entity.productionplanheader.totalquantity
            new CultureLineSeedItem("entity.productionplanheader.totalquantity", "zh-HK", "计划总数量_hk", "计划总数量（基本单位数量）"),

            // entity.productionplanheader.totalamount
            new CultureLineSeedItem("entity.productionplanheader.totalamount", "en-US", "计划总金额_us", "计划总金额"),
            // entity.productionplanheader.totalamount
            new CultureLineSeedItem("entity.productionplanheader.totalamount", "ja-JP", "计划总金额_jp", "计划总金额"),
            // entity.productionplanheader.totalamount
            new CultureLineSeedItem("entity.productionplanheader.totalamount", "zh-CN", "计划总金额", "计划总金额"),
            // entity.productionplanheader.totalamount
            new CultureLineSeedItem("entity.productionplanheader.totalamount", "zh-HK", "计划总金额_hk", "计划总金额"),

            // entity.productionplanheader.convertedquantity
            new CultureLineSeedItem("entity.productionplanheader.convertedquantity", "en-US", "已转工单采购数量_us", "已转工单/采购数量（基本单位数量）"),
            // entity.productionplanheader.convertedquantity
            new CultureLineSeedItem("entity.productionplanheader.convertedquantity", "ja-JP", "已转工单采购数量_jp", "已转工单/采购数量（基本单位数量）"),
            // entity.productionplanheader.convertedquantity
            new CultureLineSeedItem("entity.productionplanheader.convertedquantity", "zh-CN", "已转工单采购数量", "已转工单/采购数量（基本单位数量）"),
            // entity.productionplanheader.convertedquantity
            new CultureLineSeedItem("entity.productionplanheader.convertedquantity", "zh-HK", "已转工单采购数量_hk", "已转工单/采购数量（基本单位数量）"),

            // entity.productionplanheader.convertedamount
            new CultureLineSeedItem("entity.productionplanheader.convertedamount", "en-US", "已转工单采购金额_us", "已转工单/采购金额"),
            // entity.productionplanheader.convertedamount
            new CultureLineSeedItem("entity.productionplanheader.convertedamount", "ja-JP", "已转工单采购金额_jp", "已转工单/采购金额"),
            // entity.productionplanheader.convertedamount
            new CultureLineSeedItem("entity.productionplanheader.convertedamount", "zh-CN", "已转工单采购金额", "已转工单/采购金额"),
            // entity.productionplanheader.convertedamount
            new CultureLineSeedItem("entity.productionplanheader.convertedamount", "zh-HK", "已转工单采购金额_hk", "已转工单/采购金额"),

            // entity.productionplanheader.plannedproductiontime
            new CultureLineSeedItem("entity.productionplanheader.plannedproductiontime", "en-US", "计划生产时间_us", "计划生产时间（天数，整数）"),
            // entity.productionplanheader.plannedproductiontime
            new CultureLineSeedItem("entity.productionplanheader.plannedproductiontime", "ja-JP", "计划生产时间_jp", "计划生产时间（天数，整数）"),
            // entity.productionplanheader.plannedproductiontime
            new CultureLineSeedItem("entity.productionplanheader.plannedproductiontime", "zh-CN", "计划生产时间", "计划生产时间（天数，整数）"),
            // entity.productionplanheader.plannedproductiontime
            new CultureLineSeedItem("entity.productionplanheader.plannedproductiontime", "zh-HK", "计划生产时间_hk", "计划生产时间（天数，整数）"),

            // entity.productionplanheader.minorderquantity
            new CultureLineSeedItem("entity.productionplanheader.minorderquantity", "en-US", "最小起订量_us", "最小起订量（基本单位数量，整数）"),
            // entity.productionplanheader.minorderquantity
            new CultureLineSeedItem("entity.productionplanheader.minorderquantity", "ja-JP", "最小起订量_jp", "最小起订量（基本单位数量，整数）"),
            // entity.productionplanheader.minorderquantity
            new CultureLineSeedItem("entity.productionplanheader.minorderquantity", "zh-CN", "最小起订量", "最小起订量（基本单位数量，整数）"),
            // entity.productionplanheader.minorderquantity
            new CultureLineSeedItem("entity.productionplanheader.minorderquantity", "zh-HK", "最小起订量_hk", "最小起订量（基本单位数量，整数）"),

            // entity.productionplanheader.planversionno
            new CultureLineSeedItem("entity.productionplanheader.planversionno", "en-US", "计划版本号_us", "计划版本号（从 1 起；数量、日期、插单、移除须审批，通过后加 1）"),
            // entity.productionplanheader.planversionno
            new CultureLineSeedItem("entity.productionplanheader.planversionno", "ja-JP", "计划版本号_jp", "计划版本号（从 1 起；数量、日期、插单、移除须审批，通过后加 1）"),
            // entity.productionplanheader.planversionno
            new CultureLineSeedItem("entity.productionplanheader.planversionno", "zh-CN", "计划版本号", "计划版本号（从 1 起；数量、日期、插单、移除须审批，通过后加 1）"),
            // entity.productionplanheader.planversionno
            new CultureLineSeedItem("entity.productionplanheader.planversionno", "zh-HK", "计划版本号_hk", "计划版本号（从 1 起；数量、日期、插单、移除须审批，通过后加 1）"),

            // entity.productionplanheader.planstatus
            new CultureLineSeedItem("entity.productionplanheader.planstatus", "en-US", "计划状态_us", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.productionplanheader.planstatus
            new CultureLineSeedItem("entity.productionplanheader.planstatus", "ja-JP", "计划状态_jp", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.productionplanheader.planstatus
            new CultureLineSeedItem("entity.productionplanheader.planstatus", "zh-CN", "计划状态", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.productionplanheader.planstatus
            new CultureLineSeedItem("entity.productionplanheader.planstatus", "zh-HK", "计划状态_hk", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),

            // entity.productionplanheader.convertedstatus
            new CultureLineSeedItem("entity.productionplanheader.convertedstatus", "en-US", "转单状态_us", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.productionplanheader.convertedstatus
            new CultureLineSeedItem("entity.productionplanheader.convertedstatus", "ja-JP", "转单状态_jp", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.productionplanheader.convertedstatus
            new CultureLineSeedItem("entity.productionplanheader.convertedstatus", "zh-CN", "转单状态", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),
            // entity.productionplanheader.convertedstatus
            new CultureLineSeedItem("entity.productionplanheader.convertedstatus", "zh-HK", "转单状态_hk", "转单状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）"),

            // entity.productionplanheader.plandescription
            new CultureLineSeedItem("entity.productionplanheader.plandescription", "en-US", "计划说明_us", "计划说明"),
            // entity.productionplanheader.plandescription
            new CultureLineSeedItem("entity.productionplanheader.plandescription", "ja-JP", "计划说明_jp", "计划说明"),
            // entity.productionplanheader.plandescription
            new CultureLineSeedItem("entity.productionplanheader.plandescription", "zh-CN", "计划说明", "计划说明"),
            // entity.productionplanheader.plandescription
            new CultureLineSeedItem("entity.productionplanheader.plandescription", "zh-HK", "计划说明_hk", "计划说明"),

            // entity.productionplanheader.lines
            new CultureLineSeedItem("entity.productionplanheader.lines", "en-US", "生产计划明细列表_us", "生产计划明细列表（主子表关系）"),
            // entity.productionplanheader.lines
            new CultureLineSeedItem("entity.productionplanheader.lines", "ja-JP", "生产计划明细列表_jp", "生产计划明细列表（主子表关系）"),
            // entity.productionplanheader.lines
            new CultureLineSeedItem("entity.productionplanheader.lines", "zh-CN", "生产计划明细列表", "生产计划明细列表（主子表关系）"),
            // entity.productionplanheader.lines
            new CultureLineSeedItem("entity.productionplanheader.lines", "zh-HK", "生产计划明细列表_hk", "生产计划明细列表（主子表关系）"),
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
