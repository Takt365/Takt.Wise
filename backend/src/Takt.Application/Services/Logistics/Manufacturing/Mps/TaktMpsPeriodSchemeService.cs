// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsPeriodSchemeService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS周期方案应用服务实现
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
/// MPS周期方案应用服务
/// </summary>
public class TaktMpsPeriodSchemeService : TaktServiceBase, ITaktMpsPeriodSchemeService
{
    private readonly ITaktCompanyRepository<TaktMpsPeriodScheme> _mpsPeriodSchemeRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsPeriodSchemeRepository">MPS周期方案仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMpsPeriodSchemeService(
        ITaktCompanyRepository<TaktMpsPeriodScheme> mpsPeriodSchemeRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mpsPeriodSchemeRepository = mpsPeriodSchemeRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取MPS周期方案列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMpsPeriodSchemeDto>> GetMpsPeriodSchemeListAsync(TaktMpsPeriodSchemeQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMpsPeriodSchemeDto>.Create(
                new List<TaktMpsPeriodSchemeDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mpsPeriodSchemeRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMpsPeriodSchemeDto>.Create(
            data.Adapt<List<TaktMpsPeriodSchemeDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取MPS周期方案
    /// </summary>
    /// <param name="id">MPS周期方案ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsPeriodSchemeDto?> GetMpsPeriodSchemeByIdAsync(long id)
    {
        var entity = await _mpsPeriodSchemeRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMpsPeriodSchemeDto>();
    }

    /// <summary>
    /// 获取MPS周期方案选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMpsPeriodSchemeOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMpsPeriodScheme>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.PeriodSchemeStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.PeriodSchemeCode != null && x.PeriodSchemeCode.Contains(normalizedKeyword!))
                || (x.PeriodSchemeName != null && x.PeriodSchemeName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mpsPeriodSchemeRepository.GetListAsync(
            predicate,
            x => x.PeriodSchemeName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.PeriodSchemeCode,
            DictLabel = e.PeriodSchemeName ?? e.PeriodSchemeCode,
        }).ToList();
    }

    /// <summary>
    /// 创建MPS周期方案
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsPeriodSchemeDto> CreateMpsPeriodSchemeAsync(TaktMpsPeriodSchemeCreateDto dto)
    {
        var entity = dto.Adapt<TaktMpsPeriodScheme>();
        var isUnique_ix_takt_logistics_manufacturing_mps_period_scheme_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsPeriodSchemeRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodSchemeCode == entity.PeriodSchemeCode);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_period_scheme_unique)
        {
            throw new TaktBusinessException("MPS周期方案的PlantCode、PeriodSchemeCode已存在");
        }
        entity = await _mpsPeriodSchemeRepository.CreateAsync(entity);
        return await GetMpsPeriodSchemeByIdAsync(entity.Id) ?? entity.Adapt<TaktMpsPeriodSchemeDto>();
    }

    /// <summary>
    /// 更新MPS周期方案
    /// </summary>
    /// <param name="id">MPS周期方案ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsPeriodSchemeDto> UpdateMpsPeriodSchemeAsync(long id, TaktMpsPeriodSchemeUpdateDto dto)
    {
        var entity = await _mpsPeriodSchemeRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS周期方案不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_mps_period_scheme_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsPeriodSchemeRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodSchemeCode == entity.PeriodSchemeCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_period_scheme_unique)
        {
            throw new TaktBusinessException("MPS周期方案的PlantCode、PeriodSchemeCode已存在");
        }
        await _mpsPeriodSchemeRepository.UpdateAsync(entity);
        return await GetMpsPeriodSchemeByIdAsync(id) ?? throw new TaktBusinessException("MPS周期方案不存在");
    }

    /// <summary>
    /// 删除MPS周期方案
    /// </summary>
    /// <param name="id">MPS周期方案ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsPeriodSchemeByIdAsync(long id)
    {
        var deleted = await _mpsPeriodSchemeRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("MPS周期方案不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除MPS周期方案
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsPeriodSchemeBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMpsPeriodSchemeByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新MPS周期方案状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsPeriodSchemeDto> UpdateMpsPeriodSchemeStatusAsync(TaktMpsPeriodSchemeStatusDto dto)
    {
        var entity = await _mpsPeriodSchemeRepository.GetByIdAsync(dto.MpsPeriodSchemeId);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS周期方案不存在");
        }
        entity.PeriodSchemeStatus = dto.PeriodSchemeStatus;
        await _mpsPeriodSchemeRepository.UpdateAsync(entity);
        return await GetMpsPeriodSchemeByIdAsync(dto.MpsPeriodSchemeId) ?? throw new TaktBusinessException("MPS周期方案不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMpsPeriodSchemeTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMpsPeriodSchemeTemplateDto>(
            sheetName ?? "MpsPeriodSchemeTpl",
            fileName ?? "MPS周期方案导入模板.xlsx");
    }

    /// <summary>
    /// 导入MPS周期方案
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMpsPeriodSchemeAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMpsPeriodSchemeImportDto>(fileStream, sheetName ?? "MpsPeriodSchemeTpl");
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
                var entity = rows[i].Adapt<TaktMpsPeriodScheme>();
                var importKey = $"{entity.PlantCode}|{entity.PeriodSchemeCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PeriodSchemeCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mps_period_scheme_unique = await _uniqueValidator.IsUniqueAsync(
                    _mpsPeriodSchemeRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PeriodSchemeCode == entity.PeriodSchemeCode);
                if (!isUnique_ix_takt_logistics_manufacturing_mps_period_scheme_unique)
                {
                    throw new TaktBusinessException("MPS周期方案的PlantCode、PeriodSchemeCode已存在");
                }
                await _mpsPeriodSchemeRepository.CreateAsync(entity);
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
    /// 导出MPS周期方案
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMpsPeriodSchemeAsync(TaktMpsPeriodSchemeQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMpsPeriodSchemeQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsPeriodSchemeExportDto>(),
                sheetName ?? "MpsPeriodScheme",
                fileName ?? "MPS周期方案导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mpsPeriodSchemeRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsPeriodSchemeExportDto>(),
                sheetName ?? "MpsPeriodScheme",
                fileName ?? "MPS周期方案导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMpsPeriodSchemeExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MpsPeriodScheme",
            fileName ?? "MPS周期方案导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建MPS周期方案查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMpsPeriodScheme, bool>> QueryExpression(TaktMpsPeriodSchemeQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMpsPeriodScheme>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PeriodSchemeCode != null && x.PeriodSchemeCode.Contains(keywords))
                || (x.PeriodSchemeName != null && x.PeriodSchemeName.Contains(keywords))
                || (x.SchemeDescription != null && x.SchemeDescription.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodSchemeCode))
        {
            var periodSchemeCode = queryDto.PeriodSchemeCode;
            exp = exp.And(x => x.PeriodSchemeCode != null && x.PeriodSchemeCode.Contains(periodSchemeCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodSchemeName))
        {
            var periodSchemeName = queryDto.PeriodSchemeName;
            exp = exp.And(x => x.PeriodSchemeName != null && x.PeriodSchemeName.Contains(periodSchemeName));
        }

        if (queryDto?.BucketType.HasValue == true)
        {
            var bucketType = queryDto.BucketType.Value;
            exp = exp.And(x => x.BucketType == bucketType);
        }

        if (queryDto?.HorizonPeriods.HasValue == true)
        {
            var horizonPeriods = queryDto.HorizonPeriods.Value;
            exp = exp.And(x => x.HorizonPeriods == horizonPeriods);
        }

        if (queryDto?.HorizonDays.HasValue == true)
        {
            var horizonDays = queryDto.HorizonDays.Value;
            exp = exp.And(x => x.HorizonDays == horizonDays);
        }

        if (queryDto?.AnchorType.HasValue == true)
        {
            var anchorType = queryDto.AnchorType.Value;
            exp = exp.And(x => x.AnchorType == anchorType);
        }

        if (queryDto?.IsDefault.HasValue == true)
        {
            var isDefault = queryDto.IsDefault.Value;
            exp = exp.And(x => x.IsDefault == isDefault);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SchemeDescription))
        {
            var schemeDescription = queryDto.SchemeDescription;
            exp = exp.And(x => x.SchemeDescription != null && x.SchemeDescription.Contains(schemeDescription));
        }

        if (queryDto?.PeriodSchemeStatus.HasValue == true)
        {
            var periodSchemeStatus = queryDto.PeriodSchemeStatus.Value;
            exp = exp.And(x => x.PeriodSchemeStatus == periodSchemeStatus);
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
    private static bool HasAnyListQueryFilter(TaktMpsPeriodSchemeQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodSchemeCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodSchemeName))
        {
            return true;
        }
        if (queryDto.BucketType.HasValue)
        {
            return true;
        }
        if (queryDto.HorizonPeriods.HasValue)
        {
            return true;
        }
        if (queryDto.HorizonDays.HasValue)
        {
            return true;
        }
        if (queryDto.AnchorType.HasValue)
        {
            return true;
        }
        if (queryDto.IsDefault.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SchemeDescription))
        {
            return true;
        }
        if (queryDto.PeriodSchemeStatus.HasValue)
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
