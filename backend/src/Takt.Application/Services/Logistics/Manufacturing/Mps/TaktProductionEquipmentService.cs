// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mps
// 文件名称：TaktProductionEquipmentService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：生产设备应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Mps;
using Takt.Domain.Entities.Logistics.Manufacturing.Mps;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Mps;

/// <summary>
/// 生产设备应用服务
/// </summary>
public class TaktProductionEquipmentService : TaktServiceBase, ITaktProductionEquipmentService
{
    private readonly ITaktCompanyRepository<TaktProductionEquipment> _productionEquipmentRepository;
    private readonly ITaktSortOrderGenerator _sortOrderGenerator;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="productionEquipmentRepository">生产设备仓储</param>
    /// <param name="sortOrderGenerator">排序号生成器</param>
    /// <param name="numberingGenerator">编码生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktProductionEquipmentService(
        ITaktCompanyRepository<TaktProductionEquipment> productionEquipmentRepository,
        ITaktSortOrderGenerator sortOrderGenerator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _productionEquipmentRepository = productionEquipmentRepository;
        _sortOrderGenerator = sortOrderGenerator;
        _numberingGenerator = numberingGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取生产设备列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktProductionEquipmentDto>> GetProductionEquipmentListAsync(TaktProductionEquipmentQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktProductionEquipmentDto>.Create(
                new List<TaktProductionEquipmentDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _productionEquipmentRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktProductionEquipmentDto>.Create(
            data.Adapt<List<TaktProductionEquipmentDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取生产设备
    /// </summary>
    /// <param name="id">生产设备ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionEquipmentDto?> GetProductionEquipmentByIdAsync(long id)
    {
        var entity = await _productionEquipmentRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktProductionEquipmentDto>();
    }

    /// <summary>
    /// 获取生产设备选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetProductionEquipmentOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _productionEquipmentRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.EquipmentRunStatus == 1,
            x => x.ProdEquipName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ProdEquipCode,
            DictLabel = e.ProdEquipName ?? e.ProdEquipCode,
        }).ToList();
    }

    /// <summary>
    /// 创建生产设备
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionEquipmentDto> CreateProductionEquipmentAsync(TaktProductionEquipmentCreateDto dto)
    {
        var entity = dto.Adapt<TaktProductionEquipment>();
        if (!string.IsNullOrWhiteSpace(dto.NumberingRuleCode))
        {
            var generated = await _numberingGenerator.GenerateNextAsync(dto.NumberingRuleCode.Trim());
            if (string.IsNullOrWhiteSpace(generated.BusinessCode))
            {
                throw new TaktBusinessException("业务编码生成失败");
            }
            entity.ProdEquipCode = generated.BusinessCode;
        }
        else if (string.IsNullOrWhiteSpace(entity.ProdEquipCode))
        {
            throw new TaktBusinessException("生产设备编码不能为空");
        }
        var isUnique_ix_takt_logistics_manufacturing_mps_production_equipment_unique = await _uniqueValidator.IsUniqueAsync(
            _productionEquipmentRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PlacementLocation == entity.PlacementLocation
                && x.ProdEquipCode == entity.ProdEquipCode);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_production_equipment_unique)
        {
            throw new TaktBusinessException("生产设备的PlantCode、PlacementLocation、ProdEquipCode已存在");
        }
        if (entity.SortOrder <= 0)
        {
            var maxSort = await _productionEquipmentRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.EquipAdministratorId == entity.EquipAdministratorId,
                x => x.SortOrder);
            entity.SortOrder = _sortOrderGenerator.GenerateNextForMaster(entity.EquipAdministratorId.GetValueOrDefault(), maxSort);
        }
        entity = await _productionEquipmentRepository.CreateAsync(entity);
        return await GetProductionEquipmentByIdAsync(entity.Id) ?? entity.Adapt<TaktProductionEquipmentDto>();
    }

    /// <summary>
    /// 更新生产设备
    /// </summary>
    /// <param name="id">生产设备ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionEquipmentDto> UpdateProductionEquipmentAsync(long id, TaktProductionEquipmentUpdateDto dto)
    {
        var entity = await _productionEquipmentRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("生产设备不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_mps_production_equipment_unique = await _uniqueValidator.IsUniqueAsync(
            _productionEquipmentRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PlacementLocation == entity.PlacementLocation
                && x.ProdEquipCode == entity.ProdEquipCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_production_equipment_unique)
        {
            throw new TaktBusinessException("生产设备的PlantCode、PlacementLocation、ProdEquipCode已存在");
        }
        await _productionEquipmentRepository.UpdateAsync(entity);
        return await GetProductionEquipmentByIdAsync(id) ?? throw new TaktBusinessException("生产设备不存在");
    }

    /// <summary>
    /// 删除生产设备
    /// </summary>
    /// <param name="id">生产设备ID</param>
    /// <returns>任务</returns>
    public async Task DeleteProductionEquipmentByIdAsync(long id)
    {
        var deleted = await _productionEquipmentRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("生产设备不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除生产设备
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteProductionEquipmentBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteProductionEquipmentByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新生产设备状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionEquipmentDto> UpdateProductionEquipmentStatusAsync(TaktProductionEquipmentStatusDto dto)
    {
        var entity = await _productionEquipmentRepository.GetByIdAsync(dto.ProductionEquipmentId);
        if (entity == null)
        {
            throw new TaktBusinessException("生产设备不存在");
        }
        entity.EquipmentRunStatus = dto.EquipmentRunStatus;
        await _productionEquipmentRepository.UpdateAsync(entity);
        return await GetProductionEquipmentByIdAsync(dto.ProductionEquipmentId) ?? throw new TaktBusinessException("生产设备不存在");
    }

    /// <summary>
    /// 更新生产设备排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProductionEquipmentDto> UpdateProductionEquipmentSortAsync(TaktProductionEquipmentSortDto dto)
    {
        var entity = await _productionEquipmentRepository.GetByIdAsync(dto.ProductionEquipmentId);
        if (entity == null)
        {
            throw new TaktBusinessException("生产设备不存在");
        }
        entity.SortOrder = dto.SortOrder;
        await _productionEquipmentRepository.UpdateAsync(entity);
        return await GetProductionEquipmentByIdAsync(dto.ProductionEquipmentId) ?? throw new TaktBusinessException("生产设备不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetProductionEquipmentTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktProductionEquipmentTemplateDto>(
            sheetName ?? "ProductionEquipmentTpl",
            fileName ?? "生产设备导入模板.xlsx");
    }

    /// <summary>
    /// 导入生产设备
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportProductionEquipmentAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktProductionEquipmentImportDto>(fileStream, sheetName ?? "ProductionEquipmentTpl");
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
                var entity = rows[i].Adapt<TaktProductionEquipment>();
                var importKey = $"{entity.PlantCode}|{entity.PlacementLocation}|{entity.ProdEquipCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PlacementLocation、ProdEquipCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mps_production_equipment_unique = await _uniqueValidator.IsUniqueAsync(
                    _productionEquipmentRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PlacementLocation == entity.PlacementLocation
                        && x.ProdEquipCode == entity.ProdEquipCode);
                if (!isUnique_ix_takt_logistics_manufacturing_mps_production_equipment_unique)
                {
                    throw new TaktBusinessException("生产设备的PlantCode、PlacementLocation、ProdEquipCode已存在");
                }
                if (entity.SortOrder <= 0)
                {
                    var maxSort = await _productionEquipmentRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.EquipAdministratorId == entity.EquipAdministratorId,
                        x => x.SortOrder);
                    entity.SortOrder = _sortOrderGenerator.GenerateNextForMaster(entity.EquipAdministratorId.GetValueOrDefault(), maxSort);
                }
                await _productionEquipmentRepository.CreateAsync(entity);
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
    /// 导出生产设备
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportProductionEquipmentAsync(TaktProductionEquipmentQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktProductionEquipmentQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktProductionEquipmentExportDto>(),
                sheetName ?? "ProductionEquipment",
                fileName ?? "生产设备导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _productionEquipmentRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktProductionEquipmentExportDto>(),
                sheetName ?? "ProductionEquipment",
                fileName ?? "生产设备导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktProductionEquipmentExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ProductionEquipment",
            fileName ?? "生产设备导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建生产设备查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktProductionEquipment, bool>> QueryExpression(TaktProductionEquipmentQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktProductionEquipment>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ProdEquipCode != null && x.ProdEquipCode.Contains(keywords))
                || (x.ProdEquipName != null && x.ProdEquipName.Contains(keywords))
                || (x.Manufacturer != null && x.Manufacturer.Contains(keywords))
                || (x.EquipBrand != null && x.EquipBrand.Contains(keywords))
                || (x.MachineType != null && x.MachineType.Contains(keywords))
                || (x.ModelCode != null && x.ModelCode.Contains(keywords))
                || (x.SerialCode != null && x.SerialCode.Contains(keywords))
                || (x.EquipSpecification != null && x.EquipSpecification.Contains(keywords))
                || (x.MaxToolingDimension != null && x.MaxToolingDimension.Contains(keywords))
                || (x.MinToolingDimension != null && x.MinToolingDimension.Contains(keywords))
                || (x.ToolingHeightRange != null && x.ToolingHeightRange.Contains(keywords))
                || (x.ToolingCode != null && x.ToolingCode.Contains(keywords))
                || (x.PlatenSize != null && x.PlatenSize.Contains(keywords))
                || (x.OperatingTempRange != null && x.OperatingTempRange.Contains(keywords))
                || (x.OperatingHumidityRange != null && x.OperatingHumidityRange.Contains(keywords))
                || (x.InterfaceType != null && x.InterfaceType.Contains(keywords))
                || (x.PlacementLocation != null && x.PlacementLocation.Contains(keywords))
                || (x.EquipAdministratorName != null && x.EquipAdministratorName.Contains(keywords))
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

        if (queryDto?.EquipCategory.HasValue == true)
        {
            var equipCategory = queryDto.EquipCategory.Value;
            exp = exp.And(x => x.EquipCategory == equipCategory);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProdEquipCode))
        {
            var prodEquipCode = queryDto.ProdEquipCode;
            exp = exp.And(x => x.ProdEquipCode != null && x.ProdEquipCode.Contains(prodEquipCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProdEquipName))
        {
            var prodEquipName = queryDto.ProdEquipName;
            exp = exp.And(x => x.ProdEquipName != null && x.ProdEquipName.Contains(prodEquipName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Manufacturer))
        {
            var manufacturer = queryDto.Manufacturer;
            exp = exp.And(x => x.Manufacturer != null && x.Manufacturer.Contains(manufacturer));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EquipBrand))
        {
            var equipBrand = queryDto.EquipBrand;
            exp = exp.And(x => x.EquipBrand != null && x.EquipBrand.Contains(equipBrand));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MachineType))
        {
            var machineType = queryDto.MachineType;
            exp = exp.And(x => x.MachineType != null && x.MachineType.Contains(machineType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ModelCode))
        {
            var modelCode = queryDto.ModelCode;
            exp = exp.And(x => x.ModelCode != null && x.ModelCode.Contains(modelCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SerialCode))
        {
            var serialCode = queryDto.SerialCode;
            exp = exp.And(x => x.SerialCode != null && x.SerialCode.Contains(serialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EquipSpecification))
        {
            var equipSpecification = queryDto.EquipSpecification;
            exp = exp.And(x => x.EquipSpecification != null && x.EquipSpecification.Contains(equipSpecification));
        }

        if (queryDto?.StdCycleTimeSeconds.HasValue == true)
        {
            var stdCycleTimeSeconds = queryDto.StdCycleTimeSeconds.Value;
            exp = exp.And(x => x.StdCycleTimeSeconds == stdCycleTimeSeconds);
        }

        if (queryDto?.StdMinutesPerUnit.HasValue == true)
        {
            var stdMinutesPerUnit = queryDto.StdMinutesPerUnit.Value;
            exp = exp.And(x => x.StdMinutesPerUnit == stdMinutesPerUnit);
        }

        if (queryDto?.StdMinutesPerCycle.HasValue == true)
        {
            var stdMinutesPerCycle = queryDto.StdMinutesPerCycle.Value;
            exp = exp.And(x => x.StdMinutesPerCycle == stdMinutesPerCycle);
        }

        if (queryDto?.TheoreticalSpm.HasValue == true)
        {
            var theoreticalSpm = queryDto.TheoreticalSpm.Value;
            exp = exp.And(x => x.TheoreticalSpm == theoreticalSpm);
        }

        if (queryDto?.TheoreticalCycleTimeSeconds.HasValue == true)
        {
            var theoreticalCycleTimeSeconds = queryDto.TheoreticalCycleTimeSeconds.Value;
            exp = exp.And(x => x.TheoreticalCycleTimeSeconds == theoreticalCycleTimeSeconds);
        }

        if (queryDto?.StdEquipHourlyCapacity.HasValue == true)
        {
            var stdEquipHourlyCapacity = queryDto.StdEquipHourlyCapacity.Value;
            exp = exp.And(x => x.StdEquipHourlyCapacity == stdEquipHourlyCapacity);
        }

        if (queryDto?.AvailabilityRate.HasValue == true)
        {
            var availabilityRate = queryDto.AvailabilityRate.Value;
            exp = exp.And(x => x.AvailabilityRate == availabilityRate);
        }

        if (queryDto?.PerformanceRate.HasValue == true)
        {
            var performanceRate = queryDto.PerformanceRate.Value;
            exp = exp.And(x => x.PerformanceRate == performanceRate);
        }

        if (queryDto?.SetupMinutes.HasValue == true)
        {
            var setupMinutes = queryDto.SetupMinutes.Value;
            exp = exp.And(x => x.SetupMinutes == setupMinutes);
        }

        if (queryDto?.ToolingChangeMinutes.HasValue == true)
        {
            var toolingChangeMinutes = queryDto.ToolingChangeMinutes.Value;
            exp = exp.And(x => x.ToolingChangeMinutes == toolingChangeMinutes);
        }

        if (queryDto?.MaterialChangeMinutes.HasValue == true)
        {
            var materialChangeMinutes = queryDto.MaterialChangeMinutes.Value;
            exp = exp.And(x => x.MaterialChangeMinutes == materialChangeMinutes);
        }

        if (queryDto?.MtbfHours.HasValue == true)
        {
            var mtbfHours = queryDto.MtbfHours.Value;
            exp = exp.And(x => x.MtbfHours == mtbfHours);
        }

        if (queryDto?.MttrHours.HasValue == true)
        {
            var mttrHours = queryDto.MttrHours.Value;
            exp = exp.And(x => x.MttrHours == mttrHours);
        }

        if (queryDto?.RepeatabilityAccuracy.HasValue == true)
        {
            var repeatabilityAccuracy = queryDto.RepeatabilityAccuracy.Value;
            exp = exp.And(x => x.RepeatabilityAccuracy == repeatabilityAccuracy);
        }

        if (queryDto?.ShutHeightAccuracy.HasValue == true)
        {
            var shutHeightAccuracy = queryDto.ShutHeightAccuracy.Value;
            exp = exp.And(x => x.ShutHeightAccuracy == shutHeightAccuracy);
        }

        if (queryDto?.InjectionAccuracy.HasValue == true)
        {
            var injectionAccuracy = queryDto.InjectionAccuracy.Value;
            exp = exp.And(x => x.InjectionAccuracy == injectionAccuracy);
        }

        if (queryDto?.TemperatureControlAccuracy.HasValue == true)
        {
            var temperatureControlAccuracy = queryDto.TemperatureControlAccuracy.Value;
            exp = exp.And(x => x.TemperatureControlAccuracy == temperatureControlAccuracy);
        }

        if (queryDto?.PressureControlAccuracy.HasValue == true)
        {
            var pressureControlAccuracy = queryDto.PressureControlAccuracy.Value;
            exp = exp.And(x => x.PressureControlAccuracy == pressureControlAccuracy);
        }

        if (queryDto?.ProcessCapabilityCpk.HasValue == true)
        {
            var processCapabilityCpk = queryDto.ProcessCapabilityCpk.Value;
            exp = exp.And(x => x.ProcessCapabilityCpk == processCapabilityCpk);
        }

        if (queryDto?.MaxDimensionalTolerance.HasValue == true)
        {
            var maxDimensionalTolerance = queryDto.MaxDimensionalTolerance.Value;
            exp = exp.And(x => x.MaxDimensionalTolerance == maxDimensionalTolerance);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaxToolingDimension))
        {
            var maxToolingDimension = queryDto.MaxToolingDimension;
            exp = exp.And(x => x.MaxToolingDimension != null && x.MaxToolingDimension.Contains(maxToolingDimension));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MinToolingDimension))
        {
            var minToolingDimension = queryDto.MinToolingDimension;
            exp = exp.And(x => x.MinToolingDimension != null && x.MinToolingDimension.Contains(minToolingDimension));
        }

        if (queryDto?.MaxToolingWeightTon.HasValue == true)
        {
            var maxToolingWeightTon = queryDto.MaxToolingWeightTon.Value;
            exp = exp.And(x => x.MaxToolingWeightTon == maxToolingWeightTon);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ToolingHeightRange))
        {
            var toolingHeightRange = queryDto.ToolingHeightRange;
            exp = exp.And(x => x.ToolingHeightRange != null && x.ToolingHeightRange.Contains(toolingHeightRange));
        }

        if (queryDto?.EjectionType.HasValue == true)
        {
            var ejectionType = queryDto.EjectionType.Value;
            exp = exp.And(x => x.EjectionType == ejectionType);
        }

        if (queryDto?.EjectionStrokeMm.HasValue == true)
        {
            var ejectionStrokeMm = queryDto.EjectionStrokeMm.Value;
            exp = exp.And(x => x.EjectionStrokeMm == ejectionStrokeMm);
        }

        if (queryDto?.CavityCount.HasValue == true)
        {
            var cavityCount = queryDto.CavityCount.Value;
            exp = exp.And(x => x.CavityCount == cavityCount);
        }

        if (queryDto?.QuickToolingChange.HasValue == true)
        {
            var quickToolingChange = queryDto.QuickToolingChange.Value;
            exp = exp.And(x => x.QuickToolingChange == quickToolingChange);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ToolingCode))
        {
            var toolingCode = queryDto.ToolingCode;
            exp = exp.And(x => x.ToolingCode != null && x.ToolingCode.Contains(toolingCode));
        }

        if (queryDto?.RatedTonnage.HasValue == true)
        {
            var ratedTonnage = queryDto.RatedTonnage.Value;
            exp = exp.And(x => x.RatedTonnage == ratedTonnage);
        }

        if (queryDto?.ClampingForceKn.HasValue == true)
        {
            var clampingForceKn = queryDto.ClampingForceKn.Value;
            exp = exp.And(x => x.ClampingForceKn == clampingForceKn);
        }

        if (queryDto?.MaxStrokeMm.HasValue == true)
        {
            var maxStrokeMm = queryDto.MaxStrokeMm.Value;
            exp = exp.And(x => x.MaxStrokeMm == maxStrokeMm);
        }

        if (queryDto?.OpenStrokeMm.HasValue == true)
        {
            var openStrokeMm = queryDto.OpenStrokeMm.Value;
            exp = exp.And(x => x.OpenStrokeMm == openStrokeMm);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlatenSize))
        {
            var platenSize = queryDto.PlatenSize;
            exp = exp.And(x => x.PlatenSize != null && x.PlatenSize.Contains(platenSize));
        }

        if (queryDto?.RatedVoltage.HasValue == true)
        {
            var ratedVoltage = queryDto.RatedVoltage.Value;
            exp = exp.And(x => x.RatedVoltage == ratedVoltage);
        }

        if (queryDto?.RatedPowerKw.HasValue == true)
        {
            var ratedPowerKw = queryDto.RatedPowerKw.Value;
            exp = exp.And(x => x.RatedPowerKw == ratedPowerKw);
        }

        if (queryDto?.AirConsumptionLpm.HasValue == true)
        {
            var airConsumptionLpm = queryDto.AirConsumptionLpm.Value;
            exp = exp.And(x => x.AirConsumptionLpm == airConsumptionLpm);
        }

        if (queryDto?.CoolingWaterFlowLpm.HasValue == true)
        {
            var coolingWaterFlowLpm = queryDto.CoolingWaterFlowLpm.Value;
            exp = exp.And(x => x.CoolingWaterFlowLpm == coolingWaterFlowLpm);
        }

        if (queryDto?.OperatorCount.HasValue == true)
        {
            var operatorCount = queryDto.OperatorCount.Value;
            exp = exp.And(x => x.OperatorCount == operatorCount);
        }

        if (queryDto?.IsCriticalResource.HasValue == true)
        {
            var isCriticalResource = queryDto.IsCriticalResource.Value;
            exp = exp.And(x => x.IsCriticalResource == isCriticalResource);
        }

        if (queryDto?.ParallelCapacity.HasValue == true)
        {
            var parallelCapacity = queryDto.ParallelCapacity.Value;
            exp = exp.And(x => x.ParallelCapacity == parallelCapacity);
        }

        if (queryDto?.AllowRushOrder.HasValue == true)
        {
            var allowRushOrder = queryDto.AllowRushOrder.Value;
            exp = exp.And(x => x.AllowRushOrder == allowRushOrder);
        }

        if (queryDto?.WarmupMinutes.HasValue == true)
        {
            var warmupMinutes = queryDto.WarmupMinutes.Value;
            exp = exp.And(x => x.WarmupMinutes == warmupMinutes);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OperatingTempRange))
        {
            var operatingTempRange = queryDto.OperatingTempRange;
            exp = exp.And(x => x.OperatingTempRange != null && x.OperatingTempRange.Contains(operatingTempRange));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OperatingHumidityRange))
        {
            var operatingHumidityRange = queryDto.OperatingHumidityRange;
            exp = exp.And(x => x.OperatingHumidityRange != null && x.OperatingHumidityRange.Contains(operatingHumidityRange));
        }

        if (queryDto?.NoiseLevelDb.HasValue == true)
        {
            var noiseLevelDb = queryDto.NoiseLevelDb.Value;
            exp = exp.And(x => x.NoiseLevelDb == noiseLevelDb);
        }

        if (queryDto?.EquipmentRunStatus.HasValue == true)
        {
            var equipmentRunStatus = queryDto.EquipmentRunStatus.Value;
            exp = exp.And(x => x.EquipmentRunStatus == equipmentRunStatus);
        }

        if (queryDto?.MaintenanceIntervalHours.HasValue == true)
        {
            var maintenanceIntervalHours = queryDto.MaintenanceIntervalHours.Value;
            exp = exp.And(x => x.MaintenanceIntervalHours == maintenanceIntervalHours);
        }

        if (queryDto?.CumulativeRunHours.HasValue == true)
        {
            var cumulativeRunHours = queryDto.CumulativeRunHours.Value;
            exp = exp.And(x => x.CumulativeRunHours == cumulativeRunHours);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InterfaceType))
        {
            var interfaceType = queryDto.InterfaceType;
            exp = exp.And(x => x.InterfaceType != null && x.InterfaceType.Contains(interfaceType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlacementLocation))
        {
            var placementLocation = queryDto.PlacementLocation;
            exp = exp.And(x => x.PlacementLocation != null && x.PlacementLocation.Contains(placementLocation));
        }

        if (queryDto?.EquipAdministratorId.HasValue == true)
        {
            var equipAdministratorId = queryDto.EquipAdministratorId.Value;
            exp = exp.And(x => x.EquipAdministratorId == equipAdministratorId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EquipAdministratorName))
        {
            var equipAdministratorName = queryDto.EquipAdministratorName;
            exp = exp.And(x => x.EquipAdministratorName != null && x.EquipAdministratorName.Contains(equipAdministratorName));
        }

        if (queryDto?.SortOrder.HasValue == true)
        {
            var sortOrder = queryDto.SortOrder.Value;
            exp = exp.And(x => x.SortOrder == sortOrder);
        }

        if (queryDto?.ProdEquipStatus.HasValue == true)
        {
            var prodEquipStatus = queryDto.ProdEquipStatus.Value;
            exp = exp.And(x => x.ProdEquipStatus == prodEquipStatus);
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

        if (queryDto?.ManufacturingDateStart.HasValue == true)
        {
            var manufacturingDateStart = queryDto.ManufacturingDateStart.Value;
            exp = exp.And(x => x.ManufacturingDate >= manufacturingDateStart);
        }

        if (queryDto?.ManufacturingDateEnd.HasValue == true)
        {
            var manufacturingDateEnd = queryDto.ManufacturingDateEnd.Value;
            exp = exp.And(x => x.ManufacturingDate <= manufacturingDateEnd);
        }

        if (queryDto?.CommissioningDateStart.HasValue == true)
        {
            var commissioningDateStart = queryDto.CommissioningDateStart.Value;
            exp = exp.And(x => x.CommissioningDate >= commissioningDateStart);
        }

        if (queryDto?.CommissioningDateEnd.HasValue == true)
        {
            var commissioningDateEnd = queryDto.CommissioningDateEnd.Value;
            exp = exp.And(x => x.CommissioningDate <= commissioningDateEnd);
        }

        if (queryDto?.DecommissioningDateStart.HasValue == true)
        {
            var decommissioningDateStart = queryDto.DecommissioningDateStart.Value;
            exp = exp.And(x => x.DecommissioningDate >= decommissioningDateStart);
        }

        if (queryDto?.DecommissioningDateEnd.HasValue == true)
        {
            var decommissioningDateEnd = queryDto.DecommissioningDateEnd.Value;
            exp = exp.And(x => x.DecommissioningDate <= decommissioningDateEnd);
        }

        if (queryDto?.ScrapDateStart.HasValue == true)
        {
            var scrapDateStart = queryDto.ScrapDateStart.Value;
            exp = exp.And(x => x.ScrapDate >= scrapDateStart);
        }

        if (queryDto?.ScrapDateEnd.HasValue == true)
        {
            var scrapDateEnd = queryDto.ScrapDateEnd.Value;
            exp = exp.And(x => x.ScrapDate <= scrapDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktProductionEquipmentQueryDto? queryDto)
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
        if (queryDto.EquipCategory.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProdEquipCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProdEquipName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Manufacturer))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EquipBrand))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MachineType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ModelCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SerialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EquipSpecification))
        {
            return true;
        }
        if (queryDto.StdCycleTimeSeconds.HasValue)
        {
            return true;
        }
        if (queryDto.StdMinutesPerUnit.HasValue)
        {
            return true;
        }
        if (queryDto.StdMinutesPerCycle.HasValue)
        {
            return true;
        }
        if (queryDto.TheoreticalSpm.HasValue)
        {
            return true;
        }
        if (queryDto.TheoreticalCycleTimeSeconds.HasValue)
        {
            return true;
        }
        if (queryDto.StdEquipHourlyCapacity.HasValue)
        {
            return true;
        }
        if (queryDto.AvailabilityRate.HasValue)
        {
            return true;
        }
        if (queryDto.PerformanceRate.HasValue)
        {
            return true;
        }
        if (queryDto.SetupMinutes.HasValue)
        {
            return true;
        }
        if (queryDto.ToolingChangeMinutes.HasValue)
        {
            return true;
        }
        if (queryDto.MaterialChangeMinutes.HasValue)
        {
            return true;
        }
        if (queryDto.MtbfHours.HasValue)
        {
            return true;
        }
        if (queryDto.MttrHours.HasValue)
        {
            return true;
        }
        if (queryDto.RepeatabilityAccuracy.HasValue)
        {
            return true;
        }
        if (queryDto.ShutHeightAccuracy.HasValue)
        {
            return true;
        }
        if (queryDto.InjectionAccuracy.HasValue)
        {
            return true;
        }
        if (queryDto.TemperatureControlAccuracy.HasValue)
        {
            return true;
        }
        if (queryDto.PressureControlAccuracy.HasValue)
        {
            return true;
        }
        if (queryDto.ProcessCapabilityCpk.HasValue)
        {
            return true;
        }
        if (queryDto.MaxDimensionalTolerance.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaxToolingDimension))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MinToolingDimension))
        {
            return true;
        }
        if (queryDto.MaxToolingWeightTon.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ToolingHeightRange))
        {
            return true;
        }
        if (queryDto.EjectionType.HasValue)
        {
            return true;
        }
        if (queryDto.EjectionStrokeMm.HasValue)
        {
            return true;
        }
        if (queryDto.CavityCount.HasValue)
        {
            return true;
        }
        if (queryDto.QuickToolingChange.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ToolingCode))
        {
            return true;
        }
        if (queryDto.RatedTonnage.HasValue)
        {
            return true;
        }
        if (queryDto.ClampingForceKn.HasValue)
        {
            return true;
        }
        if (queryDto.MaxStrokeMm.HasValue)
        {
            return true;
        }
        if (queryDto.OpenStrokeMm.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlatenSize))
        {
            return true;
        }
        if (queryDto.RatedVoltage.HasValue)
        {
            return true;
        }
        if (queryDto.RatedPowerKw.HasValue)
        {
            return true;
        }
        if (queryDto.AirConsumptionLpm.HasValue)
        {
            return true;
        }
        if (queryDto.CoolingWaterFlowLpm.HasValue)
        {
            return true;
        }
        if (queryDto.OperatorCount.HasValue)
        {
            return true;
        }
        if (queryDto.IsCriticalResource.HasValue)
        {
            return true;
        }
        if (queryDto.ParallelCapacity.HasValue)
        {
            return true;
        }
        if (queryDto.AllowRushOrder.HasValue)
        {
            return true;
        }
        if (queryDto.WarmupMinutes.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OperatingTempRange))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OperatingHumidityRange))
        {
            return true;
        }
        if (queryDto.NoiseLevelDb.HasValue)
        {
            return true;
        }
        if (queryDto.EquipmentRunStatus.HasValue)
        {
            return true;
        }
        if (queryDto.MaintenanceIntervalHours.HasValue)
        {
            return true;
        }
        if (queryDto.CumulativeRunHours.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InterfaceType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlacementLocation))
        {
            return true;
        }
        if (queryDto.EquipAdministratorId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EquipAdministratorName))
        {
            return true;
        }
        if (queryDto.SortOrder.HasValue)
        {
            return true;
        }
        if (queryDto.ProdEquipStatus.HasValue)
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
        if (queryDto.ManufacturingDateStart.HasValue || queryDto.ManufacturingDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CommissioningDateStart.HasValue || queryDto.CommissioningDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.DecommissioningDateStart.HasValue || queryDto.DecommissioningDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ScrapDateStart.HasValue || queryDto.ScrapDateEnd.HasValue)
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
