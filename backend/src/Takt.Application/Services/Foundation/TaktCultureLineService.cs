// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Foundation
// 文件名称：TaktCultureLineService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Foundation;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Foundation;

/// <summary>
/// 翻译应用服务
/// </summary>
public class TaktCultureLineService : TaktServiceBase, ITaktCultureLineService
{
    private readonly ITaktTenantRepository<TaktCultureLine> _cultureLineRepository;
    private readonly ITaktTenantRepository<TaktCultureHeader> _cultureHeaderRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="cultureLineRepository">翻译仓储</param>
    /// <param name="cultureHeaderRepository">区域仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktCultureLineService(
        ITaktTenantRepository<TaktCultureLine> cultureLineRepository,
        ITaktTenantRepository<TaktCultureHeader> cultureHeaderRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _cultureLineRepository = cultureLineRepository;
        _cultureHeaderRepository = cultureHeaderRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取翻译列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktCultureLineDto>> GetCultureLineListAsync(TaktCultureLineQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktCultureLineDto>.Create(
                new List<TaktCultureLineDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _cultureLineRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        await EnsureCultureLineCultureCodesAsync(data);
        return TaktPagedResult<TaktCultureLineDto>.Create(
            data.Adapt<List<TaktCultureLineDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取翻译
    /// </summary>
    /// <param name="id">翻译ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktCultureLineDto?> GetCultureLineByIdAsync(long id)
    {
        var entity = await _cultureLineRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode)
        {
            return null;
        }
        await EnsureCultureLineCultureCodesAsync(new List<TaktCultureLine> { entity });
        return entity.Adapt<TaktCultureLineDto>();
    }

    /// <summary>
    /// 获取翻译选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetCultureLineOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        var list = await _cultureLineRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode,
            x => x.I18nKey ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.I18nKey,
            DictLabel = e.I18nKey,
        }).ToList();
    }

    /// <summary>
    /// 创建翻译
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktCultureLineDto> CreateCultureLineAsync(TaktCultureLineCreateDto dto)
    {
        var entity = dto.Adapt<TaktCultureLine>();
        await StampCultureLineCultureAsync(entity, dto);
        var isUnique_ix_culture_line_key_code_unique = await _uniqueValidator.IsUniqueAsync(
            _cultureLineRepository,
            x => x.I18nKey == entity.I18nKey
                && x.CultureCode == entity.CultureCode);
        if (!isUnique_ix_culture_line_key_code_unique)
        {
            throw new TaktBusinessException("翻译的I18nKey、CultureCode已存在");
        }
        entity = await _cultureLineRepository.CreateAsync(entity);
        return await GetCultureLineByIdAsync(entity.Id) ?? entity.Adapt<TaktCultureLineDto>();
    }

    /// <summary>
    /// 更新翻译
    /// </summary>
    /// <param name="id">翻译ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktCultureLineDto> UpdateCultureLineAsync(long id, TaktCultureLineUpdateDto dto)
    {
        var entity = await _cultureLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("翻译不存在");
        }
        dto.Adapt(entity);
        await StampCultureLineCultureAsync(entity, dto);
        var isUnique_ix_culture_line_key_code_unique = await _uniqueValidator.IsUniqueAsync(
            _cultureLineRepository,
            x => x.I18nKey == entity.I18nKey
                && x.CultureCode == entity.CultureCode,
            id);
        if (!isUnique_ix_culture_line_key_code_unique)
        {
            throw new TaktBusinessException("翻译的I18nKey、CultureCode已存在");
        }
        await _cultureLineRepository.UpdateAsync(entity);
        return await GetCultureLineByIdAsync(id) ?? throw new TaktBusinessException("翻译不存在");
    }

    /// <summary>
    /// 删除翻译
    /// </summary>
    /// <param name="id">翻译ID</param>
    /// <returns>任务</returns>
    public async Task DeleteCultureLineByIdAsync(long id)
    {
        var deleted = await _cultureLineRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("翻译不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除翻译
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteCultureLineBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteCultureLineByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetCultureLineTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktCultureLineTemplateDto>(
            sheetName ?? "CultureLineTpl",
            fileName ?? "翻译导入模板.xlsx");
    }

    /// <summary>
    /// 导入翻译
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportCultureLineAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktCultureLineImportDto>(fileStream, sheetName ?? "CultureLineTpl");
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
                var entity = rows[i].Adapt<TaktCultureLine>();
                var importDto = rows[i].Adapt<TaktCultureLineCreateDto>();
                await StampCultureLineCultureAsync(entity, importDto);
                var importKey = $"{entity.I18nKey}|{entity.CultureCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（I18nKey、CultureCode）");
                }
                var isUnique_ix_culture_line_key_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _cultureLineRepository,
                    x => x.I18nKey == entity.I18nKey
                        && x.CultureCode == entity.CultureCode);
                if (!isUnique_ix_culture_line_key_code_unique)
                {
                    throw new TaktBusinessException("翻译的I18nKey、CultureCode已存在");
                }
                await _cultureLineRepository.CreateAsync(entity);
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
    /// 导出翻译
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportCultureLineAsync(TaktCultureLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktCultureLineQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktCultureLineExportDto>(),
                sheetName ?? "CultureLine",
                fileName ?? "翻译导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _cultureLineRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktCultureLineExportDto>(),
                sheetName ?? "CultureLine",
                fileName ?? "翻译导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktCultureLineExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "CultureLine",
            fileName ?? "翻译导出.xlsx");
    }

    // ========================================
    // 扩展方法（保留）
    // ========================================

    /// <summary>
    /// 获取指定文化下的前端动态翻译键值（扁平 I18nKey → 文本，仅 resource_type=frontend）
    /// </summary>
    /// <param name="cultureCode">区域文化编码（BCP47）</param>
    /// <returns>前端 messages 包</returns>
    public async Task<TaktCultureLineMessagesDto> GetCultureLineMessagesAsync(string cultureCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cultureCode);
        var normalized = cultureCode.Trim();
        var list = await _cultureLineRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode
                && x.CultureCode == normalized
                && x.ResourceType == "frontend");
        var messages = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var item in list)
        {
            if (string.IsNullOrWhiteSpace(item.I18nKey))
            {
                continue;
            }
            messages[item.I18nKey] = item.CultureLineText ?? string.Empty;
        }
        return new TaktCultureLineMessagesDto
        {
            CultureCode = normalized,
            Messages = messages
        };
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 区域文化编码为空时，按文化主表 Id 写回 CultureCode（列表列与唯一键都依赖该编码）
    /// </summary>
    /// <param name="rows">当前页或单条翻译</param>
    /// <returns>任务</returns>
    private async Task EnsureCultureLineCultureCodesAsync(List<TaktCultureLine> rows)
    {
        if (rows.Count == 0 || rows.All(x => !string.IsNullOrWhiteSpace(x.CultureCode)))
        {
            return;
        }
        var headers = await _cultureHeaderRepository.GetListAsync(x => x.TenantCode == CurrentTenantCode);
        var codeByHeaderId = headers
            .Where(x => x.Id > 0 && !string.IsNullOrWhiteSpace(x.CultureCode))
            .ToDictionary(x => x.Id, x => x.CultureCode.Trim(), EqualityComparer<long>.Default);
        foreach (var header in headers)
        {
            if (!codeByHeaderId.TryGetValue(header.Id, out var cultureCode))
            {
                continue;
            }
            try
            {
                await _cultureLineRepository.UpdateAsync(
                    x => x.CultureHeaderId == header.Id && (x.CultureCode == null || x.CultureCode == ""),
                    x => new TaktCultureLine { CultureCode = cultureCode });
            }
            catch (Exception ex)
            {
                TaktLogger.Warning(
                    ex,
                    "[CultureLine] 回写区域文化编码跳过 HeaderId={HeaderId} CultureCode={CultureCode}",
                    header.Id,
                    cultureCode);
            }
        }
        foreach (var row in rows)
        {
            if (!string.IsNullOrWhiteSpace(row.CultureCode))
            {
                continue;
            }
            if (codeByHeaderId.TryGetValue(row.CultureHeaderId, out var cultureCode))
            {
                row.CultureCode = cultureCode;
            }
        }
    }

    /// <summary>
    /// 同步翻译主表外键（ManyToOne → 区域）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampCultureLineCultureAsync(TaktCultureLine entity, TaktCultureLineCreateDto dto)
    {
        if (dto.CultureHeaderId <= 0)
        {
            return;
        }
        var master = await _cultureHeaderRepository.GetByIdAsync(dto.CultureHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("区域不存在");
        }
        entity.CultureCode = master.CultureCode;
        entity.CultureHeaderId = master.Id;
        if (string.IsNullOrEmpty(entity.TenantCode))
        {
            entity.TenantCode = master.TenantCode;
        }
    }
    // ========================================
    // 转置（多语言表格）
    // ========================================


    /// <summary>
    /// 获取转置列头主表（区域文化，仅启用项）
    /// </summary>
    private async Task<List<TaktCultureHeader>> GetTransposedMasterCulturesAsync()
    {
        return await _cultureHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode,
            x => x.SortOrder,
            false);
    }

    /// <summary>
    /// 获取翻译转置列表（分页）
    /// </summary>
    public async Task<TaktCultureLineTransposedResultDto> GetCultureLineTransposedListAsync(TaktCultureLineTransposedQueryDto queryDto)
    {
        var cultures = await GetTransposedMasterCulturesAsync();
        var cultureCodeOrder = cultures.Select(c => c.CultureCode).ToList();

        var all = await _cultureLineRepository.GetListAsync(TransposedQueryExpression(queryDto));
        var grouped = all
            .GroupBy(x => new { x.I18nKey, x.ResourceGroup, x.ResourceType })
            .OrderBy(g => g.First().I18nKey)
            .ToList();
        var total = grouped.Count;
        var pageGroups = grouped
            .Skip((queryDto.PageIndex - 1) * queryDto.PageSize)
            .Take(queryDto.PageSize)
            .ToList();

        var rows = new List<TaktCultureLineTransposedDto>();
        foreach (var g in pageGroups)
        {
            var first = g.First();
            var row = new TaktCultureLineTransposedDto
            {
                CultureLineId = first.Id,
                I18nKey = first.I18nKey,
                ResourceGroup = first.ResourceGroup,
                ResourceType = first.ResourceType,
                ContextNote = first.ContextNote,
                Translations = new Dictionary<string, string>()
            };
            foreach (var code in cultureCodeOrder)
            {
                var item = g.FirstOrDefault(x => x.CultureCode == code);
                row.Translations[code] = item?.CultureLineText ?? string.Empty;
            }
            rows.Add(row);
        }

        return new TaktCultureLineTransposedResultDto
        {
            Paged = TaktPagedResult<TaktCultureLineTransposedDto>.Create(rows, total, queryDto.PageIndex, queryDto.PageSize),
            CultureCodeOrder = cultureCodeOrder
        };
    }

    /// <summary>
    /// 批量保存翻译转置数据
    /// </summary>
    public async Task<int> SaveCultureLineTransposedBatchAsync(TaktCultureLineTransposedBatchDto dto)
    {
        if (dto.Rows == null || dto.Rows.Count == 0)
        {
            return 0;
        }
        var cultures = await GetTransposedMasterCulturesAsync();
        var cultureHeaderMap = cultures.ToDictionary(c => c.CultureCode, c => c);
        var affected = 0;
        foreach (var row in dto.Rows)
        {
            foreach (var kvp in row.Translations)
            {
                var cultureCode = kvp.Key;
                var text = kvp.Value ?? string.Empty;
                if (!cultureHeaderMap.TryGetValue(cultureCode, out var culture))
                {
                    continue;
                }

                var existing = await _cultureLineRepository.GetListAsync(x =>
                    x.I18nKey == row.I18nKey
                    && x.CultureCode == cultureCode
                    && x.ResourceGroup == row.ResourceGroup
                    && x.ResourceType == row.ResourceType);
                var entity = existing.FirstOrDefault();
                if (entity != null)
                {
                    entity.CultureLineText = text;
                    entity.ContextNote = row.ContextNote;
                    entity.CultureHeaderId = culture.Id;
                    entity.CultureCode = cultureCode;
                    await _cultureLineRepository.UpdateAsync(entity);
                    affected += 1;
                }
                else if (!string.IsNullOrWhiteSpace(text))
                {
                    var created = new TaktCultureLine
                    {
                        CultureHeaderId = culture.Id,
                        CultureCode = cultureCode,
                        I18nKey = row.I18nKey,
                        CultureLineText = text,
                        ResourceGroup = row.ResourceGroup,
                        ResourceType = row.ResourceType,
                        ContextNote = row.ContextNote
                    };
                    await _cultureLineRepository.CreateAsync(created);
                    affected += 1;
                }
            }
        }
        return affected;
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建翻译查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktCultureLine, bool>> QueryExpression(TaktCultureLineQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktCultureLine>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.I18nKey != null && x.I18nKey.Contains(keywords))
                || (x.CultureLineText != null && x.CultureLineText.Contains(keywords))
                || (x.ResourceGroup != null && x.ResourceGroup.Contains(keywords))
                || (x.ResourceType != null && x.ResourceType.Contains(keywords))
                || (x.ContextNote != null && x.ContextNote.Contains(keywords))
                || (x.ExtField != null && x.ExtField.Contains(keywords))
                || (x.Remark != null && x.Remark.Contains(keywords))
            );
        }

        if (queryDto?.CultureHeaderId.HasValue == true)
        {
            var cultureHeaderId = queryDto.CultureHeaderId.Value;
            exp = exp.And(x => x.CultureHeaderId == cultureHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CultureCode))
        {
            var cultureCode = queryDto.CultureCode.Trim();
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(cultureCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.I18nKey))
        {
            var i18nKey = queryDto.I18nKey;
            exp = exp.And(x => x.I18nKey != null && x.I18nKey.Contains(i18nKey));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CultureLineText))
        {
            var cultureLineText = queryDto.CultureLineText;
            exp = exp.And(x => x.CultureLineText != null && x.CultureLineText.Contains(cultureLineText));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResourceGroup))
        {
            var resourceGroup = queryDto.ResourceGroup;
            exp = exp.And(x => x.ResourceGroup != null && x.ResourceGroup.Contains(resourceGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResourceType))
        {
            var resourceType = queryDto.ResourceType;
            exp = exp.And(x => x.ResourceType != null && x.ResourceType.Contains(resourceType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ContextNote))
        {
            var contextNote = queryDto.ContextNote;
            exp = exp.And(x => x.ContextNote != null && x.ContextNote.Contains(contextNote));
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
    private static bool HasAnyListQueryFilter(TaktCultureLineQueryDto? queryDto)
    {
        if (queryDto == null)
        {
            return false;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.KeyWords))
        {
            return true;
        }
        if (queryDto.CultureHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CultureCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.I18nKey))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CultureLineText))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResourceGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResourceType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ContextNote))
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
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 构建翻译转置查询表达式（条件在 C# 侧判定后再拼 Expressionable；禁止把 IsNullOrEmpty/HasValue 写进可翻译表达式，否则 SqlSugar 会生成非法 SQL）
    /// </summary>
    /// <param name="queryDto">转置查询 DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktCultureLine, bool>> TransposedQueryExpression(TaktCultureLineTransposedQueryDto queryDto)
    {
        var exp = Expressionable.Create<TaktCultureLine>();

        if (!string.IsNullOrWhiteSpace(queryDto.KeyWords))
        {
            var keywords = queryDto.KeyWords.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.I18nKey != null && x.I18nKey.Contains(keywords))
                || (x.CultureLineText != null && x.CultureLineText.Contains(keywords))
                || (x.ContextNote != null && x.ContextNote.Contains(keywords)));
        }

        if (queryDto.CultureHeaderId.HasValue)
        {
            var cultureHeaderId = queryDto.CultureHeaderId.Value;
            exp = exp.And(x => x.CultureHeaderId == cultureHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto.CultureCode))
        {
            var cultureCode = queryDto.CultureCode.Trim();
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(cultureCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.I18nKey))
        {
            var i18nKey = queryDto.I18nKey.Trim();
            exp = exp.And(x => x.I18nKey != null && x.I18nKey.Contains(i18nKey));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.CultureLineText))
        {
            var cultureLineText = queryDto.CultureLineText.Trim();
            exp = exp.And(x => x.CultureLineText != null && x.CultureLineText.Contains(cultureLineText));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ResourceGroup))
        {
            var resourceGroup = queryDto.ResourceGroup.Trim();
            exp = exp.And(x => x.ResourceGroup != null && x.ResourceGroup.Contains(resourceGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ResourceType))
        {
            var resourceType = queryDto.ResourceType.Trim();
            exp = exp.And(x => x.ResourceType != null && x.ResourceType.Contains(resourceType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ContextNote))
        {
            var contextNote = queryDto.ContextNote.Trim();
            exp = exp.And(x => x.ContextNote != null && x.ContextNote.Contains(contextNote));
        }

        return exp.ToExpression();
    }
}
