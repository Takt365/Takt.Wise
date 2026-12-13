// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktPurchaseConditionHeaderService.cs
// 创建时间：2026-10-30
// 创建人：Takt365(Cursor AI)
// 功能描述：采购条件应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Domain.Entities.Logistics.Procurement;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Procurement;

/// <summary>
/// 采购条件应用服务
/// </summary>
public class TaktPurchaseConditionHeaderService : TaktServiceBase, ITaktPurchaseConditionHeaderService
{
    private readonly ITaktCompanyRepository<TaktPurchaseConditionHeader> _purchaseConditionHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInquiryHeader> _purchaseInquiryHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionLine> _purchaseConditionLineRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionScaleQuantity> _purchaseConditionScaleQuantityRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionScaleValue> _purchaseConditionScaleValueRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="purchaseConditionHeaderRepository">采购条件仓储</param>
    /// <param name="purchaseInquiryHeaderRepository">采购询价仓储</param>
    /// <param name="purchaseConditionLineRepository">PurchaseConditionLine仓储</param>
    /// <param name="purchaseConditionScaleQuantityRepository">采购阶梯数量仓储</param>
    /// <param name="purchaseConditionScaleValueRepository">采购阶梯价格仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="numberingGenerator">编码生成器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktPurchaseConditionHeaderService(
        ITaktCompanyRepository<TaktPurchaseConditionHeader> purchaseConditionHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseInquiryHeader> purchaseInquiryHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseConditionLine> purchaseConditionLineRepository,
        ITaktCompanyRepository<TaktPurchaseConditionScaleQuantity> purchaseConditionScaleQuantityRepository,
        ITaktCompanyRepository<TaktPurchaseConditionScaleValue> purchaseConditionScaleValueRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _purchaseConditionHeaderRepository = purchaseConditionHeaderRepository;
        _purchaseInquiryHeaderRepository = purchaseInquiryHeaderRepository;
        _purchaseConditionLineRepository = purchaseConditionLineRepository;
        _purchaseConditionScaleQuantityRepository = purchaseConditionScaleQuantityRepository;
        _purchaseConditionScaleValueRepository = purchaseConditionScaleValueRepository;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
    }

    /// <summary>
    /// 获取采购条件列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktPurchaseConditionHeaderDto>> GetPurchaseConditionHeaderListAsync(TaktPurchaseConditionHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktPurchaseConditionHeaderDto>.Create(
                new List<TaktPurchaseConditionHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _purchaseConditionHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktPurchaseConditionHeaderDto>.Create(
            data.Adapt<List<TaktPurchaseConditionHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取采购条件
    /// </summary>
    /// <param name="id">采购条件ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseConditionHeaderDto?> GetPurchaseConditionHeaderByIdAsync(long id)
    {
        var entity = await _purchaseConditionHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktPurchaseConditionHeaderDto>();
        await FillPurchaseConditionHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取采购价格选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPurchaseConditionHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _purchaseConditionHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.MaterialDescription ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.PurchaseConditionCode,
            DictLabel = e.MaterialDescription ?? e.PurchaseConditionCode,
        }).ToList();
    }

    /// <summary>
    /// 创建采购条件
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseConditionHeaderDto> CreatePurchaseConditionHeaderAsync(TaktPurchaseConditionHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktPurchaseConditionHeader>();
        var existingRows = await _purchaseConditionHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            "LG-PUR-PRC",
            existingRows.Select(x => (string?)x.PurchaseConditionCode).ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("采购价格编码生成失败");
        }
        entity.PurchaseConditionCode = generated.BusinessCode;
        await FillPurchaseInquiryLinkAsync(entity);
        var isUnique_ix_takt_logistics_procurement_purchase_condition_code_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseConditionHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PurchaseConditionCode == entity.PurchaseConditionCode);
        if (!isUnique_ix_takt_logistics_procurement_purchase_condition_code_unique)
        {
            throw new TaktBusinessException("采购条件的PlantCode、PurchaseConditionCode已存在");
        }
        entity = await _purchaseConditionHeaderRepository.CreateAsync(entity);
                await SavePurchaseConditionHeaderChildrenAsync(entity, dto);
        return await GetPurchaseConditionHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktPurchaseConditionHeaderDto>();
    }

    /// <summary>
    /// 更新采购条件
    /// </summary>
    /// <param name="id">采购条件ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseConditionHeaderDto> UpdatePurchaseConditionHeaderAsync(long id, TaktPurchaseConditionHeaderUpdateDto dto)
    {
        var entity = await _purchaseConditionHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("采购条件不存在");
        }
        dto.Adapt(entity);
        await FillPurchaseInquiryLinkAsync(entity);
        var isUnique_ix_takt_logistics_procurement_purchase_condition_code_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseConditionHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PurchaseConditionCode == entity.PurchaseConditionCode,
            id);
        if (!isUnique_ix_takt_logistics_procurement_purchase_condition_code_unique)
        {
            throw new TaktBusinessException("采购条件的PlantCode、PurchaseConditionCode已存在");
        }
        await _purchaseConditionHeaderRepository.UpdateAsync(entity);
                await SavePurchaseConditionHeaderChildrenAsync(entity, dto);
        return await GetPurchaseConditionHeaderByIdAsync(id) ?? throw new TaktBusinessException("采购条件不存在");
    }

    /// <summary>
    /// 删除采购条件
    /// </summary>
    /// <param name="id">采购条件ID</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseConditionHeaderByIdAsync(long id)
    {
        var entity = await _purchaseConditionHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("采购条件不存在或已删除");
        }
        var lines = await _purchaseConditionLineRepository.GetListAsync(x => x.PurchaseConditionHeaderId == entity.Id);
        var lineIds = lines.Select(x => x.Id).ToList();
        if (lineIds.Count > 0)
        {
            await _purchaseConditionScaleQuantityRepository.DeleteAsync(x => lineIds.Contains(x.PurchaseConditionLineId));
            await _purchaseConditionScaleValueRepository.DeleteAsync(x => lineIds.Contains(x.PurchaseConditionLineId));
        }
        await _purchaseConditionLineRepository.DeleteAsync(x => x.PurchaseConditionHeaderId == entity.Id);
        var deleted = await _purchaseConditionHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("采购条件不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除采购条件
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseConditionHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeletePurchaseConditionHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetPurchaseConditionHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktPurchaseConditionHeaderTemplateDto>(
            sheetName ?? "PurchaseConditionHeaderTpl",
            fileName ?? "采购条件导入模板.xlsx");
    }

    /// <summary>
    /// 导入采购条件
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportPurchaseConditionHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktPurchaseConditionHeaderImportDto>(fileStream, sheetName ?? "PurchaseConditionHeaderTpl");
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
                var entity = rows[i].Adapt<TaktPurchaseConditionHeader>();
                await FillPurchaseInquiryLinkAsync(entity);
                var importKey = $"{entity.PlantCode}|{entity.PurchaseConditionCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PurchaseConditionCode）");
                }
                var isUnique_ix_takt_logistics_procurement_purchase_condition_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _purchaseConditionHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PurchaseConditionCode == entity.PurchaseConditionCode);
                if (!isUnique_ix_takt_logistics_procurement_purchase_condition_code_unique)
                {
                    throw new TaktBusinessException("采购条件的PlantCode、PurchaseConditionCode已存在");
                }
                await _purchaseConditionHeaderRepository.CreateAsync(entity);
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
    /// 导出采购条件
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportPurchaseConditionHeaderAsync(TaktPurchaseConditionHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktPurchaseConditionHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseConditionHeaderExportDto>(),
                sheetName ?? "PurchaseConditionHeader",
                fileName ?? "采购条件导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _purchaseConditionHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseConditionHeaderExportDto>(),
                sheetName ?? "PurchaseConditionHeader",
                fileName ?? "采购条件导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktPurchaseConditionHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "PurchaseConditionHeader",
            fileName ?? "采购条件导出.xlsx");
    }

    // ========================================
    // 主子表级联（Header → Lines → ScaleQuantities / ScaleValues）
    // ========================================

    /// <summary>
    /// 将指定条件行下全部未作废阶梯数量标记为作废
    /// </summary>
    /// <param name="purchaseConditionLineId">条件行主键</param>
    /// <returns>任务</returns>
    private async Task MarkPurchaseConditionScaleQuantitiesObsoleteAsync(long purchaseConditionLineId)
    {
        if (purchaseConditionLineId <= 0)
        {
            return;
        }
        var rows = await _purchaseConditionScaleQuantityRepository.GetListAsync(
            x => x.PurchaseConditionLineId == purchaseConditionLineId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _purchaseConditionScaleQuantityRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 将指定条件行下全部未作废阶梯价格标记为作废
    /// </summary>
    /// <param name="purchaseConditionLineId">条件行主键</param>
    /// <returns>任务</returns>
    private async Task MarkPurchaseConditionScaleValuesObsoleteAsync(long purchaseConditionLineId)
    {
        if (purchaseConditionLineId <= 0)
        {
            return;
        }
        var rows = await _purchaseConditionScaleValueRepository.GetListAsync(
            x => x.PurchaseConditionLineId == purchaseConditionLineId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _purchaseConditionScaleValueRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 将指定主表下全部未作废采购条件行及其阶梯子表标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="purchaseConditionHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkPurchaseConditionLinesObsoleteAsync(long purchaseConditionHeaderId)
    {
        if (purchaseConditionHeaderId <= 0)
        {
            return;
        }
        var rows = await _purchaseConditionLineRepository.GetListAsync(
            x => x.PurchaseConditionHeaderId == purchaseConditionHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
            await MarkPurchaseConditionScaleQuantitiesObsoleteAsync(row.Id);
            await MarkPurchaseConditionScaleValuesObsoleteAsync(row.Id);
        }
        await _purchaseConditionLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充采购条件行下的阶梯数量/价格（一对多）
    /// </summary>
    /// <param name="lineDto">条件行 DTO</param>
    /// <returns>任务</returns>
    private async Task FillPurchaseConditionLineScalesAsync(TaktPurchaseConditionLineDto lineDto)
    {
        if (lineDto == null || lineDto.PurchaseConditionLineId <= 0)
        {
            return;
        }
        var lineId = lineDto.PurchaseConditionLineId;
        var scaleQuantities = await _purchaseConditionScaleQuantityRepository.GetListAsync(x => x.PurchaseConditionLineId == lineId);
        lineDto.ScaleQuantities = scaleQuantities.Adapt<List<TaktPurchaseConditionScaleQuantityDto>>();
        var scaleValues = await _purchaseConditionScaleValueRepository.GetListAsync(x => x.PurchaseConditionLineId == lineId);
        lineDto.ScaleValues = scaleValues.Adapt<List<TaktPurchaseConditionScaleValueDto>>();
    }

    /// <summary>
    /// 保存条件行下阶梯子表（仅当客户端显式传入集合时处理；null 表示不碰该侧阶梯）
    /// </summary>
    /// <param name="lineEntity">条件行实体</param>
    /// <param name="lineDto">条件行 Create/Update DTO</param>
    /// <returns>任务</returns>
    private async Task SavePurchaseConditionLineScalesAsync(TaktPurchaseConditionLine lineEntity, TaktPurchaseConditionLineCreateDto lineDto)
    {
        if (lineDto.ScaleQuantities != null)
        {
            List<TaktPurchaseConditionScaleQuantityUpdateDto> scaleQuantitiesForSave;
            if (lineDto is TaktPurchaseConditionLineUpdateDto updateDto && updateDto.ScaleQuantities != null)
            {
                scaleQuantitiesForSave = updateDto.ScaleQuantities;
            }
            else
            {
                scaleQuantitiesForSave = lineDto.ScaleQuantities.Adapt<List<TaktPurchaseConditionScaleQuantityUpdateDto>>();
            }
            if (scaleQuantitiesForSave.Count == 0)
            {
                await MarkPurchaseConditionScaleQuantitiesObsoleteAsync(lineEntity.Id);
            }
            else
            {
                var existingList = await _purchaseConditionScaleQuantityRepository.GetListAsync(x => x.PurchaseConditionLineId == lineEntity.Id);
                var existingById = existingList.ToDictionary(x => x.Id);
                var submittedIds = new HashSet<long>();
                var toCreate = new List<TaktPurchaseConditionScaleQuantity>();
                for (var i = 0; i < scaleQuantitiesForSave.Count; i++)
                {
                    var childDto = scaleQuantitiesForSave[i];
                    childDto.PurchaseConditionLineId = lineEntity.Id;
                    childDto.TenantCode = lineEntity.TenantCode;
                    childDto.CompanyCode = lineEntity.CompanyCode;
                    childDto.CultureCode = lineEntity.CultureCode;
                    childDto.PlantCode = lineEntity.PlantCode;
                    childDto.PurchaseConditionCode = lineEntity.PurchaseConditionCode;
                    childDto.PurchaseConditionSeq = lineEntity.PurchaseConditionSeq;
                    if (childDto.PurchaseConditionScaleQuantityId > 0)
                    {
                        if (!existingById.TryGetValue(childDto.PurchaseConditionScaleQuantityId, out var target))
                        {
                            throw new TaktBusinessException("采购阶梯数量不存在（PurchaseConditionScaleQuantityId={childDto.PurchaseConditionScaleQuantityId}）");
                        }
                        if (target.PurchaseConditionLineId != lineEntity.Id)
                        {
                            throw new TaktBusinessException("采购阶梯数量不属于当前条件行（PurchaseConditionScaleQuantityId={childDto.PurchaseConditionScaleQuantityId}）");
                        }
                        submittedIds.Add(childDto.PurchaseConditionScaleQuantityId);
                        childDto.Adapt(target);
                        target.Id = childDto.PurchaseConditionScaleQuantityId;
                        target.PurchaseConditionLineId = lineEntity.Id;
                        target.IsObsolete = 0;
                        await _purchaseConditionScaleQuantityRepository.UpdateAsync(target);
                    }
                    else
                    {
                        var child = childDto.Adapt<TaktPurchaseConditionScaleQuantity>();
                        child.Id = 0;
                        child.PurchaseConditionLineId = lineEntity.Id;
                        child.IsObsolete = 0;
                        toCreate.Add(child);
                    }
                }
                var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
                foreach (var removed in toObsolete)
                {
                    removed.IsObsolete = 1;
                    await _purchaseConditionScaleQuantityRepository.UpdateAsync(removed);
                }
                if (toCreate.Count > 0)
                {
                    await _purchaseConditionScaleQuantityRepository.CreateRangeAsync(toCreate);
                }
            }
        }
        if (lineDto.ScaleValues != null)
        {
            List<TaktPurchaseConditionScaleValueUpdateDto> scaleValuesForSave;
            if (lineDto is TaktPurchaseConditionLineUpdateDto updateDto && updateDto.ScaleValues != null)
            {
                scaleValuesForSave = updateDto.ScaleValues;
            }
            else
            {
                scaleValuesForSave = lineDto.ScaleValues.Adapt<List<TaktPurchaseConditionScaleValueUpdateDto>>();
            }
            if (scaleValuesForSave.Count == 0)
            {
                await MarkPurchaseConditionScaleValuesObsoleteAsync(lineEntity.Id);
            }
            else
            {
                var existingList = await _purchaseConditionScaleValueRepository.GetListAsync(x => x.PurchaseConditionLineId == lineEntity.Id);
                var existingById = existingList.ToDictionary(x => x.Id);
                var submittedIds = new HashSet<long>();
                var toCreate = new List<TaktPurchaseConditionScaleValue>();
                for (var i = 0; i < scaleValuesForSave.Count; i++)
                {
                    var childDto = scaleValuesForSave[i];
                    childDto.PurchaseConditionLineId = lineEntity.Id;
                    childDto.TenantCode = lineEntity.TenantCode;
                    childDto.CompanyCode = lineEntity.CompanyCode;
                    childDto.CultureCode = lineEntity.CultureCode;
                    childDto.PlantCode = lineEntity.PlantCode;
                    childDto.PurchaseConditionCode = lineEntity.PurchaseConditionCode;
                    childDto.PurchaseConditionSeq = lineEntity.PurchaseConditionSeq;
                    if (childDto.PurchaseConditionScaleValueId > 0)
                    {
                        if (!existingById.TryGetValue(childDto.PurchaseConditionScaleValueId, out var target))
                        {
                            throw new TaktBusinessException("采购阶梯价格不存在（PurchaseConditionScaleValueId={childDto.PurchaseConditionScaleValueId}）");
                        }
                        if (target.PurchaseConditionLineId != lineEntity.Id)
                        {
                            throw new TaktBusinessException("采购阶梯价格不属于当前条件行（PurchaseConditionScaleValueId={childDto.PurchaseConditionScaleValueId}）");
                        }
                        submittedIds.Add(childDto.PurchaseConditionScaleValueId);
                        childDto.Adapt(target);
                        target.Id = childDto.PurchaseConditionScaleValueId;
                        target.PurchaseConditionLineId = lineEntity.Id;
                        target.IsObsolete = 0;
                        await _purchaseConditionScaleValueRepository.UpdateAsync(target);
                    }
                    else
                    {
                        var child = childDto.Adapt<TaktPurchaseConditionScaleValue>();
                        child.Id = 0;
                        child.PurchaseConditionLineId = lineEntity.Id;
                        child.IsObsolete = 0;
                        toCreate.Add(child);
                    }
                }
                var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
                foreach (var removed in toObsolete)
                {
                    removed.IsObsolete = 1;
                    await _purchaseConditionScaleValueRepository.UpdateAsync(removed);
                }
                if (toCreate.Count > 0)
                {
                    await _purchaseConditionScaleValueRepository.CreateRangeAsync(toCreate);
                }
            }
        }
    }

    /// <summary>
    /// 填充采购条件详情（加载 Lines，并嵌套 ScaleQuantities / ScaleValues）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillPurchaseConditionHeaderDetailsAsync(TaktPurchaseConditionHeaderDto dto, TaktPurchaseConditionHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        var lines = await _purchaseConditionLineRepository.GetListAsync(x => x.PurchaseConditionHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktPurchaseConditionLineDto>>();
        if (dto.Lines == null || dto.Lines.Count == 0)
        {
            return;
        }
        foreach (var lineDto in dto.Lines)
        {
            await FillPurchaseConditionLineScalesAsync(lineDto);
        }
    }

    /// <summary>
    /// 保存采购条件子表级联（Lines；每行可再级联 ScaleQuantities / ScaleValues；未提交行标记作废）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SavePurchaseConditionHeaderChildrenAsync(TaktPurchaseConditionHeader entity, TaktPurchaseConditionHeaderCreateDto dto)
    {
        List<TaktPurchaseConditionLineUpdateDto>? linesForSave;
        if (dto is TaktPurchaseConditionHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktPurchaseConditionLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        if (linesForSave is not { Count: > 0 })
        {
            await MarkPurchaseConditionLinesObsoleteAsync(entity.Id);
            return;
        }
        var existingList = await _purchaseConditionLineRepository.GetListAsync(x => x.PurchaseConditionHeaderId == entity.Id);
        var existingById = existingList.ToDictionary(x => x.Id);
        var submittedIds = new HashSet<long>();
        for (var i = 0; i < linesForSave.Count; i++)
        {
            var childDto = linesForSave[i];
            childDto.PurchaseConditionHeaderId = entity.Id;
            childDto.TenantCode = entity.TenantCode;
            childDto.CompanyCode = entity.CompanyCode;
            childDto.CultureCode = entity.CultureCode;
            childDto.PlantCode = entity.PlantCode;
            childDto.PurchaseConditionCode = entity.PurchaseConditionCode;
            childDto.PriceType = entity.PriceType;
            if (childDto.PurchaseConditionLineId > 0)
            {
                if (!existingById.TryGetValue(childDto.PurchaseConditionLineId, out var target))
                {
                    throw new TaktBusinessException("采购条件行不存在（PurchaseConditionLineId={childDto.PurchaseConditionLineId}）");
                }
                if (target.PurchaseConditionHeaderId != entity.Id)
                {
                    throw new TaktBusinessException("采购条件行不属于当前主表（PurchaseConditionLineId={childDto.PurchaseConditionLineId}）");
                }
                submittedIds.Add(childDto.PurchaseConditionLineId);
                childDto.Adapt(target);
                target.Id = childDto.PurchaseConditionLineId;
                target.PurchaseConditionHeaderId = entity.Id;
                target.IsObsolete = 0;
                await _purchaseConditionLineRepository.UpdateAsync(target);
                await SavePurchaseConditionLineScalesAsync(target, childDto);
            }
            else
            {
                var child = childDto.Adapt<TaktPurchaseConditionLine>();
                child.Id = 0;
                child.PurchaseConditionHeaderId = entity.Id;
                child.IsObsolete = 0;
                child = await _purchaseConditionLineRepository.CreateAsync(child);
                await SavePurchaseConditionLineScalesAsync(child, childDto);
            }
        }
        var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
        foreach (var removed in toObsolete)
        {
            removed.IsObsolete = 1;
            await _purchaseConditionLineRepository.UpdateAsync(removed);
            await MarkPurchaseConditionScaleQuantitiesObsoleteAsync(removed.Id);
            await MarkPurchaseConditionScaleValuesObsoleteAsync(removed.Id);
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建采购条件查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktPurchaseConditionHeader, bool>> QueryExpression(TaktPurchaseConditionHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktPurchaseConditionHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PurchaseConditionCode != null && x.PurchaseConditionCode.Contains(keywords))
                || (x.PriceType != null && x.PriceType.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.PurchaseGroup != null && x.PurchaseGroup.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.PurchaseInquiryCode != null && x.PurchaseInquiryCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseConditionCode))
        {
            var purchaseConditionCode = queryDto.PurchaseConditionCode;
            exp = exp.And(x => x.PurchaseConditionCode != null && x.PurchaseConditionCode.Contains(purchaseConditionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriceType))
        {
            var priceType = queryDto.PriceType;
            exp = exp.And(x => x.PriceType != null && x.PriceType.Contains(priceType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierCode))
        {
            var supplierCode = queryDto.SupplierCode;
            exp = exp.And(x => x.SupplierCode != null && x.SupplierCode.Contains(supplierCode));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseGroup))
        {
            var purchaseGroup = queryDto.PurchaseGroup;
            exp = exp.And(x => x.PurchaseGroup != null && x.PurchaseGroup.Contains(purchaseGroup));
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

        if (queryDto?.PurchaseInquiryHeaderId.HasValue == true)
        {
            var purchaseInquiryHeaderId = queryDto.PurchaseInquiryHeaderId.Value;
            exp = exp.And(x => x.PurchaseInquiryHeaderId == purchaseInquiryHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseInquiryCode))
        {
            var purchaseInquiryCode = queryDto.PurchaseInquiryCode;
            exp = exp.And(x => x.PurchaseInquiryCode != null && x.PurchaseInquiryCode.Contains(purchaseInquiryCode));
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
    private static bool HasAnyListQueryFilter(TaktPurchaseConditionHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseConditionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriceType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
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
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseGroup))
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
        if (queryDto.PurchaseInquiryHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseInquiryCode))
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

    /// <summary>
    /// 按来源采购询价主键补齐冗余询价编码；未关联时清空编码
    /// </summary>
    /// <param name="entity">采购条件</param>
    private async Task FillPurchaseInquiryLinkAsync(TaktPurchaseConditionHeader entity)
    {
        if (entity.PurchaseInquiryHeaderId is not > 0)
        {
            entity.PurchaseInquiryHeaderId = null;
            entity.PurchaseInquiryCode = null;
            return;
        }
        var inquiry = await _purchaseInquiryHeaderRepository.GetByIdAsync(entity.PurchaseInquiryHeaderId.Value);
        if (inquiry == null || inquiry.TenantCode != CurrentTenantCode || inquiry.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("来源采购询价不存在");
        }
        entity.PurchaseInquiryCode = inquiry.PurchaseInquiryCode;
    }
}
