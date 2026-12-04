// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastChangeService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测变更履历（理由与影响必填；审批通过后回写数量与计划版本）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Mds;
using Takt.Application.Services.Workflow.FlowEngine.Business;
using Takt.Domain.Entities.Logistics.Manufacturing.Mds;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Enums;
using Takt.Shared.Exceptions;
using Takt.Shared.Models;

namespace Takt.Application.Services.Logistics.Manufacturing.Mds;

/// <summary>
/// 销售预测变更履历。数量更正必须留下变更人、理由、可能影响，并走已发布流程。
/// </summary>
public class TaktSalesForecastChangeService : TaktServiceBase, ITaktSalesForecastChangeService, ITaktApprovalFlowCompletedContributor
{
    private const int ReasonMinLength = 4;
    private const int ReasonMaxLength = 200;
    private const int ImpactMaxLength = 500;
    private const int PageSizeMax = 100;
    private static readonly Regex HasLetter = new(@"\p{L}", RegexOptions.Compiled);

    private readonly ITaktApprovalRepository<TaktSalesForecastChange> _changeRepository;
    private readonly ITaktApprovalRepository<TaktSalesForecastHeader> _headerRepository;
    private readonly ITaktCompanyRepository<TaktSalesForecastLine> _lineRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly Lazy<TaktApprovalFlowSubmitService> _approvalFlowSubmitService;

    /// <summary>
    /// 审批数据源表名
    /// </summary>
    public string RelatedTableName => TaktSalesForecastChange.TableName;

    /// <summary>
    /// 初始化变更履历服务
    /// </summary>
    /// <param name="changeRepository">变更履历仓储</param>
    /// <param name="headerRepository">销售预测主表仓储</param>
    /// <param name="lineRepository">销售预测明细仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="approvalFlowSubmitService">按表提交审批</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesForecastChangeService(
        ITaktApprovalRepository<TaktSalesForecastChange> changeRepository,
        ITaktApprovalRepository<TaktSalesForecastHeader> headerRepository,
        ITaktCompanyRepository<TaktSalesForecastLine> lineRepository,
        ITaktUniqueValidator uniqueValidator,
        Lazy<TaktApprovalFlowSubmitService> approvalFlowSubmitService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _changeRepository = changeRepository;
        _headerRepository = headerRepository;
        _lineRepository = lineRepository;
        _uniqueValidator = uniqueValidator;
        _approvalFlowSubmitService = approvalFlowSubmitService;
    }

    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSalesForecastChangeDto>> GetSalesForecastChangeListAsync(TaktSalesForecastChangeQueryDto queryDto)
    {
        queryDto ??= new TaktSalesForecastChangeQueryDto();
        var pageIndex = Math.Max(1, queryDto.PageIndex);
        var pageSize = Math.Min(PageSizeMax, Math.Max(1, queryDto.PageSize));
        if (queryDto.SalesForecastHeaderId is not > 0 && queryDto.SalesForecastLineId is not > 0)
        {
            return TaktPagedResult<TaktSalesForecastChangeDto>.Create([], 0, pageIndex, pageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _changeRepository.GetPagedAsync(pageIndex, pageSize, predicate);
        return TaktPagedResult<TaktSalesForecastChangeDto>.Create(
            data.Adapt<List<TaktSalesForecastChangeDto>>(),
            total,
            pageIndex,
            pageSize);
    }

    /// <summary>
    /// 提交数量变更并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    public async Task<TaktSalesForecastChangeDto> CreateSalesForecastChangeAsync(TaktSalesForecastChangeCreateDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var (userId, userName) = RequireChanger();
        var reason = RequireStatement(dto.ChangeReason, "变更理由", ReasonMaxLength);
        var impact = RequireStatement(dto.ImpactDescription, "可能影响", ImpactMaxLength);
        if (string.Equals(reason, impact, StringComparison.Ordinal))
        {
            throw new TaktBusinessException("可能影响不能与变更理由相同");
        }
        var nextVersion = (dto.PlanVersionCode ?? string.Empty).Trim();
        if (nextVersion.Length is < 1 or > 3)
        {
            throw new TaktBusinessException("变更后计划版本长度为 1～3");
        }
        var line = await _lineRepository.GetByIdAsync(dto.SalesForecastLineId);
        if (line == null || line.IsObsolete == 1)
        {
            throw new TaktBusinessException("销售预测明细不存在");
        }
        var header = await _headerRepository.GetByIdAsync(line.SalesForecastHeaderId);
        if (header == null)
        {
            throw new TaktBusinessException("销售预测不存在");
        }
        if (dto.PlanQuantity == line.PlanQuantity)
        {
            throw new TaktBusinessException("变更后数量与当前数量相同");
        }
        if (string.Equals(nextVersion, header.PlanVersionCode?.Trim(), StringComparison.Ordinal))
        {
            throw new TaktBusinessException("变更预测数量必须修改计划版本");
        }
        await EnsureVersionAvailableAsync(header, nextVersion);
        await EnsureNoOpenChangeAsync(header.Id);
        var latest = await _changeRepository.GetListAsync(x => x.SalesForecastLineId == line.Id);
        var changeVersion = latest.Count == 0 ? 1 : latest.Max(x => x.ChangeVersion) + 1;
        var entity = new TaktSalesForecastChange
        {
            SalesForecastHeaderId = header.Id,
            SalesForecastLineId = line.Id,
            SalesForecastCode = header.SalesForecastCode,
            PreviousPlanVersionCode = header.PlanVersionCode ?? string.Empty,
            PlanVersionCode = nextVersion,
            MaterialCode = line.MaterialCode,
            MaterialDescription = line.MaterialDescription ?? string.Empty,
            ChangeVersion = changeVersion,
            PreviousQuantity = line.PlanQuantity,
            PlanQuantity = dto.PlanQuantity,
            PlanQuantityDelta = dto.PlanQuantity - line.PlanQuantity,
            ChangeReason = reason,
            ImpactDescription = impact,
            ChangedBy = userId,
            ChangedByName = userName,
            ApprovalStatus = (int)TaktApprovalStatus.Pending,
            PlantCode = header.PlantCode,
            CultureCode = header.CultureCode,
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode
        };
        entity = await _changeRepository.CreateAsync(entity);
        try
        {
            await _approvalFlowSubmitService.Value.SubmitForApprovalByTableAsync(
                TaktSalesForecastChange.TableName,
                entity.Id,
                TaktSalesForecastChange.ProcessKeyName);
        }
        catch
        {
            await _changeRepository.DeleteAsync(entity.Id);
            throw;
        }
        var saved = await _changeRepository.GetByIdAsync(entity.Id) ?? entity;
        return saved.Adapt<TaktSalesForecastChangeDto>();
    }

    /// <summary>
    /// 写入初次建立的基准履历（已通过，不发起审批）
    /// </summary>
    /// <param name="line">已持久化的明细</param>
    /// <returns>任务</returns>
    public async Task RecordSalesForecastBaselineAsync(TaktSalesForecastLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Id <= 0)
        {
            return;
        }
        var exists = await _changeRepository.FirstAsync(x => x.SalesForecastLineId == line.Id && x.ChangeVersion == 1);
        if (exists != null)
        {
            return;
        }
        var header = await _headerRepository.GetByIdAsync(line.SalesForecastHeaderId);
        if (header == null)
        {
            return;
        }
        var (userId, userName) = RequireChanger();
        var entity = new TaktSalesForecastChange
        {
            SalesForecastHeaderId = header.Id,
            SalesForecastLineId = line.Id,
            SalesForecastCode = header.SalesForecastCode,
            PreviousPlanVersionCode = string.Empty,
            PlanVersionCode = string.IsNullOrWhiteSpace(header.PlanVersionCode) ? "001" : header.PlanVersionCode.Trim(),
            MaterialCode = line.MaterialCode,
            MaterialDescription = line.MaterialDescription ?? string.Empty,
            ChangeVersion = 1,
            PreviousQuantity = 0,
            PlanQuantity = line.PlanQuantity,
            PlanQuantityDelta = line.PlanQuantity,
            ChangeReason = "初次建立该物料的预测数量",
            ImpactDescription = "作为当前计划版本的基准数量，此后改数须另行审批",
            ChangedBy = userId,
            ChangedByName = userName,
            ApprovalStatus = (int)TaktApprovalStatus.Approved,
            PlantCode = header.PlantCode,
            CultureCode = header.CultureCode,
            TenantCode = header.TenantCode,
            CompanyCode = header.CompanyCode
        };
        await _changeRepository.CreateAsync(entity);
    }

    /// <summary>
    /// 审批通过后把变更后数量和计划版本回写到主表、明细
    /// </summary>
    /// <param name="context">回写上下文</param>
    /// <returns>任务</returns>
    public async Task OnApprovalFlowCompletedAsync(TaktApprovalFlowCompletedContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var change = await _changeRepository.GetByIdAsync(context.EntityId);
        if (change == null || change.TenantCode != context.TenantCode || change.CompanyCode != context.CompanyCode)
        {
            return;
        }
        var line = await _lineRepository.GetByIdAsync(change.SalesForecastLineId);
        var header = await _headerRepository.GetByIdAsync(change.SalesForecastHeaderId);
        if (line == null || header == null)
        {
            return;
        }
        if (line.PlanQuantity == change.PlanQuantity
            && string.Equals(header.PlanVersionCode, change.PlanVersionCode, StringComparison.Ordinal))
        {
            return;
        }
        await EnsureVersionAvailableAsync(header, change.PlanVersionCode);
        line.PlanQuantity = change.PlanQuantity;
        line.PlanQuantityDelta = change.PlanQuantityDelta;
        header.PlanVersionCode = change.PlanVersionCode;
        await _lineRepository.UpdateAsync(line);
        await _headerRepository.UpdateAsync(header);
    }

    /// <summary>
    /// 构建查询
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>表达式</returns>
    private static Expression<Func<TaktSalesForecastChange, bool>> QueryExpression(TaktSalesForecastChangeQueryDto queryDto)
    {
        var exp = Expressionable.Create<TaktSalesForecastChange>();
        if (queryDto.SalesForecastHeaderId is > 0)
        {
            var headerId = queryDto.SalesForecastHeaderId.Value;
            exp = exp.And(x => x.SalesForecastHeaderId == headerId);
        }
        if (queryDto.SalesForecastLineId is > 0)
        {
            var lineId = queryDto.SalesForecastLineId.Value;
            exp = exp.And(x => x.SalesForecastLineId == lineId);
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            var materialCode = queryDto.MaterialCode.Trim();
            exp = exp.And(x => x.MaterialCode == materialCode);
        }
        return exp.ToExpression();
    }

    /// <summary>
    /// 同一主表只允许一张未结束的变更
    /// </summary>
    /// <param name="headerId">主表 ID</param>
    /// <returns>任务</returns>
    private async Task EnsureNoOpenChangeAsync(long headerId)
    {
        var pending = (int)TaktApprovalStatus.Pending;
        var running = (int)TaktApprovalStatus.InProgress;
        var open = await _changeRepository.FirstAsync(x =>
            x.SalesForecastHeaderId == headerId
            && (x.ApprovalStatus == pending || x.ApprovalStatus == running));
        if (open != null)
        {
            throw new TaktBusinessException("该销售预测已有审批中的数量变更");
        }
    }

    /// <summary>
    /// 新计划版本不能与同工厂、供应商、财年、月份的其他主表冲突
    /// </summary>
    /// <param name="header">当前主表</param>
    /// <param name="nextVersion">变更后计划版本</param>
    /// <returns>任务</returns>
    private async Task EnsureVersionAvailableAsync(TaktSalesForecastHeader header, string nextVersion)
    {
        var unique = await _uniqueValidator.IsUniqueAsync(
            _headerRepository,
            x => x.PlantCode == header.PlantCode
                && x.SupplierCode == header.SupplierCode
                && x.PlanVersionCode == nextVersion
                && x.FiscalYear == header.FiscalYear
                && x.PlanMonth == header.PlanMonth,
            header.Id);
        if (!unique)
        {
            throw new TaktBusinessException("变更后计划版本已存在");
        }
    }

    /// <summary>
    /// 当前登录人
    /// </summary>
    /// <returns>用户 ID 与姓名</returns>
    private (long UserId, string UserName) RequireChanger()
    {
        var userId = GetCurrentUserIdForApproval();
        var name = (CurrentUserName ?? string.Empty).Trim();
        if (name.Length < 2)
        {
            name = userId.ToString(CultureInfo.InvariantCulture);
        }
        if (name.Length > 80)
        {
            name = name[..80];
        }
        return (userId, name);
    }

    /// <summary>
    /// 理由与影响必须是说明性文字
    /// </summary>
    /// <param name="value">原文</param>
    /// <param name="label">字段名</param>
    /// <param name="maxLength">最大长度</param>
    /// <returns>去空白后的文本</returns>
    private static string RequireStatement(string? value, string label, int maxLength)
    {
        var text = (value ?? string.Empty).Trim();
        if (text.Length < ReasonMinLength || text.Length > maxLength || !HasLetter.IsMatch(text))
        {
            throw new TaktBusinessException($"{label}须用文字说明，至少 {ReasonMinLength} 个字");
        }
        return text;
    }
}
