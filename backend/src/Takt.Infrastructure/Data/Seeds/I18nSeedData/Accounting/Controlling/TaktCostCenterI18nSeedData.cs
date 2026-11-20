// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Controlling
// 文件名称：TaktCostCenterI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：CostCenter 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCostCenter 实体国际化翻译种子（键前缀 entity.costcenter.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCostCenterI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCostCenter 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 costcenter 实体翻译...", tenantCode);

        foreach (var item in GetCostCenterTranslations())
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

        TaktLogger.Information("TaktCostCenter 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCostCenter 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.costcenter._self / entity.costcenter.{{field}}；ResourceGroup=Controlling；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCostCenterTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.costcenter._self
            new CultureLineSeedItem("entity.costcenter._self", "en-US", "Cost Center Information_us", "实体名称"),
            // entity.costcenter._self
            new CultureLineSeedItem("entity.costcenter._self", "ja-JP", "成本中心信息_jp", "实体名称"),
            // entity.costcenter._self
            new CultureLineSeedItem("entity.costcenter._self", "zh-CN", "成本中心信息", "实体名称"),
            // entity.costcenter._self
            new CultureLineSeedItem("entity.costcenter._self", "zh-HK", "成本中心信息_hk", "实体名称"),

            // entity.costcenter.code
            new CultureLineSeedItem("entity.costcenter.code", "en-US", "成本中心编码_us", "成本中心编码（6 位，与部门编码同长；租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本中心编码规则生成并展示，非手输；单据类型菜单：成本中心）"),
            // entity.costcenter.code
            new CultureLineSeedItem("entity.costcenter.code", "ja-JP", "成本中心编码_jp", "成本中心编码（6 位，与部门编码同长；租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本中心编码规则生成并展示，非手输；单据类型菜单：成本中心）"),
            // entity.costcenter.code
            new CultureLineSeedItem("entity.costcenter.code", "zh-CN", "成本中心编码", "成本中心编码（6 位，与部门编码同长；租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本中心编码规则生成并展示，非手输；单据类型菜单：成本中心）"),
            // entity.costcenter.code
            new CultureLineSeedItem("entity.costcenter.code", "zh-HK", "成本中心编码_hk", "成本中心编码（6 位，与部门编码同长；租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 成本中心编码规则生成并展示，非手输；单据类型菜单：成本中心）"),

            // entity.costcenter.name
            new CultureLineSeedItem("entity.costcenter.name", "en-US", "成本中心名称_us", "成本中心名称"),
            // entity.costcenter.name
            new CultureLineSeedItem("entity.costcenter.name", "ja-JP", "成本中心名称_jp", "成本中心名称"),
            // entity.costcenter.name
            new CultureLineSeedItem("entity.costcenter.name", "zh-CN", "成本中心名称", "成本中心名称"),
            // entity.costcenter.name
            new CultureLineSeedItem("entity.costcenter.name", "zh-HK", "成本中心名称_hk", "成本中心名称"),

            // entity.costcenter.parentid
            new CultureLineSeedItem("entity.costcenter.parentid", "en-US", "父级ID_us", "父级 ID（0 表示根节点）"),
            // entity.costcenter.parentid
            new CultureLineSeedItem("entity.costcenter.parentid", "ja-JP", "父级ID_jp", "父级 ID（0 表示根节点）"),
            // entity.costcenter.parentid
            new CultureLineSeedItem("entity.costcenter.parentid", "zh-CN", "父级ID", "父级 ID（0 表示根节点）"),
            // entity.costcenter.parentid
            new CultureLineSeedItem("entity.costcenter.parentid", "zh-HK", "父级ID_hk", "父级 ID（0 表示根节点）"),

            // entity.costcenter.type
            new CultureLineSeedItem("entity.costcenter.type", "en-US", "成本中心类型_us", "成本中心类型（字典 accounting_controlling_cost_center_type；DictValue=F/G/H/L/S）"),
            // entity.costcenter.type
            new CultureLineSeedItem("entity.costcenter.type", "ja-JP", "成本中心类型_jp", "成本中心类型（字典 accounting_controlling_cost_center_type；DictValue=F/G/H/L/S）"),
            // entity.costcenter.type
            new CultureLineSeedItem("entity.costcenter.type", "zh-CN", "成本中心类型", "成本中心类型（字典 accounting_controlling_cost_center_type；DictValue=F/G/H/L/S）"),
            // entity.costcenter.type
            new CultureLineSeedItem("entity.costcenter.type", "zh-HK", "成本中心类型_hk", "成本中心类型（字典 accounting_controlling_cost_center_type；DictValue=F/G/H/L/S）"),

            // entity.costcenter.managerid
            new CultureLineSeedItem("entity.costcenter.managerid", "en-US", "负责人ID_us", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),
            // entity.costcenter.managerid
            new CultureLineSeedItem("entity.costcenter.managerid", "ja-JP", "负责人ID_jp", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),
            // entity.costcenter.managerid
            new CultureLineSeedItem("entity.costcenter.managerid", "zh-CN", "负责人ID", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),
            // entity.costcenter.managerid
            new CultureLineSeedItem("entity.costcenter.managerid", "zh-HK", "负责人ID_hk", "负责人用户 ID（选项 TaktUsers/options，DictValue=Id）"),

            // entity.costcenter.managername
            new CultureLineSeedItem("entity.costcenter.managername", "en-US", "负责人姓名_us", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),
            // entity.costcenter.managername
            new CultureLineSeedItem("entity.costcenter.managername", "ja-JP", "负责人姓名_jp", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),
            // entity.costcenter.managername
            new CultureLineSeedItem("entity.costcenter.managername", "zh-CN", "负责人姓名", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),
            // entity.costcenter.managername
            new CultureLineSeedItem("entity.costcenter.managername", "zh-HK", "负责人姓名_hk", "负责人姓名（冗余：按 ManagerId 取 TaktUser.NickName联动）"),

            // entity.costcenter.deptid
            new CultureLineSeedItem("entity.costcenter.deptid", "en-US", "所属部门ID_us", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.costcenter.deptid
            new CultureLineSeedItem("entity.costcenter.deptid", "ja-JP", "所属部门ID_jp", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.costcenter.deptid
            new CultureLineSeedItem("entity.costcenter.deptid", "zh-CN", "所属部门ID", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),
            // entity.costcenter.deptid
            new CultureLineSeedItem("entity.costcenter.deptid", "zh-HK", "所属部门ID_hk", "所属部门（选项 TaktDepts/tree-options,DictValue=Id）"),

            // entity.costcenter.deptname
            new CultureLineSeedItem("entity.costcenter.deptname", "en-US", "所属部门名称_us", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.costcenter.deptname
            new CultureLineSeedItem("entity.costcenter.deptname", "ja-JP", "所属部门名称_jp", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.costcenter.deptname
            new CultureLineSeedItem("entity.costcenter.deptname", "zh-CN", "所属部门名称", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),
            // entity.costcenter.deptname
            new CultureLineSeedItem("entity.costcenter.deptname", "zh-HK", "所属部门名称_hk", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName联动）"),

            // entity.costcenter.level
            new CultureLineSeedItem("entity.costcenter.level", "en-US", "成本中心层级_us", "成本中心层级"),
            // entity.costcenter.level
            new CultureLineSeedItem("entity.costcenter.level", "ja-JP", "成本中心层级_jp", "成本中心层级"),
            // entity.costcenter.level
            new CultureLineSeedItem("entity.costcenter.level", "zh-CN", "成本中心层级", "成本中心层级"),
            // entity.costcenter.level
            new CultureLineSeedItem("entity.costcenter.level", "zh-HK", "成本中心层级_hk", "成本中心层级"),

            // entity.costcenter.validfrom
            new CultureLineSeedItem("entity.costcenter.validfrom", "en-US", "生效日期_us", "生效日期"),
            // entity.costcenter.validfrom
            new CultureLineSeedItem("entity.costcenter.validfrom", "ja-JP", "生效日期_jp", "生效日期"),
            // entity.costcenter.validfrom
            new CultureLineSeedItem("entity.costcenter.validfrom", "zh-CN", "生效日期", "生效日期"),
            // entity.costcenter.validfrom
            new CultureLineSeedItem("entity.costcenter.validfrom", "zh-HK", "生效日期_hk", "生效日期"),

            // entity.costcenter.validto
            new CultureLineSeedItem("entity.costcenter.validto", "en-US", "失效日期_us", "失效日期"),
            // entity.costcenter.validto
            new CultureLineSeedItem("entity.costcenter.validto", "ja-JP", "失效日期_jp", "失效日期"),
            // entity.costcenter.validto
            new CultureLineSeedItem("entity.costcenter.validto", "zh-CN", "失效日期", "失效日期"),
            // entity.costcenter.validto
            new CultureLineSeedItem("entity.costcenter.validto", "zh-HK", "失效日期_hk", "失效日期"),

            // entity.costcenter.sortorder
            new CultureLineSeedItem("entity.costcenter.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.costcenter.sortorder
            new CultureLineSeedItem("entity.costcenter.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.costcenter.sortorder
            new CultureLineSeedItem("entity.costcenter.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.costcenter.sortorder
            new CultureLineSeedItem("entity.costcenter.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.costcenter.status
            new CultureLineSeedItem("entity.costcenter.status", "en-US", "成本中心状态_us", "成本中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.costcenter.status
            new CultureLineSeedItem("entity.costcenter.status", "ja-JP", "成本中心状态_jp", "成本中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.costcenter.status
            new CultureLineSeedItem("entity.costcenter.status", "zh-CN", "成本中心状态", "成本中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.costcenter.status
            new CultureLineSeedItem("entity.costcenter.status", "zh-HK", "成本中心状态_hk", "成本中心状态（字典 sys_normal_disable；1=启用，0=禁用）"),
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
