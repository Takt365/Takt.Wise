// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktInventoryProvisionHeaderService.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：存货跌价准备应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Accounting.Financial;

/// <summary>
/// 存货跌价准备应用服务
/// </summary>
public class TaktInventoryProvisionHeaderService : TaktServiceBase, ITaktInventoryProvisionHeaderService
{
    private readonly ITaktApprovalRepository<TaktInventoryProvisionHeader> _inventoryProvisionHeaderRepository;
    private readonly ITaktCompanyRepository<TaktInventoryProvisionLine> _inventoryProvisionLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="inventoryProvisionHeaderRepository">存货跌价准备仓储</param>
    /// <param name="inventoryProvisionLineRepository">InventoryProvisionLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktInventoryProvisionHeaderService(
        ITaktApprovalRepository<TaktInventoryProvisionHeader> inventoryProvisionHeaderRepository,
        ITaktCompanyRepository<TaktInventoryProvisionLine> inventoryProvisionLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _inventoryProvisionHeaderRepository = inventoryProvisionHeaderRepository;
        _inventoryProvisionLineRepository = inventoryProvisionLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取存货跌价准备列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktInventoryProvisionHeaderDto>> GetInventoryProvisionHeaderListAsync(TaktInventoryProvisionHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktInventoryProvisionHeaderDto>.Create(
                new List<TaktInventoryProvisionHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _inventoryProvisionHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktInventoryProvisionHeaderDto>.Create(
            data.Adapt<List<TaktInventoryProvisionHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取存货跌价准备
    /// </summary>
    /// <param name="id">存货跌价准备ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionHeaderDto?> GetInventoryProvisionHeaderByIdAsync(long id)
    {
        var entity = await _inventoryProvisionHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktInventoryProvisionHeaderDto>();
        await FillInventoryProvisionHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取存货跌价准备选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetInventoryProvisionHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktInventoryProvisionHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.InventoryProvisionStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.InventoryProvisionCode != null && x.InventoryProvisionCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _inventoryProvisionHeaderRepository.GetListAsync(
            predicate,
            x => x.InventoryProvisionCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.InventoryProvisionCode,
            DictLabel = e.InventoryProvisionCode,
        }).ToList();
    }

    /// <summary>
    /// 创建存货跌价准备
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionHeaderDto> CreateInventoryProvisionHeaderAsync(TaktInventoryProvisionHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktInventoryProvisionHeader>();
        var isUnique_ix_inventory_provision_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _inventoryProvisionHeaderRepository,
            x => x.InventoryProvisionCode == entity.InventoryProvisionCode);
        if (!isUnique_ix_inventory_provision_header_code_unique)
        {
            throw new TaktBusinessException("存货跌价准备的InventoryProvisionCode已存在");
        }
        entity = await _inventoryProvisionHeaderRepository.CreateAsync(entity);
                await SaveInventoryProvisionHeaderChildrenAsync(entity, dto);
        return await GetInventoryProvisionHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktInventoryProvisionHeaderDto>();
    }

    /// <summary>
    /// 更新存货跌价准备
    /// </summary>
    /// <param name="id">存货跌价准备ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionHeaderDto> UpdateInventoryProvisionHeaderAsync(long id, TaktInventoryProvisionHeaderUpdateDto dto)
    {
        var entity = await _inventoryProvisionHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("存货跌价准备不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_inventory_provision_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _inventoryProvisionHeaderRepository,
            x => x.InventoryProvisionCode == entity.InventoryProvisionCode,
            id);
        if (!isUnique_ix_inventory_provision_header_code_unique)
        {
            throw new TaktBusinessException("存货跌价准备的InventoryProvisionCode已存在");
        }
        await _inventoryProvisionHeaderRepository.UpdateAsync(entity);
                await SaveInventoryProvisionHeaderChildrenAsync(entity, dto);
        return await GetInventoryProvisionHeaderByIdAsync(id) ?? throw new TaktBusinessException("存货跌价准备不存在");
    }

    /// <summary>
    /// 删除存货跌价准备
    /// </summary>
    /// <param name="id">存货跌价准备ID</param>
    /// <returns>任务</returns>
    public async Task DeleteInventoryProvisionHeaderByIdAsync(long id)
    {
        var entity = await _inventoryProvisionHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("存货跌价准备不存在或已删除");
        }
        await _inventoryProvisionLineRepository.DeleteAsync(x => x.InventoryProvisionHeaderId == entity.Id);
        var deleted = await _inventoryProvisionHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("存货跌价准备不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除存货跌价准备
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteInventoryProvisionHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteInventoryProvisionHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新存货跌价准备状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionHeaderDto> UpdateInventoryProvisionHeaderStatusAsync(TaktInventoryProvisionHeaderStatusDto dto)
    {
        var entity = await _inventoryProvisionHeaderRepository.GetByIdAsync(dto.InventoryProvisionHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("存货跌价准备不存在");
        }
        entity.InventoryProvisionStatus = dto.InventoryProvisionStatus;
        await _inventoryProvisionHeaderRepository.UpdateAsync(entity);
        return await GetInventoryProvisionHeaderByIdAsync(dto.InventoryProvisionHeaderId) ?? throw new TaktBusinessException("存货跌价准备不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetInventoryProvisionHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktInventoryProvisionHeaderTemplateDto>(
            sheetName ?? "InventoryProvisionHeaderTpl",
            fileName ?? "存货跌价准备导入模板.xlsx");
    }

    /// <summary>
    /// 导入存货跌价准备
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportInventoryProvisionHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktInventoryProvisionHeaderImportDto>(fileStream, sheetName ?? "InventoryProvisionHeaderTpl");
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
                var entity = rows[i].Adapt<TaktInventoryProvisionHeader>();
                var importKey = $"{entity.InventoryProvisionCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（InventoryProvisionCode）");
                }
                var isUnique_ix_inventory_provision_header_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _inventoryProvisionHeaderRepository,
                    x => x.InventoryProvisionCode == entity.InventoryProvisionCode);
                if (!isUnique_ix_inventory_provision_header_code_unique)
                {
                    throw new TaktBusinessException("存货跌价准备的InventoryProvisionCode已存在");
                }
                await _inventoryProvisionHeaderRepository.CreateAsync(entity);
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
    /// 导出存货跌价准备
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportInventoryProvisionHeaderAsync(TaktInventoryProvisionHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktInventoryProvisionHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktInventoryProvisionHeaderExportDto>(),
                sheetName ?? "InventoryProvisionHeader",
                fileName ?? "存货跌价准备导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _inventoryProvisionHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktInventoryProvisionHeaderExportDto>(),
                sheetName ?? "InventoryProvisionHeader",
                fileName ?? "存货跌价准备导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktInventoryProvisionHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "InventoryProvisionHeader",
            fileName ?? "存货跌价准备导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废存货跌价准备明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="inventoryProvisionHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkInventoryProvisionLinesObsoleteAsync(long inventoryProvisionHeaderId)
    {
        if (inventoryProvisionHeaderId <= 0)
        {
            return;
        }
        var rows = await _inventoryProvisionLineRepository.GetListAsync(
            x => x.InventoryProvisionHeaderId == inventoryProvisionHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _inventoryProvisionLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充存货跌价准备详情（加载 OneToMany 子表：存货跌价准备明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillInventoryProvisionHeaderDetailsAsync(TaktInventoryProvisionHeaderDto dto, TaktInventoryProvisionHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 存货跌价准备明细 → dto.Lines（含作废行）
        var lines = await _inventoryProvisionLineRepository.GetListAsync(x => x.InventoryProvisionHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktInventoryProvisionLineDto>>();
    }

    /// <summary>
    /// 保存存货跌价准备子表级联（存货跌价准备明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveInventoryProvisionHeaderChildrenAsync(TaktInventoryProvisionHeader entity, TaktInventoryProvisionHeaderCreateDto dto)
    {
        // 存货跌价准备明细（Lines）
        List<TaktInventoryProvisionLineUpdateDto>? linesForSave;
        if (dto is TaktInventoryProvisionHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktInventoryProvisionLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        if (linesForSave is not { Count: > 0 })
        {
            await MarkInventoryProvisionLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _inventoryProvisionLineRepository.GetListAsync(x => x.InventoryProvisionHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktInventoryProvisionLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < linesForSave.Count; i++)
            {
                var childDto = linesForSave[i];
                childDto.InventoryProvisionHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.InventoryProvisionCode = entity.InventoryProvisionCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("存货跌价准备明细第{i + 1}项与本次提交的其他项重复（CompanyCode、InventoryProvisionHeaderId、LineNumber）");
                }
                if (childDto.InventoryProvisionLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.InventoryProvisionLineId, out var target))
                    {
                        throw new TaktBusinessException("存货跌价准备明细不存在（InventoryProvisionLineId={childDto.InventoryProvisionLineId}）");
                    }
                    if (target.InventoryProvisionHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("存货跌价准备明细不属于当前主表（InventoryProvisionLineId={childDto.InventoryProvisionLineId}）");
                    }
                    submittedIds.Add(childDto.InventoryProvisionLineId);
                    var isUniqueUpdate_ix_inventory_provision_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _inventoryProvisionLineRepository,
                        x => x.InventoryProvisionHeaderId == x.InventoryProvisionHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.InventoryProvisionLineId);
                    if (!isUniqueUpdate_ix_inventory_provision_line_unique)
                    {
                        throw new TaktBusinessException("存货跌价准备明细的InventoryProvisionHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.InventoryProvisionLineId;
                    target.InventoryProvisionHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _inventoryProvisionLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_inventory_provision_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _inventoryProvisionLineRepository,
                        x => x.InventoryProvisionHeaderId == x.InventoryProvisionHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_inventory_provision_line_unique)
                    {
                        throw new TaktBusinessException("存货跌价准备明细的InventoryProvisionHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktInventoryProvisionLine>();
                    child.Id = 0;
                    child.InventoryProvisionHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _inventoryProvisionLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.InventoryProvisionCode) ? entity.InventoryProvisionCode : entity.Id.ToString();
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
                await _inventoryProvisionLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建存货跌价准备查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktInventoryProvisionHeader, bool>> QueryExpression(TaktInventoryProvisionHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktInventoryProvisionHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.InventoryProvisionCode != null && x.InventoryProvisionCode.Contains(keywords))
                || (x.InventoryProvisionTitle != null && x.InventoryProvisionTitle.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.InventoryProvisionCode))
        {
            var inventoryProvisionCode = queryDto.InventoryProvisionCode;
            exp = exp.And(x => x.InventoryProvisionCode != null && x.InventoryProvisionCode.Contains(inventoryProvisionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InventoryProvisionTitle))
        {
            var inventoryProvisionTitle = queryDto.InventoryProvisionTitle;
            exp = exp.And(x => x.InventoryProvisionTitle != null && x.InventoryProvisionTitle.Contains(inventoryProvisionTitle));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodCode))
        {
            var periodCode = queryDto.PeriodCode;
            exp = exp.And(x => x.PeriodCode != null && x.PeriodCode.Contains(periodCode));
        }

        if (queryDto?.MeasurementBasis.HasValue == true)
        {
            var measurementBasis = queryDto.MeasurementBasis.Value;
            exp = exp.And(x => x.MeasurementBasis == measurementBasis);
        }

        if (queryDto?.ProvisionScope.HasValue == true)
        {
            var provisionScope = queryDto.ProvisionScope.Value;
            exp = exp.And(x => x.ProvisionScope == provisionScope);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
        }

        if (queryDto?.TotalExtendedCost.HasValue == true)
        {
            var totalExtendedCost = queryDto.TotalExtendedCost.Value;
            exp = exp.And(x => x.TotalExtendedCost == totalExtendedCost);
        }

        if (queryDto?.TotalAgingReserve.HasValue == true)
        {
            var totalAgingReserve = queryDto.TotalAgingReserve.Value;
            exp = exp.And(x => x.TotalAgingReserve == totalAgingReserve);
        }

        if (queryDto?.TotalNrvReserve.HasValue == true)
        {
            var totalNrvReserve = queryDto.TotalNrvReserve.Value;
            exp = exp.And(x => x.TotalNrvReserve == totalNrvReserve);
        }

        if (queryDto?.TotalFinalReserve.HasValue == true)
        {
            var totalFinalReserve = queryDto.TotalFinalReserve.Value;
            exp = exp.And(x => x.TotalFinalReserve == totalFinalReserve);
        }

        if (queryDto?.TotalAdjustmentsReserve.HasValue == true)
        {
            var totalAdjustmentsReserve = queryDto.TotalAdjustmentsReserve.Value;
            exp = exp.And(x => x.TotalAdjustmentsReserve == totalAdjustmentsReserve);
        }

        if (queryDto?.TotalBStockReserve.HasValue == true)
        {
            var totalBStockReserve = queryDto.TotalBStockReserve.Value;
            exp = exp.And(x => x.TotalBStockReserve == totalBStockReserve);
        }

        if (queryDto?.TotalCStockReserve.HasValue == true)
        {
            var totalCStockReserve = queryDto.TotalCStockReserve.Value;
            exp = exp.And(x => x.TotalCStockReserve == totalCStockReserve);
        }

        if (queryDto?.TotalReserve.HasValue == true)
        {
            var totalReserve = queryDto.TotalReserve.Value;
            exp = exp.And(x => x.TotalReserve == totalReserve);
        }

        if (queryDto?.TotalCurrentReserve.HasValue == true)
        {
            var totalCurrentReserve = queryDto.TotalCurrentReserve.Value;
            exp = exp.And(x => x.TotalCurrentReserve == totalCurrentReserve);
        }

        if (queryDto?.TotalAddReserveRequired.HasValue == true)
        {
            var totalAddReserveRequired = queryDto.TotalAddReserveRequired.Value;
            exp = exp.And(x => x.TotalAddReserveRequired == totalAddReserveRequired);
        }

        if (queryDto?.InventoryProvisionStatus.HasValue == true)
        {
            var inventoryProvisionStatus = queryDto.InventoryProvisionStatus.Value;
            exp = exp.And(x => x.InventoryProvisionStatus == inventoryProvisionStatus);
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

        if (queryDto?.ProvisionDateStart.HasValue == true)
        {
            var provisionDateStart = queryDto.ProvisionDateStart.Value;
            exp = exp.And(x => x.ProvisionDate >= provisionDateStart);
        }

        if (queryDto?.ProvisionDateEnd.HasValue == true)
        {
            var provisionDateEnd = queryDto.ProvisionDateEnd.Value;
            exp = exp.And(x => x.ProvisionDate <= provisionDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktInventoryProvisionHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.InventoryProvisionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InventoryProvisionTitle))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodCode))
        {
            return true;
        }
        if (queryDto.MeasurementBasis.HasValue)
        {
            return true;
        }
        if (queryDto.ProvisionScope.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
        {
            return true;
        }
        if (queryDto.TotalExtendedCost.HasValue)
        {
            return true;
        }
        if (queryDto.TotalAgingReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalNrvReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalFinalReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalAdjustmentsReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalBStockReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalCStockReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalCurrentReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalAddReserveRequired.HasValue)
        {
            return true;
        }
        if (queryDto.InventoryProvisionStatus.HasValue)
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
        if (queryDto.ProvisionDateStart.HasValue || queryDto.ProvisionDateEnd.HasValue)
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
