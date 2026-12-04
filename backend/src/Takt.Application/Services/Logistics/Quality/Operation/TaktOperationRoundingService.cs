// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation
// 文件名称：TaktOperationRoundingService.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：品质作业舍入服务。合并进货检验、制程检验、出货检验的数量计算与表头回填
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services;
using Takt.Domain.Entities.Logistics.Quality.Operation;
using Takt.Domain.Interfaces;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Quality.Operation;

/// <summary>
/// 品质作业舍入服务。不合格数量 = 抽样数量 - 合格数量，验退数量 = 不合格数量。表头合计只计未作废明细。
/// </summary>
public class TaktOperationRoundingService : TaktServiceBase, ITaktOperationRoundingService
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktOperationRoundingService(
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
    }

    /// <summary>
    /// 计算进货检验进货总数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量。
    /// </summary>
    /// <param name="dto">明细进货数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    public TaktIqcOrderRoundingResultDto CalculateIqcOrderRounding(TaktIqcOrderRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        return Calculate(
            dto.Lines,
            line => line.PurchaseQuantity,
            line => line.SampleQuantity,
            line => line.QualifiedQuantity,
            line => line.IsObsolete,
            (totalSource, totalSample, totalQualified, totalUnqualified, totalReturn, lineResults) => new TaktIqcOrderRoundingResultDto
            {
                TotalPurchaseQuantity = totalSource,
                TotalSampleQuantity = totalSample,
                TotalQualifiedQuantity = totalQualified,
                TotalUnqualifiedQuantity = totalUnqualified,
                TotalInspectionReturnQuantity = totalReturn,
                Lines = lineResults.Select(x => new TaktIqcOrderRoundingLineResultDto
                {
                    UnqualifiedQuantity = x.UnqualifiedQuantity,
                    InspectionReturnQuantity = x.InspectionReturnQuantity,
                }).ToList(),
            });
    }

    /// <summary>
    /// 计算制程检验生产总数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量。
    /// </summary>
    /// <param name="dto">明细生产数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    public TaktIpqcOrderRoundingResultDto CalculateIpqcOrderRounding(TaktIpqcOrderRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        return Calculate(
            dto.Lines,
            line => line.ProductionQuantity,
            line => line.SampleQuantity,
            line => line.QualifiedQuantity,
            line => line.IsObsolete,
            (totalSource, totalSample, totalQualified, totalUnqualified, totalReturn, lineResults) => new TaktIpqcOrderRoundingResultDto
            {
                TotalProductionQuantity = totalSource,
                TotalSampleQuantity = totalSample,
                TotalQualifiedQuantity = totalQualified,
                TotalUnqualifiedQuantity = totalUnqualified,
                TotalInspectionReturnQuantity = totalReturn,
                Lines = lineResults.Select(x => new TaktIpqcOrderRoundingLineResultDto
                {
                    UnqualifiedQuantity = x.UnqualifiedQuantity,
                    InspectionReturnQuantity = x.InspectionReturnQuantity,
                }).ToList(),
            });
    }

    /// <summary>
    /// 计算出货检验总入库数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量。
    /// </summary>
    /// <param name="dto">明细入库数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    public TaktFqcOrderRoundingResultDto CalculateFqcOrderRounding(TaktFqcOrderRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        return Calculate(
            dto.Lines,
            line => line.WarehouseQuantity,
            line => line.SampleQuantity,
            line => line.QualifiedQuantity,
            line => line.IsObsolete,
            (totalSource, totalSample, totalQualified, totalUnqualified, totalReturn, lineResults) => new TaktFqcOrderRoundingResultDto
            {
                TotalWarehouseQuantity = totalSource,
                TotalSampleQuantity = totalSample,
                TotalQualifiedQuantity = totalQualified,
                TotalUnqualifiedQuantity = totalUnqualified,
                TotalInspectionReturnQuantity = totalReturn,
                Lines = lineResults.Select(x => new TaktFqcOrderRoundingLineResultDto
                {
                    UnqualifiedQuantity = x.UnqualifiedQuantity,
                    InspectionReturnQuantity = x.InspectionReturnQuantity,
                }).ToList(),
            });
    }

    /// <summary>
    /// 按抽样数量与合格数量回填进货检验行的不合格数量、验退数量。
    /// </summary>
    /// <param name="line">进货检验行</param>
    public void ApplyIqcOrderLine(TaktIqcOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var quantities = ResolveLineQuantities(line.SampleQuantity, line.QualifiedQuantity);
        line.UnqualifiedQuantity = quantities.UnqualifiedQuantity;
        line.InspectionReturnQuantity = quantities.InspectionReturnQuantity;
    }

    /// <summary>
    /// 按未作废明细回填进货总数、总抽样数量、总合格数量、总不合格数量、总验退数量。
    /// </summary>
    /// <param name="header">进货检验单</param>
    /// <param name="lines">明细，含已作废行</param>
    public void ApplyIqcOrderHeader(TaktIqcOrderHeader header, IEnumerable<TaktIqcOrderLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(header);
        var totals = SumHeader(lines?.Where(x => x.IsObsolete == 0), x => x.PurchaseQuantity, x => x.SampleQuantity, x => x.QualifiedQuantity, x => x.UnqualifiedQuantity, x => x.InspectionReturnQuantity);
        header.TotalPurchaseQuantity = totals.SourceQuantity;
        header.TotalSampleQuantity = totals.SampleQuantity;
        header.TotalQualifiedQuantity = totals.QualifiedQuantity;
        header.TotalUnqualifiedQuantity = totals.UnqualifiedQuantity;
        header.TotalInspectionReturnQuantity = totals.InspectionReturnQuantity;
    }

    /// <summary>
    /// 按抽样数量与合格数量回填制程检验行的不合格数量、验退数量。
    /// </summary>
    /// <param name="line">制程检验行</param>
    public void ApplyIpqcOrderLine(TaktIpqcOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var quantities = ResolveLineQuantities(line.SampleQuantity, line.QualifiedQuantity);
        line.UnqualifiedQuantity = quantities.UnqualifiedQuantity;
        line.InspectionReturnQuantity = quantities.InspectionReturnQuantity;
    }

    /// <summary>
    /// 按未作废明细回填生产总数、总抽样数量、总合格数量、总不合格数量、总验退数量。
    /// </summary>
    /// <param name="header">制程检验单</param>
    /// <param name="lines">明细，含已作废行</param>
    public void ApplyIpqcOrderHeader(TaktIpqcOrderHeader header, IEnumerable<TaktIpqcOrderLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(header);
        var totals = SumHeader(lines?.Where(x => x.IsObsolete == 0), x => x.ProductionQuantity, x => x.SampleQuantity, x => x.QualifiedQuantity, x => x.UnqualifiedQuantity, x => x.InspectionReturnQuantity);
        header.TotalProductionQuantity = totals.SourceQuantity;
        header.TotalSampleQuantity = totals.SampleQuantity;
        header.TotalQualifiedQuantity = totals.QualifiedQuantity;
        header.TotalUnqualifiedQuantity = totals.UnqualifiedQuantity;
        header.TotalInspectionReturnQuantity = totals.InspectionReturnQuantity;
    }

    /// <summary>
    /// 按抽样数量与合格数量回填出货检验行的不合格数量、验退数量。
    /// </summary>
    /// <param name="line">出货检验行</param>
    public void ApplyFqcOrderLine(TaktFqcOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        var quantities = ResolveLineQuantities(line.SampleQuantity, line.QualifiedQuantity);
        line.UnqualifiedQuantity = quantities.UnqualifiedQuantity;
        line.InspectionReturnQuantity = quantities.InspectionReturnQuantity;
    }

    /// <summary>
    /// 按未作废明细回填总入库数、总抽样数量、总合格数量、总不合格数量、总验退数量。
    /// </summary>
    /// <param name="header">出货检验单</param>
    /// <param name="lines">明细，含已作废行</param>
    public void ApplyFqcOrderHeader(TaktFqcOrderHeader header, IEnumerable<TaktFqcOrderLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(header);
        var totals = SumHeader(lines?.Where(x => x.IsObsolete == 0), x => x.WarehouseQuantity, x => x.SampleQuantity, x => x.QualifiedQuantity, x => x.UnqualifiedQuantity, x => x.InspectionReturnQuantity);
        header.TotalWarehouseQuantity = totals.SourceQuantity;
        header.TotalSampleQuantity = totals.SampleQuantity;
        header.TotalQualifiedQuantity = totals.QualifiedQuantity;
        header.TotalUnqualifiedQuantity = totals.UnqualifiedQuantity;
        header.TotalInspectionReturnQuantity = totals.InspectionReturnQuantity;
    }

    /// <summary>
    /// 不合格数量 = 抽样数量 - 合格数量。合格数量大于抽样数量时拒绝。
    /// </summary>
    /// <param name="sampleQuantity">抽样数量</param>
    /// <param name="qualifiedQuantity">合格数量</param>
    /// <returns>不合格数量与验退数量</returns>
    /// <exception cref="TaktBusinessException">抽样数量小于 0，或合格数量超出抽样数量</exception>
    private static OperationLineQuantity ResolveLineQuantities(int sampleQuantity, int qualifiedQuantity)
    {
        if (sampleQuantity < 0)
        {
            throw new TaktBusinessException("抽样数量不能小于 0");
        }
        if (qualifiedQuantity < 0 || qualifiedQuantity > sampleQuantity)
        {
            throw new TaktBusinessException("合格数量不能大于抽样数量");
        }
        var unqualifiedQuantity = sampleQuantity - qualifiedQuantity;
        return new OperationLineQuantity(unqualifiedQuantity, unqualifiedQuantity);
    }

    /// <summary>
    /// 汇总未作废明细。来源数量保留 4 位，验退数量保留 6 位。
    /// </summary>
    /// <typeparam name="TLine">明细类型</typeparam>
    /// <param name="lines">未作废明细</param>
    /// <param name="sourceQuantity">来源数量</param>
    /// <param name="sampleQuantity">抽样数量</param>
    /// <param name="qualifiedQuantity">合格数量</param>
    /// <param name="unqualifiedQuantity">不合格数量</param>
    /// <param name="inspectionReturnQuantity">验退数量</param>
    /// <returns>表头合计</returns>
    private static OperationHeaderQuantity SumHeader<TLine>(
        IEnumerable<TLine>? lines,
        Func<TLine, decimal> sourceQuantity,
        Func<TLine, int> sampleQuantity,
        Func<TLine, int> qualifiedQuantity,
        Func<TLine, int> unqualifiedQuantity,
        Func<TLine, decimal> inspectionReturnQuantity) where TLine : class
    {
        var source = 0m;
        long sample = 0;
        long qualified = 0;
        long unqualified = 0;
        var inspectionReturn = 0m;
        if (lines != null)
        {
            foreach (var line in lines)
            {
                source += sourceQuantity(line);
                sample += sampleQuantity(line);
                qualified += qualifiedQuantity(line);
                unqualified += unqualifiedQuantity(line);
                inspectionReturn += inspectionReturnQuantity(line);
            }
        }
        return new OperationHeaderQuantity(
            decimal.Round(source, 4, MidpointRounding.AwayFromZero),
            ToQuantity(sample, "总抽样数量"),
            ToQuantity(qualified, "总合格数量"),
            ToQuantity(unqualified, "总不合格数量"),
            decimal.Round(inspectionReturn, 6, MidpointRounding.AwayFromZero));
    }

    /// <summary>
    /// 逐行计算并汇总未作废行。
    /// </summary>
    /// <typeparam name="TLine">入参行</typeparam>
    /// <typeparam name="TResult">计算结果</typeparam>
    /// <param name="lines">入参行</param>
    /// <param name="sourceQuantity">来源数量</param>
    /// <param name="sampleQuantity">抽样数量</param>
    /// <param name="qualifiedQuantity">合格数量</param>
    /// <param name="isObsolete">是否作废</param>
    /// <param name="build">组装结果</param>
    /// <returns>计算结果</returns>
    private static TResult Calculate<TLine, TResult>(
        IEnumerable<TLine>? lines,
        Func<TLine, decimal> sourceQuantity,
        Func<TLine, int> sampleQuantity,
        Func<TLine, int> qualifiedQuantity,
        Func<TLine, int> isObsolete,
        Func<decimal, int, int, int, decimal, List<OperationLineQuantity>, TResult> build)
        where TLine : class
        where TResult : class
    {
        var resultLines = new List<OperationLineQuantity>();
        var source = 0m;
        long sample = 0;
        long qualified = 0;
        long unqualified = 0;
        var inspectionReturn = 0m;
        if (lines != null)
        {
            foreach (var line in lines)
            {
                var quantities = ResolveLineQuantities(sampleQuantity(line), qualifiedQuantity(line));
                resultLines.Add(quantities);
                if (isObsolete(line) != 0)
                {
                    continue;
                }
                source += sourceQuantity(line);
                sample += sampleQuantity(line);
                qualified += qualifiedQuantity(line);
                unqualified += quantities.UnqualifiedQuantity;
                inspectionReturn += quantities.InspectionReturnQuantity;
            }
        }
        return build(
            decimal.Round(source, 4, MidpointRounding.AwayFromZero),
            ToQuantity(sample, "总抽样数量"),
            ToQuantity(qualified, "总合格数量"),
            ToQuantity(unqualified, "总不合格数量"),
            decimal.Round(inspectionReturn, 6, MidpointRounding.AwayFromZero),
            resultLines);
    }

    /// <summary>
    /// 整数合计不得超过 int 上限。
    /// </summary>
    /// <param name="sum">合计</param>
    /// <param name="name">字段名</param>
    /// <returns>int 合计</returns>
    /// <exception cref="TaktBusinessException">合计超出 int 范围</exception>
    private static int ToQuantity(long sum, string name)
    {
        if (sum < 0 || sum > int.MaxValue)
        {
            throw new TaktBusinessException($"{name}合计超出范围");
        }
        return (int)sum;
    }

    /// <summary>
    /// 明细不合格数量与验退数量。
    /// </summary>
    /// <param name="UnqualifiedQuantity">不合格数量</param>
    /// <param name="InspectionReturnQuantity">验退数量</param>
    private readonly record struct OperationLineQuantity(int UnqualifiedQuantity, decimal InspectionReturnQuantity);

    /// <summary>
    /// 表头五项合计。
    /// </summary>
    /// <param name="SourceQuantity">来源数量合计</param>
    /// <param name="SampleQuantity">总抽样数量</param>
    /// <param name="QualifiedQuantity">总合格数量</param>
    /// <param name="UnqualifiedQuantity">总不合格数量</param>
    /// <param name="InspectionReturnQuantity">总验退数量</param>
    private readonly record struct OperationHeaderQuantity(
        decimal SourceQuantity,
        int SampleQuantity,
        int QualifiedQuantity,
        int UnqualifiedQuantity,
        decimal InspectionReturnQuantity);
}

/// <summary>
/// 进货检验数量计算入参
/// </summary>
public class TaktIqcOrderRoundingRequestDto
{
    /// <summary>
    /// 明细。作废行仍返回行结果，不计入表头合计
    /// </summary>
    public List<TaktIqcOrderRoundingLineRequestDto> Lines { get; set; } = new();
}

/// <summary>
/// 进货检验明细数量入参
/// </summary>
public class TaktIqcOrderRoundingLineRequestDto
{
    /// <summary>
    /// 进货数量
    /// </summary>
    public decimal PurchaseQuantity { get; set; }

    /// <summary>
    /// 抽样数量
    /// </summary>
    public int SampleQuantity { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public int QualifiedQuantity { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 进货检验数量计算结果
/// </summary>
public class TaktIqcOrderRoundingResultDto
{
    /// <summary>
    /// 进货总数（未作废明细进货数量合计，小数 4 位）
    /// </summary>
    public decimal TotalPurchaseQuantity { get; set; }

    /// <summary>
    /// 总抽样数量
    /// </summary>
    public int TotalSampleQuantity { get; set; }

    /// <summary>
    /// 总合格数量
    /// </summary>
    public int TotalQualifiedQuantity { get; set; }

    /// <summary>
    /// 总不合格数量
    /// </summary>
    public int TotalUnqualifiedQuantity { get; set; }

    /// <summary>
    /// 总验退数量（小数 6 位）
    /// </summary>
    public decimal TotalInspectionReturnQuantity { get; set; }

    /// <summary>
    /// 明细结果，顺序与入参一致
    /// </summary>
    public List<TaktIqcOrderRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 进货检验明细数量结果
/// </summary>
public class TaktIqcOrderRoundingLineResultDto
{
    /// <summary>
    /// 不合格数量（抽样数量 - 合格数量）
    /// </summary>
    public int UnqualifiedQuantity { get; set; }

    /// <summary>
    /// 验退数量（等于不合格数量）
    /// </summary>
    public decimal InspectionReturnQuantity { get; set; }
}

/// <summary>
/// 制程检验数量计算入参
/// </summary>
public class TaktIpqcOrderRoundingRequestDto
{
    /// <summary>
    /// 明细。作废行仍返回行结果，不计入表头合计
    /// </summary>
    public List<TaktIpqcOrderRoundingLineRequestDto> Lines { get; set; } = new();
}

/// <summary>
/// 制程检验明细数量入参
/// </summary>
public class TaktIpqcOrderRoundingLineRequestDto
{
    /// <summary>
    /// 生产数量
    /// </summary>
    public decimal ProductionQuantity { get; set; }

    /// <summary>
    /// 抽样数量
    /// </summary>
    public int SampleQuantity { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public int QualifiedQuantity { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 制程检验数量计算结果
/// </summary>
public class TaktIpqcOrderRoundingResultDto
{
    /// <summary>
    /// 生产总数（未作废明细生产数量合计，小数 4 位）
    /// </summary>
    public decimal TotalProductionQuantity { get; set; }

    /// <summary>
    /// 总抽样数量
    /// </summary>
    public int TotalSampleQuantity { get; set; }

    /// <summary>
    /// 总合格数量
    /// </summary>
    public int TotalQualifiedQuantity { get; set; }

    /// <summary>
    /// 总不合格数量
    /// </summary>
    public int TotalUnqualifiedQuantity { get; set; }

    /// <summary>
    /// 总验退数量（小数 6 位）
    /// </summary>
    public decimal TotalInspectionReturnQuantity { get; set; }

    /// <summary>
    /// 明细结果，顺序与入参一致
    /// </summary>
    public List<TaktIpqcOrderRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 制程检验明细数量结果
/// </summary>
public class TaktIpqcOrderRoundingLineResultDto
{
    /// <summary>
    /// 不合格数量（抽样数量 - 合格数量）
    /// </summary>
    public int UnqualifiedQuantity { get; set; }

    /// <summary>
    /// 验退数量（等于不合格数量）
    /// </summary>
    public decimal InspectionReturnQuantity { get; set; }
}

/// <summary>
/// 出货检验数量计算入参
/// </summary>
public class TaktFqcOrderRoundingRequestDto
{
    /// <summary>
    /// 明细。作废行仍返回行结果，不计入表头合计
    /// </summary>
    public List<TaktFqcOrderRoundingLineRequestDto> Lines { get; set; } = new();
}

/// <summary>
/// 出货检验明细数量入参
/// </summary>
public class TaktFqcOrderRoundingLineRequestDto
{
    /// <summary>
    /// 入库数量
    /// </summary>
    public decimal WarehouseQuantity { get; set; }

    /// <summary>
    /// 抽样数量
    /// </summary>
    public int SampleQuantity { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public int QualifiedQuantity { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 出货检验数量计算结果
/// </summary>
public class TaktFqcOrderRoundingResultDto
{
    /// <summary>
    /// 总入库数（未作废明细入库数量合计，小数 4 位）
    /// </summary>
    public decimal TotalWarehouseQuantity { get; set; }

    /// <summary>
    /// 总抽样数量
    /// </summary>
    public int TotalSampleQuantity { get; set; }

    /// <summary>
    /// 总合格数量
    /// </summary>
    public int TotalQualifiedQuantity { get; set; }

    /// <summary>
    /// 总不合格数量
    /// </summary>
    public int TotalUnqualifiedQuantity { get; set; }

    /// <summary>
    /// 总验退数量（小数 6 位）
    /// </summary>
    public decimal TotalInspectionReturnQuantity { get; set; }

    /// <summary>
    /// 明细结果，顺序与入参一致
    /// </summary>
    public List<TaktFqcOrderRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 出货检验明细数量结果
/// </summary>
public class TaktFqcOrderRoundingLineResultDto
{
    /// <summary>
    /// 不合格数量（抽样数量 - 合格数量）
    /// </summary>
    public int UnqualifiedQuantity { get; set; }

    /// <summary>
    /// 验退数量（等于不合格数量）
    /// </summary>
    public decimal InspectionReturnQuantity { get; set; }
}
