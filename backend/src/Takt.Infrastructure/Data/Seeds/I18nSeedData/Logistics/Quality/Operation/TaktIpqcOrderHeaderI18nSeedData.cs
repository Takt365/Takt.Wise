// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktIpqcOrderHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktIpqcOrderHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktIpqcOrderHeader 实体国际化翻译种子（键前缀 entity.ipqcorderheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktIpqcOrderHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktIpqcOrderHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ipqcorderheader 实体翻译...", tenantCode);

        foreach (var item in GetIpqcOrderHeaderTranslations())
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

        TaktLogger.Information("TaktIpqcOrderHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktIpqcOrderHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ipqcorderheader._self / entity.ipqcorderheader.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetIpqcOrderHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ipqcorderheader._self
            new CultureLineSeedItem("entity.ipqcorderheader._self", "en-US", "Ipqc Order Header Information_us", "实体名称"),
            // entity.ipqcorderheader._self
            new CultureLineSeedItem("entity.ipqcorderheader._self", "ja-JP", "IPQC制程检验单信息_jp", "实体名称"),
            // entity.ipqcorderheader._self
            new CultureLineSeedItem("entity.ipqcorderheader._self", "zh-CN", "IPQC制程检验单信息", "实体名称"),
            // entity.ipqcorderheader._self
            new CultureLineSeedItem("entity.ipqcorderheader._self", "zh-HK", "IPQC制程检验单信息_hk", "实体名称"),

            // entity.ipqcorderheader.sourcecode
            new CultureLineSeedItem("entity.ipqcorderheader.sourcecode", "en-US", "来源单号_us", "来源单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.ipqcorderheader.sourcecode
            new CultureLineSeedItem("entity.ipqcorderheader.sourcecode", "ja-JP", "来源单号_jp", "来源单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.ipqcorderheader.sourcecode
            new CultureLineSeedItem("entity.ipqcorderheader.sourcecode", "zh-CN", "来源单号", "来源单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),
            // entity.ipqcorderheader.sourcecode
            new CultureLineSeedItem("entity.ipqcorderheader.sourcecode", "zh-HK", "来源单号_hk", "来源单号（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）"),

            // entity.ipqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderheader.inspectiondate", "en-US", "检验日期_us", "检验日期"),
            // entity.ipqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderheader.inspectiondate", "ja-JP", "检验日期_jp", "检验日期"),
            // entity.ipqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderheader.inspectiondate", "zh-CN", "检验日期", "检验日期"),
            // entity.ipqcorderheader.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderheader.inspectiondate", "zh-HK", "检验日期_hk", "检验日期"),

            // entity.ipqcorderheader.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderheader.ipqcordercode", "en-US", "IPQC检验单编码_us", "IPQC检验单编码（租户+公司+工厂内唯一；前缀 25 + 8 位序号；创建时由规则 LG-QLT-IPQC-ORD 生成，非手输）"),
            // entity.ipqcorderheader.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderheader.ipqcordercode", "ja-JP", "IPQC检验单编码_jp", "IPQC检验单编码（租户+公司+工厂内唯一；前缀 25 + 8 位序号；创建时由规则 LG-QLT-IPQC-ORD 生成，非手输）"),
            // entity.ipqcorderheader.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderheader.ipqcordercode", "zh-CN", "IPQC检验单编码", "IPQC检验单编码（租户+公司+工厂内唯一；前缀 25 + 8 位序号；创建时由规则 LG-QLT-IPQC-ORD 生成，非手输）"),
            // entity.ipqcorderheader.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderheader.ipqcordercode", "zh-HK", "IPQC检验单编码_hk", "IPQC检验单编码（租户+公司+工厂内唯一；前缀 25 + 8 位序号；创建时由规则 LG-QLT-IPQC-ORD 生成，非手输）"),

            // entity.ipqcorderheader.processcode
            new CultureLineSeedItem("entity.ipqcorderheader.processcode", "en-US", "工序编码_us", "工序编码"),
            // entity.ipqcorderheader.processcode
            new CultureLineSeedItem("entity.ipqcorderheader.processcode", "ja-JP", "工序编码_jp", "工序编码"),
            // entity.ipqcorderheader.processcode
            new CultureLineSeedItem("entity.ipqcorderheader.processcode", "zh-CN", "工序编码", "工序编码"),
            // entity.ipqcorderheader.processcode
            new CultureLineSeedItem("entity.ipqcorderheader.processcode", "zh-HK", "工序编码_hk", "工序编码"),

            // entity.ipqcorderheader.processname
            new CultureLineSeedItem("entity.ipqcorderheader.processname", "en-US", "工序名称_us", "工序名称"),
            // entity.ipqcorderheader.processname
            new CultureLineSeedItem("entity.ipqcorderheader.processname", "ja-JP", "工序名称_jp", "工序名称"),
            // entity.ipqcorderheader.processname
            new CultureLineSeedItem("entity.ipqcorderheader.processname", "zh-CN", "工序名称", "工序名称"),
            // entity.ipqcorderheader.processname
            new CultureLineSeedItem("entity.ipqcorderheader.processname", "zh-HK", "工序名称_hk", "工序名称"),

            // entity.ipqcorderheader.totalproductionquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalproductionquantity", "en-US", "生产总数_us", "生产总数"),
            // entity.ipqcorderheader.totalproductionquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalproductionquantity", "ja-JP", "生产总数_jp", "生产总数"),
            // entity.ipqcorderheader.totalproductionquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalproductionquantity", "zh-CN", "生产总数", "生产总数"),
            // entity.ipqcorderheader.totalproductionquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalproductionquantity", "zh-HK", "生产总数_hk", "生产总数"),

            // entity.ipqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalsamplequantity", "en-US", "总抽样数量_us", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.ipqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalsamplequantity", "ja-JP", "总抽样数量_jp", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.ipqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalsamplequantity", "zh-CN", "总抽样数量", "总抽样数量（自动计算 = 各明细抽样数量合计）"),
            // entity.ipqcorderheader.totalsamplequantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalsamplequantity", "zh-HK", "总抽样数量_hk", "总抽样数量（自动计算 = 各明细抽样数量合计）"),

            // entity.ipqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalqualifiedquantity", "en-US", "总合格数量_us", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.ipqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalqualifiedquantity", "ja-JP", "总合格数量_jp", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.ipqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalqualifiedquantity", "zh-CN", "总合格数量", "总合格数量（自动计算 = 各明细合格数量合计）"),
            // entity.ipqcorderheader.totalqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalqualifiedquantity", "zh-HK", "总合格数量_hk", "总合格数量（自动计算 = 各明细合格数量合计）"),

            // entity.ipqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalunqualifiedquantity", "en-US", "总不合格数量_us", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.ipqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalunqualifiedquantity", "ja-JP", "总不合格数量_jp", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.ipqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalunqualifiedquantity", "zh-CN", "总不合格数量", "总不合格数量（自动计算 = 各明细不合格数量合计）"),
            // entity.ipqcorderheader.totalunqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalunqualifiedquantity", "zh-HK", "总不合格数量_hk", "总不合格数量（自动计算 = 各明细不合格数量合计）"),

            // entity.ipqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalinspectionreturnquantity", "en-US", "总验退数量_us", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.ipqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalinspectionreturnquantity", "ja-JP", "总验退数量_jp", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.ipqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalinspectionreturnquantity", "zh-CN", "总验退数量", "总验退数量（自动计算 = 各明细验退数量合计）"),
            // entity.ipqcorderheader.totalinspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderheader.totalinspectionreturnquantity", "zh-HK", "总验退数量_hk", "总验退数量（自动计算 = 各明细验退数量合计）"),

            // entity.ipqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeeid", "en-US", "判定人ID_us", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.ipqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeeid", "ja-JP", "判定人ID_jp", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.ipqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeeid", "zh-CN", "判定人ID", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.ipqcorderheader.judgebyemployeeid
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeeid", "zh-HK", "判定人ID_hk", "判定人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.ipqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeename", "en-US", "判定人名称_us", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.ipqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeename", "ja-JP", "判定人名称_jp", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.ipqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeename", "zh-CN", "判定人名称", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.ipqcorderheader.judgebyemployeename
            new CultureLineSeedItem("entity.ipqcorderheader.judgebyemployeename", "zh-HK", "判定人名称_hk", "判定人名称（冗余：按 JudgeByEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.ipqcorderheader.judgedate
            new CultureLineSeedItem("entity.ipqcorderheader.judgedate", "en-US", "判定日期_us", "判定日期"),
            // entity.ipqcorderheader.judgedate
            new CultureLineSeedItem("entity.ipqcorderheader.judgedate", "ja-JP", "判定日期_jp", "判定日期"),
            // entity.ipqcorderheader.judgedate
            new CultureLineSeedItem("entity.ipqcorderheader.judgedate", "zh-CN", "判定日期", "判定日期"),
            // entity.ipqcorderheader.judgedate
            new CultureLineSeedItem("entity.ipqcorderheader.judgedate", "zh-HK", "判定日期_hk", "判定日期"),

            // entity.ipqcorderheader.judgedescription
            new CultureLineSeedItem("entity.ipqcorderheader.judgedescription", "en-US", "判定说明_us", "判定说明"),
            // entity.ipqcorderheader.judgedescription
            new CultureLineSeedItem("entity.ipqcorderheader.judgedescription", "ja-JP", "判定说明_jp", "判定说明"),
            // entity.ipqcorderheader.judgedescription
            new CultureLineSeedItem("entity.ipqcorderheader.judgedescription", "zh-CN", "判定说明", "判定说明"),
            // entity.ipqcorderheader.judgedescription
            new CultureLineSeedItem("entity.ipqcorderheader.judgedescription", "zh-HK", "判定说明_hk", "判定说明"),

            // entity.ipqcorderheader.judgestatus
            new CultureLineSeedItem("entity.ipqcorderheader.judgestatus", "en-US", "判定状态_us", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),
            // entity.ipqcorderheader.judgestatus
            new CultureLineSeedItem("entity.ipqcorderheader.judgestatus", "ja-JP", "判定状态_jp", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),
            // entity.ipqcorderheader.judgestatus
            new CultureLineSeedItem("entity.ipqcorderheader.judgestatus", "zh-CN", "判定状态", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),
            // entity.ipqcorderheader.judgestatus
            new CultureLineSeedItem("entity.ipqcorderheader.judgestatus", "zh-HK", "判定状态_hk", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),

            // entity.ipqcorderheader.lines
            new CultureLineSeedItem("entity.ipqcorderheader.lines", "en-US", "IPQC检验单明细列表_us", "IPQC检验单明细列表（主子表关系）"),
            // entity.ipqcorderheader.lines
            new CultureLineSeedItem("entity.ipqcorderheader.lines", "ja-JP", "IPQC检验单明细列表_jp", "IPQC检验单明细列表（主子表关系）"),
            // entity.ipqcorderheader.lines
            new CultureLineSeedItem("entity.ipqcorderheader.lines", "zh-CN", "IPQC检验单明细列表", "IPQC检验单明细列表（主子表关系）"),
            // entity.ipqcorderheader.lines
            new CultureLineSeedItem("entity.ipqcorderheader.lines", "zh-HK", "IPQC检验单明细列表_hk", "IPQC检验单明细列表（主子表关系）"),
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
