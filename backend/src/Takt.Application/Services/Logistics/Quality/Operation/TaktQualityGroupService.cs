// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation
// 文件名称：TaktQualityGroupService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：质量组主数据应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Quality.Operation;
using Takt.Domain.Entities.Logistics.Quality.Operation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Quality.Operation;

/// <summary>
/// 质量组主数据应用服务
/// </summary>
public class TaktQualityGroupService : TaktServiceBase, ITaktQualityGroupService
{
    private readonly ITaktCompanyRepository<TaktQualityGroup> _qualityGroupRepository;
    private readonly ITaktSortOrderGenerator _sortOrderGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="qualityGroupRepository">质量组主数据仓储</param>
    /// <param name="sortOrderGenerator">排序号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktQualityGroupService(
        ITaktCompanyRepository<TaktQualityGroup> qualityGroupRepository,
        ITaktSortOrderGenerator sortOrderGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _qualityGroupRepository = qualityGroupRepository;
        _sortOrderGenerator = sortOrderGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取质量组主数据列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktQualityGroupDto>> GetQualityGroupListAsync(TaktQualityGroupQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktQualityGroupDto>.Create(
                new List<TaktQualityGroupDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _qualityGroupRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktQualityGroupDto>.Create(
            data.Adapt<List<TaktQualityGroupDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取质量组主数据
    /// </summary>
    /// <param name="id">质量组主数据ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktQualityGroupDto?> GetQualityGroupByIdAsync(long id)
    {
        var entity = await _qualityGroupRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktQualityGroupDto>();
    }

    /// <summary>
    /// 获取质量组主数据选项列表
    /// </summary>
    /// <param name="qualityGroupCategory">质量组类别（字典 logistics_quality_group_category；为空则返回全部启用组）</param>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetQualityGroupOptionsAsync(string? plantCode = null, string? keyword = null, int? qualityGroupCategory = null)
    {
        EnsureThreeLayerContext();
        var list = await _qualityGroupRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.GroupStatus == 1
                && (!qualityGroupCategory.HasValue || x.QualityGroupCategory == qualityGroupCategory.Value),
            x => x.SortOrder,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.QualityGroupCode,
            DictLabel = string.IsNullOrWhiteSpace(e.QualityGroupName) ? e.QualityGroupCode : e.QualityGroupName,
            ExtLabel = e.QualityGroupCode,
            SortOrder = e.SortOrder,
        }).ToList();
    }

    /// <summary>
    /// 创建质量组主数据
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktQualityGroupDto> CreateQualityGroupAsync(TaktQualityGroupCreateDto dto)
    {
        var entity = dto.Adapt<TaktQualityGroup>();
        entity.IsBuiltIn = 0;
        var isUnique_ix_takt_logistics_quality_operation_quality_group_unique = await _uniqueValidator.IsUniqueAsync(
            _qualityGroupRepository,
            x => x.PlantCode == entity.PlantCode
                && x.QualityGroupCategory == entity.QualityGroupCategory
                && x.QualityGroupCode == entity.QualityGroupCode);
        if (!isUnique_ix_takt_logistics_quality_operation_quality_group_unique)
        {
            throw new TaktBusinessException("质量组主数据的PlantCode、QualityGroupCategory、QualityGroupCode已存在");
        }
        if (entity.SortOrder <= 0)
        {
            var maxSort = await _qualityGroupRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.SortOrder);
            entity.SortOrder = _sortOrderGenerator.GenerateNext(maxSort);
        }
        entity = await _qualityGroupRepository.CreateAsync(entity);
        return await GetQualityGroupByIdAsync(entity.Id) ?? entity.Adapt<TaktQualityGroupDto>();
    }

    /// <summary>
    /// 更新质量组主数据
    /// </summary>
    /// <param name="id">质量组主数据ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktQualityGroupDto> UpdateQualityGroupAsync(long id, TaktQualityGroupUpdateDto dto)
    {
        var entity = await _qualityGroupRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("质量组主数据不存在");
        }
        var originalIsBuiltIn = entity.IsBuiltIn;
        dto.Adapt(entity);
        entity.IsBuiltIn = originalIsBuiltIn;
        var isUnique_ix_takt_logistics_quality_operation_quality_group_unique = await _uniqueValidator.IsUniqueAsync(
            _qualityGroupRepository,
            x => x.PlantCode == entity.PlantCode
                && x.QualityGroupCategory == entity.QualityGroupCategory
                && x.QualityGroupCode == entity.QualityGroupCode,
            id);
        if (!isUnique_ix_takt_logistics_quality_operation_quality_group_unique)
        {
            throw new TaktBusinessException("质量组主数据的PlantCode、QualityGroupCategory、QualityGroupCode已存在");
        }
        await _qualityGroupRepository.UpdateAsync(entity);
        return await GetQualityGroupByIdAsync(id) ?? throw new TaktBusinessException("质量组主数据不存在");
    }

    /// <summary>
    /// 删除质量组主数据
    /// </summary>
    /// <param name="id">质量组主数据ID</param>
    /// <returns>任务</returns>
    public async Task DeleteQualityGroupByIdAsync(long id)
    {
        var entity = await _qualityGroupRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("质量组主数据不存在或已删除");
        }
        if (entity.IsBuiltIn == 1)
        {
            throw new TaktBusinessException("内置质量组主数据不允许删除");
        }
        var deleted = await _qualityGroupRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("质量组主数据不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除质量组主数据
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteQualityGroupBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        if (await _qualityGroupRepository.ExistsAsync(x => idList.Contains(x.Id) && x.IsBuiltIn == 1))
        {
            throw new TaktBusinessException("内置质量组主数据不允许删除");
        }
        foreach (var id in idList)
        {
            await DeleteQualityGroupByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新质量组主数据状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktQualityGroupDto> UpdateQualityGroupStatusAsync(TaktQualityGroupStatusDto dto)
    {
        var entity = await _qualityGroupRepository.GetByIdAsync(dto.QualityGroupId);
        if (entity == null)
        {
            throw new TaktBusinessException("质量组主数据不存在");
        }
        if (entity.IsBuiltIn == 1 && dto.GroupStatus != 1)
        {
            throw new TaktBusinessException("不允许禁用内置质量组主数据");
        }
        entity.GroupStatus = dto.GroupStatus;
        await _qualityGroupRepository.UpdateAsync(entity);
        return await GetQualityGroupByIdAsync(dto.QualityGroupId) ?? throw new TaktBusinessException("质量组主数据不存在");
    }

    /// <summary>
    /// 更新质量组主数据排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktQualityGroupDto> UpdateQualityGroupSortAsync(TaktQualityGroupSortDto dto)
    {
        var entity = await _qualityGroupRepository.GetByIdAsync(dto.QualityGroupId);
        if (entity == null)
        {
            throw new TaktBusinessException("质量组主数据不存在");
        }
        entity.SortOrder = dto.SortOrder;
        await _qualityGroupRepository.UpdateAsync(entity);
        return await GetQualityGroupByIdAsync(dto.QualityGroupId) ?? throw new TaktBusinessException("质量组主数据不存在");
    }

    /// <summary>
    /// 更新质量组主数据内置
    /// </summary>
    /// <param name="dto">内置 DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktQualityGroupDto> UpdateQualityGroupBuiltInAsync(TaktQualityGroupBuiltInDto dto)
    {
        var entity = await _qualityGroupRepository.GetByIdAsync(dto.QualityGroupId);
        if (entity == null)
        {
            throw new TaktBusinessException("质量组主数据不存在");
        }
        if (dto.IsBuiltIn is not 0 and not 1)
        {
            throw new TaktBusinessException("内置必须为字典 sys_yes_no 合法值（0=否，1=是）");
        }
        if (entity.IsBuiltIn == 1 && dto.IsBuiltIn != 1)
        {
            throw new TaktBusinessException("不允许取消内置质量组主数据标识");
        }
        entity.IsBuiltIn = dto.IsBuiltIn;
        await _qualityGroupRepository.UpdateAsync(entity);
        return await GetQualityGroupByIdAsync(dto.QualityGroupId) ?? throw new TaktBusinessException("质量组主数据不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetQualityGroupTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktQualityGroupTemplateDto>(
            sheetName ?? "QualityGroupTpl",
            fileName ?? "质量组主数据导入模板.xlsx");
    }

    /// <summary>
    /// 导入质量组主数据
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportQualityGroupAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktQualityGroupImportDto>(fileStream, sheetName ?? "QualityGroupTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        var importSeenKeys = new HashSet<string>(StringComparer.Ordinal);
        var importSortMax = await _qualityGroupRepository.GetMaxIntAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.SortOrder);
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktQualityGroup>();
                entity.IsBuiltIn = 0;
                var importKey = $"{entity.PlantCode}|{entity.QualityGroupCategory}|{entity.QualityGroupCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、QualityGroupCategory、QualityGroupCode）");
                }
                var isUnique_ix_takt_logistics_quality_operation_quality_group_unique = await _uniqueValidator.IsUniqueAsync(
                    _qualityGroupRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.QualityGroupCategory == entity.QualityGroupCategory
                        && x.QualityGroupCode == entity.QualityGroupCode);
                if (!isUnique_ix_takt_logistics_quality_operation_quality_group_unique)
                {
                    throw new TaktBusinessException("质量组主数据的PlantCode、QualityGroupCategory、QualityGroupCode已存在");
                }
                if (entity.SortOrder <= 0)
                {
                    entity.SortOrder = _sortOrderGenerator.GenerateNext(importSortMax);
                    importSortMax = entity.SortOrder;
                }
                await _qualityGroupRepository.CreateAsync(entity);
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
    /// 导出质量组主数据
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportQualityGroupAsync(TaktQualityGroupQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktQualityGroupQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktQualityGroupExportDto>(),
                sheetName ?? "QualityGroup",
                fileName ?? "质量组主数据导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _qualityGroupRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktQualityGroupExportDto>(),
                sheetName ?? "QualityGroup",
                fileName ?? "质量组主数据导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktQualityGroupExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "QualityGroup",
            fileName ?? "质量组主数据导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建质量组主数据查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktQualityGroup, bool>> QueryExpression(TaktQualityGroupQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktQualityGroup>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.QualityGroupCode != null && x.QualityGroupCode.Contains(keywords))
                || (x.QualityGroupName != null && x.QualityGroupName.Contains(keywords))
                || (x.QualityGroupDescription != null && x.QualityGroupDescription.Contains(keywords))
                || (x.ContactPhone != null && x.ContactPhone.Contains(keywords))
                || (x.ContactEmail != null && x.ContactEmail.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.QualityGroupCode))
        {
            var qualityGroupCode = queryDto.QualityGroupCode;
            exp = exp.And(x => x.QualityGroupCode != null && x.QualityGroupCode.Contains(qualityGroupCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.QualityGroupName))
        {
            var qualityGroupName = queryDto.QualityGroupName;
            exp = exp.And(x => x.QualityGroupName != null && x.QualityGroupName.Contains(qualityGroupName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.QualityGroupDescription))
        {
            var qualityGroupDescription = queryDto.QualityGroupDescription;
            exp = exp.And(x => x.QualityGroupDescription != null && x.QualityGroupDescription.Contains(qualityGroupDescription));
        }

        if (queryDto?.QualityGroupCategory.HasValue == true)
        {
            var qualityGroupCategory = queryDto.QualityGroupCategory.Value;
            exp = exp.And(x => x.QualityGroupCategory == qualityGroupCategory);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ContactPhone))
        {
            var contactPhone = queryDto.ContactPhone;
            exp = exp.And(x => x.ContactPhone != null && x.ContactPhone.Contains(contactPhone));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ContactEmail))
        {
            var contactEmail = queryDto.ContactEmail;
            exp = exp.And(x => x.ContactEmail != null && x.ContactEmail.Contains(contactEmail));
        }

        if (queryDto?.IsBuiltIn.HasValue == true)
        {
            var isBuiltIn = queryDto.IsBuiltIn.Value;
            exp = exp.And(x => x.IsBuiltIn == isBuiltIn);
        }

        if (queryDto?.SortOrder.HasValue == true)
        {
            var sortOrder = queryDto.SortOrder.Value;
            exp = exp.And(x => x.SortOrder == sortOrder);
        }

        if (queryDto?.GroupStatus.HasValue == true)
        {
            var groupStatus = queryDto.GroupStatus.Value;
            exp = exp.And(x => x.GroupStatus == groupStatus);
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
    private static bool HasAnyListQueryFilter(TaktQualityGroupQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.QualityGroupCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.QualityGroupName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.QualityGroupDescription))
        {
            return true;
        }
        if (queryDto.QualityGroupCategory.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ContactPhone))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ContactEmail))
        {
            return true;
        }
        if (queryDto.IsBuiltIn.HasValue)
        {
            return true;
        }
        if (queryDto.SortOrder.HasValue)
        {
            return true;
        }
        if (queryDto.GroupStatus.HasValue)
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
