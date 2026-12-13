// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.DocumentCenter
// 文件名称：TaktDocumentRevisionService.cs
// 创建时间：2026-11-09
// 创建人：Takt365(Cursor AI)
// 功能描述：文管文档修订历史应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Routine.DocumentCenter;
using Takt.Domain.Entities.Routine.DocumentCenter;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Routine.DocumentCenter;

/// <summary>
/// 文管文档修订历史应用服务
/// </summary>
public class TaktDocumentRevisionService : TaktServiceBase, ITaktDocumentRevisionService
{
    private readonly ITaktCompanyRepository<TaktDocumentRevision> _documentRevisionRepository;
    private readonly ITaktApprovalRepository<TaktDocumentHeader> _documentHeaderRepository;
    private readonly ITaktCompanyRepository<TaktDocumentVersion> _documentVersionRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="documentRevisionRepository">文管文档修订历史仓储</param>
    /// <param name="documentHeaderRepository">文管中心仓储</param>
    /// <param name="documentVersionRepository">文管文档版本仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktDocumentRevisionService(
        ITaktCompanyRepository<TaktDocumentRevision> documentRevisionRepository,
        ITaktApprovalRepository<TaktDocumentHeader> documentHeaderRepository,
        ITaktCompanyRepository<TaktDocumentVersion> documentVersionRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _documentRevisionRepository = documentRevisionRepository;
        _documentHeaderRepository = documentHeaderRepository;
        _documentVersionRepository = documentVersionRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取文管文档修订历史列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktDocumentRevisionDto>> GetDocumentRevisionListAsync(TaktDocumentRevisionQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktDocumentRevisionDto>.Create(
                new List<TaktDocumentRevisionDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _documentRevisionRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktDocumentRevisionDto>.Create(
            data.Adapt<List<TaktDocumentRevisionDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取文管文档修订历史
    /// </summary>
    /// <param name="id">文管文档修订历史ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktDocumentRevisionDto?> GetDocumentRevisionByIdAsync(long id)
    {
        var entity = await _documentRevisionRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktDocumentRevisionDto>();
    }

    /// <summary>
    /// 获取文管文档修订历史选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetDocumentRevisionOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktDocumentRevision>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.RevisionNote != null && x.RevisionNote.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _documentRevisionRepository.GetListAsync(
            predicate,
            x => x.RevisionNote ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.RevisionNote ?? string.Empty,
            DictLabel = e.RevisionNote ?? string.Empty,
        }).ToList();
    }

    /// <summary>
    /// 创建文管文档修订历史
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktDocumentRevisionDto> CreateDocumentRevisionAsync(TaktDocumentRevisionCreateDto dto)
    {
        var entity = dto.Adapt<TaktDocumentRevision>();
        await StampDocumentRevisionDocumentHeaderAsync(entity, dto);
        await StampDocumentRevisionDocumentVersionAsync(entity, dto);
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _documentRevisionRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.DocumentHeaderId == entity.DocumentHeaderId,
                x => x.LineNumber);
            var businessCode = entity.DocumentHeaderId.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _documentRevisionRepository.CreateAsync(entity);
        return await GetDocumentRevisionByIdAsync(entity.Id) ?? entity.Adapt<TaktDocumentRevisionDto>();
    }

    /// <summary>
    /// 更新文管文档修订历史
    /// </summary>
    /// <param name="id">文管文档修订历史ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktDocumentRevisionDto> UpdateDocumentRevisionAsync(long id, TaktDocumentRevisionUpdateDto dto)
    {
        var entity = await _documentRevisionRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("文管文档修订历史不存在");
        }
        dto.Adapt(entity);
        await StampDocumentRevisionDocumentHeaderAsync(entity, dto);
        await StampDocumentRevisionDocumentVersionAsync(entity, dto);
        await _documentRevisionRepository.UpdateAsync(entity);
        return await GetDocumentRevisionByIdAsync(id) ?? throw new TaktBusinessException("文管文档修订历史不存在");
    }

    /// <summary>
    /// 删除文管文档修订历史
    /// </summary>
    /// <param name="id">文管文档修订历史ID</param>
    /// <returns>任务</returns>
    public async Task DeleteDocumentRevisionByIdAsync(long id)
    {
        var deleted = await _documentRevisionRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("文管文档修订历史不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除文管文档修订历史
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteDocumentRevisionBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteDocumentRevisionByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetDocumentRevisionTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktDocumentRevisionTemplateDto>(
            sheetName ?? "DocumentRevisionTpl",
            fileName ?? "文管文档修订历史导入模板.xlsx");
    }

    /// <summary>
    /// 导入文管文档修订历史
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportDocumentRevisionAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktDocumentRevisionImportDto>(fileStream, sheetName ?? "DocumentRevisionTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktDocumentRevision>();
                var importDto = rows[i].Adapt<TaktDocumentRevisionCreateDto>();
                await StampDocumentRevisionDocumentHeaderAsync(entity, importDto);
                await StampDocumentRevisionDocumentVersionAsync(entity, importDto);
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _documentRevisionRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.DocumentHeaderId == entity.DocumentHeaderId,
                        x => x.LineNumber);
                    var businessCode = entity.DocumentHeaderId.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _documentRevisionRepository.CreateAsync(entity);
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
    /// 导出文管文档修订历史
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportDocumentRevisionAsync(TaktDocumentRevisionQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktDocumentRevisionQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktDocumentRevisionExportDto>(),
                sheetName ?? "DocumentRevision",
                fileName ?? "文管文档修订历史导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _documentRevisionRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktDocumentRevisionExportDto>(),
                sheetName ?? "DocumentRevision",
                fileName ?? "文管文档修订历史导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktDocumentRevisionExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "DocumentRevision",
            fileName ?? "文管文档修订历史导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步文管文档修订历史主表外键（ManyToOne → 文管中心）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampDocumentRevisionDocumentHeaderAsync(TaktDocumentRevision entity, TaktDocumentRevisionCreateDto dto)
    {
        if (dto.DocumentHeaderId <= 0)
        {
            return;
        }
        var master = await _documentHeaderRepository.GetByIdAsync(dto.DocumentHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("文管中心不存在");
        }
        entity.DocumentHeaderId = master.Id;
        if (string.IsNullOrEmpty(entity.TenantCode))
        {
            entity.TenantCode = master.TenantCode;
        }
        if (string.IsNullOrEmpty(entity.CompanyCode))
        {
            entity.CompanyCode = master.CompanyCode;
        }
        if (string.IsNullOrEmpty(entity.CultureCode))
        {
            entity.CultureCode = master.CultureCode;
        }
        if (string.IsNullOrEmpty(entity.PlantCode))
        {
            entity.PlantCode = master.PlantCode;
        }
    }

    /// <summary>
    /// 同步文管文档修订历史主表外键（ManyToOne → 文管文档版本）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampDocumentRevisionDocumentVersionAsync(TaktDocumentRevision entity, TaktDocumentRevisionCreateDto dto)
    {
        if (dto.DocumentVersionId is not > 0)
        {
            return;
        }
        var master = await _documentVersionRepository.GetByIdAsync(dto.DocumentVersionId.Value);
        if (master == null)
        {
            throw new TaktBusinessException("文管文档版本不存在");
        }
        entity.DocumentVersionId = master.Id;
        if (string.IsNullOrEmpty(entity.TenantCode))
        {
            entity.TenantCode = master.TenantCode;
        }
        if (string.IsNullOrEmpty(entity.CompanyCode))
        {
            entity.CompanyCode = master.CompanyCode;
        }
        if (string.IsNullOrEmpty(entity.CultureCode))
        {
            entity.CultureCode = master.CultureCode;
        }
        if (string.IsNullOrEmpty(entity.PlantCode))
        {
            entity.PlantCode = master.PlantCode;
        }
        if (string.IsNullOrEmpty(entity.RevisedByName))
        {
            entity.RevisedByName = master.RevisedByName ?? string.Empty;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建文管文档修订历史查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktDocumentRevision, bool>> QueryExpression(TaktDocumentRevisionQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktDocumentRevision>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.RevisionNote != null && x.RevisionNote.Contains(keywords))
                || (x.ChangeSummary != null && x.ChangeSummary.Contains(keywords))
                || (x.RevisedByName != null && x.RevisedByName.Contains(keywords))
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

        if (queryDto?.DocumentHeaderId.HasValue == true)
        {
            var documentHeaderId = queryDto.DocumentHeaderId.Value;
            exp = exp.And(x => x.DocumentHeaderId == documentHeaderId);
        }

        if (queryDto?.DocumentVersionId.HasValue == true)
        {
            var documentVersionId = queryDto.DocumentVersionId.Value;
            exp = exp.And(x => x.DocumentVersionId == documentVersionId);
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (queryDto?.RevisionAction.HasValue == true)
        {
            var revisionAction = queryDto.RevisionAction.Value;
            exp = exp.And(x => x.RevisionAction == revisionAction);
        }

        if (queryDto?.VersionNo.HasValue == true)
        {
            var versionNo = queryDto.VersionNo.Value;
            exp = exp.And(x => x.VersionNo == versionNo);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RevisionNote))
        {
            var revisionNote = queryDto.RevisionNote;
            exp = exp.And(x => x.RevisionNote != null && x.RevisionNote.Contains(revisionNote));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ChangeSummary))
        {
            var changeSummary = queryDto.ChangeSummary;
            exp = exp.And(x => x.ChangeSummary != null && x.ChangeSummary.Contains(changeSummary));
        }

        if (queryDto?.RevisedBy.HasValue == true)
        {
            var revisedBy = queryDto.RevisedBy.Value;
            exp = exp.And(x => x.RevisedBy == revisedBy);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RevisedByName))
        {
            var revisedByName = queryDto.RevisedByName;
            exp = exp.And(x => x.RevisedByName != null && x.RevisedByName.Contains(revisedByName));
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

        if (queryDto?.RevisedAtStart.HasValue == true)
        {
            var revisedAtStart = queryDto.RevisedAtStart.Value;
            exp = exp.And(x => x.RevisedAt >= revisedAtStart);
        }

        if (queryDto?.RevisedAtEnd.HasValue == true)
        {
            var revisedAtEnd = queryDto.RevisedAtEnd.Value;
            exp = exp.And(x => x.RevisedAt <= revisedAtEnd);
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
    private static bool HasAnyListQueryFilter(TaktDocumentRevisionQueryDto? queryDto)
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
        if (queryDto.DocumentHeaderId.HasValue)
        {
            return true;
        }
        if (queryDto.DocumentVersionId.HasValue)
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (queryDto.RevisionAction.HasValue)
        {
            return true;
        }
        if (queryDto.VersionNo.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RevisionNote))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ChangeSummary))
        {
            return true;
        }
        if (queryDto.RevisedBy.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RevisedByName))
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
        if (queryDto.RevisedAtStart.HasValue || queryDto.RevisedAtEnd.HasValue)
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
