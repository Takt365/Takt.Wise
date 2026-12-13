// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：TaktApsResourceLoadService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS资源负载应用服务实现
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
/// APS资源负载应用服务
/// </summary>
public class TaktApsResourceLoadService : TaktServiceBase, ITaktApsResourceLoadService
{
    private readonly ITaktCompanyRepository<TaktApsResourceLoad> _apsResourceLoadRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsResourceLoadRepository">APS资源负载仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktApsResourceLoadService(
        ITaktCompanyRepository<TaktApsResourceLoad> apsResourceLoadRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _apsResourceLoadRepository = apsResourceLoadRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取APS资源负载列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktApsResourceLoadDto>> GetApsResourceLoadListAsync(TaktApsResourceLoadQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktApsResourceLoadDto>.Create(
                new List<TaktApsResourceLoadDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _apsResourceLoadRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktApsResourceLoadDto>.Create(
            data.Adapt<List<TaktApsResourceLoadDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取APS资源负载
    /// </summary>
    /// <param name="id">APS资源负载ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsResourceLoadDto?> GetApsResourceLoadByIdAsync(long id)
    {
        var entity = await _apsResourceLoadRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktApsResourceLoadDto>();
    }

    /// <summary>
    /// 获取APS资源负载选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetApsResourceLoadOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktApsResourceLoad>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ResourceLoadStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.ResourceLoadCode != null && x.ResourceLoadCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _apsResourceLoadRepository.GetListAsync(
            predicate,
            x => x.ResourceLoadCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ResourceLoadCode,
            DictLabel = e.ResourceLoadCode,
        }).ToList();
    }

    /// <summary>
    /// 创建APS资源负载
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsResourceLoadDto> CreateApsResourceLoadAsync(TaktApsResourceLoadCreateDto dto)
    {
        var entity = dto.Adapt<TaktApsResourceLoad>();
        var isUnique_ix_takt_logistics_manufacturing_aps_resource_load_unique = await _uniqueValidator.IsUniqueAsync(
            _apsResourceLoadRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ResourceLoadCode == entity.ResourceLoadCode);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_resource_load_unique)
        {
            throw new TaktBusinessException("APS资源负载的PlantCode、ResourceLoadCode已存在");
        }
        entity = await _apsResourceLoadRepository.CreateAsync(entity);
        return await GetApsResourceLoadByIdAsync(entity.Id) ?? entity.Adapt<TaktApsResourceLoadDto>();
    }

    /// <summary>
    /// 更新APS资源负载
    /// </summary>
    /// <param name="id">APS资源负载ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsResourceLoadDto> UpdateApsResourceLoadAsync(long id, TaktApsResourceLoadUpdateDto dto)
    {
        var entity = await _apsResourceLoadRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("APS资源负载不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_aps_resource_load_unique = await _uniqueValidator.IsUniqueAsync(
            _apsResourceLoadRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ResourceLoadCode == entity.ResourceLoadCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_resource_load_unique)
        {
            throw new TaktBusinessException("APS资源负载的PlantCode、ResourceLoadCode已存在");
        }
        await _apsResourceLoadRepository.UpdateAsync(entity);
        return await GetApsResourceLoadByIdAsync(id) ?? throw new TaktBusinessException("APS资源负载不存在");
    }

    /// <summary>
    /// 删除APS资源负载
    /// </summary>
    /// <param name="id">APS资源负载ID</param>
    /// <returns>任务</returns>
    public async Task DeleteApsResourceLoadByIdAsync(long id)
    {
        var deleted = await _apsResourceLoadRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("APS资源负载不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除APS资源负载
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteApsResourceLoadBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteApsResourceLoadByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新APS资源负载状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsResourceLoadDto> UpdateApsResourceLoadStatusAsync(TaktApsResourceLoadStatusDto dto)
    {
        var entity = await _apsResourceLoadRepository.GetByIdAsync(dto.ApsResourceLoadId);
        if (entity == null)
        {
            throw new TaktBusinessException("APS资源负载不存在");
        }
        entity.ResourceLoadStatus = dto.ResourceLoadStatus;
        await _apsResourceLoadRepository.UpdateAsync(entity);
        return await GetApsResourceLoadByIdAsync(dto.ApsResourceLoadId) ?? throw new TaktBusinessException("APS资源负载不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetApsResourceLoadTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktApsResourceLoadTemplateDto>(
            sheetName ?? "ApsResourceLoadTpl",
            fileName ?? "APS资源负载导入模板.xlsx");
    }

    /// <summary>
    /// 导入APS资源负载
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportApsResourceLoadAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktApsResourceLoadImportDto>(fileStream, sheetName ?? "ApsResourceLoadTpl");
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
                var entity = rows[i].Adapt<TaktApsResourceLoad>();
                var importKey = $"{entity.PlantCode}|{entity.ResourceLoadCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、ResourceLoadCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_aps_resource_load_unique = await _uniqueValidator.IsUniqueAsync(
                    _apsResourceLoadRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.ResourceLoadCode == entity.ResourceLoadCode);
                if (!isUnique_ix_takt_logistics_manufacturing_aps_resource_load_unique)
                {
                    throw new TaktBusinessException("APS资源负载的PlantCode、ResourceLoadCode已存在");
                }
                await _apsResourceLoadRepository.CreateAsync(entity);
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
    /// 导出APS资源负载
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportApsResourceLoadAsync(TaktApsResourceLoadQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktApsResourceLoadQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsResourceLoadExportDto>(),
                sheetName ?? "ApsResourceLoad",
                fileName ?? "APS资源负载导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _apsResourceLoadRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsResourceLoadExportDto>(),
                sheetName ?? "ApsResourceLoad",
                fileName ?? "APS资源负载导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktApsResourceLoadExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ApsResourceLoad",
            fileName ?? "APS资源负载导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建APS资源负载查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktApsResourceLoad, bool>> QueryExpression(TaktApsResourceLoadQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktApsResourceLoad>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ResourceLoadCode != null && x.ResourceLoadCode.Contains(keywords))
                || (x.WorkCenterCode != null && x.WorkCenterCode.Contains(keywords))
                || (x.ScheduleCode != null && x.ScheduleCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ResourceLoadCode))
        {
            var resourceLoadCode = queryDto.ResourceLoadCode;
            exp = exp.And(x => x.ResourceLoadCode != null && x.ResourceLoadCode.Contains(resourceLoadCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WorkCenterCode))
        {
            var workCenterCode = queryDto.WorkCenterCode;
            exp = exp.And(x => x.WorkCenterCode != null && x.WorkCenterCode.Contains(workCenterCode));
        }

        if (queryDto?.AvailableMinutes.HasValue == true)
        {
            var availableMinutes = queryDto.AvailableMinutes.Value;
            exp = exp.And(x => x.AvailableMinutes == availableMinutes);
        }

        if (queryDto?.PlannedMinutes.HasValue == true)
        {
            var plannedMinutes = queryDto.PlannedMinutes.Value;
            exp = exp.And(x => x.PlannedMinutes == plannedMinutes);
        }

        if (queryDto?.LoadPercent.HasValue == true)
        {
            var loadPercent = queryDto.LoadPercent.Value;
            exp = exp.And(x => x.LoadPercent == loadPercent);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ScheduleCode))
        {
            var scheduleCode = queryDto.ScheduleCode;
            exp = exp.And(x => x.ScheduleCode != null && x.ScheduleCode.Contains(scheduleCode));
        }

        if (queryDto?.IsOverload.HasValue == true)
        {
            var isOverload = queryDto.IsOverload.Value;
            exp = exp.And(x => x.IsOverload == isOverload);
        }

        if (queryDto?.ResourceLoadStatus.HasValue == true)
        {
            var resourceLoadStatus = queryDto.ResourceLoadStatus.Value;
            exp = exp.And(x => x.ResourceLoadStatus == resourceLoadStatus);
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

        if (queryDto?.LoadDateStart.HasValue == true)
        {
            var loadDateStart = queryDto.LoadDateStart.Value;
            exp = exp.And(x => x.LoadDate >= loadDateStart);
        }

        if (queryDto?.LoadDateEnd.HasValue == true)
        {
            var loadDateEnd = queryDto.LoadDateEnd.Value;
            exp = exp.And(x => x.LoadDate <= loadDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktApsResourceLoadQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ResourceLoadCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WorkCenterCode))
        {
            return true;
        }
        if (queryDto.AvailableMinutes.HasValue)
        {
            return true;
        }
        if (queryDto.PlannedMinutes.HasValue)
        {
            return true;
        }
        if (queryDto.LoadPercent.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ScheduleCode))
        {
            return true;
        }
        if (queryDto.IsOverload.HasValue)
        {
            return true;
        }
        if (queryDto.ResourceLoadStatus.HasValue)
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
        if (queryDto.LoadDateStart.HasValue || queryDto.LoadDateEnd.HasValue)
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
