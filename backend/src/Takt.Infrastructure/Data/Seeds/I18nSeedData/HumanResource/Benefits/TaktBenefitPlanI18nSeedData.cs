// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Benefits
// 文件名称：TaktBenefitPlanI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：BenefitPlan 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Benefits;

/// <summary>
/// TaktBenefitPlan 实体国际化翻译种子（键前缀 entity.benefitplan.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBenefitPlanI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBenefitPlan 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 benefitplan 实体翻译...", tenantCode);

        foreach (var item in GetBenefitPlanTranslations())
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

        TaktLogger.Information("TaktBenefitPlan 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBenefitPlan 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.benefitplan._self / entity.benefitplan.{{field}}；ResourceGroup=Benefits；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBenefitPlanTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.benefitplan._self
            new CultureLineSeedItem("entity.benefitplan._self", "en-US", "Benefit Plan Information_us", "实体名称"),
            // entity.benefitplan._self
            new CultureLineSeedItem("entity.benefitplan._self", "ja-JP", "员工福利方案信息_jp", "实体名称"),
            // entity.benefitplan._self
            new CultureLineSeedItem("entity.benefitplan._self", "zh-CN", "员工福利方案信息", "实体名称"),
            // entity.benefitplan._self
            new CultureLineSeedItem("entity.benefitplan._self", "zh-HK", "员工福利方案信息_hk", "实体名称"),

            // entity.benefitplan.employeeid
            new CultureLineSeedItem("entity.benefitplan.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.benefitplan.employeeid
            new CultureLineSeedItem("entity.benefitplan.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.benefitplan.employeeid
            new CultureLineSeedItem("entity.benefitplan.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.benefitplan.employeeid
            new CultureLineSeedItem("entity.benefitplan.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.benefitplan.employeename
            new CultureLineSeedItem("entity.benefitplan.employeename", "en-US", "员工姓名_us", "员工姓名"),
            // entity.benefitplan.employeename
            new CultureLineSeedItem("entity.benefitplan.employeename", "ja-JP", "员工姓名_jp", "员工姓名"),
            // entity.benefitplan.employeename
            new CultureLineSeedItem("entity.benefitplan.employeename", "zh-CN", "员工姓名", "员工姓名"),
            // entity.benefitplan.employeename
            new CultureLineSeedItem("entity.benefitplan.employeename", "zh-HK", "员工姓名_hk", "员工姓名"),

            // entity.benefitplan.benefititemid
            new CultureLineSeedItem("entity.benefitplan.benefititemid", "en-US", "福利项目ID_us", "福利项目（选项 TaktBenefitItems/options；DictValue=Id）"),
            // entity.benefitplan.benefititemid
            new CultureLineSeedItem("entity.benefitplan.benefititemid", "ja-JP", "福利项目ID_jp", "福利项目（选项 TaktBenefitItems/options；DictValue=Id）"),
            // entity.benefitplan.benefititemid
            new CultureLineSeedItem("entity.benefitplan.benefititemid", "zh-CN", "福利项目ID", "福利项目（选项 TaktBenefitItems/options；DictValue=Id）"),
            // entity.benefitplan.benefititemid
            new CultureLineSeedItem("entity.benefitplan.benefititemid", "zh-HK", "福利项目ID_hk", "福利项目（选项 TaktBenefitItems/options；DictValue=Id）"),

            // entity.benefitplan.plancode
            new CultureLineSeedItem("entity.benefitplan.plancode", "en-US", "方案编码_us", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：员工福利方案）"),
            // entity.benefitplan.plancode
            new CultureLineSeedItem("entity.benefitplan.plancode", "ja-JP", "方案编码_jp", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：员工福利方案）"),
            // entity.benefitplan.plancode
            new CultureLineSeedItem("entity.benefitplan.plancode", "zh-CN", "方案编码", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：员工福利方案）"),
            // entity.benefitplan.plancode
            new CultureLineSeedItem("entity.benefitplan.plancode", "zh-HK", "方案编码_hk", "方案编码（前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：员工福利方案）"),

            // entity.benefitplan.enrollmentdate
            new CultureLineSeedItem("entity.benefitplan.enrollmentdate", "en-US", "参与日期_us", "参保/参与日期"),
            // entity.benefitplan.enrollmentdate
            new CultureLineSeedItem("entity.benefitplan.enrollmentdate", "ja-JP", "参与日期_jp", "参保/参与日期"),
            // entity.benefitplan.enrollmentdate
            new CultureLineSeedItem("entity.benefitplan.enrollmentdate", "zh-CN", "参与日期", "参保/参与日期"),
            // entity.benefitplan.enrollmentdate
            new CultureLineSeedItem("entity.benefitplan.enrollmentdate", "zh-HK", "参与日期_hk", "参保/参与日期"),

            // entity.benefitplan.expirydate
            new CultureLineSeedItem("entity.benefitplan.expirydate", "en-US", "失效日期_us", "失效日期"),
            // entity.benefitplan.expirydate
            new CultureLineSeedItem("entity.benefitplan.expirydate", "ja-JP", "失效日期_jp", "失效日期"),
            // entity.benefitplan.expirydate
            new CultureLineSeedItem("entity.benefitplan.expirydate", "zh-CN", "失效日期", "失效日期"),
            // entity.benefitplan.expirydate
            new CultureLineSeedItem("entity.benefitplan.expirydate", "zh-HK", "失效日期_hk", "失效日期"),

            // entity.benefitplan.status
            new CultureLineSeedItem("entity.benefitplan.status", "en-US", "状态_us", "状态（字典 humanresource_benefits_benefit_plan_status；0=待生效 1=生效中 2=已失效）"),
            // entity.benefitplan.status
            new CultureLineSeedItem("entity.benefitplan.status", "ja-JP", "状态_jp", "状态（字典 humanresource_benefits_benefit_plan_status；0=待生效 1=生效中 2=已失效）"),
            // entity.benefitplan.status
            new CultureLineSeedItem("entity.benefitplan.status", "zh-CN", "状态", "状态（字典 humanresource_benefits_benefit_plan_status；0=待生效 1=生效中 2=已失效）"),
            // entity.benefitplan.status
            new CultureLineSeedItem("entity.benefitplan.status", "zh-HK", "状态_hk", "状态（字典 humanresource_benefits_benefit_plan_status；0=待生效 1=生效中 2=已失效）"),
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
        cultureLine.ResourceGroup = "Benefits";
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
