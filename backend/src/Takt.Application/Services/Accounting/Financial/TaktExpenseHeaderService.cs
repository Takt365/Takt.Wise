// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktExpenseHeaderService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：费用单应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Application.Services.Workflow.FlowEngine;
using Takt.Application.Services.Workflow.FlowEngine.Business;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Workflow;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Enums;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Accounting.Financial;

/// <summary>
/// 费用单应用服务
/// </summary>
public class TaktExpenseHeaderService : TaktServiceBase, ITaktExpenseHeaderService
{
    private const string ExpenseRelatedTableName = "takt_accounting_financial_expense_header";
    private const string ExpenseProcessKey = "Expense";

    private readonly ITaktApprovalRepository<TaktExpenseHeader> _expenseRepository;
    private readonly ITaktCompanyRepository<TaktExpenseLine> _expenseLineRepository;
    private readonly ITaktCompanyRepository<TaktFlowInstance> _flowInstanceRepository;
    private readonly TaktApprovalFlowSubmitService _approvalFlowSubmitService;
    private readonly ITaktFlowEngineService _flowEngineService;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="expenseRepository">费用单仓储</param>
    /// <param name="expenseLineRepository">ExpenseLine仓储</param>
    /// <param name="flowInstanceRepository">流程实例仓储</param>
    /// <param name="approvalFlowSubmitService">按表提交审批</param>
    /// <param name="flowEngineService">流程引擎</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktExpenseHeaderService(
        ITaktApprovalRepository<TaktExpenseHeader> expenseRepository,
        ITaktCompanyRepository<TaktExpenseLine> expenseLineRepository,
        ITaktCompanyRepository<TaktFlowInstance> flowInstanceRepository,
        TaktApprovalFlowSubmitService approvalFlowSubmitService,
        ITaktFlowEngineService flowEngineService,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _expenseRepository = expenseRepository;
        _expenseLineRepository = expenseLineRepository;
        _flowInstanceRepository = flowInstanceRepository;
        _approvalFlowSubmitService = approvalFlowSubmitService;
        _flowEngineService = flowEngineService;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取费用单列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktExpenseHeaderDto>> GetExpenseHeaderListAsync(TaktExpenseHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktExpenseHeaderDto>.Create(
                new List<TaktExpenseHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _expenseRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktExpenseHeaderDto>.Create(
            data.Adapt<List<TaktExpenseHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取费用单
    /// </summary>
    /// <param name="id">费用单ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktExpenseHeaderDto?> GetExpenseHeaderByIdAsync(long id)
    {
        var entity = await _expenseRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktExpenseHeaderDto>();
        await FillExpenseHeaderLinesAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取费用单选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetExpenseHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _expenseRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ExpenseStatus == 1,
            x => x.ExpenseCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ExpenseCode,
            DictLabel = e.ExpenseCode,
        }).ToList();
    }

    /// <summary>
    /// 创建费用单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktExpenseHeaderDto> CreateExpenseHeaderAsync(TaktExpenseHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktExpenseHeader>();
        var isUnique_ix_expense_code_unique = await _uniqueValidator.IsUniqueAsync(
            _expenseRepository,
            x => x.ExpenseCode == entity.ExpenseCode);
        if (!isUnique_ix_expense_code_unique)
        {
            throw new TaktBusinessException("费用单的ExpenseCode已存在");
        }
        entity = await _expenseRepository.CreateAsync(entity);
                await SaveExpenseHeaderChildrenAsync(entity, dto);
        return await GetExpenseHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktExpenseHeaderDto>();
    }

    /// <summary>
    /// 更新费用单
    /// </summary>
    /// <param name="id">费用单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktExpenseHeaderDto> UpdateExpenseHeaderAsync(long id, TaktExpenseHeaderUpdateDto dto)
    {
        var entity = await _expenseRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("费用单不存在");
        }
        if (entity.ApprovalStatus == (int)TaktApprovalStatus.InProgress
            || entity.ApprovalStatus == (int)TaktApprovalStatus.Approved)
        {
            throw new TaktBusinessException("审批中或已通过的费用单不可修改，请先撤回或新建");
        }
        dto.Adapt(entity);
        var isUnique_ix_expense_code_unique = await _uniqueValidator.IsUniqueAsync(
            _expenseRepository,
            x => x.ExpenseCode == entity.ExpenseCode,
            id);
        if (!isUnique_ix_expense_code_unique)
        {
            throw new TaktBusinessException("费用单的ExpenseCode已存在");
        }
        await _expenseRepository.UpdateAsync(entity);
                await SaveExpenseHeaderChildrenAsync(entity, dto);
        return await GetExpenseHeaderByIdAsync(id) ?? throw new TaktBusinessException("费用单不存在");
    }

    /// <summary>
    /// 删除费用单
    /// </summary>
    /// <param name="id">费用单ID</param>
    /// <returns>任务</returns>
    public async Task DeleteExpenseHeaderByIdAsync(long id)
    {
        var entity = await _expenseRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("费用单不存在或已删除");
        }
        await _expenseLineRepository.DeleteAsync(x => x.ExpenseHeaderId == entity.Id);
        var deleted = await _expenseRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("费用单不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除费用单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteExpenseHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteExpenseHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新费用单状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktExpenseHeaderDto> UpdateExpenseHeaderStatusAsync(TaktExpenseHeaderStatusDto dto)
    {
        var entity = await _expenseRepository.GetByIdAsync(dto.ExpenseHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("费用单不存在");
        }
        entity.ExpenseStatus = dto.ExpenseStatus;
        await _expenseRepository.UpdateAsync(entity);
        return await GetExpenseHeaderByIdAsync(dto.ExpenseHeaderId) ?? throw new TaktBusinessException("费用单不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetExpenseHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktExpenseHeaderTemplateDto>(
            sheetName ?? "ExpenseHeaderTpl",
            fileName ?? "费用单导入模板.xlsx");
    }

    /// <summary>
    /// 导入费用单
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportExpenseHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktExpenseHeaderImportDto>(fileStream, sheetName ?? "ExpenseHeaderTpl");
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
                var entity = rows[i].Adapt<TaktExpenseHeader>();
                var importKey = $"{entity.ExpenseCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（ExpenseCode）");
                }
                var isUnique_ix_expense_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _expenseRepository,
                    x => x.ExpenseCode == entity.ExpenseCode);
                if (!isUnique_ix_expense_code_unique)
                {
                    throw new TaktBusinessException("费用单的ExpenseCode已存在");
                }
                await _expenseRepository.CreateAsync(entity);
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
    /// 导出费用单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportExpenseHeaderAsync(TaktExpenseHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktExpenseHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktExpenseHeaderExportDto>(),
                sheetName ?? "ExpenseHeader",
                fileName ?? "费用单导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _expenseRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktExpenseHeaderExportDto>(),
                sheetName ?? "ExpenseHeader",
                fileName ?? "费用单导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktExpenseHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ExpenseHeader",
            fileName ?? "费用单导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废费用单明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="expenseHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkExpenseHeaderLinesObsoleteAsync(long expenseHeaderId)
    {
        if (expenseHeaderId <= 0)
        {
            return;
        }
        var rows = await _expenseLineRepository.GetListAsync(
            x => x.ExpenseHeaderId == expenseHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _expenseLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充费用单详情（加载 OneToMany 子表：费用单明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillExpenseHeaderLinesAsync(TaktExpenseHeaderDto dto, TaktExpenseHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 费用单明细 → dto.ExpenseLines（含作废行）
        var expenselines = await _expenseLineRepository.GetListAsync(x => x.ExpenseHeaderId == entity.Id);
        dto.ExpenseLines = expenselines.Adapt<List<TaktExpenseLineDto>>();
    }

    /// <summary>
    /// 保存费用单子表级联（费用单明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveExpenseHeaderChildrenAsync(TaktExpenseHeader entity, TaktExpenseHeaderCreateDto dto)
    {
        // 费用单明细（ExpenseLines）
        List<TaktExpenseLineUpdateDto>? expenseLinesForSave;
        if (dto is TaktExpenseHeaderUpdateDto updateDtoForExpenseLines && updateDtoForExpenseLines.ExpenseLines != null)
        {
            expenseLinesForSave = updateDtoForExpenseLines.ExpenseLines;
        }
        else if (dto.ExpenseLines != null)
        {
            expenseLinesForSave = dto.ExpenseLines.Adapt<List<TaktExpenseLineUpdateDto>>();
        }
        else
        {
            expenseLinesForSave = null;
        }
        if (expenseLinesForSave is not { Count: > 0 })
        {
            await MarkExpenseHeaderLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _expenseLineRepository.GetListAsync(x => x.ExpenseHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktExpenseLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < expenseLinesForSave.Count; i++)
            {
                var childDto = expenseLinesForSave[i];
                childDto.ExpenseHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.ExpenseCode = entity.ExpenseCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("费用单明细第{i + 1}项与本次提交的其他项重复（CompanyCode、ExpenseHeaderId、LineNumber）");
                }
                if (childDto.ExpenseLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.ExpenseLineId, out var target))
                    {
                        throw new TaktBusinessException("费用单明细不存在（ExpenseLineId={childDto.ExpenseLineId}）");
                    }
                    if (target.ExpenseHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("费用单明细不属于当前主表（ExpenseLineId={childDto.ExpenseLineId}）");
                    }
                    submittedIds.Add(childDto.ExpenseLineId);
                    var isUniqueUpdate_ix_expense_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _expenseLineRepository,
                        x => x.ExpenseHeaderId == x.ExpenseHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.ExpenseLineId);
                    if (!isUniqueUpdate_ix_expense_line_line_unique)
                    {
                        throw new TaktBusinessException("费用单明细的ExpenseHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.ExpenseLineId;
                    target.ExpenseHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _expenseLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_expense_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _expenseLineRepository,
                        x => x.ExpenseHeaderId == x.ExpenseHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_expense_line_line_unique)
                    {
                        throw new TaktBusinessException("费用单明细的ExpenseHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktExpenseLine>();
                    child.Id = 0;
                    child.ExpenseHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _expenseLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.ExpenseCode) ? entity.ExpenseCode : entity.Id.ToString();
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
                await _expenseLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建费用单查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktExpenseHeader, bool>> QueryExpression(TaktExpenseHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktExpenseHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ExpenseCode != null && x.ExpenseCode.Contains(keywords))
                || (x.ExpenseTitle != null && x.ExpenseTitle.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.SupplierName1 != null && x.SupplierName1.Contains(keywords))
                || (x.ApplicantName != null && x.ApplicantName.Contains(keywords))
                || (x.ApplicationDeptName != null && x.ApplicationDeptName.Contains(keywords))
                || (x.CostBearerDeptName != null && x.CostBearerDeptName.Contains(keywords))
                || (x.CostCenter != null && x.CostCenter.Contains(keywords))
                || (x.PurchaseOrderCode != null && x.PurchaseOrderCode.Contains(keywords))
                || (x.PurchaseRequestCode != null && x.PurchaseRequestCode.Contains(keywords))
                || (x.ApplicationReason != null && x.ApplicationReason.Contains(keywords))
                || (x.FileName != null && x.FileName.Contains(keywords))
                || (x.AccessUrl != null && x.AccessUrl.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ExpenseCode))
        {
            var expenseCode = queryDto.ExpenseCode;
            exp = exp.And(x => x.ExpenseCode != null && x.ExpenseCode.Contains(expenseCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ExpenseTitle))
        {
            var expenseTitle = queryDto.ExpenseTitle;
            exp = exp.And(x => x.ExpenseTitle != null && x.ExpenseTitle.Contains(expenseTitle));
        }

        if (queryDto?.ExpenseType.HasValue == true)
        {
            var expenseType = queryDto.ExpenseType.Value;
            exp = exp.And(x => x.ExpenseType == expenseType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierCode))
        {
            var supplierCode = queryDto.SupplierCode;
            exp = exp.And(x => x.SupplierCode != null && x.SupplierCode.Contains(supplierCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierName1))
        {
            var supplierName1 = queryDto.SupplierName1;
            exp = exp.And(x => x.SupplierName1 != null && x.SupplierName1.Contains(supplierName1));
        }

        if (queryDto?.ApplicantBy.HasValue == true)
        {
            var applicantBy = queryDto.ApplicantBy.Value;
            exp = exp.And(x => x.ApplicantBy == applicantBy);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ApplicantName))
        {
            var applicantName = queryDto.ApplicantName;
            exp = exp.And(x => x.ApplicantName != null && x.ApplicantName.Contains(applicantName));
        }

        if (queryDto?.ApplicationDeptId.HasValue == true)
        {
            var applicationDeptId = queryDto.ApplicationDeptId.Value;
            exp = exp.And(x => x.ApplicationDeptId == applicationDeptId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ApplicationDeptName))
        {
            var applicationDeptName = queryDto.ApplicationDeptName;
            exp = exp.And(x => x.ApplicationDeptName != null && x.ApplicationDeptName.Contains(applicationDeptName));
        }

        if (queryDto?.CostBearerDeptId.HasValue == true)
        {
            var costBearerDeptId = queryDto.CostBearerDeptId.Value;
            exp = exp.And(x => x.CostBearerDeptId == costBearerDeptId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CostBearerDeptName))
        {
            var costBearerDeptName = queryDto.CostBearerDeptName;
            exp = exp.And(x => x.CostBearerDeptName != null && x.CostBearerDeptName.Contains(costBearerDeptName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CostCenter))
        {
            var costCenter = queryDto.CostCenter;
            exp = exp.And(x => x.CostCenter != null && x.CostCenter.Contains(costCenter));
        }

        if (queryDto?.CountersignHeaderId.HasValue == true)
        {
            var countersignHeaderId = queryDto.CountersignHeaderId.Value;
            exp = exp.And(x => x.CountersignHeaderId == countersignHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseOrderCode))
        {
            var purchaseOrderCode = queryDto.PurchaseOrderCode;
            exp = exp.And(x => x.PurchaseOrderCode != null && x.PurchaseOrderCode.Contains(purchaseOrderCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseRequestCode))
        {
            var purchaseRequestCode = queryDto.PurchaseRequestCode;
            exp = exp.And(x => x.PurchaseRequestCode != null && x.PurchaseRequestCode.Contains(purchaseRequestCode));
        }

        if (queryDto?.ExpenseAmount.HasValue == true)
        {
            var expenseAmount = queryDto.ExpenseAmount.Value;
            exp = exp.And(x => x.ExpenseAmount == expenseAmount);
        }

        if (queryDto?.TaxRate.HasValue == true)
        {
            var taxRate = queryDto.TaxRate.Value;
            exp = exp.And(x => x.TaxRate == taxRate);
        }

        if (queryDto?.TaxAmount.HasValue == true)
        {
            var taxAmount = queryDto.TaxAmount.Value;
            exp = exp.And(x => x.TaxAmount == taxAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ApplicationReason))
        {
            var applicationReason = queryDto.ApplicationReason;
            exp = exp.And(x => x.ApplicationReason != null && x.ApplicationReason.Contains(applicationReason));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.FileName))
        {
            var fileName = queryDto.FileName;
            exp = exp.And(x => x.FileName != null && x.FileName.Contains(fileName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccessUrl))
        {
            var accessUrl = queryDto.AccessUrl;
            exp = exp.And(x => x.AccessUrl != null && x.AccessUrl.Contains(accessUrl));
        }

        if (queryDto?.ExpenseStatus.HasValue == true)
        {
            var expenseStatus = queryDto.ExpenseStatus.Value;
            exp = exp.And(x => x.ExpenseStatus == expenseStatus);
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

        if (queryDto?.ExpenseDateStart.HasValue == true)
        {
            var expenseDateStart = queryDto.ExpenseDateStart.Value;
            exp = exp.And(x => x.ExpenseDate >= expenseDateStart);
        }

        if (queryDto?.ExpenseDateEnd.HasValue == true)
        {
            var expenseDateEnd = queryDto.ExpenseDateEnd.Value;
            exp = exp.And(x => x.ExpenseDate <= expenseDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktExpenseHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ExpenseCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ExpenseTitle))
        {
            return true;
        }
        if (queryDto.ExpenseType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierName1))
        {
            return true;
        }
        if (queryDto.ApplicantBy.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ApplicantName))
        {
            return true;
        }
        if (queryDto.ApplicationDeptId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ApplicationDeptName))
        {
            return true;
        }
        if (queryDto.CostBearerDeptId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CostBearerDeptName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CostCenter))
        {
            return true;
        }
        if (queryDto.CountersignHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseOrderCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseRequestCode))
        {
            return true;
        }
        if (queryDto.ExpenseAmount.HasValue)
        {
            return true;
        }
        if (queryDto.TaxRate.HasValue)
        {
            return true;
        }
        if (queryDto.TaxAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ApplicationReason))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.FileName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccessUrl))
        {
            return true;
        }
        if (queryDto.ExpenseStatus.HasValue)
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
        if (queryDto.ExpenseDateStart.HasValue || queryDto.ExpenseDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 提交费用单审批（ProcessKey=Expense）
    /// </summary>
    /// <param name="id">费用单主键</param>
    /// <returns>提交后的费用单 DTO</returns>
    public async Task<TaktExpenseHeaderDto> SubmitExpenseHeaderForApprovalAsync(long id)
    {
        EnsureThreeLayerContext();
        var entity = await _expenseRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("费用单不存在");
        }
        if (entity.ApprovalStatus == (int)TaktApprovalStatus.InProgress)
        {
            throw new TaktBusinessException("费用单审批中，请勿重复提交");
        }
        if (entity.ApprovalStatus == (int)TaktApprovalStatus.Approved)
        {
            throw new TaktBusinessException("费用单已审批通过");
        }
        var lines = await _expenseLineRepository.GetListAsync(x =>
            x.ExpenseHeaderId == id && x.IsObsolete == 0);
        if (lines == null || lines.Count == 0)
        {
            throw new TaktBusinessException("请先维护费用明细后再提交审批");
        }
        // 状态/FlowInstanceId 由引擎 OnFlowStartedAsync 通用回写（RelatedFormField.business）
        await _approvalFlowSubmitService.SubmitForApprovalByTableAsync(
            ExpenseRelatedTableName,
            id,
            ExpenseProcessKey);
        return await GetExpenseHeaderByIdAsync(id) ?? throw new TaktBusinessException("费用单不存在");
    }

    /// <summary>
    /// 撤回费用单审批（运行中 → 草稿）
    /// </summary>
    /// <param name="id">费用单主键</param>
    /// <returns>撤回后的费用单 DTO</returns>
    public async Task<TaktExpenseHeaderDto> WithdrawExpenseHeaderAsync(long id)
    {
        EnsureThreeLayerContext();
        var entity = await _expenseRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("费用单不存在");
        }
        if (!entity.FlowInstanceId.HasValue || entity.FlowInstanceId.Value <= 0)
        {
            throw new TaktBusinessException("未关联流程实例，无法撤回");
        }
        if (entity.ApprovalStatus != (int)TaktApprovalStatus.InProgress)
        {
            throw new TaktBusinessException("仅审批中的费用单可撤回");
        }
        var instance = await _flowInstanceRepository.GetByIdAsync(entity.FlowInstanceId.Value);
        if (instance == null || instance.TenantCode != CurrentTenantCode || instance.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("流程实例不存在");
        }
        // ApprovalStatus/expense_status 由引擎 OnFlowWithdrawnToDraftAsync 通用回写
        await _flowEngineService.RevokeFlowInstanceAsync(instance.InstanceCode);
        return await GetExpenseHeaderByIdAsync(id) ?? throw new TaktBusinessException("费用单不存在");
    }
}
