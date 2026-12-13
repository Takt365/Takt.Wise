// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Materials
// 文件名称：TaktMaterialPlantService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：工厂物料应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Materials;

/// <summary>
/// 工厂物料应用服务
/// </summary>
public class TaktMaterialPlantService : TaktServiceBase, ITaktMaterialPlantService
{
    private readonly ITaktCompanyRepository<TaktMaterialPlant> _materialPlantRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialPlantRepository">工厂物料仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMaterialPlantService(
        ITaktCompanyRepository<TaktMaterialPlant> materialPlantRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _materialPlantRepository = materialPlantRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取工厂物料列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMaterialPlantDto>> GetMaterialPlantListAsync(TaktMaterialPlantQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMaterialPlantDto>.Create(
                new List<TaktMaterialPlantDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _materialPlantRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMaterialPlantDto>.Create(
            data.Adapt<List<TaktMaterialPlantDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取工厂物料
    /// </summary>
    /// <param name="id">工厂物料ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialPlantDto?> GetMaterialPlantByIdAsync(long id)
    {
        var entity = await _materialPlantRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMaterialPlantDto>();
    }

    /// <summary>
    /// 获取工厂物料选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMaterialPlantOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var plant = plantCode?.Trim() ?? string.Empty;
        var key = keyword?.Trim() ?? string.Empty;
        var list = await QueryMaterialPlantOptionsAsync(plant, key);
        return list.Select(e =>
        {
            var code = e.MaterialCode ?? string.Empty;
            var description = e.MaterialDescription?.Trim() ?? string.Empty;
            return new TaktSelectOption
            {
                DictValue = code,
                DictLabel = string.IsNullOrEmpty(description) ? code : $"{code} {description}",
                ExtValue = e.PlantCode,
                ExtLabel = description,
            };
        }).ToList();
    }

    /// <summary>
    /// 按工厂与关键字查询启用中的工厂物料（DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    /// <param name="plantCode">工厂代码；空则不按工厂过滤</param>
    /// <param name="keyword">物料编码或描述关键字；空则不过滤</param>
    /// <returns>工厂物料行</returns>
    private async Task<List<TaktMaterialPlant>> QueryMaterialPlantOptionsAsync(string plantCode, string keyword)
    {
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        if (plantCode.Length > 0 && keyword.Length > 0)
        {
            return await _materialPlantRepository.GetListAsync(
                x => x.TenantCode == tenantCode
                    && x.CompanyCode == companyCode
                    && x.MaterialStatus == 1
                    && x.PlantCode == plantCode
                    && ((x.MaterialCode != null && x.MaterialCode.Contains(keyword))
                        || (x.MaterialDescription != null && x.MaterialDescription.Contains(keyword))),
                x => x.MaterialCode ?? string.Empty,
                false);
        }
        if (plantCode.Length > 0)
        {
            return await _materialPlantRepository.GetListAsync(
                x => x.TenantCode == tenantCode
                    && x.CompanyCode == companyCode
                    && x.MaterialStatus == 1
                    && x.PlantCode == plantCode,
                x => x.MaterialCode ?? string.Empty,
                false);
        }
        if (keyword.Length > 0)
        {
            return await _materialPlantRepository.GetListAsync(
                x => x.TenantCode == tenantCode
                    && x.CompanyCode == companyCode
                    && x.MaterialStatus == 1
                    && ((x.MaterialCode != null && x.MaterialCode.Contains(keyword))
                        || (x.MaterialDescription != null && x.MaterialDescription.Contains(keyword))),
                x => x.MaterialCode ?? string.Empty,
                false);
        }
        return await _materialPlantRepository.GetListAsync(
            x => x.TenantCode == tenantCode && x.CompanyCode == companyCode && x.MaterialStatus == 1,
            x => x.MaterialCode ?? string.Empty,
            false);
    }

    /// <summary>
    /// 创建工厂物料
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialPlantDto> CreateMaterialPlantAsync(TaktMaterialPlantCreateDto dto)
    {
        var entity = dto.Adapt<TaktMaterialPlant>();
        var isUnique_ix_takt_logistics_materials_material_unique = await _uniqueValidator.IsUniqueAsync(
            _materialPlantRepository,
            x => x.PlantCode == entity.PlantCode
                && x.MaterialCode == entity.MaterialCode);
        if (!isUnique_ix_takt_logistics_materials_material_unique)
        {
            throw new TaktBusinessException("工厂物料的PlantCode、MaterialCode已存在");
        }
        entity = await _materialPlantRepository.CreateAsync(entity);
        return await GetMaterialPlantByIdAsync(entity.Id) ?? entity.Adapt<TaktMaterialPlantDto>();
    }

    /// <summary>
    /// 更新工厂物料
    /// </summary>
    /// <param name="id">工厂物料ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialPlantDto> UpdateMaterialPlantAsync(long id, TaktMaterialPlantUpdateDto dto)
    {
        var entity = await _materialPlantRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("工厂物料不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_materials_material_unique = await _uniqueValidator.IsUniqueAsync(
            _materialPlantRepository,
            x => x.PlantCode == entity.PlantCode
                && x.MaterialCode == entity.MaterialCode,
            id);
        if (!isUnique_ix_takt_logistics_materials_material_unique)
        {
            throw new TaktBusinessException("工厂物料的PlantCode、MaterialCode已存在");
        }
        await _materialPlantRepository.UpdateAsync(entity);
        return await GetMaterialPlantByIdAsync(id) ?? throw new TaktBusinessException("工厂物料不存在");
    }

    /// <summary>
    /// 删除工厂物料
    /// </summary>
    /// <param name="id">工厂物料ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialPlantByIdAsync(long id)
    {
        var deleted = await _materialPlantRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("工厂物料不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除工厂物料
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialPlantBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMaterialPlantByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新工厂物料状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialPlantDto> UpdateMaterialPlantStatusAsync(TaktMaterialPlantStatusDto dto)
    {
        var entity = await _materialPlantRepository.GetByIdAsync(dto.MaterialPlantId);
        if (entity == null)
        {
            throw new TaktBusinessException("工厂物料不存在");
        }
        entity.MaterialStatus = dto.MaterialStatus;
        await _materialPlantRepository.UpdateAsync(entity);
        return await GetMaterialPlantByIdAsync(dto.MaterialPlantId) ?? throw new TaktBusinessException("工厂物料不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMaterialPlantTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMaterialPlantTemplateDto>(
            sheetName ?? "MaterialPlantTpl",
            fileName ?? "工厂物料导入模板.xlsx");
    }

    /// <summary>
    /// 导入工厂物料
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMaterialPlantAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMaterialPlantImportDto>(fileStream, sheetName ?? "MaterialPlantTpl");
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
                var entity = rows[i].Adapt<TaktMaterialPlant>();
                var importKey = $"{entity.PlantCode}|{entity.MaterialCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、MaterialCode）");
                }
                var isUnique_ix_takt_logistics_materials_material_unique = await _uniqueValidator.IsUniqueAsync(
                    _materialPlantRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.MaterialCode == entity.MaterialCode);
                if (!isUnique_ix_takt_logistics_materials_material_unique)
                {
                    throw new TaktBusinessException("工厂物料的PlantCode、MaterialCode已存在");
                }
                await _materialPlantRepository.CreateAsync(entity);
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
    /// 导出工厂物料
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMaterialPlantAsync(TaktMaterialPlantQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMaterialPlantQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaterialPlantExportDto>(),
                sheetName ?? "MaterialPlant",
                fileName ?? "工厂物料导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _materialPlantRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaterialPlantExportDto>(),
                sheetName ?? "MaterialPlant",
                fileName ?? "工厂物料导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMaterialPlantExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MaterialPlant",
            fileName ?? "工厂物料导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建工厂物料查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMaterialPlant, bool>> QueryExpression(TaktMaterialPlantQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMaterialPlant>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.MaterialSpecification != null && x.MaterialSpecification.Contains(keywords))
                || (x.IndustrySector != null && x.IndustrySector.Contains(keywords))
                || (x.MaterialHierarchy != null && x.MaterialHierarchy.Contains(keywords))
                || (x.MaterialGroup != null && x.MaterialGroup.Contains(keywords))
                || (x.MaterialType != null && x.MaterialType.Contains(keywords))
                || (x.BaseUnit != null && x.BaseUnit.Contains(keywords))
                || (x.PurchaseGroup != null && x.PurchaseGroup.Contains(keywords))
                || (x.PurchaseType != null && x.PurchaseType.Contains(keywords))
                || (x.Manufacturer != null && x.Manufacturer.Contains(keywords))
                || (x.ManufacturerMaterialCode != null && x.ManufacturerMaterialCode.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.PriceControl != null && x.PriceControl.Contains(keywords))
                || (x.Valuation != null && x.Valuation.Contains(keywords))
                || (x.DifferenceCode != null && x.DifferenceCode.Contains(keywords))
                || (x.ProfitCenter != null && x.ProfitCenter.Contains(keywords))
                || (x.ProductionWarehouseCode != null && x.ProductionWarehouseCode.Contains(keywords))
                || (x.PurchasingWarehouseCode != null && x.PurchasingWarehouseCode.Contains(keywords))
                || (x.BinLocation != null && x.BinLocation.Contains(keywords))
                || (x.DiscontinuedStatus != null && x.DiscontinuedStatus.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialSpecification))
        {
            var materialSpecification = queryDto.MaterialSpecification;
            exp = exp.And(x => x.MaterialSpecification != null && x.MaterialSpecification.Contains(materialSpecification));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.IndustrySector))
        {
            var industrySector = queryDto.IndustrySector;
            exp = exp.And(x => x.IndustrySector != null && x.IndustrySector.Contains(industrySector));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialHierarchy))
        {
            var materialHierarchy = queryDto.MaterialHierarchy;
            exp = exp.And(x => x.MaterialHierarchy != null && x.MaterialHierarchy.Contains(materialHierarchy));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialGroup))
        {
            var materialGroup = queryDto.MaterialGroup;
            exp = exp.And(x => x.MaterialGroup != null && x.MaterialGroup.Contains(materialGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialType))
        {
            var materialType = queryDto.MaterialType;
            exp = exp.And(x => x.MaterialType != null && x.MaterialType.Contains(materialType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BaseUnit))
        {
            var baseUnit = queryDto.BaseUnit;
            exp = exp.And(x => x.BaseUnit != null && x.BaseUnit.Contains(baseUnit));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseGroup))
        {
            var purchaseGroup = queryDto.PurchaseGroup;
            exp = exp.And(x => x.PurchaseGroup != null && x.PurchaseGroup.Contains(purchaseGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseType))
        {
            var purchaseType = queryDto.PurchaseType;
            exp = exp.And(x => x.PurchaseType != null && x.PurchaseType.Contains(purchaseType));
        }

        if (queryDto?.SpecialProcurement.HasValue == true)
        {
            var specialProcurement = queryDto.SpecialProcurement.Value;
            exp = exp.And(x => x.SpecialProcurement == specialProcurement);
        }

        if (queryDto?.IsBulk.HasValue == true)
        {
            var isBulk = queryDto.IsBulk.Value;
            exp = exp.And(x => x.IsBulk == isBulk);
        }

        if (queryDto?.MinOrderQuantity.HasValue == true)
        {
            var minOrderQuantity = queryDto.MinOrderQuantity.Value;
            exp = exp.And(x => x.MinOrderQuantity == minOrderQuantity);
        }

        if (queryDto?.RoundingValue.HasValue == true)
        {
            var roundingValue = queryDto.RoundingValue.Value;
            exp = exp.And(x => x.RoundingValue == roundingValue);
        }

        if (queryDto?.PlannedDeliveryTimeDays.HasValue == true)
        {
            var plannedDeliveryTimeDays = queryDto.PlannedDeliveryTimeDays.Value;
            exp = exp.And(x => x.PlannedDeliveryTimeDays == plannedDeliveryTimeDays);
        }

        if (queryDto?.InHouseProductionDays.HasValue == true)
        {
            var inHouseProductionDays = queryDto.InHouseProductionDays.Value;
            exp = exp.And(x => x.InHouseProductionDays == inHouseProductionDays);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Manufacturer))
        {
            var manufacturer = queryDto.Manufacturer;
            exp = exp.And(x => x.Manufacturer != null && x.Manufacturer.Contains(manufacturer));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ManufacturerMaterialCode))
        {
            var manufacturerMaterialCode = queryDto.ManufacturerMaterialCode;
            exp = exp.And(x => x.ManufacturerMaterialCode != null && x.ManufacturerMaterialCode.Contains(manufacturerMaterialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriceControl))
        {
            var priceControl = queryDto.PriceControl;
            exp = exp.And(x => x.PriceControl != null && x.PriceControl.Contains(priceControl));
        }

        if (queryDto?.PriceUnit.HasValue == true)
        {
            var priceUnit = queryDto.PriceUnit.Value;
            exp = exp.And(x => x.PriceUnit == priceUnit);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Valuation))
        {
            var valuation = queryDto.Valuation;
            exp = exp.And(x => x.Valuation != null && x.Valuation.Contains(valuation));
        }

        if (queryDto?.MovingPrice.HasValue == true)
        {
            var movingPrice = queryDto.MovingPrice.Value;
            exp = exp.And(x => x.MovingPrice == movingPrice);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DifferenceCode))
        {
            var differenceCode = queryDto.DifferenceCode;
            exp = exp.And(x => x.DifferenceCode != null && x.DifferenceCode.Contains(differenceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenter))
        {
            var profitCenter = queryDto.ProfitCenter;
            exp = exp.And(x => x.ProfitCenter != null && x.ProfitCenter.Contains(profitCenter));
        }

        if (queryDto?.CurrentStock.HasValue == true)
        {
            var currentStock = queryDto.CurrentStock.Value;
            exp = exp.And(x => x.CurrentStock == currentStock);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProductionWarehouseCode))
        {
            var productionWarehouseCode = queryDto.ProductionWarehouseCode;
            exp = exp.And(x => x.ProductionWarehouseCode != null && x.ProductionWarehouseCode.Contains(productionWarehouseCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchasingWarehouseCode))
        {
            var purchasingWarehouseCode = queryDto.PurchasingWarehouseCode;
            exp = exp.And(x => x.PurchasingWarehouseCode != null && x.PurchasingWarehouseCode.Contains(purchasingWarehouseCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BinLocation))
        {
            var binLocation = queryDto.BinLocation;
            exp = exp.And(x => x.BinLocation != null && x.BinLocation.Contains(binLocation));
        }

        if (queryDto?.RequiresInspection.HasValue == true)
        {
            var requiresInspection = queryDto.RequiresInspection.Value;
            exp = exp.And(x => x.RequiresInspection == requiresInspection);
        }

        if (queryDto?.IsBatch.HasValue == true)
        {
            var isBatch = queryDto.IsBatch.Value;
            exp = exp.And(x => x.IsBatch == isBatch);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DiscontinuedStatus))
        {
            var discontinuedStatus = queryDto.DiscontinuedStatus;
            exp = exp.And(x => x.DiscontinuedStatus != null && x.DiscontinuedStatus.Contains(discontinuedStatus));
        }

        if (queryDto?.MaterialStatus.HasValue == true)
        {
            var materialStatus = queryDto.MaterialStatus.Value;
            exp = exp.And(x => x.MaterialStatus == materialStatus);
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
    private static bool HasAnyListQueryFilter(TaktMaterialPlantQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialDescription))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialSpecification))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.IndustrySector))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialHierarchy))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BaseUnit))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseType))
        {
            return true;
        }
        if (queryDto.SpecialProcurement.HasValue)
        {
            return true;
        }
        if (queryDto.IsBulk.HasValue)
        {
            return true;
        }
        if (queryDto.MinOrderQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.RoundingValue.HasValue)
        {
            return true;
        }
        if (queryDto.PlannedDeliveryTimeDays.HasValue)
        {
            return true;
        }
        if (queryDto.InHouseProductionDays.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Manufacturer))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ManufacturerMaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriceControl))
        {
            return true;
        }
        if (queryDto.PriceUnit.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Valuation))
        {
            return true;
        }
        if (queryDto.MovingPrice.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DifferenceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenter))
        {
            return true;
        }
        if (queryDto.CurrentStock.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProductionWarehouseCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchasingWarehouseCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BinLocation))
        {
            return true;
        }
        if (queryDto.RequiresInspection.HasValue)
        {
            return true;
        }
        if (queryDto.IsBatch.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DiscontinuedStatus))
        {
            return true;
        }
        if (queryDto.MaterialStatus.HasValue)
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
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
        {
            return true;
        }
        return false;
    }
}
