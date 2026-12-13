// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation.Chain
// 文件名称：TaktQualityChainOrchestratorService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：品质编排（工单→IPQC、销售订单→FQC）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Quality.Operation;
using Takt.Application.Services.Logistics.Quality.Operation;
using Takt.Domain.Entities.Logistics.Manufacturing.Aps;
using Takt.Domain.Entities.Logistics.Quality.Operation;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Quality.Operation.Chain;

/// <summary>
/// 品质编排服务
/// </summary>
public class TaktQualityChainOrchestratorService : TaktServiceBase, ITaktQualityChainOrchestrator
{
    private readonly ITaktCompanyRepository<TaktProductionOrder> _productionOrderRepository;
    private readonly ITaktCompanyRepository<TaktIpqcOrderHeader> _ipqcOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderHeader> _salesOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderLine> _salesOrderLineRepository;
    private readonly ITaktCompanyRepository<TaktFqcOrderHeader> _fqcOrderHeaderRepository;
    private readonly ITaktIpqcOrderHeaderService _ipqcOrderHeaderService;
    private readonly ITaktFqcOrderHeaderService _fqcOrderHeaderService;

    /// <summary>
    /// 初始化品质编排服务
    /// </summary>
    public TaktQualityChainOrchestratorService(
        ITaktCompanyRepository<TaktProductionOrder> productionOrderRepository,
        ITaktCompanyRepository<TaktIpqcOrderHeader> ipqcOrderHeaderRepository,
        ITaktCompanyRepository<TaktSalesOrderHeader> salesOrderHeaderRepository,
        ITaktCompanyRepository<TaktSalesOrderLine> salesOrderLineRepository,
        ITaktCompanyRepository<TaktFqcOrderHeader> fqcOrderHeaderRepository,
        ITaktIpqcOrderHeaderService ipqcOrderHeaderService,
        ITaktFqcOrderHeaderService fqcOrderHeaderService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _productionOrderRepository = productionOrderRepository;
        _ipqcOrderHeaderRepository = ipqcOrderHeaderRepository;
        _salesOrderHeaderRepository = salesOrderHeaderRepository;
        _salesOrderLineRepository = salesOrderLineRepository;
        _fqcOrderHeaderRepository = fqcOrderHeaderRepository;
        _ipqcOrderHeaderService = ipqcOrderHeaderService;
        _fqcOrderHeaderService = fqcOrderHeaderService;
    }

    /// <summary>
    /// 按生产工单生成 IPQC 制程检验草稿
    /// </summary>
    /// <param name="request">请求</param>
    /// <returns>IPQC 结果</returns>
    public async Task<TaktIpqcFromProductionOrderResultDto> CreateIpqcFromProductionOrderAsync(
        TaktIpqcFromProductionOrderRequestDto request)
    {
        EnsureThreeLayerContext();
        ArgumentNullException.ThrowIfNull(request);
        if (request.ProductionOrderId <= 0)
        {
            throw new TaktBusinessException("生产工单主键无效");
        }
        var order = await _productionOrderRepository.GetByIdAsync(request.ProductionOrderId);
        if (order == null || order.TenantCode != CurrentTenantCode || order.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("生产工单不存在");
        }
        var processCode = string.IsNullOrWhiteSpace(request.ProcessCode)
            ? "0001"
            : request.ProcessCode.Trim();
        if (processCode.Length > 4)
        {
            processCode = processCode[..4];
        }
        var processName = string.IsNullOrWhiteSpace(request.ProcessName)
            ? (string.IsNullOrWhiteSpace(order.WorkCenter) ? "制程检验" : order.WorkCenter!.Trim())
            : request.ProcessName.Trim();
        if (processName.Length > 70)
        {
            processName = processName[..70];
        }
        var existing = await _ipqcOrderHeaderRepository.GetListAsync(
            x => x.SourceCode == order.ProdOrderCode
                 && x.ProcessCode == processCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode);
        if (existing.Count > 0)
        {
            throw new TaktBusinessException($"工单 {order.ProdOrderCode} 工序 {processCode} 已存在 IPQC，禁止重复生成");
        }
        var qty = order.ProducedQty > 0 ? order.ProducedQty : order.ProdOrderQty;
        var createDto = new TaktIpqcOrderHeaderCreateDto
        {
            TenantCode = order.TenantCode,
            CompanyCode = order.CompanyCode,
            CultureCode = order.CultureCode,
            PlantCode = order.PlantCode,
            SourceCode = order.ProdOrderCode,
            IpqcOrderCode = "PENDING",
            ProcessCode = processCode,
            ProcessName = processName,
            InspectionDate = DateTime.Now.Date,
            TotalProductionQuantity = qty,
            JudgeStatus = 0,
            Items =
            [
                new TaktIpqcOrderLineCreateDto
                {
                    LineNumber = 10,
                    MaterialCode = order.MaterialCode,
                    MaterialDescription = string.IsNullOrWhiteSpace(order.MaterialDescription)
                        ? order.MaterialCode
                        : order.MaterialDescription,
                    ProdBatch = order.ProdBatch,
                    ProductionQuantity = qty,
                    StandardCode = "DRAFT",
                    SamplingSchemeCode = "DRAFT",
                    InspectionMethod = 0,
                    SampleQuantity = 0,
                    PlantCode = order.PlantCode,
                    CompanyCode = order.CompanyCode,
                    TenantCode = order.TenantCode,
                    CultureCode = order.CultureCode
                }
            ],
            Remark = $"From production order {order.ProdOrderCode}"
        };
        var ipqc = await _ipqcOrderHeaderService.CreateIpqcOrderHeaderAsync(createDto);
        return new TaktIpqcFromProductionOrderResultDto { IpqcOrder = ipqc };
    }

    /// <summary>
    /// 按销售订单生成 FQC 出货检验草稿
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    /// <returns>FQC 结果</returns>
    public async Task<TaktFqcFromSalesOrderResultDto> CreateFqcFromSalesOrderAsync(long salesOrderHeaderId)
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
        // FQC 必须有：已存在则返回现有（发货自动编排幂等）
        var existing = await _fqcOrderHeaderRepository.GetListAsync(
            x => x.SourceCode == so.SalesOrderCode
                 && x.TenantCode == CurrentTenantCode
                 && x.CompanyCode == CurrentCompanyCode);
        if (existing.Count > 0)
        {
            var existingDto = await _fqcOrderHeaderService.GetFqcOrderHeaderByIdAsync(existing[0].Id);
            if (existingDto == null)
            {
                throw new TaktBusinessException($"销售订单 {so.SalesOrderCode} 已存在 FQC，但读取失败");
            }
            return new TaktFqcFromSalesOrderResultDto { FqcOrder = existingDto };
        }
        var soLines = await _salesOrderLineRepository.GetListAsync(x => x.SalesOrderHeaderId == so.Id);
        if (soLines.Count == 0)
        {
            throw new TaktBusinessException("销售订单无明细，无法生成 FQC");
        }
        var items = new List<TaktFqcOrderLineCreateDto>();
        var lineNo = 0;
        decimal totalQty = 0;
        foreach (var line in soLines.OrderBy(x => x.LineNumber))
        {
            lineNo = checked(lineNo + 10);
            var qty = line.ShippedQuantity > 0 ? line.ShippedQuantity : line.OrderQuantity;
            totalQty += qty;
            items.Add(new TaktFqcOrderLineCreateDto
            {
                LineNumber = lineNo,
                MaterialCode = line.MaterialCode,
                MaterialDescription = string.IsNullOrWhiteSpace(line.MaterialDescription)
                    ? line.MaterialCode
                    : line.MaterialDescription,
                WarehouseQuantity = qty,
                StandardCode = "DRAFT",
                SamplingSchemeCode = "DRAFT",
                InspectionMethod = 0,
                SampleQuantity = 0,
                PlantCode = so.PlantCode,
                CompanyCode = so.CompanyCode,
                TenantCode = so.TenantCode,
                CultureCode = so.CultureCode
            });
        }
        var createDto = new TaktFqcOrderHeaderCreateDto
        {
            TenantCode = so.TenantCode,
            CompanyCode = so.CompanyCode,
            CultureCode = so.CultureCode,
            PlantCode = so.PlantCode,
            SourceCode = so.SalesOrderCode,
            FqcOrderCode = "PENDING",
            CustomerCode = so.CustomerCode,
            InspectionDate = DateTime.Now.Date,
            TotalWarehouseQuantity = totalQty,
            JudgeStatus = 0,
            Items = items,
            Remark = $"From sales order {so.SalesOrderCode}"
        };
        var fqc = await _fqcOrderHeaderService.CreateFqcOrderHeaderAsync(createDto);
        return new TaktFqcFromSalesOrderResultDto { FqcOrder = fqc };
    }
}
