// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Maintenance
// 文件名称：TaktMaintenanceHistoryArchiveService.cs
// 创建时间：2026-06-16
// 创建人：Takt365(Cursor AI)
// 功能描述：维护工单完工后将完整维护记录归档至 TaktMaintenanceHistory 履历
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Mapster;
using Newtonsoft.Json;
using Takt.Application.Dtos.Logistics.Maintenance;
using Takt.Domain.Entities.Logistics.Maintenance;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Constants;
using Takt.Shared.Exceptions;

namespace Takt.Application.Services.Logistics.Maintenance;

/// <summary>
/// 维护工单完工归档至设备维护履历
/// </summary>
public class TaktMaintenanceHistoryArchiveService : TaktServiceBase, ITaktMaintenanceHistoryArchiveService
{
    private readonly ITaktApprovalRepository<TaktMaintenanceTicketHeader> _workOrderRepository;
    private readonly ITaktCompanyRepository<TaktMaintenanceTicketMaterial> _materialRepository;
    private readonly ITaktCompanyRepository<TaktMaintenanceTicketLabor> _laborRepository;
    private readonly ITaktCompanyRepository<TaktMaintenanceHistory> _maintenanceHistoryRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="workOrderRepository">维护工单仓储</param>
    /// <param name="materialRepository">领料明细仓储</param>
    /// <param name="laborRepository">报工明细仓储</param>
    /// <param name="maintenanceHistoryRepository">维护履历仓储</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMaintenanceHistoryArchiveService(
        ITaktApprovalRepository<TaktMaintenanceTicketHeader> workOrderRepository,
        ITaktCompanyRepository<TaktMaintenanceTicketMaterial> materialRepository,
        ITaktCompanyRepository<TaktMaintenanceTicketLabor> laborRepository,
        ITaktCompanyRepository<TaktMaintenanceHistory> maintenanceHistoryRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _workOrderRepository = workOrderRepository;
        _materialRepository = materialRepository;
        _laborRepository = laborRepository;
        _maintenanceHistoryRepository = maintenanceHistoryRepository;
    }

    /// <summary>
    /// 维护工单状态变更后尝试归档（已完工/已结算/已关闭且未归档时写入履历）
    /// </summary>
    /// <param name="workOrderId">维护工单ID</param>
    /// <returns>归档后的履历 DTO；不满足条件时返回 null</returns>
    public async Task<TaktMaintenanceHistoryDto?> TryArchiveFromWorkOrderAsync(long workOrderId)
    {
        var maintenanceTicketHeader = await _workOrderRepository.GetByIdAsync(workOrderId);
        if (maintenanceTicketHeader == null
            || maintenanceTicketHeader.TenantCode != CurrentTenantCode
            || maintenanceTicketHeader.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }

        var materials = await _materialRepository.GetListAsync(x => x.MaintenanceTicketHeaderId == workOrderId);
        var labors = await _laborRepository.GetListAsync(x => x.MaintenanceTicketHeaderId == workOrderId);
        return await TryArchiveFromWorkOrderAsync(maintenanceTicketHeader, materials, labors);
    }

    /// <summary>
    /// 根据内存中的工单实体归档（含子表数据已加载时使用）
    /// </summary>
    /// <param name="maintenanceTicketHeader">维护工单实体</param>
    /// <param name="materials">领料明细</param>
    /// <param name="labors">报工明细</param>
    /// <returns>归档后的履历 DTO；不满足条件时返回 null</returns>
    public async Task<TaktMaintenanceHistoryDto?> TryArchiveFromWorkOrderAsync(
        TaktMaintenanceTicketHeader maintenanceTicketHeader,
        IReadOnlyList<TaktMaintenanceTicketMaterial>? materials,
        IReadOnlyList<TaktMaintenanceTicketLabor>? labors)
    {
        ArgumentNullException.ThrowIfNull(maintenanceTicketHeader);

        if (!TaktMaintenanceConstants.ShouldArchiveWorkOrderToHistory(maintenanceTicketHeader.TicketStatus))
        {
            return null;
        }

        if (maintenanceTicketHeader.CompletedAt == null && maintenanceTicketHeader.ActualEndTime == null)
        {
            throw new TaktBusinessException("维护工单尚未填写完工时间，无法归档维护履历");
        }

        var existing = await _maintenanceHistoryRepository.FirstAsync(
            x => x.MaintenanceTicketHeaderId == maintenanceTicketHeader.Id
                && x.TenantCode == maintenanceTicketHeader.TenantCode
                && x.CompanyCode == maintenanceTicketHeader.CompanyCode);

        var history = existing ?? new TaktMaintenanceHistory
        {
            MaintenanceTicketHeaderId = maintenanceTicketHeader.Id,
            EquipmentId = maintenanceTicketHeader.EquipmentId,
        };

        history.TicketCode = maintenanceTicketHeader.TicketCode;
        history.EquipCode = maintenanceTicketHeader.EquipCode;
        history.MaintenanceType = maintenanceTicketHeader.MaintenanceType;
        history.MaintenanceCategory = maintenanceTicketHeader.MaintenanceCategory;
        history.MaintenanceCompany = maintenanceTicketHeader.MaintenanceCompany;
        history.MaintenanceTechnician = ResolveTechnician(maintenanceTicketHeader, labors);
        history.MaintenanceDate = maintenanceTicketHeader.CompletedAt ?? maintenanceTicketHeader.ActualEndTime ?? DateTime.Now;
        history.MaintenanceStartTime = maintenanceTicketHeader.ActualStartTime;
        history.MaintenanceEndTime = maintenanceTicketHeader.ActualEndTime ?? maintenanceTicketHeader.CompletedAt;
        history.MaintenanceContent = maintenanceTicketHeader.MaintenanceContent;
        history.FaultDescription = maintenanceTicketHeader.FaultDescription;
        history.Solution = maintenanceTicketHeader.Solution;
        history.UsedParts = BuildUsedPartsJson(materials);
        history.MaintenanceCost = maintenanceTicketHeader.TotalCost;
        history.MaintenanceResult = maintenanceTicketHeader.MaintenanceResult;
        history.MaintenanceStatus = 2;
        history.NextMaintenanceDate = maintenanceTicketHeader.NextMaintenanceDate;
        history.MaintenanceCycleDays = maintenanceTicketHeader.MaintenanceCycleDays;
        history.MaintenanceDocuments = maintenanceTicketHeader.MaintenanceDocuments;
        history.MaintenanceImages = maintenanceTicketHeader.MaintenanceImages;
        history.AcceptedSummary = maintenanceTicketHeader.AcceptedSummary;
        history.AcceptedByEmployeeName = maintenanceTicketHeader.AcceptedByEmployeeName;
        history.AcceptedAt = maintenanceTicketHeader.AcceptedAt;
        history.ArchivedAt = DateTime.Now;

        if (existing == null)
        {
            history = await _maintenanceHistoryRepository.CreateAsync(history);
        }
        else
        {
            await _maintenanceHistoryRepository.UpdateAsync(history);
        }

        if (maintenanceTicketHeader.IsHistoryArchived != 1)
        {
            maintenanceTicketHeader.IsHistoryArchived = 1;
            await _workOrderRepository.UpdateAsync(maintenanceTicketHeader);
        }

        return history.Adapt<TaktMaintenanceHistoryDto>();
    }

    /// <summary>
    /// 从领料明细汇总配件 JSON
    /// </summary>
    /// <param name="materials">领料明细</param>
    /// <returns>JSON 字符串</returns>
    private static string? BuildUsedPartsJson(IReadOnlyList<TaktMaintenanceTicketMaterial>? materials)
    {
        if (materials == null || materials.Count == 0)
        {
            return null;
        }

        var items = materials
            .Where(m => m.IssuedQuantity > 0)
            .Select(m => new
            {
                materialCode = m.MaterialCode,
                materialDescription = m.MaterialDescription,
                quantity = m.IssuedQuantity,
                unit = m.MaterialUnit,
                amount = m.Amount,
            })
            .ToList();

        return items.Count == 0 ? null : JsonConvert.SerializeObject(items);
    }

    /// <summary>
    /// 解析维护技师：优先工单指派，否则取首条报工员工编码
    /// </summary>
    /// <param name="maintenanceTicketHeader">工单</param>
    /// <param name="labors">报工明细</param>
    /// <returns>技师编码</returns>
    private static string? ResolveTechnician(
        TaktMaintenanceTicketHeader maintenanceTicketHeader,
        IReadOnlyList<TaktMaintenanceTicketLabor>? labors)
    {
        if (!string.IsNullOrWhiteSpace(maintenanceTicketHeader.AssignedTechnician))
        {
            return maintenanceTicketHeader.AssignedTechnician;
        }

        return labors?.FirstOrDefault(l => !string.IsNullOrWhiteSpace(l.EmployeeCode))?.EmployeeCode;
    }
}
