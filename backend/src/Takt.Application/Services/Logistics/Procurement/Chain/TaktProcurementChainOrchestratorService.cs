// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement.Chain
// 文件名称：TaktProcurementChainOrchestratorService.cs
// 创建时间：2026-06-24
// 创建人：Takt365(Cursor AI)
// 功能描述：采购全链路编排（三套方案、会签 BusinessType 路由）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Accounting.Financial;
using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Application.Services.Accounting.Financial;
using Takt.Application.Services.Logistics.Procurement;
using Takt.Application.Services.Workflow.FlowEngine.Business;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Logistics.Procurement;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Enums;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;

namespace Takt.Application.Services.Logistics.Procurement.Chain;

/// <summary>
/// 采购全链路编排服务
/// </summary>
public class TaktProcurementChainOrchestratorService : TaktServiceBase, ITaktProcurementChainOrchestrator
{
    private readonly ITaktCompanyRepository<TaktPurchaseInquiryHeader> _purchaseInquiryHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInquiryLine> _purchaseInquiryLineRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionHeader> _purchaseConditionHeaderRepository;
    private readonly ITaktApprovalRepository<TaktCountersignHeader> _countersignHeaderRepository;
    private readonly ITaktCompanyRepository<TaktCountersignLine> _countersignLineRepository;
    private readonly ITaktApprovalRepository<TaktPurchaseRequestHeader> _purchaseRequestHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseRequestLine> _purchaseRequestLineRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseOrderHeader> _purchaseOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseOrderLine> _purchaseOrderLineRepository;
    private readonly ITaktApprovalRepository<TaktExpenseHeader> _expenseRepository;
    private readonly ITaktCompanyRepository<TaktExpenseLine> _expenseLineRepository;
    private readonly ITaktPurchaseConditionHeaderService _purchaseConditionHeaderService;
    private readonly ITaktCountersignHeaderService _countersignHeaderService;
    private readonly ITaktPurchaseRequestHeaderService _purchaseRequestHeaderService;
    private readonly ITaktPurchaseOrderHeaderService _purchaseOrderHeaderService;
    private readonly ITaktExpenseHeaderService _expenseService;
    private readonly TaktApprovalFlowSubmitService _approvalFlowSubmitService;

    /// <summary>
    /// 初始化采购全链路编排服务
    /// </summary>
    public TaktProcurementChainOrchestratorService(
        ITaktCompanyRepository<TaktPurchaseInquiryHeader> purchaseInquiryHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseInquiryLine> purchaseInquiryLineRepository,
        ITaktCompanyRepository<TaktPurchaseConditionHeader> purchaseConditionHeaderRepository,
        ITaktApprovalRepository<TaktCountersignHeader> countersignHeaderRepository,
        ITaktCompanyRepository<TaktCountersignLine> countersignLineRepository,
        ITaktApprovalRepository<TaktPurchaseRequestHeader> purchaseRequestHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseRequestLine> purchaseRequestLineRepository,
        ITaktCompanyRepository<TaktPurchaseOrderHeader> purchaseOrderHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseOrderLine> purchaseOrderLineRepository,
        ITaktApprovalRepository<TaktExpenseHeader> expenseRepository,
        ITaktCompanyRepository<TaktExpenseLine> expenseLineRepository,
        ITaktPurchaseConditionHeaderService purchaseConditionHeaderService,
        ITaktCountersignHeaderService countersignHeaderService,
        ITaktPurchaseRequestHeaderService purchaseRequestHeaderService,
        ITaktPurchaseOrderHeaderService purchaseOrderHeaderService,
        ITaktExpenseHeaderService expenseService,
        TaktApprovalFlowSubmitService approvalFlowSubmitService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _purchaseInquiryHeaderRepository = purchaseInquiryHeaderRepository;
        _purchaseInquiryLineRepository = purchaseInquiryLineRepository;
        _purchaseConditionHeaderRepository = purchaseConditionHeaderRepository;
        _countersignHeaderRepository = countersignHeaderRepository;
        _countersignLineRepository = countersignLineRepository;
        _purchaseRequestHeaderRepository = purchaseRequestHeaderRepository;
        _purchaseRequestLineRepository = purchaseRequestLineRepository;
        _purchaseOrderHeaderRepository = purchaseOrderHeaderRepository;
        _purchaseOrderLineRepository = purchaseOrderLineRepository;
        _expenseRepository = expenseRepository;
        _expenseLineRepository = expenseLineRepository;
        _purchaseConditionHeaderService = purchaseConditionHeaderService;
        _countersignHeaderService = countersignHeaderService;
        _purchaseRequestHeaderService = purchaseRequestHeaderService;
        _purchaseOrderHeaderService = purchaseOrderHeaderService;
        _expenseService = expenseService;
        _approvalFlowSubmitService = approvalFlowSubmitService;
    }

    /// <summary>
    /// 采购询价提交会签审批（方案一/二入口）
    /// </summary>
    /// <param name="inquiryId">询价主键</param>
    /// <returns>异步任务</returns>
    public async Task SubmitPurchaseInquiryHeaderForCountersignHeaderAsync(long inquiryId)
    {
        EnsureThreeLayerContext();
        var inquiry = await LoadPurchaseInquiryHeaderAsync(inquiryId);
        var items = await LoadPurchaseInquiryHeaderItemsAsync(inquiry.Id);
        if (items.Count == 0)
        {
            throw new TaktBusinessException("采购询价无明细，无法提交会签");
        }
        var businessKey = TaktProcurementHelper.BuildBusinessKey(
            TaktProcurementConstants.BusinessTypeInquiry,
            inquiry.Id);
        var countersignHeaderId = await EnsureCountersignHeaderForInquirySubmitAsync(inquiry, items, businessKey);
        await SubmitCountersignHeaderAsync(countersignHeaderId);
    }

    /// <summary>
    /// 采购申请提交会签审批
    /// </summary>
    /// <param name="requestId">采购申请主键</param>
    /// <returns>异步任务</returns>
    public async Task SubmitPurchaseRequestHeaderForCountersignHeaderAsync(long requestId)
    {
        EnsureThreeLayerContext();
        var request = await LoadPurchaseRequestHeaderAsync(requestId);
        var inquiryForSubmit = await ResolveInquiryFromRequestLinesAsync(request.Id);
        if (inquiryForSubmit == null)
        {
            throw new TaktBusinessException("非采购链路生成的申请，请走常规流程");
        }
        var items = await LoadPurchaseRequestHeaderItemsAsync(request.Id);
        if (items.Count == 0)
        {
            throw new TaktBusinessException("采购申请无明细，无法提交会签");
        }
        var businessKey = TaktProcurementHelper.BuildBusinessKey(
            TaktProcurementConstants.BusinessTypePurchaseRequest,
            request.Id);
        var countersignHeaderId = await EnsureCountersignHeaderForPurchaseRequestHeaderSubmitAsync(request, items, businessKey);
        await SubmitCountersignHeaderAsync(countersignHeaderId);
        await PatchPurchaseRequestHeaderCountersignHeaderAsync(request.Id, countersignHeaderId);
    }

    /// <summary>
    /// 方案一：PR 会签通过后人工 PO 决策
    /// </summary>
    /// <param name="requestId">采购申请主键</param>
    /// <param name="generatePo">true=生成 PO 后报销；false=暂不生成 PO 直接报销</param>
    /// <returns>异步任务</returns>
    public async Task ApplyPurchaseRequestHeaderPoDecisionAsync(long requestId, bool generatePo)
    {
        EnsureThreeLayerContext();
        var request = await LoadPurchaseRequestHeaderAsync(requestId);
        if (request.ChainScheme != TaktProcurementConstants.ChainSchemeWithExpense)
        {
            throw new TaktBusinessException("当前采购申请不属于方案一，无需 PO 决策");
        }
        if (request.PoDecision.HasValue)
        {
            throw new TaktBusinessException("PO 决策已处理，请勿重复操作");
        }
        if (!request.CountersignHeaderId.HasValue)
        {
            throw new TaktBusinessException("采购申请尚未完成会签审批");
        }
        var prCountersign = await _countersignHeaderRepository.GetByIdAsync(request.CountersignHeaderId.Value);
        if (prCountersign == null
            || prCountersign.ApprovalStatus != (int)TaktApprovalStatus.Approved)
        {
            throw new TaktBusinessException("采购申请会签尚未通过，无法决策 PO");
        }
        var inquiry = await ResolveInquiryFromRequestLinesAsync(request.Id)
            ?? throw new TaktBusinessException("采购申请明细缺少来源采购询价编码");
        request.PoDecision = generatePo
            ? TaktProcurementConstants.PoDecisionGeneratePo
            : TaktProcurementConstants.PoDecisionSkipPo;
        await _purchaseRequestHeaderRepository.UpdateAsync(request);
        TaktPurchaseOrderHeader? order = null;
        if (generatePo)
        {
            var orderId = await EnsurePurchaseOrderHeaderFromRequestAsync(request, inquiry);
            order = await _purchaseOrderHeaderRepository.GetByIdAsync(orderId);
        }
        var expenseHeaderId = order != null
            ? await EnsureExpenseHeaderFromOrderAsync(order, request, inquiry)
            : await EnsureExpenseHeaderFromRequestAsync(request, inquiry, prCountersign);
        await EnsureExpenseHeaderCountersignHeaderAndSubmitAsync(expenseHeaderId, inquiry);
    }

    /// <summary>
    /// 会签审批通过后按 BusinessType 分发下游
    /// </summary>
    /// <param name="context">审批回写上下文</param>
    /// <returns>异步任务</returns>
    public async Task OnCountersignHeaderApprovedAsync(TaktApprovalFlowCompletedContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var countersignHeader = await LoadCountersignHeaderFromContextAsync(context);
        var businessType = countersignHeader.BusinessType?.Trim().ToLowerInvariant()
            ?? string.Empty;
        switch (businessType)
        {
            case TaktProcurementConstants.BusinessTypeInquiry:
                await OnInquiryCountersignHeaderApprovedAsync(countersignHeader);
                break;
            case TaktProcurementConstants.BusinessTypePurchaseRequest:
                await OnPurchaseRequestHeaderCountersignHeaderApprovedAsync(countersignHeader);
                break;
            case TaktProcurementConstants.BusinessTypeStandalone:
                await OnStandaloneCountersignHeaderApprovedAsync(countersignHeader);
                break;
            case TaktProcurementConstants.BusinessTypeExpense:
                break;
            default:
                throw new TaktBusinessException($"未识别的会签业务类型：{businessType}");
        }
    }

    /// <summary>
    /// 询价会签通过：生成价格与采购申请草稿
    /// </summary>
    private async Task OnInquiryCountersignHeaderApprovedAsync(TaktCountersignHeader countersignHeader)
    {
        if (!TaktProcurementHelper.TryParseBusinessKey(
                countersignHeader.BusinessKey,
                out _,
                out var inquiryId))
        {
            throw new TaktBusinessException("询价会签缺少有效 BusinessKey");
        }
        var inquiry = await LoadPurchaseInquiryHeaderAsync(inquiryId);
        var items = await LoadPurchaseInquiryHeaderItemsAsync(inquiry.Id);
        var supplierCode = ResolveSupplierCode(inquiry, items);
        await EnsurePurchaseConditionHeaderFromInquiryAsync(inquiry, items, supplierCode);
        await EnsurePurchaseRequestHeaderFromInquiryAsync(inquiry, items, countersignHeader);
        inquiry.ConvertedStatus = 2;
        inquiry.ConvertedQuantity = inquiry.TotalQuantity;
        inquiry.ConvertedAmount = inquiry.TotalAmount;
        await _purchaseInquiryHeaderRepository.UpdateAsync(inquiry);
    }

    /// <summary>
    /// PR 会签通过：方案二自动 PO；方案一等待 PO 决策
    /// </summary>
    private async Task OnPurchaseRequestHeaderCountersignHeaderApprovedAsync(TaktCountersignHeader countersignHeader)
    {
        if (!TaktProcurementHelper.TryParseBusinessKey(
                countersignHeader.BusinessKey,
                out _,
                out var requestId))
        {
            throw new TaktBusinessException("采购申请会签缺少有效 BusinessKey");
        }
        var request = await LoadPurchaseRequestHeaderAsync(requestId);
        request.ApprovalStatus = (int)TaktApprovalStatus.Approved;
        await _purchaseRequestHeaderRepository.UpdateAsync(request);
        if (request.ChainScheme == TaktProcurementConstants.ChainSchemePoOnly)
        {
            var inquiry = await ResolveInquiryFromRequestLinesAsync(request.Id)
            ?? throw new TaktBusinessException("采购申请明细缺少来源采购询价编码");
            await EnsurePurchaseOrderHeaderFromRequestAsync(request, inquiry);
            return;
        }
        request.PoDecision = null;
        await _purchaseRequestHeaderRepository.UpdateAsync(request);
    }

    /// <summary>
    /// 独立会签通过（方案三）：生成费用并提交报销会签
    /// </summary>
    private async Task OnStandaloneCountersignHeaderApprovedAsync(TaktCountersignHeader countersignHeader)
    {
        var details = await LoadCountersignLinesAsync(countersignHeader.Id);
        if (details.Count == 0)
        {
            throw new TaktBusinessException("会签单无明细，无法生成费用");
        }
        var expenseHeaderId = await EnsureExpenseHeaderFromStandaloneCountersignHeaderAsync(countersignHeader, details);
        await EnsureExpenseHeaderCountersignHeaderAndSubmitAsync(expenseHeaderId, null);
    }

    /// <summary>
    /// 提交会签审批
    /// </summary>
    private Task SubmitCountersignHeaderAsync(long countersignHeaderId)
        => _approvalFlowSubmitService.SubmitForApprovalByTableAsync(
            TaktProcurementConstants.CountersignHeaderTableName,
            countersignHeaderId,
            TaktProcurementConstants.ProcessKeyCountersign);

    /// <summary>
    /// 费用生成后创建报销会签并提交
    /// </summary>
    private async Task EnsureExpenseHeaderCountersignHeaderAndSubmitAsync(long expenseHeaderId, TaktPurchaseInquiryHeader? inquiry)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseHeaderId)
            ?? throw new TaktBusinessException("费用单不存在");
        var details = await LoadExpenseHeaderLinesAsync(expenseHeaderId);
        var businessKey = TaktProcurementHelper.BuildBusinessKey(
            TaktProcurementConstants.BusinessTypeExpense,
            expenseHeaderId);
        var existing = await FindCountersignHeaderByBusinessKeyAsync(businessKey);
        var countersignHeaderId = existing?.Id
            ?? await CreateExpenseHeaderCountersignHeaderAsync(expense, details, businessKey, inquiry);
        await SubmitCountersignHeaderAsync(countersignHeaderId);
    }

    /// <summary>
    /// 按 BusinessKey 查找会签
    /// </summary>
    private async Task<TaktCountersignHeader?> FindCountersignHeaderByBusinessKeyAsync(string businessKey)
    {
        return await _countersignHeaderRepository.FirstAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.BusinessKey == businessKey
            && x.IsDeleted == 0);
    }

    /// <summary>
    /// 加载询价主表
    /// </summary>
    private async Task<TaktPurchaseInquiryHeader> LoadPurchaseInquiryHeaderAsync(long inquiryId)
    {
        EnsureThreeLayerContext();
        var inquiry = await _purchaseInquiryHeaderRepository.GetByIdAsync(inquiryId);
        if (inquiry == null
            || inquiry.TenantCode != CurrentTenantCode
            || inquiry.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("采购询价不存在");
        }
        return inquiry;
    }

    /// <summary>
    /// 加载采购申请主表
    /// </summary>
    private async Task<TaktPurchaseRequestHeader> LoadPurchaseRequestHeaderAsync(long requestId)
    {
        EnsureThreeLayerContext();
        var request = await _purchaseRequestHeaderRepository.GetByIdAsync(requestId);
        if (request == null
            || request.TenantCode != CurrentTenantCode
            || request.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("采购申请不存在");
        }
        return request;
    }

    /// <summary>
    /// 从审批上下文加载会签
    /// </summary>
    private async Task<TaktCountersignHeader> LoadCountersignHeaderFromContextAsync(TaktApprovalFlowCompletedContext context)
    {
        var countersignHeader = await _countersignHeaderRepository.GetByIdAsync(context.EntityId);
        if (countersignHeader == null
            || countersignHeader.TenantCode != context.TenantCode
            || countersignHeader.CompanyCode != context.CompanyCode)
        {
            throw new TaktBusinessException("会签单不存在");
        }
        return countersignHeader;
    }

    /// <summary>
    /// 加载询价明细
    /// </summary>
    private async Task<List<TaktPurchaseInquiryLine>> LoadPurchaseInquiryHeaderItemsAsync(long inquiryId)
    {
        var list = await _purchaseInquiryLineRepository.GetListAsync(x => x.PurchaseInquiryHeaderId == inquiryId);
        return list.OrderBy(x => x.LineNumber).ToList();
    }

    /// <summary>
    /// 加载采购申请明细
    /// </summary>
    private async Task<List<TaktPurchaseRequestLine>> LoadPurchaseRequestHeaderItemsAsync(long requestId)
    {
        var list = await _purchaseRequestLineRepository.GetListAsync(x => x.PurchaseRequestHeaderId == requestId);
        return list.OrderBy(x => x.LineNumber).ToList();
    }

    /// <summary>
    /// 加载会签明细
    /// </summary>
    private async Task<List<TaktCountersignLine>> LoadCountersignLinesAsync(long countersignHeaderId)
    {
        var list = await _countersignLineRepository.GetListAsync(x => x.CountersignHeaderId == countersignHeaderId);
        return list.OrderBy(x => x.LineNumber).ToList();
    }

    /// <summary>
    /// 加载费用明细
    /// </summary>
    private async Task<List<TaktExpenseLine>> LoadExpenseHeaderLinesAsync(long expenseHeaderId)
    {
        var list = await _expenseLineRepository.GetListAsync(x => x.ExpenseHeaderId == expenseHeaderId);
        return list.OrderBy(x => x.LineNumber).ToList();
    }

    /// <summary>
    /// 解析供应商编码（询价一单一供应商，仅取抬头 SupplierCode）
    /// </summary>
    private static string ResolveSupplierCode(TaktPurchaseInquiryHeader inquiry, IReadOnlyList<TaktPurchaseInquiryLine> items)
    {
        _ = items;
        if (!string.IsNullOrWhiteSpace(inquiry.SupplierCode))
        {
            return inquiry.SupplierCode;
        }
        throw new TaktBusinessException("询价单缺少供应商编码，无法生成采购价格");
    }

    /// <summary>
    /// 幂等创建询价提交用会签
    /// </summary>
    private async Task<long> EnsureCountersignHeaderForInquirySubmitAsync(
        TaktPurchaseInquiryHeader inquiry,
        IReadOnlyList<TaktPurchaseInquiryLine> items,
        string businessKey)
    {
        var existing = await FindCountersignHeaderByBusinessKeyAsync(businessKey);
        if (existing != null)
        {
            return existing.Id;
        }
        return await CreateInquiryCountersignHeaderAsync(inquiry, items, businessKey);
    }

    /// <summary>
    /// 幂等创建 PR 提交用会签
    /// </summary>
    private async Task<long> EnsureCountersignHeaderForPurchaseRequestHeaderSubmitAsync(
        TaktPurchaseRequestHeader request,
        IReadOnlyList<TaktPurchaseRequestLine> items,
        string businessKey)
    {
        var existing = await FindCountersignHeaderByBusinessKeyAsync(businessKey);
        if (existing != null)
        {
            return existing.Id;
        }
        return await CreatePurchaseRequestHeaderCountersignHeaderAsync(request, items, businessKey);
    }

    /// <summary>
    /// 创建询价会签单
    /// </summary>
    private async Task<long> CreateInquiryCountersignHeaderAsync(
        TaktPurchaseInquiryHeader inquiry,
        IReadOnlyList<TaktPurchaseInquiryLine> items,
        string businessKey)
    {
        if (!inquiry.InquiryEmployeeId.HasValue || inquiry.InquiryEmployeeId.Value <= 0)
        {
            throw new TaktBusinessException("询价单缺少询价人员工，无法提交会签");
        }
        var countersignCode = TaktProcurementHelper.DeriveCountersignCode(
            inquiry.PurchaseInquiryCode,
            inquiry.Id);
        var createDto = new TaktCountersignHeaderCreateDto
        {
            CountersignCode = countersignCode,
            ApplicantBy = inquiry.InquiryEmployeeId.Value,
            ApplicationAmount = inquiry.TotalAmount,
            BudgetAmount = inquiry.TotalAmount,
            CountersignTitle = $"采购询价审批-{inquiry.PurchaseInquiryCode}",
            ApplicationReason = inquiry.InquiryReason,
            CountersignStatus = 0,
            CountersignLines = items.Select(item => new TaktCountersignLineCreateDto
            {
                LineNumber = item.LineNumber,
                AllocationCategory = item.AllocationCategory,
                ItemName = item.MaterialDescription,
                ItemDescription = $"{TaktProcurementConstants.CountersignHeaderMaterialCodePrefix}{item.MaterialCode}",
                ItemQuantity = item.InquiryQuantity,
                ItemAmount = item.TaxIncludedAmount
            }).ToList()
        };
        var created = await _countersignHeaderService.CreateCountersignHeaderAsync(createDto);
        await PatchCountersignHeaderChainFieldsAsync(
            created.CountersignHeaderId,
            TaktProcurementConstants.BusinessTypeInquiry,
            businessKey,
            TaktProcurementConstants.StepNoInquiry,
            inquiry.Id,
            inquiry.PurchaseInquiryCode);
        return created.CountersignHeaderId;
    }

    /// <summary>
    /// 创建 PR 会签单
    /// </summary>
    private async Task<long> CreatePurchaseRequestHeaderCountersignHeaderAsync(
        TaktPurchaseRequestHeader request,
        IReadOnlyList<TaktPurchaseRequestLine> items,
        string businessKey)
    {
        if (!request.RequestEmployeeId.HasValue || request.RequestEmployeeId.Value <= 0)
        {
            throw new TaktBusinessException("采购申请缺少申请人员工，无法提交会签");
        }
        var countersignCode = TaktProcurementHelper.DeriveCountersignCode(
            request.PurchaseRequestCode,
            request.Id);
        var createDto = new TaktCountersignHeaderCreateDto
        {
            CountersignCode = countersignCode,
            ApplicantBy = request.RequestEmployeeId.Value,
            ApplicationAmount = request.TotalAmount,
            BudgetAmount = request.TotalAmount,
            CountersignTitle = $"采购申请审批-{request.PurchaseRequestCode}",
            ApplicationReason = request.RequestReason,
            CountersignStatus = 0,
            CountersignLines = items.Select(item => new TaktCountersignLineCreateDto
            {
                LineNumber = item.LineNumber,
                AllocationCategory = item.AllocationCategory,
                ItemName = item.MaterialDescription,
                ItemDescription = $"{TaktProcurementConstants.CountersignHeaderMaterialCodePrefix}{item.MaterialCode}",
                ItemQuantity = item.RequestQuantity,
                ItemAmount = item.TaxIncludedAmount
            }).ToList()
        };
        var created = await _countersignHeaderService.CreateCountersignHeaderAsync(createDto);
        var inquiry = await ResolveInquiryFromRequestLinesAsync(request.Id)
            ?? throw new TaktBusinessException("采购申请明细缺少来源采购询价编码");
        await PatchCountersignHeaderChainFieldsAsync(
            created.CountersignHeaderId,
            TaktProcurementConstants.BusinessTypePurchaseRequest,
            businessKey,
            TaktProcurementConstants.StepNoPurchaseRequest,
            inquiry.Id,
            inquiry.PurchaseInquiryCode);
        return created.CountersignHeaderId;
    }

    /// <summary>
    /// 创建费用报销会签单
    /// </summary>
    private async Task<long> CreateExpenseHeaderCountersignHeaderAsync(
        TaktExpenseHeader expense,
        IReadOnlyList<TaktExpenseLine> details,
        string businessKey,
        TaktPurchaseInquiryHeader? inquiry)
    {
        var countersignCode = TaktProcurementHelper.DeriveCountersignCode(
            expense.ExpenseCode,
            expense.Id);
        var createDto = new TaktCountersignHeaderCreateDto
        {
            CountersignCode = countersignCode,
            ApplicantBy = expense.ApplicantBy,
            ApplicantName = expense.ApplicantName,
            ApplicationAmount = expense.ExpenseAmount,
            BudgetAmount = expense.ExpenseAmount,
            ApplicationDeptId = expense.ApplicationDeptId,
            ApplicationDeptName = expense.ApplicationDeptName,
            CostBearerDeptId = expense.CostBearerDeptId,
            CostBearerDeptName = expense.CostBearerDeptName,
            FileName = expense.FileName,
            AccessUrl = expense.AccessUrl,
            CountersignTitle = $"费用报销审批-{expense.ExpenseCode}",
            ApplicationReason = expense.ApplicationReason,
            CountersignStatus = 0,
            CountersignLines = details.Select(detail => new TaktCountersignLineCreateDto
            {
                LineNumber = detail.LineNumber,
                AllocationCategory = detail.AllocationCategory,
                ItemName = detail.ItemName,
                ItemDescription = detail.ItemDescription,
                ItemQuantity = detail.ItemQuantity,
                ItemAmount = detail.ItemAmount
            }).ToList()
        };
        var created = await _countersignHeaderService.CreateCountersignHeaderAsync(createDto);
        await PatchCountersignHeaderChainFieldsAsync(
            created.CountersignHeaderId,
            TaktProcurementConstants.BusinessTypeExpense,
            businessKey,
            TaktProcurementConstants.StepNoExpense,
            inquiry?.Id,
            inquiry?.PurchaseInquiryCode);
        return created.CountersignHeaderId;
    }

    /// <summary>
    /// 幂等生成采购价格
    /// </summary>
    private async Task EnsurePurchaseConditionHeaderFromInquiryAsync(
        TaktPurchaseInquiryHeader inquiry,
        IReadOnlyList<TaktPurchaseInquiryLine> items,
        string supplierCode)
    {
        var existing = await _purchaseConditionHeaderRepository.FirstAsync(x =>
            x.PurchaseInquiryHeaderId == inquiry.Id && x.IsDeleted == 0);
        if (existing != null)
        {
            return;
        }
        var priceCode = TaktProcurementHelper.DeriveShortCode("P", inquiry.Id);
        var firstItem = items.FirstOrDefault();
        if (firstItem == null || string.IsNullOrWhiteSpace(firstItem.MaterialCode))
        {
            return;
        }
        // 新定价模型：一头一物料；询价多物料时以首行物料建档，条件行承载报价
        var createDto = new TaktPurchaseConditionHeaderCreateDto
        {
            PurchaseConditionCode = priceCode,
            SupplierCode = supplierCode,
            MaterialCode = firstItem.MaterialCode,
            PriceType = "PB00",
            ValidFrom = inquiry.InquiryDate,
            ValidTo = inquiry.QuoteDeadlineDate ?? new DateTime(9999, 12, 31, 23, 59, 59),
            PurchaseInquiryHeaderId = inquiry.Id,
            PurchaseInquiryCode = inquiry.PurchaseInquiryCode,
            Lines = items.Select((item, index) => new TaktPurchaseConditionLineCreateDto
            {
                PurchaseConditionCode = priceCode,
                PurchaseConditionSeq = (index + 1) * 10,
                PriceType = "PB00",
                ScaleBasis = "C",
                ScaleUnit = item.InquiryUnit,
                CalculationType = "A",
                Price = item.QuotedUnitPrice,
            }).ToList()
        };
        var created = await _purchaseConditionHeaderService.CreatePurchaseConditionHeaderAsync(createDto);
        await PatchPurchaseConditionHeaderSourceAsync(created.PurchaseConditionHeaderId, inquiry.Id, inquiry.PurchaseInquiryCode);
    }

    /// <summary>
    /// 幂等从询价生成采购申请
    /// </summary>
    private async Task EnsurePurchaseRequestHeaderFromInquiryAsync(
        TaktPurchaseInquiryHeader inquiry,
        IReadOnlyList<TaktPurchaseInquiryLine> items,
        TaktCountersignHeader countersignHeader)
    {
        var existingLine = await _purchaseRequestLineRepository.FirstAsync(x =>
            x.PurchaseInquiryCode == inquiry.PurchaseInquiryCode && x.IsDeleted == 0);
        var existing = existingLine == null
            ? null
            : await _purchaseRequestHeaderRepository.GetByIdAsync(existingLine.PurchaseRequestHeaderId);
        if (existing != null)
        {
            return;
        }
        var requestCode = TaktProcurementHelper.DeriveShortCode("R", inquiry.Id);
        var createDto = new TaktPurchaseRequestHeaderCreateDto
        {
            PlantCode = inquiry.PlantCode,
            PurchaseRequestCode = requestCode,
            RequestDate = DateTime.Now,
            RequiredArrivalDate = inquiry.QuoteDeadlineDate,
            RequestEmployeeId = inquiry.InquiryEmployeeId,
            RequestEmployeeName = inquiry.InquiryEmployeeName ?? string.Empty,
            TotalQuantity = inquiry.TotalQuantity,
            TotalAmount = inquiry.TotalAmount,
            RequestReason = inquiry.InquiryReason ?? countersignHeader.ApplicationReason,
            RequestStatus = 1,
            SupplierCode = inquiry.SupplierCode,
            SupplierName1 = inquiry.SupplierName1,
            Items = items.Select(item => new TaktPurchaseRequestLineCreateDto
            {
                LineNumber = item.LineNumber,
                AllocationCategory = item.AllocationCategory,
                MaterialCode = item.MaterialCode ?? string.Empty,
                MaterialDescription = item.MaterialDescription,
                MaterialSpecification = item.MaterialSpecification,
                RequestUnit = item.InquiryUnit,
                RequestQuantity = item.InquiryQuantity,
                PurchaseInquiryCode = inquiry.PurchaseInquiryCode,
                PurchaseInquiryLineNumber = item.LineNumber,
                PurchaseRequestUnitPrice = item.QuotedUnitPrice,
                TaxIncludedAmount = item.TaxIncludedAmount,
                UntaxedAmount = item.UntaxedAmount,
                TaxAmount = item.TaxAmount
            }).ToList()
        };
        var created = await _purchaseRequestHeaderService.CreatePurchaseRequestHeaderAsync(createDto);
        await PatchPurchaseRequestHeaderFromInquiryAsync(created.PurchaseRequestHeaderId, inquiry);
    }

    /// <summary>
    /// 幂等生成采购订单
    /// </summary>
    private async Task<long> EnsurePurchaseOrderHeaderFromRequestAsync(
        TaktPurchaseRequestHeader request,
        TaktPurchaseInquiryHeader inquiry)
    {
        var existingLine = await _purchaseOrderLineRepository.FirstAsync(x =>
            x.PurchaseRequestCode == request.PurchaseRequestCode && x.IsDeleted == 0);
        if (existingLine != null)
        {
            return existingLine.PurchaseOrderHeaderId;
        }
        var supplierCode = inquiry.SupplierCode ?? string.Empty;
        var supplierName = string.IsNullOrWhiteSpace(inquiry.SupplierName1)
            ? supplierCode
            : inquiry.SupplierName1;
        if (string.IsNullOrWhiteSpace(supplierCode))
        {
            throw new TaktBusinessException("来源询价缺少供应商，无法生成采购订单");
        }
        var orderCode = TaktProcurementHelper.DeriveShortCode("O", request.Id);
        var requestDto = await _purchaseRequestHeaderService.GetPurchaseRequestHeaderByIdAsync(request.Id)
            ?? throw new TaktBusinessException("采购申请不存在");
        var createDto = new TaktPurchaseOrderHeaderCreateDto
        {
            PlantCode = request.PlantCode,
            PurchaseOrderCode = orderCode,
            SupplierCode = supplierCode,
            SupplierName1 = supplierName,
            OrderDate = DateTime.Now,
            TotalQuantity = request.TotalQuantity,
            TotalAmount = request.TotalAmount,
            ActualAmount = request.TotalAmount,
            TaxAmount = 0,
            OrderStatus = 1,
            Lines = (requestDto.Items ?? []).Select(item => new TaktPurchaseOrderLineCreateDto
            {
                LineNumber = item.LineNumber,
                PurchaseRequestCode = request.PurchaseRequestCode,
                PurchaseRequestLineNumber = item.LineNumber,
                PricingConditionCode = string.IsNullOrWhiteSpace(item.PurchaseConditionCode)
                    ? request.PricingConditionCode
                    : item.PurchaseConditionCode,
                PricingConditionLineNumber = item.PurchaseConditionLineNumber,
                RequiredArrivalDate = request.RequiredArrivalDate,
                PlannedDeliveryTime = request.PlannedDeliveryTime <= 0 ? 30 : request.PlannedDeliveryTime,
                MinOrderQuantity = request.MinOrderQuantity,
                MaterialCode = item.MaterialCode ?? string.Empty,
                MaterialDescription = item.MaterialDescription,
                MaterialSpecification = item.MaterialSpecification,
                PurchaseUnit = item.RequestUnit,
                OrderQuantity = item.RequestQuantity,
                PurchaseUnitPrice = item.PurchaseRequestUnitPrice,
                TaxIncludedAmount = item.TaxIncludedAmount,
                UntaxedAmount = item.UntaxedAmount,
                TaxAmount = item.TaxAmount
            }).ToList()
        };
        var created = await _purchaseOrderHeaderService.CreatePurchaseOrderHeaderAsync(createDto);
        return created.PurchaseOrderHeaderId;
    }

    /// <summary>
    /// 幂等从订单生成费用
    /// </summary>
    private async Task<long> EnsureExpenseHeaderFromOrderAsync(
        TaktPurchaseOrderHeader order,
        TaktPurchaseRequestHeader request,
        TaktPurchaseInquiryHeader inquiry)
    {
        var existing = await _expenseRepository.FirstAsync(x =>
            x.PurchaseOrderCode == order.PurchaseOrderCode && x.IsDeleted == 0);
        if (existing != null)
        {
            return existing.Id;
        }
        var expenseCode = TaktProcurementHelper.DeriveExpenseCode(order.PurchaseOrderCode, order.Id);
        var orderDto = await _purchaseOrderHeaderService.GetPurchaseOrderHeaderByIdAsync(order.Id)
            ?? throw new TaktBusinessException("采购订单不存在");
        var expenseType = ResolveExpenseType(inquiry.PaymentMode);
        var createDto = new TaktExpenseHeaderCreateDto
        {
            ExpenseCode = expenseCode,
            ExpenseTitle = $"采购订单费用-{order.PurchaseOrderCode}",
            ExpenseType = expenseType,
            SupplierCode = order.SupplierCode,
            SupplierName1 = order.SupplierName1,
            ApplicantBy = request.RequestEmployeeId ?? inquiry.InquiryEmployeeId ?? 0,
            ExpenseAmount = order.TotalAmount,
            TaxAmount = order.TaxAmount,
            ExpenseDate = DateTime.Now,
            ApplicationReason = request.RequestReason,
            ExpenseStatus = 0,
            ExpenseLines = (orderDto.Lines ?? []).Select((item, index) => new TaktExpenseLineCreateDto
            {
                LineNumber = item.LineNumber > 0 ? item.LineNumber : (index + 1) * 10,
                AllocationCategory = "K",
                ItemName = item.MaterialDescription,
                ItemDescription = item.MaterialSpecification,
                ItemQuantity = item.OrderQuantity,
                ItemAmount = item.TaxIncludedAmount
            }).ToList()
        };
        var created = await _expenseService.CreateExpenseHeaderAsync(createDto);
        await PatchExpenseHeaderSourceAsync(created.ExpenseHeaderId, request, order);
        return created.ExpenseHeaderId;
    }

    /// <summary>
    /// 幂等从 PR 直接生成费用（不经过 PO）
    /// </summary>
    private async Task<long> EnsureExpenseHeaderFromRequestAsync(
        TaktPurchaseRequestHeader request,
        TaktPurchaseInquiryHeader inquiry,
        TaktCountersignHeader prCountersign)
    {
        var existing = await _expenseRepository.FirstAsync(x =>
            x.PurchaseRequestCode == request.PurchaseRequestCode
            && x.PurchaseOrderCode == null
            && x.IsDeleted == 0);
        if (existing != null)
        {
            return existing.Id;
        }
        var expenseCode = TaktProcurementHelper.DeriveExpenseCode(request.PurchaseRequestCode, request.Id);
        var requestDto = await _purchaseRequestHeaderService.GetPurchaseRequestHeaderByIdAsync(request.Id)
            ?? throw new TaktBusinessException("采购申请不存在");
        var expenseType = ResolveExpenseType(inquiry.PaymentMode);
        var createDto = new TaktExpenseHeaderCreateDto
        {
            ExpenseCode = expenseCode,
            ExpenseTitle = $"采购申请费用-{request.PurchaseRequestCode}",
            ExpenseType = expenseType,
            SupplierCode = inquiry.SupplierCode,
            SupplierName1 = inquiry.SupplierName1,
            ApplicantBy = request.RequestEmployeeId ?? inquiry.InquiryEmployeeId ?? 0,
            ApplicationDeptId = prCountersign.ApplicationDeptId,
            ApplicationDeptName = prCountersign.ApplicationDeptName,
            CostBearerDeptId = prCountersign.CostBearerDeptId,
            CostBearerDeptName = prCountersign.CostBearerDeptName,
            CountersignHeaderId = prCountersign.Id,
            ExpenseAmount = request.TotalAmount,
            TaxAmount = 0,
            ExpenseDate = DateTime.Now,
            ApplicationReason = request.RequestReason,
            ExpenseStatus = 0,
            ExpenseLines = (requestDto.Items ?? []).Select((item, index) => new TaktExpenseLineCreateDto
            {
                LineNumber = item.LineNumber > 0 ? item.LineNumber : (index + 1) * 10,
                AllocationCategory = item.AllocationCategory ?? "K",
                ItemName = item.MaterialDescription,
                ItemDescription = item.MaterialSpecification,
                ItemQuantity = item.RequestQuantity,
                ItemAmount = item.TaxIncludedAmount
            }).ToList()
        };
        var created = await _expenseService.CreateExpenseHeaderAsync(createDto);
        await PatchExpenseHeaderSourceAsync(created.ExpenseHeaderId, request, null);
        return created.ExpenseHeaderId;
    }

    /// <summary>
    /// 方案三：从独立会签生成费用
    /// </summary>
    private async Task<long> EnsureExpenseHeaderFromStandaloneCountersignHeaderAsync(
        TaktCountersignHeader countersignHeader,
        IReadOnlyList<TaktCountersignLine> details)
    {
        var existing = await _expenseRepository.FirstAsync(x =>
            x.CountersignHeaderId == countersignHeader.Id && x.IsDeleted == 0);
        if (existing != null)
        {
            return existing.Id;
        }
        var expenseCode = TaktProcurementHelper.DeriveExpenseCode(countersignHeader.CountersignCode, countersignHeader.Id);
        var createDto = new TaktExpenseHeaderCreateDto
        {
            ExpenseCode = expenseCode,
            ExpenseTitle = countersignHeader.CountersignTitle ?? $"会签费用-{countersignHeader.CountersignCode}",
            ExpenseType = TaktProcurementConstants.ExpenseTypeMiscPurchase,
            ApplicantBy = countersignHeader.ApplicantBy,
            ApplicantName = countersignHeader.ApplicantName,
            ApplicationDeptId = countersignHeader.ApplicationDeptId,
            ApplicationDeptName = countersignHeader.ApplicationDeptName,
            CostBearerDeptId = countersignHeader.CostBearerDeptId,
            CostBearerDeptName = countersignHeader.CostBearerDeptName,
            FileName = countersignHeader.FileName,
            AccessUrl = countersignHeader.AccessUrl,
            CountersignHeaderId = countersignHeader.Id,
            ExpenseAmount = countersignHeader.ApplicationAmount,
            TaxAmount = 0,
            ExpenseDate = DateTime.Now,
            ApplicationReason = countersignHeader.ApplicationReason,
            ExpenseStatus = 0,
            ExpenseLines = details.Select(detail => new TaktExpenseLineCreateDto
            {
                LineNumber = detail.LineNumber,
                AllocationCategory = detail.AllocationCategory,
                ItemName = detail.ItemName,
                ItemDescription = detail.ItemDescription,
                ItemQuantity = detail.ItemQuantity,
                ItemAmount = detail.ItemAmount
            }).ToList()
        };
        var created = await _expenseService.CreateExpenseHeaderAsync(createDto);
        var entity = await _expenseRepository.GetByIdAsync(created.ExpenseHeaderId);
        if (entity != null)
        {
            entity.CountersignHeaderId = countersignHeader.Id;
            await _expenseRepository.UpdateAsync(entity);
        }
        return created.ExpenseHeaderId;
    }

    /// <summary>
    /// 按付款方式解析费用类型
    /// </summary>
    private static int ResolveExpenseType(string paymentMode)
    {
        return string.Equals(
            paymentMode,
            TaktProcurementConstants.PaymentModeEmployeeReimburse,
            StringComparison.OrdinalIgnoreCase)
            ? TaktProcurementConstants.ExpenseTypeMiscPurchase
            : TaktProcurementConstants.ExpenseTypeSupplierPayment;
    }

    /// <summary>
    /// 回写会签链路字段
    /// </summary>
    private async Task PatchCountersignHeaderChainFieldsAsync(
        long countersignHeaderId,
        string businessType,
        string businessKey,
        int stepNo,
        long? purchaseInquiryHeaderId,
        string? purchaseInquiryCode)
    {
        var entity = await _countersignHeaderRepository.GetByIdAsync(countersignHeaderId);
        if (entity == null)
        {
            return;
        }
        entity.BusinessType = businessType;
        entity.BusinessKey = businessKey;
        entity.StepNo = stepNo;
        if (purchaseInquiryHeaderId.HasValue)
        {
            entity.PurchaseInquiryHeaderId = purchaseInquiryHeaderId;
            entity.PurchaseInquiryCode = purchaseInquiryCode;
        }
        await _countersignHeaderRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 回写采购价格来源询价
    /// </summary>
    private async Task PatchPurchaseConditionHeaderSourceAsync(long priceId, long inquiryId, string inquiryCode)
    {
        var entity = await _purchaseConditionHeaderRepository.GetByIdAsync(priceId);
        if (entity == null)
        {
            return;
        }
        entity.PurchaseInquiryHeaderId = inquiryId;
        entity.PurchaseInquiryCode = inquiryCode;
        await _purchaseConditionHeaderRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 从采购申请明细的来源采购询价编码解析询价
    /// </summary>
    /// <param name="requestId">采购申请主键</param>
    /// <returns>询价；明细未写来源编码时返回 null</returns>
    private async Task<TaktPurchaseInquiryHeader?> ResolveInquiryFromRequestLinesAsync(long requestId)
    {
        var lines = await _purchaseRequestLineRepository.GetListAsync(x =>
            x.PurchaseRequestHeaderId == requestId && x.IsDeleted == 0);
        var inquiryCode = lines
            .Select(x => x.PurchaseInquiryCode)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        if (string.IsNullOrWhiteSpace(inquiryCode))
        {
            return null;
        }
        return await _purchaseInquiryHeaderRepository.FirstAsync(x =>
            x.PurchaseInquiryCode == inquiryCode
            && x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.IsDeleted == 0);
    }

    /// <summary>
    /// 回写采购申请链路方案
    /// </summary>
    private async Task PatchPurchaseRequestHeaderFromInquiryAsync(
        long requestId,
        TaktPurchaseInquiryHeader inquiry)
    {
        var entity = await _purchaseRequestHeaderRepository.GetByIdAsync(requestId);
        if (entity == null)
        {
            return;
        }
        entity.ChainScheme = inquiry.ChainScheme;
        await _purchaseRequestHeaderRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 回写 PR 会签关联
    /// </summary>
    private async Task PatchPurchaseRequestHeaderCountersignHeaderAsync(long requestId, long countersignHeaderId)
    {
        var entity = await _purchaseRequestHeaderRepository.GetByIdAsync(requestId);
        if (entity == null)
        {
            return;
        }
        var countersignHeader = await _countersignHeaderRepository.GetByIdAsync(countersignHeaderId);
        entity.CountersignHeaderId = countersignHeaderId;
        entity.CountersignCode = countersignHeader?.CountersignCode;
        await _purchaseRequestHeaderRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 回写费用单来源 PR/PO
    /// </summary>
    private async Task PatchExpenseHeaderSourceAsync(
        long expenseHeaderId,
        TaktPurchaseRequestHeader request,
        TaktPurchaseOrderHeader? order)
    {
        var entity = await _expenseRepository.GetByIdAsync(expenseHeaderId);
        if (entity == null)
        {
            return;
        }
        entity.PurchaseRequestCode = request.PurchaseRequestCode;
        if (order != null)
        {
            entity.PurchaseOrderCode = order.PurchaseOrderCode;
        }
        await _expenseRepository.UpdateAsync(entity);
    }
}
