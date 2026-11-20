// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcTeService.cs
// 创建时间：2026-06-30
// 创建人：Takt365(Cursor AI)
// 功能描述：设变技术课主应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Linq.Expressions;
using Mapster;
using Microsoft.Extensions.Configuration;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.EngineeringChange;
using Takt.Domain.Entities.HumanResource.Organization;
using Takt.Domain.Entities.Logistics.Manufacturing.EngineeringChange;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Repositories;
using Takt.Domain.Interfaces;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;
using Takt.Shared.Constants;

namespace Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 设变技术课主应用服务
/// </summary>
public class TaktEcTeService : TaktServiceBase, ITaktEcTeService
{
    private readonly ITaktCompanyRepository<TaktEcTe> _ecTeRepository;
    private readonly ITaktCompanyRepository<TaktEcDetail> _ecDetailRepository;
    private readonly ITaktCompanyRepository<TaktEcAttachment> _ecAttachmentRepository;
    private readonly ITaktApprovalRepository<TaktEcNotification> _ecNotificationRepository;
    private readonly ITaktCompanyRepository<TaktSourceEcHeader> _sourceEcHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSourceEcLine> _sourceEcLineRepository;
    private readonly ITaktCompanyRepository<TaktMaterialPlant> _materialPlantRepository;
    private readonly ITaktTenantRepository<TaktModelDestination> _modelDestinationRepository;
    private readonly ITaktCompanyRepository<TaktDept> _deptRepository;
    private readonly TaktEcExecPersistence _ecExecPersistence;
    private readonly TaktEcScopeExecOrchestrator _ecImplScopeExecOrchestrator;
    private readonly TaktEcHandoffMailService _handoffMailService;
    private readonly TaktEcTeStatusSynchronizer _ecTeStatusSynchronizer;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly IConfiguration _configuration;
    private readonly ISqlSugarClient _db;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="ecTeRepository">设变技术课主仓储</param>
    /// <param name="ecDetailRepository">EcDetail仓储</param>
    /// <param name="ecAttachmentRepository">EcAttachment仓储</param>
    /// <param name="ecNotificationRepository">EcNotification仓储</param>
    /// <param name="sourceEcHeaderRepository">设变来源主仓储</param>
    /// <param name="sourceEcLineRepository">设变来源子仓储</param>
    /// <param name="materialPlantRepository">工厂物料仓储</param>
    /// <param name="modelDestinationRepository">型号目的地仓储</param>
    /// <param name="deptRepository">部门仓储</param>
    /// <param name="ecExecPersistence">设变部门执行持久化</param>
    /// <param name="ecImplScopeExecOrchestrator">实施范围执行编排</param>
    /// <param name="handoffMailService">实施顺序邮件</param>
    /// <param name="ecTeStatusSynchronizer">按执行部门输入回写设变状态</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="numberingGenerator">业务编码生成器</param>
    /// <param name="configuration">应用配置</param>
    /// <param name="db">SqlSugar 客户端（延后草稿去重旧物料、批量回写明细旧品处理）</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktEcTeService(
        ITaktCompanyRepository<TaktEcTe> ecTeRepository,
        ITaktCompanyRepository<TaktEcDetail> ecDetailRepository,
        ITaktCompanyRepository<TaktEcAttachment> ecAttachmentRepository,
        ITaktApprovalRepository<TaktEcNotification> ecNotificationRepository,
        ITaktCompanyRepository<TaktSourceEcHeader> sourceEcHeaderRepository,
        ITaktCompanyRepository<TaktSourceEcLine> sourceEcLineRepository,
        ITaktCompanyRepository<TaktMaterialPlant> materialPlantRepository,
        ITaktTenantRepository<TaktModelDestination> modelDestinationRepository,
        ITaktCompanyRepository<TaktDept> deptRepository,
        TaktEcExecPersistence ecExecPersistence,
        TaktEcScopeExecOrchestrator ecImplScopeExecOrchestrator,
        TaktEcHandoffMailService handoffMailService,
        TaktEcTeStatusSynchronizer ecTeStatusSynchronizer,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        IConfiguration configuration,
        ISqlSugarClient db,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _ecTeRepository = ecTeRepository;
        _ecDetailRepository = ecDetailRepository;
        _ecAttachmentRepository = ecAttachmentRepository;
        _ecNotificationRepository = ecNotificationRepository;
        _sourceEcHeaderRepository = sourceEcHeaderRepository;
        _sourceEcLineRepository = sourceEcLineRepository;
        _materialPlantRepository = materialPlantRepository;
        _modelDestinationRepository = modelDestinationRepository;
        _deptRepository = deptRepository;
        _ecExecPersistence = ecExecPersistence;
        _ecImplScopeExecOrchestrator = ecImplScopeExecOrchestrator;
        _handoffMailService = handoffMailService;
        _ecTeStatusSynchronizer = ecTeStatusSynchronizer;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
        _configuration = configuration;
        _db = db;
    }

    /// <summary>
    /// 获取设变技术课主列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktEcTeDto>> GetEcTeListAsync(TaktEcTeQueryDto queryDto)
    {
        queryDto ??= new TaktEcTeQueryDto();
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _ecTeRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktEcTeDto>.Create(
            MapHeaderList(data),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取设变技术课主
    /// </summary>
    /// <param name="id">设变技术课主ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktEcTeDto?> GetEcTeByIdAsync(long id)
    {
        var entity = await _ecTeRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktEcTeDto>();
        await FillEcTeDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取设变技术课主选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetEcTeOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _ecTeRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ChangeStatus == 1,
            x => x.PlantCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.Id,
            DictLabel = e.PlantCode ?? e.Id.ToString(),
        }).ToList();
    }

    /// <summary>
    /// 创建设变技术课主
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktEcTeDto> CreateEcTeAsync(TaktEcTeCreateDto dto)
    {
        await MaterializeEcDetailsFromSourceIfNeededAsync(dto);
        ApplyEcTeOldPartDispositionToDetailDtos(dto);
        SyncEcTeOldPartDispositionTextFromDetails(dto);
        await EnsureEcTeCreateReadyAsync(dto);
        NormalizeAndValidateEcTeOldPartDisposition(dto);
        var entity = dto.Adapt<TaktEcTe>();
        entity.EcControlScope = TaktEcControlScopeConstants.Normalize(entity.EcImplScope, entity.EcControlScope);
        entity.EcStatus = TaktEcTeStatusConstants.Issued;
        entity.ExtField = TaktEcExtFieldHistoryHelper.AppendOldPartDispositionHistory(
            entity.ExtField,
            fromValue: null,
            toValue: entity.EcOldPartDisposition,
            CurrentUserId,
            CurrentUserName);
        entity = await _ecTeRepository.CreateAsync(entity);
        TaktLogger.Information(
            "[EcTePersist] 主表已落库 EcCode={EcCode} Id={Id} DetailCount={DetailCount}",
            entity.EcCode,
            entity.Id,
            dto.EcDetails?.Count ?? 0);
        await SaveEcTeChildrenAsync(entity, dto);
        await RefreshEcTeOldPartDispositionFromDetailsAsync(entity, dto.EcDetails);
        TaktLogger.Information(
            "[EcTePersist] 子表（明细/附件）已落库 EcCode={EcCode}",
            entity.EcCode);
        var notificationDate = dto.EcEntryDate != default ? dto.EcEntryDate : DateTime.Today;
        var applyResult = await ApplyScopeExecAndMaybeNotifyAsync(entity, createNotificationIfMissing: true, notificationDate);
        var result = await GetEcTeByIdAsync(entity.Id) ?? entity.Adapt<TaktEcTeDto>();
        result.PersistDeptExecSummary = applyResult.FormatSummary();
        result.PersistDetailCount = await CountLiveEcDetailsAsync(entity.Id);
        return result;
    }

    /// <summary>
    /// 入队前校验新增（唯一键等；不落库）
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>任务</returns>
    public async Task EnsureEcTeCreateReadyAsync(TaktEcTeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var plantCode = dto.PlantCode?.Trim() ?? string.Empty;
        var ecCode = dto.EcCode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(ecCode))
        {
            throw new TaktBusinessException("设变单号不能为空");
        }
        var isUnique = await _uniqueValidator.IsUniqueAsync(
            _ecTeRepository,
            x => x.PlantCode == plantCode && x.EcCode == ecCode);
        if (!isUnique)
        {
            throw new TaktBusinessException("设变技术课主的PlantCode、EcCode已存在");
        }
    }

    /// <summary>
    /// 更新设变技术课主
    /// </summary>
    /// <param name="id">设变技术课主ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktEcTeDto> UpdateEcTeAsync(long id, TaktEcTeUpdateDto dto)
    {
        await EnsureEcTeUpdateReadyAsync(id, dto);
        NormalizeAndValidateEcTeOldPartDisposition(dto);
        ApplyEcTeOldPartDispositionToDetailDtos(dto);
        SyncEcTeOldPartDispositionTextFromDetails(dto);
        var entity = await _ecTeRepository.GetByIdAsync(id)
            ?? throw new TaktBusinessException("设变技术课主不存在");
        var previousEcStatus = entity.EcStatus;
        var previousEcImplScope = entity.EcImplScope;
        var previousEcControlScope = entity.EcControlScope;
        var previousOldPartDisposition = entity.EcOldPartDisposition;
        var previousExtField = entity.ExtField;
        dto.Adapt(entity);
        // 客户端 ExtField 不得覆盖服务端履历；旧品处理变更时追加 _bk.opd
        entity.ExtField = TaktEcExtFieldHistoryHelper.AppendOldPartDispositionHistory(
            previousExtField,
            previousOldPartDisposition,
            entity.EcOldPartDisposition,
            CurrentUserId,
            CurrentUserName);
        entity.EcControlScope = TaktEcControlScopeConstants.Normalize(entity.EcImplScope, entity.EcControlScope);
        entity.EcStatus = previousEcStatus;
        if (previousEcStatus == TaktEcTeStatusConstants.Completed)
        {
            entity.EcImplScope = previousEcImplScope;
            entity.EcControlScope = previousEcControlScope;
        }
        var scopeChanged = previousEcImplScope != entity.EcImplScope || previousEcControlScope != entity.EcControlScope;
        await _ecTeRepository.UpdateAsync(entity);
        TaktLogger.Information(
            "[EcTePersist] 主表已更新 EcCode={EcCode} Id={Id} DetailCount={DetailCount}",
            entity.EcCode,
            entity.Id,
            dto.EcDetails?.Count ?? 0);
        if (dto.EcDetails is not { Count: > 0 })
        {
            await ApplyEcTeOldPartDispositionToPersistedDetailsAsync(entity.Id, dto.EcOldPartDisposition);
        }
        await SaveEcTeChildrenAsync(entity, dto);
        await RefreshEcTeOldPartDispositionFromDetailsAsync(entity, dto.EcDetails);
        TaktLogger.Information(
            "[EcTePersist] 子表（明细/附件）已更新 EcCode={EcCode}",
            entity.EcCode);
        // 提交了明细：明细已带上新范围，按范围重算各部门执行行。
        // 未提交明细但实施范围或部门实施范围变了：先把新范围写回已有明细，再重算，避免执行子表仍按旧粒度去重。
        // 范围未变且无明细载荷：不重跑（明细由右侧分页维护，避免十万行重复 Upsert）。
        TaktEcScopeExecApplyResult applyResult;
        if (dto.EcDetails is { Count: > 0 })
        {
            applyResult = await ApplyScopeExecAndMaybeNotifyAsync(entity, createNotificationIfMissing: false);
        }
        else if (scopeChanged)
        {
            await SyncDetailScopeFromMasterAsync(entity);
            applyResult = await ApplyScopeExecAndMaybeNotifyAsync(entity, createNotificationIfMissing: false);
        }
        else
        {
            applyResult = TaktEcScopeExecApplyResult.Empty;
            await _ecTeStatusSynchronizer.RefreshByEcCodeAsync(entity.EcCode);
        }
        var result = await GetEcTeByIdAsync(id) ?? throw new TaktBusinessException("设变技术课主不存在");
        result.PersistDeptExecSummary = applyResult.FormatSummary();
        result.PersistDetailCount = await CountLiveEcDetailsAsync(entity.Id);
        return result;
    }

    /// <summary>
    /// 统计设变明细未作废行数（表 takt_logistics_manufacturing_ec_detail，仓储已排除软删）。
    /// </summary>
    /// <param name="ecTeId">设变技术课主表 Id</param>
    /// <returns>未作废明细行数</returns>
    public async Task<int> CountLiveEcDetailsAsync(long ecTeId)
    {
        return await _ecDetailRepository.CountAsync(x => x.EcTeId == ecTeId && x.IsObsolete == 0);
    }

    /// <summary>
    /// 入队前校验更新（存在性、唯一键等；不落库）
    /// </summary>
    /// <param name="id">设变技术课主ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>任务</returns>
    public async Task EnsureEcTeUpdateReadyAsync(long id, TaktEcTeUpdateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var entity = await _ecTeRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("设变技术课主不存在");
        }
        var plantCode = string.IsNullOrWhiteSpace(dto.PlantCode) ? entity.PlantCode : dto.PlantCode.Trim();
        var ecCode = string.IsNullOrWhiteSpace(dto.EcCode) ? entity.EcCode : dto.EcCode.Trim();
        if (string.IsNullOrWhiteSpace(ecCode))
        {
            throw new TaktBusinessException("设变单号不能为空");
        }
        var isUnique = await _uniqueValidator.IsUniqueAsync(
            _ecTeRepository,
            x => x.PlantCode == plantCode && x.EcCode == ecCode,
            id);
        if (!isUnique)
        {
            throw new TaktBusinessException("设变技术课主的PlantCode、EcCode已存在");
        }
    }

    /// <summary>
    /// 删除设变技术课主
    /// </summary>
    /// <param name="id">设变技术课主ID</param>
    /// <returns>任务</returns>
    public async Task DeleteEcTeByIdAsync(long id)
    {
        var entity = await _ecTeRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("设变技术课主不存在或已删除");
        }
        await DeleteDeptExecRowsForEcAsync(entity);
        await _ecDetailRepository.DeleteAsync(x => x.EcTeId == entity.Id);
        await _ecAttachmentRepository.DeleteAsync(x => x.EcTeId == entity.Id);
        await _ecNotificationRepository.DeleteAsync(x => x.EcTeId == entity.Id);
        var deleted = await _ecTeRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("设变技术课主不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除设变技术课主
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteEcTeBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteEcTeByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新设变技术课主状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktEcTeDto> UpdateEcTeStatusAsync(TaktEcTeStatusDto dto)
    {
        var entity = await _ecTeRepository.GetByIdAsync(dto.EcTeId);
        if (entity == null)
        {
            throw new TaktBusinessException("设变技术课主不存在");
        }
        entity.ChangeStatus = dto.ChangeStatus;
        await _ecTeRepository.UpdateAsync(entity);
        return await GetEcTeByIdAsync(dto.EcTeId) ?? throw new TaktBusinessException("设变技术课主不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetEcTeTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktEcTeTemplateDto>(
            sheetName ?? "设变技术课主导入模板",
            fileName ?? "设变技术课主导入模板.xlsx");
    }

    /// <summary>
    /// 导入设变技术课主
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportEcTeAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktEcTeImportDto>(fileStream, sheetName ?? "设变技术课主导入模板");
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
                var entity = rows[i].Adapt<TaktEcTe>();
                var importKey = $"{entity.PlantCode}|{entity.EcCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、EcCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_ec_te_plant_ec_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _ecTeRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.EcCode == entity.EcCode);
                if (!isUnique_ix_takt_logistics_manufacturing_ec_te_plant_ec_code_unique)
                {
                    throw new TaktBusinessException("设变技术课主的PlantCode、EcCode已存在");
                }
                await _ecTeRepository.CreateAsync(entity);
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
    /// 导出设变技术课主
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportEcTeAsync(TaktEcTeQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query ?? new TaktEcTeQueryDto());
        var list = await _ecTeRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktEcTeExportDto>(),
                sheetName ?? "设变技术课主数据",
                fileName ?? "设变技术课主导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktEcTeExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "设变技术课主数据",
            fileName ?? "设变技术课主导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 填充设变技术课主详情：仅附件与通知。
    /// 设变明细不在此灌入（可数十万行）；由主从表右侧 TaktEcDetails/list 按主表 Id 分页查询。
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillEcTeDetailsAsync(TaktEcTeDto dto, TaktEcTe entity)
    {
        if (dto == null)
        {
            return;
        }
        // 明细走独立分页 API，禁止 GetById 全量拉 EcDetails
        dto.EcDetails = [];
        dto.EcOldMaterialCodeGroup = await BuildEcTeOldMaterialCodeGroupAsync(entity.Id);
        var attachments = await _ecAttachmentRepository.GetListAsync(x => x.EcTeId == entity.Id);
        dto.Attachments = attachments.Adapt<List<TaktEcAttachmentDto>>();
        var notifications = await _ecNotificationRepository.GetListAsync(x => x.EcTeId == entity.Id);
        dto.Notifications = notifications.Adapt<List<TaktEcNotificationDto>>();
    }

    /// <summary>
    /// 将主表实施范围写回该设变下已有明细（不改物料、行号与各部门控制范围）
    /// </summary>
    /// <param name="entity">已规范化范围的设变主表</param>
    /// <returns>任务</returns>
    private async Task SyncDetailScopeFromMasterAsync(TaktEcTe entity)
    {
        var ecImplScope = entity.EcImplScope;
        var updated = await _ecDetailRepository.UpdateAsync(
            x => x.EcTeId == entity.Id,
            x => new TaktEcDetail
            {
                EcImplScope = ecImplScope,
            });
        TaktLogger.Information(
            "[EcTePersist] 实施范围已同步到明细 EcCode={EcCode} EcImplScope={EcImplScope} Updated={Updated}",
            entity.EcCode,
            ecImplScope,
            updated);
    }

    /// <summary>
    /// 保存设变技术课主子表级联（设变明细、设变附件、工程变更通知单）。
    /// 明细：仅当提交非空 EcDetails 时先删后插；空载荷保留库内已有明细（视图内明细由独立 CRUD 维护）。
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveEcTeChildrenAsync(TaktEcTe entity, TaktEcTeCreateDto dto)
    {
        TaktLogger.Information(
            "[EcTePersist] 开始保存子表 EcCode={EcCode} DetailCount={DetailCount}",
            entity.EcCode,
            dto.EcDetails?.Count ?? 0);
        // 设变明细（EcDetails）：有载荷才覆盖；空=不碰已有（避免编辑主表时误删十万行）
        if (dto.EcDetails is { Count: > 0 })
        {
            await DeleteDeptExecRowsForEcAsync(entity);
            TaktLogger.Information(
                "[EcTePersist] 明细 DTO→实体映射开始 Count={Count} EcCode={EcCode}",
                dto.EcDetails.Count,
                entity.EcCode);
            var ecdetails = dto.EcDetails.Adapt<List<TaktEcDetail>>();
            foreach (var child in ecdetails)
            {
                child.EcTeId = entity.Id;
                // 冗余回填：主表 TaktEcTe.EcImplScope → 明细
                child.EcImplScope = entity.EcImplScope;
                if (string.IsNullOrWhiteSpace(child.EcCode))
                {
                    child.EcCode = entity.EcCode;
                }
                if (string.IsNullOrWhiteSpace(child.PlantCode))
                {
                    child.PlantCode = entity.PlantCode;
                }
            }
            TaktLogger.Information(
                "[EcTePersist] 明细映射完成 Count={Count} EcCode={EcCode}",
                ecdetails.Count,
                entity.EcCode);
            var ecdetailsNeedLine = ecdetails.Where(c => c.LineNumber <= 0).ToList();
            if (ecdetailsNeedLine.Count > 0)
            {
                TaktLogger.Information(
                    "[EcTePersist] 明细行号补齐 NeedLine={NeedLine} EcCode={EcCode}",
                    ecdetailsNeedLine.Count,
                    entity.EcCode);
                var businessCode = entity.Id.ToString();
                foreach (var grp in ecdetailsNeedLine.GroupBy(c => c.EcRootMaterialCode ?? string.Empty, StringComparer.Ordinal))
                {
                    var fg = grp.Key;
                    var maxLine = await _ecDetailRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode
                            && x.CompanyCode == CurrentCompanyCode
                            && x.EcTeId == entity.Id
                            && x.EcRootMaterialCode == fg,
                        x => x.LineNumber);
                    var assignedInBatch = ecdetails
                        .Where(c => c.LineNumber > 0
                            && string.Equals(c.EcRootMaterialCode ?? string.Empty, fg, StringComparison.Ordinal))
                        .Select(c => c.LineNumber)
                        .DefaultIfEmpty(0)
                        .Max();
                    maxLine = Math.Max(maxLine, assignedInBatch);
                    var lineSeq = _lineNumberGenerator.GenerateSequence(businessCode, grp.Count(), maxLine).ToList();
                    var lineIdx = 0;
                    foreach (var child in grp)
                    {
                        child.LineNumber = lineSeq[lineIdx++];
                    }
                }
            }
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < ecdetails.Count; i++)
            {
                var key = $"{ecdetails[i].CompanyCode}|{ecdetails[i].EcTeId}|{ecdetails[i].EcRootMaterialCode}|{ecdetails[i].LineNumber}";
                if (!seenKeys.Add(key))
                {
                    throw new TaktBusinessException($"设变明细第{i + 1}项与本次提交的其他项重复（CompanyCode、EcTeId、EcRootMaterialCode、LineNumber）");
                }
            }
            await _ecDetailRepository.DeleteAsync(x => x.EcTeId == entity.Id);
            // 刚按 EcTeId 整表删除后，内存去重已足够；禁止再逐行 IsUniqueAsync（10 万行会拖死）
            // 分批 CreateRange：底层 InsertEntitiesAsync 亦按 500 行切分；此处按批打进度日志
            await CreateEcDetailsInBatchesAsync(entity.EcCode, ecdetails);
        }
        else
        {
            TaktLogger.Information(
                "[EcTePersist] 明细载荷为空，保留库内已有明细 EcCode={EcCode}",
                entity.EcCode);
        }
        // 设变附件：未提交（null）不改库；仅当本次载荷相对库内行有增删改时才写对应行
        if (dto.Attachments == null)
        {
            TaktLogger.Information(
                "[EcTePersist] 附件载荷未提交，保留库内已有附件 EcCode={EcCode}",
                entity.EcCode);
        }
        else if (dto.Attachments.Count == 0)
        {
            await _ecAttachmentRepository.DeleteAsync(x => x.EcTeId == entity.Id);
        }
        else
        {
            var attachments = dto.Attachments.Adapt<List<TaktEcAttachment>>();
            foreach (var child in attachments)
            {
                child.EcTeId = entity.Id;
                if (string.IsNullOrWhiteSpace(child.EcCode))
                {
                    child.EcCode = entity.EcCode;
                }
                if (!TaktEcAttachmentDocCodeHelper.IsValidDocCode(child.AttachmentType, child.DocCode, child.EcCode))
                {
                    var hint = TaktEcAttachmentDocCodeHelper.GetFormatHint(child.AttachmentType);
                    throw new TaktBusinessException(string.IsNullOrEmpty(hint)
                        ? $"设变附件文件编码「{child.DocCode}」格式不正确"
                        : $"设变附件文件编码「{child.DocCode}」格式不正确（{hint}）");
                }
                var fileSource = string.IsNullOrWhiteSpace(child.FileName) ? child.AccessUrl : child.FileName;
                child.FileName = TaktEcAttachmentDocCodeHelper.BuildFileNameFromDocCode(
                    child.DocCode,
                    fileSource,
                    child.AccessUrl);
            }
            var attachmentsNeedLine = attachments.Where(c => c.LineNumber <= 0).ToList();
            if (attachmentsNeedLine.Count > 0)
            {
                var businessCode = entity.Id.ToString();
                var maxLine = await _ecAttachmentRepository.GetMaxIntAsync(
                    x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.EcTeId == entity.Id,
                    x => x.LineNumber);
                var lineSeq = _lineNumberGenerator.GenerateSequence(businessCode, attachmentsNeedLine.Count, maxLine).ToList();
                var lineIdx = 0;
                foreach (var child in attachments)
                {
                    if (child.LineNumber <= 0)
                    {
                        child.LineNumber = lineSeq[lineIdx++];
                    }
                }
            }
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < attachments.Count; i++)
            {
                var doc = (attachments[i].DocCode ?? string.Empty).Trim();
                var key = $"{attachments[i].CompanyCode}|{attachments[i].EcTeId}|{doc}|{attachments[i].LineNumber}";
                if (!seenKeys.Add(key))
                {
                    throw new TaktBusinessException($"设变附件第{i + 1}项与本次提交的其他项重复（CompanyCode、EcTeId、DocCode、LineNumber）");
                }
            }
            await ApplyChangedEcAttachmentsAsync(entity.Id, attachments);
        }
        // 工程变更通知单（Notifications）
        if (dto.Notifications is not { Count: > 0 })
        {
            await _ecNotificationRepository.DeleteAsync(x => x.EcTeId == entity.Id);
        }
        else
        {
            var notifications = dto.Notifications.Adapt<List<TaktEcNotification>>();
            foreach (var child in notifications)
            {
                child.EcTeId = entity.Id;
            }
                        var seenKeys = new HashSet<string>(StringComparer.Ordinal);
                        for (var i = 0; i < notifications.Count; i++)
                        {
                            var key = $"{notifications[i].CompanyCode}|{notifications[i].EcNotificationCode}";
                            if (!seenKeys.Add(key))
                            {
                                throw new TaktBusinessException($"工程变更通知单第{i + 1}项与本次提交的其他项重复（CompanyCode、EcNotificationCode）");
                            }
                        }
            await _ecNotificationRepository.DeleteAsync(x => x.EcTeId == entity.Id);
            foreach (var child in notifications)
            {
            var isUnique_ix_takt_logistics_manufacturing_ec_notification_code_unique = await _uniqueValidator.IsUniqueAsync(
                _ecNotificationRepository,
                x => x.CompanyCode == child.CompanyCode
                    && x.EcNotificationCode == child.EcNotificationCode);
            if (!isUnique_ix_takt_logistics_manufacturing_ec_notification_code_unique)
            {
                throw new TaktBusinessException("工程变更通知单的CompanyCode、EcNotificationCode已存在");
            }
            }
            await _ecNotificationRepository.CreateRangeAsync(notifications);
        }
    }

    /// <summary>
    /// 规范化并校验主表旧品处理（可空；非空须「旧物料:处理方式;」）
    /// </summary>
    /// <param name="dto">创建/更新 DTO</param>
    private static void NormalizeAndValidateEcTeOldPartDisposition(TaktEcTeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (!string.IsNullOrWhiteSpace(dto.EcOldPartDisposition))
        {
            dto.EcOldPartDisposition = dto.EcOldPartDisposition.Trim();
        }

        if (!TaktRegexHelper.IsValidEcTeOldPartDisposition(dto.EcOldPartDisposition))
        {
            throw new TaktBusinessException("旧品处理须为空或按旧物料逐段「旧物料:处理方式;」，如 S0111914:4;");
        }
    }

    /// <summary>
    /// 将主表 EcOldPartDisposition 写回本次提交的明细行（同旧物料编码），并追加明细 ExtField._bk.opd 履历。
    /// </summary>
    /// <param name="dto">创建/更新 DTO</param>
    private void ApplyEcTeOldPartDispositionToDetailDtos(TaktEcTeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.EcDetails is not { Count: > 0 })
        {
            return;
        }

        var map = TaktEcTeOldPartDispositionComposer.ParseToMap(dto.EcOldPartDisposition);
        if (map.Count == 0)
        {
            return;
        }

        foreach (var detail in dto.EcDetails)
        {
            var code = detail.EcOldMaterialCode?.Trim() ?? string.Empty;
            if (!TaktEcScopeConstants.HasEffectiveMaterialCode(code) || !map.TryGetValue(code, out var mode))
            {
                continue;
            }

            var from = detail.EcOldPartDisposition;
            if (string.Equals(from?.Trim() ?? string.Empty, mode, StringComparison.Ordinal))
            {
                continue;
            }

            detail.EcOldPartDisposition = mode;
            detail.ExtField = TaktEcExtFieldHistoryHelper.AppendOldPartDispositionHistory(
                detail.ExtField,
                from,
                mode,
                CurrentUserId,
                CurrentUserName,
                code);
        }
    }

    /// <summary>
    /// 有明细载荷时用明细聚合结果覆盖主表 EcOldPartDisposition（保证主表与明细一致）。
    /// </summary>
    /// <param name="dto">创建/更新 DTO</param>
    private static void SyncEcTeOldPartDispositionTextFromDetails(TaktEcTeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.EcDetails is not { Count: > 0 })
        {
            return;
        }

        var composed = TaktEcTeOldPartDispositionComposer.ComposeFromDetailRows(
            dto.EcDetails.Select(d => (d.EcOldMaterialCode, d.EcOldPartDisposition)));
        if (!string.IsNullOrWhiteSpace(composed))
        {
            dto.EcOldPartDisposition = composed;
        }
    }

    /// <summary>
    /// 编辑主表且未提交明细载荷时，按主表旧品处理回写库内未作废明细，并追加明细 ExtField 履历。
    /// </summary>
    /// <param name="ecTeId">技术课主表 Id</param>
    /// <param name="dispositionText">「旧物料:处理方式;…」</param>
    /// <returns>任务</returns>
    private async Task ApplyEcTeOldPartDispositionToPersistedDetailsAsync(long ecTeId, string? dispositionText)
    {
        if (ecTeId <= 0)
        {
            return;
        }

        var map = TaktEcTeOldPartDispositionComposer.ParseToMap(dispositionText);
        if (map.Count == 0)
        {
            return;
        }

        var details = await _ecDetailRepository.GetListAsync(x => x.EcTeId == ecTeId && x.IsObsolete == 0);
        var toUpdate = new List<TaktEcDetail>();
        foreach (var detail in details)
        {
            var code = detail.EcOldMaterialCode?.Trim() ?? string.Empty;
            if (!TaktEcScopeConstants.HasEffectiveMaterialCode(code) || !map.TryGetValue(code, out var mode))
            {
                continue;
            }

            var from = detail.EcOldPartDisposition;
            if (string.Equals(from?.Trim() ?? string.Empty, mode, StringComparison.Ordinal))
            {
                continue;
            }

            detail.EcOldPartDisposition = mode;
            detail.ExtField = TaktEcExtFieldHistoryHelper.AppendOldPartDispositionHistory(
                detail.ExtField,
                from,
                mode,
                CurrentUserId,
                CurrentUserName,
                code);
            toUpdate.Add(detail);
        }

        if (toUpdate.Count == 0)
        {
            return;
        }

        await _ecDetailRepository.UpdateRangeColumnsAsync(
            toUpdate,
            nameof(TaktEcDetail.EcOldPartDisposition),
            nameof(TaktEcDetail.ExtField));
    }

    /// <summary>
    /// 按未作废明细旧物料+旧品处理回写主表 EcOldPartDisposition，变更时追加主表 ExtField._bk.opd 履历。
    /// 本次提交了明细载荷时直接从 DTO 聚合；否则查库内未作废明细。
    /// </summary>
    /// <param name="entity">技术课主表实体（须已有 Id）</param>
    /// <param name="submittedDetails">本次提交的明细（可空；空则读库）</param>
    /// <returns>任务</returns>
    private async Task RefreshEcTeOldPartDispositionFromDetailsAsync(
        TaktEcTe entity,
        IReadOnlyList<TaktEcDetailCreateDto>? submittedDetails)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (entity.Id <= 0)
        {
            return;
        }

        IEnumerable<(string? MaterialCode, string? Disposition)> rows;
        if (submittedDetails is { Count: > 0 })
        {
            rows = submittedDetails.Select(d => (d.EcOldMaterialCode, d.EcOldPartDisposition));
        }
        else
        {
            var details = await _ecDetailRepository.GetListAsync(x => x.EcTeId == entity.Id && x.IsObsolete == 0);
            rows = details.Select(d => (d.EcOldMaterialCode, d.EcOldPartDisposition));
        }

        var composed = TaktEcTeOldPartDispositionComposer.ComposeFromDetailRows(rows);
        var previous = entity.EcOldPartDisposition;
        if (string.Equals(previous ?? string.Empty, composed ?? string.Empty, StringComparison.Ordinal))
        {
            return;
        }

        entity.ExtField = TaktEcExtFieldHistoryHelper.AppendOldPartDispositionHistory(
            entity.ExtField,
            previous,
            composed,
            CurrentUserId,
            CurrentUserName);
        entity.EcOldPartDisposition = composed;
        await _ecTeRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 按本次提交差异写设变附件：内容未变的行不更新，仅插入新行、更新改过的行、删除提交中已去掉的行。
    /// </summary>
    /// <param name="ecTeId">设变技术课主表 Id</param>
    /// <param name="attachments">已校验的附件实体（Id 大于 0 表示已有行）</param>
    private async Task ApplyChangedEcAttachmentsAsync(long ecTeId, List<TaktEcAttachment> attachments)
    {
        var existing = await _ecAttachmentRepository.GetListAsync(x => x.EcTeId == ecTeId);
        var existingById = existing.ToDictionary(x => x.Id);
        var keptIds = new HashSet<long>();
        var toInsert = new List<TaktEcAttachment>();
        foreach (var child in attachments)
        {
            if (child.Id > 0 && existingById.TryGetValue(child.Id, out var current))
            {
                keptIds.Add(current.Id);
                if (IsSameEcAttachmentContent(current, child))
                {
                    continue;
                }
                current.EcCode = child.EcCode;
                current.LineNumber = child.LineNumber;
                current.AttachmentType = child.AttachmentType;
                current.DocCode = (child.DocCode ?? string.Empty).Trim();
                current.FileName = child.FileName;
                current.AccessUrl = child.AccessUrl;
                current.IsObsolete = child.IsObsolete;
                if (!string.IsNullOrWhiteSpace(child.PlantCode))
                {
                    current.PlantCode = child.PlantCode;
                }
                current.Remark = child.Remark;
                current.ExtField = child.ExtField;
                await _ecAttachmentRepository.UpdateAsync(current);
                continue;
            }
            child.Id = 0;
            toInsert.Add(child);
        }
        var removedIds = existing.Where(x => !keptIds.Contains(x.Id)).Select(x => x.Id).ToList();
        if (removedIds.Count > 0)
        {
            await _ecAttachmentRepository.DeleteAsync(x => removedIds.Contains(x.Id));
        }
        foreach (var child in toInsert)
        {
            var trimmedDoc = (child.DocCode ?? string.Empty).Trim();
            var isUnique = await _uniqueValidator.IsUniqueAsync(
                _ecAttachmentRepository,
                x => x.CompanyCode == child.CompanyCode
                    && x.EcTeId == child.EcTeId
                    && x.DocCode == trimmedDoc
                    && x.LineNumber == child.LineNumber);
            if (!isUnique)
            {
                throw new TaktBusinessException("设变附件的CompanyCode、EcTeId、DocCode、LineNumber已存在");
            }
        }
        if (toInsert.Count > 0)
        {
            await _ecAttachmentRepository.CreateRangeAsync(toInsert);
        }
    }

    /// <summary>
    /// 比较附件业务内容是否一致（一致则本次保存不写该行）。
    /// </summary>
    /// <param name="current">库内行</param>
    /// <param name="incoming">本次提交行</param>
    /// <returns>内容一致返回 true</returns>
    private static bool IsSameEcAttachmentContent(TaktEcAttachment current, TaktEcAttachment incoming)
    {
        return string.Equals(current.EcCode, incoming.EcCode, StringComparison.Ordinal)
            && current.LineNumber == incoming.LineNumber
            && string.Equals(current.AttachmentType, incoming.AttachmentType, StringComparison.Ordinal)
            && string.Equals((current.DocCode ?? string.Empty).Trim(), (incoming.DocCode ?? string.Empty).Trim(), StringComparison.Ordinal)
            && string.Equals(current.FileName, incoming.FileName, StringComparison.Ordinal)
            && string.Equals(current.AccessUrl, incoming.AccessUrl, StringComparison.Ordinal)
            && current.IsObsolete == incoming.IsObsolete
            && string.Equals(current.Remark ?? string.Empty, incoming.Remark ?? string.Empty, StringComparison.Ordinal)
            && string.Equals(current.ExtField ?? string.Empty, incoming.ExtField ?? string.Empty, StringComparison.Ordinal);
    }

    /// <summary>
    /// 获取设变技术课主表统计（数据看板）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>设变统计</returns>
    public async Task<TaktEcTeStatDto> GetEcTeStatAsync(TaktEcTeStatQueryDto queryDto)
    {
        EnsureThreeLayerContext();
        var (start, end, statMonth) = TaktStatMonthRangeHelper.ResolveMonthRange(
            queryDto.EcEntryDateStart,
            queryDto.EcEntryDateEnd);
        var ecIdsInRange = (await _ecTeRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.EcEntryDate >= start
            && x.EcEntryDate <= end))
            .Select(x => x.Id)
            .ToHashSet();
        var ecDetails = ecIdsInRange.Count == 0
            ? []
            : await _ecDetailRepository.GetListAsync(x =>
                x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && ecIdsInRange.Contains(x.EcTeId));
        if (!string.IsNullOrEmpty(queryDto.PlantCode))
        {
            var plantEcIds = (await _ecTeRepository.GetListAsync(x =>
                x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.PlantCode == queryDto.PlantCode))
                .Select(x => x.Id)
                .ToHashSet();
            ecDetails = ecDetails.Where(x => plantEcIds.Contains(x.EcTeId)).ToList();
        }
        return new TaktEcTeStatDto
        {
            StatMonth = statMonth,
            EcCount = ecDetails.Select(x => x.EcTeId).Distinct().Count(),
            EcDetailCount = ecDetails.Count,
            PlantCode = queryDto.PlantCode,
        };
    }

    // ========================================
    // 来源设变录入
    // ========================================

    /// <summary>
    /// 获取当前公司对应的来源设变目标工厂代码（Database:CompanyCodes 与 PlantCodes 同序映射）
    /// </summary>
    /// <returns>公司代码与映射工厂代码</returns>
    public Task<TaktEcTeSourcePlantCodeDto> GetEcTeSourcePlantCodeAsync()
    {
        EnsureThreeLayerContext();
        var companyCode = CurrentCompanyCode?.Trim() ?? string.Empty;
        if (companyCode.Length == 0)
        {
            throw new TaktBusinessException("当前公司代码不能为空");
        }
        var plantCode = ResolvePlantCodeFromSourceEcHeaderCompanyCode(companyCode);
        return Task.FromResult(new TaktEcTeSourcePlantCodeDto
        {
            CompanyCode = companyCode,
            PlantCode = plantCode,
        });
    }

    /// <summary>
    /// 获取尚未导入设变技术课主的来源设变列表（分页）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktEcTeSourceEcHeaderInputItemDto>> GetUnimportedSourceEcHeaderTeListAsync(TaktEcTeSourceEcHeaderInputQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        EnsureThreeLayerContext();
        var plantCode = ResolvePlantCodeFromSourceEcHeaderCompanyCode(CurrentCompanyCode);
        AssertRequestedPlantCodeMatches(queryDto.PlantCode, plantCode, CurrentCompanyCode);
        var predicate = UnimportedSourceEcHeaderQueryExpression(queryDto, plantCode);
        var (orderBy, isDesc) = ResolveUnimportedSourceEcHeaderOrder(queryDto.SortField, queryDto.SortDesc);
        var (data, total) = await _sourceEcHeaderRepository.GetPagedAsync(
            predicate,
            queryDto.PageIndex,
            queryDto.PageSize,
            orderBy,
            isDesc,
            null,
            x => x.Id,
            false);
        if (data == null || data.Count == 0)
        {
            return TaktPagedResult<TaktEcTeSourceEcHeaderInputItemDto>.Create(
                [],
                total,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var sourceEcHeaderIds = data.Select(x => x.Id).ToList();
        var detailCountMap = await CountSourceEcDetailsAsync(sourceEcHeaderIds);
        var items = data.Select(source => new TaktEcTeSourceEcHeaderInputItemDto
        {
            SourceEcHeaderId = source.Id,
            SourceEcCode = source.SourceEcCode,
            SourceModel = source.SourceModel,
            SourceTitle = source.SourceTitle,
            SourceIssueDate = source.SourceIssueDate,
            SourceStatus = source.SourceStatus,
            SourceTcjOwner = source.SourceTcjOwner,
            DetailCount = detailCountMap.GetValueOrDefault(source.Id),
        }).ToList();
        return TaktPagedResult<TaktEcTeSourceEcHeaderInputItemDto>.Create(
            items,
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 从来源设变导入设变技术课主、明细、附件，并初始化各部门执行行与设变通知
    /// </summary>
    /// <param name="dto">导入 DTO</param>
    /// <returns>导入结果</returns>
    public async Task<TaktEcTeImportFromSourceResultDto> ImportEcTeFromSourceAsync(TaktEcTeImportFromSourceDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        EnsureThreeLayerContext();
        if (dto.SourceEcHeaderIds == null || dto.SourceEcHeaderIds.Count == 0)
        {
            throw new TaktBusinessException("请至少选择一条来源设变");
        }
        var result = new TaktEcTeImportFromSourceResultDto();
        var today = DateTime.Today;
        foreach (var rawId in dto.SourceEcHeaderIds.Distinct(StringComparer.Ordinal))
        {
            if (!long.TryParse(rawId, out var sourceEcHeaderId) || sourceEcHeaderId <= 0)
            {
                result.FailCount += 1;
                result.Errors.Add($"来源设变ID无效: {rawId}");
                continue;
            }
            try
            {
                var sourceEcHeader = await _sourceEcHeaderRepository.GetByIdAsync(sourceEcHeaderId);
                if (sourceEcHeader == null
                    || sourceEcHeader.TenantCode != CurrentTenantCode
                    || sourceEcHeader.CompanyCode != CurrentCompanyCode)
                {
                    throw new TaktBusinessException($"来源设变不存在: {sourceEcHeaderId}");
                }
                var plantCode = ResolvePlantCodeFromSourceEcHeaderCompanyCode(sourceEcHeader.CompanyCode);
                AssertRequestedPlantCodeMatches(dto.PlantCode, plantCode, sourceEcHeader.CompanyCode);
                var alreadyImported = await _ecTeRepository.CountAsync(x =>
                    x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.PlantCode == plantCode
                    && x.EcCode == sourceEcHeader.SourceEcCode) > 0;
                if (alreadyImported)
                {
                    throw new TaktBusinessException($"设变 {sourceEcHeader.SourceEcCode} 已在工厂 {plantCode} 导入");
                }
                var sourceDetails = await _sourceEcLineRepository.GetListAsync(x => x.SourceEcHeaderId == sourceEcHeader.Id);
                var createDto = await BuildEcTeCreateFromSourceAsync(
                    sourceEcHeader,
                    sourceDetails,
                    plantCode,
                    ResolveSourceInputCultureCode(dto.CompanyDefaultCulture, dto.CultureCode),
                    today);
                var created = await CreateEcTeAsync(createDto);
                result.SuccessCount += 1;
                result.CreatedEcTeIds.Add(created.EcTeId.ToString());
            }
            catch (Exception ex)
            {
                result.FailCount += 1;
                result.Errors.Add(ex.Message);
            }
        }
        return result;
    }

    /// <summary>
    /// 从来源设变构建创建草稿 DTO（不落库；设变担当与实施范围须在前端 ec-form 填写后再 create）
    /// </summary>
    /// <param name="dto">草稿请求 DTO</param>
    /// <returns>创建 DTO</returns>
    public async Task<TaktEcTeCreateDto> GetEcTeDraftFromSourceEcHeaderAsync(TaktEcTeDraftFromSourceDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        EnsureThreeLayerContext();
        if (!long.TryParse(dto.SourceEcHeaderId, out var sourceEcHeaderId) || sourceEcHeaderId <= 0)
        {
            throw new TaktBusinessException("来源设变ID无效");
        }
        var sourceEcHeader = await _sourceEcHeaderRepository.GetByIdAsync(sourceEcHeaderId);
        if (sourceEcHeader == null
            || sourceEcHeader.TenantCode != CurrentTenantCode
            || sourceEcHeader.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException($"来源设变不存在: {sourceEcHeaderId}");
        }
        var plantCode = ResolvePlantCodeFromSourceEcHeaderCompanyCode(sourceEcHeader.CompanyCode);
        AssertRequestedPlantCodeMatches(dto.PlantCode, plantCode, sourceEcHeader.CompanyCode);
        var alreadyImported = await _ecTeRepository.CountAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.PlantCode == plantCode
            && x.EcCode == sourceEcHeader.SourceEcCode) > 0;
        if (alreadyImported)
        {
            throw new TaktBusinessException($"设变 {sourceEcHeader.SourceEcCode} 已在工厂 {plantCode} 导入");
        }
        var detailCount = await _sourceEcLineRepository.CountAsync(x => x.SourceEcHeaderId == sourceEcHeader.Id);
        // 超过阈值则不把明细塞进 HTTP 响应/浏览器（184k 行会远超 30MB 并拖垮前端）
        const int maxInlineDraftDetails = 5000;
        if (detailCount > maxInlineDraftDetails)
        {
            var headerOnly = await BuildEcTeCreateFromSourceAsync(
                sourceEcHeader,
                new List<TaktSourceEcLine>(),
                plantCode,
                ResolveSourceInputCultureCode(dto.CompanyDefaultCulture, dto.CultureCode),
                DateTime.Today);
            headerOnly.EcLeader = string.Empty;
            headerOnly.EcImplScope = TaktEcScopeConstants.AllDestination;
            headerOnly.EcControlScope = TaktEcControlScopeConstants.ByFinishedProduct;
            headerOnly.EcDetails = [];
            headerOnly.SourceEcHeaderId = sourceEcHeader.Id.ToString(CultureInfo.InvariantCulture);
            headerOnly.DetailsDeferred = true;
            headerOnly.DeferredDetailCount = detailCount;
            headerOnly.EcOldMaterialCodeGroup = await BuildSourceEcHeaderOldMaterialCodeGroupAsync(sourceEcHeader.Id);
            TaktLogger.Information(
                "[EcTePersist] 来源草稿省略明细 SourceEcHeaderId={SourceEcHeaderId} DeferredDetailCount={Count} OldMaterialCount={OldCount}",
                headerOnly.SourceEcHeaderId,
                detailCount,
                string.IsNullOrEmpty(headerOnly.EcOldMaterialCodeGroup)
                    ? 0
                    : headerOnly.EcOldMaterialCodeGroup.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Length);
            return headerOnly;
        }
        var sourceDetails = await _sourceEcLineRepository.GetListAsync(x => x.SourceEcHeaderId == sourceEcHeader.Id);
        var createDto = await BuildEcTeCreateFromSourceAsync(
            sourceEcHeader,
            sourceDetails,
            plantCode,
            ResolveSourceInputCultureCode(dto.CompanyDefaultCulture, dto.CultureCode),
            DateTime.Today);
        createDto.EcLeader = string.Empty;
        createDto.EcImplScope = TaktEcScopeConstants.AllDestination;
        createDto.EcControlScope = TaktEcControlScopeConstants.ByFinishedProduct;
        createDto.SourceEcHeaderId = sourceEcHeader.Id.ToString(CultureInfo.InvariantCulture);
        return createDto;
    }

    /// <summary>
    /// 若 CreateDto 带 SourceEcHeaderId 且明细为空，则从来源表明细物化 EcDetails（服务端落库，避免浏览器回传十万行 JSON）
    /// </summary>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task MaterializeEcDetailsFromSourceIfNeededAsync(TaktEcTeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.EcDetails is { Count: > 0 })
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(dto.SourceEcHeaderId)
            || !long.TryParse(dto.SourceEcHeaderId.Trim(), out var sourceEcHeaderId)
            || sourceEcHeaderId <= 0)
        {
            return;
        }
        var sourceEcHeader = await _sourceEcHeaderRepository.GetByIdAsync(sourceEcHeaderId);
        if (sourceEcHeader == null
            || sourceEcHeader.TenantCode != CurrentTenantCode
            || sourceEcHeader.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException($"来源设变不存在: {sourceEcHeaderId}");
        }
        var plantCode = ResolvePlantCodeFromSourceEcHeaderCompanyCode(sourceEcHeader.CompanyCode);
        AssertRequestedPlantCodeMatches(dto.PlantCode, plantCode, sourceEcHeader.CompanyCode);
        var sourceDetails = await _sourceEcLineRepository.GetListAsync(x => x.SourceEcHeaderId == sourceEcHeader.Id);
        var materialized = await BuildEcTeCreateFromSourceAsync(
            sourceEcHeader,
            sourceDetails,
            plantCode,
            string.IsNullOrWhiteSpace(dto.CultureCode) ? sourceEcHeader.CultureCode : dto.CultureCode,
            dto.EcEntryDate != default ? dto.EcEntryDate : DateTime.Today);
        dto.EcDetails = materialized.EcDetails;
        dto.DetailsDeferred = false;
        dto.DeferredDetailCount = dto.EcDetails?.Count ?? 0;
        if (string.IsNullOrWhiteSpace(dto.EcCode))
        {
            dto.EcCode = materialized.EcCode;
        }
        if (string.IsNullOrWhiteSpace(dto.EcTitle))
        {
            dto.EcTitle = materialized.EcTitle;
        }
        if (string.IsNullOrWhiteSpace(dto.EcContent))
        {
            dto.EcContent = materialized.EcContent;
        }
        if (string.IsNullOrWhiteSpace(dto.PlantCode))
        {
            dto.PlantCode = plantCode;
        }
        TaktLogger.Information(
            "[EcTePersist] 已从来源设变物化明细 SourceEcHeaderId={SourceEcHeaderId} DetailCount={Count} EcCode={EcCode}",
            dto.SourceEcHeaderId,
            dto.EcDetails?.Count ?? 0,
            dto.EcCode);
    }

    /// <summary>
    /// 从来源明细去重旧物料编码，拼为分号分隔清单（延后草稿旧品处理页签用；排除空与「0」）。
    /// </summary>
    /// <param name="sourceEcHeaderId">来源设变主表 Id</param>
    /// <returns>「旧物料;旧物料;…」；无有效编码返回空串</returns>
    private async Task<string> BuildSourceEcHeaderOldMaterialCodeGroupAsync(long sourceEcHeaderId)
    {
        if (sourceEcHeaderId <= 0)
        {
            return string.Empty;
        }

        var codes = await _db.Queryable<TaktSourceEcLine>()
            .Where(x => x.SourceEcHeaderId == sourceEcHeaderId && x.IsDeleted == 0)
            .Where(x => x.SourceOldMaterialCode != null && x.SourceOldMaterialCode != string.Empty)
            .Select(x => x.SourceOldMaterialCode)
            .Distinct()
            .ToListAsync();
        return JoinEffectiveOldMaterialCodes(codes);
    }

    /// <summary>
    /// 从已落库设变明细去重旧物料编码，拼为分号分隔清单（编辑态旧品处理页签用；排除空与「0」）。
    /// </summary>
    /// <param name="ecTeId">技术课主表 Id</param>
    /// <returns>「旧物料;旧物料;…」；无有效编码返回空串</returns>
    private async Task<string> BuildEcTeOldMaterialCodeGroupAsync(long ecTeId)
    {
        if (ecTeId <= 0)
        {
            return string.Empty;
        }

        var codes = await _db.Queryable<TaktEcDetail>()
            .Where(x => x.EcTeId == ecTeId && x.IsObsolete == 0 && x.IsDeleted == 0)
            .Where(x => x.EcOldMaterialCode != null && x.EcOldMaterialCode != string.Empty)
            .Select(x => x.EcOldMaterialCode)
            .Distinct()
            .ToListAsync();
        return JoinEffectiveOldMaterialCodes(codes);
    }

    /// <summary>
    /// 有效旧物料编码去重排序后拼成分号分隔组（排除空与占位「0」）。
    /// </summary>
    /// <param name="codes">原始编码集合</param>
    /// <returns>「旧物料;旧物料;…」或空串</returns>
    private static string JoinEffectiveOldMaterialCodes(IEnumerable<string?> codes)
    {
        ArgumentNullException.ThrowIfNull(codes);
        var ordered = codes
            .Where(TaktEcScopeConstants.HasEffectiveMaterialCode)
            .Select(x => x!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return ordered.Count == 0 ? string.Empty : string.Join(";", ordered) + ";";
    }

    /// <summary>
    /// 解析来源设变录入/导入请求中的区域文化（优先 CultureCode，其次公司默认文化）
    /// </summary>
    /// <param name="companyDefaultCulture">公司默认文化（兼容旧入参；写入实体列为 CultureCode）</param>
    /// <param name="cultureCode">区域文化编码</param>
    /// <returns>写入设变主表 CultureCode 的值</returns>
    private static string ResolveSourceInputCultureCode(string? companyDefaultCulture, string? cultureCode)
    {
        if (!string.IsNullOrWhiteSpace(cultureCode))
        {
            return cultureCode.Trim();
        }
        return companyDefaultCulture?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// 由来源设变公司代码解析目标工厂代码（Database:CompanyCodes 与 PlantCodes 同序下标映射）
    /// </summary>
    /// <param name="companyCode">来源设变公司代码</param>
    /// <returns>工厂代码</returns>
    private string ResolvePlantCodeFromSourceEcHeaderCompanyCode(string? companyCode)
    {
        var code = companyCode?.Trim() ?? string.Empty;
        if (code.Length == 0)
        {
            throw new TaktBusinessException("来源设变公司代码不能为空，无法解析工厂代码");
        }
        try
        {
            return _configuration.RequireDatabase().GetPlantCodeForCompanyCode(code);
        }
        catch (InvalidOperationException ex)
        {
            throw new TaktBusinessException(ex.Message);
        }
    }

    /// <summary>
    /// 校验前端传入的工厂代码与来源设变公司代码映射结果一致
    /// </summary>
    /// <param name="requestedPlantCode">前端传入的工厂代码（可为空）</param>
    /// <param name="resolvedPlantCode">服务端解析的工厂代码</param>
    /// <param name="companyCode">来源设变公司代码</param>
    private static void AssertRequestedPlantCodeMatches(string? requestedPlantCode, string resolvedPlantCode, string companyCode)
    {
        if (string.IsNullOrWhiteSpace(requestedPlantCode))
        {
            return;
        }
        if (!string.Equals(requestedPlantCode.Trim(), resolvedPlantCode, StringComparison.OrdinalIgnoreCase))
        {
            throw new TaktBusinessException($"工厂代码须与公司代码映射一致（{companyCode}→{resolvedPlantCode}）");
        }
    }

    /// <summary>
    /// 将来源设变主从映射为设变技术课创建 DTO（SourceTcjOwner 不写入 EcLeader，须导入后手工指定设变担当）
    /// </summary>
    /// <param name="sourceEcHeader">来源设变主</param>
    /// <param name="sourceDetails">来源设变明细</param>
    /// <param name="plantCode">目标工厂</param>
    /// <param name="companyDefaultCulture">公司默认文化</param>
    /// <param name="entryDate">录入日期</param>
    /// <returns>创建 DTO</returns>
    private async Task<TaktEcTeCreateDto> BuildEcTeCreateFromSourceAsync(
        TaktSourceEcHeader sourceEcHeader,
        List<TaktSourceEcLine> sourceDetails,
        string plantCode,
        string? companyDefaultCulture,
        DateTime entryDate)
    {
        var ecCode = sourceEcHeader.SourceEcCode ?? string.Empty;
        var materialCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rootMaterialCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var detail in sourceDetails)
        {
            TaktEcDetailMaterialPlantMapper.CollectMaterialCode(detail.SourceRootMaterialCode, materialCodes);
            TaktEcDetailMaterialPlantMapper.CollectMaterialCode(detail.SourceRootMaterialCode, rootMaterialCodes);
            TaktEcDetailMaterialPlantMapper.CollectMaterialCode(detail.SourceParentMaterialCode, materialCodes);
            TaktEcDetailMaterialPlantMapper.CollectMaterialCode(detail.SourceOldMaterialCode, materialCodes);
            TaktEcDetailMaterialPlantMapper.CollectMaterialCode(detail.SourceNewMaterialCode, materialCodes);
        }
        var materialsByCode = await LoadMaterialPlantsByCodesAsync(plantCode, materialCodes);
        var modelCodeByRootMaterial = await LoadModelCodesByMaterialCodesAsync(rootMaterialCodes);
        var fallbackModelCode = sourceEcHeader.SourceModel?.Trim() ?? string.Empty;
        var cultureCode = companyDefaultCulture ?? string.Empty;
        var ecDetails = TaktEcSourceEcHeaderMapper.MapDetailCreateDtos(
            sourceDetails,
            plantCode,
            ecCode,
            CurrentTenantCode,
            CurrentCompanyCode,
            cultureCode,
            sourceEcHeader.SourceIssueDate,
            fallbackModelCode,
            materialsByCode,
            modelCodeByRootMaterial);
        return new TaktEcTeCreateDto
        {
            TenantCode = CurrentTenantCode,
            CompanyCode = CurrentCompanyCode,
            CultureCode = companyDefaultCulture ?? string.Empty,
            PlantCode = plantCode,
            EcCode = ecCode,
            EcIssueDate = sourceEcHeader.SourceIssueDate,
            ChangeStatus = TaktEcSourceStatusMapper.MapToChangeStatusOrThrow(sourceEcHeader.SourceStatus),
            EcTitle = sourceEcHeader.SourceTitle,
            EcContent = sourceEcHeader.SourceEcContent,
            EcLeader = string.Empty,
            EcLossAmount = sourceEcHeader.SourceUnitCost + sourceEcHeader.SourceMoldModificationCost,
            EcImplScope = TaktEcScopeConstants.AllDestination,
            EcControlScope = TaktEcControlScopeConstants.ByFinishedProduct,
            EcEntryDate = entryDate,
            EcStatus = 1,
            EcDetails = ecDetails,
            Attachments = TaktEcSourceAttachmentMapper.MapAttachments(
                sourceEcHeader,
                ecCode,
                CurrentTenantCode,
                CurrentCompanyCode,
                companyDefaultCulture ?? string.Empty).Adapt<List<TaktEcAttachmentCreateDto>>(),
        };
    }

    /// <summary>
    /// 明细 BulkCopy 落库（禁止再对十万行走 Insertable 分批）
    /// </summary>
    /// <param name="ecCode">设变单号</param>
    /// <param name="ecdetails">明细实体列表</param>
    /// <returns>任务</returns>
    private async Task CreateEcDetailsInBatchesAsync(string ecCode, List<TaktEcDetail> ecdetails)
    {
        ArgumentNullException.ThrowIfNull(ecdetails);
        var total = ecdetails.Count;
        if (total == 0)
        {
            return;
        }

        TaktLogger.Information(
            "[EcTePersist] 明细开始 BulkCopy 落库 Total={Total} EcCode={EcCode}",
            total,
            ecCode);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        await _ecDetailRepository.CreateRangeAsync(ecdetails);
        sw.Stop();
        TaktLogger.Information(
            "[EcTePersist] 明细落库完成 Total={Total} ElapsedMs={ElapsedMs} EcCode={EcCode}",
            total,
            sw.ElapsedMilliseconds,
            ecCode);
    }

    /// <summary>
    /// 删除该设变下全部部门执行行。
    /// 有 EcCode 时按单号整批清理（禁止对十万明细逐行 Cascade）。
    /// </summary>
    /// <param name="entity">设变技术课主</param>
    /// <returns>任务</returns>
    private async Task DeleteDeptExecRowsForEcAsync(TaktEcTe entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (!string.IsNullOrWhiteSpace(entity.EcCode))
        {
            TaktLogger.Information(
                "[EcTePersist] 按设变号清理部门执行行 EcCode={EcCode}",
                entity.EcCode);
            await _ecExecPersistence.DeleteAllByEcCodeAsync(entity.EcCode);
            return;
        }

        var details = await _ecDetailRepository.GetListAsync(x => x.EcTeId == entity.Id);
        foreach (var detail in details)
        {
            await _ecExecPersistence.DeleteByDetailIdCascadeAsync(detail.Id);
        }
    }

    /// <summary>
    /// 按 EcImplScope 生成部门执行行；可选创建通知
    /// </summary>
    /// <param name="entity">设变主表</param>
    /// <param name="createNotificationIfMissing">无通知时是否创建</param>
    /// <param name="notificationDate">通知日期</param>
    /// <returns>派生结果（含各部门条数）</returns>
    private async Task<TaktEcScopeExecApplyResult> ApplyScopeExecAndMaybeNotifyAsync(
        TaktEcTe entity,
        bool createNotificationIfMissing,
        DateTime? notificationDate = null)
    {
        TaktLogger.Information(
            "[EcTePersist] 加载明细用于部门派生 EcCode={EcCode}",
            entity.EcCode);
        var details = await _ecDetailRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.EcTeId == entity.Id
            && x.IsObsolete == 0);
        TaktLogger.Information(
            "[EcTePersist] 已加载明细 DetailCount={DetailCount} EcCode={EcCode}",
            details.Count,
            entity.EcCode);
        if (details.Count == 0)
        {
            TaktLogger.Information(
                "[EcTePersist] 无明细，跳过部门执行派生 EcCode={EcCode}",
                entity.EcCode);
            return TaktEcScopeExecApplyResult.Empty;
        }
        var applyResult = await _ecImplScopeExecOrchestrator.ApplyAsync(entity, details);
        if (createNotificationIfMissing && applyResult.DeptCodes.Count > 0)
        {
            var existingNotification = await _ecNotificationRepository.FirstAsync(x =>
                x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.EcTeId == entity.Id
                && x.IsDeleted == 0);
            if (existingNotification == null)
            {
                var notifyDate = (notificationDate ?? entity.EcEntryDate).Date;
                if (notifyDate == default)
                {
                    notifyDate = DateTime.Today;
                }
                var deptCodes = applyResult.DeptCodes;
                var deptNames = await ResolveDeptDisplayNamesAsync(deptCodes);
                const int notificationMethod = 2;
                var notificationNo = await NextEcNotificationCodeAsync(notificationMethod);
                var notification = new TaktEcNotification
                {
                    TenantCode = CurrentTenantCode,
                    CompanyCode = CurrentCompanyCode,
                    PlantCode = entity.PlantCode,
                    EcNotificationCode = notificationNo,
                    EcTeId = entity.Id,
                    EcCode = entity.EcCode,
                    EcTitle = entity.EcTitle,
                    EcNotificationDate = notifyDate,
                    EcNotificationDeptCodes = string.Join(",", deptCodes),
                    EcNotificationDeptNames = string.Join(",", deptNames),
                    EcNotificationMethod = notificationMethod,
                    EcNotificationStatus = 0,
                };
                var isUnique = await _uniqueValidator.IsUniqueAsync(
                    _ecNotificationRepository,
                    x => x.CompanyCode == notification.CompanyCode
                        && x.EcNotificationCode == notification.EcNotificationCode);
                if (!isUnique)
                {
                    throw new TaktBusinessException($"工程变更通知单号 {notificationNo} 已存在");
                }
                await _ecNotificationRepository.CreateAsync(notification);
                TaktLogger.Information(
                    "[EcTePersist] 已创建设变通知 EcCode={EcCode} NotificationCode={NotificationCode} Depts={Depts}",
                    entity.EcCode,
                    notificationNo,
                    applyResult.FormatSummary());
            }
        }
        await _handoffMailService.TryDispatchAsync(entity);
        await _ecTeStatusSynchronizer.RefreshByEcCodeAsync(entity.EcCode);
        TaktLogger.Information(
            "[EcTePersist] 部门执行派生结束，已按执行部门输入回写 EcStatus EcCode={EcCode}",
            entity.EcCode);
        return applyResult;
    }

    /// <summary>
    /// 按通知方式从编码规则取下一通知单号
    /// </summary>
    /// <param name="notificationMethod">通知方式（1=系统通知 2=邮件 3=纸质 4=会议）</param>
    /// <returns>通知单号</returns>
    private async Task<string> NextEcNotificationCodeAsync(int notificationMethod)
    {
        var ruleCode = TaktEcFlowConstants.ResolveNotificationRuleCode(notificationMethod);
        var existingRows = await _ecNotificationRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            ruleCode,
            existingRows.Select(x => (string?)x.EcNotificationCode).ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("工程变更通知单号生成失败");
        }
        return generated.BusinessCode.Trim();
    }

    /// <summary>
    /// 按部门编码顺序解析部门显示名称（缺失时回退为编码本身）
    /// </summary>
    /// <param name="deptCodes">部门编码列表</param>
    /// <returns>与编码顺序一致的部门名称列表</returns>
    private async Task<IReadOnlyList<string>> ResolveDeptDisplayNamesAsync(IReadOnlyList<string> deptCodes)
    {
        if (deptCodes == null || deptCodes.Count == 0)
        {
            return Array.Empty<string>();
        }
        var codeList = deptCodes
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var depts = await _deptRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && codeList.Contains(x.DeptCode));
        var nameByCode = depts.ToDictionary(x => x.DeptCode, x => x.DeptName1, StringComparer.Ordinal);
        var names = new List<string>(deptCodes.Count);
        foreach (var code in deptCodes)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                continue;
            }
            var trimmed = code.Trim();
            names.Add(nameByCode.TryGetValue(trimmed, out var name) && !string.IsNullOrWhiteSpace(name)
                ? name
                : trimmed);
        }
        return names;
    }

    /// <summary>
    /// 按目标工厂与物料编码批量加载工厂物料
    /// </summary>
    /// <param name="plantCode">工厂代码</param>
    /// <param name="materialCodes">物料编码集合</param>
    /// <returns>物料编码 → 工厂物料</returns>
    private async Task<Dictionary<string, TaktMaterialPlant>> LoadMaterialPlantsByCodesAsync(
        string plantCode,
        IReadOnlySet<string> materialCodes)
    {
        if (materialCodes.Count == 0)
        {
            return new Dictionary<string, TaktMaterialPlant>(StringComparer.OrdinalIgnoreCase);
        }
        var codeList = materialCodes.ToList();
        var materials = await _materialPlantRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.PlantCode == plantCode
            && codeList.Contains(x.MaterialCode));
        return materials.ToDictionary(x => x.MaterialCode, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 按根物料编码批量加载机种编码（TaktModelDestination；同物料取 SortOrder 最小）
    /// </summary>
    /// <param name="materialCodes">根物料编码集合</param>
    /// <returns>物料编码 → 机种编码</returns>
    private async Task<Dictionary<string, string>> LoadModelCodesByMaterialCodesAsync(
        IReadOnlySet<string> materialCodes)
    {
        if (materialCodes.Count == 0)
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
        var codeList = materialCodes.ToList();
        var destinations = await _modelDestinationRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && codeList.Contains(x.MaterialCode));
        return TaktEcDetailMaterialPlantMapper.BuildModelCodeByMaterialLookup(destinations);
    }

    /// <summary>
    /// 按当前页来源设变主键分组计数明细，不加载明细行
    /// </summary>
    /// <param name="sourceEcHeaderIds">当前页来源设变主键</param>
    /// <returns>来源设变主键到明细行数</returns>
    private async Task<Dictionary<long, int>> CountSourceEcDetailsAsync(IReadOnlyList<long> sourceEcHeaderIds)
    {
        if (sourceEcHeaderIds.Count == 0)
        {
            return new Dictionary<long, int>();
        }
        var parameters = new Dictionary<string, object?>(sourceEcHeaderIds.Count + 2)
        {
            ["tenantCode"] = CurrentTenantCode,
            ["companyCode"] = CurrentCompanyCode,
        };
        var idNames = new string[sourceEcHeaderIds.Count];
        for (var i = 0; i < sourceEcHeaderIds.Count; i++)
        {
            var name = $"id{i}";
            idNames[i] = "@" + name;
            parameters[name] = sourceEcHeaderIds[i];
        }
        var sql = "SELECT source_ec_header_id, COUNT(1) AS detail_count"
            + " FROM takt_logistics_manufacturing_ec_source_detail"
            + " WHERE tenant_code = @tenantCode AND company_code = @companyCode AND is_deleted = 0"
            + " AND source_ec_header_id IN (" + string.Join(", ", idNames) + ")"
            + " GROUP BY source_ec_header_id";
        var rows = await _sourceEcLineRepository.QueryReadOnlySqlAsync(sql, parameters);
        var map = new Dictionary<long, int>(rows.Count);
        foreach (var row in rows)
        {
            if (!row.TryGetValue("source_ec_header_id", out var idValue) || idValue == null)
            {
                continue;
            }
            var count = row.TryGetValue("detail_count", out var countValue) && countValue != null
                ? Convert.ToInt32(countValue, CultureInfo.InvariantCulture)
                : 0;
            map[Convert.ToInt64(idValue, CultureInfo.InvariantCulture)] = count;
        }
        return map;
    }

    /// <summary>
    /// 解析未导入来源设变排序。仅设变号码、明细行数、发行日期；未知字段回退为发行日期升序，第二排序由调用方固定为主键升序
    /// </summary>
    /// <param name="sortField">前端列字段</param>
    /// <param name="sortDesc">是否降序</param>
    /// <returns>排序表达式与方向</returns>
    private static (Expression<Func<TaktSourceEcHeader, object>> OrderBy, bool Desc) ResolveUnimportedSourceEcHeaderOrder(
        string? sortField,
        bool sortDesc)
    {
        var key = (sortField ?? string.Empty).Trim().ToLowerInvariant();
        var known = key is "sourceeccode" or "detailcount" or "sourceissuedate";
        Expression<Func<TaktSourceEcHeader, object>> orderBy = key switch
        {
            "sourceeccode" => x => x.SourceEcCode,
            "detailcount" => x => SqlFunc.Subqueryable<TaktSourceEcLine>()
                .Where(d => d.TenantCode == x.TenantCode
                    && d.CompanyCode == x.CompanyCode
                    && d.IsDeleted == 0
                    && d.SourceEcHeaderId == x.Id)
                .Count(),
            _ => x => x.SourceIssueDate,
        };
        return (orderBy, known && sortDesc);
    }

    /// <summary>
    /// 构建未导入来源设变查询表达式。已导入单号用设变主表相关子查询排除，避免把设变主表整表载入内存
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <param name="plantCode">目标工厂代码</param>
    /// <returns>查询表达式</returns>
    private Expression<Func<TaktSourceEcHeader, bool>> UnimportedSourceEcHeaderQueryExpression(
        TaktEcTeSourceEcHeaderInputQueryDto queryDto,
        string plantCode)
    {
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        var exp = Expressionable.Create<TaktSourceEcHeader>()
            .And(x => x.TenantCode == tenantCode && x.CompanyCode == companyCode)
            .And(x => !SqlFunc.Subqueryable<TaktEcTe>()
                .Where(ec => ec.TenantCode == tenantCode
                    && ec.CompanyCode == companyCode
                    && ec.PlantCode == plantCode
                    && ec.IsDeleted == 0
                    && ec.EcCode == x.SourceEcCode)
                .Any());
        if (!string.IsNullOrWhiteSpace(queryDto.SourceEcCode))
        {
            var sourceEcCode = queryDto.SourceEcCode.Trim();
            exp = exp.And(x => x.SourceEcCode.Contains(sourceEcCode));
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceTitle))
        {
            var sourceTitle = queryDto.SourceTitle.Trim();
            exp = exp.And(x => x.SourceTitle.Contains(sourceTitle));
        }
        if (!string.IsNullOrWhiteSpace(queryDto.KeyWords))
        {
            var keywords = queryDto.KeyWords.Trim();
            exp = exp.And(x =>
                x.SourceEcCode.Contains(keywords)
                || x.SourceModel.Contains(keywords)
                || x.SourceTitle.Contains(keywords)
                || (x.SourceTcjOwner != null && x.SourceTcjOwner.Contains(keywords))
                || (x.SourceStatus != null && x.SourceStatus.Contains(keywords)));
        }
        return exp.ToExpression();
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 将主表实体映射为表头 DTO（忽略明细/附件/通知导航，避免主表↔明细环导致 Adapt/JSON 失败）。
    /// </summary>
    /// <param name="data">主表实体列表</param>
    /// <returns>仅表头的 DTO 列表</returns>
    internal static List<TaktEcTeDto> MapHeaderList(IReadOnlyList<TaktEcTe> data)
    {
        if (data == null || data.Count == 0)
        {
            return new List<TaktEcTeDto>();
        }

        var config = new TypeAdapterConfig();
        config.NewConfig<TaktEcTe, TaktEcTeDto>()
            .Ignore(d => d.EcDetails)
            .Ignore(d => d.Attachments)
            .Ignore(d => d.Notifications);
        return data.Adapt<List<TaktEcTeDto>>(config);
    }

    /// <summary>
    /// 查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    internal static Expression<Func<TaktEcTe, bool>> QueryExpression(TaktEcTeQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktEcTe>();

        if (!string.IsNullOrEmpty(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords;
            exp = exp.And(x =>
                (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.EcCode != null && x.EcCode.Contains(keywords))
                || SqlFunc.ToString(x.ChangeStatus).Contains(keywords)
                || (x.EcTitle != null && x.EcTitle.Contains(keywords))
                || (x.EcContent != null && x.EcContent.Contains(keywords))
                || (x.EcLeader != null && x.EcLeader.Contains(keywords))
                || SqlFunc.ToString(x.EcLossAmount).Contains(keywords)
                || SqlFunc.ToString(x.EcImplScope).Contains(keywords)
                || SqlFunc.ToString(x.EcControlScope).Contains(keywords)
                || (x.EcOldPartDisposition != null && x.EcOldPartDisposition.Contains(keywords))
                || SqlFunc.ToString(x.EcStatus).Contains(keywords)
                || (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.ExtField != null && x.ExtField.Contains(keywords))
                || (x.Remark != null && x.Remark.Contains(keywords))
                || SqlFunc.ToString(x.EcIssueDate).Contains(keywords)
                || SqlFunc.ToString(x.EcEntryDate).Contains(keywords)
                || SqlFunc.ToString(x.CreatedAt).Contains(keywords)
            );
        }

        if (!string.IsNullOrEmpty(queryDto?.PlantCode))
        {
            exp = exp.And(x => x.PlantCode != null && x.PlantCode.Contains(queryDto.PlantCode));
        }

        if (!string.IsNullOrEmpty(queryDto?.EcCode))
        {
            exp = exp.And(x => x.EcCode != null && x.EcCode.Contains(queryDto.EcCode));
        }

        if (queryDto?.ChangeStatus.HasValue == true)
        {
            exp = exp.And(x => x.ChangeStatus == queryDto.ChangeStatus);
        }

        if (!string.IsNullOrEmpty(queryDto?.EcTitle))
        {
            exp = exp.And(x => x.EcTitle != null && x.EcTitle.Contains(queryDto.EcTitle));
        }

        if (!string.IsNullOrEmpty(queryDto?.EcContent))
        {
            exp = exp.And(x => x.EcContent != null && x.EcContent.Contains(queryDto.EcContent));
        }

        if (!string.IsNullOrEmpty(queryDto?.EcLeader))
        {
            exp = exp.And(x => x.EcLeader != null && x.EcLeader.Contains(queryDto.EcLeader));
        }

        if (queryDto?.EcLossAmount.HasValue == true)
        {
            exp = exp.And(x => x.EcLossAmount == queryDto.EcLossAmount);
        }

        if (queryDto?.EcImplScope.HasValue == true)
        {
            exp = exp.And(x => x.EcImplScope == queryDto.EcImplScope);
        }

        if (queryDto?.EcControlScope.HasValue == true)
        {
            exp = exp.And(x => x.EcControlScope == queryDto.EcControlScope);
        }

        if (!string.IsNullOrEmpty(queryDto?.EcOldPartDisposition))
        {
            exp = exp.And(x => x.EcOldPartDisposition != null && x.EcOldPartDisposition.Contains(queryDto.EcOldPartDisposition));
        }

        if (queryDto?.EcStatus.HasValue == true)
        {
            exp = exp.And(x => x.EcStatus == queryDto.EcStatus);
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

        if (queryDto?.EcIssueDateStart.HasValue == true)
        {
            exp = exp.And(x => x.EcIssueDate >= queryDto.EcIssueDateStart);
        }

        if (queryDto?.EcIssueDateEnd.HasValue == true)
        {
            exp = exp.And(x => x.EcIssueDate <= queryDto.EcIssueDateEnd);
        }

        if (queryDto?.EcEntryDateStart.HasValue == true)
        {
            exp = exp.And(x => x.EcEntryDate >= queryDto.EcEntryDateStart);
        }

        if (queryDto?.EcEntryDateEnd.HasValue == true)
        {
            exp = exp.And(x => x.EcEntryDate <= queryDto.EcEntryDateEnd);
        }

        if (queryDto?.CreatedAtStart.HasValue == true)
        {
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart);
        }

        if (queryDto?.CreatedAtEnd.HasValue == true)
        {
            exp = exp.And(x => x.CreatedAt <= queryDto.CreatedAtEnd);
        }

        AppendExecDeptExists(exp, queryDto?.ExecDeptCode);

        return exp.ToExpression();
    }

    /// <summary>
    /// 按执行部门反查：主表设变号在该部门执行表中存在未作废行才进入清单。
    /// </summary>
    /// <param name="exp">主表查询</param>
    /// <param name="execDeptCode">执行部门编码</param>
    private static void AppendExecDeptExists(Expressionable<TaktEcTe> exp, string? execDeptCode)
    {
        var deptCode = execDeptCode?.Trim();
        if (string.IsNullOrEmpty(deptCode))
        {
            return;
        }
        switch (deptCode)
        {
            case TaktEcDeptCodes.Pc:
                exp.And(x => SqlFunc.Subqueryable<TaktEcPc>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Pur:
                exp.And(x => SqlFunc.Subqueryable<TaktEcPur>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Iqc:
                exp.And(x => SqlFunc.Subqueryable<TaktEcIqc>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Mc:
                exp.And(x => SqlFunc.Subqueryable<TaktEcMc>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Mtl:
                exp.And(x => SqlFunc.Subqueryable<TaktEcMtl>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Mfg2:
                exp.And(x => SqlFunc.Subqueryable<TaktEcMfg2>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Mfg1:
                exp.And(x => SqlFunc.Subqueryable<TaktEcMfg1>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Qc:
                exp.And(x => SqlFunc.Subqueryable<TaktEcQc>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
            case TaktEcDeptCodes.Me:
                exp.And(x => SqlFunc.Subqueryable<TaktEcMe>().Where(s =>
                    s.TenantCode == x.TenantCode
                    && s.CompanyCode == x.CompanyCode
                    && s.PlantCode == x.PlantCode
                    && s.EcCode == x.EcCode
                    && s.IsDeleted == 0
                    && s.IsObsolete == 0).Any());
                break;
        }
    }
}
