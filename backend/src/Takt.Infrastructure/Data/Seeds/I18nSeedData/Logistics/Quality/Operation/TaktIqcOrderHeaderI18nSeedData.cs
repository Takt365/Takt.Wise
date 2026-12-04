// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktIqcOrderHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktIqcOrderHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktIqcOrderHeader 实体国际化翻译种子（键前缀 entity.iqcorderheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktIqcOrderHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktIqcOrderHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 iqcorderheader 实体翻译...", tenantCode);

        foreach (var item in GetIqcOrderHeaderTranslations())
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

        TaktLogger.Information("TaktIqcOrderHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktIqcOrderHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.iqcorderheader._self / entity.iqcorderheader.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetIqcOrderHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.iqcorderheader._self
            new CultureLineSeedItem("entity.iqcorderheader._self", "en-US", "Iqc Order Header Information_us", "实体名称"),
            // entity.iqcorderheader._self
            new CultureLineSeedItem("entity.iqcorderheader._self", "ja-JP", "IQC进货检验单信息_jp", "实体名称"),
            // entity.iqcorderheader._self
            new CultureLineSeedItem("entity.iqcorderheader._self", "zh-CN", "IQC进货检验单信息", "实体名称"),
            // entity.iqcorderheader._self
            new CultureLineSeedItem("entity.iqcorderheader._self", "zh-HK", "IQC进货检验单信息_hk", "实体名称"),

            // entity.iqcorderheader.sourcecode
            new CultureLineSeedItem("entity.iqcorderheader.sourcecode", "en-US", "来源单号_us", "来源单号（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.iqcorderheader.sourcecode
            new CultureLineSeedItem("entity.iqcorderheader.sourcecode", "ja-JP", "来源单号_jp", "来源单号（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.iqcorderheader.sourcecode
            new CultureLineSeedItem("entity.iqcorderheader.sourcecode", "zh-CN", "来源单号", "来源单号（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),
            // entity.iqcorderheader.sourcecode
            new CultureLineSeedItem("entity.iqcorderheader.sourcecode", "zh-HK", "来源单号_hk", "来源单号（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）"),

            // entity.iqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.iqcorderheader.inspectiondate", "en-US", "检验日期_us", "检验日期"),
            // entity.iqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.iqcorderheader.inspectiondate", "ja-JP", "检验日期_jp", "检验日期"),
            // entity.iqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.iqcorderheader.inspectiondate", "zh-CN", "检验日期", "检验日期"),
            // entity.iqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.iqcorderheader.inspectiondate", "zh-HK", "检验日期_hk", "检验日期"),

            // entity.iqcorderheader.iqcordercode
            new CultureLineSeedItem("entity.iqcorderheader.iqcordercode", "en-US", "IQC检验单编码_us", "IQC检验单编码（租户+公司+工厂内唯一；前缀 24 + 8 位序号；创建时由规则 LG-QLT-IQC-ORD 生成，非手输）"),
            // entity.iqcorderheader.iqcordercode
            new CultureLineSeedItem("entity.iqcorderheader.iqcordercode", "ja-JP", "IQC检验单编码_jp", "IQC检验单编码（租户+公司+工厂内唯一；前缀 24 + 8 位序号；创建时由规则 LG-QLT-IQC-ORD 生成，非手输）"),
            // entity.iqcorderheader.iqcordercode
            new CultureLineSeedItem("entity.iqcorderheader.iqcordercode", "zh-CN", "IQC检验单编码", "IQC检验单编码（租户+公司+工厂内唯一；前缀 24 + 8 位序号；创建时由规则 LG-QLT-IQC-ORD 生成，非手输）"),
            // entity.iqcorderheader.iqcordercode
            new CultureLineSeedItem("entity.iqcorderheader.iqcordercode", "zh-HK", "IQC检验单编码_hk", "IQC检验单编码（租户+公司+工厂内唯一；前缀 24 + 8 位序号；创建时由规则 LG-QLT-IQC-ORD 生成，非手输）"),

            // entity.iqcorderheader.suppliercode
            new CultureLineSeedItem("entity.iqcorderheader.suppliercode", "en-US", "供应商编码_us", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.iqcorderheader.suppliercode
            new CultureLineSeedItem("entity.iqcorderheader.suppliercode", "ja-JP", "供应商编码_jp", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.iqcorderheader.suppliercode
            new CultureLineSeedItem("entity.iqcorderheader.suppliercode", "zh-CN", "供应商编码", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.iqcorderheader.suppliercode
            new CultureLineSeedItem("entity.iqcorderheader.suppliercode", "zh-HK", "供应商编码_hk", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.iqcorderheader.totalpurchasequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalpurchasequantity", "en-US", "进货总数_us", "进货总数"),
            // entity.iqcorderheader.totalpurchasequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalpurchasequantity", "ja-JP", "进货总数_jp", "进货总数"),
            // entity.iqcorderheader.totalpurchasequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalpurchasequantity", "zh-CN", "进货总数", "进货总数"),
            // entity.iqcorderheader.totalpurchasequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalpurchasequantity", "zh-HK", "进货总数_hk", "进货总数"),

            // entity.iqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalsamplequantity", "en-US", "总抽样数量_us", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.iqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalsamplequantity", "ja-JP", "总抽样数量_jp", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.iqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalsamplequantity", "zh-CN", "总抽样数量", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.iqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.iqcorderheader.totalsamplequantity", "zh-HK", "总抽样数量_hk", "总抽样数量（自动计算 = 各明细抽样数量合计）"),

            // entity.iqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalqualifiedquantity", "en-US", "总合格数量_us", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.iqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalqualifiedquantity", "ja-JP", "总合格数量_jp", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.iqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalqualifiedquantity", "zh-CN", "总合格数量", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.iqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalqualifiedquantity", "zh-HK", "总合格数量_hk", "总合格数量（自动计算 = 各明细合格数量合计）"),

            // entity.iqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalunqualifiedquantity", "en-US", "总不合格数量_us", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.iqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalunqualifiedquantity", "ja-JP", "总不合格数量_jp", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.iqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalunqualifiedquantity", "zh-CN", "总不合格数量", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.iqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalunqualifiedquantity", "zh-HK", "总不合格数量_hk", "总不合格数量（自动计算 = 各明细不合格数量合计）"),

            // entity.iqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalinspectionreturnquantity", "en-US", "总验退数量_us", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.iqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalinspectionreturnquantity", "ja-JP", "总验退数量_jp", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.iqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalinspectionreturnquantity", "zh-CN", "总验退数量", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.iqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderheader.totalinspectionreturnquantity", "zh-HK", "总验退数量_hk", "总验退数量（自动计算 = 各明细验退数量合计）"),

            // entity.iqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeeid", "en-US", "判定人ID_us", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.iqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeeid", "ja-JP", "判定人ID_jp", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.iqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeeid", "zh-CN", "判定人ID", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.iqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeeid", "zh-HK", "判定人ID_hk", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.iqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeename", "en-US", "判定人名称_us", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.iqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeename", "ja-JP", "判定人名称_jp", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.iqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeename", "zh-CN", "判定人名称", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.iqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.iqcorderheader.judgebyemployeename", "zh-HK", "判定人名称_hk", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.iqcorderheader.judgedate
            new CultureLineSeedItem("entity.iqcorderheader.judgedate", "en-US", "判定日期_us", "判定日期"),
            // entity.iqcorderheader.judgedate
            new CultureLineSeedItem("entity.iqcorderheader.judgedate", "ja-JP", "判定日期_jp", "判定日期"),
            // entity.iqcorderheader.judgedate
            new CultureLineSeedItem("entity.iqcorderheader.judgedate", "zh-CN", "判定日期", "判定日期"),
            // entity.iqcorderheader.judgedate
            new CultureLineSeedItem("entity.iqcorderheader.judgedate", "zh-HK", "判定日期_hk", "判定日期"),

            // entity.iqcorderheader.judgedescription
            new CultureLineSeedItem("entity.iqcorderheader.judgedescription", "en-US", "判定说明_us", "判定说明"),
            // entity.iqcorderheader.judgedescription
            new CultureLineSeedItem("entity.iqcorderheader.judgedescription", "ja-JP", "判定说明_jp", "判定说明"),
            // entity.iqcorderheader.judgedescription
            new CultureLineSeedItem("entity.iqcorderheader.judgedescription", "zh-CN", "判定说明", "判定说明"),
            // entity.iqcorderheader.judgedescription
            new CultureLineSeedItem("entity.iqcorderheader.judgedescription", "zh-HK", "判定说明_hk", "判定说明"),

            // entity.iqcorderheader.judgestatus
            new CultureLineSeedItem("entity.iqcorderheader.judgestatus", "en-US", "判定状态_us", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),
            // entity.iqcorderheader.judgestatus
            new CultureLineSeedItem("entity.iqcorderheader.judgestatus", "ja-JP", "判定状态_jp", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),
            // entity.iqcorderheader.judgestatus
            new CultureLineSeedItem("entity.iqcorderheader.judgestatus", "zh-CN", "判定状态", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),
            // entity.iqcorderheader.judgestatus
            new CultureLineSeedItem("entity.iqcorderheader.judgestatus", "zh-HK", "判定状态_hk", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),

            // entity.iqcorderheader.lines
            new CultureLineSeedItem("entity.iqcorderheader.lines", "en-US", "IQC检验单明细列表_us", "IQC检验单明细列表（主子表关系）"),
            // entity.iqcorderheader.lines
            new CultureLineSeedItem("entity.iqcorderheader.lines", "ja-JP", "IQC检验单明细列表_jp", "IQC检验单明细列表（主子表关系）"),
            // entity.iqcorderheader.lines
            new CultureLineSeedItem("entity.iqcorderheader.lines", "zh-CN", "IQC检验单明细列表", "IQC检验单明细列表（主子表关系）"),
            // entity.iqcorderheader.lines
            new CultureLineSeedItem("entity.iqcorderheader.lines", "zh-HK", "IQC检验单明细列表_hk", "IQC检验单明细列表（主子表关系）"),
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
