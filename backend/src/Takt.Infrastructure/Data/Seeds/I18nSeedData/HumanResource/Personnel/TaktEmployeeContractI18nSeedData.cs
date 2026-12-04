// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.HumanResource.Personnel
// 文件名称：TaktEmployeeContractI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEmployeeContract 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktEmployeeContract 实体国际化翻译种子（键前缀 entity.employeecontract.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEmployeeContractI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEmployeeContract 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 employeecontract 实体翻译...", tenantCode);

        foreach (var item in GetEmployeeContractTranslations())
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

        TaktLogger.Information("TaktEmployeeContract 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEmployeeContract 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.employeecontract._self / entity.employeecontract.{{field}}；ResourceGroup=Personnel；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEmployeeContractTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.employeecontract._self
            new CultureLineSeedItem("entity.employeecontract._self", "en-US", "Employee Contract Information_us", "实体名称"),
            // entity.employeecontract._self
            new CultureLineSeedItem("entity.employeecontract._self", "ja-JP", "员工劳动合同信息_jp", "实体名称"),
            // entity.employeecontract._self
            new CultureLineSeedItem("entity.employeecontract._self", "zh-CN", "员工劳动合同信息", "实体名称"),
            // entity.employeecontract._self
            new CultureLineSeedItem("entity.employeecontract._self", "zh-HK", "员工劳动合同信息_hk", "实体名称"),

            // entity.employeecontract.employeeid
            new CultureLineSeedItem("entity.employeecontract.employeeid", "en-US", "员工ID_us", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeecontract.employeeid
            new CultureLineSeedItem("entity.employeecontract.employeeid", "ja-JP", "员工ID_jp", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeecontract.employeeid
            new CultureLineSeedItem("entity.employeecontract.employeeid", "zh-CN", "员工ID", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.employeecontract.employeeid
            new CultureLineSeedItem("entity.employeecontract.employeeid", "zh-HK", "员工ID_hk", "员工（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.employeecontract.employeecode
            new CultureLineSeedItem("entity.employeecontract.employeecode", "en-US", "员工编码_us", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeecontract.employeecode
            new CultureLineSeedItem("entity.employeecontract.employeecode", "ja-JP", "员工编码_jp", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeecontract.employeecode
            new CultureLineSeedItem("entity.employeecontract.employeecode", "zh-CN", "员工编码", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),
            // entity.employeecontract.employeecode
            new CultureLineSeedItem("entity.employeecontract.employeecode", "zh-HK", "员工编码_hk", "员工编码（冗余，与 TaktEmployeeHeader.EmployeeCode 对齐）"),

            // entity.employeecontract.employeename
            new CultureLineSeedItem("entity.employeecontract.employeename", "en-US", "员工姓名_us", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeecontract.employeename
            new CultureLineSeedItem("entity.employeecontract.employeename", "ja-JP", "员工姓名_jp", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeecontract.employeename
            new CultureLineSeedItem("entity.employeecontract.employeename", "zh-CN", "员工姓名", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),
            // entity.employeecontract.employeename
            new CultureLineSeedItem("entity.employeecontract.employeename", "zh-HK", "员工姓名_hk", "员工姓名（冗余，与 TaktEmployeeHeader.EmployeeName 对齐）"),

            // entity.employeecontract.contractcode
            new CultureLineSeedItem("entity.employeecontract.contractcode", "en-US", "合同编码_us", "合同编码（前端表单选择编码规则后自动通过 TaktNumbering 合同编码规则生成并展示，非手输；单据类型菜单：员工合同）"),
            // entity.employeecontract.contractcode
            new CultureLineSeedItem("entity.employeecontract.contractcode", "ja-JP", "合同编码_jp", "合同编码（前端表单选择编码规则后自动通过 TaktNumbering 合同编码规则生成并展示，非手输；单据类型菜单：员工合同）"),
            // entity.employeecontract.contractcode
            new CultureLineSeedItem("entity.employeecontract.contractcode", "zh-CN", "合同编码", "合同编码（前端表单选择编码规则后自动通过 TaktNumbering 合同编码规则生成并展示，非手输；单据类型菜单：员工合同）"),
            // entity.employeecontract.contractcode
            new CultureLineSeedItem("entity.employeecontract.contractcode", "zh-HK", "合同编码_hk", "合同编码（前端表单选择编码规则后自动通过 TaktNumbering 合同编码规则生成并展示，非手输；单据类型菜单：员工合同）"),

            // entity.employeecontract.contracttype
            new CultureLineSeedItem("entity.employeecontract.contracttype", "en-US", "合同类型_us", "合同类型（字典 humanresource_personnel_employee_contract_type；0=固定期限 1=无固定期限 2=以完成一定工作任务为期限 3=实习）"),
            // entity.employeecontract.contracttype
            new CultureLineSeedItem("entity.employeecontract.contracttype", "ja-JP", "合同类型_jp", "合同类型（字典 humanresource_personnel_employee_contract_type；0=固定期限 1=无固定期限 2=以完成一定工作任务为期限 3=实习）"),
            // entity.employeecontract.contracttype
            new CultureLineSeedItem("entity.employeecontract.contracttype", "zh-CN", "合同类型", "合同类型（字典 humanresource_personnel_employee_contract_type；0=固定期限 1=无固定期限 2=以完成一定工作任务为期限 3=实习）"),
            // entity.employeecontract.contracttype
            new CultureLineSeedItem("entity.employeecontract.contracttype", "zh-HK", "合同类型_hk", "合同类型（字典 humanresource_personnel_employee_contract_type；0=固定期限 1=无固定期限 2=以完成一定工作任务为期限 3=实习）"),

            // entity.employeecontract.startdate
            new CultureLineSeedItem("entity.employeecontract.startdate", "en-US", "合同开始日期_us", "合同开始日期"),
            // entity.employeecontract.startdate
            new CultureLineSeedItem("entity.employeecontract.startdate", "ja-JP", "合同开始日期_jp", "合同开始日期"),
            // entity.employeecontract.startdate
            new CultureLineSeedItem("entity.employeecontract.startdate", "zh-CN", "合同开始日期", "合同开始日期"),
            // entity.employeecontract.startdate
            new CultureLineSeedItem("entity.employeecontract.startdate", "zh-HK", "合同开始日期_hk", "合同开始日期"),

            // entity.employeecontract.enddate
            new CultureLineSeedItem("entity.employeecontract.enddate", "en-US", "合同结束日期_us", "合同结束日期"),
            // entity.employeecontract.enddate
            new CultureLineSeedItem("entity.employeecontract.enddate", "ja-JP", "合同结束日期_jp", "合同结束日期"),
            // entity.employeecontract.enddate
            new CultureLineSeedItem("entity.employeecontract.enddate", "zh-CN", "合同结束日期", "合同结束日期"),
            // entity.employeecontract.enddate
            new CultureLineSeedItem("entity.employeecontract.enddate", "zh-HK", "合同结束日期_hk", "合同结束日期"),

            // entity.employeecontract.probationenddate
            new CultureLineSeedItem("entity.employeecontract.probationenddate", "en-US", "试用期结束日期_us", "试用期结束日期"),
            // entity.employeecontract.probationenddate
            new CultureLineSeedItem("entity.employeecontract.probationenddate", "ja-JP", "试用期结束日期_jp", "试用期结束日期"),
            // entity.employeecontract.probationenddate
            new CultureLineSeedItem("entity.employeecontract.probationenddate", "zh-CN", "试用期结束日期", "试用期结束日期"),
            // entity.employeecontract.probationenddate
            new CultureLineSeedItem("entity.employeecontract.probationenddate", "zh-HK", "试用期结束日期_hk", "试用期结束日期"),

            // entity.employeecontract.signdate
            new CultureLineSeedItem("entity.employeecontract.signdate", "en-US", "签订日期_us", "签订日期"),
            // entity.employeecontract.signdate
            new CultureLineSeedItem("entity.employeecontract.signdate", "ja-JP", "签订日期_jp", "签订日期"),
            // entity.employeecontract.signdate
            new CultureLineSeedItem("entity.employeecontract.signdate", "zh-CN", "签订日期", "签订日期"),
            // entity.employeecontract.signdate
            new CultureLineSeedItem("entity.employeecontract.signdate", "zh-HK", "签订日期_hk", "签订日期"),

            // entity.employeecontract.signcompany
            new CultureLineSeedItem("entity.employeecontract.signcompany", "en-US", "签约单位_us", "签约单位"),
            // entity.employeecontract.signcompany
            new CultureLineSeedItem("entity.employeecontract.signcompany", "ja-JP", "签约单位_jp", "签约单位"),
            // entity.employeecontract.signcompany
            new CultureLineSeedItem("entity.employeecontract.signcompany", "zh-CN", "签约单位", "签约单位"),
            // entity.employeecontract.signcompany
            new CultureLineSeedItem("entity.employeecontract.signcompany", "zh-HK", "签约单位_hk", "签约单位"),

            // entity.employeecontract.contractstatus
            new CultureLineSeedItem("entity.employeecontract.contractstatus", "en-US", "合同状态_us", "合同状态（字典 humanresource_personnel_employee_contract_status；0=草稿 1=生效 2=到期 3=终止）"),
            // entity.employeecontract.contractstatus
            new CultureLineSeedItem("entity.employeecontract.contractstatus", "ja-JP", "合同状态_jp", "合同状态（字典 humanresource_personnel_employee_contract_status；0=草稿 1=生效 2=到期 3=终止）"),
            // entity.employeecontract.contractstatus
            new CultureLineSeedItem("entity.employeecontract.contractstatus", "zh-CN", "合同状态", "合同状态（字典 humanresource_personnel_employee_contract_status；0=草稿 1=生效 2=到期 3=终止）"),
            // entity.employeecontract.contractstatus
            new CultureLineSeedItem("entity.employeecontract.contractstatus", "zh-HK", "合同状态_hk", "合同状态（字典 humanresource_personnel_employee_contract_status；0=草稿 1=生效 2=到期 3=终止）"),

            // entity.employeecontract.employeeheader
            new CultureLineSeedItem("entity.employeecontract.employeeheader", "en-US", "员工主档_us", "员工主档（多对一）"),
            // entity.employeecontract.employeeheader
            new CultureLineSeedItem("entity.employeecontract.employeeheader", "ja-JP", "员工主档_jp", "员工主档（多对一）"),
            // entity.employeecontract.employeeheader
            new CultureLineSeedItem("entity.employeecontract.employeeheader", "zh-CN", "员工主档", "员工主档（多对一）"),
            // entity.employeecontract.employeeheader
            new CultureLineSeedItem("entity.employeecontract.employeeheader", "zh-HK", "员工主档_hk", "员工主档（多对一）"),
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
