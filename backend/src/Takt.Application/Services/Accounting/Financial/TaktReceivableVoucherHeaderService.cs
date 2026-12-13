// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktReceivableVoucherHeaderService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：应收凭证应用服务实现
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
/// 应收凭证应用服务
/// </summary>
public class TaktReceivableVoucherHeaderService : TaktServiceBase, ITaktReceivableVoucherHeaderService
{
    private readonly ITaktCompanyRepository<TaktReceivableVoucherHeader> _receivableVoucherHeaderRepository;
    private readonly ITaktCompanyRepository<TaktReceivableVoucherLine> _receivableVoucherLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="receivableVoucherHeaderRepository">应收凭证仓储</param>
    /// <param name="receivableVoucherLineRepository">ReceivableVoucherLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktReceivableVoucherHeaderService(
        ITaktCompanyRepository<TaktReceivableVoucherHeader> receivableVoucherHeaderRepository,
        ITaktCompanyRepository<TaktReceivableVoucherLine> receivableVoucherLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _receivableVoucherHeaderRepository = receivableVoucherHeaderRepository;
        _receivableVoucherLineRepository = receivableVoucherLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取应收凭证列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktReceivableVoucherHeaderDto>> GetReceivableVoucherHeaderListAsync(TaktReceivableVoucherHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktReceivableVoucherHeaderDto>.Create(
                new List<TaktReceivableVoucherHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _receivableVoucherHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktReceivableVoucherHeaderDto>.Create(
            data.Adapt<List<TaktReceivableVoucherHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取应收凭证
    /// </summary>
    /// <param name="id">应收凭证ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktReceivableVoucherHeaderDto?> GetReceivableVoucherHeaderByIdAsync(long id)
    {
        var entity = await _receivableVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktReceivableVoucherHeaderDto>();
        await FillReceivableVoucherHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取应收凭证选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetReceivableVoucherHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktReceivableVoucherHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.ReceivableVoucherCode != null && x.ReceivableVoucherCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _receivableVoucherHeaderRepository.GetListAsync(
            predicate,
            x => x.ReceivableVoucherCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ReceivableVoucherCode,
            DictLabel = e.ReceivableVoucherCode,
        }).ToList();
    }

    /// <summary>
    /// 创建应收凭证
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktReceivableVoucherHeaderDto> CreateReceivableVoucherHeaderAsync(TaktReceivableVoucherHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktReceivableVoucherHeader>();
        var isUnique_ix_receivable_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _receivableVoucherHeaderRepository,
            x => x.ReceivableVoucherCode == entity.ReceivableVoucherCode);
        if (!isUnique_ix_receivable_voucher_header_code_unique)
        {
            throw new TaktBusinessException("应收凭证的ReceivableVoucherCode已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _receivableVoucherHeaderRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.LineNumber);
            var businessCode = entity.Id.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _receivableVoucherHeaderRepository.CreateAsync(entity);
                await SaveReceivableVoucherHeaderChildrenAsync(entity, dto);
        return await GetReceivableVoucherHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktReceivableVoucherHeaderDto>();
    }

    /// <summary>
    /// 更新应收凭证
    /// </summary>
    /// <param name="id">应收凭证ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktReceivableVoucherHeaderDto> UpdateReceivableVoucherHeaderAsync(long id, TaktReceivableVoucherHeaderUpdateDto dto)
    {
        var entity = await _receivableVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("应收凭证不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_receivable_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _receivableVoucherHeaderRepository,
            x => x.ReceivableVoucherCode == entity.ReceivableVoucherCode,
            id);
        if (!isUnique_ix_receivable_voucher_header_code_unique)
        {
            throw new TaktBusinessException("应收凭证的ReceivableVoucherCode已存在");
        }
        await _receivableVoucherHeaderRepository.UpdateAsync(entity);
                await SaveReceivableVoucherHeaderChildrenAsync(entity, dto);
        return await GetReceivableVoucherHeaderByIdAsync(id) ?? throw new TaktBusinessException("应收凭证不存在");
    }

    /// <summary>
    /// 删除应收凭证
    /// </summary>
    /// <param name="id">应收凭证ID</param>
    /// <returns>任务</returns>
    public async Task DeleteReceivableVoucherHeaderByIdAsync(long id)
    {
        var entity = await _receivableVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("应收凭证不存在或已删除");
        }
        await _receivableVoucherLineRepository.DeleteAsync(x => x.ReceivableVoucherHeaderId == entity.Id);
        var deleted = await _receivableVoucherHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("应收凭证不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除应收凭证
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteReceivableVoucherHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteReceivableVoucherHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetReceivableVoucherHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktReceivableVoucherHeaderTemplateDto>(
            sheetName ?? "ReceivableVoucherHeaderTpl",
            fileName ?? "应收凭证导入模板.xlsx");
    }

    /// <summary>
    /// 导入应收凭证
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportReceivableVoucherHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktReceivableVoucherHeaderImportDto>(fileStream, sheetName ?? "ReceivableVoucherHeaderTpl");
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
                var entity = rows[i].Adapt<TaktReceivableVoucherHeader>();
                var importKey = $"{entity.ReceivableVoucherCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（ReceivableVoucherCode）");
                }
                var isUnique_ix_receivable_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _receivableVoucherHeaderRepository,
                    x => x.ReceivableVoucherCode == entity.ReceivableVoucherCode);
                if (!isUnique_ix_receivable_voucher_header_code_unique)
                {
                    throw new TaktBusinessException("应收凭证的ReceivableVoucherCode已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _receivableVoucherHeaderRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                        x => x.LineNumber);
                    var businessCode = entity.Id.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _receivableVoucherHeaderRepository.CreateAsync(entity);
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
    /// 导出应收凭证
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportReceivableVoucherHeaderAsync(TaktReceivableVoucherHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktReceivableVoucherHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktReceivableVoucherHeaderExportDto>(),
                sheetName ?? "ReceivableVoucherHeader",
                fileName ?? "应收凭证导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _receivableVoucherHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktReceivableVoucherHeaderExportDto>(),
                sheetName ?? "ReceivableVoucherHeader",
                fileName ?? "应收凭证导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktReceivableVoucherHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ReceivableVoucherHeader",
            fileName ?? "应收凭证导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废应收凭证明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="receivableVoucherHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkReceivableVoucherLinesObsoleteAsync(long receivableVoucherHeaderId)
    {
        if (receivableVoucherHeaderId <= 0)
        {
            return;
        }
        var rows = await _receivableVoucherLineRepository.GetListAsync(
            x => x.ReceivableVoucherHeaderId == receivableVoucherHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _receivableVoucherLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充应收凭证详情（加载 OneToMany 子表：应收凭证明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillReceivableVoucherHeaderDetailsAsync(TaktReceivableVoucherHeaderDto dto, TaktReceivableVoucherHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 应收凭证明细 → dto.ReceivableVoucherLines（含作废行）
        var receivablevoucherlines = await _receivableVoucherLineRepository.GetListAsync(x => x.ReceivableVoucherHeaderId == entity.Id);
        dto.ReceivableVoucherLines = receivablevoucherlines.Adapt<List<TaktReceivableVoucherLineDto>>();
    }

    /// <summary>
    /// 保存应收凭证子表级联（应收凭证明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveReceivableVoucherHeaderChildrenAsync(TaktReceivableVoucherHeader entity, TaktReceivableVoucherHeaderCreateDto dto)
    {
        // 应收凭证明细（ReceivableVoucherLines）
        List<TaktReceivableVoucherLineUpdateDto>? receivableVoucherLinesForSave;
        if (dto is TaktReceivableVoucherHeaderUpdateDto updateDtoForReceivableVoucherLines && updateDtoForReceivableVoucherLines.ReceivableVoucherLines != null)
        {
            receivableVoucherLinesForSave = updateDtoForReceivableVoucherLines.ReceivableVoucherLines;
        }
        else if (dto.ReceivableVoucherLines != null)
        {
            receivableVoucherLinesForSave = dto.ReceivableVoucherLines.Adapt<List<TaktReceivableVoucherLineUpdateDto>>();
        }
        else
        {
            receivableVoucherLinesForSave = null;
        }
        if (receivableVoucherLinesForSave is not { Count: > 0 })
        {
            await MarkReceivableVoucherLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _receivableVoucherLineRepository.GetListAsync(x => x.ReceivableVoucherHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktReceivableVoucherLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < receivableVoucherLinesForSave.Count; i++)
            {
                var childDto = receivableVoucherLinesForSave[i];
                childDto.ReceivableVoucherHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.ReceivableVoucherCode = entity.ReceivableVoucherCode;
                childDto.CustomerCode = entity.CustomerCode ?? string.Empty;
                childDto.Assignment = entity.Assignment ?? string.Empty;
                childDto.ReferenceCode = entity.ReferenceCode ?? string.Empty;
                childDto.ReceivableVoucherType = entity.ReceivableVoucherType;
                childDto.DebitCreditIndicator = entity.DebitCreditIndicator ?? string.Empty;
                childDto.BaseCurrencyCode = entity.BaseCurrencyCode;
                childDto.VoucherCurrencyCode = entity.VoucherCurrencyCode;
                childDto.TaxCode = entity.TaxCode ?? string.Empty;
                childDto.AccountTitleCode = entity.AccountTitleCode ?? string.Empty;
                childDto.AccountTitleName = entity.AccountTitleName ?? string.Empty;
                childDto.GeneralLedgerCurrencyCode = entity.GeneralLedgerCurrencyCode;
                childDto.PaymentTerms = entity.PaymentTerms ?? string.Empty;
                childDto.PaymentMethod = entity.PaymentMethod ?? string.Empty;
                childDto.InvoiceReferenceCode = entity.InvoiceReferenceCode ?? string.Empty;
                childDto.BillingVoucherCode = entity.BillingVoucherCode ?? string.Empty;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("应收凭证明细第{i + 1}项与本次提交的其他项重复（CompanyCode、ReceivableVoucherHeaderId、LineNumber）");
                }
                if (childDto.ReceivableVoucherLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.ReceivableVoucherLineId, out var target))
                    {
                        throw new TaktBusinessException("应收凭证明细不存在（ReceivableVoucherLineId={childDto.ReceivableVoucherLineId}）");
                    }
                    if (target.ReceivableVoucherHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("应收凭证明细不属于当前主表（ReceivableVoucherLineId={childDto.ReceivableVoucherLineId}）");
                    }
                    submittedIds.Add(childDto.ReceivableVoucherLineId);
                    var isUniqueUpdate_ix_receivable_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _receivableVoucherLineRepository,
                        x => x.ReceivableVoucherHeaderId == x.ReceivableVoucherHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.ReceivableVoucherLineId);
                    if (!isUniqueUpdate_ix_receivable_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("应收凭证明细的ReceivableVoucherHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.ReceivableVoucherLineId;
                    target.ReceivableVoucherHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _receivableVoucherLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_receivable_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _receivableVoucherLineRepository,
                        x => x.ReceivableVoucherHeaderId == x.ReceivableVoucherHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_receivable_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("应收凭证明细的ReceivableVoucherHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktReceivableVoucherLine>();
                    child.Id = 0;
                    child.ReceivableVoucherHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _receivableVoucherLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.ReceivableVoucherCode) ? entity.ReceivableVoucherCode : entity.Id.ToString();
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
                await _receivableVoucherLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建应收凭证查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktReceivableVoucherHeader, bool>> QueryExpression(TaktReceivableVoucherHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktReceivableVoucherHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ReceivableVoucherCode != null && x.ReceivableVoucherCode.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.ReferenceCode != null && x.ReferenceCode.Contains(keywords))
                || (x.ReceivableVoucherType != null && x.ReceivableVoucherType.Contains(keywords))
                || (x.ControllingAreaCode != null && x.ControllingAreaCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(keywords))
                || (x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(keywords))
                || (x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.HeaderText != null && x.HeaderText.Contains(keywords))
                || (x.AccountTitleCode != null && x.AccountTitleCode.Contains(keywords))
                || (x.AccountTitleName != null && x.AccountTitleName.Contains(keywords))
                || (x.GeneralLedgerCurrencyCode != null && x.GeneralLedgerCurrencyCode.Contains(keywords))
                || (x.PaymentTerms != null && x.PaymentTerms.Contains(keywords))
                || (x.PaymentMethod != null && x.PaymentMethod.Contains(keywords))
                || (x.InvoiceReferenceCode != null && x.InvoiceReferenceCode.Contains(keywords))
                || (x.BillingVoucherCode != null && x.BillingVoucherCode.Contains(keywords))
                || (x.Assignment != null && x.Assignment.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ReceivableVoucherCode))
        {
            var receivableVoucherCode = queryDto.ReceivableVoucherCode;
            exp = exp.And(x => x.ReceivableVoucherCode != null && x.ReceivableVoucherCode.Contains(receivableVoucherCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerCode))
        {
            var customerCode = queryDto.CustomerCode;
            exp = exp.And(x => x.CustomerCode != null && x.CustomerCode.Contains(customerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReferenceCode))
        {
            var referenceCode = queryDto.ReferenceCode;
            exp = exp.And(x => x.ReferenceCode != null && x.ReferenceCode.Contains(referenceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReceivableVoucherType))
        {
            var receivableVoucherType = queryDto.ReceivableVoucherType;
            exp = exp.And(x => x.ReceivableVoucherType != null && x.ReceivableVoucherType.Contains(receivableVoucherType));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxCode))
        {
            var taxCode = queryDto.TaxCode;
            exp = exp.And(x => x.TaxCode != null && x.TaxCode.Contains(taxCode));
        }

        if (queryDto?.TaxAmount.HasValue == true)
        {
            var taxAmount = queryDto.TaxAmount.Value;
            exp = exp.And(x => x.TaxAmount == taxAmount);
        }

        if (queryDto?.ValuationDifference.HasValue == true)
        {
            var valuationDifference = queryDto.ValuationDifference.Value;
            exp = exp.And(x => x.ValuationDifference == valuationDifference);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HeaderText))
        {
            var headerText = queryDto.HeaderText;
            exp = exp.And(x => x.HeaderText != null && x.HeaderText.Contains(headerText));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentTerms))
        {
            var paymentTerms = queryDto.PaymentTerms;
            exp = exp.And(x => x.PaymentTerms != null && x.PaymentTerms.Contains(paymentTerms));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentMethod))
        {
            var paymentMethod = queryDto.PaymentMethod;
            exp = exp.And(x => x.PaymentMethod != null && x.PaymentMethod.Contains(paymentMethod));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InvoiceReferenceCode))
        {
            var invoiceReferenceCode = queryDto.InvoiceReferenceCode;
            exp = exp.And(x => x.InvoiceReferenceCode != null && x.InvoiceReferenceCode.Contains(invoiceReferenceCode));
        }

        if (queryDto?.InvoiceReferenceLineNumber.HasValue == true)
        {
            var invoiceReferenceLineNumber = queryDto.InvoiceReferenceLineNumber.Value;
            exp = exp.And(x => x.InvoiceReferenceLineNumber == invoiceReferenceLineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BillingVoucherCode))
        {
            var billingVoucherCode = queryDto.BillingVoucherCode;
            exp = exp.And(x => x.BillingVoucherCode != null && x.BillingVoucherCode.Contains(billingVoucherCode));
        }

        if (queryDto?.IsReversePosting.HasValue == true)
        {
            var isReversePosting = queryDto.IsReversePosting.Value;
            exp = exp.And(x => x.IsReversePosting == isReversePosting);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Assignment))
        {
            var assignment = queryDto.Assignment;
            exp = exp.And(x => x.Assignment != null && x.Assignment.Contains(assignment));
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
    private static bool HasAnyListQueryFilter(TaktReceivableVoucherHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ReceivableVoucherCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReferenceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReceivableVoucherType))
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
        if (!string.IsNullOrWhiteSpace(queryDto.TaxCode))
        {
            return true;
        }
        if (queryDto.TaxAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ValuationDifference.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HeaderText))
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
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentTerms))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentMethod))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InvoiceReferenceCode))
        {
            return true;
        }
        if (queryDto.InvoiceReferenceLineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BillingVoucherCode))
        {
            return true;
        }
        if (queryDto.IsReversePosting.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Assignment))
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
