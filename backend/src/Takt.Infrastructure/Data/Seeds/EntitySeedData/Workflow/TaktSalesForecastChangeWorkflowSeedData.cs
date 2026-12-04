// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.EntitySeedData.Workflow
// 文件名称：TaktSalesForecastChangeWorkflowSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测变更审批（表单与已发布方案；通过后才回写数量）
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
using Takt.Domain.Entities.Logistics.Manufacturing.Mds;
using Takt.Domain.Entities.Workflow;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Enums;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Infrastructure.Data.Seeds.EntitySeedData.Workflow;

/// <summary>
/// 销售预测变更审批：流程表单与已发布方案
/// </summary>
public class TaktSalesForecastChangeWorkflowSeedData : ITaktSeedDataCoordinator
{
    private const string FormCode = "sales_forecast_change_form";
    private const string NodeStart = "sales_forecast_change_start";
    private const string NodeManager = "sales_forecast_change_manager";
    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        NullValueHandling = NullValueHandling.Ignore
    };

    /// <summary>
    /// 执行顺序（在公告流程种子之后）
    /// </summary>
    public int Order => 69;

    /// <summary>
    /// 初始化销售预测变更审批种子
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
        int insertCount = 0;
        int updateCount = 0;
        foreach (var company in orderedCompanies)
        {
            var (form, fi, fu) = await UpsertFormAsync(
                formRepository,
                tenantCode,
                company.CompanyCode,
                database.GetPlantCodeForCompanyCode(company.CompanyCode),
                company.CultureCode);
            insertCount += fi;
            updateCount += fu;
            var processContent = BuildProcessContent(adminUser.Id, adminUser.NickName ?? adminUser.UserName);
            var (_, si, su) = await UpsertSchemeAsync(
                schemeRepository,
                tenantCode,
                company.CompanyCode,
                database.GetPlantCodeForCompanyCode(company.CompanyCode),
                company.CultureCode,
                form,
                processContent);
            insertCount += si;
            updateCount += su;
        }
        return (insertCount, updateCount);
    }

    private static string BuildProcessContent(long managerUserId, string managerName)
    {
        var managerNode = new TaktFlowTreeNode
        {
            NodeId = NodeManager,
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
            NodeId = NodeStart,
            NodeName = "发起人",
            NodeDisplayName = "发起人",
            NodeType = 1,
            ChildNode = managerNode,
            NodeApproveList = []
        };
        return JsonConvert.SerializeObject(root, JsonSettings);
    }

    private static string BuildFormConfigJson()
    {
        var rules = new object[]
        {
            new { field = "materialCode", title = "物料编码", type = "input" },
            new { field = "previousQuantity", title = "变更前数量", type = "input" },
            new { field = "planQuantity", title = "变更后数量", type = "input" },
            new { field = "planVersionCode", title = "变更后计划版本", type = "input" },
            new { field = "changeReason", title = "变更理由", type = "textarea" },
            new { field = "impactDescription", title = "可能影响", type = "textarea" },
            new { field = "changedByName", title = "变更人", type = "input" }
        };
        return JsonConvert.SerializeObject(rules, JsonSettings);
    }

    private static string BuildRelatedFormFieldJson()
    {
        var root = new
        {
            fields = new object[]
            {
                new { dbColumnName = "material_code", csharpColumnName = "materialCode", columnDescription = "物料编码", dataType = "nvarchar", displayType = "input" },
                new { dbColumnName = "previous_quantity", csharpColumnName = "previousQuantity", columnDescription = "变更前数量", dataType = "decimal", displayType = "input" },
                new { dbColumnName = "plan_quantity", csharpColumnName = "planQuantity", columnDescription = "变更后数量", dataType = "decimal", displayType = "input" },
                new { dbColumnName = "plan_version_code", csharpColumnName = "planVersionCode", columnDescription = "变更后计划版本", dataType = "varchar", displayType = "input" },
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
        string cultureCode)
    {
        var form = await repository.FirstAsync(f =>
            f.TenantCode == tenantCode && f.CompanyCode == companyCode && f.FormCode == FormCode);
        var formConfig = BuildFormConfigJson();
        var relatedField = BuildRelatedFormFieldJson();
        if (form == null)
        {
            form = new TaktFlowForm
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                FormCode = FormCode,
                FormName = "销售预测变更审批表",
                FormCategory = 1,
                FormType = 1,
                FormConfig = formConfig,
                FormVersion = "v1.0.0",
                IsDatasource = 1,
                RelatedDataBaseName = tenantCode,
                RelatedTableName = TaktSalesForecastChange.TableName,
                RelatedFormField = relatedField,
                SortOrder = 18,
                FormStatus = 1,
                PlantCode = plantCode,
                CultureCode = cultureCode
            };
            form = await repository.CreateAsync(form);
            return (form, 1, 0);
        }
        form.FormName = "销售预测变更审批表";
        form.FormConfig = formConfig;
        form.RelatedDataBaseName = tenantCode;
        form.RelatedTableName = TaktSalesForecastChange.TableName;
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
        string processContent)
    {
        var scheme = await repository.FirstAsync(s =>
            s.TenantCode == tenantCode
            && s.CompanyCode == companyCode
            && s.ProcessKey == TaktSalesForecastChange.ProcessKeyName
            && s.DefinitionVersion == 1);
        if (scheme == null)
        {
            scheme = new TaktFlowScheme
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                ProcessKey = TaktSalesForecastChange.ProcessKeyName,
                ProcessName = "销售预测变更审批",
                DefinitionVersion = 1,
                ProcessVersion = "v1.0.0",
                IsLatest = 1,
                ProcessCategory = 1,
                ProcessDescription = "预测数量变更须填写理由与可能影响，审批通过后才回写",
                ProcessStatus = 1,
                SuspensionState = (int)TaktFlowSuspensionState.Active,
                ProcessContent = processContent,
                DeploymentId = "sales-forecast-change-v1-seed",
                FormId = form.Id,
                FormCode = form.FormCode,
                SortOrder = 18,
                PlantCode = plantCode,
                CultureCode = cultureCode
            };
            scheme = await repository.CreateAsync(scheme);
            return (scheme, 1, 0);
        }
        scheme.ProcessName = "销售预测变更审批";
        scheme.ProcessContent = processContent;
        scheme.ProcessStatus = 1;
        scheme.SuspensionState = (int)TaktFlowSuspensionState.Active;
        scheme.IsLatest = 1;
        scheme.FormId = form.Id;
        scheme.FormCode = form.FormCode;
        await repository.UpdateAsync(scheme);
        return (scheme, 0, 1);
    }
}
