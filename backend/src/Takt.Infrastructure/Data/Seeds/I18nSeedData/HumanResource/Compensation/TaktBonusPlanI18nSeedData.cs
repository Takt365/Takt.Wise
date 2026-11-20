// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Compensation
// 文件名称：TaktBonusPlanI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：BonusPlan 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Compensation;

/// <summary>
/// TaktBonusPlan 实体国际化翻译种子（键前缀 entity.bonusplan.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBonusPlanI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBonusPlan 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 bonusplan 实体翻译...", tenantCode);

        foreach (var item in GetBonusPlanTranslations())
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

        TaktLogger.Information("TaktBonusPlan 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBonusPlan 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.bonusplan._self / entity.bonusplan.{{field}}；ResourceGroup=Compensation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBonusPlanTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.bonusplan._self
            new CultureLineSeedItem("entity.bonusplan._self", "en-US", "Bonus Plan Information_us", "实体名称"),
            // entity.bonusplan._self
            new CultureLineSeedItem("entity.bonusplan._self", "ja-JP", "奖金方案信息_jp", "实体名称"),
            // entity.bonusplan._self
            new CultureLineSeedItem("entity.bonusplan._self", "zh-CN", "奖金方案信息", "实体名称"),
            // entity.bonusplan._self
            new CultureLineSeedItem("entity.bonusplan._self", "zh-HK", "奖金方案信息_hk", "实体名称"),

            // entity.bonusplan.plancode
            new CultureLineSeedItem("entity.bonusplan.plancode", "en-US", "方案编码_us", "方案编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：奖金方案）"),
            // entity.bonusplan.plancode
            new CultureLineSeedItem("entity.bonusplan.plancode", "ja-JP", "方案编码_jp", "方案编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：奖金方案）"),
            // entity.bonusplan.plancode
            new CultureLineSeedItem("entity.bonusplan.plancode", "zh-CN", "方案编码", "方案编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：奖金方案）"),
            // entity.bonusplan.plancode
            new CultureLineSeedItem("entity.bonusplan.plancode", "zh-HK", "方案编码_hk", "方案编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 方案编码规则生成并展示，非手输；单据类型菜单：奖金方案）"),

            // entity.bonusplan.planname
            new CultureLineSeedItem("entity.bonusplan.planname", "en-US", "方案名称_us", "方案名称"),
            // entity.bonusplan.planname
            new CultureLineSeedItem("entity.bonusplan.planname", "ja-JP", "方案名称_jp", "方案名称"),
            // entity.bonusplan.planname
            new CultureLineSeedItem("entity.bonusplan.planname", "zh-CN", "方案名称", "方案名称"),
            // entity.bonusplan.planname
            new CultureLineSeedItem("entity.bonusplan.planname", "zh-HK", "方案名称_hk", "方案名称"),

            // entity.bonusplan.bonustype
            new CultureLineSeedItem("entity.bonusplan.bonustype", "en-US", "奖金类型_us", "奖金类型（字典 humanresource_compensation_bonus_type；1=绩效奖金 2=项目奖金 3=年终奖金 4=专项奖金）"),
            // entity.bonusplan.bonustype
            new CultureLineSeedItem("entity.bonusplan.bonustype", "ja-JP", "奖金类型_jp", "奖金类型（字典 humanresource_compensation_bonus_type；1=绩效奖金 2=项目奖金 3=年终奖金 4=专项奖金）"),
            // entity.bonusplan.bonustype
            new CultureLineSeedItem("entity.bonusplan.bonustype", "zh-CN", "奖金类型", "奖金类型（字典 humanresource_compensation_bonus_type；1=绩效奖金 2=项目奖金 3=年终奖金 4=专项奖金）"),
            // entity.bonusplan.bonustype
            new CultureLineSeedItem("entity.bonusplan.bonustype", "zh-HK", "奖金类型_hk", "奖金类型（字典 humanresource_compensation_bonus_type；1=绩效奖金 2=项目奖金 3=年终奖金 4=专项奖金）"),

            // entity.bonusplan.calcmethod
            new CultureLineSeedItem("entity.bonusplan.calcmethod", "en-US", "计算方式_us", "计算方式（字典 humanresource_compensation_bonus_calc_method；1=固定金额 2=按比例 3=按公式）"),
            // entity.bonusplan.calcmethod
            new CultureLineSeedItem("entity.bonusplan.calcmethod", "ja-JP", "计算方式_jp", "计算方式（字典 humanresource_compensation_bonus_calc_method；1=固定金额 2=按比例 3=按公式）"),
            // entity.bonusplan.calcmethod
            new CultureLineSeedItem("entity.bonusplan.calcmethod", "zh-CN", "计算方式", "计算方式（字典 humanresource_compensation_bonus_calc_method；1=固定金额 2=按比例 3=按公式）"),
            // entity.bonusplan.calcmethod
            new CultureLineSeedItem("entity.bonusplan.calcmethod", "zh-HK", "计算方式_hk", "计算方式（字典 humanresource_compensation_bonus_calc_method；1=固定金额 2=按比例 3=按公式）"),

            // entity.bonusplan.salaryformulaid
            new CultureLineSeedItem("entity.bonusplan.salaryformulaid", "en-US", "计算公式ID_us", "计算公式（选项 TaktSalaryFormulas/options；calc_method=3 按公式时使用，DictValue=Id）"),
            // entity.bonusplan.salaryformulaid
            new CultureLineSeedItem("entity.bonusplan.salaryformulaid", "ja-JP", "计算公式ID_jp", "计算公式（选项 TaktSalaryFormulas/options；calc_method=3 按公式时使用，DictValue=Id）"),
            // entity.bonusplan.salaryformulaid
            new CultureLineSeedItem("entity.bonusplan.salaryformulaid", "zh-CN", "计算公式ID", "计算公式（选项 TaktSalaryFormulas/options；calc_method=3 按公式时使用，DictValue=Id）"),
            // entity.bonusplan.salaryformulaid
            new CultureLineSeedItem("entity.bonusplan.salaryformulaid", "zh-HK", "计算公式ID_hk", "计算公式（选项 TaktSalaryFormulas/options；calc_method=3 按公式时使用，DictValue=Id）"),

            // entity.bonusplan.defaultamount
            new CultureLineSeedItem("entity.bonusplan.defaultamount", "en-US", "默认金额_us", "默认奖金金额或基数（元）"),
            // entity.bonusplan.defaultamount
            new CultureLineSeedItem("entity.bonusplan.defaultamount", "ja-JP", "默认金额_jp", "默认奖金金额或基数（元）"),
            // entity.bonusplan.defaultamount
            new CultureLineSeedItem("entity.bonusplan.defaultamount", "zh-CN", "默认金额", "默认奖金金额或基数（元）"),
            // entity.bonusplan.defaultamount
            new CultureLineSeedItem("entity.bonusplan.defaultamount", "zh-HK", "默认金额_hk", "默认奖金金额或基数（元）"),

            // entity.bonusplan.effectivedate
            new CultureLineSeedItem("entity.bonusplan.effectivedate", "en-US", "生效日期_us", "生效日期"),
            // entity.bonusplan.effectivedate
            new CultureLineSeedItem("entity.bonusplan.effectivedate", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.bonusplan.effectivedate
            new CultureLineSeedItem("entity.bonusplan.effectivedate", "zh-CN", "生效日期", "生效日期"),
            // entity.bonusplan.effectivedate
            new CultureLineSeedItem("entity.bonusplan.effectivedate", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.bonusplan.description
            new CultureLineSeedItem("entity.bonusplan.description", "en-US", "方案说明_us", "方案说明"),
            // entity.bonusplan.description
            new CultureLineSeedItem("entity.bonusplan.description", "ja-JP", "方案说明_jp", "方案说明"),
            // entity.bonusplan.description
            new CultureLineSeedItem("entity.bonusplan.description", "zh-CN", "方案说明", "方案说明"),
            // entity.bonusplan.description
            new CultureLineSeedItem("entity.bonusplan.description", "zh-HK", "方案说明_hk", "方案说明"),

            // entity.bonusplan.planstatus
            new CultureLineSeedItem("entity.bonusplan.planstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.bonusplan.planstatus
            new CultureLineSeedItem("entity.bonusplan.planstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.bonusplan.planstatus
            new CultureLineSeedItem("entity.bonusplan.planstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
            // entity.bonusplan.planstatus
            new CultureLineSeedItem("entity.bonusplan.planstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用 2=锁定）"),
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
        cultureLine.ResourceGroup = "Compensation";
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
