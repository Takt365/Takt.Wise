// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.EntitySeedData.Workflow
// 文件名称：TaktSalesQuotationWorkflowSeedData.cs
// 创建时间：2026-11-11
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价审批工作流种子（表单 + 已发布方案）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Takt.Application.Services.Workflow.FlowEngine;
using Takt.Domain.Entities.Identity;
using Takt.Domain.Entities.Workflow;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Enums;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Infrastructure.Data.Seeds.EntitySeedData.Workflow;

/// <summary>
/// 销售报价审批工作流：数据源表单 + 已发布方案（发起人 → 指定审批人）
/// </summary>
public class TaktSalesQuotationWorkflowSeedData : ITaktSeedDataCoordinator
{
    private const string FormCode = "sales_quotation_form";
    private const string ProcessKey = "SalesQuotation";
    private const string NodeStart = "sq_start";
    private const string NodeApprove = "sq_approve";
    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        ContractResolver = new CamelCasePropertyNamesContractResolver(),
        NullValueHandling = NullValueHandling.Ignore
    };

    /// <summary>
    /// 执行顺序（数字越小越先执行）
    /// </summary>
    public int Order => 67;

    /// <summary>
    /// 初始化种子数据（幂等性：存在则更新，不存在则创建）
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="tenantCode">租户编码（可选，用于租户级实体种子数据）</param>
    /// <returns>返回插入和更新的记录数（插入数, 更新数）</returns>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(
        IServiceProvider serviceProvider,
        string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化销售报价工作流种子数据...");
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
        var companies = await companyRepository.GetListAsync(c => c.TenantCode == tenantCode && c.CompanyStatus == 1);
        if (companies == null || companies.Count == 0)
        {
            return (0, 0);
        }
        var orderedCompanies = TaktDatabaseOptions.OrderByConfiguredCodes(
            database.CompanyCodes,
            companies,
            c => c.CompanyCode);
        var insert = 0;
        var update = 0;
        var admin = await userRepository.FirstAsync(u => u.TenantCode == tenantCode && u.UserName == "admin");
        if (admin == null)
        {
            TaktLogger.Warning("租户 {TenantCode} 缺少 admin 用户，跳过销售报价工作流种子", tenantCode);
            return (0, 0);
        }
        foreach (var company in orderedCompanies)
        {
            var plantCode = database.GetPlantCodeForCompanyCode(company.CompanyCode);
            var cultureCode = company.CultureCode;
            var (form, fi, fu) = await UpsertFormAsync(formRepository, tenantCode, company.CompanyCode, plantCode, cultureCode);
            insert += fi;
            update += fu;
            var processContent = BuildProcessContent(admin.Id, admin.NickName ?? admin.UserName);
            var (si, su) = await UpsertSchemeAsync(
                schemeRepository,
                tenantCode,
                company.CompanyCode,
                plantCode,
                cultureCode,
                form,
                processContent);
            insert += si;
            update += su;
        }
        TaktLogger.Information("销售报价工作流种子完成：Insert={Insert}, Update={Update}", insert, update);
        return (insert, update);
    }

    private static string BuildProcessContent(long approverUserId, string approverName)
    {
        var approveNode = new TaktFlowTreeNode
        {
            NodeId = NodeApprove,
            NodeName = "报价审批",
            NodeDisplayName = "报价审批",
            NodeType = 4,
            SetType = 1,
            SignType = 1,
            DirectorLevel = 1,
            NodeApproveList =
            [
                new TaktFlowNodeApproveItem { TargetId = approverUserId.ToString(), Name = approverName }
            ]
        };
        var root = new TaktFlowTreeNode
        {
            NodeId = NodeStart,
            NodeName = "发起人",
            NodeDisplayName = "发起人",
            NodeType = 1,
            ChildNode = approveNode,
            NodeApproveList = []
        };
        return JsonConvert.SerializeObject(root, JsonSettings);
    }

    private static string BuildRelatedFormFieldJson()
    {
        var root = new
        {
            fields = new object[]
            {
                new { dbColumnName = "sales_quotation_code", csharpColumnName = "salesQuotationCode", columnDescription = "销售报价编码", dataType = "nvarchar", displayType = "input" },
                new { dbColumnName = "customer_code", csharpColumnName = "customerCode", columnDescription = "客户编码", dataType = "nvarchar", displayType = "input" },
                new { dbColumnName = "customer_name1", csharpColumnName = "customerName1", columnDescription = "客户名称", dataType = "nvarchar", displayType = "input" },
                new { dbColumnName = "total_amount", csharpColumnName = "totalAmount", columnDescription = "报价总金额", dataType = "decimal", displayType = "input" },
                new { dbColumnName = "quotation_status", csharpColumnName = "quotationStatus", columnDescription = "报价状态", dataType = "int", displayType = "select", dictHeaderCode = "logistics_order_status" }
            },
            business = new
            {
                businessStatusColumn = "approval_status",
                statusInProgress = 1,
                statusApproved = 2,
                statusRejected = 3,
                statusCancelled = 4,
                submitAllowedBusinessStatuses = new[] { 0, 3, 4 }
            }
        };
        return JsonConvert.SerializeObject(root, JsonSettings);
    }

    private static string BuildFormConfigJson()
    {
        var rules = new object[]
        {
            new { field = "salesQuotationCode", title = "销售报价编码", type = "input", props = new { disabled = true } },
            new { field = "customerCode", title = "客户编码", type = "input", props = new { disabled = true } },
            new { field = "customerName1", title = "客户名称", type = "input", props = new { disabled = true } },
            new { field = "totalAmount", title = "报价总金额", type = "input", props = new { disabled = true } }
        };
        return JsonConvert.SerializeObject(rules, JsonSettings);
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
                FormName = "销售报价审批表",
                FormCategory = 1,
                FormType = 1,
                FormConfig = formConfig,
                FormVersion = "v1.0.0",
                IsDatasource = 1,
                RelatedDataBaseName = tenantCode,
                RelatedTableName = "takt_logistics_sales_quotation_header",
                RelatedFormField = relatedField,
                SortOrder = 20,
                FormStatus = 1,
                PlantCode = plantCode,
                CultureCode = cultureCode
            };
            form = await repository.CreateAsync(form);
            return (form, 1, 0);
        }
        form.FormName = "销售报价审批表";
        form.FormConfig = formConfig;
        form.IsDatasource = 1;
        form.RelatedDataBaseName = tenantCode;
        form.RelatedTableName = "takt_logistics_sales_quotation_header";
        form.RelatedFormField = relatedField;
        form.FormStatus = 1;
        form.PlantCode = plantCode;
        form.CultureCode = cultureCode;
        await repository.UpdateAsync(form);
        return (form, 0, 1);
    }

    private static async Task<(int InsertCount, int UpdateCount)> UpsertSchemeAsync(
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
            && s.ProcessKey == ProcessKey
            && s.DefinitionVersion == 1);
        if (scheme == null)
        {
            scheme = new TaktFlowScheme
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                ProcessKey = ProcessKey,
                ProcessName = "销售报价审批",
                DefinitionVersion = 1,
                ProcessVersion = "v1.0.0",
                IsLatest = 1,
                ProcessCategory = 1,
                ProcessDescription = "销售报价：发起 → 审批",
                ProcessStatus = 1,
                SuspensionState = (int)TaktFlowSuspensionState.Active,
                ProcessContent = processContent,
                DeploymentId = "sales-quotation-v1-seed",
                FormId = form.Id,
                FormCode = form.FormCode,
                SortOrder = 20,
                PlantCode = plantCode,
                CultureCode = cultureCode
            };
            await repository.CreateAsync(scheme);
            return (1, 0);
        }
        scheme.ProcessName = "销售报价审批";
        scheme.IsLatest = 1;
        scheme.ProcessStatus = 1;
        scheme.SuspensionState = (int)TaktFlowSuspensionState.Active;
        scheme.ProcessContent = processContent;
        scheme.FormId = form.Id;
        scheme.FormCode = form.FormCode;
        scheme.PlantCode = plantCode;
        scheme.CultureCode = cultureCode;
        await repository.UpdateAsync(scheme);
        return (0, 1);
    }
}
