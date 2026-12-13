// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement.Chain
// 文件名称：TaktProcurementFulfillmentService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：采购后半段编排（PO→101 收货、IQC、三单匹配、应付、核销）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Accounting.Financial;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Application.Dtos.Logistics.Quality.Operation;
using Takt.Application.Services.Accounting.Financial;
using Takt.Application.Services.Logistics.Materials;
using Takt.Application.Services.Logistics.Quality.Operation;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Entities.Logistics.Procurement;
using Takt.Domain.Entities.Logistics.Quality.Operation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Procurement.Chain;

/// <summary>
/// 采购履约编排服务
/// </summary>
public class TaktProcurementFulfillmentService : TaktServiceBase, ITaktProcurementFulfillmentService
{
    private const string MovementTypeGoodsReceipt = "101";
    private const decimal MatchTolerance = 0.00001m;
    private const decimal AmountTolerance = 0.01m;

    private readonly ITaktCompanyRepository<TaktPurchaseOrderHeader> _purchaseOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseOrderLine> _purchaseOrderLineRepository;
    private readonly ITaktCompanyRepository<TaktMaterialDocumentHeader> _materialDocumentHeaderRepository;
    private readonly ITaktCompanyRepository<TaktMaterialDocumentLine> _materialDocumentLineRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInvoiceHeader> _purchaseInvoiceHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInvoiceLine> _purchaseInvoiceLineRepository;
    private readonly ITaktCompanyRepository<TaktPayableVoucherHeader> _payableVoucherHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPayableVoucherLine> _payableVoucherLineRepository;
    private readonly ITaktCompanyRepository<TaktIqcOrderHeader> _iqcOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktMaterialPlant> _materialPlantRepository;
    private readonly ITaktMaterialDocumentHeaderService _materialDocumentHeaderService;
    private readonly ITaktIqcOrderHeaderService _iqcOrderHeaderService;
    private readonly ITaktPayableVoucherHeaderService _payableVoucherHeaderService;

    /// <summary>
    /// 初始化采购履约编排服务
    /// </summary>
    public TaktProcurementFulfillmentService(
        ITaktCompanyRepository<TaktPurchaseOrderHeader> purchaseOrderHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseOrderLine> purchaseOrderLineRepository,
        ITaktCompanyRepository<TaktMaterialDocumentHeader> materialDocumentHeaderRepository,
        ITaktCompanyRepository<TaktMaterialDocumentLine> materialDocumentLineRepository,
        ITaktCompanyRepository<TaktPurchaseInvoiceHeader> purchaseInvoiceHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseInvoiceLine> purchaseInvoiceLineRepository,
        ITaktCompanyRepository<TaktPayableVoucherHeader> payableVoucherHeaderRepository,
        ITaktCompanyRepository<TaktPayableVoucherLine> payableVoucherLineRepository,
        ITaktCompanyRepository<TaktIqcOrderHeader> iqcOrderHeaderRepository,
        ITaktCompanyRepository<TaktMaterialPlant> materialPlantRepository,
        ITaktMaterialDocumentHeaderService materialDocumentHeaderService,
        ITaktIqcOrderHeaderService iqcOrderHeaderService,
        ITaktPayableVoucherHeaderService payableVoucherHeaderService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _purchaseOrderHeaderRepository = purchaseOrderHeaderRepository;
        _purchaseOrderLineRepository = purchaseOrderLineRepository;
        _materialDocumentHeaderRepository = materialDocumentHeaderRepository;
        _materialDocumentLineRepository = materialDocumentLineRepository;
        _purchaseInvoiceHeaderRepository = purchaseInvoiceHeaderRepository;
        _purchaseInvoiceLineRepository = purchaseInvoiceLineRepository;
        _payableVoucherHeaderRepository = payableVoucherHeaderRepository;
        _payableVoucherLineRepository = payableVoucherLineRepository;
        _iqcOrderHeaderRepository = iqcOrderHeaderRepository;
        _materialPlantRepository = materialPlantRepository;
        _materialDocumentHeaderService = materialDocumentHeaderService;
        _iqcOrderHeaderService = iqcOrderHeaderService;
        _payableVoucherHeaderService = payableVoucherHeaderService;
    }

    /// <summary>
    /// 按采购订单生成物料凭证（移动类型 101）；未指定行则按未收差额收货；禁止超收
    /// </summary>
    /// <param name="request">收货请求</param>
    /// <returns>物料凭证结果</returns>
    public async Task<TaktGoodsReceiptResultDto> PostGoodsReceiptFromPurchaseOrderAsync(TaktGoodsReceiptFromPurchaseOrderRequestDto request)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(request);
        if (request.PurchaseOrderHeaderId <= 0)
        {
            throw new TaktBusinessException("采购订单主键无效");
        }
        var po = await _purchaseOrderHeaderRepository.GetByIdAsync(request.PurchaseOrderHeaderId);
        if (po == null || po.TenantCode != CurrentTenantCode || po.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("采购订单不存在");
        }
        var poLines = await _purchaseOrderLineRepository.GetListAsync(x => x.PurchaseOrderHeaderId == po.Id);
        if (poLines.Count == 0)
        {
            throw new TaktBusinessException("采购订单无明细，无法收货");
        }
        var receivedByLine = await SumGoodsReceiptQuantityByPoLineAsync(po.PurchaseOrderCode);
        var receiptLines = new List<(TaktPurchaseOrderLine PoLine, decimal Qty)>();
        if (request.Lines is { Count: > 0 })
        {
            foreach (var reqLine in request.Lines)
            {
                var poLine = poLines.FirstOrDefault(x => x.LineNumber == reqLine.LineNumber);
                if (poLine == null)
                {
                    throw new TaktBusinessException($"采购订单行 {reqLine.LineNumber} 不存在");
                }
                if (reqLine.Quantity <= 0)
                {
                    throw new TaktBusinessException($"采购订单行 {reqLine.LineNumber} 收货数量必须大于 0");
                }
                var already = receivedByLine.GetValueOrDefault(poLine.LineNumber);
                var open = poLine.OrderQuantity - already;
                if (reqLine.Quantity > open + MatchTolerance)
                {
                    throw new TaktBusinessException($"采购订单行 {reqLine.LineNumber} 超收：未收 {open}，本次 {reqLine.Quantity}");
                }
                receiptLines.Add((poLine, reqLine.Quantity));
            }
        }
        else
        {
            foreach (var poLine in poLines.OrderBy(x => x.LineNumber))
            {
                var already = receivedByLine.GetValueOrDefault(poLine.LineNumber);
                var open = poLine.OrderQuantity - already;
                if (open > MatchTolerance)
                {
                    receiptLines.Add((poLine, open));
                }
            }
        }
        if (receiptLines.Count == 0)
        {
            throw new TaktBusinessException("无可收货数量（已全部收货或数量为 0）");
        }
        var year = DateTime.Now.Year.ToString();
        var docCode = await AllocateMaterialDocumentCodeAsync(year);
        var lineNumber = 0;
        var createLines = new List<TaktMaterialDocumentLineCreateDto>();
        foreach (var (poLine, qty) in receiptLines)
        {
            lineNumber = checked(lineNumber + 10);
            var amount = Math.Round(qty * poLine.PurchaseUnitPrice, 2, MidpointRounding.AwayFromZero);
            createLines.Add(new TaktMaterialDocumentLineCreateDto
            {
                MaterialDocumentCode = docCode,
                LineNumber = lineNumber,
                MovementType = MovementTypeGoodsReceipt,
                MaterialCode = poLine.MaterialCode,
                SupplierCode = po.SupplierCode,
                DebitCreditIndicator = "S",
                CurrencyCode = po.CurrencyCode,
                LocalCurrencyAmount = amount,
                AlternativeAmount = amount,
                Quantity = qty,
                EntryQuantity = qty,
                BaseUnit = poLine.PurchaseUnit,
                EntryUnit = poLine.PurchaseUnit,
                PurchaseOrderCode = po.PurchaseOrderCode,
                PurchaseOrderLine = poLine.LineNumber,
                PlantCode = po.PlantCode,
                CompanyCode = po.CompanyCode,
                TenantCode = po.TenantCode,
                CultureCode = po.CultureCode
            });
        }
        var createDto = new TaktMaterialDocumentHeaderCreateDto
        {
            TenantCode = po.TenantCode,
            CompanyCode = po.CompanyCode,
            CultureCode = po.CultureCode,
            PlantCode = po.PlantCode,
            MaterialDocumentCode = docCode,
            MaterialDocumentYear = year,
            DocumentDate = DateTime.Now.Date,
            PostingDate = DateTime.Now.Date,
            ReferenceCode = po.PurchaseOrderCode.Length <= 16 ? po.PurchaseOrderCode : po.PurchaseOrderCode[..16],
            HeaderText = $"GR PO {po.PurchaseOrderCode}",
            PostedBy = string.IsNullOrWhiteSpace(CurrentUserName)
                ? null
                : (CurrentUserName!.Length <= 6 ? CurrentUserName : CurrentUserName[..6]),
            Lines = createLines,
            Remark = $"Goods receipt from PO {po.PurchaseOrderCode}"
        };
        var matDoc = await _materialDocumentHeaderService.CreateMaterialDocumentHeaderAsync(createDto);
        foreach (var (poLine, qty) in receiptLines)
        {
            var amount = Math.Round(qty * poLine.PurchaseUnitPrice, 2, MidpointRounding.AwayFromZero);
            poLine.ReceivedQuantity += qty;
            poLine.ReceivedAmount += amount;
            await _purchaseOrderLineRepository.UpdateAsync(poLine);
        }
        // 按物料工厂 RequiresInspection 自动生成 IQC（无需检验或已存在则跳过）
        if (matDoc.MaterialDocumentHeaderId <= 0)
        {
            throw new TaktBusinessException("收货物料凭证主键无效，无法自动生成 IQC");
        }
        var iqcOrder = await TryAutoCreateIqcFromGoodsReceiptAsync(matDoc.MaterialDocumentHeaderId);
        return new TaktGoodsReceiptResultDto { MaterialDocument = matDoc, IqcOrder = iqcOrder };
    }

    /// <summary>
    /// 按物料凭证（101）生成 IQC 草稿；仅包含物料工厂 RequiresInspection=1 的收货行
    /// </summary>
    /// <param name="materialDocumentHeaderId">物料凭证主键</param>
    /// <returns>IQC 结果</returns>
    public async Task<TaktIqcFromGoodsReceiptResultDto> CreateIqcFromGoodsReceiptAsync(long materialDocumentHeaderId)
    {
        var iqc = await CreateIqcFromGoodsReceiptCoreAsync(materialDocumentHeaderId, throwIfNoInspectable: true, throwIfExists: true);
        return new TaktIqcFromGoodsReceiptResultDto { IqcOrder = iqc! };
    }

    /// <summary>
    /// 收货后自动 IQC：仅当存在需检验物料且同来源尚无 IQC 时创建
    /// </summary>
    /// <param name="materialDocumentHeaderId">物料凭证主键</param>
    /// <returns>新建的 IQC；跳过时为 null</returns>
    private async Task<TaktIqcOrderHeaderDto?> TryAutoCreateIqcFromGoodsReceiptAsync(long materialDocumentHeaderId)
    {
        return await CreateIqcFromGoodsReceiptCoreAsync(
            materialDocumentHeaderId,
            throwIfNoInspectable: false,
            throwIfExists: false);
    }

    /// <summary>
    /// 生成 IQC 核心：按 RequiresInspection 过滤收货行
    /// </summary>
    /// <param name="materialDocumentHeaderId">物料凭证主键</param>
    /// <param name="throwIfNoInspectable">无检验物料时是否抛错</param>
    /// <param name="throwIfExists">已存在 IQC 时是否抛错</param>
    /// <returns>IQC；跳过时为 null</returns>
    private async Task<TaktIqcOrderHeaderDto?> CreateIqcFromGoodsReceiptCoreAsync(
        long materialDocumentHeaderId,
        bool throwIfNoInspectable,
        bool throwIfExists)
    {
        EnsureThreeLayerContext();
        if (materialDocumentHeaderId <= 0)
        {
            throw new TaktBusinessException("物料凭证主键无效");
        }
        var header = await _materialDocumentHeaderRepository.GetByIdAsync(materialDocumentHeaderId);
        if (header == null || header.TenantCode != CurrentTenantCode || header.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("物料凭证不存在");
        }
        var lines = await _materialDocumentLineRepository.GetListAsync(x => x.MaterialDocumentHeaderId == header.Id);
        var grLines = lines
            .Where(x => string.Equals(x.MovementType, MovementTypeGoodsReceipt, StringComparison.Ordinal)
                        && string.IsNullOrWhiteSpace(x.OriginalMaterialDocumentCode))
            .OrderBy(x => x.LineNumber)
            .ToList();
        if (grLines.Count == 0)
        {
            throw new TaktBusinessException("物料凭证无 101 收货行，无法生成 IQC");
        }
        var materialCodes = grLines.Select(x => x.MaterialCode).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        var plants = await _materialPlantRepository.GetListAsync(
            x => x.PlantCode == header.PlantCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode
                 && materialCodes.Contains(x.MaterialCode));
        var inspectCodes = plants
            .Where(x => x.RequiresInspection == 1)
            .Select(x => x.MaterialCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var plantDesc = plants.ToDictionary(
            x => x.MaterialCode,
            x => x.MaterialDescription,
            StringComparer.OrdinalIgnoreCase);
        var inspectLines = grLines.Where(x => inspectCodes.Contains(x.MaterialCode)).ToList();
        if (inspectLines.Count == 0)
        {
            if (throwIfNoInspectable)
            {
                throw new TaktBusinessException("收货物料均无需检验（RequiresInspection=0），未生成 IQC");
            }
            return null;
        }
        var sourceCode = inspectLines
            .Select(x => x.PurchaseOrderCode)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
            ?? header.ReferenceCode
            ?? header.MaterialDocumentCode;
        var existingIqc = await _iqcOrderHeaderRepository.GetListAsync(
            x => x.SourceCode == sourceCode && x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        if (existingIqc.Count > 0)
        {
            if (throwIfExists)
            {
                throw new TaktBusinessException($"来源单号 {sourceCode} 已存在 IQC，禁止重复生成");
            }
            return null;
        }
        var supplierCode = inspectLines.Select(x => x.SupplierCode).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
            ?? string.Empty;
        if (string.IsNullOrWhiteSpace(supplierCode))
        {
            throw new TaktBusinessException("收货行缺少供应商，无法生成 IQC");
        }
        var items = new List<TaktIqcOrderLineCreateDto>();
        var lineNo = 0;
        decimal totalQty = 0;
        foreach (var gr in inspectLines)
        {
            lineNo = checked(lineNo + 10);
            totalQty += gr.Quantity;
            var desc = plantDesc.TryGetValue(gr.MaterialCode, out var d) && !string.IsNullOrWhiteSpace(d)
                ? d!
                : gr.MaterialCode;
            items.Add(new TaktIqcOrderLineCreateDto
            {
                LineNumber = lineNo,
                MaterialCode = gr.MaterialCode,
                MaterialDescription = desc,
                ProdBatch = gr.ProdBatch,
                PurchaseQuantity = gr.Quantity,
                StandardCode = "DRAFT",
                SamplingSchemeCode = "DRAFT",
                InspectionMethod = 0,
                SampleQuantity = 0,
                PlantCode = header.PlantCode,
                CompanyCode = header.CompanyCode,
                TenantCode = header.TenantCode,
                CultureCode = header.CultureCode
            });
        }
        var createDto = new TaktIqcOrderHeaderCreateDto
        {
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode,
            CultureCode = header.CultureCode,
            PlantCode = header.PlantCode,
            SourceCode = sourceCode!,
            IqcOrderCode = "PENDING",
            SupplierCode = supplierCode!,
            InspectionDate = DateTime.Now.Date,
            TotalPurchaseQuantity = totalQty,
            JudgeStatus = 0,
            Items = items,
            Remark = $"From material document {header.MaterialDocumentCode} (RequiresInspection=1)"
        };
        return await _iqcOrderHeaderService.CreateIqcOrderHeaderAsync(createDto);
    }

    /// <summary>
    /// 三单匹配（PO / 101 收货 / 发票）；只读聚合，不改表
    /// </summary>
    /// <param name="purchaseOrderCode">采购订单编码</param>
    /// <returns>匹配结果</returns>
    public async Task<TaktThreeWayMatchResultDto> MatchThreeWayAsync(string purchaseOrderCode)
    {
        EnsureThreeLayerContext();
        ArgumentException.ThrowIfNullOrWhiteSpace(purchaseOrderCode);
        var poList = await _purchaseOrderHeaderRepository.GetListAsync(
            x => x.PurchaseOrderCode == purchaseOrderCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode);
        var po = poList.FirstOrDefault();
        if (po == null)
        {
            throw new TaktBusinessException("采购订单不存在");
        }
        var poLines = await _purchaseOrderLineRepository.GetListAsync(x => x.PurchaseOrderHeaderId == po.Id);
        var grByLine = await SumGoodsReceiptQuantityByPoLineAsync(po.PurchaseOrderCode);
        var invoiceLines = await _purchaseInvoiceLineRepository.GetListAsync(
            x => x.PurchaseOrderCode == po.PurchaseOrderCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode);
        var invQtyByLine = invoiceLines
            .GroupBy(x => x.PurchaseOrderLine ?? 0)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity ?? 0m));
        var invAmtByLine = invoiceLines
            .GroupBy(x => x.PurchaseOrderLine ?? 0)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount ?? 0m));
        var result = new TaktThreeWayMatchResultDto
        {
            PurchaseOrderCode = po.PurchaseOrderCode,
            MatchStatus = "matched"
        };
        foreach (var poLine in poLines.OrderBy(x => x.LineNumber))
        {
            var grQty = grByLine.GetValueOrDefault(poLine.LineNumber);
            var invQty = invQtyByLine.GetValueOrDefault(poLine.LineNumber);
            var invAmt = invAmtByLine.GetValueOrDefault(poLine.LineNumber);
            var poAmt = Math.Round(poLine.OrderQuantity * poLine.PurchaseUnitPrice, 2, MidpointRounding.AwayFromZero);
            var qtyVar = invQty - grQty;
            var amtVar = invAmt - poAmt;
            var lineStatus = "matched";
            if (Math.Abs(qtyVar) > MatchTolerance)
            {
                lineStatus = "qtyVariance";
            }
            else if (Math.Abs(amtVar) > AmountTolerance)
            {
                lineStatus = "amountVariance";
            }
            result.Lines.Add(new TaktThreeWayMatchLineDto
            {
                LineNumber = poLine.LineNumber,
                MaterialCode = poLine.MaterialCode,
                PoQuantity = poLine.OrderQuantity,
                GoodsReceiptQuantity = grQty,
                InvoiceQuantity = invQty,
                PoAmount = poAmt,
                InvoiceAmount = invAmt,
                QtyVariance = qtyVar,
                AmountVariance = amtVar,
                LineMatchStatus = lineStatus
            });
            if (lineStatus == "qtyVariance" && result.MatchStatus == "matched")
            {
                result.MatchStatus = "qtyVariance";
            }
            else if (lineStatus == "amountVariance" && result.MatchStatus == "matched")
            {
                result.MatchStatus = "amountVariance";
            }
        }
        return result;
    }

    /// <summary>
    /// 采购发票校验通过后生成应付凭证（写入 InvoiceReference*）
    /// </summary>
    /// <param name="purchaseInvoiceHeaderId">采购发票主键</param>
    /// <returns>应付凭证结果</returns>
    public async Task<TaktPayableFromInvoiceResultDto> CreatePayableFromPurchaseInvoiceAsync(long purchaseInvoiceHeaderId)
    {
        EnsureThreeLayerContext();
        if (purchaseInvoiceHeaderId <= 0)
        {
            throw new TaktBusinessException("采购发票主键无效");
        }
        var invoice = await _purchaseInvoiceHeaderRepository.GetByIdAsync(purchaseInvoiceHeaderId);
        if (invoice == null || invoice.TenantCode != CurrentTenantCode || invoice.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("采购发票不存在");
        }
        var existing = await _payableVoucherLineRepository.GetListAsync(
            x => x.InvoiceReferenceCode == invoice.PurchaseInvoiceCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode);
        if (existing.Count > 0)
        {
            throw new TaktBusinessException($"发票 {invoice.PurchaseInvoiceCode} 已生成应付，禁止重复");
        }
        var invLines = await _purchaseInvoiceLineRepository.GetListAsync(x => x.PurchaseInvoiceHeaderId == invoice.Id);
        if (invLines.Count == 0)
        {
            throw new TaktBusinessException("采购发票无明细，无法生成应付");
        }
        var voucherCode = await AllocatePayableVoucherCodeAsync();
        var period = invoice.PostingDate.ToString("yyyy-MM");
        var currency = string.IsNullOrWhiteSpace(invoice.CurrencyCode) ? "CNY" : invoice.CurrencyCode;
        var gross = invoice.GrossAmount;
        var tax = invoice.VatAmount ?? 0m;
        var lineDtos = new List<TaktPayableVoucherLineCreateDto>();
        var lineNo = 0;
        foreach (var invLine in invLines.OrderBy(x => x.LineNumber))
        {
            lineNo = checked(lineNo + 10);
            var amt = invLine.Amount ?? 0m;
            lineDtos.Add(new TaktPayableVoucherLineCreateDto
            {
                PayableVoucherCode = voucherCode,
                LineNumber = lineNo,
                SupplierCode = invoice.SupplierCode,
                PayableVoucherType = "KR",
                DebitCreditIndicator = "H",
                Amount = amt,
                BaseCurrencyCode = currency,
                VoucherAmount = amt,
                VoucherCurrencyCode = currency,
                TaxCode = invoice.TaxCode,
                TaxAmount = 0,
                AccountTitleCode = "AP",
                GeneralLedgerAmount = amt,
                GeneralLedgerCurrencyCode = currency,
                InvoiceReferenceCode = invoice.PurchaseInvoiceCode,
                InvoiceReferenceLineNumber = invLine.LineNumber,
                ReferenceCode = invoice.PurchaseInvoiceCode,
                PlantCode = invoice.PlantCode,
                CompanyCode = invoice.CompanyCode,
                TenantCode = invoice.TenantCode,
                CultureCode = invoice.CultureCode
            });
        }
        var createDto = new TaktPayableVoucherHeaderCreateDto
        {
            TenantCode = invoice.TenantCode,
            CompanyCode = invoice.CompanyCode,
            CultureCode = invoice.CultureCode,
            PlantCode = invoice.PlantCode,
            PayableVoucherCode = voucherCode,
            SupplierCode = invoice.SupplierCode,
            ReferenceCode = invoice.PurchaseInvoiceCode,
            PayableVoucherType = "KR",
            PeriodCode = period,
            DocumentDate = invoice.DocumentDate,
            PostingDate = invoice.PostingDate,
            DebitCreditIndicator = "H",
            Amount = gross,
            BaseCurrencyCode = currency,
            VoucherAmount = gross,
            VoucherCurrencyCode = currency,
            TaxCode = invoice.TaxCode,
            TaxAmount = tax,
            HeaderText = $"AP from invoice {invoice.PurchaseInvoiceCode}",
            GeneralLedgerAmount = gross,
            GeneralLedgerCurrencyCode = currency,
            PayableVoucherLines = lineDtos,
            Remark = $"Created from purchase invoice {invoice.PurchaseInvoiceCode}"
        };
        var payable = await _payableVoucherHeaderService.CreatePayableVoucherHeaderAsync(createDto);
        return new TaktPayableFromInvoiceResultDto { PayableVoucher = payable };
    }

    /// <summary>
    /// 应付核销：写行级 ClearingDate / ClearingVoucherCode
    /// </summary>
    /// <param name="payableVoucherHeaderId">应付凭证主键</param>
    /// <param name="request">核销请求</param>
    /// <returns>异步任务</returns>
    public async Task ClearPayableVoucherAsync(long payableVoucherHeaderId, TaktClearPayableVoucherRequestDto? request)
    {
        EnsureThreeLayerContext();
        if (payableVoucherHeaderId <= 0)
        {
            throw new TaktBusinessException("应付凭证主键无效");
        }
        var header = await _payableVoucherHeaderRepository.GetByIdAsync(payableVoucherHeaderId);
        if (header == null || header.TenantCode != CurrentTenantCode || header.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("应付凭证不存在");
        }
        var lines = await _payableVoucherLineRepository.GetListAsync(x => x.PayableVoucherHeaderId == header.Id);
        if (lines.Count == 0)
        {
            throw new TaktBusinessException("应付凭证无明细，无法核销");
        }
        if (lines.All(x => x.ClearingDate.HasValue && !string.IsNullOrWhiteSpace(x.ClearingVoucherCode)))
        {
            throw new TaktBusinessException("应付凭证已全部核销");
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
            await _payableVoucherLineRepository.UpdateAsync(line);
        }
    }

    /// <summary>
    /// 汇总采购订单各行 101 收货数量（排除冲销源已填的行）
    /// </summary>
    /// <param name="purchaseOrderCode">采购订单编码</param>
    /// <returns>行号→数量</returns>
    private async Task<Dictionary<int, decimal>> SumGoodsReceiptQuantityByPoLineAsync(string purchaseOrderCode)
    {
        var lines = await _materialDocumentLineRepository.GetListAsync(
            x => x.PurchaseOrderCode == purchaseOrderCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode
                 && x.MovementType == MovementTypeGoodsReceipt);
        return lines
            .Where(x => string.IsNullOrWhiteSpace(x.OriginalMaterialDocumentCode))
            .GroupBy(x => x.PurchaseOrderLine ?? 0)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));
    }

    /// <summary>
    /// 分配物料凭证编码（10 位数字流水）
    /// </summary>
    /// <param name="year">会计年度</param>
    /// <returns>凭证编码</returns>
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
        var next = checked(max + 1);
        return next.ToString("D10");
    }

    /// <summary>
    /// 分配应付凭证编码（10 位数字流水）
    /// </summary>
    /// <returns>凭证编码</returns>
    private async Task<string> AllocatePayableVoucherCodeAsync()
    {
        var existing = await _payableVoucherHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        long max = 0;
        foreach (var code in existing.Select(x => x.PayableVoucherCode))
        {
            if (long.TryParse(code, out var n) && n > max)
            {
                max = n;
            }
        }
        var next = checked(max + 1);
        return next.ToString("D10");
    }
}
