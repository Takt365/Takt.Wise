// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Defect
// 文件名称：TaktPcbaInspectionLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaInspectionLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPcbaInspectionLine 实体国际化翻译种子（键前缀 entity.pcbainspectionline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaInspectionLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaInspectionLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbainspectionline 实体翻译...", tenantCode);

        foreach (var item in GetPcbaInspectionLineTranslations())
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

        TaktLogger.Information("TaktPcbaInspectionLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaInspectionLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbainspectionline._self / entity.pcbainspectionline.{{field}}；ResourceGroup=Defect；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaInspectionLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbainspectionline._self
            new CultureLineSeedItem("entity.pcbainspectionline._self", "en-US", "Pcba Inspection Line Information_us", "实体名称"),
            // entity.pcbainspectionline._self
            new CultureLineSeedItem("entity.pcbainspectionline._self", "ja-JP", "PCBA检查明细信息_jp", "实体名称"),
            // entity.pcbainspectionline._self
            new CultureLineSeedItem("entity.pcbainspectionline._self", "zh-CN", "PCBA检查明细信息", "实体名称"),
            // entity.pcbainspectionline._self
            new CultureLineSeedItem("entity.pcbainspectionline._self", "zh-HK", "PCBA检查明细信息_hk", "实体名称"),

            // entity.pcbainspectionline.pcbainspectionheaderid
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheaderid", "en-US", "PCBA检查ID_us", "PCBA检查日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.pcbainspectionline.pcbainspectionheaderid
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheaderid", "ja-JP", "PCBA检查ID_jp", "PCBA检查日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.pcbainspectionline.pcbainspectionheaderid
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheaderid", "zh-CN", "PCBA检查ID", "PCBA检查日报ID（主表主键,序列化为string以避免Javascript精度问题）"),
            // entity.pcbainspectionline.pcbainspectionheaderid
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheaderid", "zh-HK", "PCBA检查ID_hk", "PCBA检查日报ID（主表主键,序列化为string以避免Javascript精度问题）"),

            // entity.pcbainspectionline.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionline.prodordercode", "en-US", "工单号_us", "工单号（冗余字段,便于查询）"),
            // entity.pcbainspectionline.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionline.prodordercode", "ja-JP", "工单号_jp", "工单号（冗余字段,便于查询）"),
            // entity.pcbainspectionline.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionline.prodordercode", "zh-CN", "工单号", "工单号（冗余字段,便于查询）"),
            // entity.pcbainspectionline.prodordercode
            new CultureLineSeedItem("entity.pcbainspectionline.prodordercode", "zh-HK", "工单号_hk", "工单号（冗余字段,便于查询）"),

            // entity.pcbainspectionline.linenumber
            new CultureLineSeedItem("entity.pcbainspectionline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.pcbainspectionline.linenumber
            new CultureLineSeedItem("entity.pcbainspectionline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.pcbainspectionline.linenumber
            new CultureLineSeedItem("entity.pcbainspectionline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.pcbainspectionline.linenumber
            new CultureLineSeedItem("entity.pcbainspectionline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.pcbainspectionline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbainspectionline.pcbaboardtype", "en-US", "PCBA板别_us", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),
            // entity.pcbainspectionline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbainspectionline.pcbaboardtype", "ja-JP", "PCBA板别_jp", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),
            // entity.pcbainspectionline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbainspectionline.pcbaboardtype", "zh-CN", "PCBA板别", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),
            // entity.pcbainspectionline.pcbaboardtype
            new CultureLineSeedItem("entity.pcbainspectionline.pcbaboardtype", "zh-HK", "PCBA板别_hk", "PCBA板别（字典 logistics_manufacturing_pcba_function；存 DictValue）"),

            // entity.pcbainspectionline.visualinspectionline
            new CultureLineSeedItem("entity.pcbainspectionline.visualinspectionline", "en-US", "目视线别_us", "目视线别（字典 logistics_manufacturing_visual_inspection_line_category；存 DictValue）"),
            // entity.pcbainspectionline.visualinspectionline
            new CultureLineSeedItem("entity.pcbainspectionline.visualinspectionline", "ja-JP", "目视线别_jp", "目视线别（字典 logistics_manufacturing_visual_inspection_line_category；存 DictValue）"),
            // entity.pcbainspectionline.visualinspectionline
            new CultureLineSeedItem("entity.pcbainspectionline.visualinspectionline", "zh-CN", "目视线别", "目视线别（字典 logistics_manufacturing_visual_inspection_line_category；存 DictValue）"),
            // entity.pcbainspectionline.visualinspectionline
            new CultureLineSeedItem("entity.pcbainspectionline.visualinspectionline", "zh-HK", "目视线别_hk", "目视线别（字典 logistics_manufacturing_visual_inspection_line_category；存 DictValue）"),

            // entity.pcbainspectionline.aoiline
            new CultureLineSeedItem("entity.pcbainspectionline.aoiline", "en-US", "AOI线别_us", "AOI线别（字典 logistics_manufacturing_aoi_inspection_line_category；存 DictValue）"),
            // entity.pcbainspectionline.aoiline
            new CultureLineSeedItem("entity.pcbainspectionline.aoiline", "ja-JP", "AOI线别_jp", "AOI线别（字典 logistics_manufacturing_aoi_inspection_line_category；存 DictValue）"),
            // entity.pcbainspectionline.aoiline
            new CultureLineSeedItem("entity.pcbainspectionline.aoiline", "zh-CN", "AOI线别", "AOI线别（字典 logistics_manufacturing_aoi_inspection_line_category；存 DictValue）"),
            // entity.pcbainspectionline.aoiline
            new CultureLineSeedItem("entity.pcbainspectionline.aoiline", "zh-HK", "AOI线别_hk", "AOI线别（字典 logistics_manufacturing_aoi_inspection_line_category；存 DictValue）"),

            // entity.pcbainspectionline.bsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.bsideassemblydate", "en-US", "B面实装日期_us", "B面实装日期"),
            // entity.pcbainspectionline.bsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.bsideassemblydate", "ja-JP", "B面实装日期_jp", "B面实装日期"),
            // entity.pcbainspectionline.bsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.bsideassemblydate", "zh-CN", "B面实装日期", "B面实装日期"),
            // entity.pcbainspectionline.bsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.bsideassemblydate", "zh-HK", "B面实装日期_hk", "B面实装日期"),

            // entity.pcbainspectionline.tsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.tsideassemblydate", "en-US", "T面实装日期_us", "T面实装日期"),
            // entity.pcbainspectionline.tsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.tsideassemblydate", "ja-JP", "T面实装日期_jp", "T面实装日期"),
            // entity.pcbainspectionline.tsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.tsideassemblydate", "zh-CN", "T面实装日期", "T面实装日期"),
            // entity.pcbainspectionline.tsideassemblydate
            new CultureLineSeedItem("entity.pcbainspectionline.tsideassemblydate", "zh-HK", "T面实装日期_hk", "T面实装日期"),

            // entity.pcbainspectionline.shiftno
            new CultureLineSeedItem("entity.pcbainspectionline.shiftno", "en-US", "班次_us", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbainspectionline.shiftno
            new CultureLineSeedItem("entity.pcbainspectionline.shiftno", "ja-JP", "班次_jp", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbainspectionline.shiftno
            new CultureLineSeedItem("entity.pcbainspectionline.shiftno", "zh-CN", "班次", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.pcbainspectionline.shiftno
            new CultureLineSeedItem("entity.pcbainspectionline.shiftno", "zh-HK", "班次_hk", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),

            // entity.pcbainspectionline.inspectorid
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorid", "en-US", "检查员ID_us", "检查员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbainspectionline.inspectorid
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorid", "ja-JP", "检查员ID_jp", "检查员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbainspectionline.inspectorid
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorid", "zh-CN", "检查员ID", "检查员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.pcbainspectionline.inspectorid
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorid", "zh-HK", "检查员ID_hk", "检查员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.pcbainspectionline.inspectorname
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorname", "en-US", "检查员名称_us", "检查员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbainspectionline.inspectorname
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorname", "ja-JP", "检查员名称_jp", "检查员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbainspectionline.inspectorname
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorname", "zh-CN", "检查员名称", "检查员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.pcbainspectionline.inspectorname
            new CultureLineSeedItem("entity.pcbainspectionline.inspectorname", "zh-HK", "检查员名称_hk", "检查员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.pcbainspectionline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbainspectionline.dailycompletedqty", "en-US", "当日完成数量_us", "当日完成数量"),
            // entity.pcbainspectionline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbainspectionline.dailycompletedqty", "ja-JP", "当日完成数量_jp", "当日完成数量"),
            // entity.pcbainspectionline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbainspectionline.dailycompletedqty", "zh-CN", "当日完成数量", "当日完成数量"),
            // entity.pcbainspectionline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbainspectionline.dailycompletedqty", "zh-HK", "当日完成数量_hk", "当日完成数量"),

            // entity.pcbainspectionline.inspectionqty
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionqty", "en-US", "检查数量_us", "检查数量"),
            // entity.pcbainspectionline.inspectionqty
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionqty", "ja-JP", "检查数量_jp", "检查数量"),
            // entity.pcbainspectionline.inspectionqty
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionqty", "zh-CN", "检查数量", "检查数量"),
            // entity.pcbainspectionline.inspectionqty
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionqty", "zh-HK", "检查数量_hk", "检查数量"),

            // entity.pcbainspectionline.inspectionstatus
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionstatus", "en-US", "检查状态_us", "检查状态（字典 logistics_manufacturing_pcba_inspection_status；1=检查中 2=测试中 3=检查完成 4=测试完成）"),
            // entity.pcbainspectionline.inspectionstatus
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionstatus", "ja-JP", "检查状态_jp", "检查状态（字典 logistics_manufacturing_pcba_inspection_status；1=检查中 2=测试中 3=检查完成 4=测试完成）"),
            // entity.pcbainspectionline.inspectionstatus
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionstatus", "zh-CN", "检查状态", "检查状态（字典 logistics_manufacturing_pcba_inspection_status；1=检查中 2=测试中 3=检查完成 4=测试完成）"),
            // entity.pcbainspectionline.inspectionstatus
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionstatus", "zh-HK", "检查状态_hk", "检查状态（字典 logistics_manufacturing_pcba_inspection_status；1=检查中 2=测试中 3=检查完成 4=测试完成）"),

            // entity.pcbainspectionline.teamcode
            new CultureLineSeedItem("entity.pcbainspectionline.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbainspectionline.teamcode
            new CultureLineSeedItem("entity.pcbainspectionline.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbainspectionline.teamcode
            new CultureLineSeedItem("entity.pcbainspectionline.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),
            // entity.pcbainspectionline.teamcode
            new CultureLineSeedItem("entity.pcbainspectionline.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode）"),

            // entity.pcbainspectionline.inspectionworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionworkhours", "en-US", "检查工数_us", "检查工数"),
            // entity.pcbainspectionline.inspectionworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionworkhours", "ja-JP", "检查工数_jp", "检查工数"),
            // entity.pcbainspectionline.inspectionworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionworkhours", "zh-CN", "检查工数", "检查工数"),
            // entity.pcbainspectionline.inspectionworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.inspectionworkhours", "zh-HK", "检查工数_hk", "检查工数"),

            // entity.pcbainspectionline.aoiworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.aoiworkhours", "en-US", "AOI工数_us", "AOI工数"),
            // entity.pcbainspectionline.aoiworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.aoiworkhours", "ja-JP", "AOI工数_jp", "AOI工数"),
            // entity.pcbainspectionline.aoiworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.aoiworkhours", "zh-CN", "AOI工数", "AOI工数"),
            // entity.pcbainspectionline.aoiworkhours
            new CultureLineSeedItem("entity.pcbainspectionline.aoiworkhours", "zh-HK", "AOI工数_hk", "AOI工数"),

            // entity.pcbainspectionline.defectqty
            new CultureLineSeedItem("entity.pcbainspectionline.defectqty", "en-US", "不良数量_us", "不良数量"),
            // entity.pcbainspectionline.defectqty
            new CultureLineSeedItem("entity.pcbainspectionline.defectqty", "ja-JP", "不良数量_jp", "不良数量"),
            // entity.pcbainspectionline.defectqty
            new CultureLineSeedItem("entity.pcbainspectionline.defectqty", "zh-CN", "不良数量", "不良数量"),
            // entity.pcbainspectionline.defectqty
            new CultureLineSeedItem("entity.pcbainspectionline.defectqty", "zh-HK", "不良数量_hk", "不良数量"),

            // entity.pcbainspectionline.handplacement
            new CultureLineSeedItem("entity.pcbainspectionline.handplacement", "en-US", "手贴_us", "手贴"),
            // entity.pcbainspectionline.handplacement
            new CultureLineSeedItem("entity.pcbainspectionline.handplacement", "ja-JP", "手贴_jp", "手贴"),
            // entity.pcbainspectionline.handplacement
            new CultureLineSeedItem("entity.pcbainspectionline.handplacement", "zh-CN", "手贴", "手贴"),
            // entity.pcbainspectionline.handplacement
            new CultureLineSeedItem("entity.pcbainspectionline.handplacement", "zh-HK", "手贴_hk", "手贴"),

            // entity.pcbainspectionline.serialnumber
            new CultureLineSeedItem("entity.pcbainspectionline.serialnumber", "en-US", "流水号_us", "流水号"),
            // entity.pcbainspectionline.serialnumber
            new CultureLineSeedItem("entity.pcbainspectionline.serialnumber", "ja-JP", "流水号_jp", "流水号"),
            // entity.pcbainspectionline.serialnumber
            new CultureLineSeedItem("entity.pcbainspectionline.serialnumber", "zh-CN", "流水号", "流水号"),
            // entity.pcbainspectionline.serialnumber
            new CultureLineSeedItem("entity.pcbainspectionline.serialnumber", "zh-HK", "流水号_hk", "流水号"),

            // entity.pcbainspectionline.content
            new CultureLineSeedItem("entity.pcbainspectionline.content", "en-US", "内容_us", "内容"),
            // entity.pcbainspectionline.content
            new CultureLineSeedItem("entity.pcbainspectionline.content", "ja-JP", "内容_jp", "内容"),
            // entity.pcbainspectionline.content
            new CultureLineSeedItem("entity.pcbainspectionline.content", "zh-CN", "内容", "内容"),
            // entity.pcbainspectionline.content
            new CultureLineSeedItem("entity.pcbainspectionline.content", "zh-HK", "内容_hk", "内容"),

            // entity.pcbainspectionline.defectlocation
            new CultureLineSeedItem("entity.pcbainspectionline.defectlocation", "en-US", "不良个所_us", "不良个所（字典 logistics_manufacturing_pcb_location_category；存 DictValue）"),
            // entity.pcbainspectionline.defectlocation
            new CultureLineSeedItem("entity.pcbainspectionline.defectlocation", "ja-JP", "不良个所_jp", "不良个所（字典 logistics_manufacturing_pcb_location_category；存 DictValue）"),
            // entity.pcbainspectionline.defectlocation
            new CultureLineSeedItem("entity.pcbainspectionline.defectlocation", "zh-CN", "不良个所", "不良个所（字典 logistics_manufacturing_pcb_location_category；存 DictValue）"),
            // entity.pcbainspectionline.defectlocation
            new CultureLineSeedItem("entity.pcbainspectionline.defectlocation", "zh-HK", "不良个所_hk", "不良个所（字典 logistics_manufacturing_pcb_location_category；存 DictValue）"),

            // entity.pcbainspectionline.isobsolete
            new CultureLineSeedItem("entity.pcbainspectionline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbainspectionline.isobsolete
            new CultureLineSeedItem("entity.pcbainspectionline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbainspectionline.isobsolete
            new CultureLineSeedItem("entity.pcbainspectionline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbainspectionline.isobsolete
            new CultureLineSeedItem("entity.pcbainspectionline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.pcbainspectionline.pcbainspectionheader
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheader", "en-US", "PCBA检查日报_us", "PCBA检查日报（主表）"),
            // entity.pcbainspectionline.pcbainspectionheader
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheader", "ja-JP", "PCBA检查日报_jp", "PCBA检查日报（主表）"),
            // entity.pcbainspectionline.pcbainspectionheader
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheader", "zh-CN", "PCBA检查日报", "PCBA检查日报（主表）"),
            // entity.pcbainspectionline.pcbainspectionheader
            new CultureLineSeedItem("entity.pcbainspectionline.pcbainspectionheader", "zh-HK", "PCBA检查日报_hk", "PCBA检查日报（主表）"),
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
