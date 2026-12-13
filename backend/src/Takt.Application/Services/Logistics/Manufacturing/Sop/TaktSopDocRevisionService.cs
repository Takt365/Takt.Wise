// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocRevisionService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：SOP版本应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Sop;
using Takt.Domain.Entities.Logistics.Manufacturing.Sop;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Sop;

/// <summary>
/// SOP版本应用服务
/// </summary>
public class TaktSopDocRevisionService : TaktServiceBase, ITaktSopDocRevisionService
{
    private readonly ITaktCompanyRepository<TaktSopDocRevision> _sopRevisionRepository;
    private readonly ITaktCompanyRepository<TaktSopDocContent> _sopContentRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="sopRevisionRepository">SOP版本仓储</param>
    /// <param name="sopContentRepository">SopDocContent仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSopDocRevisionService(
        ITaktCompanyRepository<TaktSopDocRevision> sopRevisionRepository,
        ITaktCompanyRepository<TaktSopDocContent> sopContentRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _sopRevisionRepository = sopRevisionRepository;
        _sopContentRepository = sopContentRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取SOP版本列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSopDocRevisionDto>> GetSopRevisionListAsync(TaktSopDocRevisionQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSopDocRevisionDto>.Create(
                new List<TaktSopDocRevisionDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _sopRevisionRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSopDocRevisionDto>.Create(
            data.Adapt<List<TaktSopDocRevisionDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取SOP版本
    /// </summary>
    /// <param name="id">SOP版本ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSopDocRevisionDto?> GetSopRevisionByIdAsync(long id)
    {
        var entity = await _sopRevisionRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktSopDocRevisionDto>();
        await FillSopRevisionDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取SOP版本选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSopRevisionOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _sopRevisionRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.RevisionStatus == 1,
            x => x.Revision ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.Revision,
            DictLabel = e.Revision,
        }).ToList();
    }

    /// <summary>
    /// 创建SOP版本
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSopDocRevisionDto> CreateSopRevisionAsync(TaktSopDocRevisionCreateDto dto)
    {
        var entity = dto.Adapt<TaktSopDocRevision>();
        var isUnique_ix_takt_logistics_manufacturing_sop_doc_revision_unique = await _uniqueValidator.IsUniqueAsync(
            _sopRevisionRepository,
            x => x.SopDocHeaderId == entity.SopDocHeaderId
                && x.Revision == entity.Revision);
        if (!isUnique_ix_takt_logistics_manufacturing_sop_doc_revision_unique)
        {
            throw new TaktBusinessException("SOP版本的SopDocHeaderId、Revision已存在");
        }
        entity = await _sopRevisionRepository.CreateAsync(entity);
                await SaveSopRevisionChildrenAsync(entity, dto);
        return await GetSopRevisionByIdAsync(entity.Id) ?? entity.Adapt<TaktSopDocRevisionDto>();
    }

    /// <summary>
    /// 更新SOP版本
    /// </summary>
    /// <param name="id">SOP版本ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSopDocRevisionDto> UpdateSopRevisionAsync(long id, TaktSopDocRevisionUpdateDto dto)
    {
        var entity = await _sopRevisionRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("SOP版本不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_sop_doc_revision_unique = await _uniqueValidator.IsUniqueAsync(
            _sopRevisionRepository,
            x => x.SopDocHeaderId == entity.SopDocHeaderId
                && x.Revision == entity.Revision,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_sop_doc_revision_unique)
        {
            throw new TaktBusinessException("SOP版本的SopDocHeaderId、Revision已存在");
        }
        await _sopRevisionRepository.UpdateAsync(entity);
                await SaveSopRevisionChildrenAsync(entity, dto);
        return await GetSopRevisionByIdAsync(id) ?? throw new TaktBusinessException("SOP版本不存在");
    }

    /// <summary>
    /// 删除SOP版本
    /// </summary>
    /// <param name="id">SOP版本ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSopRevisionByIdAsync(long id)
    {
        var entity = await _sopRevisionRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("SOP版本不存在或已删除");
        }
        await _sopContentRepository.DeleteAsync(x => x.SopDocRevisionId == entity.Id);
        var deleted = await _sopRevisionRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("SOP版本不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除SOP版本
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSopRevisionBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSopRevisionByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新SOP版本状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSopDocRevisionDto> UpdateSopRevisionStatusAsync(TaktSopRevisionStatusDto dto)
    {
        var entity = await _sopRevisionRepository.GetByIdAsync(dto.SopDocRevisionId);
        if (entity == null)
        {
            throw new TaktBusinessException("SOP版本不存在");
        }
        entity.RevisionStatus = dto.RevisionStatus;
        await _sopRevisionRepository.UpdateAsync(entity);
        return await GetSopRevisionByIdAsync(dto.SopDocRevisionId) ?? throw new TaktBusinessException("SOP版本不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSopRevisionTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktSopDocRevisionTemplateDto>(
            sheetName ?? "SopDocRevisionTpl",
            fileName ?? "SOP版本导入模板.xlsx");
    }

    /// <summary>
    /// 导入SOP版本
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSopRevisionAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSopDocRevisionImportDto>(fileStream, sheetName ?? "SopDocRevisionTpl");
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
                var entity = rows[i].Adapt<TaktSopDocRevision>();
                var importKey = $"{entity.SopDocHeaderId}|{entity.Revision}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（SopDocHeaderId、Revision）");
                }
                var isUnique_ix_takt_logistics_manufacturing_sop_doc_revision_unique = await _uniqueValidator.IsUniqueAsync(
                    _sopRevisionRepository,
                    x => x.SopDocHeaderId == entity.SopDocHeaderId
                        && x.Revision == entity.Revision);
                if (!isUnique_ix_takt_logistics_manufacturing_sop_doc_revision_unique)
                {
                    throw new TaktBusinessException("SOP版本的SopDocHeaderId、Revision已存在");
                }
                await _sopRevisionRepository.CreateAsync(entity);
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
    /// 导出SOP版本
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSopRevisionAsync(TaktSopDocRevisionQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSopDocRevisionQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSopDocRevisionExportDto>(),
                sheetName ?? "SopDocRevision",
                fileName ?? "SOP版本导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _sopRevisionRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSopDocRevisionExportDto>(),
                sheetName ?? "SopDocRevision",
                fileName ?? "SOP版本导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSopDocRevisionExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "SopDocRevision",
            fileName ?? "SOP版本导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 填充SOP版本详情（加载 OneToMany 子表：SOP多语言正文）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillSopRevisionDetailsAsync(TaktSopDocRevisionDto dto, TaktSopDocRevision entity)
    {
        if (dto == null)
        {
            return;
        }
        // SOP多语言正文 → dto.Contents
        var contents = await _sopContentRepository.GetListAsync(x => x.SopDocRevisionId == entity.Id);
        dto.Contents = contents.Adapt<List<TaktSopDocContentDto>>();
    }

    /// <summary>
    /// 保存SOP版本子表级联（SOP多语言正文；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveSopRevisionChildrenAsync(TaktSopDocRevision entity, TaktSopDocRevisionCreateDto dto)
    {
        // SOP多语言正文（Contents）
        List<TaktSopDocContentUpdateDto>? contentsForSave;
        if (dto is TaktSopDocRevisionUpdateDto updateDtoForContents && updateDtoForContents.Contents != null)
        {
            contentsForSave = updateDtoForContents.Contents;
        }
        else if (dto.Contents != null)
        {
            contentsForSave = dto.Contents.Adapt<List<TaktSopDocContentUpdateDto>>();
        }
        else
        {
            contentsForSave = null;
        }
        if (contentsForSave is not { Count: > 0 })
        {
            await _sopContentRepository.DeleteAsync(x => x.SopDocRevisionId == entity.Id);
        }
        else
        {
            var existingList = await _sopContentRepository.GetListAsync(x => x.SopDocRevisionId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktSopDocContent>();
            for (var i = 0; i < contentsForSave.Count; i++)
            {
                var childDto = contentsForSave[i];
                childDto.SopDocRevisionId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                if (childDto.SopDocContentId > 0)
                {
                    if (!existingById.TryGetValue(childDto.SopDocContentId, out var target))
                    {
                        throw new TaktBusinessException("SOP多语言正文不存在（SopDocContentId={childDto.SopDocContentId}）");
                    }
                    if (target.SopDocRevisionId != entity.Id)
                    {
                        throw new TaktBusinessException("SOP多语言正文不属于当前主表（SopDocContentId={childDto.SopDocContentId}）");
                    }
                    submittedIds.Add(childDto.SopDocContentId);
                    childDto.Adapt(target);
                    target.Id = childDto.SopDocContentId;
                    target.SopDocRevisionId = entity.Id;
                    await _sopContentRepository.UpdateAsync(target);
                }
                else
                {
                    var child = childDto.Adapt<TaktSopDocContent>();
                    child.Id = 0;
                    child.SopDocRevisionId = entity.Id;
                    toCreate.Add(child);
                }
            }
            foreach (var removed in existingList.Where(x => !submittedIds.Contains(x.Id)))
            {
                await _sopContentRepository.DeleteAsync(removed.Id);
            }
            if (toCreate.Count > 0)
            {
                await _sopContentRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建SOP版本查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSopDocRevision, bool>> QueryExpression(TaktSopDocRevisionQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSopDocRevision>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.Revision != null && x.Revision.Contains(keywords))
                || (x.FileUrl != null && x.FileUrl.Contains(keywords))
                || (x.ChangeDesc != null && x.ChangeDesc.Contains(keywords))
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

        if (queryDto?.SopDocHeaderId.HasValue == true)
        {
            var sopDocHeaderId = queryDto.SopDocHeaderId.Value;
            exp = exp.And(x => x.SopDocHeaderId == sopDocHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Revision))
        {
            var revision = queryDto.Revision;
            exp = exp.And(x => x.Revision != null && x.Revision.Contains(revision));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.FileUrl))
        {
            var fileUrl = queryDto.FileUrl;
            exp = exp.And(x => x.FileUrl != null && x.FileUrl.Contains(fileUrl));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ChangeDesc))
        {
            var changeDesc = queryDto.ChangeDesc;
            exp = exp.And(x => x.ChangeDesc != null && x.ChangeDesc.Contains(changeDesc));
        }

        if (queryDto?.EcnId.HasValue == true)
        {
            var ecnId = queryDto.EcnId.Value;
            exp = exp.And(x => x.EcnId == ecnId);
        }

        if (queryDto?.IsLocked.HasValue == true)
        {
            var isLocked = queryDto.IsLocked.Value;
            exp = exp.And(x => x.IsLocked == isLocked);
        }

        if (queryDto?.ForceLeaderAck.HasValue == true)
        {
            var forceLeaderAck = queryDto.ForceLeaderAck.Value;
            exp = exp.And(x => x.ForceLeaderAck == forceLeaderAck);
        }

        if (queryDto?.RevisionStatus.HasValue == true)
        {
            var revisionStatus = queryDto.RevisionStatus.Value;
            exp = exp.And(x => x.RevisionStatus == revisionStatus);
        }

        if (queryDto?.EffectiveRule.HasValue == true)
        {
            var effectiveRule = queryDto.EffectiveRule.Value;
            exp = exp.And(x => x.EffectiveRule == effectiveRule);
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
    private static bool HasAnyListQueryFilter(TaktSopDocRevisionQueryDto? queryDto)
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
        if (queryDto.SopDocHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Revision))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.FileUrl))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ChangeDesc))
        {
            return true;
        }
        if (queryDto.EcnId.HasValue)
        {
            return true;
        }
        if (queryDto.IsLocked.HasValue)
        {
            return true;
        }
        if (queryDto.ForceLeaderAck.HasValue)
        {
            return true;
        }
        if (queryDto.RevisionStatus.HasValue)
        {
            return true;
        }
        if (queryDto.EffectiveRule.HasValue)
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
