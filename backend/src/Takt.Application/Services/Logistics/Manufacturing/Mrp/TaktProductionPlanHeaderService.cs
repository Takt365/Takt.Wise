// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanHeaderService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：生产计划应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;
using Takt.Domain.Entities.Logistics.Manufacturing.Mrp;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Mrp;

/// <summary>
/// 生产计划应用服务
/// </summary>
public class TaktProductionPlanHeaderService : TaktServiceBase, ITaktProductionPlanHeaderService
{
    private readonly ITaktApprovalRepository<TaktProductionPlanHeader> _productionPlanHeaderRepository;
    private readonly ITaktCompanyRepository<TaktProductionPlanLine> _productionPlanLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktProductionPlanChangeService _productionPlanChangeService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="productionPlanHeaderRepository">生产计划仓储</param>
    /// <param name="productionPlanLineRepository">ProductionPlanLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="productionPlanChangeService">生产计划变更履历</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktProductionPlanHeaderService(
        ITaktApprovalRepository<TaktProductionPlanHeader> productionPlanHeaderRepository,
        ITaktCompanyRepository<TaktProductionPlanLine> productionPlanLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktProductionPlanChangeService productionPlanChangeService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _productionPlanHeaderRepository = productionPlanHeaderRepository;
        _productionPlanLineRepository = productionPlanLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
        _productionPlanChangeService = productionPlanChangeService;
    }

    /// <summary>
    /// 获取生产计划列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktProductionPlanHeaderDto>> GetProductionPlanHeaderListAsync(TaktProductionPlanHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktProductionPlanHeaderDto>.Create(
                new List<TaktProductionPlanHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _productionPlanHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktProductionPlanHeaderDto>.Create(
            data.Adapt<List<TaktProductionPlanHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取生产计划
    /// </summary>
    /// <param name="id">生产计划ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionPlanHeaderDto?> GetProductionPlanHeaderByIdAsync(long id)
    {
        var entity = await _productionPlanHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktProductionPlanHeaderDto>();
        await FillProductionPlanHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取生产计划选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetProductionPlanHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _productionPlanHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.PlanStatus == 1,
            x => x.ProductionPlanCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ProductionPlanCode,
            DictLabel = e.ProductionPlanCode,
        }).ToList();
    }

    /// <summary>
    /// 创建生产计划
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionPlanHeaderDto> CreateProductionPlanHeaderAsync(TaktProductionPlanHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktProductionPlanHeader>();
        var isUnique_ix_takt_logistics_manufacturing_mrp_production_plan_unique = await _uniqueValidator.IsUniqueAsync(
            _productionPlanHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ProductionPlanCode == entity.ProductionPlanCode
                && x.PlanDate == entity.PlanDate);
        if (!isUnique_ix_takt_logistics_manufacturing_mrp_production_plan_unique)
        {
            throw new TaktBusinessException("生产计划的PlantCode、ProductionPlanCode、PlanDate已存在");
        }
        if (entity.PlanVersionNo < 1)
        {
            entity.PlanVersionNo = 1;
        }
        entity = await _productionPlanHeaderRepository.CreateAsync(entity);
                await SaveProductionPlanHeaderChildrenAsync(entity, dto);
        return await GetProductionPlanHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktProductionPlanHeaderDto>();
    }

    /// <summary>
    /// 更新生产计划
    /// </summary>
    /// <param name="id">生产计划ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionPlanHeaderDto> UpdateProductionPlanHeaderAsync(long id, TaktProductionPlanHeaderUpdateDto dto)
    {
        var entity = await _productionPlanHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("生产计划不存在");
        }
        var planVersionNo = entity.PlanVersionNo;
        dto.Adapt(entity);
        entity.PlanVersionNo = planVersionNo < 1 ? 1 : planVersionNo;
        var isUnique_ix_takt_logistics_manufacturing_mrp_production_plan_unique = await _uniqueValidator.IsUniqueAsync(
            _productionPlanHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ProductionPlanCode == entity.ProductionPlanCode
                && x.PlanDate == entity.PlanDate,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mrp_production_plan_unique)
        {
            throw new TaktBusinessException("生产计划的PlantCode、ProductionPlanCode、PlanDate已存在");
        }
        await _productionPlanHeaderRepository.UpdateAsync(entity);
                await SaveProductionPlanHeaderChildrenAsync(entity, dto);
        return await GetProductionPlanHeaderByIdAsync(id) ?? throw new TaktBusinessException("生产计划不存在");
    }

    /// <summary>
    /// 删除生产计划
    /// </summary>
    /// <param name="id">生产计划ID</param>
    /// <returns>任务</returns>
    public async Task DeleteProductionPlanHeaderByIdAsync(long id)
    {
        var entity = await _productionPlanHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("生产计划不存在或已删除");
        }
        await _productionPlanLineRepository.DeleteAsync(x => x.ProductionPlanHeaderId == entity.Id);
        var deleted = await _productionPlanHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("生产计划不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除生产计划
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteProductionPlanHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteProductionPlanHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新生产计划状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionPlanHeaderDto> UpdateProductionPlanHeaderStatusAsync(TaktProductionPlanHeaderStatusDto dto)
    {
        var entity = await _productionPlanHeaderRepository.GetByIdAsync(dto.ProductionPlanHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("生产计划不存在");
        }
        entity.PlanStatus = dto.PlanStatus;
        await _productionPlanHeaderRepository.UpdateAsync(entity);
        return await GetProductionPlanHeaderByIdAsync(dto.ProductionPlanHeaderId) ?? throw new TaktBusinessException("生产计划不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetProductionPlanHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktProductionPlanHeaderTemplateDto>(
            sheetName ?? "ProductionPlanHeaderTpl",
            fileName ?? "生产计划导入模板.xlsx");
    }

    /// <summary>
    /// 导入生产计划
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportProductionPlanHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktProductionPlanHeaderImportDto>(fileStream, sheetName ?? "ProductionPlanHeaderTpl");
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
                var entity = rows[i].Adapt<TaktProductionPlanHeader>();
                var importKey = $"{entity.PlantCode}|{entity.ProductionPlanCode}|{entity.PlanDate}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、ProductionPlanCode、PlanDate）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mrp_production_plan_unique = await _uniqueValidator.IsUniqueAsync(
                    _productionPlanHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.ProductionPlanCode == entity.ProductionPlanCode
                        && x.PlanDate == entity.PlanDate);
                if (!isUnique_ix_takt_logistics_manufacturing_mrp_production_plan_unique)
                {
                    throw new TaktBusinessException("生产计划的PlantCode、ProductionPlanCode、PlanDate已存在");
                }
                await _productionPlanHeaderRepository.CreateAsync(entity);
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
    /// 导出生产计划
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportProductionPlanHeaderAsync(TaktProductionPlanHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktProductionPlanHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktProductionPlanHeaderExportDto>(),
                sheetName ?? "ProductionPlanHeader",
                fileName ?? "生产计划导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _productionPlanHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktProductionPlanHeaderExportDto>(),
                sheetName ?? "ProductionPlanHeader",
                fileName ?? "生产计划导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktProductionPlanHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ProductionPlanHeader",
            fileName ?? "生产计划导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废生产计划明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="productionPlanHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkProductionPlanHeaderItemsObsoleteAsync(long productionPlanHeaderId)
    {
        if (productionPlanHeaderId <= 0)
        {
            return;
        }
        var rows = await _productionPlanLineRepository.GetListAsync(
            x => x.ProductionPlanHeaderId == productionPlanHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _productionPlanLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充生产计划详情（加载 OneToMany 子表：生产计划明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillProductionPlanHeaderDetailsAsync(TaktProductionPlanHeaderDto dto, TaktProductionPlanHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 生产计划明细 → dto.Items（含作废行）
        var items = await _productionPlanLineRepository.GetListAsync(x => x.ProductionPlanHeaderId == entity.Id);
        dto.Items = items.Adapt<List<TaktProductionPlanLineDto>>();
    }

    /// <summary>
    /// 保存生产计划子表级联（生产计划明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveProductionPlanHeaderChildrenAsync(TaktProductionPlanHeader entity, TaktProductionPlanHeaderCreateDto dto)
    {
        // 生产计划明细（Items）
        List<TaktProductionPlanLineUpdateDto>? itemsForSave;
        if (dto is TaktProductionPlanHeaderUpdateDto updateDtoForItems && updateDtoForItems.Items != null)
        {
            itemsForSave = updateDtoForItems.Items;
        }
        else if (dto.Items != null)
        {
            itemsForSave = dto.Items.Adapt<List<TaktProductionPlanLineUpdateDto>>();
        }
        else
        {
            itemsForSave = null;
        }
        if (itemsForSave is not { Count: > 0 })
        {
            var activeLines = await _productionPlanLineRepository.GetListAsync(x => x.ProductionPlanHeaderId == entity.Id && x.IsObsolete == 0);
            if (activeLines.Count > 0)
            {
                throw new TaktBusinessException("移除生产计划明细须提交变更审批");
            }
            await MarkProductionPlanHeaderItemsObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _productionPlanLineRepository.GetListAsync(x => x.ProductionPlanHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktProductionPlanLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < itemsForSave.Count; i++)
            {
                var childDto = itemsForSave[i];
                childDto.ProductionPlanHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.ProductionPlanCode = entity.ProductionPlanCode;
                childDto.SalesForecastCode = entity.SalesForecastCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("生产计划明细第{i + 1}项与本次提交的其他项重复（CompanyCode、ProductionPlanHeaderId、LineNumber）");
                }
                if (childDto.ProductionPlanLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.ProductionPlanLineId, out var target))
                    {
                        throw new TaktBusinessException("生产计划明细不存在（ProductionPlanLineId={childDto.ProductionPlanLineId}）");
                    }
                    if (target.ProductionPlanHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("生产计划明细不属于当前主表（ProductionPlanLineId={childDto.ProductionPlanLineId}）");
                    }
                    submittedIds.Add(childDto.ProductionPlanLineId);
                    if (childDto.PlanQuantity != target.PlanQuantity
                        || childDto.PlannedStartDate != target.PlannedStartDate
                        || childDto.PlannedEndDate != target.PlannedEndDate)
                    {
                        throw new TaktBusinessException("生产计划数量和计划日期不能直接修改，请提交变更审批");
                    }
                    var isUniqueUpdate_ix_takt_logistics_manufacturing_mrp_production_plan_item_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _productionPlanLineRepository,
                        x => x.ProductionPlanHeaderId == x.ProductionPlanHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode,
                        childDto.ProductionPlanLineId);
                    if (!isUniqueUpdate_ix_takt_logistics_manufacturing_mrp_production_plan_item_line_unique)
                    {
                        throw new TaktBusinessException("生产计划明细的ProductionPlanHeaderId、LineNumber、MaterialCode已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.ProductionPlanLineId;
                    target.ProductionPlanHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _productionPlanLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_manufacturing_mrp_production_plan_item_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _productionPlanLineRepository,
                        x => x.ProductionPlanHeaderId == x.ProductionPlanHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode);
                    if (!isUniqueCreate_ix_takt_logistics_manufacturing_mrp_production_plan_item_line_unique)
                    {
                        throw new TaktBusinessException("生产计划明细的ProductionPlanHeaderId、LineNumber、MaterialCode已存在");
                    }
                    if (existingList.Any(x => x.IsObsolete == 0))
                    {
                        throw new TaktBusinessException("插单须提交变更审批");
                    }
                    var child = childDto.Adapt<TaktProductionPlanLine>();
                    child.Id = 0;
                    child.ProductionPlanHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            if (toObsolete.Count > 0)
            {
                throw new TaktBusinessException("移除生产计划明细须提交变更审批");
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.ProductionPlanCode) ? entity.ProductionPlanCode : entity.Id.ToString();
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
                await _productionPlanLineRepository.CreateRangeAsync(toCreate);
                foreach (var child in toCreate)
                {
                    await _productionPlanChangeService.RecordProductionPlanBaselineAsync(child);
                }
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建生产计划查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktProductionPlanHeader, bool>> QueryExpression(TaktProductionPlanHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktProductionPlanHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ProductionPlanCode != null && x.ProductionPlanCode.Contains(keywords))
                || (x.MaterialRequirementsPlanningCode != null && x.MaterialRequirementsPlanningCode.Contains(keywords))
                || (x.SalesForecastCode != null && x.SalesForecastCode.Contains(keywords))
                || (x.PlannerGroupName != null && x.PlannerGroupName.Contains(keywords))
                || (x.PlanDescription != null && x.PlanDescription.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ProductionPlanCode))
        {
            var productionPlanCode = queryDto.ProductionPlanCode;
            exp = exp.And(x => x.ProductionPlanCode != null && x.ProductionPlanCode.Contains(productionPlanCode));
        }

        if (queryDto?.MaterialRequirementsPlanningHeaderId.HasValue == true)
        {
            var materialRequirementsPlanningHeaderId = queryDto.MaterialRequirementsPlanningHeaderId.Value;
            exp = exp.And(x => x.MaterialRequirementsPlanningHeaderId == materialRequirementsPlanningHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialRequirementsPlanningCode))
        {
            var materialRequirementsPlanningCode = queryDto.MaterialRequirementsPlanningCode;
            exp = exp.And(x => x.MaterialRequirementsPlanningCode != null && x.MaterialRequirementsPlanningCode.Contains(materialRequirementsPlanningCode));
        }

        if (queryDto?.SalesForecastHeaderId.HasValue == true)
        {
            var salesForecastHeaderId = queryDto.SalesForecastHeaderId.Value;
            exp = exp.And(x => x.SalesForecastHeaderId == salesForecastHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesForecastCode))
        {
            var salesForecastCode = queryDto.SalesForecastCode;
            exp = exp.And(x => x.SalesForecastCode != null && x.SalesForecastCode.Contains(salesForecastCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlannerGroupCode))
        {
            var plannerGroupCode = queryDto.PlannerGroupCode;
            exp = exp.And(x => x.PlannerGroupCode == plannerGroupCode);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlannerGroupName))
        {
            var planBy = queryDto.PlannerGroupName;
            exp = exp.And(x => x.PlannerGroupName != null && x.PlannerGroupName.Contains(planBy));
        }

        if (queryDto?.TotalQuantity.HasValue == true)
        {
            var totalQuantity = queryDto.TotalQuantity.Value;
            exp = exp.And(x => x.TotalQuantity == totalQuantity);
        }

        if (queryDto?.TotalAmount.HasValue == true)
        {
            var totalAmount = queryDto.TotalAmount.Value;
            exp = exp.And(x => x.TotalAmount == totalAmount);
        }

        if (queryDto?.ConvertedQuantity.HasValue == true)
        {
            var convertedQuantity = queryDto.ConvertedQuantity.Value;
            exp = exp.And(x => x.ConvertedQuantity == convertedQuantity);
        }

        if (queryDto?.ConvertedAmount.HasValue == true)
        {
            var convertedAmount = queryDto.ConvertedAmount.Value;
            exp = exp.And(x => x.ConvertedAmount == convertedAmount);
        }

        if (queryDto?.PlanStatus.HasValue == true)
        {
            var planStatus = queryDto.PlanStatus.Value;
            exp = exp.And(x => x.PlanStatus == planStatus);
        }

        if (queryDto?.ConvertedStatus.HasValue == true)
        {
            var convertedStatus = queryDto.ConvertedStatus.Value;
            exp = exp.And(x => x.ConvertedStatus == convertedStatus);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlanDescription))
        {
            var planDescription = queryDto.PlanDescription;
            exp = exp.And(x => x.PlanDescription != null && x.PlanDescription.Contains(planDescription));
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

        if (queryDto?.PlanDateStart.HasValue == true)
        {
            var planDateStart = queryDto.PlanDateStart.Value;
            exp = exp.And(x => x.PlanDate >= planDateStart);
        }

        if (queryDto?.PlanDateEnd.HasValue == true)
        {
            var planDateEnd = queryDto.PlanDateEnd.Value;
            exp = exp.And(x => x.PlanDate <= planDateEnd);
        }

        if (queryDto?.PlanPeriodStartStart.HasValue == true)
        {
            var planPeriodStartStart = queryDto.PlanPeriodStartStart.Value;
            exp = exp.And(x => x.PlanPeriodStart >= planPeriodStartStart);
        }

        if (queryDto?.PlanPeriodStartEnd.HasValue == true)
        {
            var planPeriodStartEnd = queryDto.PlanPeriodStartEnd.Value;
            exp = exp.And(x => x.PlanPeriodStart <= planPeriodStartEnd);
        }

        if (queryDto?.PlanPeriodEndStart.HasValue == true)
        {
            var planPeriodEndStart = queryDto.PlanPeriodEndStart.Value;
            exp = exp.And(x => x.PlanPeriodEnd >= planPeriodEndStart);
        }

        if (queryDto?.PlanPeriodEndEnd.HasValue == true)
        {
            var planPeriodEndEnd = queryDto.PlanPeriodEndEnd.Value;
            exp = exp.And(x => x.PlanPeriodEnd <= planPeriodEndEnd);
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

                if (queryDto?.PlannedProductionTime.HasValue == true)
        {
            var plannedProductionTime = queryDto.PlannedProductionTime.Value;
            exp = exp.And(x => x.PlannedProductionTime == plannedProductionTime);
        }
        if (queryDto?.MinOrderQuantity.HasValue == true)
        {
            var minOrderQuantity = queryDto.MinOrderQuantity.Value;
            exp = exp.And(x => x.MinOrderQuantity == minOrderQuantity);
        }
return exp.ToExpression();
    }

    /// <summary>
    /// 是否存在任一业务查询条件（KeyWords / 字段 / 日期范围）；无参时列表与导出返回空，避免全表扫描
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>有条件为 true</returns>
    private static bool HasAnyListQueryFilter(TaktProductionPlanHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ProductionPlanCode))
        {
            return true;
        }
        if (queryDto.MaterialRequirementsPlanningHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialRequirementsPlanningCode))
        {
            return true;
        }
        if (queryDto.SalesForecastHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesForecastCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlannerGroupCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlannerGroupName))
        {
            return true;
        }
        if (queryDto.TotalQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TotalAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ConvertedQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.ConvertedAmount.HasValue)
        {
            return true;
        }
        if (queryDto.PlanStatus.HasValue)
        {
            return true;
        }
        if (queryDto.ConvertedStatus.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlanDescription))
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
        if (queryDto.PlanDateStart.HasValue || queryDto.PlanDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PlanPeriodStartStart.HasValue || queryDto.PlanPeriodStartEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PlanPeriodEndStart.HasValue || queryDto.PlanPeriodEndEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PlannedProductionTime.HasValue)
        {
            return true;
        }
        if (queryDto.MinOrderQuantity.HasValue)
        {
            return true;
        }
        return false;
    }
}
