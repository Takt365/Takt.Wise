// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.EntitySeedData
// 文件名称：TaktInspectionStandardSeedData.cs
// 创建时间：2026-12-01
// 创建人：Takt365(Cursor AI)
// 功能描述：检验标准主子表业务种子（严格按七步制定法：对象范围→六类项目→判定标准→方法工具→CR/MA/MI·AQL→抽样方案→处置与记录；幂等）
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
/// 检验标准 Header/Line 业务种子（七步制定法；依赖 TaktSamplingSchemeSeedData）
/// </summary>
public class TaktInspectionStandardSeedData : ITaktSeedDataCoordinator
{
    private const int StatusPublished = 1;
    private const int InspectionTypeIqc = 0;
    private const int InspectionTypeIpqc = 1;
    private const int InspectionTypeFqc = 2;
    /// <summary>外观（字典 DictValue=0）</summary>
    private const int ItemTypeAppearance = 0;
    /// <summary>尺寸（字典 DictValue=1）</summary>
    private const int ItemTypeDimension = 1;
    /// <summary>性能（字典 DictValue=2）</summary>
    private const int ItemTypePerformance = 2;
    /// <summary>功能（字典 DictValue=4）</summary>
    private const int ItemTypeFunction = 4;
    /// <summary>包装检验（对齐字典 SortOrder=7 / PACKAGING）</summary>
    private const int ItemTypePackaging = 7;
    /// <summary>安全检验（对齐字典 SortOrder=9 / SAFETY）</summary>
    private const int ItemTypeSafety = 9;
    private const int ModeCount = 1;
    private const int ModeMeasure = 2;
    private const string SchemeCodeMi = "SS-II-N-025-09";
    private const string SchemeCodeMa = "SS-II-N-010-09";
    private const string SchemeNameMiFallback = "II正常 AQL2.5 批量501～1200";
    private const string SchemeNameMaFallback = "II正常 AQL1.0 批量501～1200";
    private const string FormCode = "QF-IS-EL-001";
    private const string RetentionYears = "3年";
    private const string SignOffRoles = "IQC→QE→QA经理";

    /// <summary>
    /// 执行顺序（抽样方案种子之后）
    /// </summary>
    public int Order => 498;

    /// <summary>
    /// 初始化检验标准种子（七步制定法）
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="tenantCode">租户编码</param>
    /// <returns>插入与更新计数</returns>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(
        IServiceProvider serviceProvider,
        string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化检验标准业务种子（七步制定法）...");
        if (string.IsNullOrEmpty(tenantCode))
        {
            TaktLogger.Warning("租户编码为空，跳过检验标准种子");
            return (0, 0);
        }
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var database = configuration.RequireDatabase();
        var headerRepository = serviceProvider.GetRequiredService<ITaktCompanySeedRepository<TaktInspectionStandardHeader>>();
        var lineRepository = serviceProvider.GetRequiredService<ITaktCompanySeedRepository<TaktInspectionStandardLine>>();
        var schemeRepository = serviceProvider.GetRequiredService<ITaktCompanySeedRepository<TaktSamplingScheme>>();
        var companyRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCompany>>();
        var companies = await companyRepository.GetListAsync(
            c => c.TenantCode == tenantCode && c.CompanyStatus == 1);
        if (companies == null || companies.Count == 0)
        {
            TaktLogger.Warning("租户 {TenantCode} 未找到启用的公司，跳过检验标准种子", tenantCode);
            return (0, 0);
        }
        var orderedCompanies = TaktDatabaseOptions.OrderByConfiguredCodes(
            database.CompanyCodes,
            companies,
            c => c.CompanyCode);
        if (orderedCompanies.Count == 0)
        {
            TaktLogger.Warning("租户 {TenantCode} 未匹配 Database:CompanyCodes，跳过检验标准种子", tenantCode);
            return (0, 0);
        }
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
            var schemeMi = await schemeRepository.FirstAsync(x =>
                x.TenantCode == tenantCode
                && x.CompanyCode == company.CompanyCode
                && x.PlantCode == plantCode
                && x.SamplingSchemeCode == SchemeCodeMi);
            var schemeMa = await schemeRepository.FirstAsync(x =>
                x.TenantCode == tenantCode
                && x.CompanyCode == company.CompanyCode
                && x.PlantCode == plantCode
                && x.SamplingSchemeCode == SchemeCodeMa);
            var miCode = schemeMi?.SamplingSchemeCode ?? SchemeCodeMi;
            var miName = schemeMi?.SamplingSchemeName ?? SchemeNameMiFallback;
            var maCode = schemeMa?.SamplingSchemeCode ?? SchemeCodeMa;
            var maName = schemeMa?.SamplingSchemeName ?? SchemeNameMaFallback;
            // CR：AQL=0 → Ac=0/Re=1；MA：AQL≈1.0；MI：AQL≈2.5
            var acCr = "0";
            var reCr = "1";
            var acMa = schemeMa?.AcceptanceNumber.ToString() ?? "2";
            var reMa = schemeMa?.RejectionNumber.ToString() ?? "3";
            var acMi = schemeMi?.AcceptanceNumber.ToString() ?? "5";
            var reMi = schemeMi?.RejectionNumber.ToString() ?? "6";
            var samplingContext = new SamplingContext(
                miCode,
                miName,
                maCode,
                maName,
                schemeMi?.SamplingStandard ?? "GB/T 2828.1-2012",
                schemeMi?.InspectionLevel ?? 1,
                schemeMi?.InspectionStrictness ?? 0,
                schemeMi?.SamplingSchemeType ?? 2,
                schemeMi?.IsTransferRuleEnabled ?? 1,
                schemeMi?.TransferRuleConfig);
            foreach (var headerSeed in GetHeaderTemplates(samplingContext))
            {
                var (header, hi, hu) = await CreateOrUpdateHeaderAsync(
                    headerRepository,
                    tenantCode,
                    company.CompanyCode,
                    company.CultureCode,
                    plantCode,
                    headerSeed);
                insertCount += hi;
                updateCount += hu;
                var lineTemplates = GetLineTemplates(headerSeed.InspectionType, acCr, reCr, acMa, reMa, acMi, reMi);
                foreach (var lineSeed in lineTemplates)
                {
                    var (_, li, lu) = await CreateOrUpdateLineAsync(
                        lineRepository,
                        tenantCode,
                        company.CompanyCode,
                        company.CultureCode,
                        plantCode,
                        header.Id,
                        lineSeed);
                    insertCount += li;
                    updateCount += lu;
                }
            }
        }
        TaktLogger.Information(
            "检验标准业务种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条",
            insertCount,
            updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// 步骤1：明确对象与范围（IQC/IPQC/FQC）；步骤6：主表挂 MI 抽样方案，ExtField 补齐 CR/MA 与处置记录
    /// </summary>
    private static List<HeaderSeedItem> GetHeaderTemplates(SamplingContext sampling)
    {
        var remark = BuildSevenStepRemark(sampling);
        var ext = BuildSevenStepExtField(sampling);
        return
        [
            new HeaderSeedItem(
                "IS-IQC-EL-001",
                "电子物料来料检验标准（七步制定法）",
                InspectionTypeIqc,
                "ELECTRONIC",
                "电子物料",
                sampling.MiCode,
                sampling.MiName,
                "IQC范围:来料批次全检项目",
                StatusPublished,
                remark,
                ext),
            new HeaderSeedItem(
                "IS-IPQC-EL-001",
                "电子物料过程检验标准（七步制定法）",
                InspectionTypeIpqc,
                "ELECTRONIC",
                "电子物料",
                sampling.MiCode,
                sampling.MiName,
                "IPQC范围:制程关键站巡检",
                StatusPublished,
                remark,
                ext),
            new HeaderSeedItem(
                "IS-FQC-EL-001",
                "电子物料最终检验标准（七步制定法）",
                InspectionTypeFqc,
                "ELECTRONIC",
                "电子物料",
                sampling.MiCode,
                sampling.MiName,
                "FQC范围:出货前最终检验",
                StatusPublished,
                remark,
                ext),
        ];
    }

    /// <summary>
    /// 步骤2～5：外观/尺寸/功能/性能/安全/包装标识；数值公差限度样品图示；工具与规程；CR/MA/MI·Ac/Re
    /// </summary>
    private static List<LineSeedItem> GetLineTemplates(
        int inspectionType,
        string acCr,
        string reCr,
        string acMa,
        string reMa,
        string acMi,
        string reMi)
    {
        // IQC 全量六类；IPQC 侧重尺寸/功能/性能；FQC 侧重外观/安全/包装标识（仍覆盖六类核心）
        var all = new List<LineSeedItem>
        {
            // 外观 · MI · AQL 2.5~4.0
            new LineSeedItem(
                10, "IT-APPEAR-01", "外观（色差/划伤/污渍）", ItemTypeAppearance, "MI", ModeCount,
                "无可见划伤污渍变形;限度样品LS-AP-001;图示DWG-AP-01;ΔE≤1.5(相对色板)",
                "ΔE1.5", "ΔE0",
                "色差仪", "TP-AP-001;对照LS-AP-001",
                acMi, reMi, 1,
                "MI;AQL2.5;拒收贴隔离签Q-HOLD;可提特采SA"),
            // 尺寸 · MA · AQL 0.65~1.0
            new LineSeedItem(
                20, "IT-DIM-01", "关键外形尺寸", ItemTypeDimension, "MA", ModeMeasure,
                "名义值按图纸REV-C;公差±0.05mm;限度样品LS-DIM-001;图示DWG-DIM-02",
                "+0.05mm", "-0.05mm",
                "卡尺;投影仪", "TP-DIM-001;关键尺寸抽测",
                acMa, reMa, 1,
                "MA;AQL1.0;超差隔离;特采须QE批准"),
            // 功能 · CR · AQL=0
            new LineSeedItem(
                30, "IT-FUNC-01", "基本上电功能", ItemTypeFunction, "CR", ModeCount,
                "上电自检通过;按键/接口响应正常;限度样品LS-FN-001;图示DWG-FN-01",
                "PASS", "FAIL",
                "测试治具", "TP-FUNC-001;通电点检",
                acCr, reCr, 1,
                "CR;AQL0;Ac0/Re1;拒收即隔离;触发8D/CAR"),
            // 性能 · MA
            new LineSeedItem(
                40, "IT-PERF-01", "电气性能（电流/功耗）", ItemTypePerformance, "MA", ModeMeasure,
                "稳态电流≤120mA@5V;功耗≤0.6W;限度样品LS-PF-001;图示DWG-PF-01",
                "120mA", "0mA",
                "数字万用表;测试治具", "TP-PERF-001;稳态测量",
                acMa, reMa, 1,
                "MA;AQL1.0;超限隔离;可走特采"),
            // 安全 · CR · AQL=0
            new LineSeedItem(
                50, "IT-SAFE-01", "耐压/绝缘安全", ItemTypeSafety, "CR", ModeCount,
                "AC1500V/1min无击穿飞弧;绝缘≥100MΩ;限度样品LS-SF-001;图示DWG-SF-01",
                "PASS", "FAIL",
                "耐压仪", "TP-SAFE-001;耐压点检",
                acCr, reCr, 1,
                "CR;AQL0;不合格禁特采;强制8D/CAR"),
            // 包装标识 · MI
            new LineSeedItem(
                60, "IT-PKG-01", "包装与标识", ItemTypePackaging, "MI", ModeCount,
                "外箱完好;标签内容/条码可读;防潮标识齐全;限度样品LS-PK-001;图示DWG-PK-01",
                "齐全", "缺漏",
                "目视;条码枪", "TP-PKG-001;对照DWG-PK-01",
                acMi, reMi, 1,
                "MI;AQL2.5;缺标隔离;可特采补标"),
        };
        if (inspectionType == InspectionTypeIpqc)
        {
            // 过程检：尺寸/功能/性能为主，保留安全抽核与外观巡视
            return all.Where(x => x.LineNumber is 10 or 20 or 30 or 40 or 50).ToList();
        }
        if (inspectionType == InspectionTypeFqc)
        {
            // 终检：外观/功能/安全/包装全做，尺寸与性能抽核
            return all;
        }
        return all;
    }

    /// <summary>
    /// 步骤6～7 摘要写入 Remark（≤500）
    /// </summary>
    private static string BuildSevenStepRemark(SamplingContext sampling)
    {
        return
            "七步:1对象范围 2外观尺寸功能性能安全包装标识 3数值公差限度样品图示 4卡尺投影仪色差仪耐压仪规程号 " +
            "5CR(AQL0)/MA(AQL1.0)/MI(AQL2.5) " +
            $"6依据{sampling.Standard};水平II;类型计数调整;严格度正常;转移{(sampling.TransferEnabled == 1 ? "开" : "关")};" +
            $"MI方案{sampling.MiCode}/MA方案{sampling.MaCode}/CR Ac0Re1 " +
            $"7接收拒收;隔离Q-HOLD;特采SA;8D/CAR(CR必触发);表单{FormCode};批号=来料/工单批;保存{RetentionYears};签核{SignOffRoles}";
    }

    /// <summary>
    /// 步骤6～7 结构化写入 ExtField（JSON）
    /// </summary>
    private static string BuildSevenStepExtField(SamplingContext sampling)
    {
        var transfer = string.IsNullOrWhiteSpace(sampling.TransferRule)
            ? "正常↔加严↔放宽按GB/T2828.1转移规则"
            : sampling.TransferRule.Replace("\"", "'");
        return
            "{" +
            "\"sevenStep\":\"1-scope;2-items;3-criteria;4-method;5-defectAql;6-sampling;7-disposition\"," +
            $"\"standardNo\":\"{sampling.Standard}\"," +
            "\"inspectionLevel\":\"II\"," +
            $"\"inspectionLevelCode\":{sampling.InspectionLevel}," +
            $"\"samplingType\":{sampling.SchemeType}," +
            $"\"strictness\":{sampling.Strictness}," +
            $"\"transferEnabled\":{sampling.TransferEnabled}," +
            $"\"transferRule\":\"{transfer}\"," +
            "\"aql\":{\"CR\":0,\"MA\":1.0,\"MI\":2.5}," +
            $"\"schemes\":{{\"CR\":\"Ac0/Re1\",\"MA\":\"{sampling.MaCode}\",\"MI\":\"{sampling.MiCode}\"}}," +
            "\"disposition\":{" +
            "\"acceptReject\":\"按行Ac/Re判定\"," +
            "\"quarantineLabel\":\"Q-HOLD\"," +
            "\"specialAccept\":\"SA流程;CR禁止特采\"," +
            "\"eightDCar\":\"CR必触发8D/CAR;MA连续2批不合格触发\"" +
            "}," +
            $"\"record\":{{\"formCode\":\"{FormCode}\",\"lotField\":\"prodBatch/inboundBatch\",\"retention\":\"{RetentionYears}\",\"signOff\":\"{SignOffRoles}\"}}" +
            "}";
    }

    private static async Task<(TaktInspectionStandardHeader Entity, int InsertCount, int UpdateCount)> CreateOrUpdateHeaderAsync(
        ITaktCompanySeedRepository<TaktInspectionStandardHeader> repository,
        string tenantCode,
        string companyCode,
        string cultureCode,
        string plantCode,
        HeaderSeedItem seed)
    {
        var entity = await repository.FirstAsync(x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.PlantCode == plantCode
            && x.StandardCode == seed.Code);
        if (entity == null)
        {
            entity = new TaktInspectionStandardHeader
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                CultureCode = cultureCode,
                PlantCode = plantCode,
                StandardCode = seed.Code,
                StandardName = seed.Name,
                InspectionType = seed.InspectionType,
                MaterialCategoryCode = seed.MaterialCategoryCode,
                MaterialCategoryName = seed.MaterialCategoryName,
                SamplingSchemeCode = seed.SamplingSchemeCode,
                SamplingSchemeName = seed.SamplingSchemeName,
                StandardDescription = seed.Description,
                StandardStatus = seed.Status,
                Remark = seed.Remark,
                ExtField = seed.ExtField
            };
            entity = await repository.CreateAsync(entity);
            return (entity, 1, 0);
        }
        var needUpdate = false;
        if (entity.StandardName != seed.Name) { entity.StandardName = seed.Name; needUpdate = true; }
        if (entity.InspectionType != seed.InspectionType) { entity.InspectionType = seed.InspectionType; needUpdate = true; }
        if (entity.MaterialCategoryCode != seed.MaterialCategoryCode) { entity.MaterialCategoryCode = seed.MaterialCategoryCode; needUpdate = true; }
        if (entity.MaterialCategoryName != seed.MaterialCategoryName) { entity.MaterialCategoryName = seed.MaterialCategoryName; needUpdate = true; }
        if (entity.SamplingSchemeCode != seed.SamplingSchemeCode) { entity.SamplingSchemeCode = seed.SamplingSchemeCode; needUpdate = true; }
        if (entity.SamplingSchemeName != seed.SamplingSchemeName) { entity.SamplingSchemeName = seed.SamplingSchemeName; needUpdate = true; }
        if (entity.StandardDescription != seed.Description) { entity.StandardDescription = seed.Description; needUpdate = true; }
        if (entity.StandardStatus != seed.Status) { entity.StandardStatus = seed.Status; needUpdate = true; }
        if (entity.Remark != seed.Remark) { entity.Remark = seed.Remark; needUpdate = true; }
        if (entity.ExtField != seed.ExtField) { entity.ExtField = seed.ExtField; needUpdate = true; }
        if (needUpdate)
        {
            await repository.UpdateAsync(entity);
            return (entity, 0, 1);
        }
        return (entity, 0, 0);
    }

    private static async Task<(TaktInspectionStandardLine Entity, int InsertCount, int UpdateCount)> CreateOrUpdateLineAsync(
        ITaktCompanySeedRepository<TaktInspectionStandardLine> repository,
        string tenantCode,
        string companyCode,
        string cultureCode,
        string plantCode,
        long headerId,
        LineSeedItem seed)
    {
        var entity = await repository.FirstAsync(x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.InspectionStandardHeaderId == headerId
            && x.LineNumber == seed.LineNumber
            && x.ItemCode == seed.ItemCode
            && x.ItemType == seed.ItemType);
        if (entity == null)
        {
            entity = new TaktInspectionStandardLine
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                CultureCode = cultureCode,
                PlantCode = plantCode,
                InspectionStandardHeaderId = headerId,
                LineNumber = seed.LineNumber,
                ItemCode = seed.ItemCode,
                ItemName = seed.ItemName,
                ItemType = seed.ItemType,
                DefectLevel = seed.DefectLevel,
                InspectionMode = seed.InspectionMode,
                StandardValue = seed.StandardValue,
                UpperLimit = seed.UpperLimit,
                LowerLimit = seed.LowerLimit,
                InspectionTool = seed.Tool,
                InspectionMethodDescription = seed.MethodDescription,
                AcceptanceCriteria = seed.Ac,
                RejectionCriteria = seed.Re,
                IsQualifiedBasis = seed.IsQualifiedBasis,
                IsObsolete = 0,
                Remark = seed.Remark
            };
            entity = await repository.CreateAsync(entity);
            return (entity, 1, 0);
        }
        var needUpdate = false;
        if (entity.ItemName != seed.ItemName) { entity.ItemName = seed.ItemName; needUpdate = true; }
        if (entity.DefectLevel != seed.DefectLevel) { entity.DefectLevel = seed.DefectLevel; needUpdate = true; }
        if (entity.InspectionMode != seed.InspectionMode) { entity.InspectionMode = seed.InspectionMode; needUpdate = true; }
        if (entity.StandardValue != seed.StandardValue) { entity.StandardValue = seed.StandardValue; needUpdate = true; }
        if (entity.UpperLimit != seed.UpperLimit) { entity.UpperLimit = seed.UpperLimit; needUpdate = true; }
        if (entity.LowerLimit != seed.LowerLimit) { entity.LowerLimit = seed.LowerLimit; needUpdate = true; }
        if (entity.InspectionTool != seed.Tool) { entity.InspectionTool = seed.Tool; needUpdate = true; }
        if (entity.InspectionMethodDescription != seed.MethodDescription) { entity.InspectionMethodDescription = seed.MethodDescription; needUpdate = true; }
        if (entity.AcceptanceCriteria != seed.Ac) { entity.AcceptanceCriteria = seed.Ac; needUpdate = true; }
        if (entity.RejectionCriteria != seed.Re) { entity.RejectionCriteria = seed.Re; needUpdate = true; }
        if (entity.IsQualifiedBasis != seed.IsQualifiedBasis) { entity.IsQualifiedBasis = seed.IsQualifiedBasis; needUpdate = true; }
        if (entity.IsObsolete != 0) { entity.IsObsolete = 0; needUpdate = true; }
        if (entity.Remark != seed.Remark) { entity.Remark = seed.Remark; needUpdate = true; }
        if (needUpdate)
        {
            await repository.UpdateAsync(entity);
            return (entity, 0, 1);
        }
        return (entity, 0, 0);
    }

    private sealed record SamplingContext(
        string MiCode,
        string MiName,
        string MaCode,
        string MaName,
        string Standard,
        int InspectionLevel,
        int Strictness,
        int SchemeType,
        int TransferEnabled,
        string? TransferRule);

    private sealed record HeaderSeedItem(
        string Code,
        string Name,
        int InspectionType,
        string MaterialCategoryCode,
        string MaterialCategoryName,
        string SamplingSchemeCode,
        string SamplingSchemeName,
        string Description,
        int Status,
        string Remark,
        string ExtField);

    private sealed record LineSeedItem(
        int LineNumber,
        string ItemCode,
        string ItemName,
        int ItemType,
        string DefectLevel,
        int InspectionMode,
        string StandardValue,
        string UpperLimit,
        string LowerLimit,
        string Tool,
        string MethodDescription,
        string Ac,
        string Re,
        int IsQualifiedBasis,
        string Remark);
}
