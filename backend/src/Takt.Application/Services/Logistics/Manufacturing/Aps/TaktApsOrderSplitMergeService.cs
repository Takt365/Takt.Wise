// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：TaktApsOrderSplitMergeService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS订单拆分与合并应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Domain.Entities.Logistics.Manufacturing.Aps;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Aps;

/// <summary>
/// APS订单拆分与合并应用服务
/// </summary>
public class TaktApsOrderSplitMergeService : TaktServiceBase, ITaktApsOrderSplitMergeService
{
    private readonly ITaktCompanyRepository<TaktApsOrderSplitMerge> _apsOrderSplitMergeRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsOrderSplitMergeRepository">APS订单拆分与合并仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktApsOrderSplitMergeService(
        ITaktCompanyRepository<TaktApsOrderSplitMerge> apsOrderSplitMergeRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _apsOrderSplitMergeRepository = apsOrderSplitMergeRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取APS订单拆分与合并列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktApsOrderSplitMergeDto>> GetApsOrderSplitMergeListAsync(TaktApsOrderSplitMergeQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktApsOrderSplitMergeDto>.Create(
                new List<TaktApsOrderSplitMergeDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _apsOrderSplitMergeRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktApsOrderSplitMergeDto>.Create(
            data.Adapt<List<TaktApsOrderSplitMergeDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取APS订单拆分与合并
    /// </summary>
    /// <param name="id">APS订单拆分与合并ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsOrderSplitMergeDto?> GetApsOrderSplitMergeByIdAsync(long id)
    {
        var entity = await _apsOrderSplitMergeRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktApsOrderSplitMergeDto>();
    }

    /// <summary>
    /// 获取APS订单拆分与合并选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetApsOrderSplitMergeOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktApsOrderSplitMerge>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.SplitMergeStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.SplitMergeCode != null && x.SplitMergeCode.Contains(normalizedKeyword!))
                || (x.OperatorEmployeeName != null && x.OperatorEmployeeName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _apsOrderSplitMergeRepository.GetListAsync(
            predicate,
            x => x.OperatorEmployeeName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.SplitMergeCode,
            DictLabel = e.OperatorEmployeeName ?? e.SplitMergeCode,
        }).ToList();
    }

    /// <summary>
    /// 创建APS订单拆分与合并
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsOrderSplitMergeDto> CreateApsOrderSplitMergeAsync(TaktApsOrderSplitMergeCreateDto dto)
    {
        var entity = dto.Adapt<TaktApsOrderSplitMerge>();
        var isUnique_ix_takt_logistics_manufacturing_aps_order_split_merge_unique = await _uniqueValidator.IsUniqueAsync(
            _apsOrderSplitMergeRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SplitMergeCode == entity.SplitMergeCode);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_order_split_merge_unique)
        {
            throw new TaktBusinessException("APS订单拆分与合并的PlantCode、SplitMergeCode已存在");
        }
        entity = await _apsOrderSplitMergeRepository.CreateAsync(entity);
        return await GetApsOrderSplitMergeByIdAsync(entity.Id) ?? entity.Adapt<TaktApsOrderSplitMergeDto>();
    }

    /// <summary>
    /// 更新APS订单拆分与合并
    /// </summary>
    /// <param name="id">APS订单拆分与合并ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsOrderSplitMergeDto> UpdateApsOrderSplitMergeAsync(long id, TaktApsOrderSplitMergeUpdateDto dto)
    {
        var entity = await _apsOrderSplitMergeRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("APS订单拆分与合并不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_aps_order_split_merge_unique = await _uniqueValidator.IsUniqueAsync(
            _apsOrderSplitMergeRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SplitMergeCode == entity.SplitMergeCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_order_split_merge_unique)
        {
            throw new TaktBusinessException("APS订单拆分与合并的PlantCode、SplitMergeCode已存在");
        }
        await _apsOrderSplitMergeRepository.UpdateAsync(entity);
        return await GetApsOrderSplitMergeByIdAsync(id) ?? throw new TaktBusinessException("APS订单拆分与合并不存在");
    }

    /// <summary>
    /// 删除APS订单拆分与合并
    /// </summary>
    /// <param name="id">APS订单拆分与合并ID</param>
    /// <returns>任务</returns>
    public async Task DeleteApsOrderSplitMergeByIdAsync(long id)
    {
        var deleted = await _apsOrderSplitMergeRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("APS订单拆分与合并不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除APS订单拆分与合并
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteApsOrderSplitMergeBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteApsOrderSplitMergeByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新APS订单拆分与合并状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsOrderSplitMergeDto> UpdateApsOrderSplitMergeStatusAsync(TaktApsOrderSplitMergeStatusDto dto)
    {
        var entity = await _apsOrderSplitMergeRepository.GetByIdAsync(dto.ApsOrderSplitMergeId);
        if (entity == null)
        {
            throw new TaktBusinessException("APS订单拆分与合并不存在");
        }
        entity.SplitMergeStatus = dto.SplitMergeStatus;
        await _apsOrderSplitMergeRepository.UpdateAsync(entity);
        return await GetApsOrderSplitMergeByIdAsync(dto.ApsOrderSplitMergeId) ?? throw new TaktBusinessException("APS订单拆分与合并不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetApsOrderSplitMergeTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktApsOrderSplitMergeTemplateDto>(
            sheetName ?? "ApsOrderSplitMergeTpl",
            fileName ?? "APS订单拆分与合并导入模板.xlsx");
    }

    /// <summary>
    /// 导入APS订单拆分与合并
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportApsOrderSplitMergeAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktApsOrderSplitMergeImportDto>(fileStream, sheetName ?? "ApsOrderSplitMergeTpl");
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
                var entity = rows[i].Adapt<TaktApsOrderSplitMerge>();
                var importKey = $"{entity.PlantCode}|{entity.SplitMergeCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、SplitMergeCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_aps_order_split_merge_unique = await _uniqueValidator.IsUniqueAsync(
                    _apsOrderSplitMergeRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.SplitMergeCode == entity.SplitMergeCode);
                if (!isUnique_ix_takt_logistics_manufacturing_aps_order_split_merge_unique)
                {
                    throw new TaktBusinessException("APS订单拆分与合并的PlantCode、SplitMergeCode已存在");
                }
                await _apsOrderSplitMergeRepository.CreateAsync(entity);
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
    /// 导出APS订单拆分与合并
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportApsOrderSplitMergeAsync(TaktApsOrderSplitMergeQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktApsOrderSplitMergeQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsOrderSplitMergeExportDto>(),
                sheetName ?? "ApsOrderSplitMerge",
                fileName ?? "APS订单拆分与合并导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _apsOrderSplitMergeRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsOrderSplitMergeExportDto>(),
                sheetName ?? "ApsOrderSplitMerge",
                fileName ?? "APS订单拆分与合并导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktApsOrderSplitMergeExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ApsOrderSplitMerge",
            fileName ?? "APS订单拆分与合并导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建APS订单拆分与合并查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktApsOrderSplitMerge, bool>> QueryExpression(TaktApsOrderSplitMergeQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktApsOrderSplitMerge>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.SplitMergeCode != null && x.SplitMergeCode.Contains(keywords))
                || (x.SourceApsOrderCode != null && x.SourceApsOrderCode.Contains(keywords))
                || (x.ResultApsOrderCodeGroup != null && x.ResultApsOrderCodeGroup.Contains(keywords))
                || (x.WorkCenterCode != null && x.WorkCenterCode.Contains(keywords))
                || (x.OperatorEmployeeName != null && x.OperatorEmployeeName.Contains(keywords))
                || (x.ActionReason != null && x.ActionReason.Contains(keywords))
                || (x.ResultMessage != null && x.ResultMessage.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.SplitMergeCode))
        {
            var splitMergeCode = queryDto.SplitMergeCode;
            exp = exp.And(x => x.SplitMergeCode != null && x.SplitMergeCode.Contains(splitMergeCode));
        }

        if (queryDto?.ActionType.HasValue == true)
        {
            var actionType = queryDto.ActionType.Value;
            exp = exp.And(x => x.ActionType == actionType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceApsOrderCode))
        {
            var sourceApsOrderCode = queryDto.SourceApsOrderCode;
            exp = exp.And(x => x.SourceApsOrderCode != null && x.SourceApsOrderCode.Contains(sourceApsOrderCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResultApsOrderCodeGroup))
        {
            var resultApsOrderCodeGroup = queryDto.ResultApsOrderCodeGroup;
            exp = exp.And(x => x.ResultApsOrderCodeGroup != null && x.ResultApsOrderCodeGroup.Contains(resultApsOrderCodeGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WorkCenterCode))
        {
            var workCenterCode = queryDto.WorkCenterCode;
            exp = exp.And(x => x.WorkCenterCode != null && x.WorkCenterCode.Contains(workCenterCode));
        }

        if (queryDto?.SourceQuantity.HasValue == true)
        {
            var sourceQuantity = queryDto.SourceQuantity.Value;
            exp = exp.And(x => x.SourceQuantity == sourceQuantity);
        }

        if (queryDto?.ResultQuantity.HasValue == true)
        {
            var resultQuantity = queryDto.ResultQuantity.Value;
            exp = exp.And(x => x.ResultQuantity == resultQuantity);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OperatorEmployeeName))
        {
            var operatorEmployeeName = queryDto.OperatorEmployeeName;
            exp = exp.And(x => x.OperatorEmployeeName != null && x.OperatorEmployeeName.Contains(operatorEmployeeName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ActionReason))
        {
            var actionReason = queryDto.ActionReason;
            exp = exp.And(x => x.ActionReason != null && x.ActionReason.Contains(actionReason));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResultMessage))
        {
            var resultMessage = queryDto.ResultMessage;
            exp = exp.And(x => x.ResultMessage != null && x.ResultMessage.Contains(resultMessage));
        }

        if (queryDto?.SplitMergeStatus.HasValue == true)
        {
            var splitMergeStatus = queryDto.SplitMergeStatus.Value;
            exp = exp.And(x => x.SplitMergeStatus == splitMergeStatus);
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

        if (queryDto?.ActionAtStart.HasValue == true)
        {
            var actionAtStart = queryDto.ActionAtStart.Value;
            exp = exp.And(x => x.ActionAt >= actionAtStart);
        }

        if (queryDto?.ActionAtEnd.HasValue == true)
        {
            var actionAtEnd = queryDto.ActionAtEnd.Value;
            exp = exp.And(x => x.ActionAt <= actionAtEnd);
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
    private static bool HasAnyListQueryFilter(TaktApsOrderSplitMergeQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.SplitMergeCode))
        {
            return true;
        }
        if (queryDto.ActionType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceApsOrderCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResultApsOrderCodeGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WorkCenterCode))
        {
            return true;
        }
        if (queryDto.SourceQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.ResultQuantity.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OperatorEmployeeName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ActionReason))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResultMessage))
        {
            return true;
        }
        if (queryDto.SplitMergeStatus.HasValue)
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
        if (queryDto.ActionAtStart.HasValue || queryDto.ActionAtEnd.HasValue)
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
