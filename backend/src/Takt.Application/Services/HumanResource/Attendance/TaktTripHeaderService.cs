// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.HumanResource.Attendance
// 文件名称：TaktTripHeaderService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：出差信息应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.HumanResource.Attendance;
using Takt.Domain.Entities.HumanResource.Attendance;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.HumanResource.Attendance;

/// <summary>
/// 出差信息应用服务
/// </summary>
public class TaktTripHeaderService : TaktServiceBase, ITaktTripHeaderService
{
    private readonly ITaktApprovalRepository<TaktTripHeader> _tripHeaderRepository;
    private readonly ITaktCompanyRepository<TaktTripLine> _tripLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tripHeaderRepository">出差信息仓储</param>
    /// <param name="tripLineRepository">TripLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktTripHeaderService(
        ITaktApprovalRepository<TaktTripHeader> tripHeaderRepository,
        ITaktCompanyRepository<TaktTripLine> tripLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _tripHeaderRepository = tripHeaderRepository;
        _tripLineRepository = tripLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取出差信息列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktTripHeaderDto>> GetTripHeaderListAsync(TaktTripHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktTripHeaderDto>.Create(
                new List<TaktTripHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _tripHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktTripHeaderDto>.Create(
            data.Adapt<List<TaktTripHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取出差信息
    /// </summary>
    /// <param name="id">出差信息ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktTripHeaderDto?> GetTripHeaderByIdAsync(long id)
    {
        var entity = await _tripHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktTripHeaderDto>();
        await FillTripHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取出差信息选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetTripHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktTripHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.TripStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.TripCode != null && x.TripCode.Contains(normalizedKeyword!))
                || (x.DeptName != null && x.DeptName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _tripHeaderRepository.GetListAsync(
            predicate,
            x => x.DeptName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.TripCode,
            DictLabel = e.DeptName ?? e.TripCode,
        }).ToList();
    }

    /// <summary>
    /// 创建出差信息
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktTripHeaderDto> CreateTripHeaderAsync(TaktTripHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktTripHeader>();
        var isUnique_ix_takt_human_resource_attendance_trip_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _tripHeaderRepository,
            x => x.TripCode == entity.TripCode);
        if (!isUnique_ix_takt_human_resource_attendance_trip_header_code_unique)
        {
            throw new TaktBusinessException("出差信息的TripCode已存在");
        }
        entity = await _tripHeaderRepository.CreateAsync(entity);
                await SaveTripHeaderChildrenAsync(entity, dto);
        return await GetTripHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktTripHeaderDto>();
    }

    /// <summary>
    /// 更新出差信息
    /// </summary>
    /// <param name="id">出差信息ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktTripHeaderDto> UpdateTripHeaderAsync(long id, TaktTripHeaderUpdateDto dto)
    {
        var entity = await _tripHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("出差信息不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_human_resource_attendance_trip_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _tripHeaderRepository,
            x => x.TripCode == entity.TripCode,
            id);
        if (!isUnique_ix_takt_human_resource_attendance_trip_header_code_unique)
        {
            throw new TaktBusinessException("出差信息的TripCode已存在");
        }
        await _tripHeaderRepository.UpdateAsync(entity);
                await SaveTripHeaderChildrenAsync(entity, dto);
        return await GetTripHeaderByIdAsync(id) ?? throw new TaktBusinessException("出差信息不存在");
    }

    /// <summary>
    /// 删除出差信息
    /// </summary>
    /// <param name="id">出差信息ID</param>
    /// <returns>任务</returns>
    public async Task DeleteTripHeaderByIdAsync(long id)
    {
        var entity = await _tripHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("出差信息不存在或已删除");
        }
        await _tripLineRepository.DeleteAsync(x => x.TripHeaderId == entity.Id);
        var deleted = await _tripHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("出差信息不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除出差信息
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteTripHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteTripHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新出差信息状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktTripHeaderDto> UpdateTripHeaderStatusAsync(TaktTripHeaderStatusDto dto)
    {
        var entity = await _tripHeaderRepository.GetByIdAsync(dto.TripHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("出差信息不存在");
        }
        entity.TripStatus = dto.TripStatus;
        await _tripHeaderRepository.UpdateAsync(entity);
        return await GetTripHeaderByIdAsync(dto.TripHeaderId) ?? throw new TaktBusinessException("出差信息不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetTripHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktTripHeaderTemplateDto>(
            sheetName ?? "TripHeaderTpl",
            fileName ?? "出差信息导入模板.xlsx");
    }

    /// <summary>
    /// 导入出差信息
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportTripHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktTripHeaderImportDto>(fileStream, sheetName ?? "TripHeaderTpl");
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
                var entity = rows[i].Adapt<TaktTripHeader>();
                var importKey = $"{entity.TripCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（TripCode）");
                }
                var isUnique_ix_takt_human_resource_attendance_trip_header_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _tripHeaderRepository,
                    x => x.TripCode == entity.TripCode);
                if (!isUnique_ix_takt_human_resource_attendance_trip_header_code_unique)
                {
                    throw new TaktBusinessException("出差信息的TripCode已存在");
                }
                await _tripHeaderRepository.CreateAsync(entity);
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
    /// 导出出差信息
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportTripHeaderAsync(TaktTripHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktTripHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktTripHeaderExportDto>(),
                sheetName ?? "TripHeader",
                fileName ?? "出差信息导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _tripHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktTripHeaderExportDto>(),
                sheetName ?? "TripHeader",
                fileName ?? "出差信息导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktTripHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "TripHeader",
            fileName ?? "出差信息导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废出差明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="tripHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkTripLinesObsoleteAsync(long tripHeaderId)
    {
        if (tripHeaderId <= 0)
        {
            return;
        }
        var rows = await _tripLineRepository.GetListAsync(
            x => x.TripHeaderId == tripHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _tripLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充出差信息详情（加载 OneToMany 子表：出差明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillTripHeaderDetailsAsync(TaktTripHeaderDto dto, TaktTripHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 出差明细 → dto.Lines（含作废行）
        var lines = await _tripLineRepository.GetListAsync(x => x.TripHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktTripLineDto>>();
    }

    /// <summary>
    /// 保存出差信息子表级联（出差明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveTripHeaderChildrenAsync(TaktTripHeader entity, TaktTripHeaderCreateDto dto)
    {
        // 出差明细（Lines）
        List<TaktTripLineUpdateDto>? linesForSave;
        if (dto is TaktTripHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktTripLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        if (linesForSave is not { Count: > 0 })
        {
            await MarkTripLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _tripLineRepository.GetListAsync(x => x.TripHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktTripLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < linesForSave.Count; i++)
            {
                var childDto = linesForSave[i];
                childDto.TripHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("出差明细第{i + 1}项与本次提交的其他项重复（CompanyCode、TripHeaderId、LineNumber）");
                }
                if (childDto.TripLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.TripLineId, out var target))
                    {
                        throw new TaktBusinessException("出差明细不存在（TripLineId={childDto.TripLineId}）");
                    }
                    if (target.TripHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("出差明细不属于当前主表（TripLineId={childDto.TripLineId}）");
                    }
                    submittedIds.Add(childDto.TripLineId);
                    var isUniqueUpdate_ix_takt_human_resource_attendance_trip_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _tripLineRepository,
                        x => x.TripHeaderId == x.TripHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.TripLineId);
                    if (!isUniqueUpdate_ix_takt_human_resource_attendance_trip_line_unique)
                    {
                        throw new TaktBusinessException("出差明细的TripHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.TripLineId;
                    target.TripHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _tripLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_human_resource_attendance_trip_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _tripLineRepository,
                        x => x.TripHeaderId == x.TripHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_takt_human_resource_attendance_trip_line_unique)
                    {
                        throw new TaktBusinessException("出差明细的TripHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktTripLine>();
                    child.Id = 0;
                    child.TripHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _tripLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.TripCode) ? entity.TripCode : entity.Id.ToString();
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
                await _tripLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建出差信息查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktTripHeader, bool>> QueryExpression(TaktTripHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktTripHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.TripCode != null && x.TripCode.Contains(keywords))
                || (x.DeptName != null && x.DeptName.Contains(keywords))
                || (x.Destination != null && x.Destination.Contains(keywords))
                || (x.Reason != null && x.Reason.Contains(keywords))
                || (x.HandlingByName != null && x.HandlingByName.Contains(keywords))
                || (x.HandlingComment != null && x.HandlingComment.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.TripCode))
        {
            var tripCode = queryDto.TripCode;
            exp = exp.And(x => x.TripCode != null && x.TripCode.Contains(tripCode));
        }

        if (queryDto?.DeptId.HasValue == true)
        {
            var deptId = queryDto.DeptId.Value;
            exp = exp.And(x => x.DeptId == deptId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DeptName))
        {
            var deptName = queryDto.DeptName;
            exp = exp.And(x => x.DeptName != null && x.DeptName.Contains(deptName));
        }

        if (queryDto?.TripType.HasValue == true)
        {
            var tripType = queryDto.TripType.Value;
            exp = exp.And(x => x.TripType == tripType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Destination))
        {
            var destination = queryDto.Destination;
            exp = exp.And(x => x.Destination != null && x.Destination.Contains(destination));
        }

        if (queryDto?.PlannedDays.HasValue == true)
        {
            var plannedDays = queryDto.PlannedDays.Value;
            exp = exp.And(x => x.PlannedDays == plannedDays);
        }

        if (queryDto?.TotalEmployees.HasValue == true)
        {
            var totalEmployees = queryDto.TotalEmployees.Value;
            exp = exp.And(x => x.TotalEmployees == totalEmployees);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Reason))
        {
            var reason = queryDto.Reason;
            exp = exp.And(x => x.Reason != null && x.Reason.Contains(reason));
        }

        if (queryDto?.HandlingBy.HasValue == true)
        {
            var handlingBy = queryDto.HandlingBy.Value;
            exp = exp.And(x => x.HandlingBy == handlingBy);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HandlingByName))
        {
            var handlingByName = queryDto.HandlingByName;
            exp = exp.And(x => x.HandlingByName != null && x.HandlingByName.Contains(handlingByName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HandlingComment))
        {
            var handlingComment = queryDto.HandlingComment;
            exp = exp.And(x => x.HandlingComment != null && x.HandlingComment.Contains(handlingComment));
        }

        if (queryDto?.TripStatus.HasValue == true)
        {
            var tripStatus = queryDto.TripStatus.Value;
            exp = exp.And(x => x.TripStatus == tripStatus);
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

        if (queryDto?.StartDateStart.HasValue == true)
        {
            var startDateStart = queryDto.StartDateStart.Value;
            exp = exp.And(x => x.StartDate >= startDateStart);
        }

        if (queryDto?.StartDateEnd.HasValue == true)
        {
            var startDateEnd = queryDto.StartDateEnd.Value;
            exp = exp.And(x => x.StartDate <= startDateEnd);
        }

        if (queryDto?.EndDateStart.HasValue == true)
        {
            var endDateStart = queryDto.EndDateStart.Value;
            exp = exp.And(x => x.EndDate >= endDateStart);
        }

        if (queryDto?.EndDateEnd.HasValue == true)
        {
            var endDateEnd = queryDto.EndDateEnd.Value;
            exp = exp.And(x => x.EndDate <= endDateEnd);
        }

        if (queryDto?.HandlingAtStart.HasValue == true)
        {
            var handlingAtStart = queryDto.HandlingAtStart.Value;
            exp = exp.And(x => x.HandlingAt >= handlingAtStart);
        }

        if (queryDto?.HandlingAtEnd.HasValue == true)
        {
            var handlingAtEnd = queryDto.HandlingAtEnd.Value;
            exp = exp.And(x => x.HandlingAt <= handlingAtEnd);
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
    private static bool HasAnyListQueryFilter(TaktTripHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.TripCode))
        {
            return true;
        }
        if (queryDto.DeptId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DeptName))
        {
            return true;
        }
        if (queryDto.TripType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Destination))
        {
            return true;
        }
        if (queryDto.PlannedDays.HasValue)
        {
            return true;
        }
        if (queryDto.TotalEmployees.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Reason))
        {
            return true;
        }
        if (queryDto.HandlingBy.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HandlingByName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HandlingComment))
        {
            return true;
        }
        if (queryDto.TripStatus.HasValue)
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
        if (queryDto.StartDateStart.HasValue || queryDto.StartDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.EndDateStart.HasValue || queryDto.EndDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.HandlingAtStart.HasValue || queryDto.HandlingAtEnd.HasValue)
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
