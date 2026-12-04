// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output
// 文件名称：TaktPcbaOutputLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktPcbaOutputLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktPcbaOutputLine 实体国际化翻译种子（键前缀 entity.pcbaoutputline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktPcbaOutputLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktPcbaOutputLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 pcbaoutputline 实体翻译...", tenantCode);

        foreach (var item in GetPcbaOutputLineTranslations())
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

        TaktLogger.Information("TaktPcbaOutputLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktPcbaOutputLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.pcbaoutputline._self / entity.pcbaoutputline.{{field}}；ResourceGroup=Output；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetPcbaOutputLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.pcbaoutputline._self
            new CultureLineSeedItem("entity.pcbaoutputline._self", "en-US", "Pcba Output Line Information_us", "实体名称"),
            // entity.pcbaoutputline._self
            new CultureLineSeedItem("entity.pcbaoutputline._self", "ja-JP", "PCBA明细信息_jp", "实体名称"),
            // entity.pcbaoutputline._self
            new CultureLineSeedItem("entity.pcbaoutputline._self", "zh-CN", "PCBA明细信息", "实体名称"),
            // entity.pcbaoutputline._self
            new CultureLineSeedItem("entity.pcbaoutputline._self", "zh-HK", "PCBA明细信息_hk", "实体名称"),

            // entity.pcbaoutputline.pcbaoutputheaderid
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheaderid", "en-US", "PCBA日报ID_us", "PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),
            // entity.pcbaoutputline.pcbaoutputheaderid
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheaderid", "ja-JP", "PCBA日报ID_jp", "PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),
            // entity.pcbaoutputline.pcbaoutputheaderid
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheaderid", "zh-CN", "PCBA日报ID", "PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),
            // entity.pcbaoutputline.pcbaoutputheaderid
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheaderid", "zh-HK", "PCBA日报ID_hk", "PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),

            // entity.pcbaoutputline.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputline.prodordercode", "en-US", "工单号_us", "工单号（冗余字段,便于查询）"),
            // entity.pcbaoutputline.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputline.prodordercode", "ja-JP", "工单号_jp", "工单号（冗余字段,便于查询）"),
            // entity.pcbaoutputline.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputline.prodordercode", "zh-CN", "工单号", "工单号（冗余字段,便于查询）"),
            // entity.pcbaoutputline.prodordercode
            new CultureLineSeedItem("entity.pcbaoutputline.prodordercode", "zh-HK", "工单号_hk", "工单号（冗余字段,便于查询）"),

            // entity.pcbaoutputline.linenumber
            new CultureLineSeedItem("entity.pcbaoutputline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）"),
            // entity.pcbaoutputline.linenumber
            new CultureLineSeedItem("entity.pcbaoutputline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）"),
            // entity.pcbaoutputline.linenumber
            new CultureLineSeedItem("entity.pcbaoutputline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）"),
            // entity.pcbaoutputline.linenumber
            new CultureLineSeedItem("entity.pcbaoutputline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）"),

            // entity.pcbaoutputline.timeperiod
            new CultureLineSeedItem("entity.pcbaoutputline.timeperiod", "en-US", "生产时段_us", "生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）"),
            // entity.pcbaoutputline.timeperiod
            new CultureLineSeedItem("entity.pcbaoutputline.timeperiod", "ja-JP", "生产时段_jp", "生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）"),
            // entity.pcbaoutputline.timeperiod
            new CultureLineSeedItem("entity.pcbaoutputline.timeperiod", "zh-CN", "生产时段", "生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）"),
            // entity.pcbaoutputline.timeperiod
            new CultureLineSeedItem("entity.pcbaoutputline.timeperiod", "zh-HK", "生产时段_hk", "生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）"),

            // entity.pcbaoutputline.teamcode
            new CultureLineSeedItem("entity.pcbaoutputline.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.teamcode
            new CultureLineSeedItem("entity.pcbaoutputline.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.teamcode
            new CultureLineSeedItem("entity.pcbaoutputline.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.teamcode
            new CultureLineSeedItem("entity.pcbaoutputline.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),

            // entity.pcbaoutputline.prodequipcode
            new CultureLineSeedItem("entity.pcbaoutputline.prodequipcode", "en-US", "生产设备_us", "生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id；可空，未选时存空串）"),
            // entity.pcbaoutputline.prodequipcode
            new CultureLineSeedItem("entity.pcbaoutputline.prodequipcode", "ja-JP", "生产设备_jp", "生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id；可空，未选时存空串）"),
            // entity.pcbaoutputline.prodequipcode
            new CultureLineSeedItem("entity.pcbaoutputline.prodequipcode", "zh-CN", "生产设备", "生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id；可空，未选时存空串）"),
            // entity.pcbaoutputline.prodequipcode
            new CultureLineSeedItem("entity.pcbaoutputline.prodequipcode", "zh-HK", "生产设备_hk", "生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id；可空，未选时存空串）"),

            // entity.pcbaoutputline.directlabor
            new CultureLineSeedItem("entity.pcbaoutputline.directlabor", "en-US", "直接人员_us", "直接人员"),
            // entity.pcbaoutputline.directlabor
            new CultureLineSeedItem("entity.pcbaoutputline.directlabor", "ja-JP", "直接人员_jp", "直接人员"),
            // entity.pcbaoutputline.directlabor
            new CultureLineSeedItem("entity.pcbaoutputline.directlabor", "zh-CN", "直接人员", "直接人员"),
            // entity.pcbaoutputline.directlabor
            new CultureLineSeedItem("entity.pcbaoutputline.directlabor", "zh-HK", "直接人员_hk", "直接人员"),

            // entity.pcbaoutputline.indirectlabor
            new CultureLineSeedItem("entity.pcbaoutputline.indirectlabor", "en-US", "间接人员_us", "间接人员"),
            // entity.pcbaoutputline.indirectlabor
            new CultureLineSeedItem("entity.pcbaoutputline.indirectlabor", "ja-JP", "间接人员_jp", "间接人员"),
            // entity.pcbaoutputline.indirectlabor
            new CultureLineSeedItem("entity.pcbaoutputline.indirectlabor", "zh-CN", "间接人员", "间接人员"),
            // entity.pcbaoutputline.indirectlabor
            new CultureLineSeedItem("entity.pcbaoutputline.indirectlabor", "zh-HK", "间接人员_hk", "间接人员"),

            // entity.pcbaoutputline.shiftno
            new CultureLineSeedItem("entity.pcbaoutputline.shiftno", "en-US", "班次_us", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.shiftno
            new CultureLineSeedItem("entity.pcbaoutputline.shiftno", "ja-JP", "班次_jp", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.shiftno
            new CultureLineSeedItem("entity.pcbaoutputline.shiftno", "zh-CN", "班次", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.shiftno
            new CultureLineSeedItem("entity.pcbaoutputline.shiftno", "zh-HK", "班次_hk", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）"),

            // entity.pcbaoutputline.stdminutes
            new CultureLineSeedItem("entity.pcbaoutputline.stdminutes", "en-US", "标准工时_us", "标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）"),
            // entity.pcbaoutputline.stdminutes
            new CultureLineSeedItem("entity.pcbaoutputline.stdminutes", "ja-JP", "标准工时_jp", "标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）"),
            // entity.pcbaoutputline.stdminutes
            new CultureLineSeedItem("entity.pcbaoutputline.stdminutes", "zh-CN", "标准工时", "标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）"),
            // entity.pcbaoutputline.stdminutes
            new CultureLineSeedItem("entity.pcbaoutputline.stdminutes", "zh-HK", "标准工时_hk", "标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）"),

            // entity.pcbaoutputline.stdlaborcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdlaborcapacity", "en-US", "人员标准产能_us", "人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）"),
            // entity.pcbaoutputline.stdlaborcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdlaborcapacity", "ja-JP", "人员标准产能_jp", "人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）"),
            // entity.pcbaoutputline.stdlaborcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdlaborcapacity", "zh-CN", "人员标准产能", "人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）"),
            // entity.pcbaoutputline.stdlaborcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdlaborcapacity", "zh-HK", "人员标准产能_hk", "人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）"),

            // entity.pcbaoutputline.stdshorts
            new CultureLineSeedItem("entity.pcbaoutputline.stdshorts", "en-US", "标准点数_us", "标准点数（PCBA 专用，按工作中心回填）"),
            // entity.pcbaoutputline.stdshorts
            new CultureLineSeedItem("entity.pcbaoutputline.stdshorts", "ja-JP", "标准点数_jp", "标准点数（PCBA 专用，按工作中心回填）"),
            // entity.pcbaoutputline.stdshorts
            new CultureLineSeedItem("entity.pcbaoutputline.stdshorts", "zh-CN", "标准点数", "标准点数（PCBA 专用，按工作中心回填）"),
            // entity.pcbaoutputline.stdshorts
            new CultureLineSeedItem("entity.pcbaoutputline.stdshorts", "zh-HK", "标准点数_hk", "标准点数（PCBA 专用，按工作中心回填）"),

            // entity.pcbaoutputline.stdequipmentcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdequipmentcapacity", "en-US", "设备标准产能_us", "设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）"),
            // entity.pcbaoutputline.stdequipmentcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdequipmentcapacity", "ja-JP", "设备标准产能_jp", "设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）"),
            // entity.pcbaoutputline.stdequipmentcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdequipmentcapacity", "zh-CN", "设备标准产能", "设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）"),
            // entity.pcbaoutputline.stdequipmentcapacity
            new CultureLineSeedItem("entity.pcbaoutputline.stdequipmentcapacity", "zh-HK", "设备标准产能_hk", "设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）"),

            // entity.pcbaoutputline.pcbboardtype
            new CultureLineSeedItem("entity.pcbaoutputline.pcbboardtype", "en-US", "PCB板别_us", "PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.pcbboardtype
            new CultureLineSeedItem("entity.pcbaoutputline.pcbboardtype", "ja-JP", "PCB板别_jp", "PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.pcbboardtype
            new CultureLineSeedItem("entity.pcbaoutputline.pcbboardtype", "zh-CN", "PCB板别", "PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.pcbboardtype
            new CultureLineSeedItem("entity.pcbaoutputline.pcbboardtype", "zh-HK", "PCB板别_hk", "PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）"),

            // entity.pcbaoutputline.panelside
            new CultureLineSeedItem("entity.pcbaoutputline.panelside", "en-US", "面板别_us", "面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.panelside
            new CultureLineSeedItem("entity.pcbaoutputline.panelside", "ja-JP", "面板别_jp", "面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.panelside
            new CultureLineSeedItem("entity.pcbaoutputline.panelside", "zh-CN", "面板别", "面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）"),
            // entity.pcbaoutputline.panelside
            new CultureLineSeedItem("entity.pcbaoutputline.panelside", "zh-HK", "面板别_hk", "面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；可空；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）"),

            // entity.pcbaoutputline.batchqty
            new CultureLineSeedItem("entity.pcbaoutputline.batchqty", "en-US", "批次数量_us", "批次数量"),
            // entity.pcbaoutputline.batchqty
            new CultureLineSeedItem("entity.pcbaoutputline.batchqty", "ja-JP", "批次数量_jp", "批次数量"),
            // entity.pcbaoutputline.batchqty
            new CultureLineSeedItem("entity.pcbaoutputline.batchqty", "zh-CN", "批次数量", "批次数量"),
            // entity.pcbaoutputline.batchqty
            new CultureLineSeedItem("entity.pcbaoutputline.batchqty", "zh-HK", "批次数量_hk", "批次数量"),

            // entity.pcbaoutputline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.dailycompletedqty", "en-US", "当日完成数_us", "当日完成数"),
            // entity.pcbaoutputline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.dailycompletedqty", "ja-JP", "当日完成数_jp", "当日完成数"),
            // entity.pcbaoutputline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.dailycompletedqty", "zh-CN", "当日完成数", "当日完成数"),
            // entity.pcbaoutputline.dailycompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.dailycompletedqty", "zh-HK", "当日完成数_hk", "当日完成数"),

            // entity.pcbaoutputline.totalcompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.totalcompletedqty", "en-US", "累计完成数_us", "累计完成数（保存时自动计算：同一工单+PCB板别+面板别下未作废明细的当日完成数合计）"),
            // entity.pcbaoutputline.totalcompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.totalcompletedqty", "ja-JP", "累计完成数_jp", "累计完成数（保存时自动计算：同一工单+PCB板别+面板别下未作废明细的当日完成数合计）"),
            // entity.pcbaoutputline.totalcompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.totalcompletedqty", "zh-CN", "累计完成数", "累计完成数（保存时自动计算：同一工单+PCB板别+面板别下未作废明细的当日完成数合计）"),
            // entity.pcbaoutputline.totalcompletedqty
            new CultureLineSeedItem("entity.pcbaoutputline.totalcompletedqty", "zh-HK", "累计完成数_hk", "累计完成数（保存时自动计算：同一工单+PCB板别+面板别下未作废明细的当日完成数合计）"),

            // entity.pcbaoutputline.completedstatus
            new CultureLineSeedItem("entity.pcbaoutputline.completedstatus", "en-US", "完成状态_us", "完成状态（字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；表单可选）"),
            // entity.pcbaoutputline.completedstatus
            new CultureLineSeedItem("entity.pcbaoutputline.completedstatus", "ja-JP", "完成状态_jp", "完成状态（字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；表单可选）"),
            // entity.pcbaoutputline.completedstatus
            new CultureLineSeedItem("entity.pcbaoutputline.completedstatus", "zh-CN", "完成状态", "完成状态（字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；表单可选）"),
            // entity.pcbaoutputline.completedstatus
            new CultureLineSeedItem("entity.pcbaoutputline.completedstatus", "zh-HK", "完成状态_hk", "完成状态（字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；表单可选）"),

            // entity.pcbaoutputline.serialcode
            new CultureLineSeedItem("entity.pcbaoutputline.serialcode", "en-US", "序列号_us", "序列号（明细级；可空，未填时存空串）"),
            // entity.pcbaoutputline.serialcode
            new CultureLineSeedItem("entity.pcbaoutputline.serialcode", "ja-JP", "序列号_jp", "序列号（明细级；可空，未填时存空串）"),
            // entity.pcbaoutputline.serialcode
            new CultureLineSeedItem("entity.pcbaoutputline.serialcode", "zh-CN", "序列号", "序列号（明细级；可空，未填时存空串）"),
            // entity.pcbaoutputline.serialcode
            new CultureLineSeedItem("entity.pcbaoutputline.serialcode", "zh-HK", "序列号_hk", "序列号（明细级；可空，未填时存空串）"),

            // entity.pcbaoutputline.defectcount
            new CultureLineSeedItem("entity.pcbaoutputline.defectcount", "en-US", "不良台数_us", "不良台数"),
            // entity.pcbaoutputline.defectcount
            new CultureLineSeedItem("entity.pcbaoutputline.defectcount", "ja-JP", "不良台数_jp", "不良台数"),
            // entity.pcbaoutputline.defectcount
            new CultureLineSeedItem("entity.pcbaoutputline.defectcount", "zh-CN", "不良台数", "不良台数"),
            // entity.pcbaoutputline.defectcount
            new CultureLineSeedItem("entity.pcbaoutputline.defectcount", "zh-HK", "不良台数_hk", "不良台数"),

            // entity.pcbaoutputline.scrapcount
            new CultureLineSeedItem("entity.pcbaoutputline.scrapcount", "en-US", "报废台数_us", "报废台数"),
            // entity.pcbaoutputline.scrapcount
            new CultureLineSeedItem("entity.pcbaoutputline.scrapcount", "ja-JP", "报废台数_jp", "报废台数"),
            // entity.pcbaoutputline.scrapcount
            new CultureLineSeedItem("entity.pcbaoutputline.scrapcount", "zh-CN", "报废台数", "报废台数"),
            // entity.pcbaoutputline.scrapcount
            new CultureLineSeedItem("entity.pcbaoutputline.scrapcount", "zh-HK", "报废台数_hk", "报废台数"),

            // entity.pcbaoutputline.scrapreason
            new CultureLineSeedItem("entity.pcbaoutputline.scrapreason", "en-US", "报废原因_us", "报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）"),
            // entity.pcbaoutputline.scrapreason
            new CultureLineSeedItem("entity.pcbaoutputline.scrapreason", "ja-JP", "报废原因_jp", "报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）"),
            // entity.pcbaoutputline.scrapreason
            new CultureLineSeedItem("entity.pcbaoutputline.scrapreason", "zh-CN", "报废原因", "报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）"),
            // entity.pcbaoutputline.scrapreason
            new CultureLineSeedItem("entity.pcbaoutputline.scrapreason", "zh-HK", "报废原因_hk", "报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）"),

            // entity.pcbaoutputline.downtimeminutes
            new CultureLineSeedItem("entity.pcbaoutputline.downtimeminutes", "en-US", "停线时间_us", "停线时间(分钟)"),
            // entity.pcbaoutputline.downtimeminutes
            new CultureLineSeedItem("entity.pcbaoutputline.downtimeminutes", "ja-JP", "停线时间_jp", "停线时间(分钟)"),
            // entity.pcbaoutputline.downtimeminutes
            new CultureLineSeedItem("entity.pcbaoutputline.downtimeminutes", "zh-CN", "停线时间", "停线时间(分钟)"),
            // entity.pcbaoutputline.downtimeminutes
            new CultureLineSeedItem("entity.pcbaoutputline.downtimeminutes", "zh-HK", "停线时间_hk", "停线时间(分钟)"),

            // entity.pcbaoutputline.downtimereason
            new CultureLineSeedItem("entity.pcbaoutputline.downtimereason", "en-US", "停线原因_us", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),
            // entity.pcbaoutputline.downtimereason
            new CultureLineSeedItem("entity.pcbaoutputline.downtimereason", "ja-JP", "停线原因_jp", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),
            // entity.pcbaoutputline.downtimereason
            new CultureLineSeedItem("entity.pcbaoutputline.downtimereason", "zh-CN", "停线原因", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),
            // entity.pcbaoutputline.downtimereason
            new CultureLineSeedItem("entity.pcbaoutputline.downtimereason", "zh-HK", "停线原因_hk", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),

            // entity.pcbaoutputline.downtimedescription
            new CultureLineSeedItem("entity.pcbaoutputline.downtimedescription", "en-US", "停线说明_us", "停线说明（停线原因选定后的补充详细说明）"),
            // entity.pcbaoutputline.downtimedescription
            new CultureLineSeedItem("entity.pcbaoutputline.downtimedescription", "ja-JP", "停线说明_jp", "停线说明（停线原因选定后的补充详细说明）"),
            // entity.pcbaoutputline.downtimedescription
            new CultureLineSeedItem("entity.pcbaoutputline.downtimedescription", "zh-CN", "停线说明", "停线说明（停线原因选定后的补充详细说明）"),
            // entity.pcbaoutputline.downtimedescription
            new CultureLineSeedItem("entity.pcbaoutputline.downtimedescription", "zh-HK", "停线说明_hk", "停线说明（停线原因选定后的补充详细说明）"),

            // entity.pcbaoutputline.inputminutes
            new CultureLineSeedItem("entity.pcbaoutputline.inputminutes", "en-US", "投入工数_us", "投入工数(分钟)（计算结果：明细 DirectLabor×60）"),
            // entity.pcbaoutputline.inputminutes
            new CultureLineSeedItem("entity.pcbaoutputline.inputminutes", "ja-JP", "投入工数_jp", "投入工数(分钟)（计算结果：明细 DirectLabor×60）"),
            // entity.pcbaoutputline.inputminutes
            new CultureLineSeedItem("entity.pcbaoutputline.inputminutes", "zh-CN", "投入工数", "投入工数(分钟)（计算结果：明细 DirectLabor×60）"),
            // entity.pcbaoutputline.inputminutes
            new CultureLineSeedItem("entity.pcbaoutputline.inputminutes", "zh-HK", "投入工数_hk", "投入工数(分钟)（计算结果：明细 DirectLabor×60）"),

            // entity.pcbaoutputline.actualminutes
            new CultureLineSeedItem("entity.pcbaoutputline.actualminutes", "en-US", "实际工时_us", "实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）"),
            // entity.pcbaoutputline.actualminutes
            new CultureLineSeedItem("entity.pcbaoutputline.actualminutes", "ja-JP", "实际工时_jp", "实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）"),
            // entity.pcbaoutputline.actualminutes
            new CultureLineSeedItem("entity.pcbaoutputline.actualminutes", "zh-CN", "实际工时", "实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）"),
            // entity.pcbaoutputline.actualminutes
            new CultureLineSeedItem("entity.pcbaoutputline.actualminutes", "zh-HK", "实际工时_hk", "实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）"),

            // entity.pcbaoutputline.repairminutes
            new CultureLineSeedItem("entity.pcbaoutputline.repairminutes", "en-US", "修工数_us", "修工数(分钟)"),
            // entity.pcbaoutputline.repairminutes
            new CultureLineSeedItem("entity.pcbaoutputline.repairminutes", "ja-JP", "修工数_jp", "修工数(分钟)"),
            // entity.pcbaoutputline.repairminutes
            new CultureLineSeedItem("entity.pcbaoutputline.repairminutes", "zh-CN", "修工数", "修工数(分钟)"),
            // entity.pcbaoutputline.repairminutes
            new CultureLineSeedItem("entity.pcbaoutputline.repairminutes", "zh-HK", "修工数_hk", "修工数(分钟)"),

            // entity.pcbaoutputline.handinsertlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.handinsertlossminutes", "en-US", "手插仕损_us", "手插仕损(分钟)"),
            // entity.pcbaoutputline.handinsertlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.handinsertlossminutes", "ja-JP", "手插仕损_jp", "手插仕损(分钟)"),
            // entity.pcbaoutputline.handinsertlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.handinsertlossminutes", "zh-CN", "手插仕损", "手插仕损(分钟)"),
            // entity.pcbaoutputline.handinsertlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.handinsertlossminutes", "zh-HK", "手插仕损_hk", "手插仕损(分钟)"),

            // entity.pcbaoutputline.correctionlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.correctionlossminutes", "en-US", "修正仕损_us", "修正仕损(分钟)"),
            // entity.pcbaoutputline.correctionlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.correctionlossminutes", "ja-JP", "修正仕损_jp", "修正仕损(分钟)"),
            // entity.pcbaoutputline.correctionlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.correctionlossminutes", "zh-CN", "修正仕损", "修正仕损(分钟)"),
            // entity.pcbaoutputline.correctionlossminutes
            new CultureLineSeedItem("entity.pcbaoutputline.correctionlossminutes", "zh-HK", "修正仕损_hk", "修正仕损(分钟)"),

            // entity.pcbaoutputline.switchcount
            new CultureLineSeedItem("entity.pcbaoutputline.switchcount", "en-US", "切换次数_us", "切换次数"),
            // entity.pcbaoutputline.switchcount
            new CultureLineSeedItem("entity.pcbaoutputline.switchcount", "ja-JP", "切换次数_jp", "切换次数"),
            // entity.pcbaoutputline.switchcount
            new CultureLineSeedItem("entity.pcbaoutputline.switchcount", "zh-CN", "切换次数", "切换次数"),
            // entity.pcbaoutputline.switchcount
            new CultureLineSeedItem("entity.pcbaoutputline.switchcount", "zh-HK", "切换次数_hk", "切换次数"),

            // entity.pcbaoutputline.switchtime
            new CultureLineSeedItem("entity.pcbaoutputline.switchtime", "en-US", "切换时间_us", "切换时间(分钟)"),
            // entity.pcbaoutputline.switchtime
            new CultureLineSeedItem("entity.pcbaoutputline.switchtime", "ja-JP", "切换时间_jp", "切换时间(分钟)"),
            // entity.pcbaoutputline.switchtime
            new CultureLineSeedItem("entity.pcbaoutputline.switchtime", "zh-CN", "切换时间", "切换时间(分钟)"),
            // entity.pcbaoutputline.switchtime
            new CultureLineSeedItem("entity.pcbaoutputline.switchtime", "zh-HK", "切换时间_hk", "切换时间(分钟)"),

            // entity.pcbaoutputline.stoptime
            new CultureLineSeedItem("entity.pcbaoutputline.stoptime", "en-US", "切停机时间_us", "切停机时间(分钟)"),
            // entity.pcbaoutputline.stoptime
            new CultureLineSeedItem("entity.pcbaoutputline.stoptime", "ja-JP", "切停机时间_jp", "切停机时间(分钟)"),
            // entity.pcbaoutputline.stoptime
            new CultureLineSeedItem("entity.pcbaoutputline.stoptime", "zh-CN", "切停机时间", "切停机时间(分钟)"),
            // entity.pcbaoutputline.stoptime
            new CultureLineSeedItem("entity.pcbaoutputline.stoptime", "zh-HK", "切停机时间_hk", "切停机时间(分钟)"),

            // entity.pcbaoutputline.totalminutes
            new CultureLineSeedItem("entity.pcbaoutputline.totalminutes", "en-US", "总工数_us", "总工数(分钟)"),
            // entity.pcbaoutputline.totalminutes
            new CultureLineSeedItem("entity.pcbaoutputline.totalminutes", "ja-JP", "总工数_jp", "总工数(分钟)"),
            // entity.pcbaoutputline.totalminutes
            new CultureLineSeedItem("entity.pcbaoutputline.totalminutes", "zh-CN", "总工数", "总工数(分钟)"),
            // entity.pcbaoutputline.totalminutes
            new CultureLineSeedItem("entity.pcbaoutputline.totalminutes", "zh-HK", "总工数_hk", "总工数(分钟)"),

            // entity.pcbaoutputline.unachievedreason
            new CultureLineSeedItem("entity.pcbaoutputline.unachievedreason", "en-US", "未达成原因_us", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),
            // entity.pcbaoutputline.unachievedreason
            new CultureLineSeedItem("entity.pcbaoutputline.unachievedreason", "ja-JP", "未达成原因_jp", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),
            // entity.pcbaoutputline.unachievedreason
            new CultureLineSeedItem("entity.pcbaoutputline.unachievedreason", "zh-CN", "未达成原因", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),
            // entity.pcbaoutputline.unachievedreason
            new CultureLineSeedItem("entity.pcbaoutputline.unachievedreason", "zh-HK", "未达成原因_hk", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),

            // entity.pcbaoutputline.unachieveddescription
            new CultureLineSeedItem("entity.pcbaoutputline.unachieveddescription", "en-US", "未达成说明_us", "未达成说明（未达成原因选定后的补充详细说明）"),
            // entity.pcbaoutputline.unachieveddescription
            new CultureLineSeedItem("entity.pcbaoutputline.unachieveddescription", "ja-JP", "未达成说明_jp", "未达成说明（未达成原因选定后的补充详细说明）"),
            // entity.pcbaoutputline.unachieveddescription
            new CultureLineSeedItem("entity.pcbaoutputline.unachieveddescription", "zh-CN", "未达成说明", "未达成说明（未达成原因选定后的补充详细说明）"),
            // entity.pcbaoutputline.unachieveddescription
            new CultureLineSeedItem("entity.pcbaoutputline.unachieveddescription", "zh-HK", "未达成说明_hk", "未达成说明（未达成原因选定后的补充详细说明）"),

            // entity.pcbaoutputline.confirmminutes
            new CultureLineSeedItem("entity.pcbaoutputline.confirmminutes", "en-US", "报工工时_us", "报工工时(分钟)（计算结果；表单只读）"),
            // entity.pcbaoutputline.confirmminutes
            new CultureLineSeedItem("entity.pcbaoutputline.confirmminutes", "ja-JP", "报工工时_jp", "报工工时(分钟)（计算结果；表单只读）"),
            // entity.pcbaoutputline.confirmminutes
            new CultureLineSeedItem("entity.pcbaoutputline.confirmminutes", "zh-CN", "报工工时", "报工工时(分钟)（计算结果；表单只读）"),
            // entity.pcbaoutputline.confirmminutes
            new CultureLineSeedItem("entity.pcbaoutputline.confirmminutes", "zh-HK", "报工工时_hk", "报工工时(分钟)（计算结果；表单只读）"),

            // entity.pcbaoutputline.mixedprod
            new CultureLineSeedItem("entity.pcbaoutputline.mixedprod", "en-US", "混合生产_us", "混合生产（计算结果；0=非混合；N=此生产时段内另有N笔报工；表单只读）"),
            // entity.pcbaoutputline.mixedprod
            new CultureLineSeedItem("entity.pcbaoutputline.mixedprod", "ja-JP", "混合生产_jp", "混合生产（计算结果；0=非混合；N=此生产时段内另有N笔报工；表单只读）"),
            // entity.pcbaoutputline.mixedprod
            new CultureLineSeedItem("entity.pcbaoutputline.mixedprod", "zh-CN", "混合生产", "混合生产（计算结果；0=非混合；N=此生产时段内另有N笔报工；表单只读）"),
            // entity.pcbaoutputline.mixedprod
            new CultureLineSeedItem("entity.pcbaoutputline.mixedprod", "zh-HK", "混合生产_hk", "混合生产（计算结果；0=非混合；N=此生产时段内另有N笔报工；表单只读）"),

            // entity.pcbaoutputline.achievementrate
            new CultureLineSeedItem("entity.pcbaoutputline.achievementrate", "en-US", "达成率_us", "达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）"),
            // entity.pcbaoutputline.achievementrate
            new CultureLineSeedItem("entity.pcbaoutputline.achievementrate", "ja-JP", "达成率_jp", "达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）"),
            // entity.pcbaoutputline.achievementrate
            new CultureLineSeedItem("entity.pcbaoutputline.achievementrate", "zh-CN", "达成率", "达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）"),
            // entity.pcbaoutputline.achievementrate
            new CultureLineSeedItem("entity.pcbaoutputline.achievementrate", "zh-HK", "达成率_hk", "达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）"),

            // entity.pcbaoutputline.isobsolete
            new CultureLineSeedItem("entity.pcbaoutputline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbaoutputline.isobsolete
            new CultureLineSeedItem("entity.pcbaoutputline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbaoutputline.isobsolete
            new CultureLineSeedItem("entity.pcbaoutputline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.pcbaoutputline.isobsolete
            new CultureLineSeedItem("entity.pcbaoutputline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.pcbaoutputline.pcbaoutputheader
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheader", "en-US", "PCBA日报_us", "PCBA日报（主表）"),
            // entity.pcbaoutputline.pcbaoutputheader
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheader", "ja-JP", "PCBA日报_jp", "PCBA日报（主表）"),
            // entity.pcbaoutputline.pcbaoutputheader
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheader", "zh-CN", "PCBA日报", "PCBA日报（主表）"),
            // entity.pcbaoutputline.pcbaoutputheader
            new CultureLineSeedItem("entity.pcbaoutputline.pcbaoutputheader", "zh-HK", "PCBA日报_hk", "PCBA日报（主表）"),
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
