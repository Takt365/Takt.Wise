// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktComplaintGroupI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktComplaintGroup 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint;

/// <summary>
/// TaktComplaintGroup 实体国际化翻译种子（键前缀 entity.complaintgroup.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktComplaintGroupI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktComplaintGroup 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 complaintgroup 实体翻译...", tenantCode);

        foreach (var item in GetComplaintGroupTranslations())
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

        TaktLogger.Information("TaktComplaintGroup 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktComplaintGroup 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.complaintgroup._self / entity.complaintgroup.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetComplaintGroupTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.complaintgroup._self
            new CultureLineSeedItem("entity.complaintgroup._self", "en-US", "Complaint Group Information_us", "实体名称"),
            // entity.complaintgroup._self
            new CultureLineSeedItem("entity.complaintgroup._self", "ja-JP", "客诉组主数据信息_jp", "实体名称"),
            // entity.complaintgroup._self
            new CultureLineSeedItem("entity.complaintgroup._self", "zh-CN", "客诉组主数据信息", "实体名称"),
            // entity.complaintgroup._self
            new CultureLineSeedItem("entity.complaintgroup._self", "zh-HK", "客诉组主数据信息_hk", "实体名称"),

            // entity.complaintgroup.code
            new CultureLineSeedItem("entity.complaintgroup.code", "en-US", "客诉组编码_us", "客诉组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 客诉组编码规则生成并展示，非手输；单据类型菜单：客诉组）"),
            // entity.complaintgroup.code
            new CultureLineSeedItem("entity.complaintgroup.code", "ja-JP", "客诉组编码_jp", "客诉组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 客诉组编码规则生成并展示，非手输；单据类型菜单：客诉组）"),
            // entity.complaintgroup.code
            new CultureLineSeedItem("entity.complaintgroup.code", "zh-CN", "客诉组编码", "客诉组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 客诉组编码规则生成并展示，非手输；单据类型菜单：客诉组）"),
            // entity.complaintgroup.code
            new CultureLineSeedItem("entity.complaintgroup.code", "zh-HK", "客诉组编码_hk", "客诉组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 客诉组编码规则生成并展示，非手输；单据类型菜单：客诉组）"),

            // entity.complaintgroup.name
            new CultureLineSeedItem("entity.complaintgroup.name", "en-US", "客诉组名称_us", "客诉组名称"),
            // entity.complaintgroup.name
            new CultureLineSeedItem("entity.complaintgroup.name", "ja-JP", "客诉组名称_jp", "客诉组名称"),
            // entity.complaintgroup.name
            new CultureLineSeedItem("entity.complaintgroup.name", "zh-CN", "客诉组名称", "客诉组名称"),
            // entity.complaintgroup.name
            new CultureLineSeedItem("entity.complaintgroup.name", "zh-HK", "客诉组名称_hk", "客诉组名称"),

            // entity.complaintgroup.description
            new CultureLineSeedItem("entity.complaintgroup.description", "en-US", "客诉组描述_us", "客诉组描述"),
            // entity.complaintgroup.description
            new CultureLineSeedItem("entity.complaintgroup.description", "ja-JP", "客诉组描述_jp", "客诉组描述"),
            // entity.complaintgroup.description
            new CultureLineSeedItem("entity.complaintgroup.description", "zh-CN", "客诉组描述", "客诉组描述"),
            // entity.complaintgroup.description
            new CultureLineSeedItem("entity.complaintgroup.description", "zh-HK", "客诉组描述_hk", "客诉组描述"),

            // entity.complaintgroup.category
            new CultureLineSeedItem("entity.complaintgroup.category", "en-US", "客诉组类别_us", "客诉组类别（字典 logistics_quality_complaint_group_category；1=责任组 2=处理组 3=改善组 4=评价组 5=调查组）"),
            // entity.complaintgroup.category
            new CultureLineSeedItem("entity.complaintgroup.category", "ja-JP", "客诉组类别_jp", "客诉组类别（字典 logistics_quality_complaint_group_category；1=责任组 2=处理组 3=改善组 4=评价组 5=调查组）"),
            // entity.complaintgroup.category
            new CultureLineSeedItem("entity.complaintgroup.category", "zh-CN", "客诉组类别", "客诉组类别（字典 logistics_quality_complaint_group_category；1=责任组 2=处理组 3=改善组 4=评价组 5=调查组）"),
            // entity.complaintgroup.category
            new CultureLineSeedItem("entity.complaintgroup.category", "zh-HK", "客诉组类别_hk", "客诉组类别（字典 logistics_quality_complaint_group_category；1=责任组 2=处理组 3=改善组 4=评价组 5=调查组）"),

            // entity.complaintgroup.contactphone
            new CultureLineSeedItem("entity.complaintgroup.contactphone", "en-US", "联系电话_us", "联系电话"),
            // entity.complaintgroup.contactphone
            new CultureLineSeedItem("entity.complaintgroup.contactphone", "ja-JP", "联系电话_jp", "联系电话"),
            // entity.complaintgroup.contactphone
            new CultureLineSeedItem("entity.complaintgroup.contactphone", "zh-CN", "联系电话", "联系电话"),
            // entity.complaintgroup.contactphone
            new CultureLineSeedItem("entity.complaintgroup.contactphone", "zh-HK", "联系电话_hk", "联系电话"),

            // entity.complaintgroup.contactemail
            new CultureLineSeedItem("entity.complaintgroup.contactemail", "en-US", "联系邮箱_us", "联系邮箱"),
            // entity.complaintgroup.contactemail
            new CultureLineSeedItem("entity.complaintgroup.contactemail", "ja-JP", "联系邮箱_jp", "联系邮箱"),
            // entity.complaintgroup.contactemail
            new CultureLineSeedItem("entity.complaintgroup.contactemail", "zh-CN", "联系邮箱", "联系邮箱"),
            // entity.complaintgroup.contactemail
            new CultureLineSeedItem("entity.complaintgroup.contactemail", "zh-HK", "联系邮箱_hk", "联系邮箱"),

            // entity.complaintgroup.isbuiltin
            new CultureLineSeedItem("entity.complaintgroup.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.complaintgroup.isbuiltin
            new CultureLineSeedItem("entity.complaintgroup.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.complaintgroup.isbuiltin
            new CultureLineSeedItem("entity.complaintgroup.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.complaintgroup.isbuiltin
            new CultureLineSeedItem("entity.complaintgroup.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),

            // entity.complaintgroup.sortorder
            new CultureLineSeedItem("entity.complaintgroup.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.complaintgroup.sortorder
            new CultureLineSeedItem("entity.complaintgroup.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.complaintgroup.sortorder
            new CultureLineSeedItem("entity.complaintgroup.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.complaintgroup.sortorder
            new CultureLineSeedItem("entity.complaintgroup.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.complaintgroup.groupstatus
            new CultureLineSeedItem("entity.complaintgroup.groupstatus", "en-US", "客诉组状态_us", "客诉组状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.complaintgroup.groupstatus
            new CultureLineSeedItem("entity.complaintgroup.groupstatus", "ja-JP", "客诉组状态_jp", "客诉组状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.complaintgroup.groupstatus
            new CultureLineSeedItem("entity.complaintgroup.groupstatus", "zh-CN", "客诉组状态", "客诉组状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.complaintgroup.groupstatus
            new CultureLineSeedItem("entity.complaintgroup.groupstatus", "zh-HK", "客诉组状态_hk", "客诉组状态（字典 sys_normal_disable；1=启用，0=禁用）"),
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
        cultureLine.ResourceGroup = "Complaint";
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
