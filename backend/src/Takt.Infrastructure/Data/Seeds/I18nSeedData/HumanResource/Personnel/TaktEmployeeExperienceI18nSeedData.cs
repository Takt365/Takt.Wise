// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeExperienceI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeExperience 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel;

/// <summary>
/// TaktEmployeeExperience 实体国际化翻译种子（键前缀 entity.employeeexperience.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeExperienceI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeExperience 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeeexperience 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeExperienceTranslations())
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

        TaktLogger.Information("TaktEmployeeExperience 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeExperience 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeeexperience._self / entity.employeeexperience.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeExperienceTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeeexperience._self
            new CultureLineSeedItem("entity.employeeexperience._self", "en-US", "Employee Experience Information_us", "实体名称"),
            // entity.employeeexperience._self
            new CultureLineSeedItem("entity.employeeexperience._self", "ja-JP", "员工外部工作经历信息_jp", "实体名称"),
            // entity.employeeexperience._self
            new CultureLineSeedItem("entity.employeeexperience._self", "zh-CN", "员工外部工作经历信息", "实体名称"),
            // entity.employeeexperience._self
            new CultureLineSeedItem("entity.employeeexperience._self", "zh-HK", "员工外部工作经历信息_hk", "实体名称"),

            // entity.employeeexperience.employeeid
            new CultureLineSeedItem("entity.employeeexperience.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeeexperience.employeeid
            new CultureLineSeedItem("entity.employeeexperience.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeeexperience.employeeid
            new CultureLineSeedItem("entity.employeeexperience.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeeexperience.employeeid
            new CultureLineSeedItem("entity.employeeexperience.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeeexperience.employeecode
            new CultureLineSeedItem("entity.employeeexperience.employeecode", "en-US", "员工编码_us", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeeexperience.employeecode
            new CultureLineSeedItem("entity.employeeexperience.employeecode", "ja-JP", "员工编码_jp", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeeexperience.employeecode
            new CultureLineSeedItem("entity.employeeexperience.employeecode", "zh-CN", "员工编码", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeeexperience.employeecode
            new CultureLineSeedItem("entity.employeeexperience.employeecode", "zh-HK", "员工编码_hk", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),

            // entity.employeeexperience.employeename
            new CultureLineSeedItem("entity.employeeexperience.employeename", "en-US", "员工姓名_us", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeeexperience.employeename
            new CultureLineSeedItem("entity.employeeexperience.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeeexperience.employeename
            new CultureLineSeedItem("entity.employeeexperience.employeename", "zh-CN", "员工姓名", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeeexperience.employeename
            new CultureLineSeedItem("entity.employeeexperience.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),

            // entity.employeeexperience.companyname
            new CultureLineSeedItem("entity.employeeexperience.companyname", "en-US", "工作单位_us", "工作单位名称"),
            // entity.employeeexperience.companyname
            new CultureLineSeedItem("entity.employeeexperience.companyname", "ja-JP", "工作单位_jp", "工作单位名称"),
            // entity.employeeexperience.companyname
            new CultureLineSeedItem("entity.employeeexperience.companyname", "zh-CN", "工作单位", "工作单位名称"),
            // entity.employeeexperience.companyname
            new CultureLineSeedItem("entity.employeeexperience.companyname", "zh-HK", "工作单位_hk", "工作单位名称"),

            // entity.employeeexperience.positionname
            new CultureLineSeedItem("entity.employeeexperience.positionname", "en-US", "职位名称_us", "职位名称"),
            // entity.employeeexperience.positionname
            new CultureLineSeedItem("entity.employeeexperience.positionname", "ja-JP", "职位名称_jp", "职位名称"),
            // entity.employeeexperience.positionname
            new CultureLineSeedItem("entity.employeeexperience.positionname", "zh-CN", "职位名称", "职位名称"),
            // entity.employeeexperience.positionname
            new CultureLineSeedItem("entity.employeeexperience.positionname", "zh-HK", "职位名称_hk", "职位名称"),

            // entity.employeeexperience.jobcontent
            new CultureLineSeedItem("entity.employeeexperience.jobcontent", "en-US", "工作内容_us", "工作内容"),
            // entity.employeeexperience.jobcontent
            new CultureLineSeedItem("entity.employeeexperience.jobcontent", "ja-JP", "工作内容_jp", "工作内容"),
            // entity.employeeexperience.jobcontent
            new CultureLineSeedItem("entity.employeeexperience.jobcontent", "zh-CN", "工作内容", "工作内容"),
            // entity.employeeexperience.jobcontent
            new CultureLineSeedItem("entity.employeeexperience.jobcontent", "zh-HK", "工作内容_hk", "工作内容"),

            // entity.employeeexperience.startdate
            new CultureLineSeedItem("entity.employeeexperience.startdate", "en-US", "开始日期_us", "开始日期"),
            // entity.employeeexperience.startdate
            new CultureLineSeedItem("entity.employeeexperience.startdate", "ja-JP", "开始日期_jp", "开始日期"),
            // entity.employeeexperience.startdate
            new CultureLineSeedItem("entity.employeeexperience.startdate", "zh-CN", "开始日期", "开始日期"),
            // entity.employeeexperience.startdate
            new CultureLineSeedItem("entity.employeeexperience.startdate", "zh-HK", "开始日期_hk", "开始日期"),

            // entity.employeeexperience.enddate
            new CultureLineSeedItem("entity.employeeexperience.enddate", "en-US", "结束日期_us", "结束日期"),
            // entity.employeeexperience.enddate
            new CultureLineSeedItem("entity.employeeexperience.enddate", "ja-JP", "结束日期_jp", "结束日期"),
            // entity.employeeexperience.enddate
            new CultureLineSeedItem("entity.employeeexperience.enddate", "zh-CN", "结束日期", "结束日期"),
            // entity.employeeexperience.enddate
            new CultureLineSeedItem("entity.employeeexperience.enddate", "zh-HK", "结束日期_hk", "结束日期"),

            // entity.employeeexperience.witnessname
            new CultureLineSeedItem("entity.employeeexperience.witnessname", "en-US", "证明人姓名_us", "证明人姓名"),
            // entity.employeeexperience.witnessname
            new CultureLineSeedItem("entity.employeeexperience.witnessname", "ja-JP", "证明人姓名_jp", "证明人姓名"),
            // entity.employeeexperience.witnessname
            new CultureLineSeedItem("entity.employeeexperience.witnessname", "zh-CN", "证明人姓名", "证明人姓名"),
            // entity.employeeexperience.witnessname
            new CultureLineSeedItem("entity.employeeexperience.witnessname", "zh-HK", "证明人姓名_hk", "证明人姓名"),

            // entity.employeeexperience.witnessphone
            new CultureLineSeedItem("entity.employeeexperience.witnessphone", "en-US", "证明人电话_us", "证明人电话"),
            // entity.employeeexperience.witnessphone
            new CultureLineSeedItem("entity.employeeexperience.witnessphone", "ja-JP", "证明人电话_jp", "证明人电话"),
            // entity.employeeexperience.witnessphone
            new CultureLineSeedItem("entity.employeeexperience.witnessphone", "zh-CN", "证明人电话", "证明人电话"),
            // entity.employeeexperience.witnessphone
            new CultureLineSeedItem("entity.employeeexperience.witnessphone", "zh-HK", "证明人电话_hk", "证明人电话"),

            // entity.employeeexperience.employeeheader
            new CultureLineSeedItem("entity.employeeexperience.employeeheader", "en-US", "员工主档_us", "员工主档（多对一）"),
            // entity.employeeexperience.employeeheader
            new CultureLineSeedItem("entity.employeeexperience.employeeheader", "ja-JP", "员工主档_jp", "员工主档（多对一）"),
            // entity.employeeexperience.employeeheader
            new CultureLineSeedItem("entity.employeeexperience.employeeheader", "zh-CN", "员工主档", "员工主档（多对一）"),
            // entity.employeeexperience.employeeheader
            new CultureLineSeedItem("entity.employeeexperience.employeeheader", "zh-HK", "员工主档_hk", "员工主档（多对一）"),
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
        cultureLine.ResourceGroup = "Personnel";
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
