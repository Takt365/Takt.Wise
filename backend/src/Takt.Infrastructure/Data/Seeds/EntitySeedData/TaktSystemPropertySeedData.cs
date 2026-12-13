// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.EntitySeedData
// 文件名称：TaktSystemPropertySeedData.cs
// 创建时间：2026-12-09
// 创建人：Takt365(Cursor AI)
// 功能描述：应用文案系统属性种子（common.page.app.*；属性值为 zh-CN/zh-HK/en-US/ja-JP JSON）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;
using Takt.Shared.Options;

namespace Takt.Infrastructure.Data.Seeds.EntitySeedData;

/// <summary>
/// 应用文案系统属性种子。初始化始终写入；已存在的属性值不覆盖，便于在系统属性中维护。
/// </summary>
public class TaktSystemPropertySeedData : ITaktSeedDataCoordinator
{
    /// <summary>
    /// 执行顺序（公司主档之后）
    /// </summary>
    public int Order => 8;

    /// <summary>
    /// 按各公司写入应用文案
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="tenantCode">租户编码（由协调器传入）</param>
    /// <returns>插入和更新的记录数</returns>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(IServiceProvider serviceProvider, string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化应用文案系统属性种子...");
        if (string.IsNullOrEmpty(tenantCode))
        {
            TaktLogger.Warning("租户编码为空，跳过应用文案系统属性种子");
            return (0, 0);
        }
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var database = configuration.RequireDatabase();
        var repository = serviceProvider.GetRequiredService<ITaktCompanySeedRepository<TaktSystemProperty>>();
        var companyRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCompany>>();
        var companies = await companyRepository.GetListAsync(c => c.TenantCode == tenantCode && c.CompanyStatus == 1);
        if (companies == null || companies.Count == 0)
        {
            TaktLogger.Warning("租户 {TenantCode} 未找到启用的公司，跳过应用文案系统属性种子", tenantCode);
            return (0, 0);
        }
        var orderedCompanies = TaktDatabaseOptions.OrderByConfiguredCodes(database.CompanyCodes, companies, c => c.CompanyCode);
        if (orderedCompanies.Count == 0)
        {
            TaktLogger.Warning("租户 {TenantCode} 未找到 Database:CompanyCodes 对应的公司，跳过应用文案系统属性种子", tenantCode);
            return (0, 0);
        }
        var insertCount = 0;
        var updateCount = 0;
        foreach (var company in orderedCompanies)
        {
            var plantCode = database.GetPlantCodeForCompanyCode(company.CompanyCode);
            var cultureCode = string.IsNullOrWhiteSpace(company.CultureCode)
                ? database.GetCultureCodeForCompanyCode(company.CompanyCode)
                : company.CultureCode;
            foreach (var item in AppProperties)
            {
                var (_, inserted, updated) = await CreateIfMissingAsync(
                    repository,
                    tenantCode,
                    company.CompanyCode,
                    plantCode,
                    cultureCode,
                    item);
                insertCount += inserted;
                updateCount += updated;
            }
        }
        TaktLogger.Information("应用文案系统属性种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// 不存在则插入。已存在时保留属性值，只补齐内置标记与名称。
    /// </summary>
    private static async Task<(TaktSystemProperty Entity, int InsertCount, int UpdateCount)> CreateIfMissingAsync(
        ITaktCompanySeedRepository<TaktSystemProperty> repository,
        string tenantCode,
        string companyCode,
        string plantCode,
        string cultureCode,
        AppPropertySeed item)
    {
        var entity = await repository.FirstAsync(x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.SystemPropertyKey == item.Key);
        if (entity == null)
        {
            entity = new TaktSystemProperty
            {
                TenantCode = tenantCode,
                CompanyCode = companyCode,
                PlantCode = plantCode,
                CultureCode = cultureCode,
                SystemPropertyKey = item.Key,
                SystemPropertyValue = item.ValueJson,
                SystemPropertyName = item.Name,
                SystemPropertyDescription = item.Description,
                SystemPropertyGroup = "frontend",
                ValueType = "input",
                IsBuiltIn = 1,
                IsReadonly = 0,
                IsEncrypted = 0,
                SortOrder = item.SortOrder,
                SystemPropertyStatus = 1,
                Remark = "应用文案；属性值为多语言 JSON",
            };
            entity = await repository.CreateAsync(entity);
            return (entity, 1, 0);
        }
        var changed = false;
        if (entity.IsBuiltIn != 1)
        {
            entity.IsBuiltIn = 1;
            changed = true;
        }
        if (string.IsNullOrWhiteSpace(entity.SystemPropertyName))
        {
            entity.SystemPropertyName = item.Name;
            changed = true;
        }
        if (!changed)
        {
            return (entity, 0, 0);
        }
        await repository.UpdateAsync(entity);
        return (entity, 0, 1);
    }

    /// <summary>
    /// 与前端 locales/common 的 page.app 对齐。属性值键顺序：zh-CN、zh-HK、en-US、ja-JP。
    /// </summary>
    private static readonly AppPropertySeed[] AppProperties =
    [
        new(
            "common.page.app.title",
            "应用标题",
            "浏览器标题与登录品牌名",
            1,
            "{\"zh-CN\":\"节拍智控\",\"zh-HK\":\"節拍智控\",\"en-US\":\"TaktWise\",\"ja-JP\":\"TaktWise\"}"),
        new(
            "common.page.app.name",
            "应用名称",
            "关于页产品全称",
            2,
            "{\"zh-CN\":\"节拍智控·TaktWise\",\"zh-HK\":\"節拍智控·TaktWise\",\"en-US\":\"TaktWise\",\"ja-JP\":\"TaktWise\"}"),
        new(
            "common.page.app.productcode",
            "产品编码",
            "登录品牌区产品编码",
            3,
            "{\"zh-CN\":\"mes-v0.1.0-local-ent\",\"zh-HK\":\"mes-v0.1.0-local-ent\",\"en-US\":\"mes-v0.1.0-local-ent\",\"ja-JP\":\"mes-v0.1.0-local-ent\"}"),
        new(
            "common.page.app.slogan",
            "应用口号",
            "登录展示区口号",
            4,
            "{\"zh-CN\":\"让产线，踩准客户的节拍。\",\"zh-HK\":\"讓產線，踩準客戶的節拍。\",\"en-US\":\"Keep your line in step with customer demand.\",\"ja-JP\":\"お客様のテンポに、ラインを合わせる。\"}"),
        new(
            "common.page.app.tagline",
            "应用标语",
            "登录展示区标语",
            5,
            "{\"zh-CN\":\"算节拍 · 调平衡 · 稳产线\",\"zh-HK\":\"算節拍 · 調平衡 · 穩產線\",\"en-US\":\"Calculate Takt · Tune Balance · Steady the Line\",\"ja-JP\":\"タクトを計算 · バランスを調整 · ラインを安定\"}"),
    ];

    /// <summary>
    /// 一条应用文案种子
    /// </summary>
    /// <param name="Key">属性键</param>
    /// <param name="Name">属性名称</param>
    /// <param name="Description">属性描述</param>
    /// <param name="SortOrder">排序号</param>
    /// <param name="ValueJson">多语言 JSON</param>
    private sealed record AppPropertySeed(string Key, string Name, string Description, int SortOrder, string ValueJson);
}
