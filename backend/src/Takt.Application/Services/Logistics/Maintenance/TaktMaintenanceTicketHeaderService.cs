// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Maintenance
// 文件名称：TaktMaintenanceTicketHeaderService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：维护工单应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Maintenance;
using Takt.Domain.Entities.Logistics.Maintenance;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Maintenance;

/// <summary>
/// 维护工单应用服务
/// </summary>
public class TaktMaintenanceTicketHeaderService : TaktServiceBase, ITaktMaintenanceTicketHeaderService
{
    private readonly ITaktApprovalRepository<TaktMaintenanceTicketHeader> _maintenanceTicketHeaderRepository;
    private readonly ITaktCompanyRepository<TaktMaintenanceTicketMaterial> _maintenanceTicketMaterialRepository;
    private readonly ITaktCompanyRepository<TaktMaintenanceTicketLabor> _maintenanceTicketLaborRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="maintenanceTicketHeaderRepository">维护工单仓储</param>
    /// <param name="maintenanceTicketMaterialRepository">MaintenanceTicketMaterial仓储</param>
    /// <param name="maintenanceTicketLaborRepository">MaintenanceTicketLabor仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMaintenanceTicketHeaderService(
        ITaktApprovalRepository<TaktMaintenanceTicketHeader> maintenanceTicketHeaderRepository,
        ITaktCompanyRepository<TaktMaintenanceTicketMaterial> maintenanceTicketMaterialRepository,
        ITaktCompanyRepository<TaktMaintenanceTicketLabor> maintenanceTicketLaborRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _maintenanceTicketHeaderRepository = maintenanceTicketHeaderRepository;
        _maintenanceTicketMaterialRepository = maintenanceTicketMaterialRepository;
        _maintenanceTicketLaborRepository = maintenanceTicketLaborRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取维护工单列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMaintenanceTicketHeaderDto>> GetMaintenanceTicketHeaderListAsync(TaktMaintenanceTicketHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMaintenanceTicketHeaderDto>.Create(
                new List<TaktMaintenanceTicketHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _maintenanceTicketHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMaintenanceTicketHeaderDto>.Create(
            data.Adapt<List<TaktMaintenanceTicketHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取维护工单
    /// </summary>
    /// <param name="id">维护工单ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaintenanceTicketHeaderDto?> GetMaintenanceTicketHeaderByIdAsync(long id)
    {
        var entity = await _maintenanceTicketHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktMaintenanceTicketHeaderDto>();
        await FillMaintenanceTicketHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取维护工单选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMaintenanceTicketHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _maintenanceTicketHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.TicketStatus == 1,
            x => x.EquipmentName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.TicketCode,
            DictLabel = e.EquipmentName ?? e.TicketCode,
        }).ToList();
    }

    /// <summary>
    /// 创建维护工单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaintenanceTicketHeaderDto> CreateMaintenanceTicketHeaderAsync(TaktMaintenanceTicketHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktMaintenanceTicketHeader>();
        var isUnique_ix_takt_logistics_maintenance_ticket_code_unique = await _uniqueValidator.IsUniqueAsync(
            _maintenanceTicketHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.TicketCode == entity.TicketCode);
        if (!isUnique_ix_takt_logistics_maintenance_ticket_code_unique)
        {
            throw new TaktBusinessException("维护工单的PlantCode、TicketCode已存在");
        }
        entity = await _maintenanceTicketHeaderRepository.CreateAsync(entity);
                await SaveMaintenanceTicketHeaderChildrenAsync(entity, dto);
        return await GetMaintenanceTicketHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktMaintenanceTicketHeaderDto>();
    }

    /// <summary>
    /// 更新维护工单
    /// </summary>
    /// <param name="id">维护工单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaintenanceTicketHeaderDto> UpdateMaintenanceTicketHeaderAsync(long id, TaktMaintenanceTicketHeaderUpdateDto dto)
    {
        var entity = await _maintenanceTicketHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("维护工单不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_maintenance_ticket_code_unique = await _uniqueValidator.IsUniqueAsync(
            _maintenanceTicketHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.TicketCode == entity.TicketCode,
            id);
        if (!isUnique_ix_takt_logistics_maintenance_ticket_code_unique)
        {
            throw new TaktBusinessException("维护工单的PlantCode、TicketCode已存在");
        }
        await _maintenanceTicketHeaderRepository.UpdateAsync(entity);
                await SaveMaintenanceTicketHeaderChildrenAsync(entity, dto);
        return await GetMaintenanceTicketHeaderByIdAsync(id) ?? throw new TaktBusinessException("维护工单不存在");
    }

    /// <summary>
    /// 删除维护工单
    /// </summary>
    /// <param name="id">维护工单ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMaintenanceTicketHeaderByIdAsync(long id)
    {
        var entity = await _maintenanceTicketHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("维护工单不存在或已删除");
        }
        await _maintenanceTicketMaterialRepository.DeleteAsync(x => x.MaintenanceTicketHeaderId == entity.Id);
        await _maintenanceTicketLaborRepository.DeleteAsync(x => x.MaintenanceTicketHeaderId == entity.Id);
        var deleted = await _maintenanceTicketHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("维护工单不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除维护工单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMaintenanceTicketHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMaintenanceTicketHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新维护工单状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaintenanceTicketHeaderDto> UpdateMaintenanceTicketHeaderStatusAsync(TaktMaintenanceTicketHeaderStatusDto dto)
    {
        var entity = await _maintenanceTicketHeaderRepository.GetByIdAsync(dto.MaintenanceTicketHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("维护工单不存在");
        }
        entity.TicketStatus = dto.TicketStatus;
        await _maintenanceTicketHeaderRepository.UpdateAsync(entity);
        return await GetMaintenanceTicketHeaderByIdAsync(dto.MaintenanceTicketHeaderId) ?? throw new TaktBusinessException("维护工单不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMaintenanceTicketHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMaintenanceTicketHeaderTemplateDto>(
            sheetName ?? "MaintenanceTicketHeaderTpl",
            fileName ?? "维护工单导入模板.xlsx");
    }

    /// <summary>
    /// 导入维护工单
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMaintenanceTicketHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMaintenanceTicketHeaderImportDto>(fileStream, sheetName ?? "MaintenanceTicketHeaderTpl");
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
                var entity = rows[i].Adapt<TaktMaintenanceTicketHeader>();
                var importKey = $"{entity.PlantCode}|{entity.TicketCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、TicketCode）");
                }
                var isUnique_ix_takt_logistics_maintenance_ticket_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _maintenanceTicketHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.TicketCode == entity.TicketCode);
                if (!isUnique_ix_takt_logistics_maintenance_ticket_code_unique)
                {
                    throw new TaktBusinessException("维护工单的PlantCode、TicketCode已存在");
                }
                await _maintenanceTicketHeaderRepository.CreateAsync(entity);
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
    /// 导出维护工单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMaintenanceTicketHeaderAsync(TaktMaintenanceTicketHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMaintenanceTicketHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaintenanceTicketHeaderExportDto>(),
                sheetName ?? "MaintenanceTicketHeader",
                fileName ?? "维护工单导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _maintenanceTicketHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaintenanceTicketHeaderExportDto>(),
                sheetName ?? "MaintenanceTicketHeader",
                fileName ?? "维护工单导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMaintenanceTicketHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MaintenanceTicketHeader",
            fileName ?? "维护工单导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废维护工单领料标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="maintenanceTicketHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkMaintenanceTicketMaterialsObsoleteAsync(long maintenanceTicketHeaderId)
    {
        if (maintenanceTicketHeaderId <= 0)
        {
            return;
        }
        var rows = await _maintenanceTicketMaterialRepository.GetListAsync(
            x => x.MaintenanceTicketHeaderId == maintenanceTicketHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _maintenanceTicketMaterialRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 将指定主表下全部未作废维护工单报工标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="maintenanceTicketHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkMaintenanceTicketLaborsObsoleteAsync(long maintenanceTicketHeaderId)
    {
        if (maintenanceTicketHeaderId <= 0)
        {
            return;
        }
        var rows = await _maintenanceTicketLaborRepository.GetListAsync(
            x => x.MaintenanceTicketHeaderId == maintenanceTicketHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _maintenanceTicketLaborRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充维护工单详情（加载 OneToMany 子表：维护工单领料、维护工单报工）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillMaintenanceTicketHeaderDetailsAsync(TaktMaintenanceTicketHeaderDto dto, TaktMaintenanceTicketHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 维护工单领料 → dto.Materials（含作废行）
        var materials = await _maintenanceTicketMaterialRepository.GetListAsync(x => x.MaintenanceTicketHeaderId == entity.Id);
        dto.Materials = materials.Adapt<List<TaktMaintenanceTicketMaterialDto>>();
        // 维护工单报工 → dto.Labors（含作废行）
        var labors = await _maintenanceTicketLaborRepository.GetListAsync(x => x.MaintenanceTicketHeaderId == entity.Id);
        dto.Labors = labors.Adapt<List<TaktMaintenanceTicketLaborDto>>();
    }

    /// <summary>
    /// 保存维护工单子表级联（维护工单领料、维护工单报工；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveMaintenanceTicketHeaderChildrenAsync(TaktMaintenanceTicketHeader entity, TaktMaintenanceTicketHeaderCreateDto dto)
    {
        // 维护工单领料（Materials）
        List<TaktMaintenanceTicketMaterialUpdateDto>? materialsForSave;
        if (dto is TaktMaintenanceTicketHeaderUpdateDto updateDtoForMaterials && updateDtoForMaterials.Materials != null)
        {
            materialsForSave = updateDtoForMaterials.Materials;
        }
        else if (dto.Materials != null)
        {
            materialsForSave = dto.Materials.Adapt<List<TaktMaintenanceTicketMaterialUpdateDto>>();
        }
        else
        {
            materialsForSave = null;
        }
        if (materialsForSave is not { Count: > 0 })
        {
            await MarkMaintenanceTicketMaterialsObsoleteAsync(entity.Id);
        }
        else
        {
            var existingList = await _maintenanceTicketMaterialRepository.GetListAsync(x => x.MaintenanceTicketHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktMaintenanceTicketMaterial>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < materialsForSave.Count; i++)
            {
                var childDto = materialsForSave[i];
                childDto.MaintenanceTicketHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.TicketCode = entity.TicketCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("维护工单领料第{i + 1}项与本次提交的其他项重复（CompanyCode、MaintenanceTicketHeaderId、LineNumber）");
                }
                if (childDto.MaintenanceTicketMaterialId > 0)
                {
                    if (!existingById.TryGetValue(childDto.MaintenanceTicketMaterialId, out var target))
                    {
                        throw new TaktBusinessException("维护工单领料不存在（MaintenanceTicketMaterialId={childDto.MaintenanceTicketMaterialId}）");
                    }
                    if (target.MaintenanceTicketHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("维护工单领料不属于当前主表（MaintenanceTicketMaterialId={childDto.MaintenanceTicketMaterialId}）");
                    }
                    submittedIds.Add(childDto.MaintenanceTicketMaterialId);
                    var isUniqueUpdate_ix_takt_logistics_maintenance_ticket_material_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _maintenanceTicketMaterialRepository,
                        x => x.MaintenanceTicketHeaderId == x.MaintenanceTicketHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode,
                        childDto.MaintenanceTicketMaterialId);
                    if (!isUniqueUpdate_ix_takt_logistics_maintenance_ticket_material_order_line_unique)
                    {
                        throw new TaktBusinessException("维护工单领料的MaintenanceTicketHeaderId、LineNumber、MaterialCode已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.MaintenanceTicketMaterialId;
                    target.MaintenanceTicketHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _maintenanceTicketMaterialRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_maintenance_ticket_material_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _maintenanceTicketMaterialRepository,
                        x => x.MaintenanceTicketHeaderId == x.MaintenanceTicketHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode);
                    if (!isUniqueCreate_ix_takt_logistics_maintenance_ticket_material_order_line_unique)
                    {
                        throw new TaktBusinessException("维护工单领料的MaintenanceTicketHeaderId、LineNumber、MaterialCode已存在");
                    }
                    var child = childDto.Adapt<TaktMaintenanceTicketMaterial>();
                    child.Id = 0;
                    child.MaintenanceTicketHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _maintenanceTicketMaterialRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.TicketCode) ? entity.TicketCode : entity.Id.ToString();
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
                await _maintenanceTicketMaterialRepository.CreateRangeAsync(toCreate);
            }
        }
        // 维护工单报工（Labors）
        List<TaktMaintenanceTicketLaborUpdateDto>? laborsForSave;
        if (dto is TaktMaintenanceTicketHeaderUpdateDto updateDtoForLabors && updateDtoForLabors.Labors != null)
        {
            laborsForSave = updateDtoForLabors.Labors;
        }
        else if (dto.Labors != null)
        {
            laborsForSave = dto.Labors.Adapt<List<TaktMaintenanceTicketLaborUpdateDto>>();
        }
        else
        {
            laborsForSave = null;
        }
        if (laborsForSave is not { Count: > 0 })
        {
            await MarkMaintenanceTicketLaborsObsoleteAsync(entity.Id);
        }
        else
        {
            var existingList = await _maintenanceTicketLaborRepository.GetListAsync(x => x.MaintenanceTicketHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktMaintenanceTicketLabor>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < laborsForSave.Count; i++)
            {
                var childDto = laborsForSave[i];
                childDto.MaintenanceTicketHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.TicketCode = entity.TicketCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("维护工单报工第{i + 1}项与本次提交的其他项重复（CompanyCode、MaintenanceTicketHeaderId、LineNumber）");
                }
                if (childDto.MaintenanceTicketLaborId > 0)
                {
                    if (!existingById.TryGetValue(childDto.MaintenanceTicketLaborId, out var target))
                    {
                        throw new TaktBusinessException("维护工单报工不存在（MaintenanceTicketLaborId={childDto.MaintenanceTicketLaborId}）");
                    }
                    if (target.MaintenanceTicketHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("维护工单报工不属于当前主表（MaintenanceTicketLaborId={childDto.MaintenanceTicketLaborId}）");
                    }
                    submittedIds.Add(childDto.MaintenanceTicketLaborId);
                    var isUniqueUpdate_ix_takt_logistics_maintenance_ticket_labor_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _maintenanceTicketLaborRepository,
                        x => x.MaintenanceTicketHeaderId == x.MaintenanceTicketHeaderId
                && x.LineNumber == x.LineNumber
                && x.EmployeeCode == x.EmployeeCode,
                        childDto.MaintenanceTicketLaborId);
                    if (!isUniqueUpdate_ix_takt_logistics_maintenance_ticket_labor_order_line_unique)
                    {
                        throw new TaktBusinessException("维护工单报工的MaintenanceTicketHeaderId、LineNumber、EmployeeCode已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.MaintenanceTicketLaborId;
                    target.MaintenanceTicketHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _maintenanceTicketLaborRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_maintenance_ticket_labor_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _maintenanceTicketLaborRepository,
                        x => x.MaintenanceTicketHeaderId == x.MaintenanceTicketHeaderId
                && x.LineNumber == x.LineNumber
                && x.EmployeeCode == x.EmployeeCode);
                    if (!isUniqueCreate_ix_takt_logistics_maintenance_ticket_labor_order_line_unique)
                    {
                        throw new TaktBusinessException("维护工单报工的MaintenanceTicketHeaderId、LineNumber、EmployeeCode已存在");
                    }
                    var child = childDto.Adapt<TaktMaintenanceTicketLabor>();
                    child.Id = 0;
                    child.MaintenanceTicketHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _maintenanceTicketLaborRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.TicketCode) ? entity.TicketCode : entity.Id.ToString();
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
                await _maintenanceTicketLaborRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建维护工单查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMaintenanceTicketHeader, bool>> QueryExpression(TaktMaintenanceTicketHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMaintenanceTicketHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.TicketCode != null && x.TicketCode.Contains(keywords))
                || (x.NotificationCode != null && x.NotificationCode.Contains(keywords))
                || (x.EquipCode != null && x.EquipCode.Contains(keywords))
                || (x.EquipmentName != null && x.EquipmentName.Contains(keywords))
                || (x.WorkCenter != null && x.WorkCenter.Contains(keywords))
                || (x.AssignedTechnician != null && x.AssignedTechnician.Contains(keywords))
                || (x.MaintenanceCompany != null && x.MaintenanceCompany.Contains(keywords))
                || (x.FaultDescription != null && x.FaultDescription.Contains(keywords))
                || (x.MaintenanceContent != null && x.MaintenanceContent.Contains(keywords))
                || (x.Solution != null && x.Solution.Contains(keywords))
                || (x.CostCenterCode != null && x.CostCenterCode.Contains(keywords))
                || (x.CostElementCode != null && x.CostElementCode.Contains(keywords))
                || (x.AcceptedByEmployeeName != null && x.AcceptedByEmployeeName.Contains(keywords))
                || (x.MaintenanceImages != null && x.MaintenanceImages.Contains(keywords))
                || (x.MaintenanceDocuments != null && x.MaintenanceDocuments.Contains(keywords))
                || (x.AcceptedSummary != null && x.AcceptedSummary.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.TicketCode))
        {
            var ticketCode = queryDto.TicketCode;
            exp = exp.And(x => x.TicketCode != null && x.TicketCode.Contains(ticketCode));
        }

        if (queryDto?.MaintenanceNotificationId.HasValue == true)
        {
            var maintenanceNotificationId = queryDto.MaintenanceNotificationId.Value;
            exp = exp.And(x => x.MaintenanceNotificationId == maintenanceNotificationId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.NotificationCode))
        {
            var notificationCode = queryDto.NotificationCode;
            exp = exp.And(x => x.NotificationCode != null && x.NotificationCode.Contains(notificationCode));
        }

        if (queryDto?.EquipmentId.HasValue == true)
        {
            var equipmentId = queryDto.EquipmentId.Value;
            exp = exp.And(x => x.EquipmentId == equipmentId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EquipCode))
        {
            var equipCode = queryDto.EquipCode;
            exp = exp.And(x => x.EquipCode != null && x.EquipCode.Contains(equipCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EquipmentName))
        {
            var equipmentName = queryDto.EquipmentName;
            exp = exp.And(x => x.EquipmentName != null && x.EquipmentName.Contains(equipmentName));
        }

        if (queryDto?.MaintenanceCategory.HasValue == true)
        {
            var maintenanceCategory = queryDto.MaintenanceCategory.Value;
            exp = exp.And(x => x.MaintenanceCategory == maintenanceCategory);
        }

        if (queryDto?.MaintenanceType.HasValue == true)
        {
            var maintenanceType = queryDto.MaintenanceType.Value;
            exp = exp.And(x => x.MaintenanceType == maintenanceType);
        }

        if (queryDto?.TicketStatus.HasValue == true)
        {
            var ticketStatus = queryDto.TicketStatus.Value;
            exp = exp.And(x => x.TicketStatus == ticketStatus);
        }

        if (queryDto?.Priority.HasValue == true)
        {
            var priority = queryDto.Priority.Value;
            exp = exp.And(x => x.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WorkCenter))
        {
            var workCenter = queryDto.WorkCenter;
            exp = exp.And(x => x.WorkCenter != null && x.WorkCenter.Contains(workCenter));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AssignedTechnician))
        {
            var assignedTechnician = queryDto.AssignedTechnician;
            exp = exp.And(x => x.AssignedTechnician != null && x.AssignedTechnician.Contains(assignedTechnician));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaintenanceCompany))
        {
            var maintenanceCompany = queryDto.MaintenanceCompany;
            exp = exp.And(x => x.MaintenanceCompany != null && x.MaintenanceCompany.Contains(maintenanceCompany));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.FaultDescription))
        {
            var faultDescription = queryDto.FaultDescription;
            exp = exp.And(x => x.FaultDescription != null && x.FaultDescription.Contains(faultDescription));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaintenanceContent))
        {
            var maintenanceContent = queryDto.MaintenanceContent;
            exp = exp.And(x => x.MaintenanceContent != null && x.MaintenanceContent.Contains(maintenanceContent));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Solution))
        {
            var solution = queryDto.Solution;
            exp = exp.And(x => x.Solution != null && x.Solution.Contains(solution));
        }

        if (queryDto?.CostCenterId.HasValue == true)
        {
            var costCenterId = queryDto.CostCenterId.Value;
            exp = exp.And(x => x.CostCenterId == costCenterId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CostCenterCode))
        {
            var costCenterCode = queryDto.CostCenterCode;
            exp = exp.And(x => x.CostCenterCode != null && x.CostCenterCode.Contains(costCenterCode));
        }

        if (queryDto?.CostElementId.HasValue == true)
        {
            var costElementId = queryDto.CostElementId.Value;
            exp = exp.And(x => x.CostElementId == costElementId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CostElementCode))
        {
            var costElementCode = queryDto.CostElementCode;
            exp = exp.And(x => x.CostElementCode != null && x.CostElementCode.Contains(costElementCode));
        }

        if (queryDto?.TotalMaterialCost.HasValue == true)
        {
            var totalMaterialCost = queryDto.TotalMaterialCost.Value;
            exp = exp.And(x => x.TotalMaterialCost == totalMaterialCost);
        }

        if (queryDto?.TotalLaborCost.HasValue == true)
        {
            var totalLaborCost = queryDto.TotalLaborCost.Value;
            exp = exp.And(x => x.TotalLaborCost == totalLaborCost);
        }

        if (queryDto?.TotalOtherCost.HasValue == true)
        {
            var totalOtherCost = queryDto.TotalOtherCost.Value;
            exp = exp.And(x => x.TotalOtherCost == totalOtherCost);
        }

        if (queryDto?.TotalCost.HasValue == true)
        {
            var totalCost = queryDto.TotalCost.Value;
            exp = exp.And(x => x.TotalCost == totalCost);
        }

        if (queryDto?.SettlementStatus.HasValue == true)
        {
            var settlementStatus = queryDto.SettlementStatus.Value;
            exp = exp.And(x => x.SettlementStatus == settlementStatus);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AcceptedByEmployeeName))
        {
            var acceptedBy = queryDto.AcceptedByEmployeeName;
            exp = exp.And(x => x.AcceptedByEmployeeName != null && x.AcceptedByEmployeeName.Contains(acceptedBy));
        }

        if (queryDto?.MaintenanceResult.HasValue == true)
        {
            var maintenanceResult = queryDto.MaintenanceResult.Value;
            exp = exp.And(x => x.MaintenanceResult == maintenanceResult);
        }

        if (queryDto?.MaintenanceCycleDays.HasValue == true)
        {
            var maintenanceCycleDays = queryDto.MaintenanceCycleDays.Value;
            exp = exp.And(x => x.MaintenanceCycleDays == maintenanceCycleDays);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaintenanceImages))
        {
            var maintenanceImages = queryDto.MaintenanceImages;
            exp = exp.And(x => x.MaintenanceImages != null && x.MaintenanceImages.Contains(maintenanceImages));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaintenanceDocuments))
        {
            var maintenanceDocuments = queryDto.MaintenanceDocuments;
            exp = exp.And(x => x.MaintenanceDocuments != null && x.MaintenanceDocuments.Contains(maintenanceDocuments));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AcceptedSummary))
        {
            var acceptedSummary = queryDto.AcceptedSummary;
            exp = exp.And(x => x.AcceptedSummary != null && x.AcceptedSummary.Contains(acceptedSummary));
        }

        if (queryDto?.IsHistoryArchived.HasValue == true)
        {
            var isHistoryArchived = queryDto.IsHistoryArchived.Value;
            exp = exp.And(x => x.IsHistoryArchived == isHistoryArchived);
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

        if (queryDto?.PlannedStartTimeStart.HasValue == true)
        {
            var plannedStartTimeStart = queryDto.PlannedStartTimeStart.Value;
            exp = exp.And(x => x.PlannedStartTime >= plannedStartTimeStart);
        }

        if (queryDto?.PlannedStartTimeEnd.HasValue == true)
        {
            var plannedStartTimeEnd = queryDto.PlannedStartTimeEnd.Value;
            exp = exp.And(x => x.PlannedStartTime <= plannedStartTimeEnd);
        }

        if (queryDto?.PlannedEndTimeStart.HasValue == true)
        {
            var plannedEndTimeStart = queryDto.PlannedEndTimeStart.Value;
            exp = exp.And(x => x.PlannedEndTime >= plannedEndTimeStart);
        }

        if (queryDto?.PlannedEndTimeEnd.HasValue == true)
        {
            var plannedEndTimeEnd = queryDto.PlannedEndTimeEnd.Value;
            exp = exp.And(x => x.PlannedEndTime <= plannedEndTimeEnd);
        }

        if (queryDto?.ActualStartTimeStart.HasValue == true)
        {
            var actualStartTimeStart = queryDto.ActualStartTimeStart.Value;
            exp = exp.And(x => x.ActualStartTime >= actualStartTimeStart);
        }

        if (queryDto?.ActualStartTimeEnd.HasValue == true)
        {
            var actualStartTimeEnd = queryDto.ActualStartTimeEnd.Value;
            exp = exp.And(x => x.ActualStartTime <= actualStartTimeEnd);
        }

        if (queryDto?.ActualEndTimeStart.HasValue == true)
        {
            var actualEndTimeStart = queryDto.ActualEndTimeStart.Value;
            exp = exp.And(x => x.ActualEndTime >= actualEndTimeStart);
        }

        if (queryDto?.ActualEndTimeEnd.HasValue == true)
        {
            var actualEndTimeEnd = queryDto.ActualEndTimeEnd.Value;
            exp = exp.And(x => x.ActualEndTime <= actualEndTimeEnd);
        }

        if (queryDto?.SettlementTimeStart.HasValue == true)
        {
            var settlementTimeStart = queryDto.SettlementTimeStart.Value;
            exp = exp.And(x => x.SettlementTime >= settlementTimeStart);
        }

        if (queryDto?.SettlementTimeEnd.HasValue == true)
        {
            var settlementTimeEnd = queryDto.SettlementTimeEnd.Value;
            exp = exp.And(x => x.SettlementTime <= settlementTimeEnd);
        }

        if (queryDto?.CompletedAtStart.HasValue == true)
        {
            var completedAtStart = queryDto.CompletedAtStart.Value;
            exp = exp.And(x => x.CompletedAt >= completedAtStart);
        }

        if (queryDto?.CompletedAtEnd.HasValue == true)
        {
            var completedAtEnd = queryDto.CompletedAtEnd.Value;
            exp = exp.And(x => x.CompletedAt <= completedAtEnd);
        }

        if (queryDto?.AcceptedAtStart.HasValue == true)
        {
            var acceptedAtStart = queryDto.AcceptedAtStart.Value;
            exp = exp.And(x => x.AcceptedAt >= acceptedAtStart);
        }

        if (queryDto?.AcceptedAtEnd.HasValue == true)
        {
            var acceptedAtEnd = queryDto.AcceptedAtEnd.Value;
            exp = exp.And(x => x.AcceptedAt <= acceptedAtEnd);
        }

        if (queryDto?.NextMaintenanceDateStart.HasValue == true)
        {
            var nextMaintenanceDateStart = queryDto.NextMaintenanceDateStart.Value;
            exp = exp.And(x => x.NextMaintenanceDate >= nextMaintenanceDateStart);
        }

        if (queryDto?.NextMaintenanceDateEnd.HasValue == true)
        {
            var nextMaintenanceDateEnd = queryDto.NextMaintenanceDateEnd.Value;
            exp = exp.And(x => x.NextMaintenanceDate <= nextMaintenanceDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktMaintenanceTicketHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.TicketCode))
        {
            return true;
        }
        if (queryDto.MaintenanceNotificationId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.NotificationCode))
        {
            return true;
        }
        if (queryDto.EquipmentId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EquipCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EquipmentName))
        {
            return true;
        }
        if (queryDto.MaintenanceCategory.HasValue)
        {
            return true;
        }
        if (queryDto.MaintenanceType.HasValue)
        {
            return true;
        }
        if (queryDto.TicketStatus.HasValue)
        {
            return true;
        }
        if (queryDto.Priority.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WorkCenter))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AssignedTechnician))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaintenanceCompany))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.FaultDescription))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaintenanceContent))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Solution))
        {
            return true;
        }
        if (queryDto.CostCenterId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CostCenterCode))
        {
            return true;
        }
        if (queryDto.CostElementId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CostElementCode))
        {
            return true;
        }
        if (queryDto.TotalMaterialCost.HasValue)
        {
            return true;
        }
        if (queryDto.TotalLaborCost.HasValue)
        {
            return true;
        }
        if (queryDto.TotalOtherCost.HasValue)
        {
            return true;
        }
        if (queryDto.TotalCost.HasValue)
        {
            return true;
        }
        if (queryDto.SettlementStatus.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AcceptedByEmployeeName))
        {
            return true;
        }
        if (queryDto.MaintenanceResult.HasValue)
        {
            return true;
        }
        if (queryDto.MaintenanceCycleDays.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaintenanceImages))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaintenanceDocuments))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AcceptedSummary))
        {
            return true;
        }
        if (queryDto.IsHistoryArchived.HasValue)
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
        if (queryDto.PlannedStartTimeStart.HasValue || queryDto.PlannedStartTimeEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PlannedEndTimeStart.HasValue || queryDto.PlannedEndTimeEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ActualStartTimeStart.HasValue || queryDto.ActualStartTimeEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ActualEndTimeStart.HasValue || queryDto.ActualEndTimeEnd.HasValue)
        {
            return true;
        }
        if (queryDto.SettlementTimeStart.HasValue || queryDto.SettlementTimeEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CompletedAtStart.HasValue || queryDto.CompletedAtEnd.HasValue)
        {
            return true;
        }
        if (queryDto.AcceptedAtStart.HasValue || queryDto.AcceptedAtEnd.HasValue)
        {
            return true;
        }
        if (queryDto.NextMaintenanceDateStart.HasValue || queryDto.NextMaintenanceDateEnd.HasValue)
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
