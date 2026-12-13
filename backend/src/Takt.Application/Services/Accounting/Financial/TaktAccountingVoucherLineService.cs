// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktAccountingVoucherLineService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：会计凭证明细应用服务实现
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
/// 会计凭证明细应用服务
/// </summary>
public class TaktAccountingVoucherLineService : TaktServiceBase, ITaktAccountingVoucherLineService
{
    private readonly ITaktCompanyRepository<TaktAccountingVoucherLine> _accountingVoucherLineRepository;
    private readonly ITaktCompanyRepository<TaktAccountingVoucherHeader> _accountingVoucherHeaderRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="accountingVoucherLineRepository">会计凭证明细仓储</param>
    /// <param name="accountingVoucherHeaderRepository">会计凭证仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktAccountingVoucherLineService(
        ITaktCompanyRepository<TaktAccountingVoucherLine> accountingVoucherLineRepository,
        ITaktCompanyRepository<TaktAccountingVoucherHeader> accountingVoucherHeaderRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _accountingVoucherLineRepository = accountingVoucherLineRepository;
        _accountingVoucherHeaderRepository = accountingVoucherHeaderRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取会计凭证明细列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktAccountingVoucherLineDto>> GetAccountingVoucherLineListAsync(TaktAccountingVoucherLineQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktAccountingVoucherLineDto>.Create(
                new List<TaktAccountingVoucherLineDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _accountingVoucherLineRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktAccountingVoucherLineDto>.Create(
            data.Adapt<List<TaktAccountingVoucherLineDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取会计凭证明细
    /// </summary>
    /// <param name="id">会计凭证明细ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktAccountingVoucherLineDto?> GetAccountingVoucherLineByIdAsync(long id)
    {
        var entity = await _accountingVoucherLineRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktAccountingVoucherLineDto>();
    }

    /// <summary>
    /// 获取会计凭证明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetAccountingVoucherLineOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktAccountingVoucherLine>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.IsObsolete == 0)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.AccountingVoucherCode != null && x.AccountingVoucherCode.Contains(normalizedKeyword!))
                || (x.AccountTitleName != null && x.AccountTitleName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _accountingVoucherLineRepository.GetListAsync(
            predicate,
            x => x.AccountTitleName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.AccountingVoucherCode,
            DictLabel = e.AccountTitleName ?? e.AccountingVoucherCode,
        }).ToList();
    }

    /// <summary>
    /// 创建会计凭证明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAccountingVoucherLineDto> CreateAccountingVoucherLineAsync(TaktAccountingVoucherLineCreateDto dto)
    {
        var entity = dto.Adapt<TaktAccountingVoucherLine>();
        entity.IsObsolete = 0;
        await StampAccountingVoucherLineAccountingVoucherHeaderAsync(entity, dto);
        var isUnique_ix_accounting_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
            _accountingVoucherLineRepository,
            x => x.AccountingVoucherHeaderId == entity.AccountingVoucherHeaderId
                && x.LineNumber == entity.LineNumber);
        if (!isUnique_ix_accounting_voucher_line_line_unique)
        {
            throw new TaktBusinessException("会计凭证明细的AccountingVoucherHeaderId、LineNumber已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _accountingVoucherLineRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.AccountingVoucherHeaderId == entity.AccountingVoucherHeaderId,
                x => x.LineNumber);
            var businessCode = entity.AccountingVoucherHeaderId.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _accountingVoucherLineRepository.CreateAsync(entity);
        return await GetAccountingVoucherLineByIdAsync(entity.Id) ?? entity.Adapt<TaktAccountingVoucherLineDto>();
    }

    /// <summary>
    /// 更新会计凭证明细
    /// </summary>
    /// <param name="id">会计凭证明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAccountingVoucherLineDto> UpdateAccountingVoucherLineAsync(long id, TaktAccountingVoucherLineUpdateDto dto)
    {
        var entity = await _accountingVoucherLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("会计凭证明细不存在");
        }
        dto.Adapt(entity);
        await StampAccountingVoucherLineAccountingVoucherHeaderAsync(entity, dto);
        var isUnique_ix_accounting_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
            _accountingVoucherLineRepository,
            x => x.AccountingVoucherHeaderId == entity.AccountingVoucherHeaderId
                && x.LineNumber == entity.LineNumber,
            id);
        if (!isUnique_ix_accounting_voucher_line_line_unique)
        {
            throw new TaktBusinessException("会计凭证明细的AccountingVoucherHeaderId、LineNumber已存在");
        }
        await _accountingVoucherLineRepository.UpdateAsync(entity);
        return await GetAccountingVoucherLineByIdAsync(id) ?? throw new TaktBusinessException("会计凭证明细不存在");
    }

    /// <summary>
    /// 删除会计凭证明细
    /// </summary>
    /// <param name="id">会计凭证明细ID</param>
    /// <returns>任务</returns>
    public async Task DeleteAccountingVoucherLineByIdAsync(long id)
    {
        var entity = await _accountingVoucherLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("会计凭证明细不存在或已删除");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("会计凭证明细不存在或已删除");
        }
        if (entity.IsObsolete == 1)
        {
            throw new TaktBusinessException("会计凭证明细已作废");
        }
        entity.IsObsolete = 1;
        await _accountingVoucherLineRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 批量删除会计凭证明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteAccountingVoucherLineBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteAccountingVoucherLineByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新会计凭证明细作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAccountingVoucherLineDto> UpdateAccountingVoucherLineObsoleteAsync(TaktAccountingVoucherLineObsoleteDto dto)
    {
        var entity = await _accountingVoucherLineRepository.GetByIdAsync(dto.AccountingVoucherLineId);
        if (entity == null)
        {
            throw new TaktBusinessException("会计凭证明细不存在");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("会计凭证明细不存在");
        }
        entity.IsObsolete = dto.IsObsolete;
        await _accountingVoucherLineRepository.UpdateAsync(entity);
        return await GetAccountingVoucherLineByIdAsync(dto.AccountingVoucherLineId) ?? throw new TaktBusinessException("会计凭证明细不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetAccountingVoucherLineTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktAccountingVoucherLineTemplateDto>(
            sheetName ?? "AccountingVoucherLineTpl",
            fileName ?? "会计凭证明细导入模板.xlsx");
    }

    /// <summary>
    /// 导入会计凭证明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportAccountingVoucherLineAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktAccountingVoucherLineImportDto>(fileStream, sheetName ?? "AccountingVoucherLineTpl");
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
                var entity = rows[i].Adapt<TaktAccountingVoucherLine>();
                var importDto = rows[i].Adapt<TaktAccountingVoucherLineCreateDto>();
                await StampAccountingVoucherLineAccountingVoucherHeaderAsync(entity, importDto);
                var importKey = $"{entity.AccountingVoucherHeaderId}|{entity.LineNumber}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（AccountingVoucherHeaderId、LineNumber）");
                }
                var isUnique_ix_accounting_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                    _accountingVoucherLineRepository,
                    x => x.AccountingVoucherHeaderId == entity.AccountingVoucherHeaderId
                        && x.LineNumber == entity.LineNumber);
                if (!isUnique_ix_accounting_voucher_line_line_unique)
                {
                    throw new TaktBusinessException("会计凭证明细的AccountingVoucherHeaderId、LineNumber已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _accountingVoucherLineRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.AccountingVoucherHeaderId == entity.AccountingVoucherHeaderId,
                        x => x.LineNumber);
                    var businessCode = entity.AccountingVoucherHeaderId.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _accountingVoucherLineRepository.CreateAsync(entity);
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
    /// 导出会计凭证明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportAccountingVoucherLineAsync(TaktAccountingVoucherLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktAccountingVoucherLineQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktAccountingVoucherLineExportDto>(),
                sheetName ?? "AccountingVoucherLine",
                fileName ?? "会计凭证明细导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _accountingVoucherLineRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktAccountingVoucherLineExportDto>(),
                sheetName ?? "AccountingVoucherLine",
                fileName ?? "会计凭证明细导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktAccountingVoucherLineExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "AccountingVoucherLine",
            fileName ?? "会计凭证明细导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步会计凭证明细主表外键（ManyToOne → 会计凭证）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampAccountingVoucherLineAccountingVoucherHeaderAsync(TaktAccountingVoucherLine entity, TaktAccountingVoucherLineCreateDto dto)
    {
        if (dto.AccountingVoucherHeaderId <= 0)
        {
            return;
        }
        var master = await _accountingVoucherHeaderRepository.GetByIdAsync(dto.AccountingVoucherHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("会计凭证不存在");
        }
        entity.AccountingVoucherHeaderId = master.Id;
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
        if (string.IsNullOrEmpty(entity.AccountingVoucherCode))
        {
            entity.AccountingVoucherCode = master.AccountingVoucherCode;
        }
        if (string.IsNullOrEmpty(entity.VoucherCurrencyCode))
        {
            entity.VoucherCurrencyCode = master.VoucherCurrencyCode;
        }
        if (string.IsNullOrEmpty(entity.BaseCurrencyCode))
        {
            entity.BaseCurrencyCode = master.BaseCurrencyCode;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建会计凭证明细查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktAccountingVoucherLine, bool>> QueryExpression(TaktAccountingVoucherLineQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktAccountingVoucherLine>();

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
                || (x.AccountingVoucherCode != null && x.AccountingVoucherCode.Contains(keywords))
                || (x.ClearingVoucherCode != null && x.ClearingVoucherCode.Contains(keywords))
                || (x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(keywords))
                || (x.AccountType != null && x.AccountType.Contains(keywords))
                || (x.AccountTitleCode != null && x.AccountTitleCode.Contains(keywords))
                || (x.AccountTitleName != null && x.AccountTitleName.Contains(keywords))
                || (x.GeneralLedgerCurrencyCode != null && x.GeneralLedgerCurrencyCode.Contains(keywords))
                || (x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(keywords))
                || (x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.BaseUnit != null && x.BaseUnit.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.PaymentTerms != null && x.PaymentTerms.Contains(keywords))
                || (x.PaymentMethod != null && x.PaymentMethod.Contains(keywords))
                || (x.LineText != null && x.LineText.Contains(keywords))
                || (x.InvoiceReferenceCode != null && x.InvoiceReferenceCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.CostCenterCode != null && x.CostCenterCode.Contains(keywords))
                || (x.ProfitCenterCode != null && x.ProfitCenterCode.Contains(keywords))
                || (x.CostElementCode != null && x.CostElementCode.Contains(keywords))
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

        if (queryDto?.AccountingVoucherHeaderId.HasValue == true)
        {
            var accountingVoucherHeaderId = queryDto.AccountingVoucherHeaderId.Value;
            exp = exp.And(x => x.AccountingVoucherHeaderId == accountingVoucherHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountingVoucherCode))
        {
            var accountingVoucherCode = queryDto.AccountingVoucherCode;
            exp = exp.And(x => x.AccountingVoucherCode != null && x.AccountingVoucherCode.Contains(accountingVoucherCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ClearingVoucherCode))
        {
            var clearingVoucherCode = queryDto.ClearingVoucherCode;
            exp = exp.And(x => x.ClearingVoucherCode != null && x.ClearingVoucherCode.Contains(clearingVoucherCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DebitCreditIndicator))
        {
            var debitCreditIndicator = queryDto.DebitCreditIndicator;
            exp = exp.And(x => x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(debitCreditIndicator));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountType))
        {
            var accountType = queryDto.AccountType;
            exp = exp.And(x => x.AccountType != null && x.AccountType.Contains(accountType));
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

        if (queryDto?.IsBs.HasValue == true)
        {
            var isBs = queryDto.IsBs.Value;
            exp = exp.And(x => x.IsBs == isBs);
        }

        if (queryDto?.IsPl.HasValue == true)
        {
            var isPl = queryDto.IsPl.Value;
            exp = exp.And(x => x.IsPl == isPl);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialCode))
        {
            var materialCode = queryDto.MaterialCode;
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(materialCode));
        }

        if (queryDto?.Quantity.HasValue == true)
        {
            var quantity = queryDto.Quantity.Value;
            exp = exp.And(x => x.Quantity == quantity);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BaseUnit))
        {
            var baseUnit = queryDto.BaseUnit;
            exp = exp.And(x => x.BaseUnit != null && x.BaseUnit.Contains(baseUnit));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerCode))
        {
            var customerCode = queryDto.CustomerCode;
            exp = exp.And(x => x.CustomerCode != null && x.CustomerCode.Contains(customerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierCode))
        {
            var supplierCode = queryDto.SupplierCode;
            exp = exp.And(x => x.SupplierCode != null && x.SupplierCode.Contains(supplierCode));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.LineText))
        {
            var lineText = queryDto.LineText;
            exp = exp.And(x => x.LineText != null && x.LineText.Contains(lineText));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InvoiceReferenceCode))
        {
            var invoiceReferenceCode = queryDto.InvoiceReferenceCode;
            exp = exp.And(x => x.InvoiceReferenceCode != null && x.InvoiceReferenceCode.Contains(invoiceReferenceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxCode))
        {
            var taxCode = queryDto.TaxCode;
            exp = exp.And(x => x.TaxCode != null && x.TaxCode.Contains(taxCode));
        }

        if (queryDto?.NetAmount.HasValue == true)
        {
            var netAmount = queryDto.NetAmount.Value;
            exp = exp.And(x => x.NetAmount == netAmount);
        }

        if (queryDto?.TaxAmount.HasValue == true)
        {
            var taxAmount = queryDto.TaxAmount.Value;
            exp = exp.And(x => x.TaxAmount == taxAmount);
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

        if (!string.IsNullOrWhiteSpace(queryDto?.CostElementCode))
        {
            var costElementCode = queryDto.CostElementCode;
            exp = exp.And(x => x.CostElementCode != null && x.CostElementCode.Contains(costElementCode));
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

        if (queryDto?.ClearingEntryDateStart.HasValue == true)
        {
            var clearingEntryDateStart = queryDto.ClearingEntryDateStart.Value;
            exp = exp.And(x => x.ClearingEntryDate >= clearingEntryDateStart);
        }

        if (queryDto?.ClearingEntryDateEnd.HasValue == true)
        {
            var clearingEntryDateEnd = queryDto.ClearingEntryDateEnd.Value;
            exp = exp.And(x => x.ClearingEntryDate <= clearingEntryDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktAccountingVoucherLineQueryDto? queryDto)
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
        if (queryDto.AccountingVoucherHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountingVoucherCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ClearingVoucherCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DebitCreditIndicator))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountType))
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
        if (queryDto.VoucherAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VoucherCurrencyCode))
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
        if (queryDto.IsBs.HasValue)
        {
            return true;
        }
        if (queryDto.IsPl.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            return true;
        }
        if (queryDto.Quantity.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BaseUnit))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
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
        if (!string.IsNullOrWhiteSpace(queryDto.LineText))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InvoiceReferenceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxCode))
        {
            return true;
        }
        if (queryDto.NetAmount.HasValue)
        {
            return true;
        }
        if (queryDto.TaxAmount.HasValue)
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
        if (!string.IsNullOrWhiteSpace(queryDto.CostElementCode))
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
        if (queryDto.ClearingEntryDateStart.HasValue || queryDto.ClearingEntryDateEnd.HasValue)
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
