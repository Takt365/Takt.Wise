// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.HelpDesk
// 文件名称：TaktMailTicketTemporaryService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码一次性链接应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Domain.Entities.Routine.HelpDesk;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Routine.HelpDesk;

/// <summary>
/// 邮件密码一次性链接应用服务
/// </summary>
public class TaktMailTicketTemporaryService : TaktServiceBase, ITaktMailTicketTemporaryService
{
    private readonly ITaktCompanyRepository<TaktMailTicketTemporary> _mailTicketTemporaryRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mailTicketTemporaryRepository">邮件密码一次性链接仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMailTicketTemporaryService(
        ITaktCompanyRepository<TaktMailTicketTemporary> mailTicketTemporaryRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mailTicketTemporaryRepository = mailTicketTemporaryRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取邮件密码一次性链接列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMailTicketTemporaryDto>> GetMailTicketTemporaryListAsync(TaktMailTicketTemporaryQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMailTicketTemporaryDto>.Create(
                new List<TaktMailTicketTemporaryDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mailTicketTemporaryRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMailTicketTemporaryDto>.Create(
            data.Adapt<List<TaktMailTicketTemporaryDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取邮件密码一次性链接
    /// </summary>
    /// <param name="id">邮件密码一次性链接ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketTemporaryDto?> GetMailTicketTemporaryByIdAsync(long id)
    {
        var entity = await _mailTicketTemporaryRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMailTicketTemporaryDto>();
    }

    /// <summary>
    /// 获取邮件密码一次性链接选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMailTicketTemporaryOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMailTicketTemporary>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.RetrieveStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.TokenLookup != null && x.TokenLookup.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mailTicketTemporaryRepository.GetListAsync(
            predicate,
            x => x.TokenLookup ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.TokenLookup,
            DictLabel = e.TokenLookup,
        }).ToList();
    }

    /// <summary>
    /// 创建邮件密码一次性链接
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketTemporaryDto> CreateMailTicketTemporaryAsync(TaktMailTicketTemporaryCreateDto dto)
    {
        var entity = dto.Adapt<TaktMailTicketTemporary>();
        entity = await _mailTicketTemporaryRepository.CreateAsync(entity);
        return await GetMailTicketTemporaryByIdAsync(entity.Id) ?? entity.Adapt<TaktMailTicketTemporaryDto>();
    }

    /// <summary>
    /// 更新邮件密码一次性链接
    /// </summary>
    /// <param name="id">邮件密码一次性链接ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketTemporaryDto> UpdateMailTicketTemporaryAsync(long id, TaktMailTicketTemporaryUpdateDto dto)
    {
        var entity = await _mailTicketTemporaryRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("邮件密码一次性链接不存在");
        }
        dto.Adapt(entity);
        await _mailTicketTemporaryRepository.UpdateAsync(entity);
        return await GetMailTicketTemporaryByIdAsync(id) ?? throw new TaktBusinessException("邮件密码一次性链接不存在");
    }

    /// <summary>
    /// 删除邮件密码一次性链接
    /// </summary>
    /// <param name="id">邮件密码一次性链接ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMailTicketTemporaryByIdAsync(long id)
    {
        var deleted = await _mailTicketTemporaryRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("邮件密码一次性链接不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除邮件密码一次性链接
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMailTicketTemporaryBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMailTicketTemporaryByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新邮件密码一次性链接状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketTemporaryDto> UpdateMailTicketTemporaryStatusAsync(TaktMailTicketTemporaryStatusDto dto)
    {
        var entity = await _mailTicketTemporaryRepository.GetByIdAsync(dto.MailTicketTemporaryId);
        if (entity == null)
        {
            throw new TaktBusinessException("邮件密码一次性链接不存在");
        }
        entity.RetrieveStatus = dto.RetrieveStatus;
        await _mailTicketTemporaryRepository.UpdateAsync(entity);
        return await GetMailTicketTemporaryByIdAsync(dto.MailTicketTemporaryId) ?? throw new TaktBusinessException("邮件密码一次性链接不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMailTicketTemporaryTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMailTicketTemporaryTemplateDto>(
            sheetName ?? "MailTicketTemporaryTpl",
            fileName ?? "邮件密码一次性链接导入模板.xlsx");
    }

    /// <summary>
    /// 导入邮件密码一次性链接
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMailTicketTemporaryAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMailTicketTemporaryImportDto>(fileStream, sheetName ?? "MailTicketTemporaryTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktMailTicketTemporary>();
                await _mailTicketTemporaryRepository.CreateAsync(entity);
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
    /// 导出邮件密码一次性链接
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMailTicketTemporaryAsync(TaktMailTicketTemporaryQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMailTicketTemporaryQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMailTicketTemporaryExportDto>(),
                sheetName ?? "MailTicketTemporary",
                fileName ?? "邮件密码一次性链接导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mailTicketTemporaryRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMailTicketTemporaryExportDto>(),
                sheetName ?? "MailTicketTemporary",
                fileName ?? "邮件密码一次性链接导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMailTicketTemporaryExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MailTicketTemporary",
            fileName ?? "邮件密码一次性链接导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建邮件密码一次性链接查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMailTicketTemporary, bool>> QueryExpression(TaktMailTicketTemporaryQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMailTicketTemporary>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.TokenLookup != null && x.TokenLookup.Contains(keywords))
                || (x.CipherPassword != null && x.CipherPassword.Contains(keywords))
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

        if (queryDto?.MailTicketId.HasValue == true)
        {
            var mailTicketId = queryDto.MailTicketId.Value;
            exp = exp.And(x => x.MailTicketId == mailTicketId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TokenLookup))
        {
            var tokenLookup = queryDto.TokenLookup;
            exp = exp.And(x => x.TokenLookup != null && x.TokenLookup.Contains(tokenLookup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CipherPassword))
        {
            var cipherPassword = queryDto.CipherPassword;
            exp = exp.And(x => x.CipherPassword != null && x.CipherPassword.Contains(cipherPassword));
        }

        if (queryDto?.RetrieveStatus.HasValue == true)
        {
            var retrieveStatus = queryDto.RetrieveStatus.Value;
            exp = exp.And(x => x.RetrieveStatus == retrieveStatus);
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

        if (queryDto?.UsedAtStart.HasValue == true)
        {
            var usedAtStart = queryDto.UsedAtStart.Value;
            exp = exp.And(x => x.UsedAt >= usedAtStart);
        }

        if (queryDto?.UsedAtEnd.HasValue == true)
        {
            var usedAtEnd = queryDto.UsedAtEnd.Value;
            exp = exp.And(x => x.UsedAt <= usedAtEnd);
        }

        if (queryDto?.CopiedAtStart.HasValue == true)
        {
            var copiedAtStart = queryDto.CopiedAtStart.Value;
            exp = exp.And(x => x.CopiedAt >= copiedAtStart);
        }

        if (queryDto?.CopiedAtEnd.HasValue == true)
        {
            var copiedAtEnd = queryDto.CopiedAtEnd.Value;
            exp = exp.And(x => x.CopiedAt <= copiedAtEnd);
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
    private static bool HasAnyListQueryFilter(TaktMailTicketTemporaryQueryDto? queryDto)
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
        if (queryDto.MailTicketId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TokenLookup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CipherPassword))
        {
            return true;
        }
        if (queryDto.RetrieveStatus.HasValue)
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
        if (queryDto.UsedAtStart.HasValue || queryDto.UsedAtEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CopiedAtStart.HasValue || queryDto.CopiedAtEnd.HasValue)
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
