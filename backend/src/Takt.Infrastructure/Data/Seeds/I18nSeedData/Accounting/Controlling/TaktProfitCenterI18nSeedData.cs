// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Controlling
// 文件名称：TaktProfitCenterI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktProfitCenter 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Controlling;

/// <summary>
/// TaktProfitCenter 实体国际化翻译种子（键前缀 entity.profitcenter.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktProfitCenterI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktProfitCenter 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 profitcenter 实体翻译...", tenantCode);

        foreach (var item in GetProfitCenterTranslations())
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

        TaktLogger.Information("TaktProfitCenter 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktProfitCenter 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.profitcenter._self / entity.profitcenter.{{field}}；ResourceGroup=Controlling；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetProfitCenterTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.profitcenter._self
            new CultureLineSeedItem("entity.profitcenter._self", "en-US", "Profit Center Information_us", "实体名称"),
            // entity.profitcenter._self
            new CultureLineSeedItem("entity.profitcenter._self", "ja-JP", "利润中心信息_jp", "实体名称"),
            // entity.profitcenter._self
            new CultureLineSeedItem("entity.profitcenter._self", "zh-CN", "利润中心信息", "实体名称"),
            // entity.profitcenter._self
            new CultureLineSeedItem("entity.profitcenter._self", "zh-HK", "利润中心信息_hk", "实体名称"),

            // entity.profitcenter.code
            new CultureLineSeedItem("entity.profitcenter.code", "en-US", "利润中心编码_us", "利润中心编码（10位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 利润中心编码规则生成并展示，非手输；单据类型菜单：利润中心）"),
            // entity.profitcenter.code
            new CultureLineSeedItem("entity.profitcenter.code", "ja-JP", "利润中心编码_jp", "利润中心编码（10位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 利润中心编码规则生成并展示，非手输；单据类型菜单：利润中心）"),
            // entity.profitcenter.code
            new CultureLineSeedItem("entity.profitcenter.code", "zh-CN", "利润中心编码", "利润中心编码（10位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 利润中心编码规则生成并展示，非手输；单据类型菜单：利润中心）"),
            // entity.profitcenter.code
            new CultureLineSeedItem("entity.profitcenter.code", "zh-HK", "利润中心编码_hk", "利润中心编码（10位，租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 利润中心编码规则生成并展示，非手输；单据类型菜单：利润中心）"),

            // entity.profitcenter.name
            new CultureLineSeedItem("entity.profitcenter.name", "en-US", "利润中心名称_us", "利润中心名称"),
            // entity.profitcenter.name
            new CultureLineSeedItem("entity.profitcenter.name", "ja-JP", "利润中心名称_jp", "利润中心名称"),
            // entity.profitcenter.name
            new CultureLineSeedItem("entity.profitcenter.name", "zh-CN", "利润中心名称", "利润中心名称"),
            // entity.profitcenter.name
            new CultureLineSeedItem("entity.profitcenter.name", "zh-HK", "利润中心名称_hk", "利润中心名称"),

            // entity.profitcenter.parentid
            new CultureLineSeedItem("entity.profitcenter.parentid", "en-US", "父级ID_us", "父级 ID"),
            // entity.profitcenter.parentid
            new CultureLineSeedItem("entity.profitcenter.parentid", "ja-JP", "父级ID_jp", "父级 ID"),
            // entity.profitcenter.parentid
            new CultureLineSeedItem("entity.profitcenter.parentid", "zh-CN", "父级ID", "父级 ID"),
            // entity.profitcenter.parentid
            new CultureLineSeedItem("entity.profitcenter.parentid", "zh-HK", "父级ID_hk", "父级 ID"),

            // entity.profitcenter.managerid
            new CultureLineSeedItem("entity.profitcenter.managerid", "en-US", "负责人ID_us", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),
            // entity.profitcenter.managerid
            new CultureLineSeedItem("entity.profitcenter.managerid", "ja-JP", "负责人ID_jp", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),
            // entity.profitcenter.managerid
            new CultureLineSeedItem("entity.profitcenter.managerid", "zh-CN", "负责人ID", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),
            // entity.profitcenter.managerid
            new CultureLineSeedItem("entity.profitcenter.managerid", "zh-HK", "负责人ID_hk", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),

            // entity.profitcenter.managername
            new CultureLineSeedItem("entity.profitcenter.managername", "en-US", "负责人姓名_us", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),
            // entity.profitcenter.managername
            new CultureLineSeedItem("entity.profitcenter.managername", "ja-JP", "负责人姓名_jp", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),
            // entity.profitcenter.managername
            new CultureLineSeedItem("entity.profitcenter.managername", "zh-CN", "负责人姓名", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),
            // entity.profitcenter.managername
            new CultureLineSeedItem("entity.profitcenter.managername", "zh-HK", "负责人姓名_hk", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),

            // entity.profitcenter.deptid
            new CultureLineSeedItem("entity.profitcenter.deptid", "en-US", "所属部门ID_us", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.profitcenter.deptid
            new CultureLineSeedItem("entity.profitcenter.deptid", "ja-JP", "所属部门ID_jp", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.profitcenter.deptid
            new CultureLineSeedItem("entity.profitcenter.deptid", "zh-CN", "所属部门ID", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.profitcenter.deptid
            new CultureLineSeedItem("entity.profitcenter.deptid", "zh-HK", "所属部门ID_hk", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),

            // entity.profitcenter.deptname
            new CultureLineSeedItem("entity.profitcenter.deptname", "en-US", "所属部门名称_us", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.profitcenter.deptname
            new CultureLineSeedItem("entity.profitcenter.deptname", "ja-JP", "所属部门名称_jp", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.profitcenter.deptname
            new CultureLineSeedItem("entity.profitcenter.deptname", "zh-CN", "所属部门名称", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.profitcenter.deptname
            new CultureLineSeedItem("entity.profitcenter.deptname", "zh-HK", "所属部门名称_hk", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),

            // entity.profitcenter.level
            new CultureLineSeedItem("entity.profitcenter.level", "en-US", "利润中心层级_us", "利润中心层级"),
            // entity.profitcenter.level
            new CultureLineSeedItem("entity.profitcenter.level", "ja-JP", "利润中心层级_jp", "利润中心层级"),
            // entity.profitcenter.level
            new CultureLineSeedItem("entity.profitcenter.level", "zh-CN", "利润中心层级", "利润中心层级"),
            // entity.profitcenter.level
            new CultureLineSeedItem("entity.profitcenter.level", "zh-HK", "利润中心层级_hk", "利润中心层级"),

            // entity.profitcenter.validfrom
            new CultureLineSeedItem("entity.profitcenter.validfrom", "en-US", "有效起始日_us", "有效起始日"),
            // entity.profitcenter.validfrom
            new CultureLineSeedItem("entity.profitcenter.validfrom", "ja-JP", "有效起始日_jp", "有效起始日"),
            // entity.profitcenter.validfrom
            new CultureLineSeedItem("entity.profitcenter.validfrom", "zh-CN", "有效起始日", "有效起始日"),
            // entity.profitcenter.validfrom
            new CultureLineSeedItem("entity.profitcenter.validfrom", "zh-HK", "有效起始日_hk", "有效起始日"),

            // entity.profitcenter.validto
            new CultureLineSeedItem("entity.profitcenter.validto", "en-US", "有效截止日_us", "有效截止日"),
            // entity.profitcenter.validto
            new CultureLineSeedItem("entity.profitcenter.validto", "ja-JP", "有效截止日_jp", "有效截止日"),
            // entity.profitcenter.validto
            new CultureLineSeedItem("entity.profitcenter.validto", "zh-CN", "有效截止日", "有效截止日"),
            // entity.profitcenter.validto
            new CultureLineSeedItem("entity.profitcenter.validto", "zh-HK", "有效截止日_hk", "有效截止日"),

            // entity.profitcenter.sortorder
            new CultureLineSeedItem("entity.profitcenter.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.profitcenter.sortorder
            new CultureLineSeedItem("entity.profitcenter.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.profitcenter.sortorder
            new CultureLineSeedItem("entity.profitcenter.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.profitcenter.sortorder
            new CultureLineSeedItem("entity.profitcenter.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.profitcenter.status
            new CultureLineSeedItem("entity.profitcenter.status", "en-US", "利润中心状态_us", "利润中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.profitcenter.status
            new CultureLineSeedItem("entity.profitcenter.status", "ja-JP", "利润中心状态_jp", "利润中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.profitcenter.status
            new CultureLineSeedItem("entity.profitcenter.status", "zh-CN", "利润中心状态", "利润中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.profitcenter.status
            new CultureLineSeedItem("entity.profitcenter.status", "zh-HK", "利润中心状态_hk", "利润中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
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
        cultureLine.ResourceGroup = "Controlling";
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
