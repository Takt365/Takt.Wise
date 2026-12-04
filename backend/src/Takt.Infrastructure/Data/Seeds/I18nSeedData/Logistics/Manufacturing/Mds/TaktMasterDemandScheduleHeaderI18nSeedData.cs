// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds
// 文件名称：TaktMasterDemandScheduleHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMasterDemandScheduleHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds;

/// <summary>
/// TaktMasterDemandScheduleHeader 实体国际化翻译种子（键前缀 entity.masterdemandscheduleheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMasterDemandScheduleHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMasterDemandScheduleHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 masterdemandscheduleheader 实体翻译...", tenantCode);

        foreach (var item in GetMasterDemandScheduleHeaderTranslations())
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

        TaktLogger.Information("TaktMasterDemandScheduleHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMasterDemandScheduleHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.masterdemandscheduleheader._self / entity.masterdemandscheduleheader.{{field}}；ResourceGroup=Mds；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMasterDemandScheduleHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.masterdemandscheduleheader._self
            new CultureLineSeedItem("entity.masterdemandscheduleheader._self", "en-US", "Master Demand Schedule Header Information_us", "实体名称"),
            // entity.masterdemandscheduleheader._self
            new CultureLineSeedItem("entity.masterdemandscheduleheader._self", "ja-JP", "主需求计划 MDS 头表信息_jp", "实体名称"),
            // entity.masterdemandscheduleheader._self
            new CultureLineSeedItem("entity.masterdemandscheduleheader._self", "zh-CN", "主需求计划 MDS 头表信息", "实体名称"),
            // entity.masterdemandscheduleheader._self
            new CultureLineSeedItem("entity.masterdemandscheduleheader._self", "zh-HK", "主需求计划 MDS 头表信息_hk", "实体名称"),

            // entity.masterdemandscheduleheader.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleheader.mdscode", "en-US", "MDS编码_us", "MDS 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MDS编码规则生成并展示，非手输；单据类型菜单：主需求计划）"),
            // entity.masterdemandscheduleheader.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleheader.mdscode", "ja-JP", "MDS编码_jp", "MDS 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MDS编码规则生成并展示，非手输；单据类型菜单：主需求计划）"),
            // entity.masterdemandscheduleheader.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleheader.mdscode", "zh-CN", "MDS编码", "MDS 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MDS编码规则生成并展示，非手输；单据类型菜单：主需求计划）"),
            // entity.masterdemandscheduleheader.mdscode
            new CultureLineSeedItem("entity.masterdemandscheduleheader.mdscode", "zh-HK", "MDS编码_hk", "MDS 编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering MDS编码规则生成并展示，非手输；单据类型菜单：主需求计划）"),

            // entity.masterdemandscheduleheader.planperiodstart
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodstart", "en-US", "计划周期开始_us", "计划周期开始"),
            // entity.masterdemandscheduleheader.planperiodstart
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodstart", "ja-JP", "计划周期开始_jp", "计划周期开始"),
            // entity.masterdemandscheduleheader.planperiodstart
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodstart", "zh-CN", "计划周期开始", "计划周期开始"),
            // entity.masterdemandscheduleheader.planperiodstart
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodstart", "zh-HK", "计划周期开始_hk", "计划周期开始"),

            // entity.masterdemandscheduleheader.planperiodend
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodend", "en-US", "计划周期结束_us", "计划周期结束"),
            // entity.masterdemandscheduleheader.planperiodend
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodend", "ja-JP", "计划周期结束_jp", "计划周期结束"),
            // entity.masterdemandscheduleheader.planperiodend
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodend", "zh-CN", "计划周期结束", "计划周期结束"),
            // entity.masterdemandscheduleheader.planperiodend
            new CultureLineSeedItem("entity.masterdemandscheduleheader.planperiodend", "zh-HK", "计划周期结束_hk", "计划周期结束"),

            // entity.masterdemandscheduleheader.buckettype
            new CultureLineSeedItem("entity.masterdemandscheduleheader.buckettype", "en-US", "时间桶粒度_us", "时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月）"),
            // entity.masterdemandscheduleheader.buckettype
            new CultureLineSeedItem("entity.masterdemandscheduleheader.buckettype", "ja-JP", "时间桶粒度_jp", "时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月）"),
            // entity.masterdemandscheduleheader.buckettype
            new CultureLineSeedItem("entity.masterdemandscheduleheader.buckettype", "zh-CN", "时间桶粒度", "时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月）"),
            // entity.masterdemandscheduleheader.buckettype
            new CultureLineSeedItem("entity.masterdemandscheduleheader.buckettype", "zh-HK", "时间桶粒度_hk", "时间桶粒度（字典 mps_time_bucket_type；0=日，1=周，2=月）"),

            // entity.masterdemandscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.masterdemandscheduleheader.schedulestatus", "en-US", "计划状态_us", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.masterdemandscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.masterdemandscheduleheader.schedulestatus", "ja-JP", "计划状态_jp", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.masterdemandscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.masterdemandscheduleheader.schedulestatus", "zh-CN", "计划状态", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.masterdemandscheduleheader.schedulestatus
            new CultureLineSeedItem("entity.masterdemandscheduleheader.schedulestatus", "zh-HK", "计划状态_hk", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),

            // entity.masterdemandscheduleheader.lines
            new CultureLineSeedItem("entity.masterdemandscheduleheader.lines", "en-US", "MDS 明细行_us", "MDS 明细行（按物料与时间桶）"),
            // entity.masterdemandscheduleheader.lines
            new CultureLineSeedItem("entity.masterdemandscheduleheader.lines", "ja-JP", "MDS 明细行_jp", "MDS 明细行（按物料与时间桶）"),
            // entity.masterdemandscheduleheader.lines
            new CultureLineSeedItem("entity.masterdemandscheduleheader.lines", "zh-CN", "MDS 明细行", "MDS 明细行（按物料与时间桶）"),
            // entity.masterdemandscheduleheader.lines
            new CultureLineSeedItem("entity.masterdemandscheduleheader.lines", "zh-HK", "MDS 明细行_hk", "MDS 明细行（按物料与时间桶）"),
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
        cultureLine.ResourceGroup = "Mds";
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
