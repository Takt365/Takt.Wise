// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcExecI18nSeedData.cs
// 创建时间：2026-06-29
// 创建人：Takt365(Auto Generated)
// 功能描述：EcExec 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// TaktEcExec 实体国际化翻译种子（键前缀 entity.ecexec.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcExecI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEcExec 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ecexec 实体翻译...", tenantCode);

        foreach (var item in GetEcExecTranslations())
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

        TaktLogger.Information("TaktEcExec 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEcExec 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ecexec._self / entity.ecexec.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEcExecTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ecexec._self
            new CultureLineSeedItem("entity.ecexec._self", "en-US", "Ec Exec Information_us", "实体名称"),
            // entity.ecexec._self
            new CultureLineSeedItem("entity.ecexec._self", "ja-JP", "设变部门执行公共字段信息_jp", "实体名称"),
            // entity.ecexec._self
            new CultureLineSeedItem("entity.ecexec._self", "zh-CN", "设变部门执行公共字段信息", "实体名称"),
            // entity.ecexec._self
            new CultureLineSeedItem("entity.ecexec._self", "zh-HK", "设变部门执行公共字段信息_hk", "实体名称"),

            // entity.ecexec.ecdetailid
            new CultureLineSeedItem("entity.ecexec.ecdetailid", "en-US", "设变明细ID_us", "设变明细 ID（TaktEcDetail 主键）"),
            // entity.ecexec.ecdetailid
            new CultureLineSeedItem("entity.ecexec.ecdetailid", "ja-JP", "设变明细ID_jp", "设变明细 ID（TaktEcDetail 主键）"),
            // entity.ecexec.ecdetailid
            new CultureLineSeedItem("entity.ecexec.ecdetailid", "zh-CN", "设变明细ID", "设变明细 ID（TaktEcDetail 主键）"),
            // entity.ecexec.ecdetailid
            new CultureLineSeedItem("entity.ecexec.ecdetailid", "zh-HK", "设变明细ID_hk", "设变明细 ID（TaktEcDetail 主键）"),

            // entity.ecexec.eccode
            new CultureLineSeedItem("entity.ecexec.eccode", "en-US", "设变单号_us", "设变单号（冗余，便于查询）"),
            // entity.ecexec.eccode
            new CultureLineSeedItem("entity.ecexec.eccode", "ja-JP", "设变单号_jp", "设变单号（冗余，便于查询）"),
            // entity.ecexec.eccode
            new CultureLineSeedItem("entity.ecexec.eccode", "zh-CN", "设变单号", "设变单号（冗余，便于查询）"),
            // entity.ecexec.eccode
            new CultureLineSeedItem("entity.ecexec.eccode", "zh-HK", "设变单号_hk", "设变单号（冗余，便于查询）"),

            // entity.ecexec.linenumber
            new CultureLineSeedItem("entity.ecexec.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.ecexec.linenumber
            new CultureLineSeedItem("entity.ecexec.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.ecexec.linenumber
            new CultureLineSeedItem("entity.ecexec.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.ecexec.linenumber
            new CultureLineSeedItem("entity.ecexec.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.ecexec.deptcode
            new CultureLineSeedItem("entity.ecexec.deptcode", "en-US", "部门编码_us", "部门编码（TaktDept.DeptCode，5 位，如 D0710、D0810）"),
            // entity.ecexec.deptcode
            new CultureLineSeedItem("entity.ecexec.deptcode", "ja-JP", "部门编码_jp", "部门编码（TaktDept.DeptCode，5 位，如 D0710、D0810）"),
            // entity.ecexec.deptcode
            new CultureLineSeedItem("entity.ecexec.deptcode", "zh-CN", "部门编码", "部门编码（TaktDept.DeptCode，5 位，如 D0710、D0810）"),
            // entity.ecexec.deptcode
            new CultureLineSeedItem("entity.ecexec.deptcode", "zh-HK", "部门编码_hk", "部门编码（TaktDept.DeptCode，5 位，如 D0710、D0810）"),

            // entity.ecexec.deptname
            new CultureLineSeedItem("entity.ecexec.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecexec.deptname
            new CultureLineSeedItem("entity.ecexec.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecexec.deptname
            new CultureLineSeedItem("entity.ecexec.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecexec.deptname
            new CultureLineSeedItem("entity.ecexec.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),

            // entity.ecexec.isimplemented
            new CultureLineSeedItem("entity.ecexec.isimplemented", "en-US", "实施_us", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecexec.isimplemented
            new CultureLineSeedItem("entity.ecexec.isimplemented", "ja-JP", "实施_jp", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecexec.isimplemented
            new CultureLineSeedItem("entity.ecexec.isimplemented", "zh-CN", "实施", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecexec.isimplemented
            new CultureLineSeedItem("entity.ecexec.isimplemented", "zh-HK", "实施_hk", "是否实施（0=否 1=是，字典 sys_yes_no）"),

            // entity.ecexec.execcontent
            new CultureLineSeedItem("entity.ecexec.execcontent", "en-US", "执行内容_us", "执行内容（各部门通用）"),
            // entity.ecexec.execcontent
            new CultureLineSeedItem("entity.ecexec.execcontent", "ja-JP", "执行内容_jp", "执行内容（各部门通用）"),
            // entity.ecexec.execcontent
            new CultureLineSeedItem("entity.ecexec.execcontent", "zh-CN", "执行内容", "执行内容（各部门通用）"),
            // entity.ecexec.execcontent
            new CultureLineSeedItem("entity.ecexec.execcontent", "zh-HK", "执行内容_hk", "执行内容（各部门通用）"),

            // entity.ecexec.ecdetail
            new CultureLineSeedItem("entity.ecexec.ecdetail", "en-US", "设变明细_us", "设变明细（多对一）"),
            // entity.ecexec.ecdetail
            new CultureLineSeedItem("entity.ecexec.ecdetail", "ja-JP", "设变明细_jp", "设变明细（多对一）"),
            // entity.ecexec.ecdetail
            new CultureLineSeedItem("entity.ecexec.ecdetail", "zh-CN", "设变明细", "设变明细（多对一）"),
            // entity.ecexec.ecdetail
            new CultureLineSeedItem("entity.ecexec.ecdetail", "zh-HK", "设变明细_hk", "设变明细（多对一）"),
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
        cultureLine.ResourceGroup = "EngineeringChange";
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
