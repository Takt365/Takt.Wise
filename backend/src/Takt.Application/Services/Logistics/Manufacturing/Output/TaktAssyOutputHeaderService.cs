// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Output
// 文件名称：TaktAssyOutputHeaderService.cs
// 创建时间：2026-07-06
// 创建人：Takt365(Cursor AI)
// 功能描述：组立日报应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Output;
using Takt.Application.Services.Logistics.Manufacturing.Defect;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Manufacturing.Defect;
using Takt.Domain.Entities.Logistics.Manufacturing.Output;
using Takt.Domain.Entities.Logistics.Manufacturing.Aps;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Output;

/// <summary>
/// 组立日报应用服务
/// </summary>
public class TaktAssyOutputHeaderService : TaktServiceBase, ITaktAssyOutputHeaderService
{
    private readonly ITaktCompanyRepository<TaktAssyOutputHeader> _assyOutputHeaderRepository;
    private readonly ITaktCompanyRepository<TaktAssyOutputLine> _assyOutputLineRepository;
    private readonly ITaktCompanyRepository<TaktAssyDefectHeader> _assyDefectHeaderRepository;
    private readonly ITaktCompanyRepository<TaktAssyDefectLine> _assyDefectLineRepository;
    private readonly ITaktCompanyRepository<TaktAssyOrderDefect> _assyOrderDefectRepository;
    private readonly ITaktCompanyRepository<TaktAssyBatchDefect> _assyBatchDefectRepository;
    private readonly ITaktCompanyRepository<TaktStandardOperationRate> _standardOperationRateRepository;
    private readonly ITaktApprovalRepository<TaktStandardOperationTime> _standardOperationTimeRepository;
    private readonly ITaktCompanyRepository<TaktProductionOrder> _productionOrderRepository;
    private readonly ITaktCompanyRepository<TaktProductionChangeover> _productionChangeoverRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="assyOutputHeaderRepository">组立日报仓储</param>
    /// <param name="assyOutputLineRepository">AssyOutputLine仓储</param>
    /// <param name="assyDefectHeaderRepository">组立不良日报仓储</param>
    /// <param name="assyDefectLineRepository">组立不良明细仓储</param>
    /// <param name="assyOrderDefectRepository">工单不良统计仓储</param>
    /// <param name="assyBatchDefectRepository">批量不良统计仓储</param>
    /// <param name="standardOperationRateRepository">标准生产稼动率仓储</param>
    /// <param name="standardOperationTimeRepository">标准工时仓储</param>
    /// <param name="productionOrderRepository">生产工单仓储</param>
    /// <param name="productionChangeoverRepository">生产切换记录仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktAssyOutputHeaderService(
        ITaktCompanyRepository<TaktAssyOutputHeader> assyOutputHeaderRepository,
        ITaktCompanyRepository<TaktAssyOutputLine> assyOutputLineRepository,
        ITaktCompanyRepository<TaktAssyDefectHeader> assyDefectHeaderRepository,
        ITaktCompanyRepository<TaktAssyDefectLine> assyDefectLineRepository,
        ITaktCompanyRepository<TaktAssyOrderDefect> assyOrderDefectRepository,
        ITaktCompanyRepository<TaktAssyBatchDefect> assyBatchDefectRepository,
        ITaktCompanyRepository<TaktStandardOperationRate> standardOperationRateRepository,
        ITaktApprovalRepository<TaktStandardOperationTime> standardOperationTimeRepository,
        ITaktCompanyRepository<TaktProductionOrder> productionOrderRepository,
        ITaktCompanyRepository<TaktProductionChangeover> productionChangeoverRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _assyOutputHeaderRepository = assyOutputHeaderRepository;
        _assyOutputLineRepository = assyOutputLineRepository;
        _assyDefectHeaderRepository = assyDefectHeaderRepository;
        _assyDefectLineRepository = assyDefectLineRepository;
        _assyOrderDefectRepository = assyOrderDefectRepository;
        _assyBatchDefectRepository = assyBatchDefectRepository;
        _standardOperationRateRepository = standardOperationRateRepository;
        _standardOperationTimeRepository = standardOperationTimeRepository;
        _productionOrderRepository = productionOrderRepository;
        _productionChangeoverRepository = productionChangeoverRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取组立日报列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktAssyOutputHeaderDto>> GetAssyOutputHeaderListAsync(TaktAssyOutputHeaderQueryDto queryDto)
    {
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _assyOutputHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktAssyOutputHeaderDto>.Create(
            data.Adapt<List<TaktAssyOutputHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取组立日报
    /// </summary>
    /// <param name="id">组立日报ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktAssyOutputHeaderDto?> GetAssyOutputHeaderByIdAsync(long id)
    {
        var entity = await _assyOutputHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktAssyOutputHeaderDto>();
        await FillAssyOutputHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取组立日报选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetAssyOutputHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _assyOutputHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.PlantCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.Id,
            DictLabel = e.PlantCode ?? e.Id.ToString(),
        }).ToList();
    }

    /// <summary>
    /// 获取组立日报新增时固定的生产时段列表（13 条）
    /// </summary>
    /// <returns>生产时段字符串列表</returns>
    public Task<IReadOnlyList<string>> GetAssyOutputHeaderDefaultTimePeriodsAsync()
    {
        IReadOnlyList<string> periods = TaktAssyOutputHeaderTimePeriodConstants.DefaultTimePeriods;
        return Task.FromResult(periods);
    }

    /// <summary>
    /// 获取组立不良日报新增用工单选项（来源已生产的组立日报，排除同日同工单已存在不良日报）
    /// </summary>
    /// <param name="excludeAssyDefectHeaderId">编辑态当前不良日报 ID（保留其对应组立日报在选项中）</param>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项，DictValue 为组立日报 Id</returns>
    public async Task<List<TaktSelectOption>> GetAssyOutputHeaderProdOrderOptionsAsync(string? plantCode = null, string? keyword = null, long? excludeAssyDefectHeaderId = null)
    {
        const int maxOptions = TaktPagedOptions.HardMaxPageSize;
        EnsureThreeLayerContext();
        var defects = await _assyDefectHeaderRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode);
        var occupiedDailyOrderKeys = defects
            .Where(d => !excludeAssyDefectHeaderId.HasValue || d.Id != excludeAssyDefectHeaderId.Value)
            .Select(d => BuildAssyDefectHeaderDailyOrderKey(d.ProdDate, d.ProdOrderCode))
            .ToHashSet(StringComparer.Ordinal);
        var outputs = await _assyOutputHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.ProdDate,
            false);
        if (outputs.Count == 0)
        {
            return [];
        }
        var outputIds = outputs.Select(x => x.Id).ToList();
        var allDetails = await _assyOutputLineRepository.GetListAsync(x => outputIds.Contains(x.AssyOutputHeaderId));
        var prodActualQtyByOutputId = allDetails
            .GroupBy(x => x.AssyOutputHeaderId)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.ProdActualQty));
        var options = new List<TaktSelectOption>();
        foreach (var output in outputs.OrderByDescending(x => x.ProdDate).ThenBy(x => x.ProdOrderCode, StringComparer.Ordinal))
        {
            if (!prodActualQtyByOutputId.TryGetValue(output.Id, out var prodActualQty) || prodActualQty <= 0)
            {
                continue;
            }
            var dailyKey = BuildAssyDefectHeaderDailyOrderKey(output.ProdDate, output.ProdOrderCode);
            if (occupiedDailyOrderKeys.Contains(dailyKey))
            {
                continue;
            }
            options.Add(new TaktSelectOption
            {
                DictValue = output.Id,
                DictLabel = $"{output.ProdOrderCode} ({output.ProdDate:yyyy-MM-dd})",
                ExtValue = output.ProdOrderCode,
                SortOrder = options.Count,
            });
            if (options.Count >= maxOptions)
            {
                break;
            }
        }
        return options;
    }

    /// <summary>
    /// 预览/分配组立返工工单号（LG-APS-ASSY-RWP：64+5位序号，1～29999，不重置；不落库）
    /// </summary>
    /// <param name="prodDate">生产日期（可选；默认今天）</param>
    /// <returns>工单号</returns>
    public async Task<string> GetAssyOutputHeaderNextReworkProdOrderCodeAsync(DateTime? prodDate = null)
    {
        EnsureThreeLayerContext();
        var date = (prodDate ?? DateTime.Today).Date;
        return await AllocateAssyReworkProdOrderCodeAsync(date);
    }

    /// <summary>
    /// 创建组立日报
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAssyOutputHeaderDto> CreateAssyOutputHeaderAsync(TaktAssyOutputHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktAssyOutputHeader>();
        ApplyDefaultAssyOutputHeaderProdDateIfMissing(entity);
        EnsureAssyOutputHeaderProdDateEditable(entity.ProdDate);
        EnsureThreeLayerContext();
        if (TaktProductionStatHelper.IsAssyReworkProdCategory(entity.ProdCategory))
        {
            entity.ProdOrderType = TaktProductionStatHelper.AssyReworkProdOrderType;
            entity.ProdOrderCode = await AllocateAssyReworkProdOrderCodeAsync(entity.ProdDate);
            if (string.IsNullOrWhiteSpace(entity.ProdBatch))
            {
                entity.ProdBatch = TaktProductionStatHelper.BuildAssyReworkProdBatch(
                    entity.ModelCode,
                    entity.ProdDate);
            }
            if (string.IsNullOrWhiteSpace(entity.SerialCode) && entity.ProdOrderQty >= 1)
            {
                entity.SerialCode = TaktProductionStatHelper.BuildAssyReworkSerialCode(
                    entity.ModelCode,
                    entity.ProdOrderQty);
            }
        }
        else
        {
            await ApplyPlantCodeFromProdOrderAsync(entity);
        }
        var isUnique_ix_takt_logistics_manufacturing_output_assy_header_unique = await _uniqueValidator.IsUniqueAsync(
            _assyOutputHeaderRepository,
            x => x.TeamCode == entity.TeamCode
                && x.ProdCategory == entity.ProdCategory
                && x.ProdDate == entity.ProdDate.Date
                && x.ProdOrderCode == entity.ProdOrderCode);
        if (!isUnique_ix_takt_logistics_manufacturing_output_assy_header_unique)
        {
            throw new TaktBusinessException("组立日报的生产班组、生产类别、生产日期、工单号已存在");
        }
        await ApplyAssyOutputHeaderDerivedFieldsAsync(entity);
        entity = await _assyOutputHeaderRepository.CreateAsync(entity);
        // 仅当主表标准产能 > 0 时自动补齐 13 条固定生产时段明细
        if (entity.StdCapacity > 0)
        {
            EnsureDefaultAssyOutputLinesOnCreate(dto);
        }
        await SaveAssyOutputHeaderChildrenAsync(entity, dto);
        await SyncDefectFromOutputAsync(entity);
        await RefreshAssyOutputHeaderChangeoverBucketsForOutputAsync(entity);
        return await GetAssyOutputHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktAssyOutputHeaderDto>();
    }

    /// <summary>
    /// 更新组立日报
    /// </summary>
    /// <param name="id">组立日报ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAssyOutputHeaderDto> UpdateAssyOutputHeaderAsync(long id, TaktAssyOutputHeaderUpdateDto dto)
    {
        var entity = await _assyOutputHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("组立日报不存在");
        }
        EnsureAssyOutputHeaderProdDateEditable(entity.ProdDate);
        var oldOutputSnapshot = entity.Adapt<TaktAssyOutputHeader>();
        dto.Adapt(entity);
        entity.ProdOrderCode = oldOutputSnapshot.ProdOrderCode;
        EnsureAssyOutputHeaderProdDateEditable(entity.ProdDate);
        EnsureThreeLayerContext();
        if (TaktProductionStatHelper.IsAssyReworkProdCategory(entity.ProdCategory))
        {
            entity.ProdOrderType = TaktProductionStatHelper.AssyReworkProdOrderType;
        }
        await ApplyPlantCodeFromProdOrderAsync(entity);
        var isUnique_ix_takt_logistics_manufacturing_output_assy_header_unique = await _uniqueValidator.IsUniqueAsync(
            _assyOutputHeaderRepository,
            x => x.TeamCode == entity.TeamCode
                && x.ProdCategory == entity.ProdCategory
                && x.ProdDate == entity.ProdDate.Date
                && x.ProdOrderCode == entity.ProdOrderCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_output_assy_header_unique)
        {
            throw new TaktBusinessException("组立日报的生产班组、生产类别、生产日期、工单号已存在");
        }
        await ApplyAssyOutputHeaderDerivedFieldsAsync(entity);
        await _assyOutputHeaderRepository.UpdateAsync(entity);
        await UpdateAssyOutputHeaderChildrenAsync(entity, dto);
        if (!IsSameOutputDefectKey(oldOutputSnapshot, entity))
        {
            await DeleteDefectForOutputAsync(oldOutputSnapshot);
        }
        await SyncDefectFromOutputAsync(entity);
        await RefreshAssyOutputHeaderChangeoverBucketsForOutputAsync(entity);
        return await GetAssyOutputHeaderByIdAsync(id) ?? throw new TaktBusinessException("组立日报不存在");
    }

    /// <summary>
    /// 删除组立日报
    /// </summary>
    /// <param name="id">组立日报ID</param>
    /// <returns>任务</returns>
    public async Task DeleteAssyOutputHeaderByIdAsync(long id)
    {
        var entity = await _assyOutputHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("组立日报不存在或已删除");
        }
        EnsureAssyOutputHeaderProdDateEditable(entity.ProdDate);
        var details = await _assyOutputLineRepository.GetListAsync(x => x.AssyOutputHeaderId == entity.Id);
        var bucketsToRefresh = CollectAssyOutputLineMixedProdBuckets(entity, details);
        var changeoverBucketsToRefresh = CollectAssyOutputLineChangeoverBuckets(entity, details);
        await DeleteDefectForOutputAsync(entity);
        await _assyOutputLineRepository.DeleteAsync(x => x.AssyOutputHeaderId == entity.Id);
        var deleted = await _assyOutputHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("组立日报不存在或已删除");
        }
        await RefreshAssyOutputLineMixedProdBucketsAsync(bucketsToRefresh);
        await RefreshAssyOutputHeaderChangeoverBucketsAsync(changeoverBucketsToRefresh);
    }

    /// <summary>
    /// 批量删除组立日报
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteAssyOutputHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteAssyOutputHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetAssyOutputHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktAssyOutputHeaderTemplateDto>(
            sheetName ?? "AssyOutputHeaderTpl",
            fileName ?? "组立日报导入模板.xlsx");
    }

    /// <summary>
    /// 导入组立日报
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportAssyOutputHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktAssyOutputHeaderImportDto>(fileStream, sheetName ?? "AssyOutputHeaderTpl");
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
                var entity = rows[i].Adapt<TaktAssyOutputHeader>();
                EnsureThreeLayerContext();
                ApplyDefaultAssyOutputHeaderProdDateIfMissing(entity);
                EnsureAssyOutputHeaderProdDateEditable(entity.ProdDate);
                await ApplyPlantCodeFromProdOrderAsync(entity);
                var importKey = TaktOutputOrderUniqueHelper.BuildTeamDailyOrderImportKey(
                    entity.TeamCode,
                    entity.ProdCategory,
                    entity.ProdDate,
                    entity.ProdOrderCode);
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（TeamCode、ProdCategory、ProdDate、ProdOrderCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_output_assy_header_unique = await _uniqueValidator.IsUniqueAsync(
                    _assyOutputHeaderRepository,
                    x => x.TeamCode == entity.TeamCode
                        && x.ProdCategory == entity.ProdCategory
                        && x.ProdDate == entity.ProdDate.Date
                        && x.ProdOrderCode == entity.ProdOrderCode);
                if (!isUnique_ix_takt_logistics_manufacturing_output_assy_header_unique)
                {
                    throw new TaktBusinessException("组立日报的生产班组、生产类别、生产日期、工单号已存在");
                }
                await ApplyAssyOutputHeaderDerivedFieldsAsync(entity);
                await _assyOutputHeaderRepository.CreateAsync(entity);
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
    /// 导出组立日报
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportAssyOutputHeaderAsync(TaktAssyOutputHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query ?? new TaktAssyOutputHeaderQueryDto());
        var list = await _assyOutputHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktAssyOutputHeaderExportDto>(),
                sheetName ?? "AssyOutputHeader",
                fileName ?? "组立日报导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktAssyOutputHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "AssyOutputHeader",
            fileName ?? "组立日报导出.xlsx");
    }

    // ========================================
    // 派生字段计算（标准工时回填、标准产能）
    // ========================================

    /// <summary>
    /// 分配组立返工工单号（对齐 LG-APS-ASSY-RWP：64+5位序号，1～29999，不重置；取组立日报与生产工单已占最大序号 +1）
    /// </summary>
    /// <param name="prodDate">生产日期（保留参数；序号不重置）</param>
    /// <returns>工单号</returns>
    private async Task<string> AllocateAssyReworkProdOrderCodeAsync(DateTime prodDate)
    {
        _ = prodDate;
        var prefix = TaktProductionStatHelper.BuildAssyReworkProdOrderCodePrefix();
        var existingHeaders = await _assyOutputHeaderRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.ProdCategory == TaktProductionStatHelper.AssyProdCategoryRework
            && x.ProdOrderCode.StartsWith(prefix));
        var existingOrders = await _productionOrderRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.ProdOrderCode.StartsWith(prefix));
        var maxSequence = 0;
        foreach (var row in existingHeaders)
        {
            var sequence = TaktProductionStatHelper.TryParseAssyReworkProdOrderSequence(row.ProdOrderCode);
            if (sequence > maxSequence)
            {
                maxSequence = sequence;
            }
        }
        foreach (var order in existingOrders)
        {
            var sequence = TaktProductionStatHelper.TryParseAssyReworkProdOrderSequence(order.ProdOrderCode);
            if (sequence > maxSequence)
            {
                maxSequence = sequence;
            }
        }
        var next = checked(maxSequence + 1);
        if (next > TaktProductionStatHelper.CategoryProdOrderSequenceMax)
        {
            throw new TaktBusinessException(
                $"组立返工工单号已用尽（最多 {TaktProductionStatHelper.CategoryProdOrderSequenceMax}）");
        }
        return TaktProductionStatHelper.BuildAssyReworkProdOrderCode(next);
    }

    /// <summary>
    /// 按工单号回填工厂代码（返工虚拟工单跳过）
    /// </summary>
    /// <param name="entity">组立日报主表</param>
    /// <returns>任务</returns>
    private async Task ApplyPlantCodeFromProdOrderAsync(TaktAssyOutputHeader entity)
    {
        if (TaktProductionStatHelper.IsAssyReworkProdCategory(entity.ProdCategory))
        {
            return;
        }
        await TaktProductionOrderBackfillHelper.ApplyPlantCodeAsync(
            _productionOrderRepository,
            CurrentTenantCode,
            CurrentCompanyCode,
            entity.ProdOrderCode,
            v => entity.PlantCode = v);
    }

    /// <summary>
    /// 回填标准工时并计算标准产能
    /// </summary>
    /// <param name="entity">组立日报主表</param>
    /// <returns>任务</returns>
    private async Task ApplyAssyOutputHeaderDerivedFieldsAsync(TaktAssyOutputHeader entity)
    {
        await TaktAssyOutputHeaderDerivedFieldsHelper.ApplyDerivedFieldsAsync(
            _standardOperationTimeRepository,
            _standardOperationRateRepository,
            entity,
            CurrentTenantCode,
            CurrentCompanyCode);
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 填充组立日报详情（加载 OneToMany 子表：组立日报明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillAssyOutputHeaderDetailsAsync(TaktAssyOutputHeaderDto dto, TaktAssyOutputHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 组立日报明细 → dto.Lines
        var lines = await _assyOutputLineRepository.GetListAsync(x => x.AssyOutputHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktAssyOutputLineDto>>();
    }

    /// <summary>
    /// 保存组立日报子表级联（组立日报明细；仅 Create 时先删后插，Update 走 UpdateAssyOutputHeaderChildrenAsync）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveAssyOutputHeaderChildrenAsync(TaktAssyOutputHeader entity, TaktAssyOutputHeaderCreateDto dto)
    {
        var existingDetails = await _assyOutputLineRepository.GetListAsync(x => x.AssyOutputHeaderId == entity.Id);
        var bucketsToRefresh = CollectAssyOutputLineMixedProdBuckets(entity, existingDetails);
        // 组立日报明细（Lines）
        if (dto.Lines is not { Count: > 0 })
        {
            await _assyOutputLineRepository.DeleteAsync(x => x.AssyOutputHeaderId == entity.Id);
            await RefreshAssyOutputLineMixedProdBucketsAsync(bucketsToRefresh);
            return;
        }
        var lines = dto.Lines.Adapt<List<TaktAssyOutputLine>>();
        foreach (var child in lines)
        {
            child.AssyOutputHeaderId = entity.Id;
            child.ProdOrderCode = entity.ProdOrderCode;
            if (!string.IsNullOrWhiteSpace(child.TimePeriod)
                && ShouldRefreshAssyMixedProdBucket(child))
            {
                bucketsToRefresh.Add((entity.TeamCode, entity.ProdDate.Date, child.TimePeriod));
            }
        }
        var proposedMasterProdActualTotal = lines.Sum(x => x.ProdActualQty);
        await TaktAssyOutputHeaderProdActualQtyLimitHelper.EnsureProdActualQtyNotExceedForMasterAsync(
            _assyOutputLineRepository,
            _productionOrderRepository,
            CurrentTenantCode,
            CurrentCompanyCode,
            entity,
            proposedMasterProdActualTotal,
            entity.Id);
        var linesNeedLine = lines.Where(c => c.LineNumber <= 0).ToList();
        if (linesNeedLine.Count > 0)
        {
            var businessCode = !string.IsNullOrWhiteSpace(entity.ProdOrderCode) ? entity.ProdOrderCode : entity.Id.ToString();
            var maxLine = await _assyOutputLineRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.AssyOutputHeaderId == entity.Id,
                x => x.LineNumber);
            var lineSeq = _lineNumberGenerator.GenerateSequence(businessCode, linesNeedLine.Count, maxLine).ToList();
            var lineIdx = 0;
            foreach (var child in lines)
            {
                if (child.LineNumber <= 0)
                {
                    child.LineNumber = lineSeq[lineIdx++];
                }
            }
        }
        var seenKeys = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < lines.Count; i++)
        {
            var period = (lines[i].TimePeriod ?? string.Empty).Trim();
            var key = $"{lines[i].CompanyCode}|{lines[i].AssyOutputHeaderId}|{period}|{lines[i].LineNumber}";
            if (!seenKeys.Add(key))
            {
                throw new TaktBusinessException($"组立日报明细第{i + 1}项与本次提交的其他项重复（CompanyCode、AssyOutputHeaderId、TimePeriod、LineNumber）");
            }
        }
        await _assyOutputLineRepository.DeleteAsync(x => x.AssyOutputHeaderId == entity.Id);
        foreach (var child in lines)
        {
            var period = (child.TimePeriod ?? string.Empty).Trim();
            child.TimePeriod = period;
            var isUnique_ix_takt_logistics_manufacturing_output_assy_line_unique = await _uniqueValidator.IsUniqueAsync(
                _assyOutputLineRepository,
                x => x.CompanyCode == child.CompanyCode
                    && x.AssyOutputHeaderId == child.AssyOutputHeaderId
                    && x.TimePeriod == period
                    && x.LineNumber == child.LineNumber);
            if (!isUnique_ix_takt_logistics_manufacturing_output_assy_line_unique)
            {
                throw new TaktBusinessException("组立日报明细的CompanyCode、AssyOutputHeaderId、TimePeriod、LineNumber已存在");
            }
        }
        var operationRatePercent = await TaktAssyOutputHeaderDerivedFieldsHelper.ResolvePersonnelOperationRatePercentAsync(
            _standardOperationRateRepository,
            CurrentTenantCode,
            CurrentCompanyCode,
            entity.PlantCode,
            entity.ProdDate);
        foreach (var child in lines)
        {
            TaktAssyOutputLineDerivedFieldsHelper.ApplyCalculatedFields(
                child,
                entity,
                TaktProductionStatHelper.CalculateAssyMixedProdCount(1),
                operationRatePercent);
        }
        await _assyOutputLineRepository.CreateRangeAsync(lines);
        await RefreshAssyOutputLineMixedProdBucketsAsync(bucketsToRefresh);
    }

    /// <summary>
    /// 更新组立日报子表明细（按生产时段匹配已有行并就地更新，不删后插；工单号/时段/行号保持不变）
    /// </summary>
    /// <param name="entity">已持久化的主表实体</param>
    /// <param name="dto">更新 DTO（含 Lines 时级联更新可编辑字段）</param>
    /// <returns>任务</returns>
    private async Task UpdateAssyOutputHeaderChildrenAsync(TaktAssyOutputHeader entity, TaktAssyOutputHeaderUpdateDto dto)
    {
        if (dto.Lines is not { Count: > 0 })
        {
            return;
        }
        var existingList = await _assyOutputLineRepository.GetListAsync(x => x.AssyOutputHeaderId == entity.Id);
        if (existingList.Count == 0)
        {
            return;
        }
        var proposedMasterProdActualTotal = TaktAssyOutputHeaderProdActualQtyLimitHelper.CalculateMasterProdActualTotalAfterDetailUpdates(
            existingList,
            dto.Lines);
        await TaktAssyOutputHeaderProdActualQtyLimitHelper.EnsureProdActualQtyNotExceedForMasterAsync(
            _assyOutputLineRepository,
            _productionOrderRepository,
            CurrentTenantCode,
            CurrentCompanyCode,
            entity,
            proposedMasterProdActualTotal,
            entity.Id);
        var existingByPeriod = existingList
            .Where(x => !string.IsNullOrWhiteSpace(x.TimePeriod))
            .ToDictionary(x => x.TimePeriod.Trim(), x => x, StringComparer.Ordinal);
        var bucketsToRefresh = CollectAssyOutputLineMixedProdBuckets(entity, existingList);
        var operationRatePercent = await TaktAssyOutputHeaderDerivedFieldsHelper.ResolvePersonnelOperationRatePercentAsync(
            _standardOperationRateRepository,
            CurrentTenantCode,
            CurrentCompanyCode,
            entity.PlantCode,
            entity.ProdDate);
        for (var i = 0; i < dto.Lines.Count; i++)
        {
            var childDto = dto.Lines[i];
            var periodKey = (childDto.TimePeriod ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(periodKey) || !existingByPeriod.TryGetValue(periodKey, out var existing))
            {
                throw new TaktBusinessException($"组立日报明细第{i + 1}项生产时段无效或与已有明细不匹配");
            }
            existing.ProdActualQty = childDto.ProdActualQty;
            existing.DowntimeMinutes = childDto.DowntimeMinutes;
            existing.DowntimeReason = childDto.DowntimeReason ?? string.Empty;
            existing.DowntimeDescription = childDto.DowntimeDescription ?? string.Empty;
            existing.UnachievedReason = childDto.UnachievedReason ?? string.Empty;
            existing.UnachievedDescription = childDto.UnachievedDescription ?? string.Empty;
            existing.ConfirmMinutes = childDto.ConfirmMinutes;
            existing.ExtField = childDto.ExtField;
            existing.ProdOrderCode = entity.ProdOrderCode;
            if (ShouldRefreshAssyMixedProdBucket(existing))
            {
                bucketsToRefresh.Add((entity.TeamCode, entity.ProdDate.Date, existing.TimePeriod));
            }
            TaktAssyOutputLineDerivedFieldsHelper.ApplyCalculatedFields(
                existing,
                entity,
                TaktProductionStatHelper.CalculateAssyMixedProdCount(1),
                operationRatePercent);
            await _assyOutputLineRepository.UpdateAsync(existing);
        }
        await RefreshAssyOutputLineMixedProdBucketsAsync(bucketsToRefresh);
    }

    /// <summary>
    /// 校验生产日期未过编辑截止日（次月 cutoff 日之后不可新增/修改/删除）
    /// </summary>
    /// <param name="prodDate">生产日期</param>
    private void EnsureAssyOutputHeaderProdDateEditable(DateTime prodDate)
    {
        if (TaktAssyOutputHeaderProdDateEditLockHelper.IsProdDateLocked(prodDate, DateTime.Today))
        {
            ThrowBusinessExceptionLocalized(
                TaktValidationI18nKeys.AssyOutputHeaderProdDateLocked,
                prodDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                TaktAssyOutputHeaderProdDateEditLockHelper.DefaultCutoffDayOfNextMonth);
        }
        if (!TaktAssyOutputHeaderProdDateEditLockHelper.IsProdDateSelectable(prodDate, DateTime.Today))
        {
            ThrowBusinessExceptionLocalized(
                TaktValidationI18nKeys.AssyOutputHeaderProdDateOutOfRange,
                TaktAssyOutputHeaderProdDateEditLockHelper.DefaultCutoffDayOfNextMonth);
        }
    }

    /// <summary>
    /// 未传生产日期时补默认日期
    /// </summary>
    /// <param name="entity">组立日报实体</param>
    private static void ApplyDefaultAssyOutputHeaderProdDateIfMissing(TaktAssyOutputHeader entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (entity.ProdDate == default)
        {
            entity.ProdDate = DateTime.Today.AddDays(-1).Date;
        }
    }

    /// <summary>
    /// 新增组立日报时，在主表标准产能 &gt; 0 的前提下确保 13 条固定生产时段明细（与客户端已填写的同时段行合并）
    /// </summary>
    /// <param name="dto">创建 DTO</param>
    private static void EnsureDefaultAssyOutputLinesOnCreate(TaktAssyOutputHeaderCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var submittedByPeriod = (dto.Lines ?? new List<TaktAssyOutputLineCreateDto>())
            .Where(d => !string.IsNullOrWhiteSpace(d.TimePeriod))
            .GroupBy(d => d.TimePeriod.Trim(), StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var details = new List<TaktAssyOutputLineCreateDto>(TaktAssyOutputHeaderTimePeriodConstants.DefaultTimePeriods.Length);
        var lineNumber = 10;
        foreach (var timePeriod in TaktAssyOutputHeaderTimePeriodConstants.DefaultTimePeriods)
        {
            if (submittedByPeriod.TryGetValue(timePeriod, out var existing))
            {
                existing.LineNumber = lineNumber;
                if (string.IsNullOrWhiteSpace(existing.ProdOrderCode))
                {
                    existing.ProdOrderCode = dto.ProdOrderCode;
                }
                if (string.IsNullOrWhiteSpace(existing.TenantCode))
                {
                    existing.TenantCode = dto.TenantCode;
                }
                if (string.IsNullOrWhiteSpace(existing.CompanyCode))
                {
                    existing.CompanyCode = dto.CompanyCode;
                }
                if (string.IsNullOrWhiteSpace(existing.CultureCode))
                {
                    existing.CultureCode = dto.CultureCode;
                }
                existing.TimePeriod = timePeriod;
                details.Add(existing);
            }
            else
            {
                details.Add(new TaktAssyOutputLineCreateDto
                {
                    TenantCode = dto.TenantCode,
                    CompanyCode = dto.CompanyCode,
                    CultureCode = dto.CultureCode,
                    AssyOutputHeaderId = 0,
                    ProdOrderCode = dto.ProdOrderCode,
                    LineNumber = lineNumber,
                    TimePeriod = timePeriod,
                });
            }
            lineNumber += 10;
        }
        dto.Lines = details;
    }

    /// <summary>
    /// 收集组立日报明细混合生产桶键（生产日期 + 生产班组 + 生产时段）
    /// </summary>
    /// <param name="master">组立日报主表</param>
    /// <param name="details">明细列表</param>
    /// <returns>桶键集合</returns>
    private static HashSet<(string TeamCode, DateTime ProdDate, string TimePeriod)> CollectAssyOutputLineMixedProdBuckets(
        TaktAssyOutputHeader master,
        List<TaktAssyOutputLine> details)
    {
        var buckets = new HashSet<(string TeamCode, DateTime ProdDate, string TimePeriod)>();
        if (string.IsNullOrWhiteSpace(master.TeamCode))
        {
            return buckets;
        }
        var prodDate = master.ProdDate.Date;
        foreach (var detail in details)
        {
            if (!string.IsNullOrWhiteSpace(detail.TimePeriod)
                && ShouldRefreshAssyMixedProdBucket(detail))
            {
                buckets.Add((master.TeamCode, prodDate, detail.TimePeriod));
            }
        }
        return buckets;
    }

    /// <summary>
    /// 是否需刷新混合生产桶（有产量/报工，或存在待清理的混合生产自动备注）
    /// </summary>
    /// <param name="detail">组立日报明细</param>
    /// <returns>需要刷新时为 true</returns>
    private static bool ShouldRefreshAssyMixedProdBucket(TaktAssyOutputLine detail)
    {
        return !TaktProductionStatHelper.IsAssyDetailWithoutProduction(detail.ProdActualQty, detail.ConfirmMinutes)
            || TaktProductionStatHelper.IsAssyMixedProdAutoRemark(detail.Remark);
    }

    /// <summary>
    /// 批量刷新混合生产桶内明细派生字段
    /// </summary>
    /// <param name="buckets">桶键集合</param>
    /// <returns>任务</returns>
    private async Task RefreshAssyOutputLineMixedProdBucketsAsync(
        IEnumerable<(string TeamCode, DateTime ProdDate, string TimePeriod)> buckets)
    {
        EnsureThreeLayerContext();
        foreach (var bucket in buckets.Distinct())
        {
            await TaktAssyOutputLineDerivedFieldsHelper.RefreshMixedProdBucketAsync(
                _assyOutputHeaderRepository,
                _assyOutputLineRepository,
                CurrentTenantCode,
                CurrentCompanyCode,
                bucket.TeamCode,
                bucket.ProdDate,
                bucket.TimePeriod);
        }
    }
    /// <summary>
    /// 组立日报保存后刷新工单/批量不良统计（不自动生成组立不良日报）
    /// </summary>
    /// <param name="output">组立日报主表</param>
    /// <returns>任务</returns>
    private async Task SyncDefectFromOutputAsync(TaktAssyOutputHeader output)
    {
        EnsureThreeLayerContext();
        await TaktAssyOutputHeaderDefectSyncHelper.SyncFromAssyOutputHeaderAsync(
            _assyOutputHeaderRepository,
            _assyOutputLineRepository,
            _assyDefectHeaderRepository,
            _assyDefectLineRepository,
            _assyOrderDefectRepository,
            _assyBatchDefectRepository,
            output,
            CurrentTenantCode,
            CurrentCompanyCode);
    }

    /// <summary>
    /// 组立日报删除时刷新工单/批量不良统计（不删除手工维护的组立不良日报）
    /// </summary>
    /// <param name="output">组立日报快照</param>
    /// <returns>任务</returns>
    private async Task DeleteDefectForOutputAsync(TaktAssyOutputHeader output)
    {
        EnsureThreeLayerContext();
        await TaktAssyOutputHeaderDefectSyncHelper.DeleteDefectForAssyOutputHeaderAsync(
            _assyOutputHeaderRepository,
            _assyOutputLineRepository,
            _assyDefectHeaderRepository,
            _assyDefectLineRepository,
            _assyOrderDefectRepository,
            _assyBatchDefectRepository,
            output,
            CurrentTenantCode,
            CurrentCompanyCode);
    }

    /// <summary>
    /// 刷新组立日报全部明细涉及的生产切换桶
    /// </summary>
    /// <param name="master">组立日报主表</param>
    /// <returns>任务</returns>
    private async Task RefreshAssyOutputHeaderChangeoverBucketsForOutputAsync(TaktAssyOutputHeader master)
    {
        var details = await _assyOutputLineRepository.GetListAsync(x => x.AssyOutputHeaderId == master.Id);
        await RefreshAssyOutputHeaderChangeoverBucketsAsync(CollectAssyOutputLineChangeoverBuckets(master, details));
    }

    /// <summary>
    /// 批量刷新生产切换桶
    /// </summary>
    /// <param name="buckets">桶键集合</param>
    /// <returns>任务</returns>
    private async Task RefreshAssyOutputHeaderChangeoverBucketsAsync(
        IEnumerable<(string TeamCode, DateTime ProdDate, string TimePeriod)> buckets)
    {
        EnsureThreeLayerContext();
        foreach (var bucket in buckets.Distinct())
        {
            await TaktAssyOutputHeaderProductionChangeoverSyncHelper.RefreshBucketAsync(
                _assyOutputHeaderRepository,
                _assyOutputLineRepository,
                _productionChangeoverRepository,
                _productionOrderRepository,
                CurrentTenantCode,
                CurrentCompanyCode,
                bucket.TeamCode,
                bucket.ProdDate,
                bucket.TimePeriod);
        }
    }

    /// <summary>
    /// 收集组立日报明细生产切换桶键（生产日期 + 生产班组 + 生产时段）
    /// </summary>
    /// <param name="master">组立日报主表</param>
    /// <param name="details">明细列表</param>
    /// <returns>桶键集合</returns>
    private static HashSet<(string TeamCode, DateTime ProdDate, string TimePeriod)> CollectAssyOutputLineChangeoverBuckets(
        TaktAssyOutputHeader master,
        List<TaktAssyOutputLine> details)
    {
        var buckets = new HashSet<(string TeamCode, DateTime ProdDate, string TimePeriod)>();
        if (string.IsNullOrWhiteSpace(master.TeamCode))
        {
            return buckets;
        }
        var prodDate = master.ProdDate.Date;
        foreach (var detail in details)
        {
            if (!string.IsNullOrWhiteSpace(detail.TimePeriod))
            {
                buckets.Add((master.TeamCode, prodDate, detail.TimePeriod.Trim()));
            }
        }
        return buckets;
    }

    /// <summary>
    /// 判断组立日报与不良日报对齐用的自然键是否相同
    /// </summary>
    /// <param name="before">变更前</param>
    /// <param name="after">变更后</param>
    /// <returns>自然键相同为 true</returns>
    private static bool IsSameOutputDefectKey(TaktAssyOutputHeader before, TaktAssyOutputHeader after)
    {
        return TaktOutputOrderUniqueHelper.IsSameDailyOrderKey(
            before.ProdDate,
            before.ProdOrderCode,
            after.ProdDate,
            after.ProdOrderCode);
    }

    /// <summary>
    /// 组立不良日报与组立日报对齐用的「生产日期+工单号」复合键
    /// </summary>
    /// <param name="prodDate">生产日期</param>
    /// <param name="prodOrderCode">工单号</param>
    /// <returns>复合键</returns>
    private static string BuildAssyDefectHeaderDailyOrderKey(DateTime prodDate, string prodOrderCode)
    {
        return $"{prodDate.Date:yyyy-MM-dd}|{prodOrderCode}";
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建组立日报查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktAssyOutputHeader, bool>> QueryExpression(TaktAssyOutputHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktAssyOutputHeader>();

        if (!string.IsNullOrEmpty(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords;
            exp = exp.And(x =>
                (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ProdCategory != null && x.ProdCategory.Contains(keywords))
                || (x.TeamCode != null && x.TeamCode.Contains(keywords))
                || SqlFunc.ToString(x.DirectLabor).Contains(keywords)
                || SqlFunc.ToString(x.IndirectLabor).Contains(keywords)
                || SqlFunc.ToString(x.ShiftNo).Contains(keywords)
                || (x.TeamLeaderName != null && x.TeamLeaderName.Contains(keywords))
                || (x.ProdOrderType != null && x.ProdOrderType.Contains(keywords))
                || (x.ProdOrderCode != null && x.ProdOrderCode.Contains(keywords))
                || (x.ModelCode != null && x.ModelCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.ProdBatch != null && x.ProdBatch.Contains(keywords))
                || SqlFunc.ToString(x.ProdOrderQty).Contains(keywords)
                || (x.SerialCode != null && x.SerialCode.Contains(keywords))
                || SqlFunc.ToString(x.StdMinutes).Contains(keywords)
                || SqlFunc.ToString(x.StdCapacity).Contains(keywords)
                || (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.ExtField != null && x.ExtField.Contains(keywords))
                || (x.Remark != null && x.Remark.Contains(keywords))
                || SqlFunc.ToString(x.ProdDate).Contains(keywords)
                || SqlFunc.ToString(x.CreatedAt).Contains(keywords)
            );
        }

        if (!string.IsNullOrEmpty(queryDto?.PlantCode))
        {
            exp = exp.And(x => x.PlantCode != null && x.PlantCode.Contains(queryDto.PlantCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.ProdCategory))
        {
            exp = exp.And(x => x.ProdCategory != null && x.ProdCategory.Contains(queryDto.ProdCategory));
        }

        if (!string.IsNullOrEmpty(queryDto?.TeamCode))
        {
            exp = exp.And(x => x.TeamCode != null && x.TeamCode.Contains(queryDto.TeamCode));
        }

        if (queryDto?.DirectLabor.HasValue == true)
        {
            exp = exp.And(x => x.DirectLabor == queryDto.DirectLabor);
        }

        if (queryDto?.IndirectLabor.HasValue == true)
        {
            exp = exp.And(x => x.IndirectLabor == queryDto.IndirectLabor);
        }

        if (queryDto?.ShiftNo.HasValue == true)
        {
            exp = exp.And(x => x.ShiftNo == queryDto.ShiftNo);
        }

        if (queryDto?.TeamLeaderEmployeeId.HasValue == true)
        {
            exp = exp.And(x => x.TeamLeaderEmployeeId == queryDto.TeamLeaderEmployeeId);
        }

        if (!string.IsNullOrEmpty(queryDto?.TeamLeaderName))
        {
            exp = exp.And(x => x.TeamLeaderName != null && x.TeamLeaderName.Contains(queryDto.TeamLeaderName));
        }

        if (!string.IsNullOrEmpty(queryDto?.ProdOrderType))
        {
            exp = exp.And(x => x.ProdOrderType != null && x.ProdOrderType.Contains(queryDto.ProdOrderType));
        }

        if (!string.IsNullOrEmpty(queryDto?.ProdOrderCode))
        {
            exp = exp.And(x => x.ProdOrderCode != null && x.ProdOrderCode.Contains(queryDto.ProdOrderCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.ModelCode))
        {
            exp = exp.And(x => x.ModelCode != null && x.ModelCode.Contains(queryDto.ModelCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.MaterialCode))
        {
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(queryDto.MaterialCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.ProdBatch))
        {
            exp = exp.And(x => x.ProdBatch != null && x.ProdBatch.Contains(queryDto.ProdBatch));
        }

        if (queryDto?.ProdOrderQty.HasValue == true)
        {
            exp = exp.And(x => x.ProdOrderQty == queryDto.ProdOrderQty);
        }

        if (!string.IsNullOrEmpty(queryDto?.SerialCode))
        {
            exp = exp.And(x => x.SerialCode != null && x.SerialCode.Contains(queryDto.SerialCode));
        }

        if (queryDto?.StdMinutes.HasValue == true)
        {
            exp = exp.And(x => x.StdMinutes == queryDto.StdMinutes);
        }

        if (queryDto?.StdCapacity.HasValue == true)
        {
            exp = exp.And(x => x.StdCapacity == queryDto.StdCapacity);
        }

        if (!string.IsNullOrEmpty(queryDto?.CultureCode))
        {
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(queryDto.CultureCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.ExtField))
        {
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(queryDto.ExtField));
        }

        if (!string.IsNullOrEmpty(queryDto?.Remark))
        {
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark));
        }

        if (queryDto?.ProdDateStart.HasValue == true)
        {
            exp = exp.And(x => x.ProdDate >= queryDto.ProdDateStart);
        }

        if (queryDto?.ProdDateEnd.HasValue == true)
        {
            exp = exp.And(x => x.ProdDate <= queryDto.ProdDateEnd);
        }

        if (queryDto?.CreatedAtStart.HasValue == true)
        {
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart);
        }

        if (queryDto?.CreatedAtEnd.HasValue == true)
        {
            exp = exp.And(x => x.CreatedAt <= queryDto.CreatedAtEnd);
        }

        return exp.ToExpression();
    }

    // ========================================
    // 扩展方法（数据看板）
    // ========================================

    /// <summary>
    /// 获取组立生产统计（数据看板 production-stat；按生产日期）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>组立生产统计</returns>
    public async Task<TaktAssyOutputHeaderProductionStatDto> GetAssyOutputHeaderProductionStatAsync(TaktOutputProductionStatQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        EnsureThreeLayerContext();
        var (start, end, statMonth) = TaktStatMonthRangeHelper.ResolveMonthRange(
            queryDto.ProdDateStart,
            queryDto.ProdDateEnd);
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        Expression<Func<TaktAssyOutputHeader, bool>> headerPredicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.ProdDate >= start
            && x.ProdDate <= end;
        var headers = await _assyOutputHeaderRepository.GetListAsync(headerPredicate);
        var outputIds = headers.Select(h => h.Id).ToList();
        var details = outputIds.Count == 0
            ? new List<TaktAssyOutputLine>()
            : await _assyOutputLineRepository.GetListAsync(x =>
                x.TenantCode == tenantCode
                && x.CompanyCode == companyCode
                && x.IsObsolete == 0
                && outputIds.Contains(x.AssyOutputHeaderId));
        var qtyByOutputId = details
            .GroupBy(d => d.AssyOutputHeaderId)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.ProdActualQty));
        var teams = headers
            .GroupBy(h => h.TeamCode ?? string.Empty, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g =>
            {
                var plan = g.Sum(h => h.StdCapacity);
                var actual = g.Sum(h => qtyByOutputId.TryGetValue(h.Id, out var qty) ? qty : 0m);
                return new TaktOutputProductionStatTeamItemDto
                {
                    TeamCode = g.Key,
                    StdCapacity = plan,
                    ProdActualQty = actual,
                    AchievementRate = TaktProductionStatHelper.CalculateAchievementRatePercent(actual, plan),
                };
            })
            .ToList();
        var monthStdCapacity = teams.Sum(t => t.StdCapacity);
        var monthProdActualQty = teams.Sum(t => t.ProdActualQty);
        var monthDowntimeMinutes = details.Sum(d => (decimal)d.DowntimeMinutes);
        var monthInputMinutes = details.Sum(d => d.InputMinutes);
        var monthProdMinutes = details.Sum(d => d.ConfirmMinutes);
        var monthActualMinutes = details.Sum(d => d.ActualMinutes);
        return new TaktAssyOutputHeaderProductionStatDto
        {
            StatMonth = statMonth,
            MonthStdCapacity = monthStdCapacity,
            MonthProdActualQty = monthProdActualQty,
            MonthAchievementRate = TaktProductionStatHelper.CalculateAchievementRatePercent(monthProdActualQty, monthStdCapacity),
            MonthDowntimeMinutes = monthDowntimeMinutes,
            MonthInputMinutes = monthInputMinutes,
            MonthProdMinutes = monthProdMinutes,
            MonthActualMinutes = monthActualMinutes,
            Teams = teams,
        };
    }
}
