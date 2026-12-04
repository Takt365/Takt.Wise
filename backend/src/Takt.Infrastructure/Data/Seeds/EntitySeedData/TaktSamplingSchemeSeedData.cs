// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.EntitySeedData
// 文件名称：TaktSamplingSchemeSeedData.cs
// 创建时间：2026-12-01
// 创建人：Takt365(Cursor AI)
// 功能描述：抽样方案业务种子（GB/T 2828.1-2012 一般检验水平 II、正常检验一次抽样；等同 ISO 2859-1 同族表；幂等）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Logistics.Quality.Operation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Infrastructure.Data.Seeds.EntitySeedData;

/// <summary>
/// 抽样方案业务种子（GB/T 2828.1-2012 / ISO 2859-1 同族一次抽样表写入 takt_logistics_quality_sampling_scheme）
/// </summary>
public class TaktSamplingSchemeSeedData : ITaktSeedDataCoordinator
{
    private const int StatusPublished = 1;
    private const int SchemeTypeCountAdjust = 2;
    private const int InspectionLevelIi = 1;
    private const int StrictnessNormal = 0;
    private const string StandardGbt2828 = "GB/T 2828.1-2012";
    private const string StandardIso2859 = "ISO 2859-1:2026";
    private const string TransferRuleJson =
        "{\"normalToTightened\":\"连续5批中有2批拒收转加严\",\"tightenedToNormal\":\"加严下连续5批接收转正常\",\"normalToReduced\":\"连续10批接收且生产稳定可转放宽\",\"reducedToNormal\":\"放宽下1批拒收立即转正常\"}";

    /// <summary>
    /// 执行顺序（质量组之后）
    /// </summary>
    public int Order => 497;

    /// <summary>
    /// 初始化抽样方案种子
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="tenantCode">租户编码</param>
    /// <returns>插入与更新计数</returns>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(
        IServiceProvider serviceProvider,
        string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化抽样方案业务种子（GB/T 2828.1-2012）...");
        if (string.IsNullOrEmpty(tenantCode))
        {
            TaktLogger.Warning("租户编码为空，跳过抽样方案种子");
            return (0, 0);
        }
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var database = configuration.RequireDatabase();
        var repository = serviceProvider.GetRequiredService<ITaktCompanySeedRepository<TaktSamplingScheme>>();
        var companyRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCompany>>();
        var companies = await companyRepository.GetListAsync(
            c => c.TenantCode == tenantCode && c.CompanyStatus == 1);
        if (companies == null || companies.Count == 0)
        {
            TaktLogger.Warning("租户 {TenantCode} 未找到启用的公司，跳过抽样方案种子", tenantCode);
            return (0, 0);
        }
        var orderedCompanies = TaktDatabaseOptions.OrderByConfiguredCodes(
            database.CompanyCodes,
            companies,
            c => c.CompanyCode);
        if (orderedCompanies.Count == 0)
        {
            TaktLogger.Warning("租户 {TenantCode} 未匹配 Database:CompanyCodes，跳过抽样方案种子", tenantCode);
            return (0, 0);
        }
        var templates = BuildGb2828LevelIiNormalPlans();
        var insertCount = 0;
        var updateCount = 0;
        foreach (var company in orderedCompanies)
        {
            string plantCode;
            try
            {
                plantCode = database.GetPlantCodeForCompanyCode(company.CompanyCode);
            }
            catch (InvalidOperationException ex)
            {
                TaktLogger.Warning("公司 {CompanyCode} 未映射工厂，跳过: {Message}", company.CompanyCode, ex.Message);
                continue;
            }
            foreach (var template in templates)
            {
                var (_, inserted, updated) = await CreateOrUpdateAsync(
                    repository,
                    tenantCode,
                    company.CompanyCode,
                    company.CultureCode,
                    plantCode,
                    template);
                insertCount += inserted;
                updateCount += updated;
            }
        }
        TaktLogger.Information(
            "抽样方案业务种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条",
            insertCount,
            updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// GB/T 2828.1-2012 表1+表2-A：一般检验水平 II、正常检验一次抽样（箭头已解析）
    /// </summary>
    /// <returns>种子模板列表</returns>
    private static List<SamplingSchemeSeedItem> BuildGb2828LevelIiNormalPlans()
    {
        // 批量区间（水平 II 字码 A～Q）
        var lots = new (int Min, int Max, string Letter, int Seq)[]
        {
            (2, 8, "A", 1),
            (9, 15, "B", 2),
            (16, 25, "C", 3),
            (26, 50, "D", 4),
            (51, 90, "E", 5),
            (91, 150, "F", 6),
            (151, 280, "G", 7),
            (281, 500, "H", 8),
            (501, 1200, "J", 9),
            (1201, 3200, "K", 10),
            (3201, 10000, "L", 11),
            (10001, 35000, "M", 12),
            (35001, 150000, "N", 13),
            (150001, 500000, "P", 14),
            (500001, 0, "Q", 15),
        };
        // AQL → 各字码解析后的 n/Ac/Re（与 GB/T 2828.1-2012 表2-A 箭头规则一致）
        var aqlPlans = new Dictionary<decimal, (int N, int Ac, int Re)[]>
        {
            [1.0m] =
            [
                (13, 0, 1), (13, 0, 1), (13, 0, 1), (13, 0, 1), (13, 0, 1),
                (13, 0, 1), (50, 1, 2), (50, 1, 2), (80, 2, 3), (125, 3, 4),
                (200, 5, 6), (315, 7, 8), (500, 10, 11), (800, 14, 15), (1250, 21, 22),
            ],
            [1.5m] =
            [
                (8, 0, 1), (8, 0, 1), (8, 0, 1), (8, 0, 1), (8, 0, 1),
                (32, 1, 2), (32, 1, 2), (50, 2, 3), (80, 3, 4), (125, 5, 6),
                (200, 7, 8), (315, 10, 11), (500, 14, 15), (800, 21, 22), (800, 21, 22),
            ],
            [2.5m] =
            [
                (5, 0, 1), (5, 0, 1), (5, 0, 1), (5, 0, 1), (20, 1, 2),
                (20, 1, 2), (32, 2, 3), (50, 3, 4), (80, 5, 6), (125, 7, 8),
                (200, 10, 11), (315, 14, 15), (500, 21, 22), (500, 21, 22), (500, 21, 22),
            ],
            [4.0m] =
            [
                (3, 0, 1), (3, 0, 1), (3, 0, 1), (13, 1, 2), (13, 1, 2),
                (20, 2, 3), (32, 3, 4), (50, 5, 6), (80, 7, 8), (125, 10, 11),
                (200, 14, 15), (315, 21, 22), (315, 21, 22), (315, 21, 22), (315, 21, 22),
            ],
        };
        var list = new List<SamplingSchemeSeedItem>();
        foreach (var (aql, plans) in aqlPlans)
        {
            var aqlTag = FormatAqlTag(aql);
            for (var i = 0; i < lots.Length; i++)
            {
                var lot = lots[i];
                var plan = plans[i];
                var code = $"SS-II-N-{aqlTag}-{lot.Seq:00}";
                var lotText = lot.Max == 0 ? $"{lot.Min}～∞" : $"{lot.Min}～{lot.Max}";
                list.Add(new SamplingSchemeSeedItem(
                    code,
                    $"II正常 AQL{aql} 批量{lotText}",
                    SchemeTypeCountAdjust,
                    StandardGbt2828,
                    InspectionLevelIi,
                    aql,
                    lot.Min,
                    lot.Max,
                    plan.N,
                    plan.Ac,
                    plan.Re,
                    StrictnessNormal,
                    1,
                    TransferRuleJson,
                    $"字码{lot.Letter}；等同ISO2859-1同族表",
                    StatusPublished));
            }
        }
        // ISO 2859-1:2026：与上表同族，另写一套 AQL=2.5 便于按标准名称检索
        var isoPlans = aqlPlans[2.5m];
        for (var i = 0; i < lots.Length; i++)
        {
            var lot = lots[i];
            var plan = isoPlans[i];
            var code = $"SS-ISO-N-025-{lot.Seq:00}";
            var lotText = lot.Max == 0 ? $"{lot.Min}～∞" : $"{lot.Min}～{lot.Max}";
            list.Add(new SamplingSchemeSeedItem(
                code,
                $"ISO2859 II正常 AQL2.5 批量{lotText}",
                SchemeTypeCountAdjust,
                StandardIso2859,
                InspectionLevelIi,
                2.5m,
                lot.Min,
                lot.Max,
                plan.N,
                plan.Ac,
                plan.Re,
                StrictnessNormal,
                1,
                TransferRuleJson,
                $"字码{lot.Letter}；对齐GB/T2828.1-2012表2-A",
                StatusPublished));
        }
        return list;
    }

    /// <summary>
    /// AQL 小数转编码段（2.5→025，1.0→010）
    /// </summary>
    /// <param name="aql">AQL</param>
    /// <returns>三位标签</returns>
    private static string FormatAqlTag(decimal aql)
    {
        return ((int)(aql * 10m)).ToString("000");
    }

    /// <summary>
    /// 创建或更新抽样方案
    /// </summary>
    private static async Task<(TaktSamplingScheme Entity, int InsertCount, int UpdateCount)> CreateOrUpdateAsync(
        ITaktCompanySeedRepository<TaktSamplingScheme> repository,
        string tenantCode,
        string companyCode,
        string cultureCode,
        string plantCode,
        SamplingSchemeSeedItem seed)
    {
        var entity = await repository.FirstAsync(x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.PlantCode == plantCode
            && x.SamplingSchemeCode == seed.Code);
        if (entity == null)
        {
            entity = new TaktSamplingScheme
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                CultureCode = cultureCode,
                PlantCode = plantCode,
                SamplingSchemeCode = seed.Code,
                SamplingSchemeName = seed.Name,
                SamplingSchemeType = seed.SchemeType,
                SamplingStandard = seed.Standard,
                InspectionLevel = seed.InspectionLevel,
                AqlValue = seed.Aql,
                LotSizeMin = seed.LotMin,
                LotSizeMax = seed.LotMax,
                SampleSize = seed.SampleSize,
                AcceptanceNumber = seed.Ac,
                RejectionNumber = seed.Re,
                InspectionStrictness = seed.Strictness,
                IsTransferRuleEnabled = seed.TransferEnabled,
                TransferRuleConfig = seed.TransferRule,
                SchemeDescription = seed.Description,
                SamplingSchemeStatus = seed.Status,
                Remark = "种子：GB/T 2828.1-2012 / ISO 2859-1"
            };
            entity = await repository.CreateAsync(entity);
            return (entity, 1, 0);
        }
        var needUpdate = false;
        if (entity.SamplingSchemeName != seed.Name) { entity.SamplingSchemeName = seed.Name; needUpdate = true; }
        if (entity.SamplingSchemeType != seed.SchemeType) { entity.SamplingSchemeType = seed.SchemeType; needUpdate = true; }
        if (entity.SamplingStandard != seed.Standard) { entity.SamplingStandard = seed.Standard; needUpdate = true; }
        if (entity.InspectionLevel != seed.InspectionLevel) { entity.InspectionLevel = seed.InspectionLevel; needUpdate = true; }
        if (entity.AqlValue != seed.Aql) { entity.AqlValue = seed.Aql; needUpdate = true; }
        if (entity.LotSizeMin != seed.LotMin) { entity.LotSizeMin = seed.LotMin; needUpdate = true; }
        if (entity.LotSizeMax != seed.LotMax) { entity.LotSizeMax = seed.LotMax; needUpdate = true; }
        if (entity.SampleSize != seed.SampleSize) { entity.SampleSize = seed.SampleSize; needUpdate = true; }
        if (entity.AcceptanceNumber != seed.Ac) { entity.AcceptanceNumber = seed.Ac; needUpdate = true; }
        if (entity.RejectionNumber != seed.Re) { entity.RejectionNumber = seed.Re; needUpdate = true; }
        if (entity.InspectionStrictness != seed.Strictness) { entity.InspectionStrictness = seed.Strictness; needUpdate = true; }
        if (entity.IsTransferRuleEnabled != seed.TransferEnabled) { entity.IsTransferRuleEnabled = seed.TransferEnabled; needUpdate = true; }
        if (entity.TransferRuleConfig != seed.TransferRule) { entity.TransferRuleConfig = seed.TransferRule; needUpdate = true; }
        if (entity.SchemeDescription != seed.Description) { entity.SchemeDescription = seed.Description; needUpdate = true; }
        if (entity.SamplingSchemeStatus != seed.Status) { entity.SamplingSchemeStatus = seed.Status; needUpdate = true; }
        if (needUpdate)
        {
            await repository.UpdateAsync(entity);
            return (entity, 0, 1);
        }
        return (entity, 0, 0);
    }

    /// <summary>
    /// 抽样方案种子项
    /// </summary>
    private sealed record SamplingSchemeSeedItem(
        string Code,
        string Name,
        int SchemeType,
        string Standard,
        int InspectionLevel,
        decimal Aql,
        int LotMin,
        int LotMax,
        int SampleSize,
        int Ac,
        int Re,
        int Strictness,
        int TransferEnabled,
        string TransferRule,
        string Description,
        int Status);
}
