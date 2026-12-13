// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterLineI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktWorkCenterLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktWorkCenterLine 实体国际化翻译种子（键前缀 entity.workcenterline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktWorkCenterLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktWorkCenterLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 workcenterline 实体翻译...", tenantCode);

        foreach (var item in GetWorkCenterLineTranslations())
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

        TaktLogger.Information("TaktWorkCenterLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktWorkCenterLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.workcenterline._self / entity.workcenterline.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetWorkCenterLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.workcenterline._self
            new CultureLineSeedItem("entity.workcenterline._self", "en-US", "Work Center Line Information_us", "实体名称"),
            // entity.workcenterline._self
            new CultureLineSeedItem("entity.workcenterline._self", "ja-JP", "工作中心资源信息_jp", "实体名称"),
            // entity.workcenterline._self
            new CultureLineSeedItem("entity.workcenterline._self", "zh-CN", "工作中心资源信息", "实体名称"),
            // entity.workcenterline._self
            new CultureLineSeedItem("entity.workcenterline._self", "zh-HK", "工作中心资源信息_hk", "实体名称"),

            // entity.workcenterline.workcenterheaderid
            new CultureLineSeedItem("entity.workcenterline.workcenterheaderid", "en-US", "工作中心ID_us", "工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）"),
            // entity.workcenterline.workcenterheaderid
            new CultureLineSeedItem("entity.workcenterline.workcenterheaderid", "ja-JP", "工作中心ID_jp", "工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）"),
            // entity.workcenterline.workcenterheaderid
            new CultureLineSeedItem("entity.workcenterline.workcenterheaderid", "zh-CN", "工作中心ID", "工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）"),
            // entity.workcenterline.workcenterheaderid
            new CultureLineSeedItem("entity.workcenterline.workcenterheaderid", "zh-HK", "工作中心ID_hk", "工作中心 ID（主子表关系，关联 TaktWorkCenterHeader.Id，选项 TaktWorkCenterHeaders/options）"),

            // entity.workcenterline.workcentercode
            new CultureLineSeedItem("entity.workcenterline.workcentercode", "en-US", "工作中心编码_us", "工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）"),
            // entity.workcenterline.workcentercode
            new CultureLineSeedItem("entity.workcenterline.workcentercode", "ja-JP", "工作中心编码_jp", "工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）"),
            // entity.workcenterline.workcentercode
            new CultureLineSeedItem("entity.workcenterline.workcentercode", "zh-CN", "工作中心编码", "工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）"),
            // entity.workcenterline.workcentercode
            new CultureLineSeedItem("entity.workcenterline.workcentercode", "zh-HK", "工作中心编码_hk", "工作中心编码（关联 TaktWorkCenterHeader.WorkCenterCode，冗余；选项 TaktWorkCenterHeaders/options，DictValue=WorkCenterCode）"),

            // entity.workcenterline.resourcecode
            new CultureLineSeedItem("entity.workcenterline.resourcecode", "en-US", "资源编码_us", "资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）"),
            // entity.workcenterline.resourcecode
            new CultureLineSeedItem("entity.workcenterline.resourcecode", "ja-JP", "资源编码_jp", "资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）"),
            // entity.workcenterline.resourcecode
            new CultureLineSeedItem("entity.workcenterline.resourcecode", "zh-CN", "资源编码", "资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）"),
            // entity.workcenterline.resourcecode
            new CultureLineSeedItem("entity.workcenterline.resourcecode", "zh-HK", "资源编码_hk", "资源编码（前端表单选择编码规则后自动通过 TaktNumbering 资源编码规则生成并展示，非手输；单据类型菜单：工作中心）"),

            // entity.workcenterline.resourcename
            new CultureLineSeedItem("entity.workcenterline.resourcename", "en-US", "资源名称_us", "资源名称"),
            // entity.workcenterline.resourcename
            new CultureLineSeedItem("entity.workcenterline.resourcename", "ja-JP", "资源名称_jp", "资源名称"),
            // entity.workcenterline.resourcename
            new CultureLineSeedItem("entity.workcenterline.resourcename", "zh-CN", "资源名称", "资源名称"),
            // entity.workcenterline.resourcename
            new CultureLineSeedItem("entity.workcenterline.resourcename", "zh-HK", "资源名称_hk", "资源名称"),

            // entity.workcenterline.resourcetype
            new CultureLineSeedItem("entity.workcenterline.resourcetype", "en-US", "资源类型_us", "资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）"),
            // entity.workcenterline.resourcetype
            new CultureLineSeedItem("entity.workcenterline.resourcetype", "ja-JP", "资源类型_jp", "资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）"),
            // entity.workcenterline.resourcetype
            new CultureLineSeedItem("entity.workcenterline.resourcetype", "zh-CN", "资源类型", "资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）"),
            // entity.workcenterline.resourcetype
            new CultureLineSeedItem("entity.workcenterline.resourcetype", "zh-HK", "资源类型_hk", "资源类型（字典 work_center_resource_type；0=设备，1=人员，2=模具装备）"),

            // entity.workcenterline.parallelcapacity
            new CultureLineSeedItem("entity.workcenterline.parallelcapacity", "en-US", "并行能力_us", "并行能力（可同时加工任务数）"),
            // entity.workcenterline.parallelcapacity
            new CultureLineSeedItem("entity.workcenterline.parallelcapacity", "ja-JP", "并行能力_jp", "并行能力（可同时加工任务数）"),
            // entity.workcenterline.parallelcapacity
            new CultureLineSeedItem("entity.workcenterline.parallelcapacity", "zh-CN", "并行能力", "并行能力（可同时加工任务数）"),
            // entity.workcenterline.parallelcapacity
            new CultureLineSeedItem("entity.workcenterline.parallelcapacity", "zh-HK", "并行能力_hk", "并行能力（可同时加工任务数）"),

            // entity.workcenterline.efficiencyrate
            new CultureLineSeedItem("entity.workcenterline.efficiencyrate", "en-US", "效率系数_us", "效率系数（1.0=标准）"),
            // entity.workcenterline.efficiencyrate
            new CultureLineSeedItem("entity.workcenterline.efficiencyrate", "ja-JP", "效率系数_jp", "效率系数（1.0=标准）"),
            // entity.workcenterline.efficiencyrate
            new CultureLineSeedItem("entity.workcenterline.efficiencyrate", "zh-CN", "效率系数", "效率系数（1.0=标准）"),
            // entity.workcenterline.efficiencyrate
            new CultureLineSeedItem("entity.workcenterline.efficiencyrate", "zh-HK", "效率系数_hk", "效率系数（1.0=标准）"),

            // entity.workcenterline.resourcestatus
            new CultureLineSeedItem("entity.workcenterline.resourcestatus", "en-US", "资源状态_us", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.workcenterline.resourcestatus
            new CultureLineSeedItem("entity.workcenterline.resourcestatus", "ja-JP", "资源状态_jp", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.workcenterline.resourcestatus
            new CultureLineSeedItem("entity.workcenterline.resourcestatus", "zh-CN", "资源状态", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.workcenterline.resourcestatus
            new CultureLineSeedItem("entity.workcenterline.resourcestatus", "zh-HK", "资源状态_hk", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),

            // entity.workcenterline.workcenterheader
            new CultureLineSeedItem("entity.workcenterline.workcenterheader", "en-US", "工作中心_us", "工作中心（主表）"),
            // entity.workcenterline.workcenterheader
            new CultureLineSeedItem("entity.workcenterline.workcenterheader", "ja-JP", "工作中心_jp", "工作中心（主表）"),
            // entity.workcenterline.workcenterheader
            new CultureLineSeedItem("entity.workcenterline.workcenterheader", "zh-CN", "工作中心", "工作中心（主表）"),
            // entity.workcenterline.workcenterheader
            new CultureLineSeedItem("entity.workcenterline.workcenterheader", "zh-HK", "工作中心_hk", "工作中心（主表）"),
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
