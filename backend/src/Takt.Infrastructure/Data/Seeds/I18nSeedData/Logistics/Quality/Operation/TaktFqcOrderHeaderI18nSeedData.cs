// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktFqcOrderHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktFqcOrderHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation;

/// <summary>
/// TaktFqcOrderHeader 实体国际化翻译种子（键前缀 entity.fqcorderheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktFqcOrderHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktFqcOrderHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 fqcorderheader 实体翻译...", tenantCode);

        foreach (var item in GetFqcOrderHeaderTranslations())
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

        TaktLogger.Information("TaktFqcOrderHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktFqcOrderHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.fqcorderheader._self / entity.fqcorderheader.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetFqcOrderHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.fqcorderheader._self
            new CultureLineSeedItem("entity.fqcorderheader._self", "en-US", "Fqc Order Header Information_us", "实体名称"),
            // entity.fqcorderheader._self
            new CultureLineSeedItem("entity.fqcorderheader._self", "ja-JP", "FQC出货检验单信息_jp", "实体名称"),
            // entity.fqcorderheader._self
            new CultureLineSeedItem("entity.fqcorderheader._self", "zh-CN", "FQC出货检验单信息", "实体名称"),
            // entity.fqcorderheader._self
            new CultureLineSeedItem("entity.fqcorderheader._self", "zh-HK", "FQC出货检验单信息_hk", "实体名称"),

            // entity.fqcorderheader.sourcecode
            new CultureLineSeedItem("entity.fqcorderheader.sourcecode", "en-US", "来源单号_us", "来源单号（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),
            // entity.fqcorderheader.sourcecode
            new CultureLineSeedItem("entity.fqcorderheader.sourcecode", "ja-JP", "来源单号_jp", "来源单号（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),
            // entity.fqcorderheader.sourcecode
            new CultureLineSeedItem("entity.fqcorderheader.sourcecode", "zh-CN", "来源单号", "来源单号（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),
            // entity.fqcorderheader.sourcecode
            new CultureLineSeedItem("entity.fqcorderheader.sourcecode", "zh-HK", "来源单号_hk", "来源单号（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）"),

            // entity.fqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.fqcorderheader.inspectiondate", "en-US", "检验日期_us", "检验日期"),
            // entity.fqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.fqcorderheader.inspectiondate", "ja-JP", "检验日期_jp", "检验日期"),
            // entity.fqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.fqcorderheader.inspectiondate", "zh-CN", "检验日期", "检验日期"),
            // entity.fqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.fqcorderheader.inspectiondate", "zh-HK", "检验日期_hk", "检验日期"),

            // entity.fqcorderheader.fqcordercode
            new CultureLineSeedItem("entity.fqcorderheader.fqcordercode", "en-US", "FQC检验单编码_us", "FQC检验单编码（租户+公司+工厂内唯一；前缀 26 + 8 位序号；创建时由规则 LG-QLT-FQC-ORD 生成，非手输）"),
            // entity.fqcorderheader.fqcordercode
            new CultureLineSeedItem("entity.fqcorderheader.fqcordercode", "ja-JP", "FQC检验单编码_jp", "FQC检验单编码（租户+公司+工厂内唯一；前缀 26 + 8 位序号；创建时由规则 LG-QLT-FQC-ORD 生成，非手输）"),
            // entity.fqcorderheader.fqcordercode
            new CultureLineSeedItem("entity.fqcorderheader.fqcordercode", "zh-CN", "FQC检验单编码", "FQC检验单编码（租户+公司+工厂内唯一；前缀 26 + 8 位序号；创建时由规则 LG-QLT-FQC-ORD 生成，非手输）"),
            // entity.fqcorderheader.fqcordercode
            new CultureLineSeedItem("entity.fqcorderheader.fqcordercode", "zh-HK", "FQC检验单编码_hk", "FQC检验单编码（租户+公司+工厂内唯一；前缀 26 + 8 位序号；创建时由规则 LG-QLT-FQC-ORD 生成，非手输）"),

            // entity.fqcorderheader.customercode
            new CultureLineSeedItem("entity.fqcorderheader.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.fqcorderheader.customercode
            new CultureLineSeedItem("entity.fqcorderheader.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.fqcorderheader.customercode
            new CultureLineSeedItem("entity.fqcorderheader.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.fqcorderheader.customercode
            new CultureLineSeedItem("entity.fqcorderheader.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.fqcorderheader.totalwarehousequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalwarehousequantity", "en-US", "总入库数_us", "总入库数"),
            // entity.fqcorderheader.totalwarehousequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalwarehousequantity", "ja-JP", "总入库数_jp", "总入库数"),
            // entity.fqcorderheader.totalwarehousequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalwarehousequantity", "zh-CN", "总入库数", "总入库数"),
            // entity.fqcorderheader.totalwarehousequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalwarehousequantity", "zh-HK", "总入库数_hk", "总入库数"),

            // entity.fqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalsamplequantity", "en-US", "总抽样数量_us", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.fqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalsamplequantity", "ja-JP", "总抽样数量_jp", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.fqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalsamplequantity", "zh-CN", "总抽样数量", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.fqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.fqcorderheader.totalsamplequantity", "zh-HK", "总抽样数量_hk", "总抽样数量（自动计算 = 各明细抽样数量合计）"),

            // entity.fqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalqualifiedquantity", "en-US", "总合格数量_us", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.fqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalqualifiedquantity", "ja-JP", "总合格数量_jp", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.fqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalqualifiedquantity", "zh-CN", "总合格数量", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.fqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalqualifiedquantity", "zh-HK", "总合格数量_hk", "总合格数量（自动计算 = 各明细合格数量合计）"),

            // entity.fqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalunqualifiedquantity", "en-US", "总不合格数量_us", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.fqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalunqualifiedquantity", "ja-JP", "总不合格数量_jp", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.fqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalunqualifiedquantity", "zh-CN", "总不合格数量", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.fqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalunqualifiedquantity", "zh-HK", "总不合格数量_hk", "总不合格数量（自动计算 = 各明细不合格数量合计）"),

            // entity.fqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalinspectionreturnquantity", "en-US", "总验退数量_us", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.fqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalinspectionreturnquantity", "ja-JP", "总验退数量_jp", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.fqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalinspectionreturnquantity", "zh-CN", "总验退数量", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.fqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderheader.totalinspectionreturnquantity", "zh-HK", "总验退数量_hk", "总验退数量（自动计算 = 各明细验退数量合计）"),

            // entity.fqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeeid", "en-US", "判定人ID_us", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.fqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeeid", "ja-JP", "判定人ID_jp", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.fqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeeid", "zh-CN", "判定人ID", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.fqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeeid", "zh-HK", "判定人ID_hk", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.fqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeename", "en-US", "判定人名称_us", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.fqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeename", "ja-JP", "判定人名称_jp", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.fqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeename", "zh-CN", "判定人名称", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.fqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.fqcorderheader.judgebyemployeename", "zh-HK", "判定人名称_hk", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.fqcorderheader.judgedate
            new CultureLineSeedItem("entity.fqcorderheader.judgedate", "en-US", "判定日期_us", "判定日期"),
            // entity.fqcorderheader.judgedate
            new CultureLineSeedItem("entity.fqcorderheader.judgedate", "ja-JP", "判定日期_jp", "判定日期"),
            // entity.fqcorderheader.judgedate
            new CultureLineSeedItem("entity.fqcorderheader.judgedate", "zh-CN", "判定日期", "判定日期"),
            // entity.fqcorderheader.judgedate
            new CultureLineSeedItem("entity.fqcorderheader.judgedate", "zh-HK", "判定日期_hk", "判定日期"),

            // entity.fqcorderheader.judgedescription
            new CultureLineSeedItem("entity.fqcorderheader.judgedescription", "en-US", "判定说明_us", "判定说明"),
            // entity.fqcorderheader.judgedescription
            new CultureLineSeedItem("entity.fqcorderheader.judgedescription", "ja-JP", "判定说明_jp", "判定说明"),
            // entity.fqcorderheader.judgedescription
            new CultureLineSeedItem("entity.fqcorderheader.judgedescription", "zh-CN", "判定说明", "判定说明"),
            // entity.fqcorderheader.judgedescription
            new CultureLineSeedItem("entity.fqcorderheader.judgedescription", "zh-HK", "判定说明_hk", "判定说明"),

            // entity.fqcorderheader.judgestatus
            new CultureLineSeedItem("entity.fqcorderheader.judgestatus", "en-US", "判定状态_us", "判定状态（字典 logistics_quality_judge_status）"),
            // entity.fqcorderheader.judgestatus
            new CultureLineSeedItem("entity.fqcorderheader.judgestatus", "ja-JP", "判定状态_jp", "判定状态（字典 logistics_quality_judge_status）"),
            // entity.fqcorderheader.judgestatus
            new CultureLineSeedItem("entity.fqcorderheader.judgestatus", "zh-CN", "判定状态", "判定状态（字典 logistics_quality_judge_status）"),
            // entity.fqcorderheader.judgestatus
            new CultureLineSeedItem("entity.fqcorderheader.judgestatus", "zh-HK", "判定状态_hk", "判定状态（字典 logistics_quality_judge_status）"),

            // entity.fqcorderheader.lines
            new CultureLineSeedItem("entity.fqcorderheader.lines", "en-US", "FQC检验单明细列表_us", "FQC检验单明细列表（主子表关系）"),
            // entity.fqcorderheader.lines
            new CultureLineSeedItem("entity.fqcorderheader.lines", "ja-JP", "FQC检验单明细列表_jp", "FQC检验单明细列表（主子表关系）"),
            // entity.fqcorderheader.lines
            new CultureLineSeedItem("entity.fqcorderheader.lines", "zh-CN", "FQC检验单明细列表", "FQC检验单明细列表（主子表关系）"),
            // entity.fqcorderheader.lines
            new CultureLineSeedItem("entity.fqcorderheader.lines", "zh-HK", "FQC检验单明细列表_hk", "FQC检验单明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Operation";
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
