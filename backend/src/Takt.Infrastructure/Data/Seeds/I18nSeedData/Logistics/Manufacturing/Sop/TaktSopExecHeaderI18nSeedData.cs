// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopExecHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopExecHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop;

/// <summary>
/// TaktSopExecHeader 实体国际化翻译种子（键前缀 entity.sopexecheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopExecHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopExecHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopexecheader 实体翻译...", tenantCode);

        foreach (var item in GetSopExecHeaderTranslations())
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

        TaktLogger.Information("TaktSopExecHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopExecHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopexecheader._self / entity.sopexecheader.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopExecHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopexecheader._self
            new CultureLineSeedItem("entity.sopexecheader._self", "en-US", "Sop Exec Header Information_us", "实体名称"),
            // entity.sopexecheader._self
            new CultureLineSeedItem("entity.sopexecheader._self", "ja-JP", "SOP 工位执行追溯信息_jp", "实体名称"),
            // entity.sopexecheader._self
            new CultureLineSeedItem("entity.sopexecheader._self", "zh-CN", "SOP 工位执行追溯信息", "实体名称"),
            // entity.sopexecheader._self
            new CultureLineSeedItem("entity.sopexecheader._self", "zh-HK", "SOP 工位执行追溯信息_hk", "实体名称"),

            // entity.sopexecheader.productionorderid
            new CultureLineSeedItem("entity.sopexecheader.productionorderid", "en-US", "生产工单ID_us", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),
            // entity.sopexecheader.productionorderid
            new CultureLineSeedItem("entity.sopexecheader.productionorderid", "ja-JP", "生产工单ID_jp", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),
            // entity.sopexecheader.productionorderid
            new CultureLineSeedItem("entity.sopexecheader.productionorderid", "zh-CN", "生产工单ID", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),
            // entity.sopexecheader.productionorderid
            new CultureLineSeedItem("entity.sopexecheader.productionorderid", "zh-HK", "生产工单ID_hk", "生产工单 ID（选项 TaktProductionOrders/options；DictValue=Id）"),

            // entity.sopexecheader.workordercode
            new CultureLineSeedItem("entity.sopexecheader.workordercode", "en-US", "工单号_us", "MES 工单号（冗余，便于追溯查询）"),
            // entity.sopexecheader.workordercode
            new CultureLineSeedItem("entity.sopexecheader.workordercode", "ja-JP", "工单号_jp", "MES 工单号（冗余，便于追溯查询）"),
            // entity.sopexecheader.workordercode
            new CultureLineSeedItem("entity.sopexecheader.workordercode", "zh-CN", "工单号", "MES 工单号（冗余，便于追溯查询）"),
            // entity.sopexecheader.workordercode
            new CultureLineSeedItem("entity.sopexecheader.workordercode", "zh-HK", "工单号_hk", "MES 工单号（冗余，便于追溯查询）"),

            // entity.sopexecheader.serialnumber
            new CultureLineSeedItem("entity.sopexecheader.serialnumber", "en-US", "产品序列号_us", "产品序列号 SN"),
            // entity.sopexecheader.serialnumber
            new CultureLineSeedItem("entity.sopexecheader.serialnumber", "ja-JP", "产品序列号_jp", "产品序列号 SN"),
            // entity.sopexecheader.serialnumber
            new CultureLineSeedItem("entity.sopexecheader.serialnumber", "zh-CN", "产品序列号", "产品序列号 SN"),
            // entity.sopexecheader.serialnumber
            new CultureLineSeedItem("entity.sopexecheader.serialnumber", "zh-HK", "产品序列号_hk", "产品序列号 SN"),

            // entity.sopexecheader.materialcode
            new CultureLineSeedItem("entity.sopexecheader.materialcode", "en-US", "物料编码_us", "产品/机种物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopexecheader.materialcode
            new CultureLineSeedItem("entity.sopexecheader.materialcode", "ja-JP", "物料编码_jp", "产品/机种物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopexecheader.materialcode
            new CultureLineSeedItem("entity.sopexecheader.materialcode", "zh-CN", "物料编码", "产品/机种物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopexecheader.materialcode
            new CultureLineSeedItem("entity.sopexecheader.materialcode", "zh-HK", "物料编码_hk", "产品/机种物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.sopexecheader.routinglineid
            new CultureLineSeedItem("entity.sopexecheader.routinglineid", "en-US", "工序ID_us", "工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.sopexecheader.routinglineid
            new CultureLineSeedItem("entity.sopexecheader.routinglineid", "ja-JP", "工序ID_jp", "工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.sopexecheader.routinglineid
            new CultureLineSeedItem("entity.sopexecheader.routinglineid", "zh-CN", "工序ID", "工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.sopexecheader.routinglineid
            new CultureLineSeedItem("entity.sopexecheader.routinglineid", "zh-HK", "工序ID_hk", "工序 ID（选项 TaktRoutingLines/options；DictValue=Id）"),

            // entity.sopexecheader.processsegmenttype
            new CultureLineSeedItem("entity.sopexecheader.processsegmenttype", "en-US", "工艺段类型_us", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),
            // entity.sopexecheader.processsegmenttype
            new CultureLineSeedItem("entity.sopexecheader.processsegmenttype", "ja-JP", "工艺段类型_jp", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),
            // entity.sopexecheader.processsegmenttype
            new CultureLineSeedItem("entity.sopexecheader.processsegmenttype", "zh-CN", "工艺段类型", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),
            // entity.sopexecheader.processsegmenttype
            new CultureLineSeedItem("entity.sopexecheader.processsegmenttype", "zh-HK", "工艺段类型_hk", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),

            // entity.sopexecheader.workstationid
            new CultureLineSeedItem("entity.sopexecheader.workstationid", "en-US", "工位ID_us", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopexecheader.workstationid
            new CultureLineSeedItem("entity.sopexecheader.workstationid", "ja-JP", "工位ID_jp", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopexecheader.workstationid
            new CultureLineSeedItem("entity.sopexecheader.workstationid", "zh-CN", "工位ID", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopexecheader.workstationid
            new CultureLineSeedItem("entity.sopexecheader.workstationid", "zh-HK", "工位ID_hk", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),

            // entity.sopexecheader.employeeid
            new CultureLineSeedItem("entity.sopexecheader.employeeid", "en-US", "员工ID_us", "员工 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.sopexecheader.employeeid
            new CultureLineSeedItem("entity.sopexecheader.employeeid", "ja-JP", "员工ID_jp", "员工 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.sopexecheader.employeeid
            new CultureLineSeedItem("entity.sopexecheader.employeeid", "zh-CN", "员工ID", "员工 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.sopexecheader.employeeid
            new CultureLineSeedItem("entity.sopexecheader.employeeid", "zh-HK", "员工ID_hk", "员工 ID（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.sopexecheader.employeename
            new CultureLineSeedItem("entity.sopexecheader.employeename", "en-US", "员工名称_us", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.sopexecheader.employeename
            new CultureLineSeedItem("entity.sopexecheader.employeename", "ja-JP", "员工名称_jp", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.sopexecheader.employeename
            new CultureLineSeedItem("entity.sopexecheader.employeename", "zh-CN", "员工名称", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.sopexecheader.employeename
            new CultureLineSeedItem("entity.sopexecheader.employeename", "zh-HK", "员工名称_hk", "员工名称（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.sopexecheader.sopdocheaderid
            new CultureLineSeedItem("entity.sopexecheader.sopdocheaderid", "en-US", "SOP主档ID_us", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopexecheader.sopdocheaderid
            new CultureLineSeedItem("entity.sopexecheader.sopdocheaderid", "ja-JP", "SOP主档ID_jp", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopexecheader.sopdocheaderid
            new CultureLineSeedItem("entity.sopexecheader.sopdocheaderid", "zh-CN", "SOP主档ID", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),
            // entity.sopexecheader.sopdocheaderid
            new CultureLineSeedItem("entity.sopexecheader.sopdocheaderid", "zh-HK", "SOP主档ID_hk", "SOP 主档 ID（选项 TaktSopDocHeaders/options；DictValue=Id）"),

            // entity.sopexecheader.sopdocrevisionid
            new CultureLineSeedItem("entity.sopexecheader.sopdocrevisionid", "en-US", "SOP版本ID_us", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopexecheader.sopdocrevisionid
            new CultureLineSeedItem("entity.sopexecheader.sopdocrevisionid", "ja-JP", "SOP版本ID_jp", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopexecheader.sopdocrevisionid
            new CultureLineSeedItem("entity.sopexecheader.sopdocrevisionid", "zh-CN", "SOP版本ID", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopexecheader.sopdocrevisionid
            new CultureLineSeedItem("entity.sopexecheader.sopdocrevisionid", "zh-HK", "SOP版本ID_hk", "SOP 版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),

            // entity.sopexecheader.revision
            new CultureLineSeedItem("entity.sopexecheader.revision", "en-US", "版本号快照_us", "版本号快照"),
            // entity.sopexecheader.revision
            new CultureLineSeedItem("entity.sopexecheader.revision", "ja-JP", "版本号快照_jp", "版本号快照"),
            // entity.sopexecheader.revision
            new CultureLineSeedItem("entity.sopexecheader.revision", "zh-CN", "版本号快照", "版本号快照"),
            // entity.sopexecheader.revision
            new CultureLineSeedItem("entity.sopexecheader.revision", "zh-HK", "版本号快照_hk", "版本号快照"),

            // entity.sopexecheader.startedat
            new CultureLineSeedItem("entity.sopexecheader.startedat", "en-US", "开始时间_us", "开始时间"),
            // entity.sopexecheader.startedat
            new CultureLineSeedItem("entity.sopexecheader.startedat", "ja-JP", "开始时间_jp", "开始时间"),
            // entity.sopexecheader.startedat
            new CultureLineSeedItem("entity.sopexecheader.startedat", "zh-CN", "开始时间", "开始时间"),
            // entity.sopexecheader.startedat
            new CultureLineSeedItem("entity.sopexecheader.startedat", "zh-HK", "开始时间_hk", "开始时间"),

            // entity.sopexecheader.endedat
            new CultureLineSeedItem("entity.sopexecheader.endedat", "en-US", "结束时间_us", "结束时间"),
            // entity.sopexecheader.endedat
            new CultureLineSeedItem("entity.sopexecheader.endedat", "ja-JP", "结束时间_jp", "结束时间"),
            // entity.sopexecheader.endedat
            new CultureLineSeedItem("entity.sopexecheader.endedat", "zh-CN", "结束时间", "结束时间"),
            // entity.sopexecheader.endedat
            new CultureLineSeedItem("entity.sopexecheader.endedat", "zh-HK", "结束时间_hk", "结束时间"),

            // entity.sopexecheader.selfcheckresult
            new CultureLineSeedItem("entity.sopexecheader.selfcheckresult", "en-US", "自检结果_us", "自检结果（字典 logistics_manufacturing_sop_check_result；1=合格，2=不合格，3=不适用/跳过）"),
            // entity.sopexecheader.selfcheckresult
            new CultureLineSeedItem("entity.sopexecheader.selfcheckresult", "ja-JP", "自检结果_jp", "自检结果（字典 logistics_manufacturing_sop_check_result；1=合格，2=不合格，3=不适用/跳过）"),
            // entity.sopexecheader.selfcheckresult
            new CultureLineSeedItem("entity.sopexecheader.selfcheckresult", "zh-CN", "自检结果", "自检结果（字典 logistics_manufacturing_sop_check_result；1=合格，2=不合格，3=不适用/跳过）"),
            // entity.sopexecheader.selfcheckresult
            new CultureLineSeedItem("entity.sopexecheader.selfcheckresult", "zh-HK", "自检结果_hk", "自检结果（字典 logistics_manufacturing_sop_check_result；1=合格，2=不合格，3=不适用/跳过）"),

            // entity.sopexecheader.execstatus
            new CultureLineSeedItem("entity.sopexecheader.execstatus", "en-US", "执行状态_us", "执行状态（字典 logistics_manufacturing_sop_exec_status；1=进行中，2=完成，3=中断）"),
            // entity.sopexecheader.execstatus
            new CultureLineSeedItem("entity.sopexecheader.execstatus", "ja-JP", "执行状态_jp", "执行状态（字典 logistics_manufacturing_sop_exec_status；1=进行中，2=完成，3=中断）"),
            // entity.sopexecheader.execstatus
            new CultureLineSeedItem("entity.sopexecheader.execstatus", "zh-CN", "执行状态", "执行状态（字典 logistics_manufacturing_sop_exec_status；1=进行中，2=完成，3=中断）"),
            // entity.sopexecheader.execstatus
            new CultureLineSeedItem("entity.sopexecheader.execstatus", "zh-HK", "执行状态_hk", "执行状态（字典 logistics_manufacturing_sop_exec_status；1=进行中，2=完成，3=中断）"),

            // entity.sopexecheader.currentsopdocstepid
            new CultureLineSeedItem("entity.sopexecheader.currentsopdocstepid", "en-US", "当前工步ID_us", "当前工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopexecheader.currentsopdocstepid
            new CultureLineSeedItem("entity.sopexecheader.currentsopdocstepid", "ja-JP", "当前工步ID_jp", "当前工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopexecheader.currentsopdocstepid
            new CultureLineSeedItem("entity.sopexecheader.currentsopdocstepid", "zh-CN", "当前工步ID", "当前工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopexecheader.currentsopdocstepid
            new CultureLineSeedItem("entity.sopexecheader.currentsopdocstepid", "zh-HK", "当前工步ID_hk", "当前工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),

            // entity.sopexecheader.workstation
            new CultureLineSeedItem("entity.sopexecheader.workstation", "en-US", "工位_us", "工位"),
            // entity.sopexecheader.workstation
            new CultureLineSeedItem("entity.sopexecheader.workstation", "ja-JP", "工位_jp", "工位"),
            // entity.sopexecheader.workstation
            new CultureLineSeedItem("entity.sopexecheader.workstation", "zh-CN", "工位", "工位"),
            // entity.sopexecheader.workstation
            new CultureLineSeedItem("entity.sopexecheader.workstation", "zh-HK", "工位_hk", "工位"),

            // entity.sopexecheader.sopdocheader
            new CultureLineSeedItem("entity.sopexecheader.sopdocheader", "en-US", "SOP 文档头_us", "SOP 文档头"),
            // entity.sopexecheader.sopdocheader
            new CultureLineSeedItem("entity.sopexecheader.sopdocheader", "ja-JP", "SOP 文档头_jp", "SOP 文档头"),
            // entity.sopexecheader.sopdocheader
            new CultureLineSeedItem("entity.sopexecheader.sopdocheader", "zh-CN", "SOP 文档头", "SOP 文档头"),
            // entity.sopexecheader.sopdocheader
            new CultureLineSeedItem("entity.sopexecheader.sopdocheader", "zh-HK", "SOP 文档头_hk", "SOP 文档头"),

            // entity.sopexecheader.steps
            new CultureLineSeedItem("entity.sopexecheader.steps", "en-US", "工步执行明细_us", "工步执行明细"),
            // entity.sopexecheader.steps
            new CultureLineSeedItem("entity.sopexecheader.steps", "ja-JP", "工步执行明细_jp", "工步执行明细"),
            // entity.sopexecheader.steps
            new CultureLineSeedItem("entity.sopexecheader.steps", "zh-CN", "工步执行明细", "工步执行明细"),
            // entity.sopexecheader.steps
            new CultureLineSeedItem("entity.sopexecheader.steps", "zh-HK", "工步执行明细_hk", "工步执行明细"),

            // entity.sopexecheader.scans
            new CultureLineSeedItem("entity.sopexecheader.scans", "en-US", "扫码记录_us", "扫码记录"),
            // entity.sopexecheader.scans
            new CultureLineSeedItem("entity.sopexecheader.scans", "ja-JP", "扫码记录_jp", "扫码记录"),
            // entity.sopexecheader.scans
            new CultureLineSeedItem("entity.sopexecheader.scans", "zh-CN", "扫码记录", "扫码记录"),
            // entity.sopexecheader.scans
            new CultureLineSeedItem("entity.sopexecheader.scans", "zh-HK", "扫码记录_hk", "扫码记录"),

            // entity.sopexecheader.arguments
            new CultureLineSeedItem("entity.sopexecheader.arguments", "en-US", "作业参数_us", "作业参数"),
            // entity.sopexecheader.arguments
            new CultureLineSeedItem("entity.sopexecheader.arguments", "ja-JP", "作业参数_jp", "作业参数"),
            // entity.sopexecheader.arguments
            new CultureLineSeedItem("entity.sopexecheader.arguments", "zh-CN", "作业参数", "作业参数"),
            // entity.sopexecheader.arguments
            new CultureLineSeedItem("entity.sopexecheader.arguments", "zh-HK", "作业参数_hk", "作业参数"),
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
        cultureLine.ResourceGroup = "Sop";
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
