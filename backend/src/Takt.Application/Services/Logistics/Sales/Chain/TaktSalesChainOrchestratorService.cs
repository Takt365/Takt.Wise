// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales.Chain
// 文件名称：TaktSalesChainOrchestratorService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：销售履约编排（SO→601 发货、POD、开票、应收、核销）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Accounting.Financial;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Application.Services.Accounting.Financial;
using Takt.Application.Services.Logistics.Materials;
using Takt.Application.Services.Logistics.Quality.Operation.Chain;
using Takt.Application.Services.Logistics.Sales;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Sales.Chain;

/// <summary>
/// 销售履约编排服务。
/// 计划段（MDS/MPS/MRP→PR/MO）本阶段不做新运算引擎；MRP 采购计划→现有 PR/PO 链、计划订单→现有生产工单页。
/// </summary>
public class TaktSalesChainOrchestratorService : TaktServiceBase, ITaktSalesChainOrchestrator
{
    private const string MovementTypeGoodsIssue = "601";
    private const decimal QtyTolerance = 0.00001m;
    private const int DeliveryStatusFullyDelivered = 2;
    private const int DeliveryStatusPartial = 1;

    private readonly ITaktCompanyRepository<TaktSalesOrderHeader> _salesOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderLine> _salesOrderLineRepository;
    private readonly ITaktCompanyRepository<TaktMaterialDocumentHeader> _materialDocumentHeaderRepository;
    private readonly ITaktCompanyRepository<TaktMaterialDocumentLine> _materialDocumentLineRepository;
    private readonly ITaktCompanyRepository<TaktSalesBillingHeader> _salesBillingHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesBillingLine> _salesBillingLineRepository;
    private readonly ITaktCompanyRepository<TaktReceivableVoucherHeader> _receivableVoucherHeaderRepository;
    private readonly ITaktCompanyRepository<TaktReceivableVoucherLine> _receivableVoucherLineRepository;
    private readonly ITaktMaterialDocumentHeaderService _materialDocumentHeaderService;
    private readonly ITaktSalesBillingHeaderService _salesBillingHeaderService;
    private readonly ITaktReceivableVoucherHeaderService _receivableVoucherHeaderService;
    private readonly ITaktQualityChainOrchestrator _qualityChainOrchestrator;

    /// <summary>
    /// 初始化销售履约编排服务
    /// </summary>
    public TaktSalesChainOrchestratorService(
        ITaktCompanyRepository<TaktSalesOrderHeader> salesOrderHeaderRepository,
        ITaktCompanyRepository<TaktSalesOrderLine> salesOrderLineRepository,
        ITaktCompanyRepository<TaktMaterialDocumentHeader> materialDocumentHeaderRepository,
        ITaktCompanyRepository<TaktMaterialDocumentLine> materialDocumentLineRepository,
        ITaktCompanyRepository<TaktSalesBillingHeader> salesBillingHeaderRepository,
        ITaktCompanyRepository<TaktSalesBillingLine> salesBillingLineRepository,
        ITaktCompanyRepository<TaktReceivableVoucherHeader> receivableVoucherHeaderRepository,
        ITaktCompanyRepository<TaktReceivableVoucherLine> receivableVoucherLineRepository,
        ITaktMaterialDocumentHeaderService materialDocumentHeaderService,
        ITaktSalesBillingHeaderService salesBillingHeaderService,
        ITaktReceivableVoucherHeaderService receivableVoucherHeaderService,
        ITaktQualityChainOrchestrator qualityChainOrchestrator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesOrderHeaderRepository = salesOrderHeaderRepository;
        _salesOrderLineRepository = salesOrderLineRepository;
        _materialDocumentHeaderRepository = materialDocumentHeaderRepository;
        _materialDocumentLineRepository = materialDocumentLineRepository;
        _salesBillingHeaderRepository = salesBillingHeaderRepository;
        _salesBillingLineRepository = salesBillingLineRepository;
        _receivableVoucherHeaderRepository = receivableVoucherHeaderRepository;
        _receivableVoucherLineRepository = receivableVoucherLineRepository;
        _materialDocumentHeaderService = materialDocumentHeaderService;
        _salesBillingHeaderService = salesBillingHeaderService;
        _receivableVoucherHeaderService = receivableVoucherHeaderService;
        _qualityChainOrchestrator = qualityChainOrchestrator;
    }

    /// <summary>
    /// 按销售订单生成物料凭证（移动类型 601）；关联 SO 写入 ReferenceDocument*
    /// </summary>
    /// <param name="request">发货请求</param>
    /// <returns>物料凭证结果</returns>
    public async Task<TaktDeliveryResultDto> PostDeliveryFromSalesOrderAsync(TaktDeliveryFromSalesOrderRequestDto request)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(request);
        if (request.SalesOrderHeaderId <= 0)
        {
            throw new TaktBusinessException("销售订单主键无效");
        }
        var so = await _salesOrderHeaderRepository.GetByIdAsync(request.SalesOrderHeaderId);
        if (so == null || so.TenantCode != CurrentTenantCode || so.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售订单不存在");
        }
        var soLines = await _salesOrderLineRepository.GetListAsync(x => x.SalesOrderHeaderId == so.Id);
        if (soLines.Count == 0)
        {
            throw new TaktBusinessException("销售订单无明细，无法发货");
        }
        var deliveryLines = new List<(TaktSalesOrderLine SoLine, decimal Qty)>();
        if (request.Lines is { Count: > 0 })
        {
            foreach (var reqLine in request.Lines)
            {
                var soLine = soLines.FirstOrDefault(x => x.LineNumber == reqLine.LineNumber);
                if (soLine == null)
                {
                    throw new TaktBusinessException($"销售订单行 {reqLine.LineNumber} 不存在");
                }
                if (reqLine.Quantity <= 0)
                {
                    throw new TaktBusinessException($"销售订单行 {reqLine.LineNumber} 发货数量必须大于 0");
                }
                var open = soLine.OrderQuantity - soLine.ShippedQuantity;
                if (reqLine.Quantity > open + QtyTolerance)
                {
                    throw new TaktBusinessException($"销售订单行 {reqLine.LineNumber} 超发：未发 {open}，本次 {reqLine.Quantity}");
                }
                deliveryLines.Add((soLine, reqLine.Quantity));
            }
        }
        else
        {
            foreach (var soLine in soLines.OrderBy(x => x.LineNumber))
            {
                var open = soLine.OrderQuantity - soLine.ShippedQuantity;
                if (open > QtyTolerance)
                {
                    deliveryLines.Add((soLine, open));
                }
            }
        }
        if (deliveryLines.Count == 0)
        {
            throw new TaktBusinessException("无可发货数量（已全部发货或数量为 0）");
        }
        var year = DateTime.Now.Year.ToString();
        var docCode = await AllocateMaterialDocumentCodeAsync(year);
        var soRef = so.SalesOrderCode.Length <= 10 ? so.SalesOrderCode : so.SalesOrderCode[..10];
        var lineNumber = 0;
        var createLines = new List<TaktMaterialDocumentLineCreateDto>();
        foreach (var (soLine, qty) in deliveryLines)
        {
            lineNumber = checked(lineNumber + 10);
            var amount = Math.Round(qty * soLine.SalesUnitPrice, 2, MidpointRounding.AwayFromZero);
            createLines.Add(new TaktMaterialDocumentLineCreateDto
            {
                MaterialDocumentCode = docCode,
                LineNumber = lineNumber,
                MovementType = MovementTypeGoodsIssue,
                MaterialCode = soLine.MaterialCode,
                CustomerCode = so.CustomerCode,
                DebitCreditIndicator = "H",
                CurrencyCode = so.CurrencyCode,
                LocalCurrencyAmount = amount,
                AlternativeAmount = amount,
                Quantity = qty,
                EntryQuantity = qty,
                BaseUnit = soLine.SalesUnit,
                EntryUnit = soLine.SalesUnit,
                ReferenceDocumentYear = year,
                ReferenceDocumentCode = soRef,
                ReferenceDocumentItem = soLine.LineNumber,
                PlantCode = so.PlantCode,
                CompanyCode = so.CompanyCode,
                TenantCode = so.TenantCode,
                CultureCode = so.CultureCode
            });
        }
        var createDto = new TaktMaterialDocumentHeaderCreateDto
        {
            TenantCode = so.TenantCode,
            CompanyCode = so.CompanyCode,
            CultureCode = so.CultureCode,
            PlantCode = so.PlantCode,
            MaterialDocumentCode = docCode,
            MaterialDocumentYear = year,
            DocumentDate = DateTime.Now.Date,
            PostingDate = DateTime.Now.Date,
            ReferenceCode = so.SalesOrderCode.Length <= 16 ? so.SalesOrderCode : so.SalesOrderCode[..16],
            HeaderText = $"GI SO {soRef}",
            DeliveryCode = soRef,
            PostedBy = string.IsNullOrWhiteSpace(CurrentUserName)
                ? null
                : (CurrentUserName!.Length <= 6 ? CurrentUserName : CurrentUserName[..6]),
            Lines = createLines,
            Remark = $"Goods issue from SO {so.SalesOrderCode}"
        };
        var matDoc = await _materialDocumentHeaderService.CreateMaterialDocumentHeaderAsync(createDto);
        foreach (var (soLine, qty) in deliveryLines)
        {
            var amount = Math.Round(qty * soLine.SalesUnitPrice, 2, MidpointRounding.AwayFromZero);
            soLine.ShippedQuantity += qty;
            soLine.ShippedAmount += amount;
            await _salesOrderLineRepository.UpdateAsync(soLine);
        }
        var refreshed = await _salesOrderLineRepository.GetListAsync(x => x.SalesOrderHeaderId == so.Id);
        so.DeliveryStatus = refreshed.All(x => x.ShippedQuantity + QtyTolerance >= x.OrderQuantity)
            ? DeliveryStatusFullyDelivered
            : DeliveryStatusPartial;
        await _salesOrderHeaderRepository.UpdateAsync(so);
        // FQC 必须有：发货后自动确保（已存在则复用）
        var fqcResult = await _qualityChainOrchestrator.CreateFqcFromSalesOrderAsync(so.Id);
        return new TaktDeliveryResultDto
        {
            MaterialDocument = matDoc,
            FqcOrder = fqcResult.FqcOrder
        };
    }

    /// <summary>
    /// POD 签收：更新销售订单 DeliveryStatus=2（全部交货）
    /// </summary>
    /// <param name="request">签收请求</param>
    /// <returns>异步任务</returns>
    public async Task ConfirmProofOfDeliveryAsync(TaktProofOfDeliveryRequestDto request)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(request);
        TaktSalesOrderHeader? so = null;
        if (request.SalesOrderHeaderId is > 0)
        {
            so = await _salesOrderHeaderRepository.GetByIdAsync(request.SalesOrderHeaderId.Value);
        }
        else if (request.MaterialDocumentHeaderId is > 0)
        {
            var matDoc = await _materialDocumentHeaderRepository.GetByIdAsync(request.MaterialDocumentHeaderId.Value);
            if (matDoc == null || matDoc.TenantCode != CurrentTenantCode || matDoc.CompanyCode != CurrentCompanyCode)
            {
                throw new TaktBusinessException("物料凭证不存在");
            }
            var lines = await _materialDocumentLineRepository.GetListAsync(x => x.MaterialDocumentHeaderId == matDoc.Id);
            var soCode = lines
                .Select(x => x.ReferenceDocumentCode)
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
                ?? matDoc.ReferenceCode
                ?? matDoc.DeliveryCode;
            if (string.IsNullOrWhiteSpace(soCode))
            {
                throw new TaktBusinessException("物料凭证未关联销售订单");
            }
            var soList = await _salesOrderHeaderRepository.GetListAsync(
                x => x.SalesOrderCode.StartsWith(soCode)
                     && x.TenantCode == CurrentTenantCode
                     && x.CompanyCode == CurrentCompanyCode);
            so = soList.FirstOrDefault(x => x.SalesOrderCode == soCode)
                ?? soList.FirstOrDefault(x => x.SalesOrderCode.StartsWith(soCode));
            matDoc.Remark = string.IsNullOrWhiteSpace(matDoc.Remark)
                ? "POD confirmed"
                : $"{matDoc.Remark}; POD confirmed";
            if (matDoc.Remark.Length > 500)
            {
                matDoc.Remark = matDoc.Remark[..500];
            }
            await _materialDocumentHeaderRepository.UpdateAsync(matDoc);
        }
        if (so == null || so.TenantCode != CurrentTenantCode || so.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售订单不存在");
        }
        so.DeliveryStatus = DeliveryStatusFullyDelivered;
        so.Remark = string.IsNullOrWhiteSpace(so.Remark)
            ? "POD confirmed"
            : $"{so.Remark}; POD confirmed";
        await _salesOrderHeaderRepository.UpdateAsync(so);
    }

    /// <summary>
    /// 按销售订单生成销售开票
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    /// <returns>开票结果</returns>
    public async Task<TaktBillingFromSalesOrderResultDto> CreateBillingFromSalesOrderAsync(long salesOrderHeaderId)
    {
        EnsureThreeLayerContext();
        if (salesOrderHeaderId <= 0)
        {
            throw new TaktBusinessException("销售订单主键无效");
        }
        var so = await _salesOrderHeaderRepository.GetByIdAsync(salesOrderHeaderId);
        if (so == null || so.TenantCode != CurrentTenantCode || so.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售订单不存在");
        }
        var soLines = await _salesOrderLineRepository.GetListAsync(x => x.SalesOrderHeaderId == so.Id);
        if (soLines.Count == 0)
        {
            throw new TaktBusinessException("销售订单无明细，无法开票");
        }
        var soRef = so.SalesOrderCode.Length <= 10 ? so.SalesOrderCode : so.SalesOrderCode[..10];
        var existingLines = await _salesBillingLineRepository.GetListAsync(
            x => x.ReferenceDocumentCode == soRef
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode);
        if (existingLines.Count > 0)
        {
            throw new TaktBusinessException($"销售订单 {so.SalesOrderCode} 已开票，禁止重复");
        }
        var billingCode = await AllocateBillingDocumentCodeAsync();
        var currency = string.IsNullOrWhiteSpace(so.CurrencyCode) ? "CNY" : so.CurrencyCode;
        decimal netTotal = 0;
        var lineNo = 0;
        var lines = new List<TaktSalesBillingLineCreateDto>();
        foreach (var soLine in soLines.OrderBy(x => x.LineNumber))
        {
            lineNo = checked(lineNo + 10);
            var qty = soLine.ShippedQuantity > QtyTolerance ? soLine.ShippedQuantity : soLine.OrderQuantity;
            var net = Math.Round(qty * soLine.SalesUnitPrice, 2, MidpointRounding.AwayFromZero);
            netTotal += net;
            lines.Add(new TaktSalesBillingLineCreateDto
            {
                BillingDocumentCode = billingCode,
                LineNumber = lineNo,
                BillingQuantity = qty,
                SalesUnit = soLine.SalesUnit,
                BaseUnit = soLine.SalesUnit,
                MaterialCode = soLine.MaterialCode,
                MaterialDescription = soLine.MaterialDescription,
                NetAmount = net,
                GrossAmount = net,
                ReferenceDocumentCode = soRef,
                ReferenceDocumentItem = soLine.LineNumber,
                PlantCode = so.PlantCode,
                CompanyCode = so.CompanyCode,
                TenantCode = so.TenantCode,
                CultureCode = so.CultureCode
            });
        }
        var createDto = new TaktSalesBillingHeaderCreateDto
        {
            TenantCode = so.TenantCode,
            CompanyCode = so.CompanyCode,
            CultureCode = so.CultureCode,
            PlantCode = so.PlantCode,
            BillingDocumentCode = billingCode,
            BillingType = "F2",
            CurrencyCode = currency,
            BillingDate = DateTime.Now.Date,
            NetAmount = netTotal,
            PayerCode = so.CustomerCode,
            CustomerCode = so.CustomerCode,
            Lines = lines,
            Remark = $"Billing from SO {so.SalesOrderCode}"
        };
        var billing = await _salesBillingHeaderService.CreateSalesBillingHeaderAsync(createDto);
        return new TaktBillingFromSalesOrderResultDto { Billing = billing };
    }

    /// <summary>
    /// 按销售开票生成应收凭证
    /// </summary>
    /// <param name="salesBillingHeaderId">销售开票主键</param>
    /// <returns>应收结果</returns>
    public async Task<TaktReceivableFromBillingResultDto> CreateReceivableFromBillingAsync(long salesBillingHeaderId)
    {
        EnsureThreeLayerContext();
        if (salesBillingHeaderId <= 0)
        {
            throw new TaktBusinessException("销售开票主键无效");
        }
        var billing = await _salesBillingHeaderRepository.GetByIdAsync(salesBillingHeaderId);
        if (billing == null || billing.TenantCode != CurrentTenantCode || billing.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售开票不存在");
        }
        var existing = await _receivableVoucherLineRepository.GetListAsync(
            x => x.InvoiceReferenceCode == billing.BillingDocumentCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode);
        if (existing.Count > 0)
        {
            throw new TaktBusinessException($"开票 {billing.BillingDocumentCode} 已生成应收，禁止重复");
        }
        var billLines = await _salesBillingLineRepository.GetListAsync(x => x.SalesBillingHeaderId == billing.Id);
        if (billLines.Count == 0)
        {
            throw new TaktBusinessException("销售开票无明细，无法生成应收");
        }
        var voucherCode = await AllocateReceivableVoucherCodeAsync();
        var period = billing.BillingDate.ToString("yyyy-MM");
        var currency = string.IsNullOrWhiteSpace(billing.CurrencyCode) ? "CNY" : billing.CurrencyCode;
        var lineDtos = new List<TaktReceivableVoucherLineCreateDto>();
        var lineNo = 0;
        foreach (var bl in billLines.OrderBy(x => x.LineNumber))
        {
            lineNo = checked(lineNo + 10);
            var amt = bl.NetAmount ?? 0m;
            lineDtos.Add(new TaktReceivableVoucherLineCreateDto
            {
                ReceivableVoucherCode = voucherCode,
                LineNumber = lineNo,
                CustomerCode = billing.CustomerCode,
                ReceivableVoucherType = "DR",
                DebitCreditIndicator = "S",
                Amount = amt,
                BaseCurrencyCode = currency,
                VoucherAmount = amt,
                VoucherCurrencyCode = currency,
                TaxAmount = 0,
                GeneralLedgerAmount = amt,
                GeneralLedgerCurrencyCode = currency,
                AccountTitleCode = "AR",
                InvoiceReferenceCode = billing.BillingDocumentCode,
                InvoiceReferenceLineNumber = bl.LineNumber,
                ReferenceCode = billing.BillingDocumentCode,
                PlantCode = billing.PlantCode,
                CompanyCode = billing.CompanyCode,
                TenantCode = billing.TenantCode,
                CultureCode = billing.CultureCode
            });
        }
        var createDto = new TaktReceivableVoucherHeaderCreateDto
        {
            TenantCode = billing.TenantCode,
            CompanyCode = billing.CompanyCode,
            CultureCode = billing.CultureCode,
            PlantCode = billing.PlantCode,
            ReceivableVoucherCode = voucherCode,
            CustomerCode = billing.CustomerCode,
            ReferenceCode = billing.BillingDocumentCode,
            ReceivableVoucherType = "DR",
            PeriodCode = period,
            DocumentDate = billing.BillingDate,
            PostingDate = billing.BillingDate,
            DebitCreditIndicator = "S",
            Amount = billing.NetAmount,
            BaseCurrencyCode = currency,
            VoucherAmount = billing.NetAmount,
            VoucherCurrencyCode = currency,
            TaxAmount = 0,
            HeaderText = $"AR from billing {billing.BillingDocumentCode}",
            GeneralLedgerAmount = billing.NetAmount,
            GeneralLedgerCurrencyCode = currency,
            InvoiceReferenceCode = billing.BillingDocumentCode,
            ReceivableVoucherLines = lineDtos,
            Remark = $"Created from sales billing {billing.BillingDocumentCode}"
        };
        var receivable = await _receivableVoucherHeaderService.CreateReceivableVoucherHeaderAsync(createDto);
        return new TaktReceivableFromBillingResultDto { ReceivableVoucher = receivable };
    }

    /// <summary>
    /// 应收核销：写行级 ClearingDate / ClearingVoucherCode
    /// </summary>
    /// <param name="receivableVoucherHeaderId">应收凭证主键</param>
    /// <param name="request">核销请求</param>
    /// <returns>异步任务</returns>
    public async Task ClearReceivableAsync(long receivableVoucherHeaderId, TaktClearReceivableVoucherRequestDto? request)
    {
        EnsureThreeLayerContext();
        if (receivableVoucherHeaderId <= 0)
        {
            throw new TaktBusinessException("应收凭证主键无效");
        }
        var header = await _receivableVoucherHeaderRepository.GetByIdAsync(receivableVoucherHeaderId);
        if (header == null || header.TenantCode != CurrentTenantCode || header.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("应收凭证不存在");
        }
        var lines = await _receivableVoucherLineRepository.GetListAsync(x => x.ReceivableVoucherHeaderId == header.Id);
        if (lines.Count == 0)
        {
            throw new TaktBusinessException("应收凭证无明细，无法核销");
        }
        if (lines.All(x => x.ClearingDate.HasValue && !string.IsNullOrWhiteSpace(x.ClearingVoucherCode)))
        {
            throw new TaktBusinessException("应收凭证已全部核销");
        }
        var clearingCode = string.IsNullOrWhiteSpace(request?.ClearingVoucherCode)
            ? $"CLR{DateTime.Now:yyyyMMddHHmmss}"
            : request!.ClearingVoucherCode!.Trim();
        if (clearingCode.Length > 40)
        {
            clearingCode = clearingCode[..40];
        }
        var now = DateTime.Now.Date;
        foreach (var line in lines)
        {
            if (line.ClearingDate.HasValue && !string.IsNullOrWhiteSpace(line.ClearingVoucherCode))
            {
                continue;
            }
            line.ClearingDate = now;
            line.ClearingVoucherCode = clearingCode;
            await _receivableVoucherLineRepository.UpdateAsync(line);
        }
    }

    /// <summary>
    /// 分配物料凭证编码
    /// </summary>
    private async Task<string> AllocateMaterialDocumentCodeAsync(string year)
    {
        var existing = await _materialDocumentHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode
                 && x.MaterialDocumentYear == year);
        long max = 0;
        foreach (var code in existing.Select(x => x.MaterialDocumentCode))
        {
            if (long.TryParse(code, out var n) && n > max)
            {
                max = n;
            }
        }
        return checked(max + 1).ToString("D10");
    }

    /// <summary>
    /// 分配开票凭证编码
    /// </summary>
    private async Task<string> AllocateBillingDocumentCodeAsync()
    {
        var existing = await _salesBillingHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        long max = 0;
        foreach (var code in existing.Select(x => x.BillingDocumentCode))
        {
            if (long.TryParse(code, out var n) && n > max)
            {
                max = n;
            }
        }
        return checked(max + 1).ToString("D10");
    }

    /// <summary>
    /// 分配应收凭证编码
    /// </summary>
    private async Task<string> AllocateReceivableVoucherCodeAsync()
    {
        var existing = await _receivableVoucherHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        long max = 0;
        foreach (var code in existing.Select(x => x.ReceivableVoucherCode))
        {
            if (long.TryParse(code, out var n) && n > max)
            {
                max = n;
            }
        }
        return checked(max + 1).ToString("D10");
    }
}
