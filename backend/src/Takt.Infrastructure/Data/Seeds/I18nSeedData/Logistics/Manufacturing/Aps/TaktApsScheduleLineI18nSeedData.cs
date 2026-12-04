// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktApsScheduleLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps;

/// <summary>
/// TaktApsScheduleLine 实体国际化翻译种子（键前缀 entity.apsscheduleline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktApsScheduleLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktApsScheduleLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 apsscheduleline 实体翻译...", tenantCode);

        foreach (var item in GetApsScheduleLineTranslations())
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

        TaktLogger.Information("TaktApsScheduleLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktApsScheduleLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.apsscheduleline._self / entity.apsscheduleline.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetApsScheduleLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.apsscheduleline._self
            new CultureLineSeedItem("entity.apsscheduleline._self", "en-US", "Aps Schedule Line Information_us", "实体名称"),
            // entity.apsscheduleline._self
            new CultureLineSeedItem("entity.apsscheduleline._self", "ja-JP", "APS排程明细信息_jp", "实体名称"),
            // entity.apsscheduleline._self
            new CultureLineSeedItem("entity.apsscheduleline._self", "zh-CN", "APS排程明细信息", "实体名称"),
            // entity.apsscheduleline._self
            new CultureLineSeedItem("entity.apsscheduleline._self", "zh-HK", "APS排程明细信息_hk", "实体名称"),

            // entity.apsscheduleline.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsscheduleline.apsscheduleheaderid", "en-US", "APS排程ID_us", "APS排程ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.apsscheduleline.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsscheduleline.apsscheduleheaderid", "ja-JP", "APS排程ID_jp", "APS排程ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.apsscheduleline.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsscheduleline.apsscheduleheaderid", "zh-CN", "APS排程ID", "APS排程ID（主子表关系，序列化为string以避免Javascript精度问题）"),
            // entity.apsscheduleline.apsscheduleheaderid
            new CultureLineSeedItem("entity.apsscheduleline.apsscheduleheaderid", "zh-HK", "APS排程ID_hk", "APS排程ID（主子表关系，序列化为string以避免Javascript精度问题）"),

            // entity.apsscheduleline.apsschedulecode
            new CultureLineSeedItem("entity.apsscheduleline.apsschedulecode", "en-US", "APS排程编码_us", "APS排程编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.apsscheduleline.apsschedulecode
            new CultureLineSeedItem("entity.apsscheduleline.apsschedulecode", "ja-JP", "APS排程编码_jp", "APS排程编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.apsscheduleline.apsschedulecode
            new CultureLineSeedItem("entity.apsscheduleline.apsschedulecode", "zh-CN", "APS排程编码", "APS排程编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.apsscheduleline.apsschedulecode
            new CultureLineSeedItem("entity.apsscheduleline.apsschedulecode", "zh-HK", "APS排程编码_hk", "APS排程编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.apsscheduleline.apsorderid
            new CultureLineSeedItem("entity.apsscheduleline.apsorderid", "en-US", "APS订单ID_us", "APS 订单 ID（选项 TaktApsOrders/options；DictValue=Id）"),
            // entity.apsscheduleline.apsorderid
            new CultureLineSeedItem("entity.apsscheduleline.apsorderid", "ja-JP", "APS订单ID_jp", "APS 订单 ID（选项 TaktApsOrders/options；DictValue=Id）"),
            // entity.apsscheduleline.apsorderid
            new CultureLineSeedItem("entity.apsscheduleline.apsorderid", "zh-CN", "APS订单ID", "APS 订单 ID（选项 TaktApsOrders/options；DictValue=Id）"),
            // entity.apsscheduleline.apsorderid
            new CultureLineSeedItem("entity.apsscheduleline.apsorderid", "zh-HK", "APS订单ID_hk", "APS 订单 ID（选项 TaktApsOrders/options；DictValue=Id）"),

            // entity.apsscheduleline.apsoperationid
            new CultureLineSeedItem("entity.apsscheduleline.apsoperationid", "en-US", "APS工序排程ID_us", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),
            // entity.apsscheduleline.apsoperationid
            new CultureLineSeedItem("entity.apsscheduleline.apsoperationid", "ja-JP", "APS工序排程ID_jp", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),
            // entity.apsscheduleline.apsoperationid
            new CultureLineSeedItem("entity.apsscheduleline.apsoperationid", "zh-CN", "APS工序排程ID", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),
            // entity.apsscheduleline.apsoperationid
            new CultureLineSeedItem("entity.apsscheduleline.apsoperationid", "zh-HK", "APS工序排程ID_hk", "APS 工序排程 ID（选项 TaktApsOperations/options；DictValue=Id）"),

            // entity.apsscheduleline.routinglineid
            new CultureLineSeedItem("entity.apsscheduleline.routinglineid", "en-US", "工艺路线工序ID_us", "工艺路线工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.apsscheduleline.routinglineid
            new CultureLineSeedItem("entity.apsscheduleline.routinglineid", "ja-JP", "工艺路线工序ID_jp", "工艺路线工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.apsscheduleline.routinglineid
            new CultureLineSeedItem("entity.apsscheduleline.routinglineid", "zh-CN", "工艺路线工序ID", "工艺路线工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.apsscheduleline.routinglineid
            new CultureLineSeedItem("entity.apsscheduleline.routinglineid", "zh-HK", "工艺路线工序ID_hk", "工艺路线工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),

            // entity.apsscheduleline.linenumber
            new CultureLineSeedItem("entity.apsscheduleline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.apsscheduleline.linenumber
            new CultureLineSeedItem("entity.apsscheduleline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.apsscheduleline.linenumber
            new CultureLineSeedItem("entity.apsscheduleline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.apsscheduleline.linenumber
            new CultureLineSeedItem("entity.apsscheduleline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.apsscheduleline.workordercode
            new CultureLineSeedItem("entity.apsscheduleline.workordercode", "en-US", "生产工单编码_us", "生产工单编码（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.apsscheduleline.workordercode
            new CultureLineSeedItem("entity.apsscheduleline.workordercode", "ja-JP", "生产工单编码_jp", "生产工单编码（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.apsscheduleline.workordercode
            new CultureLineSeedItem("entity.apsscheduleline.workordercode", "zh-CN", "生产工单编码", "生产工单编码（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.apsscheduleline.workordercode
            new CultureLineSeedItem("entity.apsscheduleline.workordercode", "zh-HK", "生产工单编码_hk", "生产工单编码（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),

            // entity.apsscheduleline.productcode
            new CultureLineSeedItem("entity.apsscheduleline.productcode", "en-US", "产品编码_us", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.apsscheduleline.productcode
            new CultureLineSeedItem("entity.apsscheduleline.productcode", "ja-JP", "产品编码_jp", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.apsscheduleline.productcode
            new CultureLineSeedItem("entity.apsscheduleline.productcode", "zh-CN", "产品编码", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.apsscheduleline.productcode
            new CultureLineSeedItem("entity.apsscheduleline.productcode", "zh-HK", "产品编码_hk", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.apsscheduleline.productname
            new CultureLineSeedItem("entity.apsscheduleline.productname", "en-US", "产品名称_us", "产品名称"),
            // entity.apsscheduleline.productname
            new CultureLineSeedItem("entity.apsscheduleline.productname", "ja-JP", "产品名称_jp", "产品名称"),
            // entity.apsscheduleline.productname
            new CultureLineSeedItem("entity.apsscheduleline.productname", "zh-CN", "产品名称", "产品名称"),
            // entity.apsscheduleline.productname
            new CultureLineSeedItem("entity.apsscheduleline.productname", "zh-HK", "产品名称_hk", "产品名称"),

            // entity.apsscheduleline.workcentercode
            new CultureLineSeedItem("entity.apsscheduleline.workcentercode", "en-US", "工作中心编码_us", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsscheduleline.workcentercode
            new CultureLineSeedItem("entity.apsscheduleline.workcentercode", "ja-JP", "工作中心编码_jp", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsscheduleline.workcentercode
            new CultureLineSeedItem("entity.apsscheduleline.workcentercode", "zh-CN", "工作中心编码", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.apsscheduleline.workcentercode
            new CultureLineSeedItem("entity.apsscheduleline.workcentercode", "zh-HK", "工作中心编码_hk", "工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.apsscheduleline.workcenterdescription
            new CultureLineSeedItem("entity.apsscheduleline.workcenterdescription", "en-US", "工作中心描述_us", "工作中心描述"),
            // entity.apsscheduleline.workcenterdescription
            new CultureLineSeedItem("entity.apsscheduleline.workcenterdescription", "ja-JP", "工作中心描述_jp", "工作中心描述"),
            // entity.apsscheduleline.workcenterdescription
            new CultureLineSeedItem("entity.apsscheduleline.workcenterdescription", "zh-CN", "工作中心描述", "工作中心描述"),
            // entity.apsscheduleline.workcenterdescription
            new CultureLineSeedItem("entity.apsscheduleline.workcenterdescription", "zh-HK", "工作中心描述_hk", "工作中心描述"),

            // entity.apsscheduleline.processcode
            new CultureLineSeedItem("entity.apsscheduleline.processcode", "en-US", "工序编码_us", "工序编码"),
            // entity.apsscheduleline.processcode
            new CultureLineSeedItem("entity.apsscheduleline.processcode", "ja-JP", "工序编码_jp", "工序编码"),
            // entity.apsscheduleline.processcode
            new CultureLineSeedItem("entity.apsscheduleline.processcode", "zh-CN", "工序编码", "工序编码"),
            // entity.apsscheduleline.processcode
            new CultureLineSeedItem("entity.apsscheduleline.processcode", "zh-HK", "工序编码_hk", "工序编码"),

            // entity.apsscheduleline.processname
            new CultureLineSeedItem("entity.apsscheduleline.processname", "en-US", "工序名称_us", "工序名称"),
            // entity.apsscheduleline.processname
            new CultureLineSeedItem("entity.apsscheduleline.processname", "ja-JP", "工序名称_jp", "工序名称"),
            // entity.apsscheduleline.processname
            new CultureLineSeedItem("entity.apsscheduleline.processname", "zh-CN", "工序名称", "工序名称"),
            // entity.apsscheduleline.processname
            new CultureLineSeedItem("entity.apsscheduleline.processname", "zh-HK", "工序名称_hk", "工序名称"),

            // entity.apsscheduleline.processsequence
            new CultureLineSeedItem("entity.apsscheduleline.processsequence", "en-US", "工序序号_us", "工序序号"),
            // entity.apsscheduleline.processsequence
            new CultureLineSeedItem("entity.apsscheduleline.processsequence", "ja-JP", "工序序号_jp", "工序序号"),
            // entity.apsscheduleline.processsequence
            new CultureLineSeedItem("entity.apsscheduleline.processsequence", "zh-CN", "工序序号", "工序序号"),
            // entity.apsscheduleline.processsequence
            new CultureLineSeedItem("entity.apsscheduleline.processsequence", "zh-HK", "工序序号_hk", "工序序号"),

            // entity.apsscheduleline.processstandardst
            new CultureLineSeedItem("entity.apsscheduleline.processstandardst", "en-US", "工序标准ST值_us", "工序标准ST值"),
            // entity.apsscheduleline.processstandardst
            new CultureLineSeedItem("entity.apsscheduleline.processstandardst", "ja-JP", "工序标准ST值_jp", "工序标准ST值"),
            // entity.apsscheduleline.processstandardst
            new CultureLineSeedItem("entity.apsscheduleline.processstandardst", "zh-CN", "工序标准ST值", "工序标准ST值"),
            // entity.apsscheduleline.processstandardst
            new CultureLineSeedItem("entity.apsscheduleline.processstandardst", "zh-HK", "工序标准ST值_hk", "工序标准ST值"),

            // entity.apsscheduleline.processstandardstunit
            new CultureLineSeedItem("entity.apsscheduleline.processstandardstunit", "en-US", "工序标准ST单位_us", "工序标准ST单位（0=秒/件，1=Shot/件，2=Point/件，3=分钟/件，4=小时/件）"),
            // entity.apsscheduleline.processstandardstunit
            new CultureLineSeedItem("entity.apsscheduleline.processstandardstunit", "ja-JP", "工序标准ST单位_jp", "工序标准ST单位（0=秒/件，1=Shot/件，2=Point/件，3=分钟/件，4=小时/件）"),
            // entity.apsscheduleline.processstandardstunit
            new CultureLineSeedItem("entity.apsscheduleline.processstandardstunit", "zh-CN", "工序标准ST单位", "工序标准ST单位（0=秒/件，1=Shot/件，2=Point/件，3=分钟/件，4=小时/件）"),
            // entity.apsscheduleline.processstandardstunit
            new CultureLineSeedItem("entity.apsscheduleline.processstandardstunit", "zh-HK", "工序标准ST单位_hk", "工序标准ST单位（0=秒/件，1=Shot/件，2=Point/件，3=分钟/件，4=小时/件）"),

            // entity.apsscheduleline.extraminutes
            new CultureLineSeedItem("entity.apsscheduleline.extraminutes", "en-US", "额外时间_us", "额外时间（分钟），如换模、调试、清洁等准备时间"),
            // entity.apsscheduleline.extraminutes
            new CultureLineSeedItem("entity.apsscheduleline.extraminutes", "ja-JP", "额外时间_jp", "额外时间（分钟），如换模、调试、清洁等准备时间"),
            // entity.apsscheduleline.extraminutes
            new CultureLineSeedItem("entity.apsscheduleline.extraminutes", "zh-CN", "额外时间", "额外时间（分钟），如换模、调试、清洁等准备时间"),
            // entity.apsscheduleline.extraminutes
            new CultureLineSeedItem("entity.apsscheduleline.extraminutes", "zh-HK", "额外时间_hk", "额外时间（分钟），如换模、调试、清洁等准备时间"),

            // entity.apsscheduleline.planquantity
            new CultureLineSeedItem("entity.apsscheduleline.planquantity", "en-US", "计划数量_us", "计划数量"),
            // entity.apsscheduleline.planquantity
            new CultureLineSeedItem("entity.apsscheduleline.planquantity", "ja-JP", "计划数量_jp", "计划数量"),
            // entity.apsscheduleline.planquantity
            new CultureLineSeedItem("entity.apsscheduleline.planquantity", "zh-CN", "计划数量", "计划数量"),
            // entity.apsscheduleline.planquantity
            new CultureLineSeedItem("entity.apsscheduleline.planquantity", "zh-HK", "计划数量_hk", "计划数量"),

            // entity.apsscheduleline.planstarttime
            new CultureLineSeedItem("entity.apsscheduleline.planstarttime", "en-US", "计划开始时间_us", "计划开始时间"),
            // entity.apsscheduleline.planstarttime
            new CultureLineSeedItem("entity.apsscheduleline.planstarttime", "ja-JP", "计划开始时间_jp", "计划开始时间"),
            // entity.apsscheduleline.planstarttime
            new CultureLineSeedItem("entity.apsscheduleline.planstarttime", "zh-CN", "计划开始时间", "计划开始时间"),
            // entity.apsscheduleline.planstarttime
            new CultureLineSeedItem("entity.apsscheduleline.planstarttime", "zh-HK", "计划开始时间_hk", "计划开始时间"),

            // entity.apsscheduleline.planendtime
            new CultureLineSeedItem("entity.apsscheduleline.planendtime", "en-US", "计划结束时间_us", "计划结束时间"),
            // entity.apsscheduleline.planendtime
            new CultureLineSeedItem("entity.apsscheduleline.planendtime", "ja-JP", "计划结束时间_jp", "计划结束时间"),
            // entity.apsscheduleline.planendtime
            new CultureLineSeedItem("entity.apsscheduleline.planendtime", "zh-CN", "计划结束时间", "计划结束时间"),
            // entity.apsscheduleline.planendtime
            new CultureLineSeedItem("entity.apsscheduleline.planendtime", "zh-HK", "计划结束时间_hk", "计划结束时间"),

            // entity.apsscheduleline.actualstarttime
            new CultureLineSeedItem("entity.apsscheduleline.actualstarttime", "en-US", "实际开始时间_us", "实际开始时间"),
            // entity.apsscheduleline.actualstarttime
            new CultureLineSeedItem("entity.apsscheduleline.actualstarttime", "ja-JP", "实际开始时间_jp", "实际开始时间"),
            // entity.apsscheduleline.actualstarttime
            new CultureLineSeedItem("entity.apsscheduleline.actualstarttime", "zh-CN", "实际开始时间", "实际开始时间"),
            // entity.apsscheduleline.actualstarttime
            new CultureLineSeedItem("entity.apsscheduleline.actualstarttime", "zh-HK", "实际开始时间_hk", "实际开始时间"),

            // entity.apsscheduleline.actualendtime
            new CultureLineSeedItem("entity.apsscheduleline.actualendtime", "en-US", "实际结束时间_us", "实际结束时间"),
            // entity.apsscheduleline.actualendtime
            new CultureLineSeedItem("entity.apsscheduleline.actualendtime", "ja-JP", "实际结束时间_jp", "实际结束时间"),
            // entity.apsscheduleline.actualendtime
            new CultureLineSeedItem("entity.apsscheduleline.actualendtime", "zh-CN", "实际结束时间", "实际结束时间"),
            // entity.apsscheduleline.actualendtime
            new CultureLineSeedItem("entity.apsscheduleline.actualendtime", "zh-HK", "实际结束时间_hk", "实际结束时间"),

            // entity.apsscheduleline.processstatus
            new CultureLineSeedItem("entity.apsscheduleline.processstatus", "en-US", "工序状态_us", "工序状态（0=未开始，1=准备中，2=加工中，3=已完工，4=已暂停，5=已取消）"),
            // entity.apsscheduleline.processstatus
            new CultureLineSeedItem("entity.apsscheduleline.processstatus", "ja-JP", "工序状态_jp", "工序状态（0=未开始，1=准备中，2=加工中，3=已完工，4=已暂停，5=已取消）"),
            // entity.apsscheduleline.processstatus
            new CultureLineSeedItem("entity.apsscheduleline.processstatus", "zh-CN", "工序状态", "工序状态（0=未开始，1=准备中，2=加工中，3=已完工，4=已暂停，5=已取消）"),
            // entity.apsscheduleline.processstatus
            new CultureLineSeedItem("entity.apsscheduleline.processstatus", "zh-HK", "工序状态_hk", "工序状态（0=未开始，1=准备中，2=加工中，3=已完工，4=已暂停，5=已取消）"),

            // entity.apsscheduleline.priority
            new CultureLineSeedItem("entity.apsscheduleline.priority", "en-US", "优先级_us", "优先级（0=普通，1=紧急，2=特急）"),
            // entity.apsscheduleline.priority
            new CultureLineSeedItem("entity.apsscheduleline.priority", "ja-JP", "优先级_jp", "优先级（0=普通，1=紧急，2=特急）"),
            // entity.apsscheduleline.priority
            new CultureLineSeedItem("entity.apsscheduleline.priority", "zh-CN", "优先级", "优先级（0=普通，1=紧急，2=特急）"),
            // entity.apsscheduleline.priority
            new CultureLineSeedItem("entity.apsscheduleline.priority", "zh-HK", "优先级_hk", "优先级（0=普通，1=紧急，2=特急）"),

            // entity.apsscheduleline.isobsolete
            new CultureLineSeedItem("entity.apsscheduleline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.apsscheduleline.isobsolete
            new CultureLineSeedItem("entity.apsscheduleline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.apsscheduleline.isobsolete
            new CultureLineSeedItem("entity.apsscheduleline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.apsscheduleline.isobsolete
            new CultureLineSeedItem("entity.apsscheduleline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.apsscheduleline.schedule
            new CultureLineSeedItem("entity.apsscheduleline.schedule", "en-US", "APS排程主表_us", "APS排程主表（主表）"),
            // entity.apsscheduleline.schedule
            new CultureLineSeedItem("entity.apsscheduleline.schedule", "ja-JP", "APS排程主表_jp", "APS排程主表（主表）"),
            // entity.apsscheduleline.schedule
            new CultureLineSeedItem("entity.apsscheduleline.schedule", "zh-CN", "APS排程主表", "APS排程主表（主表）"),
            // entity.apsscheduleline.schedule
            new CultureLineSeedItem("entity.apsscheduleline.schedule", "zh-HK", "APS排程主表_hk", "APS排程主表（主表）"),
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
        cultureLine.ResourceGroup = "Aps";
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
