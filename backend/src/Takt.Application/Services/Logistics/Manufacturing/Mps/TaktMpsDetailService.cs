// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsDetailService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS明细应用服务实现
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
/// MPS明细应用服务
/// </summary>
public class TaktMpsDetailService : TaktServiceBase, ITaktMpsDetailService
{
    private readonly ITaktCompanyRepository<TaktMpsDetail> _mpsDetailRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsDetailRepository">MPS明细仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMpsDetailService(
        ITaktCompanyRepository<TaktMpsDetail> mpsDetailRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mpsDetailRepository = mpsDetailRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取MPS明细列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMpsDetailDto>> GetMpsDetailListAsync(TaktMpsDetailQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMpsDetailDto>.Create(
                new List<TaktMpsDetailDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mpsDetailRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMpsDetailDto>.Create(
            data.Adapt<List<TaktMpsDetailDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取MPS明细
    /// </summary>
    /// <param name="id">MPS明细ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsDetailDto?> GetMpsDetailByIdAsync(long id)
    {
        var entity = await _mpsDetailRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMpsDetailDto>();
    }

    /// <summary>
    /// 获取MPS明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMpsDetailOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMpsDetail>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.DetailStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.DetailCode != null && x.DetailCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mpsDetailRepository.GetListAsync(
            predicate,
            x => x.DetailCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.DetailCode,
            DictLabel = e.DetailCode,
        }).ToList();
    }

    /// <summary>
    /// 创建MPS明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsDetailDto> CreateMpsDetailAsync(TaktMpsDetailCreateDto dto)
    {
        var entity = dto.Adapt<TaktMpsDetail>();
        var isUnique_ix_takt_logistics_manufacturing_mps_detail_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsDetailRepository,
            x => x.PlantCode == entity.PlantCode
                && x.DetailCode == entity.DetailCode);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_detail_unique)
        {
            throw new TaktBusinessException("MPS明细的PlantCode、DetailCode已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _mpsDetailRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.LineNumber);
            var businessCode = entity.Id.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _mpsDetailRepository.CreateAsync(entity);
        return await GetMpsDetailByIdAsync(entity.Id) ?? entity.Adapt<TaktMpsDetailDto>();
    }

    /// <summary>
    /// 更新MPS明细
    /// </summary>
    /// <param name="id">MPS明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsDetailDto> UpdateMpsDetailAsync(long id, TaktMpsDetailUpdateDto dto)
    {
        var entity = await _mpsDetailRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS明细不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_mps_detail_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsDetailRepository,
            x => x.PlantCode == entity.PlantCode
                && x.DetailCode == entity.DetailCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_detail_unique)
        {
            throw new TaktBusinessException("MPS明细的PlantCode、DetailCode已存在");
        }
        await _mpsDetailRepository.UpdateAsync(entity);
        return await GetMpsDetailByIdAsync(id) ?? throw new TaktBusinessException("MPS明细不存在");
    }

    /// <summary>
    /// 删除MPS明细
    /// </summary>
    /// <param name="id">MPS明细ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsDetailByIdAsync(long id)
    {
        var deleted = await _mpsDetailRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("MPS明细不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除MPS明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsDetailBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMpsDetailByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新MPS明细状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsDetailDto> UpdateMpsDetailStatusAsync(TaktMpsDetailStatusDto dto)
    {
        var entity = await _mpsDetailRepository.GetByIdAsync(dto.MpsDetailId);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS明细不存在");
        }
        entity.DetailStatus = dto.DetailStatus;
        await _mpsDetailRepository.UpdateAsync(entity);
        return await GetMpsDetailByIdAsync(dto.MpsDetailId) ?? throw new TaktBusinessException("MPS明细不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMpsDetailTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMpsDetailTemplateDto>(
            sheetName ?? "MpsDetailTpl",
            fileName ?? "MPS明细导入模板.xlsx");
    }

    /// <summary>
    /// 导入MPS明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMpsDetailAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMpsDetailImportDto>(fileStream, sheetName ?? "MpsDetailTpl");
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
                var entity = rows[i].Adapt<TaktMpsDetail>();
                var importKey = $"{entity.PlantCode}|{entity.DetailCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、DetailCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mps_detail_unique = await _uniqueValidator.IsUniqueAsync(
                    _mpsDetailRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.DetailCode == entity.DetailCode);
                if (!isUnique_ix_takt_logistics_manufacturing_mps_detail_unique)
                {
                    throw new TaktBusinessException("MPS明细的PlantCode、DetailCode已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _mpsDetailRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                        x => x.LineNumber);
                    var businessCode = entity.Id.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _mpsDetailRepository.CreateAsync(entity);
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
    /// 导出MPS明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMpsDetailAsync(TaktMpsDetailQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMpsDetailQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsDetailExportDto>(),
                sheetName ?? "MpsDetail",
                fileName ?? "MPS明细导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mpsDetailRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsDetailExportDto>(),
                sheetName ?? "MpsDetail",
                fileName ?? "MPS明细导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMpsDetailExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MpsDetail",
            fileName ?? "MPS明细导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建MPS明细查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMpsDetail, bool>> QueryExpression(TaktMpsDetailQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMpsDetail>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.DetailCode != null && x.DetailCode.Contains(keywords))
                || (x.MpsCode != null && x.MpsCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.PlannedBatch != null && x.PlannedBatch.Contains(keywords))
                || (x.UnitOfMeasure != null && x.UnitOfMeasure.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.DetailCode))
        {
            var detailCode = queryDto.DetailCode;
            exp = exp.And(x => x.DetailCode != null && x.DetailCode.Contains(detailCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MpsCode))
        {
            var mpsCode = queryDto.MpsCode;
            exp = exp.And(x => x.MpsCode != null && x.MpsCode.Contains(mpsCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialCode))
        {
            var materialCode = queryDto.MaterialCode;
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(materialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlannedBatch))
        {
            var plannedBatch = queryDto.PlannedBatch;
            exp = exp.And(x => x.PlannedBatch != null && x.PlannedBatch.Contains(plannedBatch));
        }

        if (queryDto?.GrossRequirement.HasValue == true)
        {
            var grossRequirement = queryDto.GrossRequirement.Value;
            exp = exp.And(x => x.GrossRequirement == grossRequirement);
        }

        if (queryDto?.NetRequirement.HasValue == true)
        {
            var netRequirement = queryDto.NetRequirement.Value;
            exp = exp.And(x => x.NetRequirement == netRequirement);
        }

        if (queryDto?.PlannedOrderQuantity.HasValue == true)
        {
            var plannedOrderQuantity = queryDto.PlannedOrderQuantity.Value;
            exp = exp.And(x => x.PlannedOrderQuantity == plannedOrderQuantity);
        }

        if (queryDto?.AtpQuantity.HasValue == true)
        {
            var atpQuantity = queryDto.AtpQuantity.Value;
            exp = exp.And(x => x.AtpQuantity == atpQuantity);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.UnitOfMeasure))
        {
            var unitOfMeasure = queryDto.UnitOfMeasure;
            exp = exp.And(x => x.UnitOfMeasure != null && x.UnitOfMeasure.Contains(unitOfMeasure));
        }

        if (queryDto?.DetailStatus.HasValue == true)
        {
            var detailStatus = queryDto.DetailStatus.Value;
            exp = exp.And(x => x.DetailStatus == detailStatus);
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
    private static bool HasAnyListQueryFilter(TaktMpsDetailQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.DetailCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MpsCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlannedBatch))
        {
            return true;
        }
        if (queryDto.GrossRequirement.HasValue)
        {
            return true;
        }
        if (queryDto.NetRequirement.HasValue)
        {
            return true;
        }
        if (queryDto.PlannedOrderQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.AtpQuantity.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.UnitOfMeasure))
        {
            return true;
        }
        if (queryDto.DetailStatus.HasValue)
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
