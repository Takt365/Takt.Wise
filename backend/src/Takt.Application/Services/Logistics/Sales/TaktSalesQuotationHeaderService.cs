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
    private readonly ITaktCompanyRepository<TaktSalesQuotationMold> _salesQuotationMoldRepository;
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

    /// <summary>
    /// 构造函数
    /// </summary>
    public TaktSalesQuotationHeaderService(
        ITaktApprovalRepository<TaktSalesQuotationHeader> salesQuotationRepository,
        ITaktCompanyRepository<TaktSalesQuotationProduct> salesQuotationProductRepository,
        ITaktCompanyRepository<TaktSalesQuotationComponent> salesQuotationComponentRepository,
        ITaktCompanyRepository<TaktSalesQuotationOperation> salesQuotationOperationRepository,
        ITaktCompanyRepository<TaktSalesQuotationMold> salesQuotationMoldRepository,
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
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesQuotationRepository = salesQuotationRepository;
        _salesQuotationProductRepository = salesQuotationProductRepository;
        _salesQuotationComponentRepository = salesQuotationComponentRepository;
        _salesQuotationOperationRepository = salesQuotationOperationRepository;
        _salesQuotationMoldRepository = salesQuotationMoldRepository;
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
        if (!entity.ValidFrom.HasValue)
        {
            entity.ValidFrom = entity.QuotationDate.Date;
        }
        if (!entity.ValidTo.HasValue)
        {
            entity.ValidTo = entity.QuotationDate.Date.AddMonths(1).AddDays(-1);
        }
        if (entity.PlannedDeliveryTime <= 0)
        {
            entity.PlannedDeliveryTime = 30;
        }
        entity = await _salesQuotationRepository.CreateAsync(entity);
        await SaveSalesQuotationChildrenAsync(entity, dto);
        var appliedMoldProducts = await ApplySubmittedQuotationMoldsAsync(entity, dto);
        await RecalculateSalesQuotationCostInternalAsync(entity.Id, appliedMoldProducts);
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
        var appliedMoldProducts = await ApplySubmittedQuotationMoldsAsync(entity, dto);
        await RecalculateSalesQuotationCostInternalAsync(id, appliedMoldProducts);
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
        await _salesQuotationMoldRepository.DeleteAsync(x => x.SalesQuotationHeaderId == entity.Id);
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
            sheetName ?? "销售报价导入模板",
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
        var rows = await TaktExcelHelper.ImportAsync<TaktSalesQuotationHeaderImportDto>(fileStream, sheetName ?? "销售报价导入模板");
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
                sheetName ?? "销售报价数据",
                fileName ?? "销售报价导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _salesQuotationRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesQuotationHeaderExportDto>(),
                sheetName ?? "销售报价数据",
                fileName ?? "销售报价导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSalesQuotationHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "销售报价数据",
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
        // 销售报价明细 → dto.Items（含作废行）；构成/工序/模具按同一报价头一次装入
        var items = await _salesQuotationProductRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        dto.Items = items.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationProductDto>>();
        var components = await _salesQuotationComponentRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        dto.Components = components.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationComponentDto>>();
        var operations = await _salesQuotationOperationRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        dto.Operations = operations.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationOperationDto>>();
        var molds = await _salesQuotationMoldRepository.GetListAsync(x => x.SalesQuotationHeaderId == entity.Id);
        dto.Molds = molds.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationMoldDto>>();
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
        if (itemsForSave is not { Count: > 0 })
        {
            await MarkSalesQuotationProductsObsoleteAsync(entity.Id);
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

        if (queryDto?.TaxRate.HasValue == true)
        {
            var taxRate = queryDto.TaxRate.Value;
            exp = exp.And(x => x.TaxRate == taxRate);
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
        if (queryDto.TaxRate.HasValue)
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

    /// <inheritdoc />
    public async Task<TaktSalesQuotationHeaderDto> RecalculateSalesQuotationCostAsync(long id)
    {
        await RecalculateSalesQuotationCostInternalAsync(id);
        return await GetSalesQuotationByIdAsync(id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <inheritdoc />
    public async Task<List<TaktSalesQuotationComponentDto>> GetSalesQuotationComponentsByProductIdAsync(long salesQuotationProductId)
    {
        var line = await _salesQuotationProductRepository.GetByIdAsync(salesQuotationProductId);
        if (line == null || line.TenantCode != CurrentTenantCode || line.CompanyCode != CurrentCompanyCode)
        {
            return new List<TaktSalesQuotationComponentDto>();
        }
        var list = await _salesQuotationComponentRepository.GetListAsync(x => x.SalesQuotationProductId == salesQuotationProductId);
        return list.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationComponentDto>>();
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public async Task<List<TaktSalesQuotationMoldDto>> GetSalesQuotationMoldsByProductIdAsync(long salesQuotationProductId)
    {
        var line = await _salesQuotationProductRepository.GetByIdAsync(salesQuotationProductId);
        if (line == null || line.TenantCode != CurrentTenantCode || line.CompanyCode != CurrentCompanyCode)
        {
            return new List<TaktSalesQuotationMoldDto>();
        }
        var list = await _salesQuotationMoldRepository.GetListAsync(x => x.SalesQuotationProductId == salesQuotationProductId);
        return list.OrderBy(x => x.LineNumber).Adapt<List<TaktSalesQuotationMoldDto>>();
    }

    /// <inheritdoc />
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
        var components = new List<TaktSalesQuotationComponentDto>();
        var componentLineNumber = 10;
        var usedComponentLines = new HashSet<int>();
        foreach (var bom in snapshot)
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
            components.Add(new TaktSalesQuotationComponentDto
            {
                PlantCode = plant,
                LineNumber = ResolveBroughtLineNumber(bom.LineNumber, ref componentLineNumber, usedComponentLines),
                BomLevel = bom.BomLevel?.Trim() ?? string.Empty,
                ComponentCode = bom.ComponentCode ?? string.Empty,
                ComponentShareType = 2,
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
            });
        }
        var moldSources = snapshot
            .Where(IsQuotationMoldCostLine)
            .GroupBy(row => (row.ComponentCode ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderBy(row => row.LineNumber).ThenBy(row => row.Id).First())
            .OrderBy(row => row.LineNumber)
            .ThenBy(row => row.ComponentCode)
            .ToList();
        var molds = new List<TaktSalesQuotationMoldDto>();
        var moldLineNumber = 10;
        var usedMoldLines = new HashSet<int>();
        foreach (var row in moldSources)
        {
            molds.Add(new TaktSalesQuotationMoldDto
            {
                PlantCode = plant,
                LineNumber = ResolveBroughtLineNumber(row.LineNumber, ref moldLineNumber, usedMoldLines),
                MoldCode = (row.ComponentCode ?? string.Empty).Trim(),
                MoldDescription = row.ComponentDescription,
                MoldQuantity = 1m,
            });
        }
        var opTimes = await _standardOperationTimeService.GetStandardOperationTimeByMaterialAsync(material, plant, now.Date);
        var operations = new List<TaktSalesQuotationOperationDto>();
        var operationLineNumber = 10;
        foreach (var op in opTimes)
        {
            var minutes = op.ConvertedMinutes > 0 ? op.ConvertedMinutes : op.StandardMinutes;
            operations.Add(new TaktSalesQuotationOperationDto
            {
                PlantCode = plant,
                LineNumber = operationLineNumber,
                WorkCenter = op.WorkCenter ?? string.Empty,
                OperationDesc = op.OperationDesc,
                StandardMinutes = op.StandardMinutes,
                StandardShorts = op.StandardShorts,
                ConvertedMinutes = minutes,
                LaborCost = TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(minutes, laborHourRate),
                ManufacturingCost = TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(minutes, manufacturingHourRate),
            });
            operationLineNumber = checked(operationLineNumber + 10);
        }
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
            Molds = molds,
        };
    }

    /// <summary>
    /// 按机种取成本头中的成品/半成品，每个产品一行，并带出各自 BOM、工序和去重模具。上月有该机种用上月，否则用该机种最新核算月。
    /// </summary>
    /// <param name="modelCode">机种编码</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="laborHourRate">人工小时费率</param>
    /// <param name="manufacturingHourRate">制造小时费率</param>
    /// <returns>成品行、组件、工序、模具</returns>
    public async Task<TaktSalesQuotationModelBreakdownDto> PreviewSalesQuotationModelBreakdownAsync(
        string modelCode,
        string plantCode,
        decimal laborHourRate,
        decimal manufacturingHourRate)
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
        var componentGroups = new List<List<TaktSalesQuotationComponentDto>>();
        var moldPool = new List<TaktSalesQuotationMoldDto>();
        var lineNumber = 10;
        var today = DateTime.Now.Date;
        foreach (var costHeader in picked)
        {
            var productCode = costHeader.ProductCode.Trim();
            var preview = await PreviewSalesQuotationMaterialBreakdownAsync(
                productCode,
                plant,
                laborHourRate,
                manufacturingHourRate);
            result.Products.Add(new TaktSalesQuotationProductDto
            {
                PlantCode = plant,
                LineNumber = lineNumber,
                ModelCode = model,
                MaterialCode = productCode,
                MaterialDescription = string.IsNullOrWhiteSpace(preview.MaterialDescription)
                    ? costHeader.ProductDescription
                    : preview.MaterialDescription,
                MaterialSpecification = preview.MaterialSpecification,
                HsCode = preview.HsCode,
                SalesUnit = string.IsNullOrWhiteSpace(preview.SalesUnit) ? "PC" : preview.SalesUnit,
                QuotationQuantity = 1,
                PricingDate = today,
                StdMinutes = preview.StdMinutes,
                StdShorts = preview.StdShorts,
                GrossWeight = preview.GrossWeight,
                NetWeight = preview.NetWeight,
                WeightUnit = preview.WeightUnit,
                Volume = preview.Volume,
                VolumeUnit = preview.VolumeUnit,
                ProfitCenterCode = preview.ProfitCenterCode,
                IsObsolete = 0,
            });
            foreach (var component in preview.Components)
            {
                component.ProductLineNumber = lineNumber;
            }
            componentGroups.Add(preview.Components);
            foreach (var operation in preview.Operations)
            {
                operation.ProductLineNumber = lineNumber;
                result.Operations.Add(operation);
            }
            moldPool.AddRange(preview.Molds);
            lineNumber = checked(lineNumber + 10);
        }
        var share = BuildComponentShareMap(componentGroups.Select(group => group.Select(row => row.ComponentCode)));
        foreach (var group in componentGroups)
        {
            foreach (var component in group)
            {
                component.ComponentShareType = ResolveComponentShareType(share, component.ComponentCode);
                result.Components.Add(component);
            }
        }
        var firstLineNumber = result.Products.Count == 0 ? 10 : result.Products[0].LineNumber;
        result.Molds = moldPool
            .Where(row => !string.IsNullOrWhiteSpace(row.MoldCode))
            .GroupBy(row => row.MoldCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderBy(row => row.LineNumber).First())
            .OrderBy(row => row.LineNumber)
            .ThenBy(row => row.MoldCode, StringComparer.OrdinalIgnoreCase)
            .Select(row =>
            {
                row.ProductLineNumber = firstLineNumber;
                row.MoldQuantity = 1m;
                return row;
            })
            .ToList();
        return result;
    }

    /// <summary>
    /// 同一机种下，组件编码出现在两个及以上成品 BOM 中为共通，否则为专用
    /// </summary>
    /// <param name="snapshots">各成品的组件编码</param>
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
    /// 读取组件标识；没有统计结果时按专用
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
    /// 模具采购件：组件编码以 M、3M、B、E90 开头，且批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F
    /// </summary>
    /// <param name="row">上月 BOM 成本行</param>
    /// <returns>是否列入模具清单</returns>
    private static bool IsQuotationMoldCostLine(TaktBomMaterialCostLine row)
    {
        return TaktBomMaterialCostLineCostHelper.QualifiesForBomPriceBackfill(row)
            && IsQuotationMoldComponentCode(row.ComponentCode);
    }

    /// <summary>
    /// 模具组件：编码以 M、3M、B、E90 开头（3M、E90 先于单字母前缀）
    /// </summary>
    /// <param name="componentCode">组件编码</param>
    /// <returns>是否模具编码</returns>
    private static bool IsQuotationMoldComponentCode(string? componentCode)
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

    /// <inheritdoc />
    public async Task<TaktSalesQuotationHeaderDto> SaveSalesQuotationMoldsAsync(TaktSalesQuotationMoldSaveDto dto)
    {
        EnsureThreeLayerContext();
        var product = await _salesQuotationProductRepository.GetByIdAsync(dto.SalesQuotationProductId);
        if (product == null || product.TenantCode != CurrentTenantCode || product.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("销售报价产品不存在");
        }
        var header = await _salesQuotationRepository.GetByIdAsync(product.SalesQuotationHeaderId)
            ?? throw new TaktBusinessException("销售报价不存在");
        await _salesQuotationMoldRepository.DeleteAsync(x => x.SalesQuotationProductId == product.Id);
        var items = dto.Items ?? new List<TaktSalesQuotationMoldItemDto>();
        var molds = new List<TaktSalesQuotationMold>();
        var lineNumber = 10;
        var usedMoldLines = new HashSet<int>();
        decimal moldCostSum = 0m;
        foreach (var item in items)
        {
            var code = (item.MoldCode ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(code)
                && item.MoldUnitPrice == 0
                && item.AmortizationQuantity == 0
                && item.UnitMoldCost == 0)
            {
                continue;
            }
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new TaktBusinessException("模具编码不能为空");
            }
            var qty = 1m;
            var unitPrice = item.MoldUnitPrice < 0 ? 0 : item.MoldUnitPrice;
            var amount = item.MoldAmount < 0 ? 0 : item.MoldAmount;
            var amort = item.AmortizationQuantity < 0 ? 0 : item.AmortizationQuantity;
            var unitMoldCost = item.UnitMoldCost < 0 ? 0 : item.UnitMoldCost;
            moldCostSum += unitMoldCost;
            molds.Add(new TaktSalesQuotationMold
            {
                TenantCode = header.TenantCode,
                CompanyCode = header.CompanyCode,
                CultureCode = header.CultureCode,
                PlantCode = string.IsNullOrWhiteSpace(product.PlantCode) ? header.PlantCode : product.PlantCode,
                SalesQuotationHeaderId = header.Id,
                SalesQuotationProductId = product.Id,
                SalesQuotationCode = header.SalesQuotationCode,
                LineNumber = ResolveBroughtLineNumber(item.LineNumber, ref lineNumber, usedMoldLines),
                MoldCode = code,
                MoldDescription = item.MoldDescription,
                MoldQuantity = qty,
                MoldUnitPrice = unitPrice,
                MoldAmount = amount,
                AmortizationQuantity = amort,
                UnitMoldCost = unitMoldCost,
            });
        }
        if (molds.Count > 0)
        {
            await _salesQuotationMoldRepository.CreateRangeAsync(molds);
        }
        product.MoldCost = TaktBomMaterialCostLineCostHelper.RoundCost(moldCostSum);
        await _salesQuotationProductRepository.UpdateAsync(product);
        await RecalculateSalesQuotationCostInternalAsync(header.Id, new HashSet<long> { product.Id });
        return await GetSalesQuotationByIdAsync(header.Id) ?? throw new TaktBusinessException("销售报价不存在");
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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

    /// <inheritdoc />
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
            TaxCode = header.TaxCode,
            TaxRate = header.TaxRate,
            TotalQuantity = header.TotalQuantity,
            TotalAmount = dealTotal,
            DiscountAmount = header.DiscountAmount,
            TaxAmount = header.TaxAmount,
            ActualAmount = Math.Round(dealTotal - header.DiscountAmount + header.TaxAmount, 2, MidpointRounding.AwayFromZero),
            OrderStatus = 0,
        };
        order = await _salesOrderHeaderRepository.CreateAsync(order);
        var orderLines = new List<TaktSalesOrderLine>();
        var lineNo = 10;
        foreach (var p in products.OrderBy(x => x.LineNumber))
        {
            orderLines.Add(new TaktSalesOrderLine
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
                DiscountRate = p.DiscountRate,
                DiscountAmount = p.DiscountAmount,
                TaxIncludedAmount = p.TaxIncludedAmount,
                UntaxedAmount = p.UntaxedAmount,
                TaxAmount = p.TaxAmount,
                SalesAmount = p.UntaxedAmount,
                GrossWeight = p.GrossWeight,
                NetWeight = p.NetWeight,
                WeightUnit = p.WeightUnit,
                Volume = p.Volume,
                VolumeUnit = p.VolumeUnit,
                ProfitCenterCode = p.ProfitCenterCode,
                DeliveryStatus = 0,
                IsObsolete = 0,
            });
            lineNo = checked(lineNo + 10);
        }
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
    /// <param name="moldListsAlreadyApplied">已按用户清单写入模具的成品行；这些行清单为空时不再按 BOM 补回</param>
    private async Task RecalculateSalesQuotationCostInternalAsync(long headerId, IReadOnlySet<long>? moldListsAlreadyApplied = null)
    {
        var header = await _salesQuotationRepository.GetByIdAsync(headerId);
        if (header == null)
        {
            throw new TaktBusinessException("销售报价不存在");
        }
        var lines = await _salesQuotationProductRepository.GetListAsync(x => x.SalesQuotationHeaderId == headerId && x.IsObsolete == 0);
        await _salesQuotationComponentRepository.DeleteAsync(x => x.SalesQuotationHeaderId == headerId);
        await _salesQuotationOperationRepository.DeleteAsync(x => x.SalesQuotationHeaderId == headerId);
        var costingAsOf = header.CostingDate ?? header.QuotationDate;
        decimal headerTotalQty = 0m;
        decimal headerUntaxed = 0m;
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
        var componentShare = BuildComponentShareMap(snapshots.Select(rows => rows.Select(row => row.ComponentCode)));
        var moldSource = snapshots.SelectMany(rows => rows).ToList();
        for (var index = 0; index < orderedLines.Count; index++)
        {
            await RecalculateOneSalesQuotationProductCostAsync(
                header,
                orderedLines[index],
                costingAsOf,
                moldListsAlreadyApplied,
                snapshots[index],
                componentShare,
                index == 0,
                moldSource);
            headerTotalQty += orderedLines[index].QuotationQuantity;
            headerUntaxed += orderedLines[index].UntaxedAmount;
            quotationAmountMoving += orderedLines[index].MaterialCostMoving * orderedLines[index].QuotationQuantity;
            quotationAmountStandard += orderedLines[index].MaterialCostStandard * orderedLines[index].QuotationQuantity;
            quotationAmountPurchase += orderedLines[index].MaterialCostPurchase * orderedLines[index].QuotationQuantity;
        }
        header.TotalQuantity = headerTotalQty;
        header.QuotationAmountMoving = TaktBomMaterialCostLineCostHelper.RoundCost(quotationAmountMoving);
        header.QuotationAmountStandard = TaktBomMaterialCostLineCostHelper.RoundCost(quotationAmountStandard);
        header.QuotationAmountPurchase = TaktBomMaterialCostLineCostHelper.RoundCost(quotationAmountPurchase);
        var dealTotal = Math.Round(headerUntaxed, 2, MidpointRounding.AwayFromZero);
        header.TaxAmount = Math.Round(dealTotal * header.TaxRate / 100m, 2, MidpointRounding.AwayFromZero);
        FillPriceBasisSettlement(header, orderedLines, line => line.QuotationUnitPriceMoving, out var totalMoving, out var actualMoving);
        header.TotalAmountMoving = totalMoving;
        header.ActualAmountMoving = actualMoving;
        FillPriceBasisSettlement(header, orderedLines, line => line.QuotationUnitPriceStandard, out var totalStandard, out var actualStandard);
        header.TotalAmountStandard = totalStandard;
        header.ActualAmountStandard = actualStandard;
        FillPriceBasisSettlement(header, orderedLines, line => line.QuotationUnitPricePurchase, out var totalPurchase, out var actualPurchase);
        header.TotalAmountPurchase = totalPurchase;
        header.ActualAmountPurchase = actualPurchase;
        await _salesQuotationRepository.UpdateAsync(header);
    }

    /// <summary>
    /// 重算单行：写入 Component/Operation，汇总材料/人工/制造/辅费/利润回填 Product
    /// </summary>
    private async Task RecalculateOneSalesQuotationProductCostAsync(
        TaktSalesQuotationHeader header,
        TaktSalesQuotationProduct line,
        DateTime costingAsOf,
        IReadOnlySet<long>? moldListsAlreadyApplied = null,
        IReadOnlyList<TaktBomMaterialCostLine>? bomRows = null,
        IReadOnlyDictionary<string, int>? componentShare = null,
        bool seedMolds = true,
        IReadOnlyList<TaktBomMaterialCostLine>? moldSourceRows = null)
    {
        var plantCode = string.IsNullOrWhiteSpace(line.PlantCode) ? header.PlantCode : line.PlantCode;
        var productCode = line.MaterialCode?.Trim() ?? string.Empty;
        var preservedProfitRate = line.ProfitRate;
        bomRows ??= await LoadPreviousMonthBomCostLinesAsync(productCode, plantCode);
        DateTime? hitCostingDate = bomRows.Count == 0 ? null : bomRows.Max(x => x.CostingDate);
        var components = new List<TaktSalesQuotationComponent>();
        var lineNumber = 10;
        var usedComponentLines = new HashSet<int>();
        decimal materialCostStandard = 0m;
        decimal materialCostMoving = 0m;
        decimal materialCostPurchase = 0m;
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
            if (TaktBomMaterialCostLineCostHelper.CountsTowardBomMaterialCostHeaderItem(bom))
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
                LineNumber = ResolveBroughtLineNumber(bom.LineNumber, ref lineNumber, usedComponentLines),
                BomLevel = bom.BomLevel?.Trim() ?? string.Empty,
                ComponentCode = bom.ComponentCode,
                ComponentShareType = ResolveComponentShareType(componentShare, bom.ComponentCode),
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
        if (components.Count > 0)
        {
            await _salesQuotationComponentRepository.CreateRangeAsync(components);
            components = await _salesQuotationComponentRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        }
        var operations = await BuildSalesQuotationOperationsAsync(header, line, plantCode, productCode, costingAsOf);
        if (operations.Count > 0)
        {
            await _salesQuotationOperationRepository.CreateRangeAsync(operations);
            operations = await _salesQuotationOperationRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        }
        decimal stdMinutes = 0m;
        var stdShorts = 0;
        decimal laborCost = 0m;
        decimal manufacturingCost = 0m;
        foreach (var op in operations)
        {
            var minutes = op.ConvertedMinutes > 0 ? op.ConvertedMinutes : op.StandardMinutes;
            stdMinutes += minutes;
            stdShorts = checked(stdShorts + op.StandardShorts);
            laborCost += op.LaborCost;
            manufacturingCost += op.ManufacturingCost;
        }
        laborCost = TaktBomMaterialCostLineCostHelper.RoundCost(laborCost);
        manufacturingCost = TaktBomMaterialCostLineCostHelper.RoundCost(manufacturingCost);
        materialCostStandard = TaktBomMaterialCostLineCostHelper.RoundCost(materialCostStandard);
        materialCostMoving = TaktBomMaterialCostLineCostHelper.RoundCost(materialCostMoving);
        materialCostPurchase = TaktBomMaterialCostLineCostHelper.RoundCost(materialCostPurchase);
        await SyncQuotationMoldsFromBomAsync(header, line, plantCode, moldSourceRows ?? bomRows, moldListsAlreadyApplied, seedMolds);
        var molds = await _salesQuotationMoldRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        var moldCost = TaktBomMaterialCostLineCostHelper.RoundCost(molds.Sum(x => x.UnitMoldCost));
        line.MoldCost = moldCost;
        var unitCostStandard = TaktSalesQuotationBomCostHelper.ComposeUnitCost(
            materialCostStandard,
            laborCost,
            manufacturingCost,
            line.PackagingCost,
            line.TransportationCost,
            line.CustomsCost,
            moldCost,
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
            moldCost,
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
            moldCost,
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
        line.CostingDate = hitCostingDate;
        if (line.IsPriceOverridden != 1)
        {
            line.QuotationUnitPrice = suggestedMoving;
        }
        RecalculateSalesQuotationProductAmounts(line, header.TaxRate);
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
    /// 把表单提交的模具清单写到对应成品行。数量固定为 1。清单可以是空的，表示用户已全部删除。
    /// </summary>
    /// <param name="entity">报价主表</param>
    /// <param name="dto">创建或更新 DTO</param>
    /// <returns>已按提交清单落库的成品行 Id</returns>
    private async Task<HashSet<long>> ApplySubmittedQuotationMoldsAsync(
        TaktSalesQuotationHeader entity,
        TaktSalesQuotationHeaderCreateDto dto)
    {
        var applied = new HashSet<long>();
        var lineNumbers = dto.SubmittedMoldLineNumbers;
        if (lineNumbers == null || lineNumbers.Count == 0)
        {
            return applied;
        }
        var products = await _salesQuotationProductRepository.GetListAsync(
            x => x.SalesQuotationHeaderId == entity.Id && x.IsObsolete == 0);
        var productByLine = products
            .GroupBy(x => x.LineNumber)
            .ToDictionary(g => g.Key, g => g.First());
        var submitted = dto.Molds ?? new List<TaktSalesQuotationMoldSubmitDto>();
        foreach (var lineNumber in lineNumbers.Distinct())
        {
            if (!productByLine.TryGetValue(lineNumber, out var product))
            {
                continue;
            }
            applied.Add(product.Id);
            await _salesQuotationMoldRepository.DeleteAsync(x => x.SalesQuotationProductId == product.Id);
            var rows = submitted.Where(x => x.ProductLineNumber == lineNumber).ToList();
            var molds = new List<TaktSalesQuotationMold>();
            var seq = 10;
            var usedMoldLines = new HashSet<int>();
            foreach (var item in rows)
            {
                var code = (item.MoldCode ?? string.Empty).Trim();
                if (code.Length == 0)
                {
                    continue;
                }
                var unitPrice = item.MoldUnitPrice < 0m ? 0m : item.MoldUnitPrice;
                var amort = item.AmortizationQuantity < 0m ? 0m : item.AmortizationQuantity;
                var amount = item.MoldAmount < 0m ? 0m : item.MoldAmount;
                var unitMoldCost = item.UnitMoldCost < 0m ? 0m : item.UnitMoldCost;
                molds.Add(new TaktSalesQuotationMold
                {
                    TenantCode = entity.TenantCode,
                    CompanyCode = entity.CompanyCode,
                    CultureCode = entity.CultureCode,
                    PlantCode = string.IsNullOrWhiteSpace(product.PlantCode) ? entity.PlantCode : product.PlantCode,
                    SalesQuotationHeaderId = entity.Id,
                    SalesQuotationProductId = product.Id,
                    SalesQuotationCode = entity.SalesQuotationCode,
                    LineNumber = ResolveBroughtLineNumber(item.LineNumber, ref seq, usedMoldLines),
                    MoldCode = code,
                    MoldDescription = item.MoldDescription,
                    MoldQuantity = 1m,
                    MoldUnitPrice = unitPrice,
                    MoldAmount = amount,
                    AmortizationQuantity = amort,
                    UnitMoldCost = unitMoldCost,
                });
            }
            if (molds.Count > 0)
            {
                await _salesQuotationMoldRepository.CreateRangeAsync(molds);
            }
        }
        return applied;
    }

    /// <summary>
    /// 模具清单：尚无用户清单时按上月 BOM 采购件生成（编码以 M、3M、B、E90 开头，且批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F），数量固定为 1。已有清单只把数量归一为 1，不把用户删掉的行加回。
    /// </summary>
    /// <param name="header">报价主表</param>
    /// <param name="line">成品行</param>
    /// <param name="plantCode">工厂</param>
    /// <param name="bomRows">上月最后核算日成本行</param>
    /// <param name="moldListsAlreadyApplied">已按用户清单写入的成品行</param>
    /// <param name="seedMolds">为 false 时清掉该成品行上的模具，不再按 BOM 生成</param>
    /// <returns>任务</returns>
    private async Task SyncQuotationMoldsFromBomAsync(
        TaktSalesQuotationHeader header,
        TaktSalesQuotationProduct line,
        string plantCode,
        IReadOnlyList<TaktBomMaterialCostLine> bomRows,
        IReadOnlySet<long>? moldListsAlreadyApplied,
        bool seedMolds = true)
    {
        var existing = await _salesQuotationMoldRepository.GetListAsync(x => x.SalesQuotationProductId == line.Id);
        if (!seedMolds)
        {
            if (existing.Count > 0)
            {
                await _salesQuotationMoldRepository.DeleteAsync(x => x.SalesQuotationProductId == line.Id);
            }
            return;
        }
        if (existing.Count > 0)
        {
            foreach (var mold in existing)
            {
                mold.MoldQuantity = 1m;
                if (mold.MoldUnitPrice < 0m)
                {
                    mold.MoldUnitPrice = 0m;
                }
                if (mold.MoldAmount < 0m)
                {
                    mold.MoldAmount = 0m;
                }
                if (mold.AmortizationQuantity < 0m)
                {
                    mold.AmortizationQuantity = 0m;
                }
                if (mold.UnitMoldCost < 0m)
                {
                    mold.UnitMoldCost = 0m;
                }
                await _salesQuotationMoldRepository.UpdateAsync(mold);
            }
            return;
        }
        if (moldListsAlreadyApplied != null && moldListsAlreadyApplied.Contains(line.Id))
        {
            return;
        }
        var selected = bomRows
            .Where(IsQuotationMoldCostLine)
            .GroupBy(row => (row.ComponentCode ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(group => group.OrderBy(row => row.LineNumber).ThenBy(row => row.Id).First())
            .OrderBy(row => row.LineNumber)
            .ThenBy(row => row.ComponentCode)
            .ToList();
        var molds = new List<TaktSalesQuotationMold>();
        var lineNumber = 10;
        var usedMoldLines = new HashSet<int>();
        foreach (var row in selected)
        {
            var code = (row.ComponentCode ?? string.Empty).Trim();
            if (code.Length == 0)
            {
                continue;
            }
            molds.Add(new TaktSalesQuotationMold
            {
                TenantCode = header.TenantCode,
                CompanyCode = header.CompanyCode,
                CultureCode = header.CultureCode,
                PlantCode = plantCode,
                SalesQuotationHeaderId = header.Id,
                SalesQuotationProductId = line.Id,
                SalesQuotationCode = header.SalesQuotationCode,
                LineNumber = ResolveBroughtLineNumber(row.LineNumber, ref lineNumber, usedMoldLines),
                MoldCode = code,
                MoldDescription = row.ComponentDescription,
                MoldQuantity = 1m,
                MoldUnitPrice = 0m,
                MoldAmount = 0m,
                AmortizationQuantity = 0m,
                UnitMoldCost = 0m,
            });
        }
        if (molds.Count > 0)
        {
            await _salesQuotationMoldRepository.CreateRangeAsync(molds);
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
        DateTime costingAsOf)
    {
        var operations = new List<TaktSalesQuotationOperation>();
        var lineNumber = 10;
        var routingHeaders = await _routingHeaderRepository.GetListAsync(x =>
            x.PlantCode == plantCode
            && x.MaterialCode == productCode
            && (x.EffectiveDate == null || x.EffectiveDate <= costingAsOf)
            && (x.ExpiryDate == null || x.ExpiryDate >= costingAsOf));
        var routing = routingHeaders
            .OrderByDescending(x => x.EffectiveDate ?? DateTime.MinValue)
            .ThenByDescending(x => x.Id)
            .FirstOrDefault();
        if (routing != null)
        {
            var routingLines = await _routingLineRepository.GetListAsync(x =>
                x.RoutingHeaderId == routing.Id && x.IsObsolete == 0);
            foreach (var rl in routingLines.OrderBy(x => x.LineNumber).ThenBy(x => x.SortOrder))
            {
                var minutes = rl.ConvertedMinutes > 0 ? rl.ConvertedMinutes : rl.StandardMinutes;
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
                    RoutingCode = routing.RoutingCode,
                    WorkCenter = routing.WorkCenter,
                    OperationDesc = rl.ProcessDescription,
                    StandardMinutes = rl.StandardMinutes,
                    StandardShorts = rl.StandardShorts,
                    ConvertedMinutes = minutes,
                    LaborCost = TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(minutes, header.LaborHourRate),
                    ManufacturingCost = TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(minutes, header.ManufacturingHourRate),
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
                RoutingCode = null,
                WorkCenter = op.WorkCenter,
                OperationDesc = op.OperationDesc,
                StandardMinutes = op.StandardMinutes,
                StandardShorts = op.StandardShorts,
                ConvertedMinutes = minutes,
                LaborCost = TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(minutes, header.LaborHourRate),
                ManufacturingCost = TaktSalesQuotationBomCostHelper.CalculateCostFromMinutes(minutes, header.ManufacturingHourRate),
            });
            lineNumber = checked(lineNumber + 10);
        }
        return operations;
    }

    /// <summary>
    /// 按某一套单价汇总未税金额，并回填该套报价总金额与实付金额
    /// </summary>
    private static void FillPriceBasisSettlement(
        TaktSalesQuotationHeader header,
        IReadOnlyList<TaktSalesQuotationProduct> lines,
        Func<TaktSalesQuotationProduct, decimal> unitPrice,
        out decimal totalAmount,
        out decimal actualAmount)
    {
        decimal untaxed = 0m;
        foreach (var line in lines)
        {
            untaxed += UntaxedAmountFromUnitPrice(line, unitPrice(line));
        }
        totalAmount = Math.Round(untaxed, 2, MidpointRounding.AwayFromZero);
        var taxAmount = Math.Round(totalAmount * header.TaxRate / 100m, 2, MidpointRounding.AwayFromZero);
        actualAmount = Math.Round(totalAmount - header.DiscountAmount + taxAmount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 按行数量、价格单位与折扣，把单价折成未税金额
    /// </summary>
    private static decimal UntaxedAmountFromUnitPrice(TaktSalesQuotationProduct line, decimal unitPrice)
    {
        var perUnit = line.SalesPerUnit <= 0 ? 1 : line.SalesPerUnit;
        var gross = line.QuotationQuantity * unitPrice / perUnit;
        var discount = line.DiscountRate > 0
            ? Math.Round(gross * line.DiscountRate / 100m, 5, MidpointRounding.AwayFromZero)
            : line.DiscountAmount;
        return Math.Round(gross - discount, 5, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 按数量/单价/折扣/税率回填行金额
    /// </summary>
    private static void RecalculateSalesQuotationProductAmounts(TaktSalesQuotationProduct line, int taxRate)
    {
        var qty = line.QuotationQuantity;
        var price = line.QuotationUnitPrice;
        var perUnit = line.SalesPerUnit <= 0 ? 1 : line.SalesPerUnit;
        var gross = qty * price / perUnit;
        var discount = line.DiscountRate > 0
            ? Math.Round(gross * line.DiscountRate / 100m, 5, MidpointRounding.AwayFromZero)
            : line.DiscountAmount;
        line.DiscountAmount = discount;
        line.UntaxedAmount = Math.Round(gross - discount, 5, MidpointRounding.AwayFromZero);
        line.TaxAmount = Math.Round(line.UntaxedAmount * taxRate / 100m, 5, MidpointRounding.AwayFromZero);
        line.TaxIncludedAmount = Math.Round(line.UntaxedAmount + line.TaxAmount, 5, MidpointRounding.AwayFromZero);
        line.QuotationAmountMoving = UntaxedAmountFromUnitPrice(line, line.QuotationUnitPriceMoving);
        line.QuotationAmountStandard = UntaxedAmountFromUnitPrice(line, line.QuotationUnitPriceStandard);
        line.QuotationAmountPurchase = UntaxedAmountFromUnitPrice(line, line.QuotationUnitPricePurchase);
    }
}
