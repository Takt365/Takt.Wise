// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Materials
// 文件名称：TaktMaterialDocumentHeaderService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：物料凭证应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Materials;

/// <summary>
/// 物料凭证应用服务
/// </summary>
public class TaktMaterialDocumentHeaderService : TaktServiceBase, ITaktMaterialDocumentHeaderService
{
    private readonly ITaktCompanyRepository<TaktMaterialDocumentHeader> _materialDocumentHeaderRepository;
    private readonly ITaktCompanyRepository<TaktMaterialDocumentLine> _materialDocumentLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialDocumentHeaderRepository">物料凭证仓储</param>
    /// <param name="materialDocumentLineRepository">MaterialDocumentLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMaterialDocumentHeaderService(
        ITaktCompanyRepository<TaktMaterialDocumentHeader> materialDocumentHeaderRepository,
        ITaktCompanyRepository<TaktMaterialDocumentLine> materialDocumentLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _materialDocumentHeaderRepository = materialDocumentHeaderRepository;
        _materialDocumentLineRepository = materialDocumentLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取物料凭证列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMaterialDocumentHeaderDto>> GetMaterialDocumentHeaderListAsync(TaktMaterialDocumentHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMaterialDocumentHeaderDto>.Create(
                new List<TaktMaterialDocumentHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _materialDocumentHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMaterialDocumentHeaderDto>.Create(
            data.Adapt<List<TaktMaterialDocumentHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取物料凭证
    /// </summary>
    /// <param name="id">物料凭证ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialDocumentHeaderDto?> GetMaterialDocumentHeaderByIdAsync(long id)
    {
        var entity = await _materialDocumentHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktMaterialDocumentHeaderDto>();
        await FillMaterialDocumentHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取物料凭证选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMaterialDocumentHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _materialDocumentHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.MaterialDocumentCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.MaterialDocumentCode,
            DictLabel = e.MaterialDocumentCode,
        }).ToList();
    }

    /// <summary>
    /// 创建物料凭证
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialDocumentHeaderDto> CreateMaterialDocumentHeaderAsync(TaktMaterialDocumentHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktMaterialDocumentHeader>();
        var isUnique_ix_takt_logistics_materials_material_document_doc_unique = await _uniqueValidator.IsUniqueAsync(
            _materialDocumentHeaderRepository,
            x => x.MaterialDocumentYear == entity.MaterialDocumentYear
                && x.MaterialDocumentCode == entity.MaterialDocumentCode);
        if (!isUnique_ix_takt_logistics_materials_material_document_doc_unique)
        {
            throw new TaktBusinessException("物料凭证的MaterialDocumentYear、MaterialDocumentCode已存在");
        }
        entity = await _materialDocumentHeaderRepository.CreateAsync(entity);
                await SaveMaterialDocumentHeaderChildrenAsync(entity, dto);
        return await GetMaterialDocumentHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktMaterialDocumentHeaderDto>();
    }

    /// <summary>
    /// 更新物料凭证
    /// </summary>
    /// <param name="id">物料凭证ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialDocumentHeaderDto> UpdateMaterialDocumentHeaderAsync(long id, TaktMaterialDocumentHeaderUpdateDto dto)
    {
        var entity = await _materialDocumentHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("物料凭证不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_materials_material_document_doc_unique = await _uniqueValidator.IsUniqueAsync(
            _materialDocumentHeaderRepository,
            x => x.MaterialDocumentYear == entity.MaterialDocumentYear
                && x.MaterialDocumentCode == entity.MaterialDocumentCode,
            id);
        if (!isUnique_ix_takt_logistics_materials_material_document_doc_unique)
        {
            throw new TaktBusinessException("物料凭证的MaterialDocumentYear、MaterialDocumentCode已存在");
        }
        await _materialDocumentHeaderRepository.UpdateAsync(entity);
                await SaveMaterialDocumentHeaderChildrenAsync(entity, dto);
        return await GetMaterialDocumentHeaderByIdAsync(id) ?? throw new TaktBusinessException("物料凭证不存在");
    }

    /// <summary>
    /// 删除物料凭证
    /// </summary>
    /// <param name="id">物料凭证ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialDocumentHeaderByIdAsync(long id)
    {
        var entity = await _materialDocumentHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("物料凭证不存在或已删除");
        }
        await _materialDocumentLineRepository.DeleteAsync(x => x.MaterialDocumentHeaderId == entity.Id);
        var deleted = await _materialDocumentHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("物料凭证不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除物料凭证
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialDocumentHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMaterialDocumentHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMaterialDocumentHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMaterialDocumentHeaderTemplateDto>(
            sheetName ?? "MaterialDocumentHeaderTpl",
            fileName ?? "物料凭证导入模板.xlsx");
    }

    /// <summary>
    /// 导入物料凭证
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMaterialDocumentHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMaterialDocumentHeaderImportDto>(fileStream, sheetName ?? "MaterialDocumentHeaderTpl");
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
                var entity = rows[i].Adapt<TaktMaterialDocumentHeader>();
                var importKey = $"{entity.MaterialDocumentYear}|{entity.MaterialDocumentCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（MaterialDocumentYear、MaterialDocumentCode）");
                }
                var isUnique_ix_takt_logistics_materials_material_document_doc_unique = await _uniqueValidator.IsUniqueAsync(
                    _materialDocumentHeaderRepository,
                    x => x.MaterialDocumentYear == entity.MaterialDocumentYear
                        && x.MaterialDocumentCode == entity.MaterialDocumentCode);
                if (!isUnique_ix_takt_logistics_materials_material_document_doc_unique)
                {
                    throw new TaktBusinessException("物料凭证的MaterialDocumentYear、MaterialDocumentCode已存在");
                }
                await _materialDocumentHeaderRepository.CreateAsync(entity);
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
    /// 导出物料凭证
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMaterialDocumentHeaderAsync(TaktMaterialDocumentHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMaterialDocumentHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaterialDocumentHeaderExportDto>(),
                sheetName ?? "MaterialDocumentHeader",
                fileName ?? "物料凭证导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _materialDocumentHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaterialDocumentHeaderExportDto>(),
                sheetName ?? "MaterialDocumentHeader",
                fileName ?? "物料凭证导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMaterialDocumentHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MaterialDocumentHeader",
            fileName ?? "物料凭证导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废物料凭证行项目标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="materialDocumentHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkMaterialDocumentLinesObsoleteAsync(long materialDocumentHeaderId)
    {
        if (materialDocumentHeaderId <= 0)
        {
            return;
        }
        var rows = await _materialDocumentLineRepository.GetListAsync(
            x => x.MaterialDocumentHeaderId == materialDocumentHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _materialDocumentLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充物料凭证详情（加载 OneToMany 子表：物料凭证行项目）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillMaterialDocumentHeaderDetailsAsync(TaktMaterialDocumentHeaderDto dto, TaktMaterialDocumentHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 物料凭证行项目 → dto.Lines（含作废行）
        var lines = await _materialDocumentLineRepository.GetListAsync(x => x.MaterialDocumentHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktMaterialDocumentLineDto>>();
    }

    /// <summary>
    /// 保存物料凭证子表级联（物料凭证行项目；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveMaterialDocumentHeaderChildrenAsync(TaktMaterialDocumentHeader entity, TaktMaterialDocumentHeaderCreateDto dto)
    {
        // 物料凭证行项目（Lines）
        List<TaktMaterialDocumentLineUpdateDto>? linesForSave;
        if (dto is TaktMaterialDocumentHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktMaterialDocumentLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        if (linesForSave is not { Count: > 0 })
        {
            await MarkMaterialDocumentLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _materialDocumentLineRepository.GetListAsync(x => x.MaterialDocumentHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktMaterialDocumentLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < linesForSave.Count; i++)
            {
                var childDto = linesForSave[i];
                childDto.MaterialDocumentHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.MaterialDocumentCode = entity.MaterialDocumentCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("物料凭证行项目第{i + 1}项与本次提交的其他项重复（CompanyCode、MaterialDocumentHeaderId、LineNumber）");
                }
                if (childDto.MaterialDocumentLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.MaterialDocumentLineId, out var target))
                    {
                        throw new TaktBusinessException("物料凭证行项目不存在（MaterialDocumentLineId={childDto.MaterialDocumentLineId}）");
                    }
                    if (target.MaterialDocumentHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("物料凭证行项目不属于当前主表（MaterialDocumentLineId={childDto.MaterialDocumentLineId}）");
                    }
                    submittedIds.Add(childDto.MaterialDocumentLineId);
                    var isUniqueUpdate_ix_takt_logistics_materials_material_document_item_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _materialDocumentLineRepository,
                        x => x.MaterialDocumentHeaderId == x.MaterialDocumentHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.MaterialDocumentLineId);
                    if (!isUniqueUpdate_ix_takt_logistics_materials_material_document_item_line_unique)
                    {
                        throw new TaktBusinessException("物料凭证行项目的MaterialDocumentHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.MaterialDocumentLineId;
                    target.MaterialDocumentHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _materialDocumentLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_materials_material_document_item_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _materialDocumentLineRepository,
                        x => x.MaterialDocumentHeaderId == x.MaterialDocumentHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_takt_logistics_materials_material_document_item_line_unique)
                    {
                        throw new TaktBusinessException("物料凭证行项目的MaterialDocumentHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktMaterialDocumentLine>();
                    child.Id = 0;
                    child.MaterialDocumentHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _materialDocumentLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.MaterialDocumentCode) ? entity.MaterialDocumentCode : entity.Id.ToString();
                    var maxLine = existingList.Count > 0 ? existingList.Max(x => x.LineNumber) : 0;
                    var lineSeq = _lineNumberGenerator.GenerateSequence(businessCode, needLine.Count, maxLine).ToList();
                    var lineIdx = 0;
                    foreach (var child in toCreate)
                    {
                        if (child.LineNumber <= 0)
                        {
                            child.LineNumber = lineSeq[lineIdx++];
                        }
                    }
                }
                await _materialDocumentLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建物料凭证查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMaterialDocumentHeader, bool>> QueryExpression(TaktMaterialDocumentHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMaterialDocumentHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.MaterialDocumentCode != null && x.MaterialDocumentCode.Contains(keywords))
                || (x.MaterialDocumentYear != null && x.MaterialDocumentYear.Contains(keywords))
                || (x.TransactionEventType != null && x.TransactionEventType.Contains(keywords))
                || (x.DocumentType != null && x.DocumentType.Contains(keywords))
                || (x.RevaluationType != null && x.RevaluationType.Contains(keywords))
                || (x.ReferenceCode != null && x.ReferenceCode.Contains(keywords))
                || (x.HeaderText != null && x.HeaderText.Contains(keywords))
                || (x.BillOfLadingCode != null && x.BillOfLadingCode.Contains(keywords))
                || (x.DeliveryCode != null && x.DeliveryCode.Contains(keywords))
                || (x.TransactionCode != null && x.TransactionCode.Contains(keywords))
                || (x.PostedBy != null && x.PostedBy.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialDocumentCode))
        {
            var materialDocumentCode = queryDto.MaterialDocumentCode;
            exp = exp.And(x => x.MaterialDocumentCode != null && x.MaterialDocumentCode.Contains(materialDocumentCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialDocumentYear))
        {
            var materialDocumentYear = queryDto.MaterialDocumentYear;
            exp = exp.And(x => x.MaterialDocumentYear != null && x.MaterialDocumentYear.Contains(materialDocumentYear));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TransactionEventType))
        {
            var transactionEventType = queryDto.TransactionEventType;
            exp = exp.And(x => x.TransactionEventType != null && x.TransactionEventType.Contains(transactionEventType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DocumentType))
        {
            var documentType = queryDto.DocumentType;
            exp = exp.And(x => x.DocumentType != null && x.DocumentType.Contains(documentType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RevaluationType))
        {
            var revaluationType = queryDto.RevaluationType;
            exp = exp.And(x => x.RevaluationType != null && x.RevaluationType.Contains(revaluationType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReferenceCode))
        {
            var referenceCode = queryDto.ReferenceCode;
            exp = exp.And(x => x.ReferenceCode != null && x.ReferenceCode.Contains(referenceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HeaderText))
        {
            var headerText = queryDto.HeaderText;
            exp = exp.And(x => x.HeaderText != null && x.HeaderText.Contains(headerText));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BillOfLadingCode))
        {
            var billOfLadingCode = queryDto.BillOfLadingCode;
            exp = exp.And(x => x.BillOfLadingCode != null && x.BillOfLadingCode.Contains(billOfLadingCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DeliveryCode))
        {
            var deliveryCode = queryDto.DeliveryCode;
            exp = exp.And(x => x.DeliveryCode != null && x.DeliveryCode.Contains(deliveryCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TransactionCode))
        {
            var transactionCode = queryDto.TransactionCode;
            exp = exp.And(x => x.TransactionCode != null && x.TransactionCode.Contains(transactionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PostedBy))
        {
            var postedBy = queryDto.PostedBy;
            exp = exp.And(x => x.PostedBy != null && x.PostedBy.Contains(postedBy));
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

        if (queryDto?.DocumentDateStart.HasValue == true)
        {
            var documentDateStart = queryDto.DocumentDateStart.Value;
            exp = exp.And(x => x.DocumentDate >= documentDateStart);
        }

        if (queryDto?.DocumentDateEnd.HasValue == true)
        {
            var documentDateEnd = queryDto.DocumentDateEnd.Value;
            exp = exp.And(x => x.DocumentDate <= documentDateEnd);
        }

        if (queryDto?.PostingDateStart.HasValue == true)
        {
            var postingDateStart = queryDto.PostingDateStart.Value;
            exp = exp.And(x => x.PostingDate >= postingDateStart);
        }

        if (queryDto?.PostingDateEnd.HasValue == true)
        {
            var postingDateEnd = queryDto.PostingDateEnd.Value;
            exp = exp.And(x => x.PostingDate <= postingDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktMaterialDocumentHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialDocumentCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialDocumentYear))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TransactionEventType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DocumentType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RevaluationType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReferenceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HeaderText))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BillOfLadingCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DeliveryCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TransactionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PostedBy))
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
        if (queryDto.DocumentDateStart.HasValue || queryDto.DocumentDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PostingDateStart.HasValue || queryDto.PostingDateEnd.HasValue)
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
