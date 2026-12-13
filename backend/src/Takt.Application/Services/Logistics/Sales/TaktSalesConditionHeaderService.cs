// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesConditionHeaderService.cs
// 创建时间：2026-09-21
// 创建人：Takt365(Cursor AI)
// 功能描述：销售条件应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售条件应用服务
/// </summary>
public class TaktSalesConditionHeaderService : TaktServiceBase, ITaktSalesConditionHeaderService
{
    private readonly ITaktCompanyRepository<TaktSalesConditionHeader> _salesConditionRepository;
    private readonly ITaktCompanyRepository<TaktSalesConditionLine> _salesConditionLineRepository;
    private readonly ITaktCompanyRepository<TaktSalesConditionScaleQuantity> _salesConditionScaleQuantityRepository;
    private readonly ITaktCompanyRepository<TaktSalesConditionScaleValue> _salesConditionScaleValueRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesConditionRepository">销售条件仓储</param>
    /// <param name="salesConditionLineRepository">SalesConditionLine仓储</param>
    /// <param name="salesConditionScaleQuantityRepository">销售阶梯数量仓储</param>
    /// <param name="salesConditionScaleValueRepository">销售阶梯价格仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="numberingGenerator">业务编码生成器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesConditionHeaderService(
        ITaktCompanyRepository<TaktSalesConditionHeader> salesConditionRepository,
        ITaktCompanyRepository<TaktSalesConditionLine> salesConditionLineRepository,
        ITaktCompanyRepository<TaktSalesConditionScaleQuantity> salesConditionScaleQuantityRepository,
        ITaktCompanyRepository<TaktSalesConditionScaleValue> salesConditionScaleValueRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesConditionRepository = salesConditionRepository;
        _salesConditionLineRepository = salesConditionLineRepository;
        _salesConditionScaleQuantityRepository = salesConditionScaleQuantityRepository;
        _salesConditionScaleValueRepository = salesConditionScaleValueRepository;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
    }

    /// <summary>
    /// 获取销售条件列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSalesConditionHeaderDto>> GetSalesConditionListAsync(TaktSalesConditionHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSalesConditionHeaderDto>.Create(
                new List<TaktSalesConditionHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _salesConditionRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSalesConditionHeaderDto>.Create(
            data.Adapt<List<TaktSalesConditionHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取销售条件
    /// </summary>
    /// <param name="id">销售条件ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesConditionHeaderDto?> GetSalesConditionByIdAsync(long id)
    {
        var entity = await _salesConditionRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktSalesConditionHeaderDto>();
        await FillSalesConditionDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取销售价格选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesConditionOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _salesConditionRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.SalesConditionCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.SalesConditionCode,
            DictLabel = e.SalesConditionCode,
        }).ToList();
    }

    /// <summary>
    /// 创建销售条件
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesConditionHeaderDto> CreateSalesConditionAsync(TaktSalesConditionHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktSalesConditionHeader>();
        var existingRows = await _salesConditionRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            "LG-SLS-PRC",
            existingRows
                .Select(x => (string?)x.SalesConditionCode)
                .Where(x => x != null && x.StartsWith("44", StringComparison.Ordinal))
                .ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("销售价格编码生成失败");
        }
        entity.SalesConditionCode = generated.BusinessCode;
        var isUnique_ix_takt_logistics_sales_condition_code_unique = await _uniqueValidator.IsUniqueAsync(
            _salesConditionRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesConditionCode == entity.SalesConditionCode);
        if (!isUnique_ix_takt_logistics_sales_condition_code_unique)
        {
            throw new TaktBusinessException("销售条件的PlantCode、SalesConditionCode已存在");
        }
        entity = await _salesConditionRepository.CreateAsync(entity);
                await SaveSalesConditionChildrenAsync(entity, dto);
        return await GetSalesConditionByIdAsync(entity.Id) ?? entity.Adapt<TaktSalesConditionHeaderDto>();
    }

    /// <summary>
    /// 更新销售条件
    /// </summary>
    /// <param name="id">销售条件ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesConditionHeaderDto> UpdateSalesConditionAsync(long id, TaktSalesConditionHeaderUpdateDto dto)
    {
        var entity = await _salesConditionRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售条件不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_sales_condition_code_unique = await _uniqueValidator.IsUniqueAsync(
            _salesConditionRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesConditionCode == entity.SalesConditionCode,
            id);
        if (!isUnique_ix_takt_logistics_sales_condition_code_unique)
        {
            throw new TaktBusinessException("销售条件的PlantCode、SalesConditionCode已存在");
        }
        await _salesConditionRepository.UpdateAsync(entity);
                await SaveSalesConditionChildrenAsync(entity, dto);
        return await GetSalesConditionByIdAsync(id) ?? throw new TaktBusinessException("销售条件不存在");
    }

    /// <summary>
    /// 删除销售条件
    /// </summary>
    /// <param name="id">销售条件ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesConditionByIdAsync(long id)
    {
        var entity = await _salesConditionRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售条件不存在或已删除");
        }
        var lines = await _salesConditionLineRepository.GetListAsync(x => x.SalesConditionHeaderId == entity.Id);
        var lineIds = lines.Select(x => x.Id).ToList();
        if (lineIds.Count > 0)
        {
            await _salesConditionScaleQuantityRepository.DeleteAsync(x => lineIds.Contains(x.SalesConditionLineId));
            await _salesConditionScaleValueRepository.DeleteAsync(x => lineIds.Contains(x.SalesConditionLineId));
        }
        await _salesConditionLineRepository.DeleteAsync(x => x.SalesConditionHeaderId == entity.Id);
        var deleted = await _salesConditionRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("销售条件不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除销售条件
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesConditionBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSalesConditionByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSalesConditionTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktSalesConditionHeaderTemplateDto>(
            sheetName ?? "SalesConditionHeaderTpl",
            fileName ?? "销售条件导入模板.xlsx");
    }

    /// <summary>
    /// 导入销售条件
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSalesConditionAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSalesConditionHeaderImportDto>(fileStream, sheetName ?? "SalesConditionHeaderTpl");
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
                var entity = rows[i].Adapt<TaktSalesConditionHeader>();
                var importKey = $"{entity.PlantCode}|{entity.SalesConditionCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、SalesConditionCode）");
                }
                var isUnique_ix_takt_logistics_sales_condition_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _salesConditionRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.SalesConditionCode == entity.SalesConditionCode);
                if (!isUnique_ix_takt_logistics_sales_condition_code_unique)
                {
                    throw new TaktBusinessException("销售条件的PlantCode、SalesConditionCode已存在");
                }
                await _salesConditionRepository.CreateAsync(entity);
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
    /// 导出销售条件
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesConditionAsync(TaktSalesConditionHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSalesConditionHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesConditionHeaderExportDto>(),
                sheetName ?? "SalesConditionHeader",
                fileName ?? "销售条件导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _salesConditionRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesConditionHeaderExportDto>(),
                sheetName ?? "SalesConditionHeader",
                fileName ?? "销售条件导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSalesConditionHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "SalesConditionHeader",
            fileName ?? "销售条件导出.xlsx");
    }

    // ========================================
    // 主子表级联（Header → Lines → ScaleQuantities / ScaleValues）
    // ========================================

    /// <summary>
    /// 将指定条件行下全部未作废阶梯数量标记为作废
    /// </summary>
    /// <param name="salesConditionLineId">条件行主键</param>
    /// <returns>任务</returns>
    private async Task MarkSalesConditionScaleQuantitiesObsoleteAsync(long salesConditionLineId)
    {
        if (salesConditionLineId <= 0)
        {
            return;
        }
        var rows = await _salesConditionScaleQuantityRepository.GetListAsync(
            x => x.SalesConditionLineId == salesConditionLineId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _salesConditionScaleQuantityRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 将指定条件行下全部未作废阶梯价格标记为作废
    /// </summary>
    /// <param name="salesConditionLineId">条件行主键</param>
    /// <returns>任务</returns>
    private async Task MarkSalesConditionScaleValuesObsoleteAsync(long salesConditionLineId)
    {
        if (salesConditionLineId <= 0)
        {
            return;
        }
        var rows = await _salesConditionScaleValueRepository.GetListAsync(
            x => x.SalesConditionLineId == salesConditionLineId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _salesConditionScaleValueRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 将指定主表下全部未作废销售条件行及其阶梯子表标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="salesConditionHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkSalesConditionLinesObsoleteAsync(long salesConditionHeaderId)
    {
        if (salesConditionHeaderId <= 0)
        {
            return;
        }
        var rows = await _salesConditionLineRepository.GetListAsync(
            x => x.SalesConditionHeaderId == salesConditionHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
            await MarkSalesConditionScaleQuantitiesObsoleteAsync(row.Id);
            await MarkSalesConditionScaleValuesObsoleteAsync(row.Id);
        }
        await _salesConditionLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充销售条件行下的阶梯数量/价格（一对多）
    /// </summary>
    /// <param name="lineDto">条件行 DTO</param>
    /// <returns>任务</returns>
    private async Task FillSalesConditionLineScalesAsync(TaktSalesConditionLineDto lineDto)
    {
        if (lineDto == null || lineDto.SalesConditionLineId <= 0)
        {
            return;
        }
        var lineId = lineDto.SalesConditionLineId;
        var scaleQuantities = await _salesConditionScaleQuantityRepository.GetListAsync(x => x.SalesConditionLineId == lineId);
        lineDto.ScaleQuantities = scaleQuantities.Adapt<List<TaktSalesConditionScaleQuantityDto>>();
        var scaleValues = await _salesConditionScaleValueRepository.GetListAsync(x => x.SalesConditionLineId == lineId);
        lineDto.ScaleValues = scaleValues.Adapt<List<TaktSalesConditionScaleValueDto>>();
    }

    /// <summary>
    /// 保存条件行下阶梯子表（仅当客户端显式传入集合时处理；null 表示不碰该侧阶梯）
    /// </summary>
    /// <param name="lineEntity">条件行实体</param>
    /// <param name="lineDto">条件行 Create/Update DTO</param>
    /// <returns>任务</returns>
    private async Task SaveSalesConditionLineScalesAsync(TaktSalesConditionLine lineEntity, TaktSalesConditionLineCreateDto lineDto)
    {
        if (lineDto.ScaleQuantities != null)
        {
            List<TaktSalesConditionScaleQuantityUpdateDto> scaleQuantitiesForSave;
            if (lineDto is TaktSalesConditionLineUpdateDto updateDto && updateDto.ScaleQuantities != null)
            {
                scaleQuantitiesForSave = updateDto.ScaleQuantities;
            }
            else
            {
                scaleQuantitiesForSave = lineDto.ScaleQuantities.Adapt<List<TaktSalesConditionScaleQuantityUpdateDto>>();
            }
            if (scaleQuantitiesForSave.Count == 0)
            {
                await MarkSalesConditionScaleQuantitiesObsoleteAsync(lineEntity.Id);
            }
            else
            {
                var existingList = await _salesConditionScaleQuantityRepository.GetListAsync(x => x.SalesConditionLineId == lineEntity.Id);
                var existingById = existingList.ToDictionary(x => x.Id);
                var submittedIds = new HashSet<long>();
                var toCreate = new List<TaktSalesConditionScaleQuantity>();
                for (var i = 0; i < scaleQuantitiesForSave.Count; i++)
                {
                    var childDto = scaleQuantitiesForSave[i];
                    childDto.SalesConditionLineId = lineEntity.Id;
                    childDto.TenantCode = lineEntity.TenantCode;
                    childDto.CompanyCode = lineEntity.CompanyCode;
                    childDto.CultureCode = lineEntity.CultureCode;
                    childDto.PlantCode = lineEntity.PlantCode;
                    childDto.SalesConditionCode = lineEntity.SalesConditionCode;
                    childDto.SalesConditionSeq = lineEntity.SalesConditionSeq;
                    if (childDto.SalesConditionScaleQuantityId > 0)
                    {
                        if (!existingById.TryGetValue(childDto.SalesConditionScaleQuantityId, out var target))
                        {
                            throw new TaktBusinessException("销售阶梯数量不存在（SalesConditionScaleQuantityId={childDto.SalesConditionScaleQuantityId}）");
                        }
                        if (target.SalesConditionLineId != lineEntity.Id)
                        {
                            throw new TaktBusinessException("销售阶梯数量不属于当前条件行（SalesConditionScaleQuantityId={childDto.SalesConditionScaleQuantityId}）");
                        }
                        submittedIds.Add(childDto.SalesConditionScaleQuantityId);
                        childDto.Adapt(target);
                        target.Id = childDto.SalesConditionScaleQuantityId;
                        target.SalesConditionLineId = lineEntity.Id;
                        target.IsObsolete = 0;
                        await _salesConditionScaleQuantityRepository.UpdateAsync(target);
                    }
                    else
                    {
                        var child = childDto.Adapt<TaktSalesConditionScaleQuantity>();
                        child.Id = 0;
                        child.SalesConditionLineId = lineEntity.Id;
                        child.IsObsolete = 0;
                        toCreate.Add(child);
                    }
                }
                var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
                foreach (var removed in toObsolete)
                {
                    removed.IsObsolete = 1;
                    await _salesConditionScaleQuantityRepository.UpdateAsync(removed);
                }
                if (toCreate.Count > 0)
                {
                    await _salesConditionScaleQuantityRepository.CreateRangeAsync(toCreate);
                }
            }
        }
        if (lineDto.ScaleValues != null)
        {
            List<TaktSalesConditionScaleValueUpdateDto> scaleValuesForSave;
            if (lineDto is TaktSalesConditionLineUpdateDto updateDto && updateDto.ScaleValues != null)
            {
                scaleValuesForSave = updateDto.ScaleValues;
            }
            else
            {
                scaleValuesForSave = lineDto.ScaleValues.Adapt<List<TaktSalesConditionScaleValueUpdateDto>>();
            }
            if (scaleValuesForSave.Count == 0)
            {
                await MarkSalesConditionScaleValuesObsoleteAsync(lineEntity.Id);
            }
            else
            {
                var existingList = await _salesConditionScaleValueRepository.GetListAsync(x => x.SalesConditionLineId == lineEntity.Id);
                var existingById = existingList.ToDictionary(x => x.Id);
                var submittedIds = new HashSet<long>();
                var toCreate = new List<TaktSalesConditionScaleValue>();
                for (var i = 0; i < scaleValuesForSave.Count; i++)
                {
                    var childDto = scaleValuesForSave[i];
                    childDto.SalesConditionLineId = lineEntity.Id;
                    childDto.TenantCode = lineEntity.TenantCode;
                    childDto.CompanyCode = lineEntity.CompanyCode;
                    childDto.CultureCode = lineEntity.CultureCode;
                    childDto.PlantCode = lineEntity.PlantCode;
                    childDto.SalesConditionCode = lineEntity.SalesConditionCode;
                    childDto.SalesConditionSeq = lineEntity.SalesConditionSeq;
                    if (childDto.SalesConditionScaleValueId > 0)
                    {
                        if (!existingById.TryGetValue(childDto.SalesConditionScaleValueId, out var target))
                        {
                            throw new TaktBusinessException("销售阶梯价格不存在（SalesConditionScaleValueId={childDto.SalesConditionScaleValueId}）");
                        }
                        if (target.SalesConditionLineId != lineEntity.Id)
                        {
                            throw new TaktBusinessException("销售阶梯价格不属于当前条件行（SalesConditionScaleValueId={childDto.SalesConditionScaleValueId}）");
                        }
                        submittedIds.Add(childDto.SalesConditionScaleValueId);
                        childDto.Adapt(target);
                        target.Id = childDto.SalesConditionScaleValueId;
                        target.SalesConditionLineId = lineEntity.Id;
                        target.IsObsolete = 0;
                        await _salesConditionScaleValueRepository.UpdateAsync(target);
                    }
                    else
                    {
                        var child = childDto.Adapt<TaktSalesConditionScaleValue>();
                        child.Id = 0;
                        child.SalesConditionLineId = lineEntity.Id;
                        child.IsObsolete = 0;
                        toCreate.Add(child);
                    }
                }
                var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
                foreach (var removed in toObsolete)
                {
                    removed.IsObsolete = 1;
                    await _salesConditionScaleValueRepository.UpdateAsync(removed);
                }
                if (toCreate.Count > 0)
                {
                    await _salesConditionScaleValueRepository.CreateRangeAsync(toCreate);
                }
            }
        }
    }

    /// <summary>
    /// 填充销售条件详情（加载 Lines，并嵌套 ScaleQuantities / ScaleValues）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillSalesConditionDetailsAsync(TaktSalesConditionHeaderDto dto, TaktSalesConditionHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        var lines = await _salesConditionLineRepository.GetListAsync(x => x.SalesConditionHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktSalesConditionLineDto>>();
        if (dto.Lines == null || dto.Lines.Count == 0)
        {
            return;
        }
        foreach (var lineDto in dto.Lines)
        {
            await FillSalesConditionLineScalesAsync(lineDto);
        }
    }

    /// <summary>
    /// 保存销售条件子表级联（Lines；每行可再级联 ScaleQuantities / ScaleValues；未提交行标记作废）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveSalesConditionChildrenAsync(TaktSalesConditionHeader entity, TaktSalesConditionHeaderCreateDto dto)
    {
        List<TaktSalesConditionLineUpdateDto>? linesForSave;
        if (dto is TaktSalesConditionHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktSalesConditionLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        if (linesForSave is not { Count: > 0 })
        {
            await MarkSalesConditionLinesObsoleteAsync(entity.Id);
            return;
        }
        var existingList = await _salesConditionLineRepository.GetListAsync(x => x.SalesConditionHeaderId == entity.Id);
        var existingById = existingList.ToDictionary(x => x.Id);
        var submittedIds = new HashSet<long>();
        for (var i = 0; i < linesForSave.Count; i++)
        {
            var childDto = linesForSave[i];
            childDto.SalesConditionHeaderId = entity.Id;
            childDto.TenantCode = entity.TenantCode;
            childDto.CompanyCode = entity.CompanyCode;
            childDto.CultureCode = entity.CultureCode;
            childDto.PlantCode = entity.PlantCode;
            childDto.SalesConditionCode = entity.SalesConditionCode;
            childDto.PriceType = entity.PriceType;
            if (childDto.SalesConditionLineId > 0)
            {
                if (!existingById.TryGetValue(childDto.SalesConditionLineId, out var target))
                {
                    throw new TaktBusinessException("销售条件行不存在（SalesConditionLineId={childDto.SalesConditionLineId}）");
                }
                if (target.SalesConditionHeaderId != entity.Id)
                {
                    throw new TaktBusinessException("销售条件行不属于当前主表（SalesConditionLineId={childDto.SalesConditionLineId}）");
                }
                submittedIds.Add(childDto.SalesConditionLineId);
                childDto.Adapt(target);
                target.Id = childDto.SalesConditionLineId;
                target.SalesConditionHeaderId = entity.Id;
                target.IsObsolete = 0;
                await _salesConditionLineRepository.UpdateAsync(target);
                await SaveSalesConditionLineScalesAsync(target, childDto);
            }
            else
            {
                var child = childDto.Adapt<TaktSalesConditionLine>();
                child.Id = 0;
                child.SalesConditionHeaderId = entity.Id;
                child.IsObsolete = 0;
                child = await _salesConditionLineRepository.CreateAsync(child);
                await SaveSalesConditionLineScalesAsync(child, childDto);
            }
        }
        var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
        foreach (var removed in toObsolete)
        {
            removed.IsObsolete = 1;
            await _salesConditionLineRepository.UpdateAsync(removed);
            await MarkSalesConditionScaleQuantitiesObsoleteAsync(removed.Id);
            await MarkSalesConditionScaleValuesObsoleteAsync(removed.Id);
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建销售条件查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSalesConditionHeader, bool>> QueryExpression(TaktSalesConditionHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSalesConditionHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.SalesConditionCode != null && x.SalesConditionCode.Contains(keywords))
                || (x.PriceType != null && x.PriceType.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.SalesGroup != null && x.SalesGroup.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.SalesQuotationCode != null && x.SalesQuotationCode.Contains(keywords))
                || (x.VariableKey != null && x.VariableKey.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesConditionCode))
        {
            var salesConditionCode = queryDto.SalesConditionCode;
            exp = exp.And(x => x.SalesConditionCode != null && x.SalesConditionCode.Contains(salesConditionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriceType))
        {
            var priceType = queryDto.PriceType;
            exp = exp.And(x => x.PriceType != null && x.PriceType.Contains(priceType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerCode))
        {
            var customerCode = queryDto.CustomerCode;
            exp = exp.And(x => x.CustomerCode != null && x.CustomerCode.Contains(customerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialCode))
        {
            var materialCode = queryDto.MaterialCode;
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(materialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialDescription))
        {
            var materialDescription = queryDto.MaterialDescription;
            exp = exp.And(x => x.MaterialDescription != null && x.MaterialDescription.Contains(materialDescription));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesGroup))
        {
            var salesGroup = queryDto.SalesGroup;
            exp = exp.And(x => x.SalesGroup != null && x.SalesGroup.Contains(salesGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxCode))
        {
            var taxCode = queryDto.TaxCode;
            exp = exp.And(x => x.TaxCode != null && x.TaxCode.Contains(taxCode));
        }

        if (queryDto?.GrBasedInvoiceInspection.HasValue == true)
        {
            var grBasedInvoiceInspection = queryDto.GrBasedInvoiceInspection.Value;
            exp = exp.And(x => x.GrBasedInvoiceInspection == grBasedInvoiceInspection);
        }

        if (queryDto?.PricingDateControl.HasValue == true)
        {
            var pricingDateControl = queryDto.PricingDateControl.Value;
            exp = exp.And(x => x.PricingDateControl == pricingDateControl);
        }

        if (queryDto?.SalesQuotationHeaderId.HasValue == true)
        {
            var salesQuotationHeaderId = queryDto.SalesQuotationHeaderId.Value;
            exp = exp.And(x => x.SalesQuotationHeaderId == salesQuotationHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesQuotationCode))
        {
            var salesQuotationCode = queryDto.SalesQuotationCode;
            exp = exp.And(x => x.SalesQuotationCode != null && x.SalesQuotationCode.Contains(salesQuotationCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VariableKey))
        {
            var variableKey = queryDto.VariableKey;
            exp = exp.And(x => x.VariableKey != null && x.VariableKey.Contains(variableKey));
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
    private static bool HasAnyListQueryFilter(TaktSalesConditionHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.SalesConditionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriceType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialDescription))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxCode))
        {
            return true;
        }
        if (queryDto.GrBasedInvoiceInspection.HasValue)
        {
            return true;
        }
        if (queryDto.PricingDateControl.HasValue)
        {
            return true;
        }
        if (queryDto.SalesQuotationHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesQuotationCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VariableKey))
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
        if (queryDto.ValidFromStart.HasValue || queryDto.ValidFromEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ValidToStart.HasValue || queryDto.ValidToEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
        {
            return true;
        }
        return false;
    }
}
