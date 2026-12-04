// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance
// 文件名称：TaktTripLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktTripLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Attendance;

/// <summary>
/// TaktTripLine 实体国际化翻译种子（键前缀 entity.tripline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktTripLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktTripLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 tripline 实体翻译...", tenantCode);

        foreach (var item in GetTripLineTranslations())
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

        TaktLogger.Information("TaktTripLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktTripLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.tripline._self / entity.tripline.{{field}}；ResourceGroup=Attendance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetTripLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.tripline._self
            new CultureLineSeedItem("entity.tripline._self", "en-US", "Trip Line Information_us", "实体名称"),
            // entity.tripline._self
            new CultureLineSeedItem("entity.tripline._self", "ja-JP", "出差申请明细信息_jp", "实体名称"),
            // entity.tripline._self
            new CultureLineSeedItem("entity.tripline._self", "zh-CN", "出差申请明细信息", "实体名称"),
            // entity.tripline._self
            new CultureLineSeedItem("entity.tripline._self", "zh-HK", "出差申请明细信息_hk", "实体名称"),

            // entity.tripline.tripheaderid
            new CultureLineSeedItem("entity.tripline.tripheaderid", "en-US", "出差申请单ID_us", "出差申请单（关联 TaktTripHeader.Id，主子表关系）"),
            // entity.tripline.tripheaderid
            new CultureLineSeedItem("entity.tripline.tripheaderid", "ja-JP", "出差申请单ID_jp", "出差申请单（关联 TaktTripHeader.Id，主子表关系）"),
            // entity.tripline.tripheaderid
            new CultureLineSeedItem("entity.tripline.tripheaderid", "zh-CN", "出差申请单ID", "出差申请单（关联 TaktTripHeader.Id，主子表关系）"),
            // entity.tripline.tripheaderid
            new CultureLineSeedItem("entity.tripline.tripheaderid", "zh-HK", "出差申请单ID_hk", "出差申请单（关联 TaktTripHeader.Id，主子表关系）"),

            // entity.tripline.linenumber
            new CultureLineSeedItem("entity.tripline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.tripline.linenumber
            new CultureLineSeedItem("entity.tripline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.tripline.linenumber
            new CultureLineSeedItem("entity.tripline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.tripline.linenumber
            new CultureLineSeedItem("entity.tripline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.tripline.employeeid
            new CultureLineSeedItem("entity.tripline.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.tripline.employeeid
            new CultureLineSeedItem("entity.tripline.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.tripline.employeeid
            new CultureLineSeedItem("entity.tripline.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.tripline.employeeid
            new CultureLineSeedItem("entity.tripline.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.tripline.employeename
            new CultureLineSeedItem("entity.tripline.employeename", "en-US", "员工姓名_us", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.tripline.employeename
            new CultureLineSeedItem("entity.tripline.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.tripline.employeename
            new CultureLineSeedItem("entity.tripline.employeename", "zh-CN", "员工姓名", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.tripline.employeename
            new CultureLineSeedItem("entity.tripline.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余：按 EmployeeHeaderId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.tripline.isobsolete
            new CultureLineSeedItem("entity.tripline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.tripline.isobsolete
            new CultureLineSeedItem("entity.tripline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.tripline.isobsolete
            new CultureLineSeedItem("entity.tripline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.tripline.isobsolete
            new CultureLineSeedItem("entity.tripline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.tripline.tripheader
            new CultureLineSeedItem("entity.tripline.tripheader", "en-US", "出差主表_us", "出差主表"),
            // entity.tripline.tripheader
            new CultureLineSeedItem("entity.tripline.tripheader", "ja-JP", "出差主表_jp", "出差主表"),
            // entity.tripline.tripheader
            new CultureLineSeedItem("entity.tripline.tripheader", "zh-CN", "出差主表", "出差主表"),
            // entity.tripline.tripheader
            new CultureLineSeedItem("entity.tripline.tripheader", "zh-HK", "出差主表_hk", "出差主表"),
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
        cultureLine.ResourceGroup = "Attendance";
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
