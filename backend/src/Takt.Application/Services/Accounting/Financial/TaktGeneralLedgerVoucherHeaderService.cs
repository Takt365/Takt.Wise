// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktGeneralLedgerVoucherHeaderService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：总账凭证应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Accounting.Financial;

/// <summary>
/// 总账凭证应用服务
/// </summary>
public class TaktGeneralLedgerVoucherHeaderService : TaktServiceBase, ITaktGeneralLedgerVoucherHeaderService
{
    private readonly ITaktCompanyRepository<TaktGeneralLedgerVoucherHeader> _generalLedgerVoucherHeaderRepository;
    private readonly ITaktCompanyRepository<TaktGeneralLedgerVoucherLine> _generalLedgerVoucherLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="generalLedgerVoucherHeaderRepository">总账凭证仓储</param>
    /// <param name="generalLedgerVoucherLineRepository">GeneralLedgerVoucherLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktGeneralLedgerVoucherHeaderService(
        ITaktCompanyRepository<TaktGeneralLedgerVoucherHeader> generalLedgerVoucherHeaderRepository,
        ITaktCompanyRepository<TaktGeneralLedgerVoucherLine> generalLedgerVoucherLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _generalLedgerVoucherHeaderRepository = generalLedgerVoucherHeaderRepository;
        _generalLedgerVoucherLineRepository = generalLedgerVoucherLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取总账凭证列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktGeneralLedgerVoucherHeaderDto>> GetGeneralLedgerVoucherHeaderListAsync(TaktGeneralLedgerVoucherHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktGeneralLedgerVoucherHeaderDto>.Create(
                new List<TaktGeneralLedgerVoucherHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _generalLedgerVoucherHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktGeneralLedgerVoucherHeaderDto>.Create(
            data.Adapt<List<TaktGeneralLedgerVoucherHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取总账凭证
    /// </summary>
    /// <param name="id">总账凭证ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktGeneralLedgerVoucherHeaderDto?> GetGeneralLedgerVoucherHeaderByIdAsync(long id)
    {
        var entity = await _generalLedgerVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktGeneralLedgerVoucherHeaderDto>();
        await FillGeneralLedgerVoucherHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取总账凭证选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetGeneralLedgerVoucherHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktGeneralLedgerVoucherHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.GeneralLedgerVoucherCode != null && x.GeneralLedgerVoucherCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _generalLedgerVoucherHeaderRepository.GetListAsync(
            predicate,
            x => x.GeneralLedgerVoucherCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.GeneralLedgerVoucherCode,
            DictLabel = e.GeneralLedgerVoucherCode,
        }).ToList();
    }

    /// <summary>
    /// 创建总账凭证
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktGeneralLedgerVoucherHeaderDto> CreateGeneralLedgerVoucherHeaderAsync(TaktGeneralLedgerVoucherHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktGeneralLedgerVoucherHeader>();
        var isUnique_ix_general_ledger_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _generalLedgerVoucherHeaderRepository,
            x => x.GeneralLedgerVoucherCode == entity.GeneralLedgerVoucherCode);
        if (!isUnique_ix_general_ledger_voucher_header_code_unique)
        {
            throw new TaktBusinessException("总账凭证的GeneralLedgerVoucherCode已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _generalLedgerVoucherHeaderRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.LineNumber);
            var businessCode = entity.Id.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _generalLedgerVoucherHeaderRepository.CreateAsync(entity);
                await SaveGeneralLedgerVoucherHeaderChildrenAsync(entity, dto);
        return await GetGeneralLedgerVoucherHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktGeneralLedgerVoucherHeaderDto>();
    }

    /// <summary>
    /// 更新总账凭证
    /// </summary>
    /// <param name="id">总账凭证ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktGeneralLedgerVoucherHeaderDto> UpdateGeneralLedgerVoucherHeaderAsync(long id, TaktGeneralLedgerVoucherHeaderUpdateDto dto)
    {
        var entity = await _generalLedgerVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("总账凭证不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_general_ledger_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _generalLedgerVoucherHeaderRepository,
            x => x.GeneralLedgerVoucherCode == entity.GeneralLedgerVoucherCode,
            id);
        if (!isUnique_ix_general_ledger_voucher_header_code_unique)
        {
            throw new TaktBusinessException("总账凭证的GeneralLedgerVoucherCode已存在");
        }
        await _generalLedgerVoucherHeaderRepository.UpdateAsync(entity);
                await SaveGeneralLedgerVoucherHeaderChildrenAsync(entity, dto);
        return await GetGeneralLedgerVoucherHeaderByIdAsync(id) ?? throw new TaktBusinessException("总账凭证不存在");
    }

    /// <summary>
    /// 删除总账凭证
    /// </summary>
    /// <param name="id">总账凭证ID</param>
    /// <returns>任务</returns>
    public async Task DeleteGeneralLedgerVoucherHeaderByIdAsync(long id)
    {
        var entity = await _generalLedgerVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("总账凭证不存在或已删除");
        }
        await _generalLedgerVoucherLineRepository.DeleteAsync(x => x.GeneralLedgerVoucherHeaderId == entity.Id);
        var deleted = await _generalLedgerVoucherHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("总账凭证不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除总账凭证
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteGeneralLedgerVoucherHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteGeneralLedgerVoucherHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetGeneralLedgerVoucherHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktGeneralLedgerVoucherHeaderTemplateDto>(
            sheetName ?? "GeneralLedgerVoucherHeaderTpl",
            fileName ?? "总账凭证导入模板.xlsx");
    }

    /// <summary>
    /// 导入总账凭证
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportGeneralLedgerVoucherHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktGeneralLedgerVoucherHeaderImportDto>(fileStream, sheetName ?? "GeneralLedgerVoucherHeaderTpl");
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
                var entity = rows[i].Adapt<TaktGeneralLedgerVoucherHeader>();
                var importKey = $"{entity.GeneralLedgerVoucherCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（GeneralLedgerVoucherCode）");
                }
                var isUnique_ix_general_ledger_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _generalLedgerVoucherHeaderRepository,
                    x => x.GeneralLedgerVoucherCode == entity.GeneralLedgerVoucherCode);
                if (!isUnique_ix_general_ledger_voucher_header_code_unique)
                {
                    throw new TaktBusinessException("总账凭证的GeneralLedgerVoucherCode已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _generalLedgerVoucherHeaderRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                        x => x.LineNumber);
                    var businessCode = entity.Id.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _generalLedgerVoucherHeaderRepository.CreateAsync(entity);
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
    /// 导出总账凭证
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportGeneralLedgerVoucherHeaderAsync(TaktGeneralLedgerVoucherHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktGeneralLedgerVoucherHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktGeneralLedgerVoucherHeaderExportDto>(),
                sheetName ?? "GeneralLedgerVoucherHeader",
                fileName ?? "总账凭证导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _generalLedgerVoucherHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktGeneralLedgerVoucherHeaderExportDto>(),
                sheetName ?? "GeneralLedgerVoucherHeader",
                fileName ?? "总账凭证导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktGeneralLedgerVoucherHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "GeneralLedgerVoucherHeader",
            fileName ?? "总账凭证导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废总账凭证明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="generalLedgerVoucherHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkGeneralLedgerVoucherLinesObsoleteAsync(long generalLedgerVoucherHeaderId)
    {
        if (generalLedgerVoucherHeaderId <= 0)
        {
            return;
        }
        var rows = await _generalLedgerVoucherLineRepository.GetListAsync(
            x => x.GeneralLedgerVoucherHeaderId == generalLedgerVoucherHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _generalLedgerVoucherLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充总账凭证详情（加载 OneToMany 子表：总账凭证明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillGeneralLedgerVoucherHeaderDetailsAsync(TaktGeneralLedgerVoucherHeaderDto dto, TaktGeneralLedgerVoucherHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 总账凭证明细 → dto.GeneralLedgerVoucherLines（含作废行）
        var generalledgervoucherlines = await _generalLedgerVoucherLineRepository.GetListAsync(x => x.GeneralLedgerVoucherHeaderId == entity.Id);
        dto.GeneralLedgerVoucherLines = generalledgervoucherlines.Adapt<List<TaktGeneralLedgerVoucherLineDto>>();
    }

    /// <summary>
    /// 保存总账凭证子表级联（总账凭证明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveGeneralLedgerVoucherHeaderChildrenAsync(TaktGeneralLedgerVoucherHeader entity, TaktGeneralLedgerVoucherHeaderCreateDto dto)
    {
        // 总账凭证明细（GeneralLedgerVoucherLines）
        List<TaktGeneralLedgerVoucherLineUpdateDto>? generalLedgerVoucherLinesForSave;
        if (dto is TaktGeneralLedgerVoucherHeaderUpdateDto updateDtoForGeneralLedgerVoucherLines && updateDtoForGeneralLedgerVoucherLines.GeneralLedgerVoucherLines != null)
        {
            generalLedgerVoucherLinesForSave = updateDtoForGeneralLedgerVoucherLines.GeneralLedgerVoucherLines;
        }
        else if (dto.GeneralLedgerVoucherLines != null)
        {
            generalLedgerVoucherLinesForSave = dto.GeneralLedgerVoucherLines.Adapt<List<TaktGeneralLedgerVoucherLineUpdateDto>>();
        }
        else
        {
            generalLedgerVoucherLinesForSave = null;
        }
        if (generalLedgerVoucherLinesForSave is not { Count: > 0 })
        {
            await MarkGeneralLedgerVoucherLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _generalLedgerVoucherLineRepository.GetListAsync(x => x.GeneralLedgerVoucherHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktGeneralLedgerVoucherLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < generalLedgerVoucherLinesForSave.Count; i++)
            {
                var childDto = generalLedgerVoucherLinesForSave[i];
                childDto.GeneralLedgerVoucherHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.GeneralLedgerVoucherCode = entity.GeneralLedgerVoucherCode;
                childDto.AccountTitleCode = entity.AccountTitleCode ?? string.Empty;
                childDto.AccountTitleName = entity.AccountTitleName ?? string.Empty;
                childDto.GeneralLedgerCurrencyCode = entity.GeneralLedgerCurrencyCode;
                childDto.Assignment = entity.Assignment ?? string.Empty;
                childDto.ReferenceCode = entity.ReferenceCode ?? string.Empty;
                childDto.GeneralLedgerVoucherType = entity.GeneralLedgerVoucherType;
                childDto.DebitCreditIndicator = entity.DebitCreditIndicator ?? string.Empty;
                childDto.TaxCode = entity.TaxCode ?? string.Empty;
                childDto.BaseCurrencyCode = entity.BaseCurrencyCode;
                childDto.VoucherCurrencyCode = entity.VoucherCurrencyCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("总账凭证明细第{i + 1}项与本次提交的其他项重复（CompanyCode、GeneralLedgerVoucherHeaderId、LineNumber）");
                }
                if (childDto.GeneralLedgerVoucherLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.GeneralLedgerVoucherLineId, out var target))
                    {
                        throw new TaktBusinessException("总账凭证明细不存在（GeneralLedgerVoucherLineId={childDto.GeneralLedgerVoucherLineId}）");
                    }
                    if (target.GeneralLedgerVoucherHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("总账凭证明细不属于当前主表（GeneralLedgerVoucherLineId={childDto.GeneralLedgerVoucherLineId}）");
                    }
                    submittedIds.Add(childDto.GeneralLedgerVoucherLineId);
                    var isUniqueUpdate_ix_general_ledger_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _generalLedgerVoucherLineRepository,
                        x => x.GeneralLedgerVoucherHeaderId == x.GeneralLedgerVoucherHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.GeneralLedgerVoucherLineId);
                    if (!isUniqueUpdate_ix_general_ledger_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("总账凭证明细的GeneralLedgerVoucherHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.GeneralLedgerVoucherLineId;
                    target.GeneralLedgerVoucherHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _generalLedgerVoucherLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_general_ledger_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _generalLedgerVoucherLineRepository,
                        x => x.GeneralLedgerVoucherHeaderId == x.GeneralLedgerVoucherHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_general_ledger_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("总账凭证明细的GeneralLedgerVoucherHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktGeneralLedgerVoucherLine>();
                    child.Id = 0;
                    child.GeneralLedgerVoucherHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _generalLedgerVoucherLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.GeneralLedgerVoucherCode) ? entity.GeneralLedgerVoucherCode : entity.Id.ToString();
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
                await _generalLedgerVoucherLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建总账凭证查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktGeneralLedgerVoucherHeader, bool>> QueryExpression(TaktGeneralLedgerVoucherHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktGeneralLedgerVoucherHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.GeneralLedgerVoucherCode != null && x.GeneralLedgerVoucherCode.Contains(keywords))
                || (x.AccountTitleCode != null && x.AccountTitleCode.Contains(keywords))
                || (x.AccountTitleName != null && x.AccountTitleName.Contains(keywords))
                || (x.GeneralLedgerCurrencyCode != null && x.GeneralLedgerCurrencyCode.Contains(keywords))
                || (x.Assignment != null && x.Assignment.Contains(keywords))
                || (x.ReferenceCode != null && x.ReferenceCode.Contains(keywords))
                || (x.GeneralLedgerVoucherType != null && x.GeneralLedgerVoucherType.Contains(keywords))
                || (x.ControllingAreaCode != null && x.ControllingAreaCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(keywords))
                || (x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(keywords))
                || (x.HeaderText != null && x.HeaderText.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.GeneralLedgerVoucherCode))
        {
            var generalLedgerVoucherCode = queryDto.GeneralLedgerVoucherCode;
            exp = exp.And(x => x.GeneralLedgerVoucherCode != null && x.GeneralLedgerVoucherCode.Contains(generalLedgerVoucherCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountTitleCode))
        {
            var accountTitleCode = queryDto.AccountTitleCode;
            exp = exp.And(x => x.AccountTitleCode != null && x.AccountTitleCode.Contains(accountTitleCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountTitleName))
        {
            var accountTitleName = queryDto.AccountTitleName;
            exp = exp.And(x => x.AccountTitleName != null && x.AccountTitleName.Contains(accountTitleName));
        }

        if (queryDto?.GeneralLedgerAmount.HasValue == true)
        {
            var generalLedgerAmount = queryDto.GeneralLedgerAmount.Value;
            exp = exp.And(x => x.GeneralLedgerAmount == generalLedgerAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.GeneralLedgerCurrencyCode))
        {
            var generalLedgerCurrencyCode = queryDto.GeneralLedgerCurrencyCode;
            exp = exp.And(x => x.GeneralLedgerCurrencyCode != null && x.GeneralLedgerCurrencyCode.Contains(generalLedgerCurrencyCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Assignment))
        {
            var assignment = queryDto.Assignment;
            exp = exp.And(x => x.Assignment != null && x.Assignment.Contains(assignment));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReferenceCode))
        {
            var referenceCode = queryDto.ReferenceCode;
            exp = exp.And(x => x.ReferenceCode != null && x.ReferenceCode.Contains(referenceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.GeneralLedgerVoucherType))
        {
            var generalLedgerVoucherType = queryDto.GeneralLedgerVoucherType;
            exp = exp.And(x => x.GeneralLedgerVoucherType != null && x.GeneralLedgerVoucherType.Contains(generalLedgerVoucherType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ControllingAreaCode))
        {
            var controllingAreaCode = queryDto.ControllingAreaCode;
            exp = exp.And(x => x.ControllingAreaCode != null && x.ControllingAreaCode.Contains(controllingAreaCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodCode))
        {
            var periodCode = queryDto.PeriodCode;
            exp = exp.And(x => x.PeriodCode != null && x.PeriodCode.Contains(periodCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DebitCreditIndicator))
        {
            var debitCreditIndicator = queryDto.DebitCreditIndicator;
            exp = exp.And(x => x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(debitCreditIndicator));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxCode))
        {
            var taxCode = queryDto.TaxCode;
            exp = exp.And(x => x.TaxCode != null && x.TaxCode.Contains(taxCode));
        }

        if (queryDto?.Amount.HasValue == true)
        {
            var amount = queryDto.Amount.Value;
            exp = exp.And(x => x.Amount == amount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BaseCurrencyCode))
        {
            var baseCurrencyCode = queryDto.BaseCurrencyCode;
            exp = exp.And(x => x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(baseCurrencyCode));
        }

        if (queryDto?.VoucherAmount.HasValue == true)
        {
            var voucherAmount = queryDto.VoucherAmount.Value;
            exp = exp.And(x => x.VoucherAmount == voucherAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VoucherCurrencyCode))
        {
            var voucherCurrencyCode = queryDto.VoucherCurrencyCode;
            exp = exp.And(x => x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(voucherCurrencyCode));
        }

        if (queryDto?.TaxAmount.HasValue == true)
        {
            var taxAmount = queryDto.TaxAmount.Value;
            exp = exp.And(x => x.TaxAmount == taxAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HeaderText))
        {
            var headerText = queryDto.HeaderText;
            exp = exp.And(x => x.HeaderText != null && x.HeaderText.Contains(headerText));
        }

        if (queryDto?.IsReversePosting.HasValue == true)
        {
            var isReversePosting = queryDto.IsReversePosting.Value;
            exp = exp.And(x => x.IsReversePosting == isReversePosting);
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
    private static bool HasAnyListQueryFilter(TaktGeneralLedgerVoucherHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.GeneralLedgerVoucherCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountTitleCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountTitleName))
        {
            return true;
        }
        if (queryDto.GeneralLedgerAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.GeneralLedgerCurrencyCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Assignment))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReferenceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.GeneralLedgerVoucherType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ControllingAreaCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DebitCreditIndicator))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxCode))
        {
            return true;
        }
        if (queryDto.Amount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BaseCurrencyCode))
        {
            return true;
        }
        if (queryDto.VoucherAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VoucherCurrencyCode))
        {
            return true;
        }
        if (queryDto.TaxAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HeaderText))
        {
            return true;
        }
        if (queryDto.IsReversePosting.HasValue)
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
