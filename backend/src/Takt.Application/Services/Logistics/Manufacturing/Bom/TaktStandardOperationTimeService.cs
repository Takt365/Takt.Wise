// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Bom
// 文件名称：TaktStandardOperationTimeService.cs
// 创建时间：2026-06-23
// 创建人：Takt365(Cursor AI)
// 功能描述：标准工时应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Bom;

/// <summary>
/// 标准工时应用服务
/// </summary>
public class TaktStandardOperationTimeService : TaktServiceBase, ITaktStandardOperationTimeService
{
    private const int MaxStandardOperationTimeRowsByMaterial = 50;

    /// <summary>
    /// 物料去重选项硬上限（防一次拉爆）
    /// </summary>
    private const int MaxStandardOperationTimeMaterialOptions = 2000;

    private readonly ITaktApprovalRepository<TaktStandardOperationTime> _standardOperationTimeRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="standardOperationTimeRepository">标准工时仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktStandardOperationTimeService(
        ITaktApprovalRepository<TaktStandardOperationTime> standardOperationTimeRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _standardOperationTimeRepository = standardOperationTimeRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取标准工时列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktStandardOperationTimeDto>> GetStandardOperationTimeListAsync(TaktStandardOperationTimeQueryDto queryDto)
    {
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _standardOperationTimeRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktStandardOperationTimeDto>.Create(
            data.Adapt<List<TaktStandardOperationTimeDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取标准工时
    /// </summary>
    /// <param name="id">标准工时ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktStandardOperationTimeDto?> GetStandardOperationTimeByIdAsync(long id)
    {
        var entity = await _standardOperationTimeRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktStandardOperationTimeDto>();
        await FillStandardOperationTimeDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取标准工时选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetStandardOperationTimeOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _standardOperationTimeRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.PlantCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.Id,
            DictLabel = e.PlantCode ?? e.Id.ToString(),
        }).ToList();
    }

    /// <summary>
    /// 获取标准工时物料编码去重选项（工序描述包含关键字，默认「制一」；组立返工等场景）
    /// </summary>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="operationDescContains">工序描述包含（默认 制一）</param>
    /// <param name="keyword">物料编码模糊关键字（可选）</param>
    /// <param name="prodDate">生产日期（可选；未传按当天过滤有效期）</param>
    /// <returns>下拉选项（DictValue/DictLabel=MaterialCode，ExtValue=PlantCode）</returns>
    public async Task<List<TaktSelectOption>> GetStandardOperationTimeMaterialOptionsAsync(
        string? plantCode = null,
        string? operationDescContains = null,
        string? keyword = null,
        DateTime? prodDate = null)
    {
        EnsureThreeLayerContext();
        var plant = plantCode?.Trim();
        var descContains = string.IsNullOrWhiteSpace(operationDescContains)
            ? TaktProductionStatHelper.AssyReworkMaterialOperationDescContains
            : operationDescContains.Trim();
        var kw = keyword?.Trim();
        var validFrom = (prodDate ?? DateTime.Today).Date;
        var rows = await _standardOperationTimeRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.ApprovalStatus == TaktProductionStatHelper.StandardOperationTimeApprovalCompleted
                && x.ValidFrom <= validFrom
                && x.ValidTo >= validFrom
                && x.OperationDesc != null
                && x.OperationDesc.Contains(descContains)
                && (string.IsNullOrWhiteSpace(plant) || x.PlantCode == plant)
                && (string.IsNullOrWhiteSpace(kw) || x.MaterialCode.Contains(kw)),
            x => x.MaterialCode,
            false);
        return rows
            .Where(x => !string.IsNullOrWhiteSpace(x.MaterialCode))
            .GroupBy(x => x.MaterialCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
            .Take(MaxStandardOperationTimeMaterialOptions)
            .Select(g =>
            {
                var first = g.First();
                return new TaktSelectOption
                {
                    DictValue = g.Key,
                    DictLabel = g.Key,
                    ExtValue = first.PlantCode ?? string.Empty,
                    ExtLabel = first.OperationDesc ?? string.Empty,
                };
            })
            .ToList();
    }

    /// <summary>
    /// 根据物料编码获取当前有效的标准工时列表
    /// </summary>
    /// <param name="materialCode">物料编码</param>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="prodDate">生产日期（可选；未传时按当天解析有效期）</param>
    /// <returns>标准工时 DTO 列表</returns>
    public async Task<List<TaktStandardOperationTimeDto>> GetStandardOperationTimeByMaterialAsync(string materialCode, string? plantCode = null, DateTime? prodDate = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(materialCode);
        var list = await QueryEffectiveStandardOperationTimesByMaterialAsync(materialCode.Trim(), plantCode?.Trim(), prodDate);
        var effectiveRows = TaktStandardOperationTimeEffectiveResolver.SelectLatestPerWorkCenter(list);
        return effectiveRows.Adapt<List<TaktStandardOperationTimeDto>>();
    }

    /// <summary>
    /// 按多物料一次取当前有效标准工时（单次查询；禁止对同一连接 Task.WhenAll）
    /// </summary>
    /// <param name="materialCodes">物料编码集合</param>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="prodDate">生产日期（可选；未传时按当天）</param>
    /// <returns>物料编码 → 有效标准工时 DTO</returns>
    public async Task<Dictionary<string, List<TaktStandardOperationTimeDto>>> GetStandardOperationTimeByMaterialsAsync(
        IReadOnlyCollection<string> materialCodes,
        string? plantCode = null,
        DateTime? prodDate = null)
    {
        ArgumentNullException.ThrowIfNull(materialCodes);
        EnsureThreeLayerContext();
        var codes = materialCodes
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var result = new Dictionary<string, List<TaktStandardOperationTimeDto>>(StringComparer.OrdinalIgnoreCase);
        foreach (var code in codes)
        {
            result[code] = new List<TaktStandardOperationTimeDto>();
        }
        if (codes.Count == 0)
        {
            return result;
        }
        var validFrom = (prodDate ?? DateTime.Today).Date;
        var plant = plantCode?.Trim();
        var rows = await GetEffectiveStandardOperationTimesByMaterialsCoreAsync(codes, plant, validFrom);
        if (rows.Count == 0 && !string.IsNullOrWhiteSpace(plant))
        {
            rows = await GetEffectiveStandardOperationTimesByMaterialsCoreAsync(codes, null, validFrom);
        }
        foreach (var group in rows.GroupBy(x => (x.MaterialCode ?? string.Empty).Trim(), StringComparer.OrdinalIgnoreCase))
        {
            if (group.Key.Length == 0 || !result.ContainsKey(group.Key))
            {
                continue;
            }
            var effectiveRows = TaktStandardOperationTimeEffectiveResolver
                .SelectLatestPerWorkCenter(group.Take(MaxStandardOperationTimeRowsByMaterial))
                .Adapt<List<TaktStandardOperationTimeDto>>();
            result[group.Key] = effectiveRows;
        }
        return result;
    }

    /// <summary>
    /// 多物料有效标准工时（不含工厂回退）
    /// </summary>
    /// <param name="materialCodes">物料编码</param>
    /// <param name="plantCode">工厂（可选）</param>
    /// <param name="validFrom">有效起始日</param>
    /// <returns>实体行</returns>
    private async Task<List<TaktStandardOperationTime>> GetEffectiveStandardOperationTimesByMaterialsCoreAsync(
        IReadOnlyList<string> materialCodes,
        string? plantCode,
        DateTime validFrom)
    {
        return await _standardOperationTimeRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && materialCodes.Contains(x.MaterialCode)
                && x.ApprovalStatus == TaktProductionStatHelper.StandardOperationTimeApprovalCompleted
                && x.ValidFrom <= validFrom
                && x.ValidTo >= validFrom
                && (string.IsNullOrWhiteSpace(plantCode) || x.PlantCode == plantCode),
            x => x.ValidFrom,
            true);
    }

    /// <summary>
    /// 根据物料编码获取当前有效的标准工时选项列表
    /// </summary>
    /// <param name="materialCode">物料编码</param>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="prodDate">生产日期（可选；未传时按当天解析有效期）</param>
    /// <returns>下拉选项（ExtValue=标准工时分钟数）</returns>
    public async Task<List<TaktSelectOption>> GetStandardOperationTimeOptionsByMaterialAsync(string materialCode, string? plantCode = null, DateTime? prodDate = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(materialCode);
        var list = await QueryEffectiveStandardOperationTimesByMaterialAsync(materialCode, plantCode, prodDate);
        var effectiveRows = TaktStandardOperationTimeEffectiveResolver.SelectLatestPerWorkCenter(list);
        return effectiveRows.Select(e =>
        {
            var minutes = e.ConvertedMinutes > 0 ? e.ConvertedMinutes : e.StandardMinutes;
            var label = string.IsNullOrWhiteSpace(e.OperationDesc)
                ? $"{e.WorkCenter} ({minutes}min)"
                : $"{e.WorkCenter} - {e.OperationDesc} ({minutes}min)";
            return new TaktSelectOption
            {
                DictValue = e.Id,
                DictLabel = label,
                ExtValue = minutes,
                ExtLabel = e.WorkCenter,
            };
        }).ToList();
    }

    /// <summary>
    /// 查询物料当前有效的标准工时实体列表
    /// </summary>
    /// <param name="materialCode">物料编码</param>
    /// <param name="plantCode">工厂代码（可选）</param>
    /// <param name="prodDate">生产日期（可选；未传时按当天解析有效期）</param>
    /// <returns>标准工时实体列表</returns>
    private async Task<List<TaktStandardOperationTime>> QueryEffectiveStandardOperationTimesByMaterialAsync(string materialCode, string? plantCode, DateTime? prodDate = null)
    {
        EnsureThreeLayerContext();
        var validFrom = (prodDate ?? DateTime.Today).Date;
        var list = await GetEffectiveStandardOperationTimesByMaterialCoreAsync(materialCode, plantCode, validFrom);
        if (list.Count == 0 && !string.IsNullOrWhiteSpace(plantCode))
        {
            list = await GetEffectiveStandardOperationTimesByMaterialCoreAsync(materialCode, null, validFrom);
        }
        return list.Take(MaxStandardOperationTimeRowsByMaterial).ToList();
    }

    /// <summary>
    /// 按物料与可选工厂查询生产日期有效的标准工时（不含工厂回退）
    /// </summary>
    /// <param name="materialCode">物料编码（已 trim）</param>
    /// <param name="plantCode">工厂代码（可选，已 trim）</param>
    /// <param name="validFrom">生产日期（仅日期部分）</param>
    /// <returns>标准工时实体列表</returns>
    private async Task<List<TaktStandardOperationTime>> GetEffectiveStandardOperationTimesByMaterialCoreAsync(
        string materialCode,
        string? plantCode,
        DateTime validFrom)
    {
        return await _standardOperationTimeRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.MaterialCode == materialCode
                && x.ApprovalStatus == TaktProductionStatHelper.StandardOperationTimeApprovalCompleted
                && x.ValidFrom <= validFrom
                && x.ValidTo >= validFrom
                && (string.IsNullOrWhiteSpace(plantCode) || x.PlantCode == plantCode),
            x => x.ValidFrom,
            true);
    }

    /// <summary>
    /// 创建标准工时
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktStandardOperationTimeDto> CreateStandardOperationTimeAsync(TaktStandardOperationTimeCreateDto dto)
    {
        var entity = dto.Adapt<TaktStandardOperationTime>();
        var isUnique_ix_takt_logistics_manufacturing_bom_standard_operation_time_unique = await _uniqueValidator.IsUniqueAsync(
            _standardOperationTimeRepository,
            x => x.PlantCode == entity.PlantCode
                && x.MaterialCode == entity.MaterialCode
                && x.WorkCenter == entity.WorkCenter);
        if (!isUnique_ix_takt_logistics_manufacturing_bom_standard_operation_time_unique)
        {
            throw new TaktBusinessException("标准工时的PlantCode、MaterialCode、WorkCenter已存在");
        }
        entity = await _standardOperationTimeRepository.CreateAsync(entity);
                await SaveStandardOperationTimeChildrenAsync(entity, dto);
        return await GetStandardOperationTimeByIdAsync(entity.Id) ?? entity.Adapt<TaktStandardOperationTimeDto>();
    }

    /// <summary>
    /// 更新标准工时
    /// </summary>
    /// <param name="id">标准工时ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktStandardOperationTimeDto> UpdateStandardOperationTimeAsync(long id, TaktStandardOperationTimeUpdateDto dto)
    {
        var entity = await _standardOperationTimeRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("标准工时不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_bom_standard_operation_time_unique = await _uniqueValidator.IsUniqueAsync(
            _standardOperationTimeRepository,
            x => x.PlantCode == entity.PlantCode
                && x.MaterialCode == entity.MaterialCode
                && x.WorkCenter == entity.WorkCenter,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_bom_standard_operation_time_unique)
        {
            throw new TaktBusinessException("标准工时的PlantCode、MaterialCode、WorkCenter已存在");
        }
        await _standardOperationTimeRepository.UpdateAsync(entity);
                await SaveStandardOperationTimeChildrenAsync(entity, dto);
        return await GetStandardOperationTimeByIdAsync(id) ?? throw new TaktBusinessException("标准工时不存在");
    }

    /// <summary>
    /// 删除标准工时
    /// </summary>
    /// <param name="id">标准工时ID</param>
    /// <returns>任务</returns>
    public async Task DeleteStandardOperationTimeByIdAsync(long id)
    {
        var entity = await _standardOperationTimeRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("标准工时不存在或已删除");
        }        var deleted = await _standardOperationTimeRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("标准工时不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除标准工时
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteStandardOperationTimeBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteStandardOperationTimeByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetStandardOperationTimeTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktStandardOperationTimeTemplateDto>(
            sheetName ?? "StandardOperationTimeTpl",
            fileName ?? "标准工时导入模板.xlsx");
    }

    /// <summary>
    /// 导入标准工时
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportStandardOperationTimeAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktStandardOperationTimeImportDto>(fileStream, sheetName ?? "StandardOperationTimeTpl");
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
                var entity = rows[i].Adapt<TaktStandardOperationTime>();
                var importKey = $"{entity.PlantCode}|{entity.MaterialCode}|{entity.WorkCenter}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、MaterialCode、WorkCenter）");
                }
                var isUnique_ix_takt_logistics_manufacturing_bom_standard_operation_time_unique = await _uniqueValidator.IsUniqueAsync(
                    _standardOperationTimeRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.MaterialCode == entity.MaterialCode
                        && x.WorkCenter == entity.WorkCenter);
                if (!isUnique_ix_takt_logistics_manufacturing_bom_standard_operation_time_unique)
                {
                    throw new TaktBusinessException("标准工时的PlantCode、MaterialCode、WorkCenter已存在");
                }
                await _standardOperationTimeRepository.CreateAsync(entity);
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
    /// 导出标准工时
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportStandardOperationTimeAsync(TaktStandardOperationTimeQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query ?? new TaktStandardOperationTimeQueryDto());
        var list = await _standardOperationTimeRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktStandardOperationTimeExportDto>(),
                sheetName ?? "StandardOperationTime",
                fileName ?? "标准工时导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktStandardOperationTimeExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "StandardOperationTime",
            fileName ?? "标准工时导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 填充标准工时详情（加载 OneToMany 子表：标准工时变更记录）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillStandardOperationTimeDetailsAsync(TaktStandardOperationTimeDto dto, TaktStandardOperationTime entity)
    {
        if (dto == null)
        {
            return;
        }
    }

    /// <summary>
    /// 保存标准工时子表级联（标准工时变更记录；Create/Update 后按主表 Id 先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveStandardOperationTimeChildrenAsync(TaktStandardOperationTime entity, TaktStandardOperationTimeCreateDto dto)
    {
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建标准工时查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktStandardOperationTime, bool>> QueryExpression(TaktStandardOperationTimeQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktStandardOperationTime>();

        if (!string.IsNullOrEmpty(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords;
            exp = exp.And(x =>
                (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.WorkCenter != null && x.WorkCenter.Contains(keywords))
                || (x.OperationDesc != null && x.OperationDesc.Contains(keywords))
                || SqlFunc.ToString(x.StandardMinutes).Contains(keywords)
                || (x.TimeUnit != null && x.TimeUnit.Contains(keywords))
                || SqlFunc.ToString(x.StandardShorts).Contains(keywords)
                || (x.PointsUnit != null && x.PointsUnit.Contains(keywords))
                || SqlFunc.ToString(x.PointsToMinutesRate).Contains(keywords)
                || SqlFunc.ToString(x.ConvertedMinutes).Contains(keywords)
                || (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.ExtField != null && x.ExtField.Contains(keywords))
                || (x.Remark != null && x.Remark.Contains(keywords))
                || SqlFunc.ToString(x.ValidFrom).Contains(keywords)
                || SqlFunc.ToString(x.ValidTo).Contains(keywords)
                || SqlFunc.ToString(x.CreatedAt).Contains(keywords)
            );
        }

        if (!string.IsNullOrEmpty(queryDto?.PlantCode))
        {
            exp = exp.And(x => x.PlantCode != null && x.PlantCode.Contains(queryDto.PlantCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.MaterialCode))
        {
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(queryDto.MaterialCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.WorkCenter))
        {
            exp = exp.And(x => x.WorkCenter != null && x.WorkCenter.Contains(queryDto.WorkCenter));
        }

        if (!string.IsNullOrEmpty(queryDto?.OperationDesc))
        {
            exp = exp.And(x => x.OperationDesc != null && x.OperationDesc.Contains(queryDto.OperationDesc));
        }

        if (queryDto?.StandardMinutes.HasValue == true)
        {
            exp = exp.And(x => x.StandardMinutes == queryDto.StandardMinutes);
        }

        if (!string.IsNullOrEmpty(queryDto?.TimeUnit))
        {
            exp = exp.And(x => x.TimeUnit != null && x.TimeUnit.Contains(queryDto.TimeUnit));
        }

        if (queryDto?.StandardShorts.HasValue == true)
        {
            exp = exp.And(x => x.StandardShorts == queryDto.StandardShorts);
        }

        if (!string.IsNullOrEmpty(queryDto?.PointsUnit))
        {
            exp = exp.And(x => x.PointsUnit != null && x.PointsUnit.Contains(queryDto.PointsUnit));
        }

        if (queryDto?.PointsToMinutesRate.HasValue == true)
        {
            exp = exp.And(x => x.PointsToMinutesRate == queryDto.PointsToMinutesRate);
        }

        if (queryDto?.ConvertedMinutes.HasValue == true)
        {
            exp = exp.And(x => x.ConvertedMinutes == queryDto.ConvertedMinutes);
        }

        if (!string.IsNullOrEmpty(queryDto?.CultureCode))
        {
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(queryDto.CultureCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.ExtField))
        {
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(queryDto.ExtField));
        }

        if (!string.IsNullOrEmpty(queryDto?.Remark))
        {
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark));
        }

        if (queryDto?.ValidFromStart.HasValue == true)
        {
            exp = exp.And(x => x.ValidFrom >= queryDto.ValidFromStart);
        }

        if (queryDto?.ValidFromEnd.HasValue == true)
        {
            exp = exp.And(x => x.ValidFrom <= queryDto.ValidFromEnd);
        }

        if (queryDto?.ValidToStart.HasValue == true)
        {
            exp = exp.And(x => x.ValidTo >= queryDto.ValidToStart);
        }

        if (queryDto?.ValidToEnd.HasValue == true)
        {
            exp = exp.And(x => x.ValidTo <= queryDto.ValidToEnd);
        }

        if (queryDto?.CreatedAtStart.HasValue == true)
        {
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart);
        }

        if (queryDto?.CreatedAtEnd.HasValue == true)
        {
            exp = exp.And(x => x.CreatedAt <= queryDto.CreatedAtEnd);
        }

        return exp.ToExpression();
    }
}
