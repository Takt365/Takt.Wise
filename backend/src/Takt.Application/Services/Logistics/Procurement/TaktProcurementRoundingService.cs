// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktProcurementRoundingService.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：采购舍入服务。合并采购申请、采购询价、采购订单的税码舍入
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Entities.Logistics.Procurement;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;

namespace Takt.Application.Services.Logistics.Procurement;

/// <summary>
/// 采购舍入服务。百分比取字典 accounting_tax_code 的 ExtValue。
/// </summary>
public class TaktProcurementRoundingService : TaktServiceBase, ITaktProcurementRoundingService
{
    private readonly ITaktTenantRepository<TaktDictLine> _dictLineRepository;
    private readonly ITaktApprovalRepository<TaktPurchaseRequestHeader> _purchaseRequestHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInquiryHeader> _purchaseInquiryHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseOrderHeader> _purchaseOrderHeaderRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dictLineRepository">字典数据仓储</param>
    /// <param name="purchaseRequestHeaderRepository">采购申请仓储</param>
    /// <param name="purchaseInquiryHeaderRepository">采购询价仓储</param>
    /// <param name="purchaseOrderHeaderRepository">采购订单仓储</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktProcurementRoundingService(
        ITaktTenantRepository<TaktDictLine> dictLineRepository,
        ITaktApprovalRepository<TaktPurchaseRequestHeader> purchaseRequestHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseInquiryHeader> purchaseInquiryHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseOrderHeader> purchaseOrderHeaderRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _dictLineRepository = dictLineRepository;
        _purchaseRequestHeaderRepository = purchaseRequestHeaderRepository;
        _purchaseInquiryHeaderRepository = purchaseInquiryHeaderRepository;
        _purchaseOrderHeaderRepository = purchaseOrderHeaderRepository;
    }

    /// <summary>
    /// 解析税码对应的百分比。同一税码各语言 ExtValue 必须一致。
    /// </summary>
    /// <param name="taxCode">税码，如 J2</param>
    /// <returns>百分比整数</returns>
    /// <exception cref="TaktBusinessException">税码为空、未配置税率或各语言税率不一致</exception>
    public async Task<int> ResolveRatePercentAsync(string? taxCode)
    {
        var code = (taxCode ?? string.Empty).Trim();
        if (code.Length == 0)
        {
            throw new TaktBusinessException("税码不能为空");
        }
        var rows = await _dictLineRepository.GetListAsync(x =>
            x.DictHeaderCode == TaktOrderTaxHelper.AccountingTaxCode
            && x.DictValue == code
            && x.IsDeleted == 0);
        var rates = new HashSet<int>();
        foreach (var row in rows)
        {
            if (TaktOrderTaxHelper.TryParseRatePercent(row.ExtValue, out var rate))
            {
                rates.Add(rate);
            }
        }
        if (rates.Count == 0)
        {
            throw new TaktBusinessException($"税码 {code} 未配置税率（字典 accounting_tax_code 的 ExtValue）");
        }
        if (rates.Count > 1)
        {
            throw new TaktBusinessException($"税码 {code} 在不同语言下的税率不一致");
        }
        return rates.First();
    }

    /// <summary>
    /// 按税码计算采购申请表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    /// <exception cref="ArgumentNullException">dto 为空</exception>
    /// <exception cref="TaktBusinessException">税码为空、申请不存在或未配置税率</exception>
    public async Task<TaktPurchaseRequestRoundingResultDto> CalculatePurchaseRequestRoundingAsync(TaktPurchaseRequestRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var taxCode = (dto.TaxCode ?? string.Empty).Trim();
        if (taxCode.Length == 0 && long.TryParse(dto.PurchaseRequestHeaderId, out var headerId) && headerId > 0)
        {
            var header = await _purchaseRequestHeaderRepository.GetByIdAsync(headerId);
            if (header == null)
            {
                throw new TaktBusinessException("采购申请不存在");
            }
            taxCode = header.TaxCode;
        }
        var ratePercent = await ResolveRatePercentAsync(taxCode);
        return CalculatePurchaseRequest(ratePercent, dto.Lines);
    }

    /// <summary>
    /// 按税码计算采购询价表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    /// <exception cref="ArgumentNullException">dto 为空</exception>
    /// <exception cref="TaktBusinessException">税码为空、询价不存在或未配置税率</exception>
    public async Task<TaktPurchaseInquiryRoundingResultDto> CalculatePurchaseInquiryRoundingAsync(TaktPurchaseInquiryRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var taxCode = (dto.TaxCode ?? string.Empty).Trim();
        if (taxCode.Length == 0 && long.TryParse(dto.PurchaseInquiryHeaderId, out var headerId) && headerId > 0)
        {
            var header = await _purchaseInquiryHeaderRepository.GetByIdAsync(headerId);
            if (header == null)
            {
                throw new TaktBusinessException("采购询价不存在");
            }
            taxCode = header.TaxCode;
        }
        var ratePercent = await ResolveRatePercentAsync(taxCode);
        return CalculatePurchaseInquiry(ratePercent, dto.Lines);
    }

    /// <summary>
    /// 按税码计算采购订单表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    /// <exception cref="ArgumentNullException">dto 为空</exception>
    /// <exception cref="TaktBusinessException">税码为空、订单不存在或未配置税率</exception>
    public async Task<TaktPurchaseOrderRoundingResultDto> CalculatePurchaseOrderRoundingAsync(TaktPurchaseOrderRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var taxCode = (dto.TaxCode ?? string.Empty).Trim();
        if (taxCode.Length == 0 && long.TryParse(dto.PurchaseOrderHeaderId, out var headerId) && headerId > 0)
        {
            var header = await _purchaseOrderHeaderRepository.GetByIdAsync(headerId);
            if (header == null)
            {
                throw new TaktBusinessException("采购订单不存在");
            }
            taxCode = header.TaxCode;
        }
        var ratePercent = await ResolveRatePercentAsync(taxCode);
        return CalculatePurchaseOrder(ratePercent, dto.Lines);
    }

    /// <summary>
    /// 校验采购订单税码。总数量、总金额、税费总金额由明细回填，此处先清零。
    /// </summary>
    /// <param name="header">采购订单</param>
    /// <returns>任务</returns>
    /// <exception cref="ArgumentNullException">header 为空</exception>
    public async Task ApplyPurchaseHeaderAsync(TaktPurchaseOrderHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        header.TaxCode = (header.TaxCode ?? string.Empty).Trim();
        _ = await ResolveRatePercentAsync(header.TaxCode);
        header.TotalQuantity = 0;
        header.TotalAmount = 0;
        header.TaxAmount = 0;
        header.ActualAmount = 0;
    }

    /// <summary>
    /// 按数量、单价、价格单位和税码百分比回填采购订单行税码与金额。
    /// </summary>
    /// <param name="line">采购订单行</param>
    /// <param name="taxCode">主表税码</param>
    /// <param name="ratePercent">百分比整数</param>
    /// <exception cref="ArgumentNullException">line 为空</exception>
    public void ApplyPurchaseLine(TaktPurchaseOrderLine line, string taxCode, int ratePercent)
    {
        ArgumentNullException.ThrowIfNull(line);
        line.TaxCode = (taxCode ?? string.Empty).Trim();
        ApplyPurchaseOrderLineAmounts(line, ratePercent);
    }

    /// <summary>
    /// 回填采购申请行的未税金额、税费、含税金额、请购金额。
    /// </summary>
    /// <param name="line">采购申请行</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <exception cref="ArgumentNullException">line 为空</exception>
    public void ApplyPurchaseRequestLine(TaktPurchaseRequestLine line, int ratePercent)
    {
        ArgumentNullException.ThrowIfNull(line);
        var amounts = CalculatePurchaseRequestLineAmounts(line.RequestQuantity, line.PurchasePerUnit, line.PurchaseRequestUnitPrice, ratePercent);
        line.UntaxedAmount = amounts.UntaxedAmount;
        line.TaxAmount = amounts.TaxAmount;
        line.TaxIncludedAmount = amounts.TaxIncludedAmount;
        line.RequestAmount = amounts.RequestAmount;
    }

    /// <summary>
    /// 按未作废明细回填申请总数量、申请总金额、税费总金额。
    /// </summary>
    /// <param name="header">采购申请</param>
    /// <param name="lines">明细，含已作废行</param>
    /// <exception cref="ArgumentNullException">header 或 lines 为空</exception>
    public void ApplyPurchaseRequestHeader(TaktPurchaseRequestHeader header, IEnumerable<TaktPurchaseRequestLine> lines)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(lines);
        var active = lines.Where(x => x.IsObsolete == 0).ToList();
        header.TotalQuantity = decimal.Round(active.Sum(x => x.RequestQuantity), 4, MidpointRounding.AwayFromZero);
        header.TotalAmount = decimal.Round(active.Sum(x => x.RequestAmount), 2, MidpointRounding.AwayFromZero);
        header.TaxAmount = TaktOrderTaxHelper.Sum(active.Select(x => x.TaxAmount));
    }

    /// <summary>
    /// 按税码百分比计算表头合计与每行金额。
    /// </summary>
    /// <param name="ratePercent">税码百分比</param>
    /// <param name="lines">明细</param>
    /// <returns>计算结果</returns>
    private TaktPurchaseRequestRoundingResultDto CalculatePurchaseRequest(int ratePercent, IReadOnlyList<TaktPurchaseRequestRoundingLineDto>? lines)
    {
        var source = lines ?? Array.Empty<TaktPurchaseRequestRoundingLineDto>();
        var resultLines = new List<TaktPurchaseRequestRoundingLineResultDto>(source.Count);
        decimal quantity = 0;
        decimal amount = 0;
        decimal tax = 0;
        foreach (var line in source)
        {
            var amounts = CalculatePurchaseRequestLineAmounts(line.RequestQuantity, line.PurchasePerUnit, line.PurchaseRequestUnitPrice, ratePercent);
            resultLines.Add(amounts);
            if (line.IsObsolete != 0)
            {
                continue;
            }
            quantity += line.RequestQuantity;
            amount += amounts.RequestAmount;
            tax += amounts.TaxAmount;
        }
        return new TaktPurchaseRequestRoundingResultDto
        {
            TotalQuantity = decimal.Round(quantity, 4, MidpointRounding.AwayFromZero),
            TotalAmount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            TaxAmount = decimal.Round(tax, 2, MidpointRounding.AwayFromZero),
            Lines = resultLines,
        };
    }

    /// <summary>
    /// 计算一行未税、税费、含税与请购金额。
    /// </summary>
    /// <param name="quantity">申请数量</param>
    /// <param name="perUnit">价格单位</param>
    /// <param name="unitPrice">请购单价</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <returns>明细金额</returns>
    private static TaktPurchaseRequestRoundingLineResultDto CalculatePurchaseRequestLineAmounts(decimal quantity, int perUnit, decimal unitPrice, int ratePercent)
    {
        var divisor = perUnit <= 0 ? 1m : perUnit;
        var untaxed = decimal.Round(quantity * unitPrice / divisor, 5, MidpointRounding.AwayFromZero);
        var tax = TaktOrderTaxHelper.Calculate(untaxed, ratePercent, 5);
        return new TaktPurchaseRequestRoundingLineResultDto
        {
            UntaxedAmount = untaxed,
            TaxAmount = tax,
            TaxIncludedAmount = decimal.Round(untaxed + tax, 5, MidpointRounding.AwayFromZero),
            RequestAmount = untaxed,
        };
    }

    /// <summary>
    /// 回填采购询价行的未税金额、税费、含税金额、询价金额。
    /// </summary>
    /// <param name="line">采购询价行</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <exception cref="ArgumentNullException">line 为空</exception>
    public void ApplyPurchaseInquiryLine(TaktPurchaseInquiryLine line, int ratePercent)
    {
        ArgumentNullException.ThrowIfNull(line);
        var amounts = CalculatePurchaseInquiryLineAmounts(line.InquiryQuantity, line.PurchasePerUnit, line.QuotedUnitPrice, ratePercent);
        line.UntaxedAmount = amounts.UntaxedAmount;
        line.TaxAmount = amounts.TaxAmount;
        line.TaxIncludedAmount = amounts.TaxIncludedAmount;
        line.InquiryAmount = amounts.InquiryAmount;
    }

    /// <summary>
    /// 按未作废明细回填询价总数量、询价总金额、税费总金额。
    /// </summary>
    /// <param name="header">采购询价</param>
    /// <param name="lines">明细，含已作废行</param>
    /// <exception cref="ArgumentNullException">header 或 lines 为空</exception>
    public void ApplyPurchaseInquiryHeader(TaktPurchaseInquiryHeader header, IEnumerable<TaktPurchaseInquiryLine> lines)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(lines);
        var active = lines.Where(x => x.IsObsolete == 0).ToList();
        header.TotalQuantity = decimal.Round(active.Sum(x => x.InquiryQuantity), 4, MidpointRounding.AwayFromZero);
        header.TotalAmount = decimal.Round(active.Sum(x => x.InquiryAmount), 2, MidpointRounding.AwayFromZero);
        header.TaxAmount = TaktOrderTaxHelper.Sum(active.Select(x => x.TaxAmount));
    }

    /// <summary>
    /// 按税码百分比计算表头合计与每行金额。
    /// </summary>
    /// <param name="ratePercent">税码百分比</param>
    /// <param name="lines">明细</param>
    /// <returns>计算结果</returns>
    private TaktPurchaseInquiryRoundingResultDto CalculatePurchaseInquiry(int ratePercent, IReadOnlyList<TaktPurchaseInquiryRoundingLineDto>? lines)
    {
        var source = lines ?? Array.Empty<TaktPurchaseInquiryRoundingLineDto>();
        var resultLines = new List<TaktPurchaseInquiryRoundingLineResultDto>(source.Count);
        decimal quantity = 0;
        decimal amount = 0;
        decimal tax = 0;
        foreach (var line in source)
        {
            var amounts = CalculatePurchaseInquiryLineAmounts(line.InquiryQuantity, line.PurchasePerUnit, line.QuotedUnitPrice, ratePercent);
            resultLines.Add(amounts);
            if (line.IsObsolete != 0)
            {
                continue;
            }
            quantity += line.InquiryQuantity;
            amount += amounts.InquiryAmount;
            tax += amounts.TaxAmount;
        }
        return new TaktPurchaseInquiryRoundingResultDto
        {
            TotalQuantity = decimal.Round(quantity, 4, MidpointRounding.AwayFromZero),
            TotalAmount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            TaxAmount = decimal.Round(tax, 2, MidpointRounding.AwayFromZero),
            Lines = resultLines,
        };
    }

    /// <summary>
    /// 计算一行未税、税费、含税与询价金额。
    /// </summary>
    /// <param name="quantity">询价数量</param>
    /// <param name="perUnit">价格单位</param>
    /// <param name="unitPrice">报价单价</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <returns>明细金额</returns>
    private static TaktPurchaseInquiryRoundingLineResultDto CalculatePurchaseInquiryLineAmounts(decimal quantity, int perUnit, decimal unitPrice, int ratePercent)
    {
        var divisor = perUnit <= 0 ? 1m : perUnit;
        var untaxed = decimal.Round(quantity * unitPrice / divisor, 5, MidpointRounding.AwayFromZero);
        var tax = TaktOrderTaxHelper.Calculate(untaxed, ratePercent, 5);
        return new TaktPurchaseInquiryRoundingLineResultDto
        {
            UntaxedAmount = untaxed,
            TaxAmount = tax,
            TaxIncludedAmount = decimal.Round(untaxed + tax, 5, MidpointRounding.AwayFromZero),
            InquiryAmount = untaxed,
        };
    }

    /// <summary>
    /// 回填采购订单行的未税金额、税费、含税金额、采购金额。
    /// </summary>
    /// <param name="line">采购订单行</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <exception cref="ArgumentNullException">line 为空</exception>
    private void ApplyPurchaseOrderLineAmounts(TaktPurchaseOrderLine line, int ratePercent)
    {
        ArgumentNullException.ThrowIfNull(line);
        var amounts = CalculatePurchaseOrderLineAmounts(line.OrderQuantity, line.PurchasePerUnit, line.PurchaseUnitPrice, ratePercent);
        line.UntaxedAmount = amounts.UntaxedAmount;
        line.TaxAmount = amounts.TaxAmount;
        line.TaxIncludedAmount = amounts.TaxIncludedAmount;
        line.PurchaseAmount = amounts.PurchaseAmount;
    }

    /// <summary>
    /// 按未作废明细回填订单总数量、订单总金额、税费总金额、实付金额。实付金额 = 订单总金额 + 税费总金额。
    /// </summary>
    /// <param name="header">采购订单</param>
    /// <param name="lines">明细，含已作废行</param>
    /// <exception cref="ArgumentNullException">header 或 lines 为空</exception>
    public void ApplyPurchaseOrderHeader(TaktPurchaseOrderHeader header, IEnumerable<TaktPurchaseOrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(lines);
        var active = lines.Where(x => x.IsObsolete == 0).ToList();
        header.TotalQuantity = decimal.Round(active.Sum(x => x.OrderQuantity), 4, MidpointRounding.AwayFromZero);
        header.TotalAmount = decimal.Round(active.Sum(x => x.PurchaseAmount), 2, MidpointRounding.AwayFromZero);
        header.TaxAmount = TaktOrderTaxHelper.Sum(active.Select(x => x.TaxAmount));
        header.ActualAmount = decimal.Round(header.TotalAmount + header.TaxAmount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 按税码百分比计算表头合计与每行金额。
    /// </summary>
    /// <param name="ratePercent">税码百分比</param>
    /// <param name="lines">明细</param>
    /// <returns>计算结果</returns>
    private TaktPurchaseOrderRoundingResultDto CalculatePurchaseOrder(int ratePercent, IReadOnlyList<TaktPurchaseOrderRoundingLineDto>? lines)
    {
        var source = lines ?? Array.Empty<TaktPurchaseOrderRoundingLineDto>();
        var resultLines = new List<TaktPurchaseOrderRoundingLineResultDto>(source.Count);
        decimal quantity = 0;
        decimal amount = 0;
        decimal tax = 0;
        foreach (var line in source)
        {
            var amounts = CalculatePurchaseOrderLineAmounts(line.OrderQuantity, line.PurchasePerUnit, line.PurchaseUnitPrice, ratePercent);
            resultLines.Add(amounts);
            if (line.IsObsolete != 0)
            {
                continue;
            }
            quantity += line.OrderQuantity;
            amount += amounts.PurchaseAmount;
            tax += amounts.TaxAmount;
        }
        var totalAmount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        var taxAmount = decimal.Round(tax, 2, MidpointRounding.AwayFromZero);
        return new TaktPurchaseOrderRoundingResultDto
        {
            TotalQuantity = decimal.Round(quantity, 4, MidpointRounding.AwayFromZero),
            TotalAmount = totalAmount,
            TaxAmount = taxAmount,
            ActualAmount = decimal.Round(totalAmount + taxAmount, 2, MidpointRounding.AwayFromZero),
            Lines = resultLines,
        };
    }

    /// <summary>
    /// 计算一行未税、税费、含税与采购金额。
    /// </summary>
    /// <param name="quantity">订购数量</param>
    /// <param name="perUnit">价格单位</param>
    /// <param name="unitPrice">采购单价</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <returns>明细金额</returns>
    private static TaktPurchaseOrderRoundingLineResultDto CalculatePurchaseOrderLineAmounts(decimal quantity, int perUnit, decimal unitPrice, int ratePercent)
    {
        var divisor = perUnit <= 0 ? 1m : perUnit;
        var untaxed = decimal.Round(quantity * unitPrice / divisor, 5, MidpointRounding.AwayFromZero);
        var tax = TaktOrderTaxHelper.Calculate(untaxed, ratePercent, 5);
        return new TaktPurchaseOrderRoundingLineResultDto
        {
            UntaxedAmount = untaxed,
            TaxAmount = tax,
            TaxIncludedAmount = decimal.Round(untaxed + tax, 5, MidpointRounding.AwayFromZero),
            PurchaseAmount = untaxed,
        };
    }
}

/// <summary>
/// 采购申请金额计算入参
/// </summary>
public class TaktPurchaseRequestRoundingRequestDto
{
    /// <summary>
    /// 税码（字典 accounting_tax_code）。为空时按采购申请主键读取主表税码
    /// </summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购申请主键。税码为空时用于读取主表税码
    /// </summary>
    public string? PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 明细
    /// </summary>
    public List<TaktPurchaseRequestRoundingLineDto> Lines { get; set; } = new();
}

/// <summary>
/// 采购申请金额计算明细入参
/// </summary>
public class TaktPurchaseRequestRoundingLineDto
{
    /// <summary>
    /// 申请数量
    /// </summary>
    public decimal RequestQuantity { get; set; }

    /// <summary>
    /// 价格单位。小于等于 0 时按 1
    /// </summary>
    public int PurchasePerUnit { get; set; } = 1000;

    /// <summary>
    /// 请购单价
    /// </summary>
    public decimal PurchaseRequestUnitPrice { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）。作废行不计入表头合计
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 采购申请金额计算结果
/// </summary>
public class TaktPurchaseRequestRoundingResultDto
{
    /// <summary>
    /// 申请总数量（未作废明细合计，小数 4 位）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 申请总金额（未作废明细请购金额合计，小数 2 位）
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// 税费总金额（未作废明细税费合计，小数 2 位）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 明细金额，顺序与入参一致
    /// </summary>
    public List<TaktPurchaseRequestRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 采购申请明细金额
/// </summary>
public class TaktPurchaseRequestRoundingLineResultDto
{
    /// <summary>
    /// 未税金额（申请数量 × 请购单价 / 价格单位，小数 5 位）
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费（未税金额 × 税码百分比，小数 5 位）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 含税金额（未税金额 + 税费，小数 5 位）
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 请购金额（等于未税金额，小数 5 位）
    /// </summary>
    public decimal RequestAmount { get; set; }
}

/// <summary>
/// 采购询价金额计算入参
/// </summary>
public class TaktPurchaseInquiryRoundingRequestDto
{
    /// <summary>
    /// 税码（字典 accounting_tax_code）。为空时按采购询价主键读取主表税码
    /// </summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购询价主键。税码为空时用于读取主表税码
    /// </summary>
    public string? PurchaseInquiryHeaderId { get; set; }

    /// <summary>
    /// 明细
    /// </summary>
    public List<TaktPurchaseInquiryRoundingLineDto> Lines { get; set; } = new();
}

/// <summary>
/// 采购询价金额计算明细入参
/// </summary>
public class TaktPurchaseInquiryRoundingLineDto
{
    /// <summary>
    /// 询价数量
    /// </summary>
    public decimal InquiryQuantity { get; set; }

    /// <summary>
    /// 价格单位。小于等于 0 时按 1
    /// </summary>
    public int PurchasePerUnit { get; set; } = 1000;

    /// <summary>
    /// 报价单价
    /// </summary>
    public decimal QuotedUnitPrice { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）。作废行不计入表头合计
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 采购询价金额计算结果
/// </summary>
public class TaktPurchaseInquiryRoundingResultDto
{
    /// <summary>
    /// 询价总数量（未作废明细合计，小数 4 位）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 询价总金额（未作废明细询价金额合计，小数 2 位）
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// 税费总金额（未作废明细税费合计，小数 2 位）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 明细金额，顺序与入参一致
    /// </summary>
    public List<TaktPurchaseInquiryRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 采购询价明细金额
/// </summary>
public class TaktPurchaseInquiryRoundingLineResultDto
{
    /// <summary>
    /// 未税金额（询价数量 × 报价单价 / 价格单位，小数 5 位）
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费（未税金额 × 税码百分比，小数 5 位）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 含税金额（未税金额 + 税费，小数 5 位）
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 询价金额（等于未税金额，小数 5 位）
    /// </summary>
    public decimal InquiryAmount { get; set; }
}

/// <summary>
/// 采购订单金额计算入参
/// </summary>
public class TaktPurchaseOrderRoundingRequestDto
{
    /// <summary>
    /// 税码（字典 accounting_tax_code）。为空时按采购订单主键读取主表税码
    /// </summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单主键。税码为空时用于读取主表税码
    /// </summary>
    public string? PurchaseOrderHeaderId { get; set; }

    /// <summary>
    /// 明细
    /// </summary>
    public List<TaktPurchaseOrderRoundingLineDto> Lines { get; set; } = new();
}

/// <summary>
/// 采购订单金额计算明细入参
/// </summary>
public class TaktPurchaseOrderRoundingLineDto
{
    /// <summary>
    /// 订购数量
    /// </summary>
    public decimal OrderQuantity { get; set; }

    /// <summary>
    /// 价格单位。小于等于 0 时按 1
    /// </summary>
    public int PurchasePerUnit { get; set; } = 1000;

    /// <summary>
    /// 采购单价
    /// </summary>
    public decimal PurchaseUnitPrice { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）。作废行不计入表头合计
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 采购订单金额计算结果
/// </summary>
public class TaktPurchaseOrderRoundingResultDto
{
    /// <summary>
    /// 订单总数量（未作废明细订购数量合计，小数 4 位）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 订单总金额（未作废明细采购金额合计，小数 2 位）
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// 税费总金额（未作废明细税费合计，小数 2 位）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 实付金额（订单总金额 + 税费总金额，小数 2 位）
    /// </summary>
    public decimal ActualAmount { get; set; }

    /// <summary>
    /// 明细金额，顺序与入参一致
    /// </summary>
    public List<TaktPurchaseOrderRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 采购订单明细金额
/// </summary>
public class TaktPurchaseOrderRoundingLineResultDto
{
    /// <summary>
    /// 未税金额（订购数量 × 采购单价 / 价格单位，小数 5 位）
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费（未税金额 × 税码百分比，小数 5 位）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 含税金额（未税金额 + 税费，小数 5 位）
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 采购金额（等于未税金额，小数 5 位）
    /// </summary>
    public decimal PurchaseAmount { get; set; }
}
