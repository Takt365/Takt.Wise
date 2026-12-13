// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Materials
// 文件名称：TaktWarehouseBinLocationService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：仓库库位应用服务实现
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
/// 仓库库位应用服务
/// </summary>
public class TaktWarehouseBinLocationService : TaktServiceBase, ITaktWarehouseBinLocationService
{
    private readonly ITaktCompanyRepository<TaktWarehouseBinLocation> _warehouseBinLocationRepository;
    private readonly ITaktCompanyRepository<TaktWarehouseHeader> _warehouseHeaderRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="warehouseBinLocationRepository">仓库库位仓储</param>
    /// <param name="warehouseHeaderRepository">仓库主数据仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="numberingGenerator">编码生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktWarehouseBinLocationService(
        ITaktCompanyRepository<TaktWarehouseBinLocation> warehouseBinLocationRepository,
        ITaktCompanyRepository<TaktWarehouseHeader> warehouseHeaderRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _warehouseBinLocationRepository = warehouseBinLocationRepository;
        _warehouseHeaderRepository = warehouseHeaderRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _numberingGenerator = numberingGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取仓库库位列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktWarehouseBinLocationDto>> GetWarehouseBinLocationListAsync(TaktWarehouseBinLocationQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktWarehouseBinLocationDto>.Create(
                new List<TaktWarehouseBinLocationDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _warehouseBinLocationRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktWarehouseBinLocationDto>.Create(
            data.Adapt<List<TaktWarehouseBinLocationDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktWarehouseBinLocationDto?> GetWarehouseBinLocationByIdAsync(long id)
    {
        var entity = await _warehouseBinLocationRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktWarehouseBinLocationDto>();
    }

    /// <summary>
    /// 获取仓库库位选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetWarehouseBinLocationOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktWarehouseBinLocation>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.IsObsolete == 0)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.LocationName != null && x.LocationName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _warehouseBinLocationRepository.GetListAsync(
            predicate,
            x => x.LocationName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.LocationName,
            DictLabel = e.LocationName,
        }).ToList();
    }

    /// <summary>
    /// 创建仓库库位
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktWarehouseBinLocationDto> CreateWarehouseBinLocationAsync(TaktWarehouseBinLocationCreateDto dto)
    {
        var entity = dto.Adapt<TaktWarehouseBinLocation>();
        if (!string.IsNullOrWhiteSpace(dto.NumberingRuleCode))
        {
            var generated = await _numberingGenerator.GenerateNextAsync(dto.NumberingRuleCode.Trim());
            if (string.IsNullOrWhiteSpace(generated.BusinessCode))
            {
                throw new TaktBusinessException("业务编码生成失败");
            }
            entity.LocationCode = generated.BusinessCode;
        }
        else if (string.IsNullOrWhiteSpace(entity.LocationCode))
        {
            throw new TaktBusinessException("仓库库位编码不能为空");
        }
        entity.IsObsolete = 0;
        entity.IsBuiltIn = 0;
        await StampWarehouseBinLocationWarehouseHeaderAsync(entity, dto);
        var isUnique_ix_takt_logistics_materials_warehouse_bin_location_unique = await _uniqueValidator.IsUniqueAsync(
            _warehouseBinLocationRepository,
            x => x.PlantCode == entity.PlantCode
                && x.WarehouseCode == entity.WarehouseCode
                && x.LocationCode == entity.LocationCode);
        if (!isUnique_ix_takt_logistics_materials_warehouse_bin_location_unique)
        {
            throw new TaktBusinessException("仓库库位的PlantCode、WarehouseCode、LocationCode已存在");
        }
        var isUnique_ix_takt_logistics_materials_warehouse_bin_location_line_unique = await _uniqueValidator.IsUniqueAsync(
            _warehouseBinLocationRepository,
            x => x.WarehouseHeaderId == entity.WarehouseHeaderId
                && x.LineNumber == entity.LineNumber);
        if (!isUnique_ix_takt_logistics_materials_warehouse_bin_location_line_unique)
        {
            throw new TaktBusinessException("仓库库位的WarehouseHeaderId、LineNumber已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _warehouseBinLocationRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.WarehouseHeaderId == entity.WarehouseHeaderId,
                x => x.LineNumber);
            var businessCode = entity.WarehouseHeaderId.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _warehouseBinLocationRepository.CreateAsync(entity);
        return await GetWarehouseBinLocationByIdAsync(entity.Id) ?? entity.Adapt<TaktWarehouseBinLocationDto>();
    }

    /// <summary>
    /// 更新仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktWarehouseBinLocationDto> UpdateWarehouseBinLocationAsync(long id, TaktWarehouseBinLocationUpdateDto dto)
    {
        var entity = await _warehouseBinLocationRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("仓库库位不存在");
        }
        var originalIsBuiltIn = entity.IsBuiltIn;
        dto.Adapt(entity);
        entity.IsBuiltIn = originalIsBuiltIn;
        await StampWarehouseBinLocationWarehouseHeaderAsync(entity, dto);
        var isUnique_ix_takt_logistics_materials_warehouse_bin_location_unique = await _uniqueValidator.IsUniqueAsync(
            _warehouseBinLocationRepository,
            x => x.PlantCode == entity.PlantCode
                && x.WarehouseCode == entity.WarehouseCode
                && x.LocationCode == entity.LocationCode,
            id);
        if (!isUnique_ix_takt_logistics_materials_warehouse_bin_location_unique)
        {
            throw new TaktBusinessException("仓库库位的PlantCode、WarehouseCode、LocationCode已存在");
        }
        var isUnique_ix_takt_logistics_materials_warehouse_bin_location_line_unique = await _uniqueValidator.IsUniqueAsync(
            _warehouseBinLocationRepository,
            x => x.WarehouseHeaderId == entity.WarehouseHeaderId
                && x.LineNumber == entity.LineNumber,
            id);
        if (!isUnique_ix_takt_logistics_materials_warehouse_bin_location_line_unique)
        {
            throw new TaktBusinessException("仓库库位的WarehouseHeaderId、LineNumber已存在");
        }
        await _warehouseBinLocationRepository.UpdateAsync(entity);
        return await GetWarehouseBinLocationByIdAsync(id) ?? throw new TaktBusinessException("仓库库位不存在");
    }

    /// <summary>
    /// 删除仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <returns>任务</returns>
    public async Task DeleteWarehouseBinLocationByIdAsync(long id)
    {
        var entity = await _warehouseBinLocationRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("仓库库位不存在或已删除");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("仓库库位不存在或已删除");
        }
        if (entity.IsBuiltIn == 1)
        {
            throw new TaktBusinessException("内置仓库库位不允许删除");
        }
        if (entity.IsObsolete == 1)
        {
            throw new TaktBusinessException("仓库库位已作废");
        }
        entity.IsObsolete = 1;
        await _warehouseBinLocationRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 批量删除仓库库位
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteWarehouseBinLocationBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        if (await _warehouseBinLocationRepository.ExistsAsync(x => idList.Contains(x.Id) && x.IsBuiltIn == 1))
        {
            throw new TaktBusinessException("内置仓库库位不允许删除");
        }
        foreach (var id in idList)
        {
            await DeleteWarehouseBinLocationByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新仓库库位内置
    /// </summary>
    /// <param name="dto">内置 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktWarehouseBinLocationDto> UpdateWarehouseBinLocationBuiltInAsync(TaktWarehouseBinLocationBuiltInDto dto)
    {
        var entity = await _warehouseBinLocationRepository.GetByIdAsync(dto.WarehouseBinLocationId);
        if (entity == null)
        {
            throw new TaktBusinessException("仓库库位不存在");
        }
        if (dto.IsBuiltIn is not 0 and not 1)
        {
            throw new TaktBusinessException("内置必须为字典 sys_yes_no 合法值（0=否，1=是）");
        }
        if (entity.IsBuiltIn == 1 && dto.IsBuiltIn != 1)
        {
            throw new TaktBusinessException("不允许取消内置仓库库位标识");
        }
        entity.IsBuiltIn = dto.IsBuiltIn;
        await _warehouseBinLocationRepository.UpdateAsync(entity);
        return await GetWarehouseBinLocationByIdAsync(dto.WarehouseBinLocationId) ?? throw new TaktBusinessException("仓库库位不存在");
    }

    /// <summary>
    /// 更新仓库库位作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktWarehouseBinLocationDto> UpdateWarehouseBinLocationObsoleteAsync(TaktWarehouseBinLocationObsoleteDto dto)
    {
        var entity = await _warehouseBinLocationRepository.GetByIdAsync(dto.WarehouseBinLocationId);
        if (entity == null)
        {
            throw new TaktBusinessException("仓库库位不存在");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("仓库库位不存在");
        }
        entity.IsObsolete = dto.IsObsolete;
        await _warehouseBinLocationRepository.UpdateAsync(entity);
        return await GetWarehouseBinLocationByIdAsync(dto.WarehouseBinLocationId) ?? throw new TaktBusinessException("仓库库位不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetWarehouseBinLocationTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktWarehouseBinLocationTemplateDto>(
            sheetName ?? "WarehouseBinLocationTpl",
            fileName ?? "仓库库位导入模板.xlsx");
    }

    /// <summary>
    /// 导入仓库库位
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportWarehouseBinLocationAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktWarehouseBinLocationImportDto>(fileStream, sheetName ?? "WarehouseBinLocationTpl");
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
                var entity = rows[i].Adapt<TaktWarehouseBinLocation>();
                entity.IsBuiltIn = 0;
                var importDto = rows[i].Adapt<TaktWarehouseBinLocationCreateDto>();
                await StampWarehouseBinLocationWarehouseHeaderAsync(entity, importDto);
                var importKey = $"{entity.PlantCode}|{entity.WarehouseCode}|{entity.LocationCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、WarehouseCode、LocationCode）");
                }
                var isUnique_ix_takt_logistics_materials_warehouse_bin_location_unique = await _uniqueValidator.IsUniqueAsync(
                    _warehouseBinLocationRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.WarehouseCode == entity.WarehouseCode
                        && x.LocationCode == entity.LocationCode);
                if (!isUnique_ix_takt_logistics_materials_warehouse_bin_location_unique)
                {
                    throw new TaktBusinessException("仓库库位的PlantCode、WarehouseCode、LocationCode已存在");
                }
                var isUnique_ix_takt_logistics_materials_warehouse_bin_location_line_unique = await _uniqueValidator.IsUniqueAsync(
                    _warehouseBinLocationRepository,
                    x => x.WarehouseHeaderId == entity.WarehouseHeaderId
                        && x.LineNumber == entity.LineNumber);
                if (!isUnique_ix_takt_logistics_materials_warehouse_bin_location_line_unique)
                {
                    throw new TaktBusinessException("仓库库位的WarehouseHeaderId、LineNumber已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _warehouseBinLocationRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.WarehouseHeaderId == entity.WarehouseHeaderId,
                        x => x.LineNumber);
                    var businessCode = entity.WarehouseHeaderId.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _warehouseBinLocationRepository.CreateAsync(entity);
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
    /// 导出仓库库位
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportWarehouseBinLocationAsync(TaktWarehouseBinLocationQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktWarehouseBinLocationQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktWarehouseBinLocationExportDto>(),
                sheetName ?? "WarehouseBinLocation",
                fileName ?? "仓库库位导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _warehouseBinLocationRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktWarehouseBinLocationExportDto>(),
                sheetName ?? "WarehouseBinLocation",
                fileName ?? "仓库库位导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktWarehouseBinLocationExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "WarehouseBinLocation",
            fileName ?? "仓库库位导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步仓库库位主表外键（ManyToOne → 仓库主数据）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampWarehouseBinLocationWarehouseHeaderAsync(TaktWarehouseBinLocation entity, TaktWarehouseBinLocationCreateDto dto)
    {
        if (dto.WarehouseHeaderId <= 0)
        {
            return;
        }
        var master = await _warehouseHeaderRepository.GetByIdAsync(dto.WarehouseHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("仓库主数据不存在");
        }
        entity.WarehouseHeaderId = master.Id;
        if (string.IsNullOrEmpty(entity.TenantCode))
        {
            entity.TenantCode = master.TenantCode;
        }
        if (string.IsNullOrEmpty(entity.CompanyCode))
        {
            entity.CompanyCode = master.CompanyCode;
        }
        if (string.IsNullOrEmpty(entity.CultureCode))
        {
            entity.CultureCode = master.CultureCode;
        }
        if (string.IsNullOrEmpty(entity.PlantCode))
        {
            entity.PlantCode = master.PlantCode;
        }
        if (string.IsNullOrEmpty(entity.WarehouseCode))
        {
            entity.WarehouseCode = master.WarehouseCode;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建仓库库位查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktWarehouseBinLocation, bool>> QueryExpression(TaktWarehouseBinLocationQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktWarehouseBinLocation>();

        if (queryDto?.IsObsolete.HasValue == true)
        {
            exp = exp.And(x => x.IsObsolete == queryDto.IsObsolete);
        }
        else
        {
            exp = exp.And(x => x.IsObsolete == 0);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.WarehouseCode != null && x.WarehouseCode.Contains(keywords))
                || (x.LocationCode != null && x.LocationCode.Contains(keywords))
                || (x.LocationName != null && x.LocationName.Contains(keywords))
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

        if (queryDto?.WarehouseHeaderId.HasValue == true)
        {
            var warehouseHeaderId = queryDto.WarehouseHeaderId.Value;
            exp = exp.And(x => x.WarehouseHeaderId == warehouseHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WarehouseCode))
        {
            var warehouseCode = queryDto.WarehouseCode;
            exp = exp.And(x => x.WarehouseCode != null && x.WarehouseCode.Contains(warehouseCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.LocationCode))
        {
            var locationCode = queryDto.LocationCode;
            exp = exp.And(x => x.LocationCode != null && x.LocationCode.Contains(locationCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.LocationName))
        {
            var locationName = queryDto.LocationName;
            exp = exp.And(x => x.LocationName != null && x.LocationName.Contains(locationName));
        }

        if (queryDto?.LocationType.HasValue == true)
        {
            var locationType = queryDto.LocationType.Value;
            exp = exp.And(x => x.LocationType == locationType);
        }

        if (queryDto?.IsBuiltIn.HasValue == true)
        {
            var isBuiltIn = queryDto.IsBuiltIn.Value;
            exp = exp.And(x => x.IsBuiltIn == isBuiltIn);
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
    private static bool HasAnyListQueryFilter(TaktWarehouseBinLocationQueryDto? queryDto)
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
        if (queryDto.WarehouseHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WarehouseCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.LocationCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.LocationName))
        {
            return true;
        }
        if (queryDto.LocationType.HasValue)
        {
            return true;
        }
        if (queryDto.IsBuiltIn.HasValue)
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
        if (queryDto.IsObsolete.HasValue)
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
