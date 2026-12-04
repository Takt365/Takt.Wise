// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesRoundingService.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：销售舍入服务。合并销售订单、销售报价的税码舍入
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Services;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售舍入服务。百分比取字典 accounting_tax_code 的 ExtValue。
/// </summary>
public class TaktSalesRoundingService : TaktServiceBase, ITaktSalesRoundingService
{
    private readonly ITaktTenantRepository<TaktDictLine> _dictLineRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderHeader> _salesOrderHeaderRepository;
    private readonly ITaktApprovalRepository<TaktSalesQuotationHeader> _salesQuotationRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dictLineRepository">字典数据仓储</param>
    /// <param name="salesOrderHeaderRepository">销售订单仓储</param>
    /// <param name="salesQuotationRepository">销售报价仓储</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesRoundingService(
        ITaktTenantRepository<TaktDictLine> dictLineRepository,
        ITaktCompanyRepository<TaktSalesOrderHeader> salesOrderHeaderRepository,
        ITaktApprovalRepository<TaktSalesQuotationHeader> salesQuotationRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _dictLineRepository = dictLineRepository;
        _salesOrderHeaderRepository = salesOrderHeaderRepository;
        _salesQuotationRepository = salesQuotationRepository;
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
    /// 按税码计算销售订单表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码与明细数量、单价、价格单位</param>
    /// <returns>计算结果</returns>
    /// <exception cref="ArgumentNullException">dto 为空</exception>
    /// <exception cref="TaktBusinessException">税码为空、订单不存在或未配置税率</exception>
    public async Task<TaktSalesOrderRoundingResultDto> CalculateSalesOrderRoundingAsync(TaktSalesOrderRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var taxCode = (dto.TaxCode ?? string.Empty).Trim();
        if (taxCode.Length == 0 && long.TryParse(dto.SalesOrderHeaderId, out var headerId) && headerId > 0)
        {
            var header = await _salesOrderHeaderRepository.GetByIdAsync(headerId);
            if (header == null)
            {
                throw new TaktBusinessException("销售订单不存在");
            }
            taxCode = header.TaxCode;
        }
        var ratePercent = await ResolveRatePercentAsync(taxCode);
        return CalculateSalesOrder(ratePercent, dto.Lines);
    }

    /// <summary>
    /// 按税码计算销售报价表头合计与明细金额
    /// </summary>
    /// <param name="dto">税码、主表折扣与明细数量、单价、折扣</param>
    /// <returns>计算结果</returns>
    /// <exception cref="ArgumentNullException">dto 为空</exception>
    /// <exception cref="TaktBusinessException">税码为空、报价不存在或未配置税率</exception>
    public async Task<TaktSalesQuotationRoundingResultDto> CalculateSalesQuotationRoundingAsync(TaktSalesQuotationRoundingRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var taxCode = (dto.TaxCode ?? string.Empty).Trim();
        if (taxCode.Length == 0 && long.TryParse(dto.SalesQuotationHeaderId, out var headerId) && headerId > 0)
        {
            var header = await _salesQuotationRepository.GetByIdAsync(headerId);
            if (header == null)
            {
                throw new TaktBusinessException("销售报价不存在");
            }
            taxCode = header.TaxCode;
        }
        var ratePercent = await ResolveRatePercentAsync(taxCode);
        return CalculateSalesQuotation(ratePercent, dto.DiscountAmount, dto.Lines);
    }

    /// <summary>
    /// 校验销售订单税码。总数量、总金额、税费总金额由明细回填，此处先清零。
    /// </summary>
    /// <param name="header">销售订单</param>
    /// <returns>任务</returns>
    /// <exception cref="ArgumentNullException">header 为空</exception>
    public async Task ApplySalesHeaderAsync(TaktSalesOrderHeader header)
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
    /// 回填销售订单行的未税金额、税费、含税金额、销售金额。
    /// </summary>
    /// <param name="line">销售订单行</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <exception cref="ArgumentNullException">line 为空</exception>
    public void ApplySalesLine(TaktSalesOrderLine line, int ratePercent)
    {
        ArgumentNullException.ThrowIfNull(line);
        var amounts = CalculateSalesOrderLineAmounts(line.OrderQuantity, line.SalesPerUnit, line.SalesUnitPrice, ratePercent);
        line.UntaxedAmount = amounts.UntaxedAmount;
        line.TaxAmount = amounts.TaxAmount;
        line.TaxIncludedAmount = amounts.TaxIncludedAmount;
        line.SalesAmount = amounts.SalesAmount;
    }

    /// <summary>
    /// 按未作废明细回填订单总数量、订单总金额、税费总金额、实付金额。实付金额 = 订单总金额 + 税费总金额。
    /// </summary>
    /// <param name="header">销售订单</param>
    /// <param name="lines">明细，含已作废行</param>
    /// <exception cref="ArgumentNullException">header 或 lines 为空</exception>
    public void ApplySalesOrderHeader(TaktSalesOrderHeader header, IEnumerable<TaktSalesOrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(lines);
        var active = lines.Where(x => x.IsObsolete == 0).ToList();
        header.TotalQuantity = decimal.Round(active.Sum(x => x.OrderQuantity), 4, MidpointRounding.AwayFromZero);
        header.TotalAmount = decimal.Round(active.Sum(x => x.SalesAmount), 2, MidpointRounding.AwayFromZero);
        header.TaxAmount = TaktOrderTaxHelper.Sum(active.Select(x => x.TaxAmount));
        header.ActualAmount = decimal.Round(header.TotalAmount + header.TaxAmount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 按税码百分比计算表头合计与每行金额。
    /// </summary>
    /// <param name="ratePercent">税码百分比</param>
    /// <param name="lines">明细</param>
    /// <returns>计算结果</returns>
    private TaktSalesOrderRoundingResultDto CalculateSalesOrder(int ratePercent, IReadOnlyList<TaktSalesOrderRoundingLineDto>? lines)
    {
        var source = lines ?? Array.Empty<TaktSalesOrderRoundingLineDto>();
        var resultLines = new List<TaktSalesOrderRoundingLineResultDto>(source.Count);
        decimal quantity = 0;
        decimal amount = 0;
        decimal tax = 0;
        foreach (var line in source)
        {
            var amounts = CalculateSalesOrderLineAmounts(line.OrderQuantity, line.SalesPerUnit, line.SalesUnitPrice, ratePercent);
            resultLines.Add(amounts);
            if (line.IsObsolete != 0)
            {
                continue;
            }
            quantity += line.OrderQuantity;
            amount += amounts.SalesAmount;
            tax += amounts.TaxAmount;
        }
        return new TaktSalesOrderRoundingResultDto
        {
            TotalQuantity = decimal.Round(quantity, 4, MidpointRounding.AwayFromZero),
            TotalAmount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            TaxAmount = decimal.Round(tax, 2, MidpointRounding.AwayFromZero),
            ActualAmount = decimal.Round(decimal.Round(amount, 2, MidpointRounding.AwayFromZero) + decimal.Round(tax, 2, MidpointRounding.AwayFromZero), 2, MidpointRounding.AwayFromZero),
            Lines = resultLines,
        };
    }

    /// <summary>
    /// 计算一行未税、税费、含税与销售金额。
    /// </summary>
    /// <param name="quantity">订购数量</param>
    /// <param name="perUnit">价格单位</param>
    /// <param name="unitPrice">销售单价</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <returns>明细金额</returns>
    private static TaktSalesOrderRoundingLineResultDto CalculateSalesOrderLineAmounts(decimal quantity, int perUnit, decimal unitPrice, int ratePercent)
    {
        var divisor = perUnit <= 0 ? 1m : perUnit;
        var untaxed = decimal.Round(quantity * unitPrice / divisor, 5, MidpointRounding.AwayFromZero);
        var tax = TaktOrderTaxHelper.Calculate(untaxed, ratePercent, 5);
        return new TaktSalesOrderRoundingLineResultDto
        {
            UntaxedAmount = untaxed,
            TaxAmount = tax,
            TaxIncludedAmount = decimal.Round(untaxed + tax, 5, MidpointRounding.AwayFromZero),
            SalesAmount = untaxed,
        };
    }

    /// <summary>
    /// 回填销售报价行的折扣、未税、税费、含税和三套报价金额。
    /// </summary>
    /// <param name="line">销售报价成品行</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <exception cref="ArgumentNullException">line 为空</exception>
    public void ApplySalesQuotationLine(TaktSalesQuotationProduct line, int ratePercent)
    {
        ArgumentNullException.ThrowIfNull(line);
        var amounts = CalculateSalesQuotationLineAmounts(
            line.QuotationQuantity,
            line.SalesPerUnit,
            line.QuotationUnitPrice,
            line.QuotationUnitPriceMoving,
            line.QuotationUnitPriceStandard,
            line.QuotationUnitPricePurchase,
            line.DiscountRate,
            line.DiscountAmount,
            ratePercent);
        line.DiscountAmount = amounts.DiscountAmount;
        line.UntaxedAmount = amounts.UntaxedAmount;
        line.TaxAmount = amounts.TaxAmount;
        line.TaxIncludedAmount = amounts.TaxIncludedAmount;
        line.QuotationAmountMoving = amounts.QuotationAmountMoving;
        line.QuotationAmountStandard = amounts.QuotationAmountStandard;
        line.QuotationAmountPurchase = amounts.QuotationAmountPurchase;
    }

    /// <summary>
    /// 按未作废明细回填报价总数量、税费总金额和三套报价总金额、实付金额。
    /// </summary>
    /// <param name="header">销售报价</param>
    /// <param name="lines">明细，含已作废行</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <exception cref="ArgumentNullException">header 或 lines 为空</exception>
    public void ApplySalesQuotationHeader(TaktSalesQuotationHeader header, IEnumerable<TaktSalesQuotationProduct> lines, int ratePercent)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(lines);
        var active = lines.Where(x => x.IsObsolete == 0).ToList();
        header.TotalQuantity = decimal.Round(active.Sum(x => x.QuotationQuantity), 4, MidpointRounding.AwayFromZero);
        header.TaxAmount = TaktOrderTaxHelper.Sum(active.Select(x => x.TaxAmount));
        FillBasis(active, header.DiscountAmount, ratePercent, line => line.QuotationUnitPriceMoving, out var totalMoving, out var actualMoving);
        header.TotalAmountMoving = totalMoving;
        header.ActualAmountMoving = actualMoving;
        FillBasis(active, header.DiscountAmount, ratePercent, line => line.QuotationUnitPriceStandard, out var totalStandard, out var actualStandard);
        header.TotalAmountStandard = totalStandard;
        header.ActualAmountStandard = actualStandard;
        FillBasis(active, header.DiscountAmount, ratePercent, line => line.QuotationUnitPricePurchase, out var totalPurchase, out var actualPurchase);
        header.TotalAmountPurchase = totalPurchase;
        header.ActualAmountPurchase = actualPurchase;
    }

    /// <summary>
    /// 按税码百分比计算表头合计与每行金额。
    /// </summary>
    /// <param name="ratePercent">税码百分比</param>
    /// <param name="headerDiscountAmount">主表折扣金额</param>
    /// <param name="lines">明细</param>
    /// <returns>计算结果</returns>
    private TaktSalesQuotationRoundingResultDto CalculateSalesQuotation(int ratePercent, decimal headerDiscountAmount, IReadOnlyList<TaktSalesQuotationRoundingLineDto>? lines)
    {
        var source = lines ?? Array.Empty<TaktSalesQuotationRoundingLineDto>();
        var resultLines = new List<TaktSalesQuotationRoundingLineResultDto>(source.Count);
        var active = new List<TaktSalesQuotationRoundingLineDto>();
        decimal quantity = 0;
        decimal tax = 0;
        foreach (var line in source)
        {
            var amounts = CalculateSalesQuotationLineAmounts(
                line.QuotationQuantity,
                line.SalesPerUnit,
                line.QuotationUnitPrice,
                line.QuotationUnitPriceMoving,
                line.QuotationUnitPriceStandard,
                line.QuotationUnitPricePurchase,
                line.DiscountRate,
                line.DiscountAmount,
                ratePercent);
            resultLines.Add(amounts);
            if (line.IsObsolete != 0)
            {
                continue;
            }
            active.Add(line);
            quantity += line.QuotationQuantity;
            tax += amounts.TaxAmount;
        }
        FillBasis(active, headerDiscountAmount, ratePercent, line => line.QuotationUnitPriceMoving, out var totalMoving, out var actualMoving);
        FillBasis(active, headerDiscountAmount, ratePercent, line => line.QuotationUnitPriceStandard, out var totalStandard, out var actualStandard);
        FillBasis(active, headerDiscountAmount, ratePercent, line => line.QuotationUnitPricePurchase, out var totalPurchase, out var actualPurchase);
        return new TaktSalesQuotationRoundingResultDto
        {
            TotalQuantity = decimal.Round(quantity, 4, MidpointRounding.AwayFromZero),
            TaxAmount = decimal.Round(tax, 2, MidpointRounding.AwayFromZero),
            TotalAmountMoving = totalMoving,
            ActualAmountMoving = actualMoving,
            TotalAmountStandard = totalStandard,
            ActualAmountStandard = actualStandard,
            TotalAmountPurchase = totalPurchase,
            ActualAmountPurchase = actualPurchase,
            Lines = resultLines,
        };
    }

    /// <summary>
    /// 计算一行折扣、未税、税费、含税和三套报价金额。
    /// </summary>
    private static TaktSalesQuotationRoundingLineResultDto CalculateSalesQuotationLineAmounts(
        decimal quantity,
        int perUnit,
        decimal unitPrice,
        decimal movingPrice,
        decimal standardPrice,
        decimal purchasePrice,
        decimal discountRate,
        decimal discountAmount,
        int ratePercent)
    {
        var divisor = perUnit <= 0 ? 1m : perUnit;
        var gross = quantity * unitPrice / divisor;
        var discount = discountRate > 0
            ? decimal.Round(gross * discountRate / 100m, 5, MidpointRounding.AwayFromZero)
            : discountAmount;
        var untaxed = decimal.Round(gross - discount, 5, MidpointRounding.AwayFromZero);
        var tax = TaktOrderTaxHelper.Calculate(untaxed, ratePercent, 5);
        return new TaktSalesQuotationRoundingLineResultDto
        {
            DiscountAmount = discount,
            UntaxedAmount = untaxed,
            TaxAmount = tax,
            TaxIncludedAmount = decimal.Round(untaxed + tax, 5, MidpointRounding.AwayFromZero),
            QuotationAmountMoving = UntaxedFromPrice(quantity, divisor, movingPrice, discountRate, discountAmount),
            QuotationAmountStandard = UntaxedFromPrice(quantity, divisor, standardPrice, discountRate, discountAmount),
            QuotationAmountPurchase = UntaxedFromPrice(quantity, divisor, purchasePrice, discountRate, discountAmount),
        };
    }

    /// <summary>
    /// 按指定单价和同一套行折扣折成未税金额。
    /// </summary>
    private static decimal UntaxedFromPrice(decimal quantity, decimal divisor, decimal unitPrice, decimal discountRate, decimal discountAmount)
    {
        var gross = quantity * unitPrice / divisor;
        var discount = discountRate > 0
            ? decimal.Round(gross * discountRate / 100m, 5, MidpointRounding.AwayFromZero)
            : discountAmount;
        return decimal.Round(gross - discount, 5, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 汇总一套单价的总金额与实付金额。
    /// </summary>
    private static void FillBasis<T>(
        IReadOnlyList<T> lines,
        decimal headerDiscountAmount,
        int ratePercent,
        Func<T, decimal> unitPrice,
        out decimal totalAmount,
        out decimal actualAmount)
    {
        decimal untaxed = 0m;
        foreach (var line in lines)
        {
            untaxed += UntaxedOf(line, unitPrice(line));
        }
        totalAmount = decimal.Round(untaxed, 2, MidpointRounding.AwayFromZero);
        var taxAmount = decimal.Round(totalAmount * ratePercent / 100m, 2, MidpointRounding.AwayFromZero);
        actualAmount = decimal.Round(totalAmount - headerDiscountAmount + taxAmount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 从成品行或计算入参读取数量、价格单位和折扣，按指定单价折未税。
    /// </summary>
    private static decimal UntaxedOf<T>(T line, decimal unitPrice)
    {
        decimal quantity;
        int perUnit;
        decimal discountRate;
        decimal discountAmount;
        if (line is TaktSalesQuotationProduct product)
        {
            quantity = product.QuotationQuantity;
            perUnit = product.SalesPerUnit;
            discountRate = product.DiscountRate;
            discountAmount = product.DiscountAmount;
        }
        else if (line is TaktSalesQuotationRoundingLineDto dto)
        {
            quantity = dto.QuotationQuantity;
            perUnit = dto.SalesPerUnit;
            discountRate = dto.DiscountRate;
            discountAmount = dto.DiscountAmount;
        }
        else
        {
            throw new ArgumentException("不支持的报价行类型", nameof(line));
        }
        var divisor = perUnit <= 0 ? 1m : perUnit;
        return UntaxedFromPrice(quantity, divisor, unitPrice, discountRate, discountAmount);
    }
}

/// <summary>
/// 销售订单金额计算入参
/// </summary>
public class TaktSalesOrderRoundingRequestDto
{
    /// <summary>
    /// 税码（字典 accounting_tax_code）。为空时按销售订单主键读取主表税码
    /// </summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售订单主键。税码为空时用于读取主表税码
    /// </summary>
    public string? SalesOrderHeaderId { get; set; }

    /// <summary>
    /// 明细
    /// </summary>
    public List<TaktSalesOrderRoundingLineDto> Lines { get; set; } = new();
}

/// <summary>
/// 销售订单金额计算明细入参
/// </summary>
public class TaktSalesOrderRoundingLineDto
{
    /// <summary>
    /// 订购数量
    /// </summary>
    public decimal OrderQuantity { get; set; }

    /// <summary>
    /// 价格单位。小于等于 0 时按 1
    /// </summary>
    public int SalesPerUnit { get; set; } = 1000;

    /// <summary>
    /// 销售单价
    /// </summary>
    public decimal SalesUnitPrice { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）。作废行不计入表头合计
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 销售订单金额计算结果
/// </summary>
public class TaktSalesOrderRoundingResultDto
{
    /// <summary>
    /// 订单总数量（未作废明细订购数量合计，小数 4 位）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 订单总金额（未作废明细销售金额合计，小数 2 位）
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
    public List<TaktSalesOrderRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 销售订单明细金额
/// </summary>
public class TaktSalesOrderRoundingLineResultDto
{
    /// <summary>
    /// 未税金额（订购数量 × 销售单价 / 价格单位，小数 5 位）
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
    /// 销售金额（等于未税金额，小数 5 位）
    /// </summary>
    public decimal SalesAmount { get; set; }
}

/// <summary>
/// 销售报价金额计算入参
/// </summary>
public class TaktSalesQuotationRoundingRequestDto
{
    /// <summary>
    /// 税码（字典 accounting_tax_code）。为空时按销售报价主键读取主表税码
    /// </summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售报价主键。税码为空时用于读取主表税码
    /// </summary>
    public string? SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 主表折扣金额。三套实付金额 = 该套总金额 − 该折扣 + 该套税费
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 明细
    /// </summary>
    public List<TaktSalesQuotationRoundingLineDto> Lines { get; set; } = new();
}

/// <summary>
/// 销售报价金额计算明细入参
/// </summary>
public class TaktSalesQuotationRoundingLineDto
{
    /// <summary>
    /// 报价数量
    /// </summary>
    public decimal QuotationQuantity { get; set; }

    /// <summary>
    /// 价格单位。小于等于 0 时按 1
    /// </summary>
    public int SalesPerUnit { get; set; } = 1000;

    /// <summary>
    /// 报价单价
    /// </summary>
    public decimal QuotationUnitPrice { get; set; }

    /// <summary>
    /// 移动报价单价
    /// </summary>
    public decimal QuotationUnitPriceMoving { get; set; }

    /// <summary>
    /// 标准报价单价
    /// </summary>
    public decimal QuotationUnitPriceStandard { get; set; }

    /// <summary>
    /// 采购报价单价
    /// </summary>
    public decimal QuotationUnitPricePurchase { get; set; }

    /// <summary>
    /// 折扣率。大于 0 时按毛额百分比计折扣，否则使用折扣金额
    /// </summary>
    public decimal DiscountRate { get; set; }

    /// <summary>
    /// 折扣金额。折扣率小于等于 0 时使用
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是）。作废行不计入表头合计
    /// </summary>
    public int IsObsolete { get; set; }
}

/// <summary>
/// 销售报价金额计算结果
/// </summary>
public class TaktSalesQuotationRoundingResultDto
{
    /// <summary>
    /// 报价总数量（未作废明细合计，小数 4 位）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 税费总金额（未作废明细税费合计，小数 2 位）
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 移动报价总金额
    /// </summary>
    public decimal TotalAmountMoving { get; set; }

    /// <summary>
    /// 移动报价实付金额
    /// </summary>
    public decimal ActualAmountMoving { get; set; }

    /// <summary>
    /// 标准报价总金额
    /// </summary>
    public decimal TotalAmountStandard { get; set; }

    /// <summary>
    /// 标准报价实付金额
    /// </summary>
    public decimal ActualAmountStandard { get; set; }

    /// <summary>
    /// 采购报价总金额
    /// </summary>
    public decimal TotalAmountPurchase { get; set; }

    /// <summary>
    /// 采购报价实付金额
    /// </summary>
    public decimal ActualAmountPurchase { get; set; }

    /// <summary>
    /// 明细金额，顺序与入参一致
    /// </summary>
    public List<TaktSalesQuotationRoundingLineResultDto> Lines { get; set; } = new();
}

/// <summary>
/// 销售报价明细金额
/// </summary>
public class TaktSalesQuotationRoundingLineResultDto
{
    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 未税金额（报价数量 × 报价单价 / 价格单位 − 行折扣，小数 5 位）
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
    /// 移动报价金额
    /// </summary>
    public decimal QuotationAmountMoving { get; set; }

    /// <summary>
    /// 标准报价金额
    /// </summary>
    public decimal QuotationAmountStandard { get; set; }

    /// <summary>
    /// 采购报价金额
    /// </summary>
    public decimal QuotationAmountPurchase { get; set; }
}
