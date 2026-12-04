// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output
// 文件名称：TaktAssyOutputLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktAssyOutputLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktAssyOutputLine 实体国际化翻译种子（键前缀 entity.assyoutputline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktAssyOutputLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktAssyOutputLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 assyoutputline 实体翻译...", tenantCode);

        foreach (var item in GetAssyOutputLineTranslations())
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

        TaktLogger.Information("TaktAssyOutputLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktAssyOutputLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.assyoutputline._self / entity.assyoutputline.{{field}}；ResourceGroup=Output；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetAssyOutputLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.assyoutputline._self
            new CultureLineSeedItem("entity.assyoutputline._self", "en-US", "Assy Output Line Information_us", "实体名称"),
            // entity.assyoutputline._self
            new CultureLineSeedItem("entity.assyoutputline._self", "ja-JP", "组立日报明细信息_jp", "实体名称"),
            // entity.assyoutputline._self
            new CultureLineSeedItem("entity.assyoutputline._self", "zh-CN", "组立日报明细信息", "实体名称"),
            // entity.assyoutputline._self
            new CultureLineSeedItem("entity.assyoutputline._self", "zh-HK", "组立日报明细信息_hk", "实体名称"),

            // entity.assyoutputline.assyoutputheaderid
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheaderid", "en-US", "组立日报ID_us", "组立日报ID（主表主键；与租户、TimePeriod、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),
            // entity.assyoutputline.assyoutputheaderid
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheaderid", "ja-JP", "组立日报ID_jp", "组立日报ID（主表主键；与租户、TimePeriod、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),
            // entity.assyoutputline.assyoutputheaderid
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheaderid", "zh-CN", "组立日报ID", "组立日报ID（主表主键；与租户、TimePeriod、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),
            // entity.assyoutputline.assyoutputheaderid
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheaderid", "zh-HK", "组立日报ID_hk", "组立日报ID（主表主键；与租户、TimePeriod、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）"),

            // entity.assyoutputline.prodordercode
            new CultureLineSeedItem("entity.assyoutputline.prodordercode", "en-US", "工单号_us", "工单号（冗余字段,便于查询；与主表一致）"),
            // entity.assyoutputline.prodordercode
            new CultureLineSeedItem("entity.assyoutputline.prodordercode", "ja-JP", "工单号_jp", "工单号（冗余字段,便于查询；与主表一致）"),
            // entity.assyoutputline.prodordercode
            new CultureLineSeedItem("entity.assyoutputline.prodordercode", "zh-CN", "工单号", "工单号（冗余字段,便于查询；与主表一致）"),
            // entity.assyoutputline.prodordercode
            new CultureLineSeedItem("entity.assyoutputline.prodordercode", "zh-HK", "工单号_hk", "工单号（冗余字段,便于查询；与主表一致）"),

            // entity.assyoutputline.linenumber
            new CultureLineSeedItem("entity.assyoutputline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10；与租户、AssyOutputHeaderId、TimePeriod 组成唯一键）"),
            // entity.assyoutputline.linenumber
            new CultureLineSeedItem("entity.assyoutputline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10；与租户、AssyOutputHeaderId、TimePeriod 组成唯一键）"),
            // entity.assyoutputline.linenumber
            new CultureLineSeedItem("entity.assyoutputline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10；与租户、AssyOutputHeaderId、TimePeriod 组成唯一键）"),
            // entity.assyoutputline.linenumber
            new CultureLineSeedItem("entity.assyoutputline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10；与租户、AssyOutputHeaderId、TimePeriod 组成唯一键）"),

            // entity.assyoutputline.timeperiod
            new CultureLineSeedItem("entity.assyoutputline.timeperiod", "en-US", "生产时段_us", "生产时段（固定值；与租户、AssyOutputHeaderId、LineNumber 组成唯一键）"),
            // entity.assyoutputline.timeperiod
            new CultureLineSeedItem("entity.assyoutputline.timeperiod", "ja-JP", "生产时段_jp", "生产时段（固定值；与租户、AssyOutputHeaderId、LineNumber 组成唯一键）"),
            // entity.assyoutputline.timeperiod
            new CultureLineSeedItem("entity.assyoutputline.timeperiod", "zh-CN", "生产时段", "生产时段（固定值；与租户、AssyOutputHeaderId、LineNumber 组成唯一键）"),
            // entity.assyoutputline.timeperiod
            new CultureLineSeedItem("entity.assyoutputline.timeperiod", "zh-HK", "生产时段_hk", "生产时段（固定值；与租户、AssyOutputHeaderId、LineNumber 组成唯一键）"),

            // entity.assyoutputline.stdcapacity
            new CultureLineSeedItem("entity.assyoutputline.stdcapacity", "en-US", "标准产能_us", "标准产能（冗余字段：默认快照主表 StdCapacity；有报工工时时按报工工时÷标准工时×稼动率重算；试产/返工/改修/清机或常规且 MixedProd≠0 时等于实际生产数量以保证达成率 100%）"),
            // entity.assyoutputline.stdcapacity
            new CultureLineSeedItem("entity.assyoutputline.stdcapacity", "ja-JP", "标准产能_jp", "标准产能（冗余字段：默认快照主表 StdCapacity；有报工工时时按报工工时÷标准工时×稼动率重算；试产/返工/改修/清机或常规且 MixedProd≠0 时等于实际生产数量以保证达成率 100%）"),
            // entity.assyoutputline.stdcapacity
            new CultureLineSeedItem("entity.assyoutputline.stdcapacity", "zh-CN", "标准产能", "标准产能（冗余字段：默认快照主表 StdCapacity；有报工工时时按报工工时÷标准工时×稼动率重算；试产/返工/改修/清机或常规且 MixedProd≠0 时等于实际生产数量以保证达成率 100%）"),
            // entity.assyoutputline.stdcapacity
            new CultureLineSeedItem("entity.assyoutputline.stdcapacity", "zh-HK", "标准产能_hk", "标准产能（冗余字段：默认快照主表 StdCapacity；有报工工时时按报工工时÷标准工时×稼动率重算；试产/返工/改修/清机或常规且 MixedProd≠0 时等于实际生产数量以保证达成率 100%）"),

            // entity.assyoutputline.prodactualqty
            new CultureLineSeedItem("entity.assyoutputline.prodactualqty", "en-US", "实际生产数量_us", "实际生产数量"),
            // entity.assyoutputline.prodactualqty
            new CultureLineSeedItem("entity.assyoutputline.prodactualqty", "ja-JP", "实际生产数量_jp", "实际生产数量"),
            // entity.assyoutputline.prodactualqty
            new CultureLineSeedItem("entity.assyoutputline.prodactualqty", "zh-CN", "实际生产数量", "实际生产数量"),
            // entity.assyoutputline.prodactualqty
            new CultureLineSeedItem("entity.assyoutputline.prodactualqty", "zh-HK", "实际生产数量_hk", "实际生产数量"),

            // entity.assyoutputline.downtimeminutes
            new CultureLineSeedItem("entity.assyoutputline.downtimeminutes", "en-US", "停线时间_us", "停线时间(分钟)"),
            // entity.assyoutputline.downtimeminutes
            new CultureLineSeedItem("entity.assyoutputline.downtimeminutes", "ja-JP", "停线时间_jp", "停线时间(分钟)"),
            // entity.assyoutputline.downtimeminutes
            new CultureLineSeedItem("entity.assyoutputline.downtimeminutes", "zh-CN", "停线时间", "停线时间(分钟)"),
            // entity.assyoutputline.downtimeminutes
            new CultureLineSeedItem("entity.assyoutputline.downtimeminutes", "zh-HK", "停线时间_hk", "停线时间(分钟)"),

            // entity.assyoutputline.downtimereason
            new CultureLineSeedItem("entity.assyoutputline.downtimereason", "en-US", "停线原因_us", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),
            // entity.assyoutputline.downtimereason
            new CultureLineSeedItem("entity.assyoutputline.downtimereason", "ja-JP", "停线原因_jp", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),
            // entity.assyoutputline.downtimereason
            new CultureLineSeedItem("entity.assyoutputline.downtimereason", "zh-CN", "停线原因", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),
            // entity.assyoutputline.downtimereason
            new CultureLineSeedItem("entity.assyoutputline.downtimereason", "zh-HK", "停线原因_hk", "停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）"),

            // entity.assyoutputline.downtimedescription
            new CultureLineSeedItem("entity.assyoutputline.downtimedescription", "en-US", "停线说明_us", "停线说明（停线原因选定后的补充详细说明）"),
            // entity.assyoutputline.downtimedescription
            new CultureLineSeedItem("entity.assyoutputline.downtimedescription", "ja-JP", "停线说明_jp", "停线说明（停线原因选定后的补充详细说明）"),
            // entity.assyoutputline.downtimedescription
            new CultureLineSeedItem("entity.assyoutputline.downtimedescription", "zh-CN", "停线说明", "停线说明（停线原因选定后的补充详细说明）"),
            // entity.assyoutputline.downtimedescription
            new CultureLineSeedItem("entity.assyoutputline.downtimedescription", "zh-HK", "停线说明_hk", "停线说明（停线原因选定后的补充详细说明）"),

            // entity.assyoutputline.unachievedreason
            new CultureLineSeedItem("entity.assyoutputline.unachievedreason", "en-US", "未达成原因_us", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),
            // entity.assyoutputline.unachievedreason
            new CultureLineSeedItem("entity.assyoutputline.unachievedreason", "ja-JP", "未达成原因_jp", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),
            // entity.assyoutputline.unachievedreason
            new CultureLineSeedItem("entity.assyoutputline.unachievedreason", "zh-CN", "未达成原因", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),
            // entity.assyoutputline.unachievedreason
            new CultureLineSeedItem("entity.assyoutputline.unachievedreason", "zh-HK", "未达成原因_hk", "未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）"),

            // entity.assyoutputline.unachieveddescription
            new CultureLineSeedItem("entity.assyoutputline.unachieveddescription", "en-US", "未达成说明_us", "未达成说明（未达成原因选定后的补充详细说明）"),
            // entity.assyoutputline.unachieveddescription
            new CultureLineSeedItem("entity.assyoutputline.unachieveddescription", "ja-JP", "未达成说明_jp", "未达成说明（未达成原因选定后的补充详细说明）"),
            // entity.assyoutputline.unachieveddescription
            new CultureLineSeedItem("entity.assyoutputline.unachieveddescription", "zh-CN", "未达成说明", "未达成说明（未达成原因选定后的补充详细说明）"),
            // entity.assyoutputline.unachieveddescription
            new CultureLineSeedItem("entity.assyoutputline.unachieveddescription", "zh-HK", "未达成说明_hk", "未达成说明（未达成原因选定后的补充详细说明）"),

            // entity.assyoutputline.inputminutes
            new CultureLineSeedItem("entity.assyoutputline.inputminutes", "en-US", "投入工时_us", "投入工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时等于报工工时，否则为人数×60）"),
            // entity.assyoutputline.inputminutes
            new CultureLineSeedItem("entity.assyoutputline.inputminutes", "ja-JP", "投入工时_jp", "投入工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时等于报工工时，否则为人数×60）"),
            // entity.assyoutputline.inputminutes
            new CultureLineSeedItem("entity.assyoutputline.inputminutes", "zh-CN", "投入工时", "投入工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时等于报工工时，否则为人数×60）"),
            // entity.assyoutputline.inputminutes
            new CultureLineSeedItem("entity.assyoutputline.inputminutes", "zh-HK", "投入工时_hk", "投入工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时等于报工工时，否则为人数×60）"),

            // entity.assyoutputline.actualminutes
            new CultureLineSeedItem("entity.assyoutputline.actualminutes", "en-US", "实际工时_us", "实际工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时为报工工时减停线时间，否则为投入工时减停线时间；有产量时不小于 0）"),
            // entity.assyoutputline.actualminutes
            new CultureLineSeedItem("entity.assyoutputline.actualminutes", "ja-JP", "实际工时_jp", "实际工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时为报工工时减停线时间，否则为投入工时减停线时间；有产量时不小于 0）"),
            // entity.assyoutputline.actualminutes
            new CultureLineSeedItem("entity.assyoutputline.actualminutes", "zh-CN", "实际工时", "实际工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时为报工工时减停线时间，否则为投入工时减停线时间；有产量时不小于 0）"),
            // entity.assyoutputline.actualminutes
            new CultureLineSeedItem("entity.assyoutputline.actualminutes", "zh-HK", "实际工时_hk", "实际工时(分钟)（计算结果：无产量且无报工时为 0；报工工时大于 0 时为报工工时减停线时间，否则为投入工时减停线时间；有产量时不小于 0）"),

            // entity.assyoutputline.indirectminutes
            new CultureLineSeedItem("entity.assyoutputline.indirectminutes", "en-US", "间接工时_us", "间接工时(分钟)（计算结果：无产量且无报工时为 0；否则为间接人数×向下取整(实际工时÷直接人数)）"),
            // entity.assyoutputline.indirectminutes
            new CultureLineSeedItem("entity.assyoutputline.indirectminutes", "ja-JP", "间接工时_jp", "间接工时(分钟)（计算结果：无产量且无报工时为 0；否则为间接人数×向下取整(实际工时÷直接人数)）"),
            // entity.assyoutputline.indirectminutes
            new CultureLineSeedItem("entity.assyoutputline.indirectminutes", "zh-CN", "间接工时", "间接工时(分钟)（计算结果：无产量且无报工时为 0；否则为间接人数×向下取整(实际工时÷直接人数)）"),
            // entity.assyoutputline.indirectminutes
            new CultureLineSeedItem("entity.assyoutputline.indirectminutes", "zh-HK", "间接工时_hk", "间接工时(分钟)（计算结果：无产量且无报工时为 0；否则为间接人数×向下取整(实际工时÷直接人数)）"),

            // entity.assyoutputline.confirmminutes
            new CultureLineSeedItem("entity.assyoutputline.confirmminutes", "en-US", "报工工时_us", "报工工时(分钟)（填写场景：1 同一时段混合生产；2 清机；3 无产出、欠料、仪设、切换机种等需记录损失时间）"),
            // entity.assyoutputline.confirmminutes
            new CultureLineSeedItem("entity.assyoutputline.confirmminutes", "ja-JP", "报工工时_jp", "报工工时(分钟)（填写场景：1 同一时段混合生产；2 清机；3 无产出、欠料、仪设、切换机种等需记录损失时间）"),
            // entity.assyoutputline.confirmminutes
            new CultureLineSeedItem("entity.assyoutputline.confirmminutes", "zh-CN", "报工工时", "报工工时(分钟)（填写场景：1 同一时段混合生产；2 清机；3 无产出、欠料、仪设、切换机种等需记录损失时间）"),
            // entity.assyoutputline.confirmminutes
            new CultureLineSeedItem("entity.assyoutputline.confirmminutes", "zh-HK", "报工工时_hk", "报工工时(分钟)（填写场景：1 同一时段混合生产；2 清机；3 无产出、欠料、仪设、切换机种等需记录损失时间）"),

            // entity.assyoutputline.mixedprod
            new CultureLineSeedItem("entity.assyoutputline.mixedprod", "en-US", "混合生产_us", "混合生产（0=非混合；N≥2 表示同班组同日期同生产时段内共有 N 笔有产量/报工）"),
            // entity.assyoutputline.mixedprod
            new CultureLineSeedItem("entity.assyoutputline.mixedprod", "ja-JP", "混合生产_jp", "混合生产（0=非混合；N≥2 表示同班组同日期同生产时段内共有 N 笔有产量/报工）"),
            // entity.assyoutputline.mixedprod
            new CultureLineSeedItem("entity.assyoutputline.mixedprod", "zh-CN", "混合生产", "混合生产（0=非混合；N≥2 表示同班组同日期同生产时段内共有 N 笔有产量/报工）"),
            // entity.assyoutputline.mixedprod
            new CultureLineSeedItem("entity.assyoutputline.mixedprod", "zh-HK", "混合生产_hk", "混合生产（0=非混合；N≥2 表示同班组同日期同生产时段内共有 N 笔有产量/报工）"),

            // entity.assyoutputline.achievementrate
            new CultureLineSeedItem("entity.assyoutputline.achievementrate", "en-US", "达成率_us", "达成率(%)（计算结果：实际生产数量÷StdCapacity×100%；标准产能为0时取0）"),
            // entity.assyoutputline.achievementrate
            new CultureLineSeedItem("entity.assyoutputline.achievementrate", "ja-JP", "达成率_jp", "达成率(%)（计算结果：实际生产数量÷StdCapacity×100%；标准产能为0时取0）"),
            // entity.assyoutputline.achievementrate
            new CultureLineSeedItem("entity.assyoutputline.achievementrate", "zh-CN", "达成率", "达成率(%)（计算结果：实际生产数量÷StdCapacity×100%；标准产能为0时取0）"),
            // entity.assyoutputline.achievementrate
            new CultureLineSeedItem("entity.assyoutputline.achievementrate", "zh-HK", "达成率_hk", "达成率(%)（计算结果：实际生产数量÷StdCapacity×100%；标准产能为0时取0）"),

            // entity.assyoutputline.isobsolete
            new CultureLineSeedItem("entity.assyoutputline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.assyoutputline.isobsolete
            new CultureLineSeedItem("entity.assyoutputline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.assyoutputline.isobsolete
            new CultureLineSeedItem("entity.assyoutputline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.assyoutputline.isobsolete
            new CultureLineSeedItem("entity.assyoutputline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.assyoutputline.assyoutputheader
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheader", "en-US", "组立日报_us", "组立日报（主表）"),
            // entity.assyoutputline.assyoutputheader
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheader", "ja-JP", "组立日报_jp", "组立日报（主表）"),
            // entity.assyoutputline.assyoutputheader
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheader", "zh-CN", "组立日报", "组立日报（主表）"),
            // entity.assyoutputline.assyoutputheader
            new CultureLineSeedItem("entity.assyoutputline.assyoutputheader", "zh-HK", "组立日报_hk", "组立日报（主表）"),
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
