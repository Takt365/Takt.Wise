// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRoughCutCapacityService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS粗能力计划应用服务实现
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
/// MPS粗能力计划应用服务
/// </summary>
public class TaktMpsRoughCutCapacityService : TaktServiceBase, ITaktMpsRoughCutCapacityService
{
    private readonly ITaktCompanyRepository<TaktMpsRoughCutCapacity> _mpsRoughCutCapacityRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsRoughCutCapacityRepository">MPS粗能力计划仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMpsRoughCutCapacityService(
        ITaktCompanyRepository<TaktMpsRoughCutCapacity> mpsRoughCutCapacityRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mpsRoughCutCapacityRepository = mpsRoughCutCapacityRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取MPS粗能力计划列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMpsRoughCutCapacityDto>> GetMpsRoughCutCapacityListAsync(TaktMpsRoughCutCapacityQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMpsRoughCutCapacityDto>.Create(
                new List<TaktMpsRoughCutCapacityDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mpsRoughCutCapacityRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMpsRoughCutCapacityDto>.Create(
            data.Adapt<List<TaktMpsRoughCutCapacityDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取MPS粗能力计划
    /// </summary>
    /// <param name="id">MPS粗能力计划ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRoughCutCapacityDto?> GetMpsRoughCutCapacityByIdAsync(long id)
    {
        var entity = await _mpsRoughCutCapacityRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMpsRoughCutCapacityDto>();
    }

    /// <summary>
    /// 获取MPS粗能力计划选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMpsRoughCutCapacityOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMpsRoughCutCapacity>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.RoughCutCapacityStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.RoughCutCapacityCode != null && x.RoughCutCapacityCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mpsRoughCutCapacityRepository.GetListAsync(
            predicate,
            x => x.RoughCutCapacityCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.RoughCutCapacityCode,
            DictLabel = e.RoughCutCapacityCode,
        }).ToList();
    }

    /// <summary>
    /// 创建MPS粗能力计划
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRoughCutCapacityDto> CreateMpsRoughCutCapacityAsync(TaktMpsRoughCutCapacityCreateDto dto)
    {
        var entity = dto.Adapt<TaktMpsRoughCutCapacity>();
        var isUnique_ix_takt_logistics_manufacturing_mps_rough_cut_capacity_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsRoughCutCapacityRepository,
            x => x.PlantCode == entity.PlantCode
                && x.RoughCutCapacityCode == entity.RoughCutCapacityCode);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_rough_cut_capacity_unique)
        {
            throw new TaktBusinessException("MPS粗能力计划的PlantCode、RoughCutCapacityCode已存在");
        }
        entity = await _mpsRoughCutCapacityRepository.CreateAsync(entity);
        return await GetMpsRoughCutCapacityByIdAsync(entity.Id) ?? entity.Adapt<TaktMpsRoughCutCapacityDto>();
    }

    /// <summary>
    /// 更新MPS粗能力计划
    /// </summary>
    /// <param name="id">MPS粗能力计划ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRoughCutCapacityDto> UpdateMpsRoughCutCapacityAsync(long id, TaktMpsRoughCutCapacityUpdateDto dto)
    {
        var entity = await _mpsRoughCutCapacityRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS粗能力计划不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_mps_rough_cut_capacity_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsRoughCutCapacityRepository,
            x => x.PlantCode == entity.PlantCode
                && x.RoughCutCapacityCode == entity.RoughCutCapacityCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_rough_cut_capacity_unique)
        {
            throw new TaktBusinessException("MPS粗能力计划的PlantCode、RoughCutCapacityCode已存在");
        }
        await _mpsRoughCutCapacityRepository.UpdateAsync(entity);
        return await GetMpsRoughCutCapacityByIdAsync(id) ?? throw new TaktBusinessException("MPS粗能力计划不存在");
    }

    /// <summary>
    /// 删除MPS粗能力计划
    /// </summary>
    /// <param name="id">MPS粗能力计划ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsRoughCutCapacityByIdAsync(long id)
    {
        var deleted = await _mpsRoughCutCapacityRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("MPS粗能力计划不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除MPS粗能力计划
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsRoughCutCapacityBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMpsRoughCutCapacityByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新MPS粗能力计划状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRoughCutCapacityDto> UpdateMpsRoughCutCapacityStatusAsync(TaktMpsRoughCutCapacityStatusDto dto)
    {
        var entity = await _mpsRoughCutCapacityRepository.GetByIdAsync(dto.MpsRoughCutCapacityId);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS粗能力计划不存在");
        }
        entity.RoughCutCapacityStatus = dto.RoughCutCapacityStatus;
        await _mpsRoughCutCapacityRepository.UpdateAsync(entity);
        return await GetMpsRoughCutCapacityByIdAsync(dto.MpsRoughCutCapacityId) ?? throw new TaktBusinessException("MPS粗能力计划不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMpsRoughCutCapacityTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMpsRoughCutCapacityTemplateDto>(
            sheetName ?? "MpsRoughCutCapacityTpl",
            fileName ?? "MPS粗能力计划导入模板.xlsx");
    }

    /// <summary>
    /// 导入MPS粗能力计划
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMpsRoughCutCapacityAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMpsRoughCutCapacityImportDto>(fileStream, sheetName ?? "MpsRoughCutCapacityTpl");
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
                var entity = rows[i].Adapt<TaktMpsRoughCutCapacity>();
                var importKey = $"{entity.PlantCode}|{entity.RoughCutCapacityCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、RoughCutCapacityCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mps_rough_cut_capacity_unique = await _uniqueValidator.IsUniqueAsync(
                    _mpsRoughCutCapacityRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.RoughCutCapacityCode == entity.RoughCutCapacityCode);
                if (!isUnique_ix_takt_logistics_manufacturing_mps_rough_cut_capacity_unique)
                {
                    throw new TaktBusinessException("MPS粗能力计划的PlantCode、RoughCutCapacityCode已存在");
                }
                await _mpsRoughCutCapacityRepository.CreateAsync(entity);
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
    /// 导出MPS粗能力计划
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMpsRoughCutCapacityAsync(TaktMpsRoughCutCapacityQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMpsRoughCutCapacityQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsRoughCutCapacityExportDto>(),
                sheetName ?? "MpsRoughCutCapacity",
                fileName ?? "MPS粗能力计划导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mpsRoughCutCapacityRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsRoughCutCapacityExportDto>(),
                sheetName ?? "MpsRoughCutCapacity",
                fileName ?? "MPS粗能力计划导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMpsRoughCutCapacityExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MpsRoughCutCapacity",
            fileName ?? "MPS粗能力计划导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建MPS粗能力计划查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMpsRoughCutCapacity, bool>> QueryExpression(TaktMpsRoughCutCapacityQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMpsRoughCutCapacity>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.RoughCutCapacityCode != null && x.RoughCutCapacityCode.Contains(keywords))
                || (x.MpsCode != null && x.MpsCode.Contains(keywords))
                || (x.WorkCenterCode != null && x.WorkCenterCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.RoughCutCapacityCode))
        {
            var roughCutCapacityCode = queryDto.RoughCutCapacityCode;
            exp = exp.And(x => x.RoughCutCapacityCode != null && x.RoughCutCapacityCode.Contains(roughCutCapacityCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MpsCode))
        {
            var mpsCode = queryDto.MpsCode;
            exp = exp.And(x => x.MpsCode != null && x.MpsCode.Contains(mpsCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WorkCenterCode))
        {
            var workCenterCode = queryDto.WorkCenterCode;
            exp = exp.And(x => x.WorkCenterCode != null && x.WorkCenterCode.Contains(workCenterCode));
        }

        if (queryDto?.RequiredMinutes.HasValue == true)
        {
            var requiredMinutes = queryDto.RequiredMinutes.Value;
            exp = exp.And(x => x.RequiredMinutes == requiredMinutes);
        }

        if (queryDto?.AvailableMinutes.HasValue == true)
        {
            var availableMinutes = queryDto.AvailableMinutes.Value;
            exp = exp.And(x => x.AvailableMinutes == availableMinutes);
        }

        if (queryDto?.LoadPercent.HasValue == true)
        {
            var loadPercent = queryDto.LoadPercent.Value;
            exp = exp.And(x => x.LoadPercent == loadPercent);
        }

        if (queryDto?.IsOverload.HasValue == true)
        {
            var isOverload = queryDto.IsOverload.Value;
            exp = exp.And(x => x.IsOverload == isOverload);
        }

        if (queryDto?.RoughCutCapacityStatus.HasValue == true)
        {
            var roughCutCapacityStatus = queryDto.RoughCutCapacityStatus.Value;
            exp = exp.And(x => x.RoughCutCapacityStatus == roughCutCapacityStatus);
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

        if (queryDto?.BucketStartStart.HasValue == true)
        {
            var bucketStartStart = queryDto.BucketStartStart.Value;
            exp = exp.And(x => x.BucketStart >= bucketStartStart);
        }

        if (queryDto?.BucketStartEnd.HasValue == true)
        {
            var bucketStartEnd = queryDto.BucketStartEnd.Value;
            exp = exp.And(x => x.BucketStart <= bucketStartEnd);
        }

        if (queryDto?.BucketEndStart.HasValue == true)
        {
            var bucketEndStart = queryDto.BucketEndStart.Value;
            exp = exp.And(x => x.BucketEnd >= bucketEndStart);
        }

        if (queryDto?.BucketEndEnd.HasValue == true)
        {
            var bucketEndEnd = queryDto.BucketEndEnd.Value;
            exp = exp.And(x => x.BucketEnd <= bucketEndEnd);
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
    private static bool HasAnyListQueryFilter(TaktMpsRoughCutCapacityQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.RoughCutCapacityCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MpsCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WorkCenterCode))
        {
            return true;
        }
        if (queryDto.RequiredMinutes.HasValue)
        {
            return true;
        }
        if (queryDto.AvailableMinutes.HasValue)
        {
            return true;
        }
        if (queryDto.LoadPercent.HasValue)
        {
            return true;
        }
        if (queryDto.IsOverload.HasValue)
        {
            return true;
        }
        if (queryDto.RoughCutCapacityStatus.HasValue)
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
        if (queryDto.BucketStartStart.HasValue || queryDto.BucketStartEnd.HasValue)
        {
            return true;
        }
        if (queryDto.BucketEndStart.HasValue || queryDto.BucketEndEnd.HasValue)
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
