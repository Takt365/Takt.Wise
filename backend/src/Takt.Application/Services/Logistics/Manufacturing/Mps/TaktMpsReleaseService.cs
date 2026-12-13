// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsReleaseService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS下达应用服务实现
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
/// MPS下达应用服务
/// </summary>
public class TaktMpsReleaseService : TaktServiceBase, ITaktMpsReleaseService
{
    private readonly ITaktCompanyRepository<TaktMpsRelease> _mpsReleaseRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsReleaseRepository">MPS下达仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMpsReleaseService(
        ITaktCompanyRepository<TaktMpsRelease> mpsReleaseRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mpsReleaseRepository = mpsReleaseRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取MPS下达列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMpsReleaseDto>> GetMpsReleaseListAsync(TaktMpsReleaseQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMpsReleaseDto>.Create(
                new List<TaktMpsReleaseDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mpsReleaseRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMpsReleaseDto>.Create(
            data.Adapt<List<TaktMpsReleaseDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取MPS下达
    /// </summary>
    /// <param name="id">MPS下达ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsReleaseDto?> GetMpsReleaseByIdAsync(long id)
    {
        var entity = await _mpsReleaseRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMpsReleaseDto>();
    }

    /// <summary>
    /// 获取MPS下达选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMpsReleaseOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMpsRelease>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ResultStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.ReleaseCode != null && x.ReleaseCode.Contains(normalizedKeyword!))
                || (x.ReleasedByEmployeeName != null && x.ReleasedByEmployeeName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mpsReleaseRepository.GetListAsync(
            predicate,
            x => x.ReleasedByEmployeeName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ReleaseCode,
            DictLabel = e.ReleasedByEmployeeName ?? e.ReleaseCode,
        }).ToList();
    }

    /// <summary>
    /// 创建MPS下达
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsReleaseDto> CreateMpsReleaseAsync(TaktMpsReleaseCreateDto dto)
    {
        var entity = dto.Adapt<TaktMpsRelease>();
        var isUnique_ix_takt_logistics_manufacturing_mps_release_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsReleaseRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ReleaseCode == entity.ReleaseCode);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_release_unique)
        {
            throw new TaktBusinessException("MPS下达的PlantCode、ReleaseCode已存在");
        }
        entity = await _mpsReleaseRepository.CreateAsync(entity);
        return await GetMpsReleaseByIdAsync(entity.Id) ?? entity.Adapt<TaktMpsReleaseDto>();
    }

    /// <summary>
    /// 更新MPS下达
    /// </summary>
    /// <param name="id">MPS下达ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsReleaseDto> UpdateMpsReleaseAsync(long id, TaktMpsReleaseUpdateDto dto)
    {
        var entity = await _mpsReleaseRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS下达不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_mps_release_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsReleaseRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ReleaseCode == entity.ReleaseCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_release_unique)
        {
            throw new TaktBusinessException("MPS下达的PlantCode、ReleaseCode已存在");
        }
        await _mpsReleaseRepository.UpdateAsync(entity);
        return await GetMpsReleaseByIdAsync(id) ?? throw new TaktBusinessException("MPS下达不存在");
    }

    /// <summary>
    /// 删除MPS下达
    /// </summary>
    /// <param name="id">MPS下达ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsReleaseByIdAsync(long id)
    {
        var deleted = await _mpsReleaseRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("MPS下达不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除MPS下达
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsReleaseBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMpsReleaseByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新MPS下达状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsReleaseDto> UpdateMpsReleaseStatusAsync(TaktMpsReleaseStatusDto dto)
    {
        var entity = await _mpsReleaseRepository.GetByIdAsync(dto.MpsReleaseId);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS下达不存在");
        }
        entity.ResultStatus = dto.ResultStatus;
        await _mpsReleaseRepository.UpdateAsync(entity);
        return await GetMpsReleaseByIdAsync(dto.MpsReleaseId) ?? throw new TaktBusinessException("MPS下达不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMpsReleaseTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMpsReleaseTemplateDto>(
            sheetName ?? "MpsReleaseTpl",
            fileName ?? "MPS下达导入模板.xlsx");
    }

    /// <summary>
    /// 导入MPS下达
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMpsReleaseAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMpsReleaseImportDto>(fileStream, sheetName ?? "MpsReleaseTpl");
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
                var entity = rows[i].Adapt<TaktMpsRelease>();
                var importKey = $"{entity.PlantCode}|{entity.ReleaseCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、ReleaseCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mps_release_unique = await _uniqueValidator.IsUniqueAsync(
                    _mpsReleaseRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.ReleaseCode == entity.ReleaseCode);
                if (!isUnique_ix_takt_logistics_manufacturing_mps_release_unique)
                {
                    throw new TaktBusinessException("MPS下达的PlantCode、ReleaseCode已存在");
                }
                await _mpsReleaseRepository.CreateAsync(entity);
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
    /// 导出MPS下达
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMpsReleaseAsync(TaktMpsReleaseQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMpsReleaseQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsReleaseExportDto>(),
                sheetName ?? "MpsRelease",
                fileName ?? "MPS下达导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mpsReleaseRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsReleaseExportDto>(),
                sheetName ?? "MpsRelease",
                fileName ?? "MPS下达导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMpsReleaseExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MpsRelease",
            fileName ?? "MPS下达导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建MPS下达查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMpsRelease, bool>> QueryExpression(TaktMpsReleaseQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMpsRelease>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ReleaseCode != null && x.ReleaseCode.Contains(keywords))
                || (x.MpsCode != null && x.MpsCode.Contains(keywords))
                || (x.ReleasedByEmployeeName != null && x.ReleasedByEmployeeName.Contains(keywords))
                || (x.ResultMessage != null && x.ResultMessage.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ReleaseCode))
        {
            var releaseCode = queryDto.ReleaseCode;
            exp = exp.And(x => x.ReleaseCode != null && x.ReleaseCode.Contains(releaseCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MpsCode))
        {
            var mpsCode = queryDto.MpsCode;
            exp = exp.And(x => x.MpsCode != null && x.MpsCode.Contains(mpsCode));
        }

        if (queryDto?.TargetType.HasValue == true)
        {
            var targetType = queryDto.TargetType.Value;
            exp = exp.And(x => x.TargetType == targetType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReleasedByEmployeeName))
        {
            var releasedByEmployeeName = queryDto.ReleasedByEmployeeName;
            exp = exp.And(x => x.ReleasedByEmployeeName != null && x.ReleasedByEmployeeName.Contains(releasedByEmployeeName));
        }

        if (queryDto?.LineCount.HasValue == true)
        {
            var lineCount = queryDto.LineCount.Value;
            exp = exp.And(x => x.LineCount == lineCount);
        }

        if (queryDto?.ResultStatus.HasValue == true)
        {
            var resultStatus = queryDto.ResultStatus.Value;
            exp = exp.And(x => x.ResultStatus == resultStatus);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResultMessage))
        {
            var resultMessage = queryDto.ResultMessage;
            exp = exp.And(x => x.ResultMessage != null && x.ResultMessage.Contains(resultMessage));
        }

        if (queryDto?.ReleaseStatus.HasValue == true)
        {
            var releaseStatus = queryDto.ReleaseStatus.Value;
            exp = exp.And(x => x.ReleaseStatus == releaseStatus);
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

        if (queryDto?.ReleasedAtStart.HasValue == true)
        {
            var releasedAtStart = queryDto.ReleasedAtStart.Value;
            exp = exp.And(x => x.ReleasedAt >= releasedAtStart);
        }

        if (queryDto?.ReleasedAtEnd.HasValue == true)
        {
            var releasedAtEnd = queryDto.ReleasedAtEnd.Value;
            exp = exp.And(x => x.ReleasedAt <= releasedAtEnd);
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
    private static bool HasAnyListQueryFilter(TaktMpsReleaseQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ReleaseCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MpsCode))
        {
            return true;
        }
        if (queryDto.TargetType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReleasedByEmployeeName))
        {
            return true;
        }
        if (queryDto.LineCount.HasValue)
        {
            return true;
        }
        if (queryDto.ResultStatus.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResultMessage))
        {
            return true;
        }
        if (queryDto.ReleaseStatus.HasValue)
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
        if (queryDto.ReleasedAtStart.HasValue || queryDto.ReleasedAtEnd.HasValue)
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
