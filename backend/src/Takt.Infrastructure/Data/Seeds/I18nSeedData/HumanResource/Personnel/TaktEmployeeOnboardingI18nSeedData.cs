// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeOnboardingI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeOnboarding 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktEmployeeOnboarding 实体国际化翻译种子（键前缀 entity.employeeonboarding.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeOnboardingI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeOnboarding 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeeonboarding 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeOnboardingTranslations())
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

        TaktLogger.Information("TaktEmployeeOnboarding 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeOnboarding 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeeonboarding._self / entity.employeeonboarding.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeOnboardingTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeeonboarding._self
            new CultureLineSeedItem("entity.employeeonboarding._self", "en-US", "Employee Onboarding Information_us", "实体名称"),
            // entity.employeeonboarding._self
            new CultureLineSeedItem("entity.employeeonboarding._self", "ja-JP", "入职待办信息_jp", "实体名称"),
            // entity.employeeonboarding._self
            new CultureLineSeedItem("entity.employeeonboarding._self", "zh-CN", "入职待办信息", "实体名称"),
            // entity.employeeonboarding._self
            new CultureLineSeedItem("entity.employeeonboarding._self", "zh-HK", "入职待办信息_hk", "实体名称"),

            // entity.employeeonboarding.hiringid
            new CultureLineSeedItem("entity.employeeonboarding.hiringid", "en-US", "正式录用ID_us", "正式录用（选项 TaktTalentHirings/options；DictValue=Id）"),
            // entity.employeeonboarding.hiringid
            new CultureLineSeedItem("entity.employeeonboarding.hiringid", "ja-JP", "正式录用ID_jp", "正式录用（选项 TaktTalentHirings/options；DictValue=Id）"),
            // entity.employeeonboarding.hiringid
            new CultureLineSeedItem("entity.employeeonboarding.hiringid", "zh-CN", "正式录用ID", "正式录用（选项 TaktTalentHirings/options；DictValue=Id）"),
            // entity.employeeonboarding.hiringid
            new CultureLineSeedItem("entity.employeeonboarding.hiringid", "zh-HK", "正式录用ID_hk", "正式录用（选项 TaktTalentHirings/options；DictValue=Id）"),

            // entity.employeeonboarding.todocode
            new CultureLineSeedItem("entity.employeeonboarding.todocode", "en-US", "待办单号_us", "待办单号（租户+公司内业务编码）"),
            // entity.employeeonboarding.todocode
            new CultureLineSeedItem("entity.employeeonboarding.todocode", "ja-JP", "待办单号_jp", "待办单号（租户+公司内业务编码）"),
            // entity.employeeonboarding.todocode
            new CultureLineSeedItem("entity.employeeonboarding.todocode", "zh-CN", "待办单号", "待办单号（租户+公司内业务编码）"),
            // entity.employeeonboarding.todocode
            new CultureLineSeedItem("entity.employeeonboarding.todocode", "zh-HK", "待办单号_hk", "待办单号（租户+公司内业务编码）"),

            // entity.employeeonboarding.plannedjoineddate
            new CultureLineSeedItem("entity.employeeonboarding.plannedjoineddate", "en-US", "计划上岗日期_us", "计划上岗日期（JoinedDate 计划值）"),
            // entity.employeeonboarding.plannedjoineddate
            new CultureLineSeedItem("entity.employeeonboarding.plannedjoineddate", "ja-JP", "计划上岗日期_jp", "计划上岗日期（JoinedDate 计划值）"),
            // entity.employeeonboarding.plannedjoineddate
            new CultureLineSeedItem("entity.employeeonboarding.plannedjoineddate", "zh-CN", "计划上岗日期", "计划上岗日期（JoinedDate 计划值）"),
            // entity.employeeonboarding.plannedjoineddate
            new CultureLineSeedItem("entity.employeeonboarding.plannedjoineddate", "zh-HK", "计划上岗日期_hk", "计划上岗日期（JoinedDate 计划值）"),

            // entity.employeeonboarding.candidatename
            new CultureLineSeedItem("entity.employeeonboarding.candidatename", "en-US", "候选人姓名_us", "候选人姓名（快照）"),
            // entity.employeeonboarding.candidatename
            new CultureLineSeedItem("entity.employeeonboarding.candidatename", "ja-JP", "候选人姓名_jp", "候选人姓名（快照）"),
            // entity.employeeonboarding.candidatename
            new CultureLineSeedItem("entity.employeeonboarding.candidatename", "zh-CN", "候选人姓名", "候选人姓名（快照）"),
            // entity.employeeonboarding.candidatename
            new CultureLineSeedItem("entity.employeeonboarding.candidatename", "zh-HK", "候选人姓名_hk", "候选人姓名（快照）"),

            // entity.employeeonboarding.mobile
            new CultureLineSeedItem("entity.employeeonboarding.mobile", "en-US", "候选人手机_us", "候选人手机（快照）"),
            // entity.employeeonboarding.mobile
            new CultureLineSeedItem("entity.employeeonboarding.mobile", "ja-JP", "候选人手机_jp", "候选人手机（快照）"),
            // entity.employeeonboarding.mobile
            new CultureLineSeedItem("entity.employeeonboarding.mobile", "zh-CN", "候选人手机", "候选人手机（快照）"),
            // entity.employeeonboarding.mobile
            new CultureLineSeedItem("entity.employeeonboarding.mobile", "zh-HK", "候选人手机_hk", "候选人手机（快照）"),

            // entity.employeeonboarding.employeeid
            new CultureLineSeedItem("entity.employeeonboarding.employeeid", "en-US", "关联员工ID_us", "关联员工（选项 TaktEmployeeHeaders/options；建档后回填，可空，DictValue=Id）"),
            // entity.employeeonboarding.employeeid
            new CultureLineSeedItem("entity.employeeonboarding.employeeid", "ja-JP", "关联员工ID_jp", "关联员工（选项 TaktEmployeeHeaders/options；建档后回填，可空，DictValue=Id）"),
            // entity.employeeonboarding.employeeid
            new CultureLineSeedItem("entity.employeeonboarding.employeeid", "zh-CN", "关联员工ID", "关联员工（选项 TaktEmployeeHeaders/options；建档后回填，可空，DictValue=Id）"),
            // entity.employeeonboarding.employeeid
            new CultureLineSeedItem("entity.employeeonboarding.employeeid", "zh-HK", "关联员工ID_hk", "关联员工（选项 TaktEmployeeHeaders/options；建档后回填，可空，DictValue=Id）"),

            // entity.employeeonboarding.employeecode
            new CultureLineSeedItem("entity.employeeonboarding.employeecode", "en-US", "员工编码_us", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐；建档回填后可写，建档前可空）"),
            // entity.employeeonboarding.employeecode
            new CultureLineSeedItem("entity.employeeonboarding.employeecode", "ja-JP", "员工编码_jp", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐；建档回填后可写，建档前可空）"),
            // entity.employeeonboarding.employeecode
            new CultureLineSeedItem("entity.employeeonboarding.employeecode", "zh-CN", "员工编码", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐；建档回填后可写，建档前可空）"),
            // entity.employeeonboarding.employeecode
            new CultureLineSeedItem("entity.employeeonboarding.employeecode", "zh-HK", "员工编码_hk", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐；建档回填后可写，建档前可空）"),

            // entity.employeeonboarding.employeename
            new CultureLineSeedItem("entity.employeeonboarding.employeename", "en-US", "员工姓名_us", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐；建档回填后可写，建档前可空）"),
            // entity.employeeonboarding.employeename
            new CultureLineSeedItem("entity.employeeonboarding.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐；建档回填后可写，建档前可空）"),
            // entity.employeeonboarding.employeename
            new CultureLineSeedItem("entity.employeeonboarding.employeename", "zh-CN", "员工姓名", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐；建档回填后可写，建档前可空）"),
            // entity.employeeonboarding.employeename
            new CultureLineSeedItem("entity.employeeonboarding.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐；建档回填后可写，建档前可空）"),

            // entity.employeeonboarding.employeejoinedid
            new CultureLineSeedItem("entity.employeeonboarding.employeejoinedid", "en-US", "入职上岗单ID_us", "入职上岗单（关联 TaktEmployeeJoined.Id；待办完成后回填，可空）"),
            // entity.employeeonboarding.employeejoinedid
            new CultureLineSeedItem("entity.employeeonboarding.employeejoinedid", "ja-JP", "入职上岗单ID_jp", "入职上岗单（关联 TaktEmployeeJoined.Id；待办完成后回填，可空）"),
            // entity.employeeonboarding.employeejoinedid
            new CultureLineSeedItem("entity.employeeonboarding.employeejoinedid", "zh-CN", "入职上岗单ID", "入职上岗单（关联 TaktEmployeeJoined.Id；待办完成后回填，可空）"),
            // entity.employeeonboarding.employeejoinedid
            new CultureLineSeedItem("entity.employeeonboarding.employeejoinedid", "zh-HK", "入职上岗单ID_hk", "入职上岗单（关联 TaktEmployeeJoined.Id；待办完成后回填，可空）"),

            // entity.employeeonboarding.reason
            new CultureLineSeedItem("entity.employeeonboarding.reason", "en-US", "待办说明_us", "待办说明"),
            // entity.employeeonboarding.reason
            new CultureLineSeedItem("entity.employeeonboarding.reason", "ja-JP", "待办说明_jp", "待办说明"),
            // entity.employeeonboarding.reason
            new CultureLineSeedItem("entity.employeeonboarding.reason", "zh-CN", "待办说明", "待办说明"),
            // entity.employeeonboarding.reason
            new CultureLineSeedItem("entity.employeeonboarding.reason", "zh-HK", "待办说明_hk", "待办说明"),

            // entity.employeeonboarding.todostatus
            new CultureLineSeedItem("entity.employeeonboarding.todostatus", "en-US", "待办状态_us", "待办状态（字典 humanresource_personnel_onboarding_status；0=待办理 1=办理中 2=已完成 3=已取消）"),
            // entity.employeeonboarding.todostatus
            new CultureLineSeedItem("entity.employeeonboarding.todostatus", "ja-JP", "待办状态_jp", "待办状态（字典 humanresource_personnel_onboarding_status；0=待办理 1=办理中 2=已完成 3=已取消）"),
            // entity.employeeonboarding.todostatus
            new CultureLineSeedItem("entity.employeeonboarding.todostatus", "zh-CN", "待办状态", "待办状态（字典 humanresource_personnel_onboarding_status；0=待办理 1=办理中 2=已完成 3=已取消）"),
            // entity.employeeonboarding.todostatus
            new CultureLineSeedItem("entity.employeeonboarding.todostatus", "zh-HK", "待办状态_hk", "待办状态（字典 humanresource_personnel_onboarding_status；0=待办理 1=办理中 2=已完成 3=已取消）"),

            // entity.employeeonboarding.employeeheader
            new CultureLineSeedItem("entity.employeeonboarding.employeeheader", "en-US", "员工主档_us", "员工主档（多对一；建档回填后可有值）"),
            // entity.employeeonboarding.employeeheader
            new CultureLineSeedItem("entity.employeeonboarding.employeeheader", "ja-JP", "员工主档_jp", "员工主档（多对一；建档回填后可有值）"),
            // entity.employeeonboarding.employeeheader
            new CultureLineSeedItem("entity.employeeonboarding.employeeheader", "zh-CN", "员工主档", "员工主档（多对一；建档回填后可有值）"),
            // entity.employeeonboarding.employeeheader
            new CultureLineSeedItem("entity.employeeonboarding.employeeheader", "zh-HK", "员工主档_hk", "员工主档（多对一；建档回填后可有值）"),

            // entity.employeeonboarding.hiring
            new CultureLineSeedItem("entity.employeeonboarding.hiring", "en-US", "正式录用_us", "正式录用"),
            // entity.employeeonboarding.hiring
            new CultureLineSeedItem("entity.employeeonboarding.hiring", "ja-JP", "正式录用_jp", "正式录用"),
            // entity.employeeonboarding.hiring
            new CultureLineSeedItem("entity.employeeonboarding.hiring", "zh-CN", "正式录用", "正式录用"),
            // entity.employeeonboarding.hiring
            new CultureLineSeedItem("entity.employeeonboarding.hiring", "zh-HK", "正式录用_hk", "正式录用"),

            // entity.employeeonboarding.employeejoined
            new CultureLineSeedItem("entity.employeeonboarding.employeejoined", "en-US", "入职上岗单_us", "入职上岗单"),
            // entity.employeeonboarding.employeejoined
            new CultureLineSeedItem("entity.employeeonboarding.employeejoined", "ja-JP", "入职上岗单_jp", "入职上岗单"),
            // entity.employeeonboarding.employeejoined
            new CultureLineSeedItem("entity.employeeonboarding.employeejoined", "zh-CN", "入职上岗单", "入职上岗单"),
            // entity.employeeonboarding.employeejoined
            new CultureLineSeedItem("entity.employeeonboarding.employeejoined", "zh-HK", "入职上岗单_hk", "入职上岗单"),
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
