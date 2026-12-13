// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterLineService.cs
// 创建时间：2026-11-26
// 创建人：Takt365(Cursor AI)
// 功能描述：工作中心明细应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Domain.Entities.Logistics.Manufacturing.Aps;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Aps;

/// <summary>
/// 工作中心明细应用服务
/// </summary>
public class TaktWorkCenterLineService : TaktServiceBase, ITaktWorkCenterLineService
{
    private readonly ITaktCompanyRepository<TaktWorkCenterLine> _workCenterLineRepository;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="workCenterLineRepository">工作中心明细仓储</param>
    /// <param name="numberingGenerator">编码生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktWorkCenterLineService(
        ITaktCompanyRepository<TaktWorkCenterLine> workCenterLineRepository,
        ITaktNumberingGenerator numberingGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _workCenterLineRepository = workCenterLineRepository;
        _numberingGenerator = numberingGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取工作中心明细列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktWorkCenterLineDto>> GetWorkCenterLineListAsync(TaktWorkCenterLineQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktWorkCenterLineDto>.Create(
                new List<TaktWorkCenterLineDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _workCenterLineRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktWorkCenterLineDto>.Create(
            data.Adapt<List<TaktWorkCenterLineDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取工作中心明细
    /// </summary>
    /// <param name="id">工作中心明细ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktWorkCenterLineDto?> GetWorkCenterLineByIdAsync(long id)
    {
        var entity = await _workCenterLineRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktWorkCenterLineDto>();
    }

    /// <summary>
    /// 获取工作中心资源选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetWorkCenterLineOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _workCenterLineRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ResourceStatus == 1,
            x => x.ResourceName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.WorkCenterCode,
            DictLabel = e.ResourceName ?? e.WorkCenterCode,
        }).ToList();
    }

    /// <summary>
    /// 创建工作中心明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktWorkCenterLineDto> CreateWorkCenterLineAsync(TaktWorkCenterLineCreateDto dto)
    {
        var entity = dto.Adapt<TaktWorkCenterLine>();
        if (!string.IsNullOrWhiteSpace(dto.NumberingRuleCode))
        {
            var generated = await _numberingGenerator.GenerateNextAsync(dto.NumberingRuleCode.Trim());
            if (string.IsNullOrWhiteSpace(generated.BusinessCode))
            {
                throw new TaktBusinessException("业务编码生成失败");
            }
            entity.ResourceCode = generated.BusinessCode;
        }
        else if (string.IsNullOrWhiteSpace(entity.ResourceCode))
        {
            throw new TaktBusinessException("工作中心明细编码不能为空");
        }
        var isUnique_ix_takt_logistics_manufacturing_aps_work_center_line_unique = await _uniqueValidator.IsUniqueAsync(
            _workCenterLineRepository,
            x => x.WorkCenterHeaderId == entity.WorkCenterHeaderId
                && x.ResourceCode == entity.ResourceCode);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_work_center_line_unique)
        {
            throw new TaktBusinessException("工作中心明细的WorkCenterHeaderId、ResourceCode已存在");
        }
        entity = await _workCenterLineRepository.CreateAsync(entity);
        return await GetWorkCenterLineByIdAsync(entity.Id) ?? entity.Adapt<TaktWorkCenterLineDto>();
    }

    /// <summary>
    /// 更新工作中心明细
    /// </summary>
    /// <param name="id">工作中心明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktWorkCenterLineDto> UpdateWorkCenterLineAsync(long id, TaktWorkCenterLineUpdateDto dto)
    {
        var entity = await _workCenterLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("工作中心明细不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_aps_work_center_line_unique = await _uniqueValidator.IsUniqueAsync(
            _workCenterLineRepository,
            x => x.WorkCenterHeaderId == entity.WorkCenterHeaderId
                && x.ResourceCode == entity.ResourceCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_work_center_line_unique)
        {
            throw new TaktBusinessException("工作中心明细的WorkCenterHeaderId、ResourceCode已存在");
        }
        await _workCenterLineRepository.UpdateAsync(entity);
        return await GetWorkCenterLineByIdAsync(id) ?? throw new TaktBusinessException("工作中心明细不存在");
    }

    /// <summary>
    /// 删除工作中心明细
    /// </summary>
    /// <param name="id">工作中心明细ID</param>
    /// <returns>任务</returns>
    public async Task DeleteWorkCenterLineByIdAsync(long id)
    {
        var deleted = await _workCenterLineRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("工作中心明细不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除工作中心明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteWorkCenterLineBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteWorkCenterLineByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新工作中心明细状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktWorkCenterLineDto> UpdateWorkCenterLineStatusAsync(TaktWorkCenterLineStatusDto dto)
    {
        var entity = await _workCenterLineRepository.GetByIdAsync(dto.WorkCenterLineId);
        if (entity == null)
        {
            throw new TaktBusinessException("工作中心明细不存在");
        }
        entity.ResourceStatus = dto.ResourceStatus;
        await _workCenterLineRepository.UpdateAsync(entity);
        return await GetWorkCenterLineByIdAsync(dto.WorkCenterLineId) ?? throw new TaktBusinessException("工作中心明细不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetWorkCenterLineTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktWorkCenterLineTemplateDto>(
            sheetName ?? "WorkCenterLineTpl",
            fileName ?? "工作中心明细导入模板.xlsx");
    }

    /// <summary>
    /// 导入工作中心明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportWorkCenterLineAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktWorkCenterLineImportDto>(fileStream, sheetName ?? "WorkCenterLineTpl");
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
                var entity = rows[i].Adapt<TaktWorkCenterLine>();
                var importKey = $"{entity.WorkCenterHeaderId}|{entity.ResourceCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（WorkCenterHeaderId、ResourceCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_aps_work_center_line_unique = await _uniqueValidator.IsUniqueAsync(
                    _workCenterLineRepository,
                    x => x.WorkCenterHeaderId == entity.WorkCenterHeaderId
                        && x.ResourceCode == entity.ResourceCode);
                if (!isUnique_ix_takt_logistics_manufacturing_aps_work_center_line_unique)
                {
                    throw new TaktBusinessException("工作中心明细的WorkCenterHeaderId、ResourceCode已存在");
                }
                await _workCenterLineRepository.CreateAsync(entity);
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
    /// 导出工作中心明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportWorkCenterLineAsync(TaktWorkCenterLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktWorkCenterLineQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktWorkCenterLineExportDto>(),
                sheetName ?? "WorkCenterLine",
                fileName ?? "工作中心明细导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _workCenterLineRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktWorkCenterLineExportDto>(),
                sheetName ?? "WorkCenterLine",
                fileName ?? "工作中心明细导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktWorkCenterLineExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "WorkCenterLine",
            fileName ?? "工作中心明细导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建工作中心明细查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktWorkCenterLine, bool>> QueryExpression(TaktWorkCenterLineQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktWorkCenterLine>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.WorkCenterCode != null && x.WorkCenterCode.Contains(keywords))
                || (x.ResourceCode != null && x.ResourceCode.Contains(keywords))
                || (x.ResourceName != null && x.ResourceName.Contains(keywords))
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

        if (queryDto?.WorkCenterHeaderId.HasValue == true)
        {
            var workCenterHeaderId = queryDto.WorkCenterHeaderId.Value;
            exp = exp.And(x => x.WorkCenterHeaderId == workCenterHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WorkCenterCode))
        {
            var workCenterCode = queryDto.WorkCenterCode;
            exp = exp.And(x => x.WorkCenterCode != null && x.WorkCenterCode.Contains(workCenterCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResourceCode))
        {
            var resourceCode = queryDto.ResourceCode;
            exp = exp.And(x => x.ResourceCode != null && x.ResourceCode.Contains(resourceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResourceName))
        {
            var resourceName = queryDto.ResourceName;
            exp = exp.And(x => x.ResourceName != null && x.ResourceName.Contains(resourceName));
        }

        if (queryDto?.ResourceType.HasValue == true)
        {
            var resourceType = queryDto.ResourceType.Value;
            exp = exp.And(x => x.ResourceType == resourceType);
        }

        if (queryDto?.ParallelCapacity.HasValue == true)
        {
            var parallelCapacity = queryDto.ParallelCapacity.Value;
            exp = exp.And(x => x.ParallelCapacity == parallelCapacity);
        }

        if (queryDto?.EfficiencyRate.HasValue == true)
        {
            var efficiencyRate = queryDto.EfficiencyRate.Value;
            exp = exp.And(x => x.EfficiencyRate == efficiencyRate);
        }

        if (queryDto?.ResourceStatus.HasValue == true)
        {
            var resourceStatus = queryDto.ResourceStatus.Value;
            exp = exp.And(x => x.ResourceStatus == resourceStatus);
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
    private static bool HasAnyListQueryFilter(TaktWorkCenterLineQueryDto? queryDto)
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
        if (queryDto.WorkCenterHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WorkCenterCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResourceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResourceName))
        {
            return true;
        }
        if (queryDto.ResourceType.HasValue)
        {
            return true;
        }
        if (queryDto.ParallelCapacity.HasValue)
        {
            return true;
        }
        if (queryDto.EfficiencyRate.HasValue)
        {
            return true;
        }
        if (queryDto.ResourceStatus.HasValue)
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
