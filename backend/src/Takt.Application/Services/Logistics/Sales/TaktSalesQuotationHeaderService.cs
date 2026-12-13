// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesQuotationHeaderService.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Application.Services.Workflow.FlowEngine.Business;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Enums;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售报价应用服务
/// </summary>
public class TaktSalesQuotationHeaderService : TaktServiceBase, ITaktSalesQuotationHeaderService
{
    private readonly ITaktApprovalRepository<TaktSalesQuotationHeader> _salesQuotationRepository;
    private readonly ITaktCompanyRepository<TaktSalesQuotationProduct> _salesQuotationProductRepository;
    private readonly ITaktCompanyRepository<TaktSalesQuotationComponent> _salesQuotationComponentRepository;
    private readonly ITaktCompanyRepository<TaktSalesQuotationOperation> _salesQuotationOperationRepository;
    private readonly ITaktCompanyRepository<TaktSalesQuotationTooling> _salesQuotationToolingRepository;
    private readonly ITaktCompanyRepository<TaktBomMaterialCostLine> _bomMaterialCostLineRepository;
    private readonly ITaktCompanyRepository<TaktBomMaterialCostHeader> _bomMaterialCostHeaderRepository;
    private readonly ITaktCompanyRepository<TaktMaterialPlant> _materialPlantRepository;
    private readonly ITaktCompanyRepository<TaktPackagingMaterial> _packagingMaterialRepository;
    private readonly ITaktApprovalRepository<TaktRoutingHeader> _routingHeaderRepository;
    private readonly ITaktCompanyRepository<TaktRoutingLine> _routingLineRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderHeader> _salesOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderLine> _salesOrderLineRepository;
    private readonly ITaktStandardOperationTimeService _standardOperationTimeService;
    private readonly TaktApprovalFlowSubmitService _approvalFlowSubmitService;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktBomMaterialCostService _bomMaterialCostService;
    private readonly ITaktSalesRoundingService _salesRoundingService;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TaktSalesQuotationHeaderService(
        ITaktApprovalRepository<TaktSalesQuotationHeader> salesQuotationRepository,
        ITaktCompanyRepository<TaktSalesQuotationProduct> salesQuotationProductRepository,
        ITaktCompanyRepository<TaktSalesQuotationComponent> salesQuotationComponentRepository,
        ITaktCompanyRepository<TaktSalesQuotationOperation> salesQuotationOperationRepository,
        ITaktCompanyRepository<TaktSalesQuotationTooling> salesQuotationToolingRepository,
        ITaktCompanyRepository<TaktBomMaterialCostLine> bomMaterialCostLineRepository,
        ITaktCompanyRepository<TaktBomMaterialCostHeader> bomMaterialCostHeaderRepository,
        ITaktCompanyRepository<TaktMaterialPlant> materialPlantRepository,
        ITaktCompanyRepository<TaktPackagingMaterial> packagingMaterialRepository,
        ITaktApprovalRepository<TaktRoutingHeader> routingHeaderRepository,
        ITaktCompanyRepository<TaktRoutingLine> routingLineRepository,
        ITaktCompanyRepository<TaktSalesOrderHeader> salesOrderHeaderRepository,
        ITaktCompanyRepository<TaktSalesOrderLine> salesOrderLineRepository,
        ITaktStandardOperationTimeService standardOperationTimeService,
        TaktApprovalFlowSubmitService approvalFlowSubmitService,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktBomMaterialCostService bomMaterialCostService,
        ITaktSalesRoundingService salesRoundingService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesQuotationRepository = salesQuotationRepository;
        _salesQuotationProductRepository = salesQuotationProductRepository;
        _salesQuotationComponentRepository = salesQuotationComponentRepository;
        _salesQuotationOperationRepository = salesQuotationOperationRepository;
        _salesQuotationToolingRepository = salesQuotationToolingRepository;
        _bomMaterialCostLineRepository = bomMaterialCostLineRepository;
        _bomMaterialCostHeaderRepository = bomMaterialCostHeaderRepository;
        _materialPlantRepository = materialPlantRepository;
        _packagingMaterialRepository = packagingMaterialRepository;
        _routingHeaderRepository = routingHeaderRepository;
        _routingLineRepository = routingLineRepository;
        _salesOrderHeaderRepository = salesOrderHeaderRepository;
        _salesOrderLineRepository = salesOrderLineRepository;
        _standardOperationTimeService = standardOperationTimeService;
        _approvalFlowSubmitService = approvalFlowSubmitService;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
        _bomMaterialCostService = bomMaterialCostService;
        _salesRoundingService = salesRoundingService;
    }

    /// <summary>
    /// 获取销售报价列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSalesQuotationHeaderDto>> GetSalesQuotationListAsync(TaktSalesQuotationHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSalesQuotationHeaderDto>.Create(
                new List<TaktSalesQuotationHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _salesQuotationRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSalesQuotationHeaderDto>.Create(
            data.Adapt<List<TaktSalesQuotationHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesQuotationHeaderDto?> GetSalesQuotationByIdAsync(long id)
    {
        var entity = await _salesQuotationRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktSalesQuotationHeaderDto>();
        await FillSalesQuotationDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取销售报价选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesQuotationOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _salesQuotationRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.QuotationStatus == 1,
            x => x.SalesQuotationCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.SalesQuotationCode,
            DictLabel = e.SalesQuotationCode,
        }).ToList();
    }

    /// <summary>
    /// 创建销售报价
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesQuotationHeaderDto> CreateSalesQuotationAsync(TaktSalesQuotationHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktSalesQuotationHeader>();
        var existingRows = await _salesQuotationRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var quotationRuleCode = string.IsNullOrWhiteSpace(dto.NumberingRuleCode)
            ? "LG-SLS-QUO"
            : dto.NumberingRuleCode.Trim();
        var quotationCodes = existingRows.Select(x => (string?)x.SalesQuotationCode);
        if (string.Equals(quotationRuleCode, "LG-SLS-QUO", StringComparison.OrdinalIgnoreCase))
        {
            quotationCodes = quotationCodes.Where(x => x != null && x.StartsWith("45", StringComparison.Ordinal));
        }
        var generated = await _numberingGenerator.GenerateNextAsync(quotationRuleCode, quotationCodes.ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("销售报价编码生成失败");
        }
        entity.SalesQuotationCode = generated.BusinessCode;
        if (!string.IsNullOrWhiteSpace(dto.PricingConditionNumberingRuleCode))
        {
            var currentYear = DateTime.Now.Year;
            var existingConditions = await _salesQuotationRepository.GetListAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
            var conditionCode = await _numberingGenerator.GenerateNextAsync(
                dto.PricingConditionNumberingRuleCode.Trim(),
                existingConditions
                    .Where(x => x.CreatedAt.Year == currentYear)
                    .Select(x => x.PricingConditionCode)
                    .ToList());
            if (string.IsNullOrWhiteSpace(conditionCode.BusinessCode))
            {
                throw new TaktBusinessException("定价条件编码生成失败");
            }
            entity.PricingConditionCode = conditionCode.BusinessCode;
        }
        else if (string.IsNullOrWhiteSpace(entity.PricingConditionCode))
        {
            throw new TaktBusinessException("定价条件编码不能为空");
        }
        if (string.IsNullOrWhiteSpace(entity.PricingProcedure))
        {
            entity.PricingProcedure = "Z10010";
        }
        var isUnique_ix_takt_logistics_sales_quotation_code_unique = await _uniqueValidator.IsUniqueAsync(
            _salesQuotationRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesQuotationCode == entity.SalesQuotationCode);
        if (!isUnique_ix_takt_logistics_sales_quotation_code_unique)
        {
            throw new TaktBusinessException("销售报价的PlantCode、SalesQuotationCode已存在");
        }
        if (entity.QuotationDate == default)
        {
            entity.QuotationDate = DateTime.Today;
        }
        if (entity.ValidFrom == default)
        {
            entity.ValidFrom = entity.QuotationDate.Date;
        }
        if (entity.ValidTo == default)
        {
            entity.ValidTo = entity.QuotationDate.Date.AddMonths(1).AddDays(-1);
        }
        if (entity.PlannedDeliveryTime <= 0)
        {
            entity.PlannedDeliveryTime = 30;
        }
        entity = await _salesQuotationRepository.CreateAsync(entity);
        await SaveSalesQuotationChildrenAsync(entity, dto);
        var appliedToolingProducts = await ApplySubmittedQuotationToolingsAsync(entity, dto);
        await RecalculateSalesQuotationCostInternalAsync(entity.Id, appliedToolingProducts);
        return await GetSalesQuotationByIdAsync(entity.Id) ?? entity.Adapt<TaktSalesQuotationHeaderDto>();
    }

    /// <summary>
    /// 更新销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesQuotationHeaderDto> UpdateSalesQuotationAsync(long id, TaktSalesQuotationHeaderUpdateDto dto)
    {
        var entity = await _salesQuotationRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售报价不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_sales_quotation_code_unique = await _uniqueValidator.IsUniqueAsync(
            _salesQuotationRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesQuotationCode == entity.SalesQuotationCode,
            id);
        if (!isUnique_ix_takt_logistics_sales_quotation_code_unique)
        {
            throw new TaktBusinessException("销售报价的PlantCode、SalesQuotationCode已存在");
        }
        await _salesQuotationRepository.UpdateAsync(entity);
        await SaveSalesQuotationChildrenAsync(entity, dto);
        var appliedToolingProducts = await ApplySubmittedQuotationToolingsAsync(entity, dto);
        await RecalculateSalesQuotationCostInternalAsync(id, appliedToolingProducts);
        return await GetSalesQuotationByIdAsync(id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <summary>
    /// 删除销售报价
    /// </summary>
    /// <param name="id">销售报价ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesQuotationByIdAsync(long id)
    {
        var entity = await _salesQuotationRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售报价不存在或已删除");
        }
        await _salesQuotationComponentRepository.DeleteAsync(x => x.SalesQuotationHeaderId == entity.Id);
        await _salesQuotationOperationRepository.DeleteAsync(x => x.SalesQuotationHeaderId == entity.Id);
        await _salesQuotationToolingRepository.DeleteAsync(x => x.SalesQuotationHeaderId == entity.Id);
        await _salesQuotationProductRepository.DeleteAsync(x => x.SalesQuotationHeaderId == entity.Id);
        var deleted = await _salesQuotationRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("销售报价不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除销售报价
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesQuotationBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSalesQuotationByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新销售报价状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesQuotationHeaderDto> UpdateSalesQuotationStatusAsync(TaktSalesQuotationHeaderStatusDto dto)
    {
        var entity = await _salesQuotationRepository.GetByIdAsync(dto.SalesQuotationHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("销售报价不存在");
        }
        entity.QuotationStatus = dto.QuotationStatus;
        await _salesQuotationRepository.UpdateAsync(entity);
        return await GetSalesQuotationByIdAsync(dto.SalesQuotationHeaderId) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSalesQuotationTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktSalesQuotationHeaderTemplateDto>(
            sheetName ?? "SalesQuotationHeaderTpl",
            fileName ?? "销售报价导入模板.xlsx");
    }

    /// <summary>
    /// 导入销售报价
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSalesQuotationAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSalesQuotationHeaderImportDto>(fileStream, sheetName ?? "SalesQuotationHeaderTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        var importSeenKeys = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktSalesQuotationHeader>();
                var importKey = $"{entity.PlantCode}|{entity.SalesQuotationCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、SalesQuotationCode）");
                }
                var isUnique_ix_takt_logistics_sales_quotation_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _salesQuotationRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.SalesQuotationCode == entity.SalesQuotationCode);
                if (!isUnique_ix_takt_logistics_sales_quotation_code_unique)
                {
                    throw new TaktBusinessException("销售报价的PlantCode、SalesQuotationCode已存在");
                }
                await _salesQuotationRepository.CreateAsync(entity);
                success += 1;
            }
            catch (Exception ex)
            {
                fail += 1;
                errors.Add($"第{i + 2}行: {ex.Message}");
            }
        }
        return (success, fail, errors);
    }

    /// <summary>
    /// 导出销售报价
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesQuotationAsync(TaktSalesQuotationHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSalesQuotationHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesQuotationHeaderExportDto>(),
                sheetName ?? "SalesQuotationHeader",
                fileName ?? "销售报价导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _salesQuotationRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesQuotationHeaderExportDto>(),
                sheetName ?? "SalesQuotationHeader",
                fileName ?? "销售报价导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSalesQuotationHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "SalesQuotationHeader",
            fileName ?? "销售报价导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废销售报价明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="salesQuotationHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkSalesQuotationProductsObsoleteAsync(long salesQuotationHeaderId)
    {
        if (salesQuotationHeaderId <= 0)
        {
            return;
        }
        var rows = await _salesQuotationProductRepository.GetListAsync(
            x => x.SalesQuotationHeaderId == salesQuotationHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _salesQuotationProductRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充销售报价详情（加载 OneToMany 子表：销售报价明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillSalesQuotationDetailsAsync(TaktSalesQuotationHeaderDto dto, TaktSalesQuotationHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 销售报价明细 → dto.Items（含作废行）；构成/工序/模具装备按同一报价头一次装入
        var items = await _salesQuotationProductRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        dto.Items = items.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationProductDto>>();
        var components = await _salesQuotationComponentRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        var productCodeById = items.ToDictionary(
            x => x.Id,
            x => (x.MaterialCode ?? string.Empty).Trim(),
            EqualityComparer<long>.Default);
        dto.Components = OrderQuotationComponentsByProductLineLevelBomItem(
                components,
                row => productCodeById.TryGetValue(row.SalesQuotationProductId, out var code) ? code : string.Empty)
            .Adapt<List<TaktSalesQuotationComponentDto>>();
        var operations = await _salesQuotationOperationRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        dto.Operations = operations.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationOperationDto>>();
        var toolings = await _salesQuotationToolingRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        dto.Toolings = toolings.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationToolingDto>>();
    }

    /// <summary>
    /// 保存销售报价子表级联（销售报价明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveSalesQuotationChildrenAsync(TaktSalesQuotationHeader entity, TaktSalesQuotationHeaderCreateDto dto)
    {
        // 销售报价明细（Items）
        List<TaktSalesQuotationProductUpdateDto>? itemsForSave;
        if (dto is TaktSalesQuotationHeaderUpdateDto updateDtoForItems && updateDtoForItems.Items != null)
        {
            itemsForSave = updateDtoForItems.Items;
        }
        else if (dto.Items != null)
        {
            itemsForSave = dto.Items.Adapt<List<TaktSalesQuotationProductUpdateDto>>();
        }
        else
        {
            itemsForSave = null;
        }
        entity.TaxCode = (entity.TaxCode ?? string.Empty).Trim();
        var taxRatePercent = await _salesRoundingService.ResolveRatePercentAsync(entity.TaxCode);
        if (itemsForSave is not { Count: > 0 })
        {
            await MarkSalesQuotationProductsObsoleteAsync(entity.Id);
            await RefreshSalesQuotationAmountAsync(entity, taxRatePercent);
            return;
        }
        {
            var existingList = await _salesQuotationProductRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktSalesQuotationProduct>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < itemsForSave.Count; i++)
            {
                var childDto = itemsForSave[i];
                childDto.SalesQuotationHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.SalesQuotationCode = entity.SalesQuotationCode;
                childDto.TaxCode = entity.TaxCode ?? string.Empty;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("销售报价明细第{i + 1}项与本次提交的其他项重复（CompanyCode、SalesQuotationHeaderId、LineNumber）");
                }
                if (childDto.SalesQuotationProductId > 0)
                {
                    if (!existingById.TryGetValue(childDto.SalesQuotationProductId, out var target))
                    {
                        throw new TaktBusinessException("销售报价明细不存在（SalesQuotationProductId={childDto.SalesQuotationProductId}）");
                    }
                    if (target.SalesQuotationHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("销售报价明细不属于当前主表（SalesQuotationProductId={childDto.SalesQuotationProductId}）");
                    }
                    submittedIds.Add(childDto.SalesQuotationProductId);
                    var isUniqueUpdate_ix_takt_logistics_sales_quotation_product_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _salesQuotationProductRepository,
                        x => x.SalesQuotationHeaderId == x.SalesQuotationHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.SalesQuotationProductId);
                    if (!isUniqueUpdate_ix_takt_logistics_sales_quotation_product_line_unique)
                    {
                        throw new TaktBusinessException("销售报价明细的SalesQuotationHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.SalesQuotationProductId;
                    target.SalesQuotationHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    target.TaxCode = entity.TaxCode;
                    _salesRoundingService.ApplySalesQuotationLine(target, taxRatePercent);
                    await _salesQuotationProductRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_sales_quotation_product_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _salesQuotationProductRepository,
                        x => x.SalesQuotationHeaderId == x.SalesQuotationHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_takt_logistics_sales_quotation_product_line_unique)
                    {
                        throw new TaktBusinessException("销售报价明细的SalesQuotationHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktSalesQuotationProduct>();
                    child.Id = 0;
                    child.SalesQuotationHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    child.TaxCode = entity.TaxCode;
                    _salesRoundingService.ApplySalesQuotationLine(child, taxRatePercent);
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _salesQuotationProductRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.SalesQuotationCode) ? entity.SalesQuotationCode : entity.Id.ToString();
                    var maxLine = existingList.Count > 0 ? existingList.Max(x => x.LineNumber) : 0;
                    var lineSeq = _lineNumberGenerator.GenerateSequence(businessCode, needLine.Count, maxLine).ToList();
                    var lineIdx = 0;
                    foreach (var child in toCreate)
                    {
                        if (child.LineNumber <= 0)
                        {
                            child.LineNumber = lineSeq[lineIdx++];
                        }
                    }
                }
                await _salesQuotationProductRepository.CreateRangeAsync(toCreate);
            }
        }
        await RefreshSalesQuotationAmountAsync(entity, taxRatePercent);
    }

    /// <summary>
    /// 按未作废明细回填报价总数量、税费总金额和三套报价金额
    /// </summary>
    /// <param name="header">销售报价</param>
    /// <param name="ratePercent">税码百分比</param>
    /// <returns>任务</returns>
    private async Task RefreshSalesQuotationAmountAsync(TaktSalesQuotationHeader header, int ratePercent)
    {
        var lines = await _salesQuotationProductRepository.GetListAsync(x => x.SalesQuotationHeaderId == header.Id && x.IsObsolete == 0);
        _salesRoundingService.ApplySalesQuotationHeader(header, lines, ratePercent);
        await _salesQuotationRepository.UpdateAsync(header);
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建销售报价查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSalesQuotationHeader, bool>> QueryExpression(TaktSalesQuotationHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSalesQuotationHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.SalesQuotationCode != null && x.SalesQuotationCode.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.CustomerName1 != null && x.CustomerName1.Contains(keywords))
                || (x.SalesGroup != null && x.SalesGroup.Contains(keywords))
                || (x.PricingProcedure != null && x.PricingProcedure.Contains(keywords))
                || (x.PricingConditionCode != null && x.PricingConditionCode.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.ExtField != null && x.ExtField.Contains(keywords))
                || (x.Remark != null && x.Remark.Contains(keywords))
            );
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CultureCode))
        {
            var cultureCode = queryDto.CultureCode;
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(cultureCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlantCode))
        {
            var plantCode = queryDto.PlantCode;
            exp = exp.And(x => x.PlantCode != null && x.PlantCode.Contains(plantCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesQuotationCode))
        {
            var salesQuotationCode = queryDto.SalesQuotationCode;
            exp = exp.And(x => x.SalesQuotationCode != null && x.SalesQuotationCode.Contains(salesQuotationCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerCode))
        {
            var customerCode = queryDto.CustomerCode;
            exp = exp.And(x => x.CustomerCode != null && x.CustomerCode.Contains(customerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerName1))
        {
            var customerName1 = queryDto.CustomerName1;
            exp = exp.And(x => x.CustomerName1 != null && x.CustomerName1.Contains(customerName1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesGroup))
        {
            var salesGroup = queryDto.SalesGroup;
            exp = exp.And(x => x.SalesGroup != null && x.SalesGroup.Contains(salesGroup));
        }

        if (queryDto?.SalesQuotationType.HasValue == true)
        {
            var salesQuotationType = queryDto.SalesQuotationType.Value;
            exp = exp.And(x => x.SalesQuotationType == salesQuotationType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PricingProcedure))
        {
            var pricingProcedure = queryDto.PricingProcedure;
            exp = exp.And(x => x.PricingProcedure != null && x.PricingProcedure.Contains(pricingProcedure));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PricingConditionCode))
        {
            var pricingConditionCode = queryDto.PricingConditionCode;
            exp = exp.And(x => x.PricingConditionCode != null && x.PricingConditionCode.Contains(pricingConditionCode));
        }

        if (queryDto?.TotalQuantity.HasValue == true)
        {
            var totalQuantity = queryDto.TotalQuantity.Value;
            exp = exp.And(x => x.TotalQuantity == totalQuantity);
        }

        if (queryDto?.DiscountAmount.HasValue == true)
        {
            var discountAmount = queryDto.DiscountAmount.Value;
            exp = exp.And(x => x.DiscountAmount == discountAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxCode))
        {
            var taxCode = queryDto.TaxCode;
            exp = exp.And(x => x.TaxCode != null && x.TaxCode.Contains(taxCode));
        }


        if (queryDto?.TaxAmount.HasValue == true)
        {
            var taxAmount = queryDto.TaxAmount.Value;
            exp = exp.And(x => x.TaxAmount == taxAmount);
        }

        if (queryDto?.HasSalesOrder.HasValue == true)
        {
            var hasSalesOrder = queryDto.HasSalesOrder.Value;
            exp = exp.And(x => x.HasSalesOrder == hasSalesOrder);
        }

        if (queryDto?.QuotationStatus.HasValue == true)
        {
            var quotationStatus = queryDto.QuotationStatus.Value;
            exp = exp.And(x => x.QuotationStatus == quotationStatus);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ExtField))
        {
            var extField = queryDto.ExtField;
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(extField));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Remark))
        {
            var remark = queryDto.Remark;
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(remark));
        }

        if (queryDto?.QuotationDateStart.HasValue == true)
        {
            var quotationDateStart = queryDto.QuotationDateStart.Value;
            exp = exp.And(x => x.QuotationDate >= quotationDateStart);
        }

        if (queryDto?.QuotationDateEnd.HasValue == true)
        {
            var quotationDateEnd = queryDto.QuotationDateEnd.Value;
            exp = exp.And(x => x.QuotationDate <= quotationDateEnd);
        }

        if (queryDto?.ValidFromStart.HasValue == true)
        {
            var validFromStart = queryDto.ValidFromStart.Value;
            exp = exp.And(x => x.ValidFrom >= validFromStart);
        }

        if (queryDto?.ValidFromEnd.HasValue == true)
        {
            var validFromEnd = queryDto.ValidFromEnd.Value;
            exp = exp.And(x => x.ValidFrom <= validFromEnd);
        }

        if (queryDto?.ValidToStart.HasValue == true)
        {
            var validToStart = queryDto.ValidToStart.Value;
            exp = exp.And(x => x.ValidTo >= validToStart);
        }

        if (queryDto?.ValidToEnd.HasValue == true)
        {
            var validToEnd = queryDto.ValidToEnd.Value;
            exp = exp.And(x => x.ValidTo <= validToEnd);
        }

        if (queryDto?.PlannedDeliveryTime.HasValue == true)
        {
            var plannedDeliveryTime = queryDto.PlannedDeliveryTime.Value;
            exp = exp.And(x => x.PlannedDeliveryTime == plannedDeliveryTime);
        }
if (queryDto?.MinOrderQuantity.HasValue == true)
        {
            var minOrderQuantity = queryDto.MinOrderQuantity.Value;
            exp = exp.And(x => x.MinOrderQuantity == minOrderQuantity);
        }

        if (queryDto?.CreatedAtStart.HasValue == true)
        {
            var createdAtStart = queryDto.CreatedAtStart.Value;
            exp = exp.And(x => x.CreatedAt >= createdAtStart);
        }

        if (queryDto?.CreatedAtEnd.HasValue == true)
        {
            var createdAtEnd = queryDto.CreatedAtEnd.Value;
            exp = exp.And(x => x.CreatedAt <= createdAtEnd);
        }

        return exp.ToExpression();
    }

    /// <summary>
    /// 是否存在任一业务查询条件（KeyWords / 字段 / 日期范围）；无参时列表与导出返回空，避免全表扫描
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>有条件为 true</returns>
    private static bool HasAnyListQueryFilter(TaktSalesQuotationHeaderQueryDto? queryDto)
    {
        if (queryDto == null)
        {
            return false;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.KeyWords))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CultureCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlantCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesQuotationCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerName1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesGroup))
        {
            return true;
        }
        if (queryDto.SalesQuotationType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PricingProcedure))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PricingConditionCode))
        {
            return true;
        }
        if (queryDto.TotalQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.DiscountAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxCode))
        {
            return true;
        }
        if (queryDto.TaxAmount.HasValue)
        {
            return true;
        }
        if (queryDto.HasSalesOrder.HasValue)
        {
            return true;
        }
        if (queryDto.QuotationStatus.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
        {
            return true;
        }
        if (queryDto.QuotationDateStart.HasValue || queryDto.QuotationDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ValidFromStart.HasValue || queryDto.ValidFromEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ValidToStart.HasValue || queryDto.ValidToEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PlannedDeliveryTime.HasValue)
        {
            return true;
        }
if (queryDto.MinOrderQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 按 BOM 构成 + 工艺路线/标准工时重算：写入 Component/Operation，汇总回填 Product（含模具装备）
    /// </summary>
    /// <param name="id">销售报价主表 Id</param>
    /// <returns>重算后的报价 DTO</returns>
    public async Task<TaktSalesQuotationHeaderDto> RecalculateSalesQuotationCostAsync(long id)
    {
        await RecalculateSalesQuotationCostInternalAsync(id);
        return await GetSalesQuotationByIdAsync(id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <summary>
    /// 按成品/半成品行获取 BOM 构成明细快照
    /// </summary>
    /// <param name="salesQuotationProductId">成品/半成品行 Id</param>
    /// <returns>BOM 构成明细</returns>
    public async Task<List<TaktSalesQuotationComponentDto>> GetSalesQuotationComponentsByProductIdAsync(long salesQuotationProductId)
    {
        var line = await _salesQuotationProductRepository.GetByIdAsync(salesQuotationProductId);
        if (line == null || line.TenantCode != CurrentTenantCode || line.CompanyCode != CurrentCompanyCode)
        {
            return new List<TaktSalesQuotationComponentDto>();
        }
        var list = await _salesQuotationComponentRepository.GetListAsync(x => x.SalesQuotationProductId == salesQuotationProductId);
        var productCode = (line.MaterialCode ?? string.Empty).Trim();
        return OrderQuotationComponentsByProductLineLevelBomItem(list, _ => productCode)
            .Adapt<List<TaktSalesQuotationComponentDto>>();
    }

    /// <summary>
    /// 按成品行获取工序快照
    /// </summary>
    public async Task<List<TaktSalesQuotationOperationDto>> GetSalesQuotationOperationsByProductIdAsync(long salesQuotationProductId)
    {
        var line = await _salesQuotationProductRepository.GetByIdAsync(salesQuotationProductId);
        if (line == null || line.TenantCode != CurrentTenantCode || line.CompanyCode != CurrentCompanyCode)
        {
            return new List<TaktSalesQuotationOperationDto>();
        }
        var list = await _salesQuotationOperationRepository.GetListAsync(x => x.SalesQuotationProductId == salesQuotationProductId);
        return list.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationOperationDto>>();
    }

    /// <summary>
    /// 按成品行获取模具装备明细
    /// </summary>
    public async Task<List<TaktSalesQuotationToolingDto>> GetSalesQuotationToolingsByProductIdAsync(long salesQuotationProductId)
    {
        var line = await _salesQuotationProductRepository.GetByIdAsync(salesQuotationProductId);
        if (line == null || line.TenantCode != CurrentTenantCode || line.CompanyCode != CurrentCompanyCode)
        {
            return new List<TaktSalesQuotationToolingDto>();
        }
        var list = await _salesQuotationToolingRepository.GetListAsync(x => x.SalesQuotationProductId == salesQuotationProductId);
        return list.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationToolingDto>>();
    }

    /// <summary>
    /// 按工厂物料预览上月 BOM 构成、标准工时与模具装备清单（不落库）
    /// </summary>
    /// <param name="materialCode">物料编码（DictValue）</param>
    /// <param name="plantCode">工厂代码（ExtValue）</param>
    /// <param name="laborHourRate">人工小时费率</param>
    /// <param name="manufacturingHourRate">制造小时费率</param>
    /// <returns>构成、工序、模具装备</returns>
    public async Task<TaktSalesQuotationMaterialBreakdownDto> PreviewSalesQuotationMaterialBreakdownAsync(
        string materialCode,
        string plantCode,
        decimal laborHourRate,
        decimal manufacturingHourRate)
    {
        EnsureThreeLayerContext();
        ArgumentException.ThrowIfNullOrWhiteSpace(materialCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(plantCode);
        var material = materialCode.Trim();
        var plant = plantCode.Trim();
        var now = DateTime.Now;
        var snapshot = await LoadPreviousMonthBomCostLinesAsync(material, plant);
        var components = BuildQuotationComponentsFromBomLines(snapshot, plant);
        var share = BuildComponentShareMap(new[]
        {
            components.Where(IsQuotationShareJudgmentComponent).Select(row => row.ComponentCode),
        });
        foreach (var component in components)
        {
            component.ComponentShareType = IsQuotationShareJudgmentComponent(component)
                ? ResolveComponentShareType(share, component.ComponentCode)
                : 0;
        }
        components = OrderQuotationComponentsByProductLineLevelBomItem(components, _ => material);
        var toolings = BuildQuotationToolingsFromBomLines(snapshot, plant);
        var opTimes = await _standardOperationTimeService.GetStandardOperationTimeByMaterialAsync(material, plant, now.Date);
        DateTime? previewCostingDate = snapshot.Count == 0 ? null : snapshot.Max(x => x.CostingDate);
        var operations = BuildQuotationOperationsFromOpTimes(opTimes, plant, material, previewCostingDate);
        var master = await LoadQuotationProductMasterAsync(material, plant, opTimes);
        return new TaktSalesQuotationMaterialBreakdownDto
        {
            MaterialDescription = master.MaterialDescription,
            MaterialSpecification = master.MaterialSpecification,
            HsCode = master.HsCode,
            SalesUnit = master.SalesUnit,
            StdMinutes = master.StdMinutes,
            StdShorts = master.StdShorts,
            GrossWeight = master.GrossWeight,
            NetWeight = master.NetWeight,
            WeightUnit = master.WeightUnit,
            Volume = master.Volume,
            VolumeUnit = master.VolumeUnit,
            ProfitCenterCode = master.ProfitCenterCode,
            Components = components,
            Operations = operations,
            Toolings = toolings,
        };
    }

    /// <summary>
    /// 按机种取成本头中的成品/半成品；includeBomDetails=true 时再带整棵 BOM、工序和去重模具装备。
    /// 上月有该机种用上月，否则用该机种最新核算月。
    /// 共通/专用仅按采购件 F 口径判定（批量空 + 生产相关=X + PCB 空 + 采购=F + 特殊采购空）。
    /// </summary>
    /// <param name="modelCode">机种编码</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="laborHourRate">人工小时费率</param>
    /// <param name="manufacturingHourRate">制造小时费率</param>
    /// <param name="includeBomDetails">是否返回构成/工序/模具装备</param>
    /// <param name="componentPageIndex">构成页码</param>
    /// <param name="componentPageSize">构成每页大小</param>
    /// <param name="shareJudgmentOnly">仅采购件 F 判定行</param>
    /// <returns>成品行、组件（当前页）、工序、模具装备</returns>
    public async Task<TaktSalesQuotationModelBreakdownDto> PreviewSalesQuotationModelBreakdownAsync(
        string modelCode,
        string plantCode,
        decimal laborHourRate,
        decimal manufacturingHourRate,
        bool includeBomDetails = true,
        int componentPageIndex = 1,
        int componentPageSize = 100,
        bool shareJudgmentOnly = false)
    {
        EnsureThreeLayerContext();
        ArgumentException.ThrowIfNullOrWhiteSpace(modelCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(plantCode);
        var model = modelCode.Trim();
        var plant = plantCode.Trim();
        var window = await _bomMaterialCostService.ResolveBomMaterialCostOptionMonthAsync(plant, model);
        var result = new TaktSalesQuotationModelBreakdownDto { ModelCode = model };
        if (window == null)
        {
            return result;
        }
        var monthStart = window.MonthStart;
        var monthEnd = window.MonthEndExclusive;
        var headers = await _bomMaterialCostHeaderRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.ModelCode == model
            && x.CostingDate >= monthStart
            && x.CostingDate < monthEnd
            && (x.MaterialType == "FERT" || x.MaterialType == "HALB"));
        var picked = headers
            .GroupBy(x => (x.ProductCode ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Key.Length > 0)
            .Select(g => g.OrderByDescending(x => x.CostingDate).ThenBy(x => x.Id).First())
            .OrderBy(x => x.ProductCode, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (picked.Count == 0)
        {
            return result;
        }
        var productCodes = picked.Select(x => x.ProductCode.Trim()).ToList();
        var lookupCodes = productCodes
            .SelectMany(TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants)
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var productCostingDay = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
        foreach (var costHeader in picked)
        {
            var code = costHeader.ProductCode.Trim();
            if (code.Length == 0)
            {
                continue;
            }
            productCostingDay[code] = TaktBomMaterialCostLineCostHelper.NormalizeCostingDate(costHeader.CostingDate);
        }
        var materialPlants = lookupCodes.Count == 0
            ? new List<TaktMaterialPlant>()
            : await _materialPlantRepository.GetListAsync(x =>
                x.PlantCode == plant && lookupCodes.Contains(x.MaterialCode));
        var packagingRows = lookupCodes.Count == 0
            ? new List<TaktPackagingMaterial>()
            : await _packagingMaterialRepository.GetListAsync(x =>
                x.PlantCode == plant && lookupCodes.Contains(x.MaterialCode));
        var today = DateTime.Now.Date;
        var now = DateTime.Now;
        var opTimesByProduct = await _standardOperationTimeService.GetStandardOperationTimeByMaterialsAsync(
            productCodes,
            plant,
            now.Date);
        var lineNumber = 10;
        foreach (var costHeader in picked)
        {
            var productCode = costHeader.ProductCode.Trim();
            var opTimes = opTimesByProduct.TryGetValue(productCode, out var cachedOps)
                ? cachedOps
                : new List<TaktStandardOperationTimeDto>();
            var master = ResolveQuotationProductMasterFromCache(
                productCode,
                materialPlants,
                packagingRows,
                opTimes);
            result.Products.Add(new TaktSalesQuotationProductDto
            {
                PlantCode = plant,
                LineNumber = lineNumber,
                ModelCode = model,
                MaterialCode = productCode,
                MaterialDescription = string.IsNullOrWhiteSpace(master.MaterialDescription)
                    ? costHeader.ProductDescription
                    : master.MaterialDescription,
                MaterialSpecification = master.MaterialSpecification,
                HsCode = master.HsCode,
                SalesUnit = string.IsNullOrWhiteSpace(master.SalesUnit) ? "PC" : master.SalesUnit,
                QuotationQuantity = 1,
                CostingDate = productCostingDay.TryGetValue(productCode, out var costingDay) && costingDay != default
                    ? costingDay
                    : today,
                StdMinutes = master.StdMinutes,
                StdShorts = master.StdShorts,
                GrossWeight = master.GrossWeight,
                NetWeight = master.NetWeight,
                WeightUnit = master.WeightUnit,
                Volume = master.Volume,
                VolumeUnit = master.VolumeUnit,
                ProfitCenterCode = master.ProfitCenterCode,
                IsObsolete = 0,
            });
            if (includeBomDetails)
            {
                productCostingDay.TryGetValue(productCode, out var productDay);
                var operations = BuildQuotationOperationsFromOpTimes(opTimes, plant, productCode, productDay == default ? null : productDay);
                foreach (var operation in operations)
            {
                operation.ProductLineNumber = lineNumber;
                result.Operations.Add(operation);
            }
            }
            lineNumber = checked(lineNumber + 10);
        }
        if (!includeBomDetails)
        {
            return result;
        }
        // 构成：GetList 按成品核算日装载（与历史口径一致），再内存排序分页只吐当前页 DTO
        var dayStarts = productCostingDay.Values.Distinct().OrderBy(d => d).ToList();
        var queryDayStart = dayStarts.Count == 0 ? monthStart : dayStarts[0];
        var queryDayEndExclusive = dayStarts.Count == 0
            ? monthEnd
            : dayStarts[^1].AddDays(1);
        var bomCandidates = lookupCodes.Count == 0 || dayStarts.Count == 0
            ? new List<TaktBomMaterialCostLine>()
            : await _bomMaterialCostLineRepository.GetListAsync(x =>
                x.PlantCode == plant
                && x.CostingDate >= queryDayStart
                && x.CostingDate < queryDayEndExclusive
                && lookupCodes.Contains(x.ProductCode));
        var variantToProduct = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in productCostingDay)
        {
            foreach (var variant in TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(pair.Key))
            {
                if (!string.IsNullOrWhiteSpace(variant) && !variantToProduct.ContainsKey(variant))
                {
                    variantToProduct[variant] = pair.Key;
                }
            }
        }
        var bomByProduct = new Dictionary<string, List<TaktBomMaterialCostLine>>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in bomCandidates)
        {
            var rawCode = (row.ProductCode ?? string.Empty).Trim();
            if (rawCode.Length == 0 || !variantToProduct.TryGetValue(rawCode, out var productKey))
            {
                continue;
            }
            if (!productCostingDay.TryGetValue(productKey, out var day)
                || TaktBomMaterialCostLineCostHelper.NormalizeCostingDate(row.CostingDate) != day)
            {
                continue;
            }
            if (!bomByProduct.TryGetValue(productKey, out var bucket))
            {
                bucket = new List<TaktBomMaterialCostLine>();
                bomByProduct[productKey] = bucket;
            }
            bucket.Add(row);
        }
        var flatBomRows = new List<(int ProductLineNumber, string ProductCode, TaktBomMaterialCostLine Bom)>();
        var shareCodeGroups = new List<List<string>>();
        var toolingPool = new List<TaktSalesQuotationToolingDto>();
        foreach (var product in result.Products.OrderBy(p => p.MaterialCode, StringComparer.OrdinalIgnoreCase))
        {
            var rawRows = bomByProduct.TryGetValue(product.MaterialCode, out var list)
                ? list
                : new List<TaktBomMaterialCostLine>();
            var snapshot = rawRows
                .GroupBy(TaktBomMaterialCostLineCostHelper.BuildComponentKey, StringComparer.Ordinal)
                .Select(g => g.OrderByDescending(r => r.Id).First())
                .ToList();
            var ordered = OrderBomLinesForQuotation(snapshot);
            var shareCodes = new List<string>();
            foreach (var bom in ordered)
            {
                flatBomRows.Add((product.LineNumber, product.MaterialCode, bom));
                if (IsQuotationShareJudgmentComponent(bom))
                {
                    shareCodes.Add(bom.ComponentCode ?? string.Empty);
                }
            }
            shareCodeGroups.Add(shareCodes);
            toolingPool.AddRange(BuildQuotationToolingsFromBomLines(ordered, plant));
        }
        var share = BuildComponentShareMap(shareCodeGroups);
        IEnumerable<(int ProductLineNumber, string ProductCode, TaktBomMaterialCostLine Bom)> scoped = flatBomRows;
        if (shareJudgmentOnly)
        {
            scoped = flatBomRows.Where(row => IsQuotationShareJudgmentComponent(row.Bom));
        }
        var orderedFlat = scoped
            .OrderBy(row => row.ProductCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(row => row.Bom.LineNumber)
            .ThenBy(row => TaktBomTreeHelper.ParseBomLevelDotDepth(row.Bom.BomLevel))
            .ThenBy(row => TaktBomTreeHelper.ParseBomLevelNumericPart(row.Bom.BomLevel))
            .ThenBy(row => row.Bom.BomLevel, StringComparer.Ordinal)
            .ThenBy(row => row.Bom.BomItemCode, StringComparer.Ordinal)
            .ToList();
        var pageIndex = TaktPagedClamp.NormalizePageIndex(componentPageIndex);
        var pageSize = TaktPagedClamp.NormalizePageSize(componentPageSize);
        result.ComponentTotal = orderedFlat.Count;
        result.ComponentPageIndex = pageIndex;
        result.ComponentPageSize = pageSize;
        var skip = checked((pageIndex - 1) * pageSize);
        var pageRows = skip >= orderedFlat.Count
            ? new List<(int ProductLineNumber, string ProductCode, TaktBomMaterialCostLine Bom)>()
            : orderedFlat.Skip(skip).Take(pageSize).ToList();
        foreach (var row in pageRows)
        {
            var component = BuildQuotationComponentFromBomLine(row.Bom, plant);
            component.ProductLineNumber = row.ProductLineNumber;
            component.ComponentShareType = IsQuotationShareJudgmentComponent(row.Bom)
                ? ResolveComponentShareType(share, row.Bom.ComponentCode)
                : 0;
            result.Components.Add(component);
        }
        var firstLineNumber = result.Products.Count == 0 ? 10 : result.Products[0].LineNumber;
        result.Toolings = toolingPool
            .Where(row => !string.IsNullOrWhiteSpace(row.ToolingCode))
            .GroupBy(row => row.ToolingCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderBy(row => row.LineNumber).First())
            .OrderBy(row => row.LineNumber)
            .ThenBy(row => row.ToolingCode, StringComparer.OrdinalIgnoreCase)
            .Select(row =>
            {
                row.ProductLineNumber = firstLineNumber;
                row.ToolingQuantity = 1m;
                return row;
            })
            .ToList();
        return result;
    }

    /// <summary>
    /// BOM 行排序：行号 → 层级深度 → 层级数值 → 层级原文 → BOM 项目号
    /// </summary>
    /// <param name="rows">BOM 行</param>
    /// <returns>排序后列表</returns>
    private static List<TaktBomMaterialCostLine> OrderBomLinesForQuotation(IEnumerable<TaktBomMaterialCostLine> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return rows
            .OrderBy(x => x.LineNumber)
            .ThenBy(x => TaktBomTreeHelper.ParseBomLevelDotDepth(x.BomLevel))
            .ThenBy(x => TaktBomTreeHelper.ParseBomLevelNumericPart(x.BomLevel))
            .ThenBy(x => x.BomLevel, StringComparer.Ordinal)
            .ThenBy(x => x.BomItemCode, StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// 单行 BOM → 报价构成 DTO（未写共通/专用；调用方补 ProductLineNumber / ComponentShareType）
    /// </summary>
    /// <param name="bom">BOM 行</param>
    /// <param name="plant">工厂</param>
    /// <returns>构成 DTO</returns>
    private static TaktSalesQuotationComponentDto BuildQuotationComponentFromBomLine(
        TaktBomMaterialCostLine bom,
        string plant)
    {
        ArgumentNullException.ThrowIfNull(bom);
        var scrapRate = TaktSalesQuotationBomCostHelper.DefaultScrapRatePercent;
        var actualQty = TaktSalesQuotationBomCostHelper.CalculateActualComponentQuantity(bom.ComponentQuantity, scrapRate);
        var costMoving = TaktSalesQuotationBomCostHelper.ApplyScrapRateToMaterialCost(
            TaktSalesQuotationBomCostHelper.CalculateMaterialLineCost(bom, TaktSalesQuotationBomCostHelper.MaterialPriceTypeMoving),
            scrapRate);
        var costPurchase = TaktSalesQuotationBomCostHelper.ApplyScrapRateToMaterialCost(
            TaktSalesQuotationBomCostHelper.CalculateMaterialLineCost(bom, TaktSalesQuotationBomCostHelper.MaterialPriceTypePurchase),
            scrapRate);
        var costStandard = TaktSalesQuotationBomCostHelper.ApplyScrapRateToMaterialCost(
            TaktSalesQuotationBomCostHelper.CalculateMaterialLineCost(bom, TaktSalesQuotationBomCostHelper.MaterialPriceTypeStandard),
            scrapRate);
        return new TaktSalesQuotationComponentDto
        {
            PlantCode = plant,
            LineNumber = bom.LineNumber,
            BomLevel = bom.BomLevel?.Trim() ?? string.Empty,
            BomItemCode = bom.BomItemCode?.Trim() ?? string.Empty,
            ComponentCode = bom.ComponentCode ?? string.Empty,
            ComponentShareType = 0,
            ComponentDescription = bom.ComponentDescription,
            ComponentQuantity = bom.ComponentQuantity,
            ScrapRate = scrapRate,
            ActualComponentQuantity = actualQty,
            BatchIndicator = bom.BatchIndicator,
            ProductionRelated = bom.ProductionRelated,
            PcbSectIndicator = bom.PcbSectIndicator,
            PurchaseType = string.IsNullOrWhiteSpace(bom.PurchaseType) ? "F" : bom.PurchaseType,
            SpecialProcurementType = bom.SpecialProcurementType,
            ProfitCenterCode = bom.ProfitCenterCode ?? string.Empty,
            SupplierCode = bom.SupplierCode ?? string.Empty,
            PurchaseGroup = bom.PurchaseGroup ?? string.Empty,
            MovingAveragePrice = bom.MovingAveragePrice,
            MovingPriceUnit = bom.MovingPriceUnit,
            StandardPrice = bom.StandardPrice,
            StandardPriceUnit = bom.StandardPriceUnit,
            NetPurchasePrice = bom.NetPurchasePrice,
            PurchasePriceUnit = bom.PurchasePriceUnit,
            ComponentMaterialCostMoving = costMoving,
            ComponentMaterialCostStandard = costStandard,
            ComponentMaterialCostPurchase = costPurchase,
            CostingDate = bom.CostingDate,
        };
    }

    private static List<TaktSalesQuotationComponentDto> BuildQuotationComponentsFromBomLines(
        IReadOnlyList<TaktBomMaterialCostLine> snapshot,
        string plant)
    {
        var components = new List<TaktSalesQuotationComponentDto>();
        foreach (var bom in snapshot)
        {
            components.Add(BuildQuotationComponentFromBomLine(bom, plant));
        }
        return components;
    }

    /// <summary>
    /// 由 BOM 行筛出模具装备清单
    /// </summary>
    /// <param name="snapshot">BOM 行</param>
    /// <param name="plant">工厂</param>
    /// <returns>模具装备列表</returns>
    private List<TaktSalesQuotationToolingDto> BuildQuotationToolingsFromBomLines(
        IReadOnlyList<TaktBomMaterialCostLine> snapshot,
        string plant)
    {
        var toolingSources = snapshot
            .Where(IsQuotationToolingCostLine)
            .GroupBy(row => (row.ComponentCode ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderBy(row => row.LineNumber).ThenBy(row => row.Id).First())
            .OrderBy(row => row.LineNumber)
            .ThenBy(row => row.ComponentCode)
            .ToList();
        var toolings = new List<TaktSalesQuotationToolingDto>();
        var toolingLineNumber = 10;
        var usedToolingLines = new HashSet<int>();
        foreach (var row in toolingSources)
        {
            toolings.Add(new TaktSalesQuotationToolingDto
            {
                PlantCode = plant,
                LineNumber = ResolveBroughtLineNumber(row.LineNumber, ref toolingLineNumber, usedToolingLines),
                ToolingCode = (row.ComponentCode ?? string.Empty).Trim(),
                ToolingDescription = row.ComponentDescription,
                ToolingQuantity = 1m,
                CostingDate = row.CostingDate,
            });
        }
        return toolings;
    }

    /// <summary>
    /// 报价工序 RoutingCode：成品物料编码 + 工作中心（标准工时源无工艺路线编码）
    /// </summary>
    /// <param name="materialCode">成品物料编码</param>
    /// <param name="workCenter">工作中心</param>
    /// <returns>快照工艺路线编码</returns>
    private static string BuildQuotationOperationRoutingCode(string materialCode, string? workCenter)
    {
        return $"{(materialCode ?? string.Empty).Trim()}{(workCenter ?? string.Empty).Trim()}";
    }

    /// <summary>
    /// 标准工时 → 报价工序（人工费/制造费落在成品行，不在工序快照）
    /// </summary>
    /// <param name="opTimes">有效标准工时</param>
    /// <param name="plant">工厂</param>
    /// <param name="materialCode">成品物料编码（生成 RoutingCode）</param>
    /// <param name="costingDate">核算日期快照</param>
    /// <returns>工序列表</returns>
    private static List<TaktSalesQuotationOperationDto> BuildQuotationOperationsFromOpTimes(
        IReadOnlyList<TaktStandardOperationTimeDto> opTimes,
        string plant,
        string materialCode,
        DateTime? costingDate = null)
    {
        var operations = new List<TaktSalesQuotationOperationDto>();
        var operationLineNumber = 10;
        foreach (var op in opTimes)
        {
            var minutes = op.ConvertedMinutes > 0 ? op.ConvertedMinutes : op.StandardMinutes;
            var workCenter = op.WorkCenter ?? string.Empty;
            operations.Add(new TaktSalesQuotationOperationDto
            {
                PlantCode = plant,
                LineNumber = operationLineNumber,
                RoutingCode = BuildQuotationOperationRoutingCode(materialCode, workCenter),
                WorkCenter = workCenter,
                OperationDesc = op.OperationDesc,
                StandardMinutes = op.StandardMinutes,
                StandardShorts = op.StandardShorts,
                ConvertedMinutes = minutes,
                CostingDate = costingDate ?? DateTime.Today,
            });
            operationLineNumber = checked(operationLineNumber + 10);
        }
        return operations;
    }

    /// <summary>
    /// 从已批量加载的工厂物料/包装行解析成品主数据
    /// </summary>
    /// <param name="materialCode">成品物料</param>
    /// <param name="materialPlants">工厂物料缓存</param>
    /// <param name="packagingRows">包装物料缓存</param>
    /// <param name="opTimes">标准工时</param>
    /// <returns>主数据回填</returns>
    private static TaktSalesQuotationMaterialBreakdownDto ResolveQuotationProductMasterFromCache(
        string materialCode,
        IReadOnlyList<TaktMaterialPlant> materialPlants,
        IReadOnlyList<TaktPackagingMaterial> packagingRows,
        IReadOnlyList<TaktStandardOperationTimeDto> opTimes)
    {
        var codes = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(materialCode).ToList();
        var codeSet = new HashSet<string>(codes, StringComparer.OrdinalIgnoreCase);
        var materialPlant = materialPlants
            .Where(x => codeSet.Contains(x.MaterialCode?.Trim() ?? string.Empty))
            .OrderByDescending(x => string.Equals(x.MaterialCode?.Trim(), materialCode, StringComparison.OrdinalIgnoreCase))
            .ThenBy(x => x.Id)
            .FirstOrDefault();
        var packaging = packagingRows
            .Where(x => codeSet.Contains(x.MaterialCode?.Trim() ?? string.Empty))
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Id)
            .FirstOrDefault();
        decimal stdMinutes = 0m;
        var stdShorts = 0;
        foreach (var op in opTimes)
        {
            var minutes = op.ConvertedMinutes > 0 ? op.ConvertedMinutes : op.StandardMinutes;
            stdMinutes += minutes;
            stdShorts = checked(stdShorts + op.StandardShorts);
        }
        return new TaktSalesQuotationMaterialBreakdownDto
        {
            MaterialDescription = materialPlant?.MaterialDescription?.Trim() ?? string.Empty,
            MaterialSpecification = materialPlant?.MaterialSpecification?.Trim() ?? string.Empty,
            SalesUnit = string.IsNullOrWhiteSpace(materialPlant?.BaseUnit) ? "PC" : materialPlant.BaseUnit.Trim(),
            ProfitCenterCode = materialPlant?.ProfitCenter?.Trim() ?? string.Empty,
            HsCode = packaging?.HsCode?.Trim() ?? string.Empty,
            GrossWeight = packaging?.GrossWeight ?? 0m,
            NetWeight = packaging?.NetWeight ?? 0m,
            WeightUnit = packaging?.WeightUnit?.Trim() ?? string.Empty,
            Volume = packaging?.BusinessVolume ?? 0m,
            VolumeUnit = packaging?.VolumeUnit?.Trim() ?? string.Empty,
            StdMinutes = stdMinutes,
            StdShorts = stdShorts,
        };
    }

    /// <summary>
    /// 构成实体默认排序：产品编码 → 行号 → 层级 → BOM 项目号
    /// </summary>
    /// <param name="rows">构成行</param>
    /// <param name="productCode">取产品编码</param>
    /// <returns>排序后列表</returns>
    private static List<TaktSalesQuotationComponent> OrderQuotationComponentsByProductLineLevelBomItem(
        IEnumerable<TaktSalesQuotationComponent> rows,
        Func<TaktSalesQuotationComponent, string> productCode)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(productCode);
        return rows
            .OrderBy(
                row => row,
                Comparer<TaktSalesQuotationComponent>.Create((left, right) =>
                    TaktBomTreeHelper.CompareProductLineLevelBomItem(
                        productCode(left),
                        left.LineNumber,
                        left.BomLevel,
                        left.BomItemCode,
                        productCode(right),
                        right.LineNumber,
                        right.BomLevel,
                        right.BomItemCode)))
            .ToList();
    }

    /// <summary>
    /// 构成 DTO 默认排序：产品编码 → 行号 → 层级 → BOM 项目号
    /// </summary>
    /// <param name="rows">构成行</param>
    /// <param name="productCode">取产品编码</param>
    /// <returns>排序后列表</returns>
    private static List<TaktSalesQuotationComponentDto> OrderQuotationComponentsByProductLineLevelBomItem(
        IEnumerable<TaktSalesQuotationComponentDto> rows,
        Func<TaktSalesQuotationComponentDto, string> productCode)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(productCode);
        return rows
            .OrderBy(
                row => row,
                Comparer<TaktSalesQuotationComponentDto>.Create((left, right) =>
                    TaktBomTreeHelper.CompareProductLineLevelBomItem(
                        productCode(left),
                        left.LineNumber,
                        left.BomLevel,
                        left.BomItemCode,
                        productCode(right),
                        right.LineNumber,
                        right.BomLevel,
                        right.BomItemCode)))
            .ToList();
    }

    /// <summary>
    /// 是否纳入共通/专用判定（与 BOM 材料成本采购件 F 口径一致：批量空、生产相关=X、PCB 空、采购=F、特殊采购空）
    /// </summary>
    /// <param name="row">BOM 成本行</param>
    /// <returns>是否判定</returns>
    private static bool IsQuotationShareJudgmentComponent(TaktBomMaterialCostLine row)
    {
        return TaktBomMaterialCostLineCostHelper.CountsTowardBomMaterialCostHeaderItem(row);
    }

    /// <summary>
    /// 是否纳入共通/专用判定（DTO 字段与 BOM 采购件 F 口径一致）
    /// </summary>
    /// <param name="row">报价构成 DTO</param>
    /// <returns>是否判定</returns>
    private static bool IsQuotationShareJudgmentComponent(TaktSalesQuotationComponentDto row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return TaktBomMaterialCostLineCostHelper.IsBatchIndicatorEmpty(row.BatchIndicator)
            && string.Equals(row.ProductionRelated?.Trim(), "X", StringComparison.OrdinalIgnoreCase)
            && TaktBomMaterialCostLineCostHelper.IsPcbSectIndicatorEmpty(row.PcbSectIndicator)
            && string.Equals(row.PurchaseType?.Trim(), "F", StringComparison.OrdinalIgnoreCase)
            && TaktBomMaterialCostLineCostHelper.IsSpecialProcurementTypeEmpty(row.SpecialProcurementType);
    }

    /// <summary>
    /// 同一机种下，仅采购件 F 口径：编码出现在两个及以上成品为共通，否则为专用。
    /// </summary>
    /// <param name="snapshots">各成品的采购件 F 组件编码</param>
    /// <returns>组件编码 → 1 共通 / 2 专用</returns>
    private static Dictionary<string, int> BuildComponentShareMap(IEnumerable<IEnumerable<string?>> snapshots)
    {
        var owners = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var seen = new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);
        var snapshotIndex = 0;
        foreach (var codes in snapshots)
        {
            snapshotIndex++;
            foreach (var raw in codes)
            {
                var code = raw?.Trim() ?? string.Empty;
                if (code.Length == 0)
                {
                    continue;
                }
                if (!seen.TryGetValue(code, out var bucket))
                {
                    bucket = new HashSet<int>();
                    seen[code] = bucket;
                }
                bucket.Add(snapshotIndex);
            }
        }
        foreach (var pair in seen)
        {
            owners[pair.Key] = pair.Value.Count >= 2 ? 1 : 2;
        }
        return owners;
    }

    /// <summary>
    /// 读取组件标识；没有统计结果时按专用（仅用于已通过采购件 F 判定的行）
    /// </summary>
    /// <param name="share">组件标识</param>
    /// <param name="componentCode">组件编码</param>
    /// <returns>1 共通，2 专用</returns>
    private static int ResolveComponentShareType(IReadOnlyDictionary<string, int>? share, string? componentCode)
    {
        var code = componentCode?.Trim() ?? string.Empty;
        if (code.Length == 0 || share == null || !share.TryGetValue(code, out var value))
        {
            return 2;
        }
        return value == 1 ? 1 : 2;
    }

    /// <summary>
    /// 取该产品成本明细。上月有成本头用上月，否则用该产品最新核算月的最后核算日。
    /// </summary>
    /// <param name="materialCode">成品物料编码</param>
    /// <param name="plantCode">工厂</param>
    /// <returns>上月最后核算日展开行</returns>
    private async Task<List<TaktBomMaterialCostLine>> LoadPreviousMonthBomCostLinesAsync(string materialCode, string plantCode)
    {
        var material = materialCode.Trim();
        var plant = plantCode.Trim();
        if (material.Length == 0 || plant.Length == 0)
        {
            return new List<TaktBomMaterialCostLine>();
        }
        var window = await _bomMaterialCostService.ResolveBomMaterialCostOptionMonthAsync(plant, null, material);
        if (window == null)
        {
            return new List<TaktBomMaterialCostLine>();
        }
        var monthStart = window.MonthStart;
        var monthEnd = window.MonthEndExclusive;
        var periodKey = window.PeriodCode;
        var lookupCodes = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(material).ToList();
        if (lookupCodes.Count == 0)
        {
            return new List<TaktBomMaterialCostLine>();
        }
        var candidates = await _bomMaterialCostLineRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.CostingDate >= monthStart
            && x.CostingDate < monthEnd
            && lookupCodes.Contains(x.ProductCode));
        return TaktBomMaterialCostLineCostHelper.ResolvePeriodSnapshot(candidates, plant, material, periodKey)
            .OrderBy(x => x.LineNumber)
            .ThenBy(x => x.ComponentCode)
            .ToList();
    }

    /// <summary>
    /// 按工厂+物料回填成品行主数据：描述/规格/单位/利润中心取工厂物料，海关与重量体积取包装物料，工时点数汇总标准工时
    /// </summary>
    /// <param name="materialCode">成品物料编码</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="opTimes">当前有效标准工时</param>
    /// <returns>成品行回填值</returns>
    private async Task<TaktSalesQuotationMaterialBreakdownDto> LoadQuotationProductMasterAsync(
        string materialCode,
        string plantCode,
        IReadOnlyList<TaktStandardOperationTimeDto> opTimes)
    {
        var codes = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(materialCode).ToList();
        TaktMaterialPlant? materialPlant = null;
        TaktPackagingMaterial? packaging = null;
        if (codes.Count > 0)
        {
            var plants = await _materialPlantRepository.GetListAsync(x =>
                x.PlantCode == plantCode && codes.Contains(x.MaterialCode));
            materialPlant = plants
                .OrderByDescending(x => string.Equals(x.MaterialCode?.Trim(), materialCode, StringComparison.OrdinalIgnoreCase))
                .ThenBy(x => x.Id)
                .FirstOrDefault();
            var packs = await _packagingMaterialRepository.GetListAsync(x =>
                x.PlantCode == plantCode && codes.Contains(x.MaterialCode));
            packaging = packs
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .FirstOrDefault();
        }
        decimal stdMinutes = 0m;
        var stdShorts = 0;
        foreach (var op in opTimes)
        {
            var minutes = op.ConvertedMinutes > 0 ? op.ConvertedMinutes : op.StandardMinutes;
            stdMinutes += minutes;
            stdShorts = checked(stdShorts + op.StandardShorts);
        }
        return new TaktSalesQuotationMaterialBreakdownDto
        {
            MaterialDescription = materialPlant?.MaterialDescription?.Trim() ?? string.Empty,
            MaterialSpecification = materialPlant?.MaterialSpecification?.Trim() ?? string.Empty,
            SalesUnit = string.IsNullOrWhiteSpace(materialPlant?.BaseUnit) ? "PC" : materialPlant.BaseUnit.Trim(),
            ProfitCenterCode = materialPlant?.ProfitCenter?.Trim() ?? string.Empty,
            HsCode = packaging?.HsCode?.Trim() ?? string.Empty,
            GrossWeight = packaging?.GrossWeight ?? 0m,
            NetWeight = packaging?.NetWeight ?? 0m,
            WeightUnit = packaging?.WeightUnit?.Trim() ?? string.Empty,
            Volume = packaging?.BusinessVolume ?? 0m,
            VolumeUnit = packaging?.VolumeUnit?.Trim() ?? string.Empty,
            StdMinutes = stdMinutes,
            StdShorts = stdShorts,
        };
    }

    /// <summary>
    /// 模具装备采购件：组件编码以 M、3M、B、E90 开头，且批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F
    /// </summary>
    /// <param name="row">上月 BOM 成本行</param>
    /// <returns>是否列入模具装备清单</returns>
    private static bool IsQuotationToolingCostLine(TaktBomMaterialCostLine row)
    {
        return TaktBomMaterialCostLineCostHelper.QualifiesForBomPriceBackfill(row)
            && IsQuotationToolingComponentCode(row.ComponentCode);
    }

    /// <summary>
    /// 模具装备组件：编码以 M、3M、B、E90 开头（3M、E90 先于单字母前缀）
    /// </summary>
    /// <param name="componentCode">组件编码</param>
    /// <returns>是否模具装备编码</returns>
    private static bool IsQuotationToolingComponentCode(string? componentCode)
    {
        var code = componentCode?.Trim() ?? string.Empty;
        if (code.Length == 0)
        {
            return false;
        }
        return code.StartsWith("3M", StringComparison.OrdinalIgnoreCase)
            || code.StartsWith("E90", StringComparison.OrdinalIgnoreCase)
            || code.StartsWith("M", StringComparison.OrdinalIgnoreCase)
            || code.StartsWith("B", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 保存成品行模具装备明细（整表替换）并触发重算
    /// </summary>
    public async Task<TaktSalesQuotationHeaderDto> SaveSalesQuotationToolingsAsync(TaktSalesQuotationToolingSaveDto dto)
    {
        EnsureThreeLayerContext();
        var product = await _salesQuotationProductRepository.GetByIdAsync(dto.SalesQuotationProductId);
        if (product == null || product.TenantCode != CurrentTenantCode || product.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售报价产品不存在");
        }
        var header = await _salesQuotationRepository.GetByIdAsync(product.SalesQuotationHeaderId)
            ?? throw new TaktBusinessException("销售报价不存在");
        await _salesQuotationToolingRepository.DeleteAsync(x => x.SalesQuotationProductId == product.Id);
        var items = dto.Items ?? new List<TaktSalesQuotationToolingItemDto>();
        var toolings = new List<TaktSalesQuotationTooling>();
        var lineNumber = 10;
        var usedToolingLines = new HashSet<int>();
        decimal toolingCostSum = 0m;
        foreach (var item in items)
        {
            var code = (item.ToolingCode ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(code)
                && item.ToolingUnitPrice == 0
                && item.AmortizationQuantity == 0
                && item.UnitToolingCost == 0)
            {
                continue;
            }
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new TaktBusinessException("模具装备编码不能为空");
            }
            var qty = 1m;
            var unitPrice = item.ToolingUnitPrice < 0 ? 0 : item.ToolingUnitPrice;
            var amount = item.ToolingAmount < 0 ? 0 : item.ToolingAmount;
            var amort = item.AmortizationQuantity < 0 ? 0 : item.AmortizationQuantity;
            var unitToolingCost = item.UnitToolingCost < 0 ? 0 : item.UnitToolingCost;
            toolingCostSum += unitToolingCost;
            toolings.Add(new TaktSalesQuotationTooling
            {
                TenantCode = header.TenantCode,
                CompanyCode = header.CompanyCode,
                CultureCode = header.CultureCode,
                PlantCode = string.IsNullOrWhiteSpace(product.PlantCode) ? header.PlantCode : product.PlantCode,
                SalesQuotationHeaderId = header.Id,
                SalesQuotationProductId = product.Id,
                SalesQuotationCode = header.SalesQuotationCode,
                LineNumber = ResolveBroughtLineNumber(item.LineNumber, ref lineNumber, usedToolingLines),
                ToolingCode = code,
                ToolingDescription = item.ToolingDescription,
                ToolingQuantity = qty,
                ToolingUnitPrice = unitPrice,
                ToolingAmount = amount,
                AmortizationQuantity = amort,
                UnitToolingCost = unitToolingCost,
                CostingDate = item.CostingDate ?? product.CostingDate,
            });
        }
        if (toolings.Count > 0)
        {
            await _salesQuotationToolingRepository.CreateRangeAsync(toolings);
        }
        product.ToolingCost = TaktBomMaterialCostLineCostHelper.RoundCost(toolingCostSum);
        await _salesQuotationProductRepository.UpdateAsync(product);
        await RecalculateSalesQuotationCostInternalAsync(header.Id, new HashSet<long> { product.Id });
        return await GetSalesQuotationByIdAsync(header.Id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <summary>
    /// 更新产品行利润率并触发重算
    /// </summary>
    public async Task<TaktSalesQuotationHeaderDto> UpdateSalesQuotationProductProfitRateAsync(TaktSalesQuotationProductProfitDto dto)
    {
        var product = await _salesQuotationProductRepository.GetByIdAsync(dto.SalesQuotationProductId);
        if (product == null || product.TenantCode != CurrentTenantCode || product.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售报价产品不存在");
        }
        product.ProfitRate = dto.ProfitRate < 0 ? 0 : dto.ProfitRate;
        await _salesQuotationProductRepository.UpdateAsync(product);
        return await RecalculateSalesQuotationCostAsync(product.SalesQuotationHeaderId);
    }

    /// <summary>
    /// 提交销售报价审批
    /// </summary>
    public async Task<TaktSalesQuotationHeaderDto> SubmitSalesQuotationForApprovalAsync(long id)
    {
        var header = await _salesQuotationRepository.GetByIdAsync(id);
        if (header == null || header.TenantCode != CurrentTenantCode || header.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售报价不存在");
        }
        if (header.ApprovalStatus == (int)TaktApprovalStatus.InProgress)
        {
            throw new TaktBusinessException("销售报价审批中，请勿重复提交");
        }
        if (header.ApprovalStatus == (int)TaktApprovalStatus.Approved)
        {
            throw new TaktBusinessException("销售报价已审批通过");
        }
        var instance = await _approvalFlowSubmitService.SubmitForApprovalByTableAsync(
            "takt_logistics_sales_quotation_header",
            id);
        header = await _salesQuotationRepository.GetByIdAsync(id)
            ?? throw new TaktBusinessException("销售报价不存在");
        header.ApprovalStatus = (int)TaktApprovalStatus.InProgress;
        header.FlowInstanceId = instance.FlowInstanceId;
        header.InitiatedAt = DateTime.Now;
        await _salesQuotationRepository.UpdateAsync(header);
        return await GetSalesQuotationByIdAsync(id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <summary>
    /// 客户确认（报价状态→已接受）
    /// </summary>
    public async Task<TaktSalesQuotationHeaderDto> ConfirmSalesQuotationAsync(long id)
    {
        var header = await _salesQuotationRepository.GetByIdAsync(id);
        if (header == null || header.TenantCode != CurrentTenantCode || header.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售报价不存在");
        }
        if (header.ApprovalStatus != (int)TaktApprovalStatus.Approved)
        {
            throw new TaktBusinessException("仅审批已通过的报价可客户确认");
        }
        header.QuotationStatus = 2;
        await _salesQuotationRepository.UpdateAsync(header);
        return await GetSalesQuotationByIdAsync(id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <summary>
    /// 报价转销售订单
    /// </summary>
    public async Task<TaktSalesQuotationHeaderDto> ConvertSalesQuotationToOrderAsync(TaktSalesQuotationConvertToOrderDto dto)
    {
        EnsureThreeLayerContext();
        var header = await _salesQuotationRepository.GetByIdAsync(dto.SalesQuotationHeaderId);
        if (header == null || header.TenantCode != CurrentTenantCode || header.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售报价不存在");
        }
        if (header.QuotationStatus != 2)
        {
            throw new TaktBusinessException("仅客户已接受的报价可转销售订单");
        }
        var products = await _salesQuotationProductRepository.GetListAsync(x =>
            x.SalesQuotationHeaderId == header.Id && x.IsObsolete == 0);
        if (products.Count == 0)
        {
            throw new TaktBusinessException("报价无有效产品行，无法转订单");
        }
        var orderYear = DateTime.Now.Year;
        var existingOrders = await _salesOrderHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            "LG-SLS-ORD",
            existingOrders.Where(x => x.CreatedAt.Year == orderYear).Select(x => (string?)x.SalesOrderCode).ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("销售订单编码生成失败");
        }
        var dealTotal = Math.Round(products.Sum(p => p.UntaxedAmount), 2, MidpointRounding.AwayFromZero);
        var order = new TaktSalesOrderHeader
        {
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode,
            CultureCode = header.CultureCode,
            PlantCode = header.PlantCode,
            SalesOrderCode = generated.BusinessCode,
            CustomerCode = header.CustomerCode,
            CustomerName1 = header.CustomerName1,
            OrderDate = DateTime.Now,
            SalesGroup = header.SalesGroup,
            SalesOrderType = "Z800",
            PricingProcedure = header.PricingProcedure,
            CurrencyCode = header.CurrencyCode,
            TaxCode = string.IsNullOrWhiteSpace(header.TaxCode) ? "J2" : header.TaxCode.Trim(),
            TotalQuantity = header.TotalQuantity,
            TotalAmount = dealTotal,
            OrderStatus = 0,
        };
        var taxRatePercent = await _salesRoundingService.ResolveRatePercentAsync(order.TaxCode);
        order = await _salesOrderHeaderRepository.CreateAsync(order);
        var orderLines = new List<TaktSalesOrderLine>();
        var lineNo = 10;
        foreach (var p in products.OrderBy(x => x.LineNumber))
        {
            var orderLine = new TaktSalesOrderLine
            {
                TenantCode = header.TenantCode,
                CompanyCode = header.CompanyCode,
                CultureCode = header.CultureCode,
                PlantCode = header.PlantCode,
                SalesOrderHeaderId = order.Id,
                SalesOrderCode = order.SalesOrderCode,
                LineNumber = lineNo,
                SalesQuotationCode = header.SalesQuotationCode,
                SalesQuotationLineNumber = p.LineNumber,
                PlannedDeliveryTime = header.PlannedDeliveryTime <= 0 ? 30 : header.PlannedDeliveryTime,
                MinOrderQuantity = header.MinOrderQuantity,
                MaterialCode = p.MaterialCode,
                MaterialDescription = p.MaterialDescription,
                MaterialSpecification = p.MaterialSpecification,
                SalesUnit = p.SalesUnit,
                OrderQuantity = p.QuotationQuantity,
                PricingConditionCode = header.PricingConditionCode,
                TargetQuantity = p.QuotationQuantity,
                SalesPerUnit = p.SalesPerUnit <= 0 ? 1 : p.SalesPerUnit,
                SalesUnitPrice = p.QuotationUnitPrice,
                UntaxedAmount = p.UntaxedAmount,
                SalesAmount = p.UntaxedAmount,
                GrossWeight = p.GrossWeight,
                NetWeight = p.NetWeight,
                WeightUnit = p.WeightUnit,
                Volume = p.Volume,
                VolumeUnit = p.VolumeUnit,
                ProfitCenterCode = p.ProfitCenterCode,
                DeliveryStatus = 0,
                IsObsolete = 0,
            };
            _salesRoundingService.ApplySalesLine(orderLine, taxRatePercent);
            orderLines.Add(orderLine);
            lineNo = checked(lineNo + 10);
        }
        _salesRoundingService.ApplySalesOrderHeader(order, orderLines);
        await _salesOrderHeaderRepository.UpdateAsync(order);
        if (orderLines.Count > 0)
        {
            await _salesOrderLineRepository.CreateRangeAsync(orderLines);
        }
        header.HasSalesOrder = 1;
        await _salesQuotationRepository.UpdateAsync(header);
        return await GetSalesQuotationByIdAsync(header.Id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <summary>
    /// 重算整单：组件 + 工序 + 成本测算主从 + 利润建议价回填产品行
    /// </summary>
    /// <param name="headerId">报价主表 Id</param>
    /// <param name="toolingListsAlreadyApplied">已按用户清单写入模具装备的成品行；这些行清单为空时不再按 BOM 补回</param>
    private async Task RecalculateSalesQuotationCostInternalAsync(long headerId, IReadOnlySet<long>? toolingListsAlreadyApplied = null)
    {
        var header = await _salesQuotationRepository.GetByIdAsync(headerId);
        if (header == null)
        {
            throw new TaktBusinessException("销售报价不存在");
        }
        var lines = await _salesQuotationProductRepository.GetListAsync(x => x.SalesQuotationHeaderId == headerId && x.IsObsolete == 0);
        await _salesQuotationComponentRepository.DeleteAsync(x => x.SalesQuotationHeaderId == headerId);
        await _salesQuotationOperationRepository.DeleteAsync(x => x.SalesQuotationHeaderId == headerId);
        var costingAsOf = header.QuotationDate;
        decimal quotationAmountMoving = 0m;
        decimal quotationAmountStandard = 0m;
        decimal quotationAmountPurchase = 0m;
        var orderedLines = lines.OrderBy(x => x.LineNumber).ToList();
        var snapshots = new List<List<TaktBomMaterialCostLine>>();
        foreach (var line in orderedLines)
        {
            var plantCode = string.IsNullOrWhiteSpace(line.PlantCode) ? header.PlantCode : line.PlantCode;
            snapshots.Add(await LoadPreviousMonthBomCostLinesAsync(line.MaterialCode ?? string.Empty, plantCode));
        }
        // 共通/专用只在成本参与行（空批量 + 生产相关 X + 空 PCB + 采购 F + 空特殊采购）上统计
        var componentShare = BuildComponentShareMap(
            snapshots.Select(rows =>
                TaktBomMaterialCostLineCostHelper.FilterBomMaterialCostLineRows(rows).Select(row => row.ComponentCode)));
        var toolingSource = snapshots.SelectMany(rows => rows).ToList();
        for (var index = 0; index < orderedLines.Count; index++)
        {
            await RecalculateOneSalesQuotationProductCostAsync(
                header,
                orderedLines[index],
                costingAsOf,
                toolingListsAlreadyApplied,
                snapshots[index],
                componentShare,
                index == 0,
                toolingSource);
            quotationAmountMoving += orderedLines[index].MaterialCostMoving * orderedLines[index].QuotationQuantity;
            quotationAmountStandard += orderedLines[index].MaterialCostStandard * orderedLines[index].QuotationQuantity;
            quotationAmountPurchase += orderedLines[index].MaterialCostPurchase * orderedLines[index].QuotationQuantity;
        }
        header.QuotationAmountMoving = TaktBomMaterialCostLineCostHelper.RoundCost(quotationAmountMoving);
        header.QuotationAmountStandard = TaktBomMaterialCostLineCostHelper.RoundCost(quotationAmountStandard);
        header.QuotationAmountPurchase = TaktBomMaterialCostLineCostHelper.RoundCost(quotationAmountPurchase);
        var ratePercent = await _salesRoundingService.ResolveRatePercentAsync(header.TaxCode);
        _salesRoundingService.ApplySalesQuotationHeader(header, orderedLines, ratePercent);
        await _salesQuotationRepository.UpdateAsync(header);
    }

    /// <summary>
    /// 重算单行：写入 Component/Operation，汇总材料/人工/制造/辅费/利润回填 Product
    /// </summary>
    private async Task RecalculateOneSalesQuotationProductCostAsync(
        TaktSalesQuotationHeader header,
        TaktSalesQuotationProduct line,
        DateTime costingAsOf,
        IReadOnlySet<long>? toolingListsAlreadyApplied = null,
        IReadOnlyList<TaktBomMaterialCostLine>? bomRows = null,
        IReadOnlyDictionary<string, int>? componentShare = null,
        bool seedToolings = true,
        IReadOnlyList<TaktBomMaterialCostLine>? toolingSourceRows = null)
    {
        var plantCode = string.IsNullOrWhiteSpace(line.PlantCode) ? header.PlantCode : line.PlantCode;
        var productCode = line.MaterialCode?.Trim() ?? string.Empty;
        var preservedProfitRate = line.ProfitRate;
        bomRows ??= await LoadPreviousMonthBomCostLinesAsync(productCode, plantCode);
        DateTime? hitCostingDate = bomRows.Count == 0 ? null : bomRows.Max(x => x.CostingDate);
        var components = new List<TaktSalesQuotationComponent>();
        decimal materialCostStandard = 0m;
        decimal materialCostMoving = 0m;
        decimal materialCostPurchase = 0m;
        // 整棵 BOM 展开落库；材料成本与共通/专用仅采购件 F 口径参与
        foreach (var bom in bomRows)
        {
            var scrapRate = TaktSalesQuotationBomCostHelper.DefaultScrapRatePercent;
            var actualQty = TaktSalesQuotationBomCostHelper.CalculateActualComponentQuantity(bom.ComponentQuantity, scrapRate);
            var costMoving = TaktSalesQuotationBomCostHelper.ApplyScrapRateToMaterialCost(
                TaktSalesQuotationBomCostHelper.CalculateMaterialLineCost(bom, TaktSalesQuotationBomCostHelper.MaterialPriceTypeMoving),
                scrapRate);
            var costPurchase = TaktSalesQuotationBomCostHelper.ApplyScrapRateToMaterialCost(
                TaktSalesQuotationBomCostHelper.CalculateMaterialLineCost(bom, TaktSalesQuotationBomCostHelper.MaterialPriceTypePurchase),
                scrapRate);
            var costStandard = TaktSalesQuotationBomCostHelper.ApplyScrapRateToMaterialCost(
                TaktSalesQuotationBomCostHelper.CalculateMaterialLineCost(bom, TaktSalesQuotationBomCostHelper.MaterialPriceTypeStandard),
                scrapRate);
            var isShareJudgment = IsQuotationShareJudgmentComponent(bom);
            if (isShareJudgment)
            {
                materialCostMoving += costMoving;
                materialCostPurchase += costPurchase;
                materialCostStandard += costStandard;
            }
            var movingUnit = bom.MovingPriceUnit <= 0 ? 1 : bom.MovingPriceUnit;
            var purchaseUnit = bom.PurchasePriceUnit <= 0 ? 1 : bom.PurchasePriceUnit;
            components.Add(new TaktSalesQuotationComponent
            {
                TenantCode = header.TenantCode,
                CompanyCode = header.CompanyCode,
                CultureCode = header.CultureCode,
                PlantCode = plantCode,
                SalesQuotationHeaderId = header.Id,
                SalesQuotationProductId = line.Id,
                SalesQuotationCode = header.SalesQuotationCode,
                LineNumber = bom.LineNumber,
                BomLevel = bom.BomLevel?.Trim() ?? string.Empty,
                BomItemCode = bom.BomItemCode?.Trim() ?? string.Empty,
                ComponentCode = bom.ComponentCode,
                ComponentShareType = isShareJudgment
                    ? ResolveComponentShareType(componentShare, bom.ComponentCode)
                    : 0,
                ComponentDescription = bom.ComponentDescription,
                ComponentQuantity = bom.ComponentQuantity,
                ScrapRate = scrapRate,
                ActualComponentQuantity = actualQty,
                BatchIndicator = bom.BatchIndicator,
                ProductionRelated = bom.ProductionRelated,
                PcbSectIndicator = bom.PcbSectIndicator,
                PurchaseType = string.IsNullOrWhiteSpace(bom.PurchaseType) ? "F" : bom.PurchaseType,
                SpecialProcurementType = bom.SpecialProcurementType,
                ProfitCenterCode = bom.ProfitCenterCode ?? string.Empty,
                SupplierCode = bom.SupplierCode ?? string.Empty,
                PurchaseGroup = bom.PurchaseGroup ?? string.Empty,
                MovingAveragePrice = bom.MovingAveragePrice,
                MovingPriceUnit = movingUnit,
                StandardPrice = bom.MovingAveragePrice,
                StandardPriceUnit = movingUnit,
                NetPurchasePrice = bom.NetPurchasePrice,
                PurchasePriceUnit = purchaseUnit,
                ComponentMaterialCostMoving = costMoving,
                ComponentMaterialCostStandard = costStandard,
                ComponentMaterialCostPurchase = costPurchase,
                CostingDate = bom.CostingDate,
            });
        }
        components = OrderQuotationComponentsByProductLineLevelBomItem(components, _ => productCode);
        if (components.Count > 0)
        {
            await _salesQuotationComponentRepository.CreateRangeAsync(components);
            components = await _salesQuotationComponentRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        }
        var operations = await BuildSalesQuotationOperationsAsync(header, line, plantCode, productCode, costingAsOf, hitCostingDate);
        if (operations.Count > 0)
        {
            await _salesQuotationOperationRepository.CreateRangeAsync(operations);
            operations = await _salesQuotationOperationRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        }
        decimal stdMinutes = 0m;
        var stdShorts = 0;
        foreach (var op in operations)
        {
            var minutes = op.ConvertedMinutes > 0 ? op.ConvertedMinutes : op.StandardMinutes;
            stdMinutes += minutes;
            stdShorts = checked(stdShorts + op.StandardShorts);
        }
        var laborCost = TaktBomMaterialCostLineCostHelper.RoundCost(
            TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(stdMinutes, header.LaborHourRate));
        var manufacturingCost = TaktBomMaterialCostLineCostHelper.RoundCost(
            TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(stdMinutes, header.ManufacturingHourRate));
        materialCostStandard = TaktBomMaterialCostLineCostHelper.RoundCost(materialCostStandard);
        materialCostMoving = TaktBomMaterialCostLineCostHelper.RoundCost(materialCostMoving);
        materialCostPurchase = TaktBomMaterialCostLineCostHelper.RoundCost(materialCostPurchase);
        await SyncQuotationToolingsFromBomAsync(header, line, plantCode, toolingSourceRows ?? bomRows, toolingListsAlreadyApplied, seedToolings);
        var toolings = await _salesQuotationToolingRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        var toolingCost = TaktBomMaterialCostLineCostHelper.RoundCost(toolings.Sum(x => x.UnitToolingCost));
        line.ToolingCost = toolingCost;
        var unitCostStandard = TaktSalesQuotationBomCostHelper.ComposeUnitCost(
            materialCostStandard,
            laborCost,
            manufacturingCost,
            line.PackagingCost,
            line.TransportationCost,
            line.CustomsCost,
            toolingCost,
            line.DevelopmentCost,
            line.ManagementCost,
            line.RiskCost);
        var unitCostMoving = TaktSalesQuotationBomCostHelper.ComposeUnitCost(
            materialCostMoving,
            laborCost,
            manufacturingCost,
            line.PackagingCost,
            line.TransportationCost,
            line.CustomsCost,
            toolingCost,
            line.DevelopmentCost,
            line.ManagementCost,
            line.RiskCost);
        var unitCostPurchase = TaktSalesQuotationBomCostHelper.ComposeUnitCost(
            materialCostPurchase,
            laborCost,
            manufacturingCost,
            line.PackagingCost,
            line.TransportationCost,
            line.CustomsCost,
            toolingCost,
            line.DevelopmentCost,
            line.ManagementCost,
            line.RiskCost);
        var profitRate = preservedProfitRate < 0 ? 0 : preservedProfitRate;
        var profitAmountStandard = TaktBomMaterialCostLineCostHelper.RoundCost(unitCostStandard * profitRate / 100m);
        var profitAmountMoving = TaktBomMaterialCostLineCostHelper.RoundCost(unitCostMoving * profitRate / 100m);
        var profitAmountPurchase = TaktBomMaterialCostLineCostHelper.RoundCost(unitCostPurchase * profitRate / 100m);
        var suggestedStandard = TaktBomMaterialCostLineCostHelper.RoundCost(unitCostStandard + profitAmountStandard);
        var suggestedMoving = TaktBomMaterialCostLineCostHelper.RoundCost(unitCostMoving + profitAmountMoving);
        var suggestedPurchase = TaktBomMaterialCostLineCostHelper.RoundCost(unitCostPurchase + profitAmountPurchase);
        line.StdMinutes = stdMinutes;
        line.StdShorts = stdShorts;
        line.MaterialCostStandard = materialCostStandard;
        line.MaterialCostMoving = materialCostMoving;
        line.MaterialCostPurchase = materialCostPurchase;
        line.LaborCost = laborCost;
        line.ManufacturingCost = manufacturingCost;
        line.UnitCostStandard = unitCostStandard;
        line.UnitCostMoving = unitCostMoving;
        line.UnitCostPurchase = unitCostPurchase;
        line.ProfitRate = profitRate;
        line.ProfitAmountStandard = profitAmountStandard;
        line.ProfitAmountMoving = profitAmountMoving;
        line.ProfitAmountPurchase = profitAmountPurchase;
        line.SuggestedUnitPriceStandard = suggestedStandard;
        line.SuggestedUnitPriceMoving = suggestedMoving;
        line.SuggestedUnitPricePurchase = suggestedPurchase;
        line.QuotationUnitPriceStandard = suggestedStandard;
        line.QuotationUnitPriceMoving = suggestedMoving;
        line.QuotationUnitPricePurchase = suggestedPurchase;
        line.CostingDate = hitCostingDate ?? costingAsOf.Date;
        if (line.IsPriceOverridden != 1)
        {
            line.QuotationUnitPrice = suggestedMoving;
        }
        var ratePercent = await _salesRoundingService.ResolveRatePercentAsync(header.TaxCode);
        _salesRoundingService.ApplySalesQuotationLine(line, ratePercent);
        await _salesQuotationProductRepository.UpdateAsync(line);
    }

    /// <summary>
    /// 行号优先用来源行号（BOM 成本行或已保存行）；来源为空或本批重复时按步长 10 生成
    /// </summary>
    /// <param name="sourceLineNumber">来源行号</param>
    /// <param name="nextGenerated">下一条生成行号</param>
    /// <param name="used">本批已占用行号</param>
    /// <returns>写入用行号</returns>
    private static int ResolveBroughtLineNumber(int sourceLineNumber, ref int nextGenerated, HashSet<int> used)
    {
        var candidate = sourceLineNumber > 0 ? sourceLineNumber : nextGenerated;
        while (!used.Add(candidate))
        {
            candidate = nextGenerated;
            nextGenerated = checked(nextGenerated + 10);
        }
        if (candidate >= nextGenerated)
        {
            nextGenerated = checked(candidate + 10);
        }
        return candidate;
    }

    /// <summary>
    /// 把表单提交的模具装备清单写到对应成品行。数量固定为 1。清单可以是空的，表示用户已全部删除。
    /// </summary>
    /// <param name="entity">报价主表</param>
    /// <param name="dto">创建或更新 DTO</param>
    /// <returns>已按提交清单落库的成品行 Id</returns>
    private async Task<HashSet<long>> ApplySubmittedQuotationToolingsAsync(
        TaktSalesQuotationHeader entity,
        TaktSalesQuotationHeaderCreateDto dto)
    {
        var applied = new HashSet<long>();
        var lineNumbers = dto.SubmittedToolingLineNumbers;
        if (lineNumbers == null || lineNumbers.Count == 0)
        {
            return applied;
        }
        var products = await _salesQuotationProductRepository.GetListAsync(
            x => x.SalesQuotationHeaderId == entity.Id && x.IsObsolete == 0);
        var productByLine = products
            .GroupBy(x => x.LineNumber)
            .ToDictionary(g => g.Key, g => g.First());
        var submitted = dto.Toolings ?? new List<TaktSalesQuotationToolingSubmitDto>();
        foreach (var lineNumber in lineNumbers.Distinct())
        {
            if (!productByLine.TryGetValue(lineNumber, out var product))
            {
                continue;
            }
            applied.Add(product.Id);
            await _salesQuotationToolingRepository.DeleteAsync(x => x.SalesQuotationProductId == product.Id);
            var rows = submitted.Where(x => x.ProductLineNumber == lineNumber).ToList();
            var toolings = new List<TaktSalesQuotationTooling>();
            var seq = 10;
            var usedToolingLines = new HashSet<int>();
            foreach (var item in rows)
            {
                var code = (item.ToolingCode ?? string.Empty).Trim();
                if (code.Length == 0)
                {
                    continue;
                }
                var unitPrice = item.ToolingUnitPrice < 0m ? 0m : item.ToolingUnitPrice;
                var amort = item.AmortizationQuantity < 0m ? 0m : item.AmortizationQuantity;
                var amount = item.ToolingAmount < 0m ? 0m : item.ToolingAmount;
                var unitToolingCost = item.UnitToolingCost < 0m ? 0m : item.UnitToolingCost;
                toolings.Add(new TaktSalesQuotationTooling
                {
                    TenantCode = entity.TenantCode,
                    CompanyCode = entity.CompanyCode,
                    CultureCode = entity.CultureCode,
                    PlantCode = string.IsNullOrWhiteSpace(product.PlantCode) ? entity.PlantCode : product.PlantCode,
                    SalesQuotationHeaderId = entity.Id,
                    SalesQuotationProductId = product.Id,
                    SalesQuotationCode = entity.SalesQuotationCode,
                    LineNumber = ResolveBroughtLineNumber(item.LineNumber, ref seq, usedToolingLines),
                    ToolingCode = code,
                    ToolingDescription = item.ToolingDescription,
                    ToolingQuantity = 1m,
                    ToolingUnitPrice = unitPrice,
                    ToolingAmount = amount,
                    AmortizationQuantity = amort,
                    UnitToolingCost = unitToolingCost,
                    CostingDate = item.CostingDate ?? product.CostingDate,
                });
            }
            if (toolings.Count > 0)
            {
                await _salesQuotationToolingRepository.CreateRangeAsync(toolings);
            }
        }
        return applied;
    }

    /// <summary>
    /// 模具装备清单：尚无用户清单时按上月 BOM 采购件生成（编码以 M、3M、B、E90 开头，且批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F），数量固定为 1。已有清单只把数量归一为 1，不把用户删掉的行加回。
    /// </summary>
    /// <param name="header">报价主表</param>
    /// <param name="line">成品行</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="bomRows">上月最后核算日成本行</param>
    /// <param name="toolingListsAlreadyApplied">已按用户清单写入的成品行</param>
    /// <param name="seedToolings">为 false 时清掉该成品行上的模具装备，不再按 BOM 生成</param>
    /// <returns>任务</returns>
    private async Task SyncQuotationToolingsFromBomAsync(
        TaktSalesQuotationHeader header,
        TaktSalesQuotationProduct line,
        string plantCode,
        IReadOnlyList<TaktBomMaterialCostLine> bomRows,
        IReadOnlySet<long>? toolingListsAlreadyApplied,
        bool seedToolings = true)
    {
        var existing = await _salesQuotationToolingRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        if (!seedToolings)
        {
            if (existing.Count > 0)
            {
                await _salesQuotationToolingRepository.DeleteAsync(x => x.SalesQuotationProductId == line.Id);
            }
            return;
        }
        if (existing.Count > 0)
        {
            foreach (var tooling in existing)
            {
                tooling.ToolingQuantity = 1m;
                if (tooling.ToolingUnitPrice < 0m)
                {
                    tooling.ToolingUnitPrice = 0m;
                }
                if (tooling.ToolingAmount < 0m)
                {
                    tooling.ToolingAmount = 0m;
                }
                if (tooling.AmortizationQuantity < 0m)
                {
                    tooling.AmortizationQuantity = 0m;
                }
                if (tooling.UnitToolingCost < 0m)
                {
                    tooling.UnitToolingCost = 0m;
                }
                await _salesQuotationToolingRepository.UpdateAsync(tooling);
            }
            return;
        }
        if (toolingListsAlreadyApplied != null && toolingListsAlreadyApplied.Contains(line.Id))
        {
            return;
        }
        var selected = bomRows
            .Where(IsQuotationToolingCostLine)
            .GroupBy(row => (row.ComponentCode ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderBy(row => row.LineNumber).ThenBy(row => row.Id).First())
            .OrderBy(row => row.LineNumber)
            .ThenBy(row => row.ComponentCode)
            .ToList();
        var toolings = new List<TaktSalesQuotationTooling>();
        var lineNumber = 10;
        var usedToolingLines = new HashSet<int>();
        foreach (var row in selected)
        {
            var code = (row.ComponentCode ?? string.Empty).Trim();
            if (code.Length == 0)
            {
                continue;
            }
            toolings.Add(new TaktSalesQuotationTooling
            {
                TenantCode = header.TenantCode,
                CompanyCode = header.CompanyCode,
                CultureCode = header.CultureCode,
                PlantCode = plantCode,
                SalesQuotationHeaderId = header.Id,
                SalesQuotationProductId = line.Id,
                SalesQuotationCode = header.SalesQuotationCode,
                LineNumber = ResolveBroughtLineNumber(row.LineNumber, ref lineNumber, usedToolingLines),
                ToolingCode = code,
                ToolingDescription = row.ComponentDescription,
                ToolingQuantity = 1m,
                ToolingUnitPrice = 0m,
                ToolingAmount = 0m,
                AmortizationQuantity = 0m,
                UnitToolingCost = 0m,
                CostingDate = row.CostingDate,
            });
        }
        if (toolings.Count > 0)
        {
            await _salesQuotationToolingRepository.CreateRangeAsync(toolings);
        }
    }

    /// <summary>
    /// 构建工序快照：优先工艺路线，否则标准工时
    /// </summary>
    private async Task<List<TaktSalesQuotationOperation>> BuildSalesQuotationOperationsAsync(
        TaktSalesQuotationHeader header,
        TaktSalesQuotationProduct line,
        string plantCode,
        string productCode,
        DateTime costingAsOf,
        DateTime? hitCostingDate = null)
    {
        var operations = new List<TaktSalesQuotationOperation>();
        var lineNumber = 10;
        var snapshotCostingDate = hitCostingDate ?? costingAsOf;
        var routingHeaders = await _routingHeaderRepository.GetListAsync(x =>
            x.PlantCode == plantCode
            && x.MaterialCode == productCode
            && (x.ValidFrom == null || x.ValidFrom <= costingAsOf)
            && x.ValidTo >= costingAsOf);
        var routing = routingHeaders
            .OrderByDescending(x => x.ValidFrom ?? DateTime.MinValue)
            .ThenByDescending(x => x.Id)
            .FirstOrDefault();
        if (routing != null)
        {
            var routingLines = await _routingLineRepository.GetListAsync(x =>
                x.RoutingHeaderId == routing.Id && x.IsObsolete == 0);
            foreach (var rl in routingLines.OrderBy(x => x.LineNumber).ThenBy(x => x.SortOrder))
            {
                var minutes = rl.ConvertedMinutes > 0 ? rl.ConvertedMinutes : rl.StandardMinutes;
                var workCenter = routing.WorkCenter ?? string.Empty;
                operations.Add(new TaktSalesQuotationOperation
                {
                    TenantCode = header.TenantCode,
                    CompanyCode = header.CompanyCode,
                    CultureCode = header.CultureCode,
                    PlantCode = plantCode,
                    SalesQuotationHeaderId = header.Id,
                    SalesQuotationProductId = line.Id,
                    SalesQuotationCode = header.SalesQuotationCode,
                    LineNumber = lineNumber,
                    RoutingCode = BuildQuotationOperationRoutingCode(productCode, workCenter),
                    WorkCenter = workCenter,
                    OperationDesc = rl.ProcessDescription,
                    StandardMinutes = rl.StandardMinutes,
                    StandardShorts = rl.StandardShorts,
                    ConvertedMinutes = minutes,
                    CostingDate = snapshotCostingDate,
                });
                lineNumber = checked(lineNumber + 10);
            }
            return operations;
        }
        var opTimes = await _standardOperationTimeService.GetStandardOperationTimeByMaterialAsync(
            productCode,
            plantCode,
            costingAsOf);
        foreach (var op in opTimes)
        {
            var minutes = op.ConvertedMinutes > 0 ? op.ConvertedMinutes : op.StandardMinutes;
            var workCenter = op.WorkCenter ?? string.Empty;
            operations.Add(new TaktSalesQuotationOperation
            {
                TenantCode = header.TenantCode,
                CompanyCode = header.CompanyCode,
                CultureCode = header.CultureCode,
                PlantCode = plantCode,
                SalesQuotationHeaderId = header.Id,
                SalesQuotationProductId = line.Id,
                SalesQuotationCode = header.SalesQuotationCode,
                LineNumber = lineNumber,
                RoutingCode = BuildQuotationOperationRoutingCode(productCode, workCenter),
                WorkCenter = workCenter,
                OperationDesc = op.OperationDesc,
                StandardMinutes = op.StandardMinutes,
                StandardShorts = op.StandardShorts,
                ConvertedMinutes = minutes,
                CostingDate = snapshotCostingDate,
            });
            lineNumber = checked(lineNumber + 10);
        }
        return operations;
    }

}
