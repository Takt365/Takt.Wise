// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktReceivableVoucherLineService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：应收凭证明细应用服务实现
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
/// 应收凭证明细应用服务
/// </summary>
public class TaktReceivableVoucherLineService : TaktServiceBase, ITaktReceivableVoucherLineService
{
    private readonly ITaktCompanyRepository<TaktReceivableVoucherLine> _receivableVoucherLineRepository;
    private readonly ITaktCompanyRepository<TaktReceivableVoucherHeader> _receivableVoucherHeaderRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="receivableVoucherLineRepository">应收凭证明细仓储</param>
    /// <param name="receivableVoucherHeaderRepository">应收凭证仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktReceivableVoucherLineService(
        ITaktCompanyRepository<TaktReceivableVoucherLine> receivableVoucherLineRepository,
        ITaktCompanyRepository<TaktReceivableVoucherHeader> receivableVoucherHeaderRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _receivableVoucherLineRepository = receivableVoucherLineRepository;
        _receivableVoucherHeaderRepository = receivableVoucherHeaderRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取应收凭证明细列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktReceivableVoucherLineDto>> GetReceivableVoucherLineListAsync(TaktReceivableVoucherLineQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktReceivableVoucherLineDto>.Create(
                new List<TaktReceivableVoucherLineDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _receivableVoucherLineRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktReceivableVoucherLineDto>.Create(
            data.Adapt<List<TaktReceivableVoucherLineDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取应收凭证明细
    /// </summary>
    /// <param name="id">应收凭证明细ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktReceivableVoucherLineDto?> GetReceivableVoucherLineByIdAsync(long id)
    {
        var entity = await _receivableVoucherLineRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktReceivableVoucherLineDto>();
    }

    /// <summary>
    /// 获取应收凭证明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetReceivableVoucherLineOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktReceivableVoucherLine>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.IsObsolete == 0)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.ReceivableVoucherCode != null && x.ReceivableVoucherCode.Contains(normalizedKeyword!))
                || (x.AccountTitleCode != null && x.AccountTitleCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _receivableVoucherLineRepository.GetListAsync(
            predicate,
            x => x.AccountTitleCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ReceivableVoucherCode,
            DictLabel = e.AccountTitleCode ?? e.ReceivableVoucherCode,
        }).ToList();
    }

    /// <summary>
    /// 创建应收凭证明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktReceivableVoucherLineDto> CreateReceivableVoucherLineAsync(TaktReceivableVoucherLineCreateDto dto)
    {
        var entity = dto.Adapt<TaktReceivableVoucherLine>();
        entity.IsObsolete = 0;
        await StampReceivableVoucherLineReceivableVoucherHeaderAsync(entity, dto);
        var isUnique_ix_receivable_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
            _receivableVoucherLineRepository,
            x => x.ReceivableVoucherHeaderId == entity.ReceivableVoucherHeaderId
                && x.LineNumber == entity.LineNumber);
        if (!isUnique_ix_receivable_voucher_line_line_unique)
        {
            throw new TaktBusinessException("应收凭证明细的ReceivableVoucherHeaderId、LineNumber已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _receivableVoucherLineRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ReceivableVoucherHeaderId == entity.ReceivableVoucherHeaderId,
                x => x.LineNumber);
            var businessCode = entity.ReceivableVoucherHeaderId.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _receivableVoucherLineRepository.CreateAsync(entity);
        return await GetReceivableVoucherLineByIdAsync(entity.Id) ?? entity.Adapt<TaktReceivableVoucherLineDto>();
    }

    /// <summary>
    /// 更新应收凭证明细
    /// </summary>
    /// <param name="id">应收凭证明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktReceivableVoucherLineDto> UpdateReceivableVoucherLineAsync(long id, TaktReceivableVoucherLineUpdateDto dto)
    {
        var entity = await _receivableVoucherLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("应收凭证明细不存在");
        }
        dto.Adapt(entity);
        await StampReceivableVoucherLineReceivableVoucherHeaderAsync(entity, dto);
        var isUnique_ix_receivable_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
            _receivableVoucherLineRepository,
            x => x.ReceivableVoucherHeaderId == entity.ReceivableVoucherHeaderId
                && x.LineNumber == entity.LineNumber,
            id);
        if (!isUnique_ix_receivable_voucher_line_line_unique)
        {
            throw new TaktBusinessException("应收凭证明细的ReceivableVoucherHeaderId、LineNumber已存在");
        }
        await _receivableVoucherLineRepository.UpdateAsync(entity);
        return await GetReceivableVoucherLineByIdAsync(id) ?? throw new TaktBusinessException("应收凭证明细不存在");
    }

    /// <summary>
    /// 删除应收凭证明细
    /// </summary>
    /// <param name="id">应收凭证明细ID</param>
    /// <returns>任务</returns>
    public async Task DeleteReceivableVoucherLineByIdAsync(long id)
    {
        var entity = await _receivableVoucherLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("应收凭证明细不存在或已删除");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("应收凭证明细不存在或已删除");
        }
        if (entity.IsObsolete == 1)
        {
            throw new TaktBusinessException("应收凭证明细已作废");
        }
        entity.IsObsolete = 1;
        await _receivableVoucherLineRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 批量删除应收凭证明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteReceivableVoucherLineBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteReceivableVoucherLineByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新应收凭证明细作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktReceivableVoucherLineDto> UpdateReceivableVoucherLineObsoleteAsync(TaktReceivableVoucherLineObsoleteDto dto)
    {
        var entity = await _receivableVoucherLineRepository.GetByIdAsync(dto.ReceivableVoucherLineId);
        if (entity == null)
        {
            throw new TaktBusinessException("应收凭证明细不存在");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("应收凭证明细不存在");
        }
        entity.IsObsolete = dto.IsObsolete;
        await _receivableVoucherLineRepository.UpdateAsync(entity);
        return await GetReceivableVoucherLineByIdAsync(dto.ReceivableVoucherLineId) ?? throw new TaktBusinessException("应收凭证明细不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetReceivableVoucherLineTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktReceivableVoucherLineTemplateDto>(
            sheetName ?? "ReceivableVoucherLineTpl",
            fileName ?? "应收凭证明细导入模板.xlsx");
    }

    /// <summary>
    /// 导入应收凭证明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportReceivableVoucherLineAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktReceivableVoucherLineImportDto>(fileStream, sheetName ?? "ReceivableVoucherLineTpl");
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
                var entity = rows[i].Adapt<TaktReceivableVoucherLine>();
                var importDto = rows[i].Adapt<TaktReceivableVoucherLineCreateDto>();
                await StampReceivableVoucherLineReceivableVoucherHeaderAsync(entity, importDto);
                var importKey = $"{entity.ReceivableVoucherHeaderId}|{entity.LineNumber}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（ReceivableVoucherHeaderId、LineNumber）");
                }
                var isUnique_ix_receivable_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                    _receivableVoucherLineRepository,
                    x => x.ReceivableVoucherHeaderId == entity.ReceivableVoucherHeaderId
                        && x.LineNumber == entity.LineNumber);
                if (!isUnique_ix_receivable_voucher_line_line_unique)
                {
                    throw new TaktBusinessException("应收凭证明细的ReceivableVoucherHeaderId、LineNumber已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _receivableVoucherLineRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ReceivableVoucherHeaderId == entity.ReceivableVoucherHeaderId,
                        x => x.LineNumber);
                    var businessCode = entity.ReceivableVoucherHeaderId.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _receivableVoucherLineRepository.CreateAsync(entity);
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
    /// 导出应收凭证明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportReceivableVoucherLineAsync(TaktReceivableVoucherLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktReceivableVoucherLineQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktReceivableVoucherLineExportDto>(),
                sheetName ?? "ReceivableVoucherLine",
                fileName ?? "应收凭证明细导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _receivableVoucherLineRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktReceivableVoucherLineExportDto>(),
                sheetName ?? "ReceivableVoucherLine",
                fileName ?? "应收凭证明细导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktReceivableVoucherLineExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ReceivableVoucherLine",
            fileName ?? "应收凭证明细导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步应收凭证明细主表外键（ManyToOne → 应收凭证）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampReceivableVoucherLineReceivableVoucherHeaderAsync(TaktReceivableVoucherLine entity, TaktReceivableVoucherLineCreateDto dto)
    {
        if (dto.ReceivableVoucherHeaderId <= 0)
        {
            return;
        }
        var master = await _receivableVoucherHeaderRepository.GetByIdAsync(dto.ReceivableVoucherHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("应收凭证不存在");
        }
        entity.ReceivableVoucherHeaderId = master.Id;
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
        if (string.IsNullOrEmpty(entity.ReceivableVoucherCode))
        {
            entity.ReceivableVoucherCode = master.ReceivableVoucherCode;
        }
        if (string.IsNullOrEmpty(entity.CustomerCode))
        {
            entity.CustomerCode = master.CustomerCode ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.Assignment))
        {
            entity.Assignment = master.Assignment ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.ReferenceCode))
        {
            entity.ReferenceCode = master.ReferenceCode ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.ReceivableVoucherType))
        {
            entity.ReceivableVoucherType = master.ReceivableVoucherType;
        }
        if (string.IsNullOrEmpty(entity.DebitCreditIndicator))
        {
            entity.DebitCreditIndicator = master.DebitCreditIndicator ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.BaseCurrencyCode))
        {
            entity.BaseCurrencyCode = master.BaseCurrencyCode;
        }
        if (string.IsNullOrEmpty(entity.VoucherCurrencyCode))
        {
            entity.VoucherCurrencyCode = master.VoucherCurrencyCode;
        }
        if (string.IsNullOrEmpty(entity.TaxCode))
        {
            entity.TaxCode = master.TaxCode ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.AccountTitleCode))
        {
            entity.AccountTitleCode = master.AccountTitleCode ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.AccountTitleName))
        {
            entity.AccountTitleName = master.AccountTitleName ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.GeneralLedgerCurrencyCode))
        {
            entity.GeneralLedgerCurrencyCode = master.GeneralLedgerCurrencyCode;
        }
        if (string.IsNullOrEmpty(entity.PaymentTerms))
        {
            entity.PaymentTerms = master.PaymentTerms ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.PaymentMethod))
        {
            entity.PaymentMethod = master.PaymentMethod ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.InvoiceReferenceCode))
        {
            entity.InvoiceReferenceCode = master.InvoiceReferenceCode ?? string.Empty;
        }
        if (string.IsNullOrEmpty(entity.BillingVoucherCode))
        {
            entity.BillingVoucherCode = master.BillingVoucherCode ?? string.Empty;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建应收凭证明细查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktReceivableVoucherLine, bool>> QueryExpression(TaktReceivableVoucherLineQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktReceivableVoucherLine>();

        if (queryDto?.IsObsolete.HasValue == true)
        {
            exp = exp.And(x => x.IsObsolete == queryDto.IsObsolete);
        }
        else
        {
            exp = exp.And(x => x.IsObsolete == 0);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ReceivableVoucherCode != null && x.ReceivableVoucherCode.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.ClearingVoucherCode != null && x.ClearingVoucherCode.Contains(keywords))
                || (x.Assignment != null && x.Assignment.Contains(keywords))
                || (x.ReferenceCode != null && x.ReferenceCode.Contains(keywords))
                || (x.ReceivableVoucherType != null && x.ReceivableVoucherType.Contains(keywords))
                || (x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(keywords))
                || (x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(keywords))
                || (x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.LineText != null && x.LineText.Contains(keywords))
                || (x.AccountTitleCode != null && x.AccountTitleCode.Contains(keywords))
                || (x.AccountTitleName != null && x.AccountTitleName.Contains(keywords))
                || (x.GeneralLedgerCurrencyCode != null && x.GeneralLedgerCurrencyCode.Contains(keywords))
                || (x.PaymentTerms != null && x.PaymentTerms.Contains(keywords))
                || (x.PaymentMethod != null && x.PaymentMethod.Contains(keywords))
                || (x.InvoiceReferenceCode != null && x.InvoiceReferenceCode.Contains(keywords))
                || (x.BillingVoucherCode != null && x.BillingVoucherCode.Contains(keywords))
                || (x.CostCenterCode != null && x.CostCenterCode.Contains(keywords))
                || (x.ProfitCenterCode != null && x.ProfitCenterCode.Contains(keywords))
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

        if (queryDto?.ReceivableVoucherHeaderId.HasValue == true)
        {
            var receivableVoucherHeaderId = queryDto.ReceivableVoucherHeaderId.Value;
            exp = exp.And(x => x.ReceivableVoucherHeaderId == receivableVoucherHeaderId);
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ClearingVoucherCode))
        {
            var clearingVoucherCode = queryDto.ClearingVoucherCode;
            exp = exp.And(x => x.ClearingVoucherCode != null && x.ClearingVoucherCode.Contains(clearingVoucherCode));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ReceivableVoucherType))
        {
            var receivableVoucherType = queryDto.ReceivableVoucherType;
            exp = exp.And(x => x.ReceivableVoucherType != null && x.ReceivableVoucherType.Contains(receivableVoucherType));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.LineText))
        {
            var lineText = queryDto.LineText;
            exp = exp.And(x => x.LineText != null && x.LineText.Contains(lineText));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.CostCenterCode))
        {
            var costCenterCode = queryDto.CostCenterCode;
            exp = exp.And(x => x.CostCenterCode != null && x.CostCenterCode.Contains(costCenterCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenterCode))
        {
            var profitCenterCode = queryDto.ProfitCenterCode;
            exp = exp.And(x => x.ProfitCenterCode != null && x.ProfitCenterCode.Contains(profitCenterCode));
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

        if (queryDto?.ClearingDateStart.HasValue == true)
        {
            var clearingDateStart = queryDto.ClearingDateStart.Value;
            exp = exp.And(x => x.ClearingDate >= clearingDateStart);
        }

        if (queryDto?.ClearingDateEnd.HasValue == true)
        {
            var clearingDateEnd = queryDto.ClearingDateEnd.Value;
            exp = exp.And(x => x.ClearingDate <= clearingDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktReceivableVoucherLineQueryDto? queryDto)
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
        if (queryDto.ReceivableVoucherHeaderId.HasValue)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ClearingVoucherCode))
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
        if (!string.IsNullOrWhiteSpace(queryDto.ReceivableVoucherType))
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
        if (!string.IsNullOrWhiteSpace(queryDto.LineText))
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
        if (!string.IsNullOrWhiteSpace(queryDto.CostCenterCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenterCode))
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
        if (queryDto.IsObsolete.HasValue)
        {
            return true;
        }
        if (queryDto.ClearingDateStart.HasValue || queryDto.ClearingDateEnd.HasValue)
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
