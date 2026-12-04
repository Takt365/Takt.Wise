// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.EntitySeedData.Workflow
// 文件名称：TaktPlanScheduleChangeWorkflowSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：生产计划与 APS 排程变更审批（表单与已发布方案；通过后才回写并升版本）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Takt.Application.Services.Workflow.FlowEngine;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Entities.Logistics.Manufacturing.Aps;
using Takt.Domain.Entities.Logistics.Manufacturing.Mrp;
using Takt.Domain.Entities.Workflow;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Enums;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Infrastructure.Data.Seeds.EntitySeedData.Workflow;

/// <summary>
/// 生产计划变更与 APS 排程变更审批：流程表单与已发布方案
/// </summary>
public class TaktPlanScheduleChangeWorkflowSeedData : ITaktSeedDataCoordinator
{
    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        NullValueHandling = NullValueHandling.Ignore
    };

    /// <summary>
    /// 执行顺序（在销售预测变更流程种子之后）
    /// </summary>
    public int Order => 70;

    /// <summary>
    /// 初始化生产计划与排程变更审批种子
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="tenantCode">租户编码</param>
    /// <returns>插入与更新数</returns>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(
        IServiceProvider serviceProvider,
        string? tenantCode = null)
    {
        if (string.IsNullOrEmpty(tenantCode))
        {
            return (0, 0);
        }
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var database = configuration.RequireDatabase();
        var companyRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCompany>>();
        var userRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktUser>>();
        var formRepository = serviceProvider.GetRequiredService<ITaktCompanySeedRepository<TaktFlowForm>>();
        var schemeRepository = serviceProvider.GetRequiredService<ITaktCompanySeedRepository<TaktFlowScheme>>();
        var companies = await companyRepository.GetListAsync(
            c => c.TenantCode == tenantCode && c.CompanyStatus == 1);
        if (companies == null || companies.Count == 0)
        {
            return (0, 0);
        }
        var orderedCompanies = TaktDatabaseOptions.OrderByConfiguredCodes(
            database.CompanyCodes,
            companies,
            c => c.CompanyCode);
        var adminUser = await userRepository.FirstAsync(u => u.TenantCode == tenantCode && u.UserName == "admin");
        if (adminUser == null)
        {
            return (0, 0);
        }
        var specs = new[]
        {
            new FlowSeedSpec(
                "production_plan_change_form",
                "生产计划变更审批表",
                TaktProductionPlanChange.TableName,
                TaktProductionPlanChange.ProcessKeyName,
                "生产计划变更审批",
                "生产计划的调整、插单和移除须填写理由与可能影响，审批通过后才回写并升版本",
                "production_plan_change_start",
                "production_plan_change_manager",
                "production-plan-change-v1-seed",
                19,
                "planVersionNo",
                "plan_version_no"),
            new FlowSeedSpec(
                "aps_schedule_change_form",
                "APS排程变更审批表",
                TaktApsScheduleChange.TableName,
                TaktApsScheduleChange.ProcessKeyName,
                "APS排程变更审批",
                "排程的调整、插单和移除须填写理由与可能影响，审批通过后才回写并升版本",
                "aps_schedule_change_start",
                "aps_schedule_change_manager",
                "aps-schedule-change-v1-seed",
                20,
                "scheduleVersionNo",
                "schedule_version_no")
        };
        int insertCount = 0;
        int updateCount = 0;
        foreach (var company in orderedCompanies)
        {
            var plantCode = database.GetPlantCodeForCompanyCode(company.CompanyCode);
            foreach (var spec in specs)
            {
                var (form, fi, fu) = await UpsertFormAsync(
                    formRepository,
                    tenantCode,
                    company.CompanyCode,
                    plantCode,
                    company.CultureCode,
                    spec);
                insertCount += fi;
                updateCount += fu;
                var processContent = BuildProcessContent(spec, adminUser.Id, adminUser.NickName ?? adminUser.UserName);
                var (_, si, su) = await UpsertSchemeAsync(
                    schemeRepository,
                    tenantCode,
                    company.CompanyCode,
                    plantCode,
                    company.CultureCode,
                    form,
                    processContent,
                    spec);
                insertCount += si;
                updateCount += su;
            }
        }
        return (insertCount, updateCount);
    }

    private static string BuildProcessContent(FlowSeedSpec spec, long managerUserId, string managerName)
    {
        var managerNode = new TaktFlowTreeNode
        {
            NodeId = spec.NodeManager,
            NodeName = "管理员审批",
            NodeDisplayName = "管理员审批",
            NodeType = 4,
            SetType = 1,
            SignType = 1,
            DirectorLevel = 1,
            NodeApproveList = [new TaktFlowNodeApproveItem { TargetId = managerUserId.ToString(), Name = managerName }]
        };
        var root = new TaktFlowTreeNode
        {
            NodeId = spec.NodeStart,
            NodeName = "发起人",
            NodeDisplayName = "发起人",
            NodeType = 1,
            ChildNode = managerNode,
            NodeApproveList = []
        };
        return JsonConvert.SerializeObject(root, JsonSettings);
    }

    private static string BuildFormConfigJson(FlowSeedSpec spec)
    {
        var rules = new object[]
        {
            new { field = "changeKind", title = "变更类型", type = "input" },
            new { field = "previousVersionNo", title = "变更前版本号", type = "input" },
            new { field = spec.VersionField, title = "变更后版本号", type = "input" },
            new { field = "changeReason", title = "变更理由", type = "textarea" },
            new { field = "impactDescription", title = "可能影响", type = "textarea" },
            new { field = "changedByName", title = "变更人", type = "input" }
        };
        return JsonConvert.SerializeObject(rules, JsonSettings);
    }

    private static string BuildRelatedFormFieldJson(FlowSeedSpec spec)
    {
        var root = new
        {
            fields = new object[]
            {
                new { dbColumnName = "change_kind", csharpColumnName = "changeKind", columnDescription = "变更类型", dataType = "int", displayType = "input" },
                new { dbColumnName = "previous_version_no", csharpColumnName = "previousVersionNo", columnDescription = "变更前版本号", dataType = "int", displayType = "input" },
                new { dbColumnName = spec.VersionColumn, csharpColumnName = spec.VersionField, columnDescription = "变更后版本号", dataType = "int", displayType = "input" },
                new { dbColumnName = "change_reason", csharpColumnName = "changeReason", columnDescription = "变更理由", dataType = "nvarchar", displayType = "textarea" },
                new { dbColumnName = "impact_description", csharpColumnName = "impactDescription", columnDescription = "可能影响", dataType = "nvarchar", displayType = "textarea" },
                new { dbColumnName = "changed_by_name", csharpColumnName = "changedByName", columnDescription = "变更人", dataType = "nvarchar", displayType = "input" }
            }
        };
        return JsonConvert.SerializeObject(root, JsonSettings);
    }

    private static async Task<(TaktFlowForm Form, int InsertCount, int UpdateCount)> UpsertFormAsync(
        ITaktCompanySeedRepository<TaktFlowForm> repository,
        string tenantCode,
        string companyCode,
        string plantCode,
        string cultureCode,
        FlowSeedSpec spec)
    {
        var form = await repository.FirstAsync(f =>
            f.TenantCode == tenantCode && f.CompanyCode == companyCode && f.FormCode == spec.FormCode);
        var formConfig = BuildFormConfigJson(spec);
        var relatedField = BuildRelatedFormFieldJson(spec);
        if (form == null)
        {
            form = new TaktFlowForm
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                FormCode = spec.FormCode,
                FormName = spec.FormName,
                FormCategory = 1,
                FormType = 1,
                FormConfig = formConfig,
                FormVersion = "v1.0.0",
                IsDatasource = 1,
                RelatedDataBaseName = tenantCode,
                RelatedTableName = spec.TableName,
                RelatedFormField = relatedField,
                SortOrder = spec.SortOrder,
                FormStatus = 1,
                PlantCode = plantCode,
                CultureCode = cultureCode
            };
            form = await repository.CreateAsync(form);
            return (form, 1, 0);
        }
        form.FormName = spec.FormName;
        form.FormConfig = formConfig;
        form.RelatedDataBaseName = tenantCode;
        form.RelatedTableName = spec.TableName;
        form.RelatedFormField = relatedField;
        form.IsDatasource = 1;
        form.FormStatus = 1;
        form.PlantCode = plantCode;
        form.CultureCode = cultureCode;
        await repository.UpdateAsync(form);
        return (form, 0, 1);
    }

    private static async Task<(TaktFlowScheme Scheme, int InsertCount, int UpdateCount)> UpsertSchemeAsync(
        ITaktCompanySeedRepository<TaktFlowScheme> repository,
        string tenantCode,
        string companyCode,
        string plantCode,
        string cultureCode,
        TaktFlowForm form,
        string processContent,
        FlowSeedSpec spec)
    {
        var scheme = await repository.FirstAsync(s =>
            s.TenantCode == tenantCode
            && s.CompanyCode == companyCode
            && s.ProcessKey == spec.ProcessKey
            && s.DefinitionVersion == 1);
        if (scheme == null)
        {
            scheme = new TaktFlowScheme
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                ProcessKey = spec.ProcessKey,
                ProcessName = spec.ProcessName,
                DefinitionVersion = 1,
                ProcessVersion = "v1.0.0",
                IsLatest = 1,
                ProcessCategory = 1,
                ProcessDescription = spec.ProcessDescription,
                ProcessStatus = 1,
                SuspensionState = (int)TaktFlowSuspensionState.Active,
                ProcessContent = processContent,
                DeploymentId = spec.DeploymentId,
                FormId = form.Id,
                FormCode = form.FormCode,
                SortOrder = spec.SortOrder,
                PlantCode = plantCode,
                CultureCode = cultureCode
            };
            scheme = await repository.CreateAsync(scheme);
            return (scheme, 1, 0);
        }
        scheme.ProcessName = spec.ProcessName;
        scheme.ProcessDescription = spec.ProcessDescription;
        scheme.ProcessContent = processContent;
        scheme.ProcessStatus = 1;
        scheme.SuspensionState = (int)TaktFlowSuspensionState.Active;
        scheme.IsLatest = 1;
        scheme.FormId = form.Id;
        scheme.FormCode = form.FormCode;
        await repository.UpdateAsync(scheme);
        return (scheme, 0, 1);
    }

    /// <summary>
    /// 一份变更流程的表单与方案
    /// </summary>
    /// <param name="FormCode">表单编码</param>
    /// <param name="FormName">表单名称</param>
    /// <param name="TableName">业务表名</param>
    /// <param name="ProcessKey">流程键</param>
    /// <param name="ProcessName">流程名称</param>
    /// <param name="ProcessDescription">流程说明</param>
    /// <param name="NodeStart">发起节点</param>
    /// <param name="NodeManager">审批节点</param>
    /// <param name="DeploymentId">部署标识</param>
    /// <param name="SortOrder">排序</param>
    /// <param name="VersionField">变更后版本号的表单字段</param>
    /// <param name="VersionColumn">变更后版本号的列名</param>
    private sealed record FlowSeedSpec(
        string FormCode,
        string FormName,
        string TableName,
        string ProcessKey,
        string ProcessName,
        string ProcessDescription,
        string NodeStart,
        string NodeManager,
        string DeploymentId,
        int SortOrder,
        string VersionField,
        string VersionColumn);
}
