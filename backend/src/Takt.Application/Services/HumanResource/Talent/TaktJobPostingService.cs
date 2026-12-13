// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.HumanResource.Talent
// 文件名称：TaktJobPostingService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：职位发布应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.HumanResource.Talent;
using Takt.Domain.Entities.HumanResource.Talent;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.HumanResource.Talent;

/// <summary>
/// 职位发布应用服务
/// </summary>
public class TaktJobPostingService : TaktServiceBase, ITaktJobPostingService
{
    private readonly ITaktCompanyRepository<TaktJobPosting> _jobPostingRepository;
    private readonly ITaktApprovalRepository<TaktTalentHiring> _talentHiringRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="jobPostingRepository">职位发布仓储</param>
    /// <param name="talentHiringRepository">TalentHiring仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktJobPostingService(
        ITaktCompanyRepository<TaktJobPosting> jobPostingRepository,
        ITaktApprovalRepository<TaktTalentHiring> talentHiringRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _jobPostingRepository = jobPostingRepository;
        _talentHiringRepository = talentHiringRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取职位发布列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktJobPostingDto>> GetJobPostingListAsync(TaktJobPostingQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktJobPostingDto>.Create(
                new List<TaktJobPostingDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _jobPostingRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktJobPostingDto>.Create(
            data.Adapt<List<TaktJobPostingDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取职位发布
    /// </summary>
    /// <param name="id">职位发布ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktJobPostingDto?> GetJobPostingByIdAsync(long id)
    {
        var entity = await _jobPostingRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktJobPostingDto>();
        await FillJobPostingDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取职位发布选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetJobPostingOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _jobPostingRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.PostingStatus == 1,
            x => x.PostingCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.PostingCode,
            DictLabel = e.PostingCode,
        }).ToList();
    }

    /// <summary>
    /// 创建职位发布
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktJobPostingDto> CreateJobPostingAsync(TaktJobPostingCreateDto dto)
    {
        var entity = dto.Adapt<TaktJobPosting>();
        var isUnique_ix_job_posting_code_unique = await _uniqueValidator.IsUniqueAsync(
            _jobPostingRepository,
            x => x.PostingCode == entity.PostingCode);
        if (!isUnique_ix_job_posting_code_unique)
        {
            throw new TaktBusinessException("职位发布的PostingCode已存在");
        }
        entity = await _jobPostingRepository.CreateAsync(entity);
                await SaveJobPostingChildrenAsync(entity, dto);
        return await GetJobPostingByIdAsync(entity.Id) ?? entity.Adapt<TaktJobPostingDto>();
    }

    /// <summary>
    /// 更新职位发布
    /// </summary>
    /// <param name="id">职位发布ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktJobPostingDto> UpdateJobPostingAsync(long id, TaktJobPostingUpdateDto dto)
    {
        var entity = await _jobPostingRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("职位发布不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_job_posting_code_unique = await _uniqueValidator.IsUniqueAsync(
            _jobPostingRepository,
            x => x.PostingCode == entity.PostingCode,
            id);
        if (!isUnique_ix_job_posting_code_unique)
        {
            throw new TaktBusinessException("职位发布的PostingCode已存在");
        }
        await _jobPostingRepository.UpdateAsync(entity);
                await SaveJobPostingChildrenAsync(entity, dto);
        return await GetJobPostingByIdAsync(id) ?? throw new TaktBusinessException("职位发布不存在");
    }

    /// <summary>
    /// 删除职位发布
    /// </summary>
    /// <param name="id">职位发布ID</param>
    /// <returns>任务</returns>
    public async Task DeleteJobPostingByIdAsync(long id)
    {
        var entity = await _jobPostingRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("职位发布不存在或已删除");
        }
        await _talentHiringRepository.DeleteAsync(x => x.JobPostingId == entity.Id);
        var deleted = await _jobPostingRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("职位发布不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除职位发布
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteJobPostingBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteJobPostingByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新职位发布状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktJobPostingDto> UpdateJobPostingStatusAsync(TaktJobPostingStatusDto dto)
    {
        var entity = await _jobPostingRepository.GetByIdAsync(dto.JobPostingId);
        if (entity == null)
        {
            throw new TaktBusinessException("职位发布不存在");
        }
        entity.PostingStatus = dto.PostingStatus;
        await _jobPostingRepository.UpdateAsync(entity);
        return await GetJobPostingByIdAsync(dto.JobPostingId) ?? throw new TaktBusinessException("职位发布不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetJobPostingTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktJobPostingTemplateDto>(
            sheetName ?? "JobPostingTpl",
            fileName ?? "职位发布导入模板.xlsx");
    }

    /// <summary>
    /// 导入职位发布
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportJobPostingAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktJobPostingImportDto>(fileStream, sheetName ?? "JobPostingTpl");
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
                var entity = rows[i].Adapt<TaktJobPosting>();
                var importKey = $"{entity.PostingCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PostingCode）");
                }
                var isUnique_ix_job_posting_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _jobPostingRepository,
                    x => x.PostingCode == entity.PostingCode);
                if (!isUnique_ix_job_posting_code_unique)
                {
                    throw new TaktBusinessException("职位发布的PostingCode已存在");
                }
                await _jobPostingRepository.CreateAsync(entity);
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
    /// 导出职位发布
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportJobPostingAsync(TaktJobPostingQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktJobPostingQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktJobPostingExportDto>(),
                sheetName ?? "JobPosting",
                fileName ?? "职位发布导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _jobPostingRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktJobPostingExportDto>(),
                sheetName ?? "JobPosting",
                fileName ?? "职位发布导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktJobPostingExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "JobPosting",
            fileName ?? "职位发布导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 填充职位发布详情（加载 OneToMany 子表：正式录用）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillJobPostingDetailsAsync(TaktJobPostingDto dto, TaktJobPosting entity)
    {
        if (dto == null)
        {
            return;
        }
        // 正式录用 → dto.TalentHirings
        var talentHirings = await _talentHiringRepository.GetListAsync(x => x.JobPostingId == entity.Id);
        dto.TalentHirings = talentHirings.Adapt<List<TaktTalentHiringDto>>();
    }

    /// <summary>
    /// 保存职位发布子表级联（正式录用；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveJobPostingChildrenAsync(TaktJobPosting entity, TaktJobPostingCreateDto dto)
    {
        // 正式录用（TalentHirings）
        List<TaktTalentHiringUpdateDto>? talentHiringsForSave;
        if (dto is TaktJobPostingUpdateDto updateDtoForTalentHirings && updateDtoForTalentHirings.TalentHirings != null)
        {
            talentHiringsForSave = updateDtoForTalentHirings.TalentHirings;
        }
        else if (dto.TalentHirings != null)
        {
            talentHiringsForSave = dto.TalentHirings.Adapt<List<TaktTalentHiringUpdateDto>>();
        }
        else
        {
            talentHiringsForSave = null;
        }
        if (talentHiringsForSave is not { Count: > 0 })
        {
            await _talentHiringRepository.DeleteAsync(x => x.JobPostingId == entity.Id);
        }
        else
        {
            var existingList = await _talentHiringRepository.GetListAsync(x => x.JobPostingId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktTalentHiring>();
            for (var i = 0; i < talentHiringsForSave.Count; i++)
            {
                var childDto = talentHiringsForSave[i];
                childDto.JobPostingId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.Reason = entity.Reason;
                if (childDto.TalentHiringId > 0)
                {
                    if (!existingById.TryGetValue(childDto.TalentHiringId, out var target))
                    {
                        throw new TaktBusinessException("正式录用不存在（TalentHiringId={childDto.TalentHiringId}）");
                    }
                    if (target.JobPostingId != entity.Id)
                    {
                        throw new TaktBusinessException("正式录用不属于当前主表（TalentHiringId={childDto.TalentHiringId}）");
                    }
                    submittedIds.Add(childDto.TalentHiringId);
                    childDto.Adapt(target);
                    target.Id = childDto.TalentHiringId;
                    target.JobPostingId = entity.Id;
                    await _talentHiringRepository.UpdateAsync(target);
                }
                else
                {
                    var child = childDto.Adapt<TaktTalentHiring>();
                    child.Id = 0;
                    child.JobPostingId = entity.Id;
                    toCreate.Add(child);
                }
            }
            foreach (var removed in existingList.Where(x => !submittedIds.Contains(x.Id)))
            {
                await _talentHiringRepository.DeleteAsync(removed.Id);
            }
            if (toCreate.Count > 0)
            {
                await _talentHiringRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建职位发布查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktJobPosting, bool>> QueryExpression(TaktJobPostingQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktJobPosting>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PostingCode != null && x.PostingCode.Contains(keywords))
                || (x.JobPostingTitle != null && x.JobPostingTitle.Contains(keywords))
                || (x.Reason != null && x.Reason.Contains(keywords))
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

        if (queryDto?.StaffingRequisitionId.HasValue == true)
        {
            var staffingRequisitionId = queryDto.StaffingRequisitionId.Value;
            exp = exp.And(x => x.StaffingRequisitionId == staffingRequisitionId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PostingCode))
        {
            var postingCode = queryDto.PostingCode;
            exp = exp.And(x => x.PostingCode != null && x.PostingCode.Contains(postingCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.JobPostingTitle))
        {
            var jobPostingTitle = queryDto.JobPostingTitle;
            exp = exp.And(x => x.JobPostingTitle != null && x.JobPostingTitle.Contains(jobPostingTitle));
        }

        if (queryDto?.PublishChannel.HasValue == true)
        {
            var publishChannel = queryDto.PublishChannel.Value;
            exp = exp.And(x => x.PublishChannel == publishChannel);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Reason))
        {
            var reason = queryDto.Reason;
            exp = exp.And(x => x.Reason != null && x.Reason.Contains(reason));
        }

        if (queryDto?.PostingStatus.HasValue == true)
        {
            var postingStatus = queryDto.PostingStatus.Value;
            exp = exp.And(x => x.PostingStatus == postingStatus);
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

        if (queryDto?.PublishDateStart.HasValue == true)
        {
            var publishDateStart = queryDto.PublishDateStart.Value;
            exp = exp.And(x => x.PublishDate >= publishDateStart);
        }

        if (queryDto?.PublishDateEnd.HasValue == true)
        {
            var publishDateEnd = queryDto.PublishDateEnd.Value;
            exp = exp.And(x => x.PublishDate <= publishDateEnd);
        }

        if (queryDto?.OpenDateStart.HasValue == true)
        {
            var openDateStart = queryDto.OpenDateStart.Value;
            exp = exp.And(x => x.OpenDate >= openDateStart);
        }

        if (queryDto?.OpenDateEnd.HasValue == true)
        {
            var openDateEnd = queryDto.OpenDateEnd.Value;
            exp = exp.And(x => x.OpenDate <= openDateEnd);
        }

        if (queryDto?.CloseDateStart.HasValue == true)
        {
            var closeDateStart = queryDto.CloseDateStart.Value;
            exp = exp.And(x => x.CloseDate >= closeDateStart);
        }

        if (queryDto?.CloseDateEnd.HasValue == true)
        {
            var closeDateEnd = queryDto.CloseDateEnd.Value;
            exp = exp.And(x => x.CloseDate <= closeDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktJobPostingQueryDto? queryDto)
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
        if (queryDto.StaffingRequisitionId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PostingCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.JobPostingTitle))
        {
            return true;
        }
        if (queryDto.PublishChannel.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Reason))
        {
            return true;
        }
        if (queryDto.PostingStatus.HasValue)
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
        if (queryDto.PublishDateStart.HasValue || queryDto.PublishDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.OpenDateStart.HasValue || queryDto.OpenDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CloseDateStart.HasValue || queryDto.CloseDateEnd.HasValue)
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
