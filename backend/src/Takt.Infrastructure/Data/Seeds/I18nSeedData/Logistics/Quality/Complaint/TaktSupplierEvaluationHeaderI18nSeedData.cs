// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktSupplierEvaluationHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSupplierEvaluationHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint;

/// <summary>
/// TaktSupplierEvaluationHeader 实体国际化翻译种子（键前缀 entity.supplierevaluationheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSupplierEvaluationHeaderI18nSeedData : ITaktSeedDataCoordinator
{
    /// <summary>
    /// 执行顺序（实体翻译种子，位于部门翻译之后）
    /// </summary>
    public int Order => 52;

    /// <summary>
    /// 初始化实体字段翻译种子
    /// </summary>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(IServiceProvider serviceProvider, string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化 TaktSupplierEvaluationHeader 实体国际化翻译种子...");

        if (string.IsNullOrEmpty(tenantCode))
        {
            TaktLogger.Warning("租户编码为空，跳过实体国际化翻译种子初始化");
            return (0, 0);
        }

        var repository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureLine>>();
        var cultureHeaderRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureHeader>>();
        var cultureHeaderIdByCode = (await cultureHeaderRepository.GetListAsync(c => c.TenantCode == tenantCode))
            .ToDictionary(c => c.CultureCode, c => c.Id);
        int insertCount = 0;
        int updateCount = 0;

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 supplierevaluationheader 实体翻译...", tenantCode);

        foreach (var item in GetSupplierEvaluationHeaderTranslations())
        {
            if (!cultureHeaderIdByCode.TryGetValue(item.CultureCode, out var cultureHeaderId))
            {
                TaktLogger.Warning("未找到区域文化 {CultureCode}，跳过翻译 {I18nKey}", item.CultureCode, item.I18nKey);
                continue;
            }

            var (cultureLine, i, u) = await CreateOrUpdateCultureLineAsync(
                repository,
                tenantCode,
                cultureHeaderId,
                item);
            insertCount += i;
            updateCount += u;
        }

        TaktLogger.Information("TaktSupplierEvaluationHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSupplierEvaluationHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.supplierevaluationheader._self / entity.supplierevaluationheader.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSupplierEvaluationHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.supplierevaluationheader._self
            new CultureLineSeedItem("entity.supplierevaluationheader._self", "en-US", "Supplier Evaluation Header Information_us", "实体名称"),
            // entity.supplierevaluationheader._self
            new CultureLineSeedItem("entity.supplierevaluationheader._self", "ja-JP", "供应商评价考核主表信息_jp", "实体名称"),
            // entity.supplierevaluationheader._self
            new CultureLineSeedItem("entity.supplierevaluationheader._self", "zh-CN", "供应商评价考核主表信息", "实体名称"),
            // entity.supplierevaluationheader._self
            new CultureLineSeedItem("entity.supplierevaluationheader._self", "zh-HK", "供应商评价考核主表信息_hk", "实体名称"),

            // entity.supplierevaluationheader.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierevaluationcode", "en-US", "评价表编码_us", "评价表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 评价表编码规则生成并展示，非手输；单据类型菜单：供应商评价考核）"),
            // entity.supplierevaluationheader.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierevaluationcode", "ja-JP", "评价表编码_jp", "评价表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 评价表编码规则生成并展示，非手输；单据类型菜单：供应商评价考核）"),
            // entity.supplierevaluationheader.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierevaluationcode", "zh-CN", "评价表编码", "评价表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 评价表编码规则生成并展示，非手输；单据类型菜单：供应商评价考核）"),
            // entity.supplierevaluationheader.supplierevaluationcode
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierevaluationcode", "zh-HK", "评价表编码_hk", "评价表编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 评价表编码规则生成并展示，非手输；单据类型菜单：供应商评价考核）"),

            // entity.supplierevaluationheader.supplierid
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierid", "en-US", "供应商ID_us", "供应商 ID（选项 TaktSuppliers/options；DictValue=Id）"),
            // entity.supplierevaluationheader.supplierid
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierid", "ja-JP", "供应商ID_jp", "供应商 ID（选项 TaktSuppliers/options；DictValue=Id）"),
            // entity.supplierevaluationheader.supplierid
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierid", "zh-CN", "供应商ID", "供应商 ID（选项 TaktSuppliers/options；DictValue=Id）"),
            // entity.supplierevaluationheader.supplierid
            new CultureLineSeedItem("entity.supplierevaluationheader.supplierid", "zh-HK", "供应商ID_hk", "供应商 ID（选项 TaktSuppliers/options；DictValue=Id）"),

            // entity.supplierevaluationheader.suppliername1
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliername1", "en-US", "供应商名称1_us", "供应商名称"),
            // entity.supplierevaluationheader.suppliername1
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliername1", "ja-JP", "供应商名称1_jp", "供应商名称"),
            // entity.supplierevaluationheader.suppliername1
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliername1", "zh-CN", "供应商名称1", "供应商名称"),
            // entity.supplierevaluationheader.suppliername1
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliername1", "zh-HK", "供应商名称1_hk", "供应商名称"),

            // entity.supplierevaluationheader.suppliercode
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliercode", "en-US", "供应商编码_us", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.supplierevaluationheader.suppliercode
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliercode", "ja-JP", "供应商编码_jp", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.supplierevaluationheader.suppliercode
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliercode", "zh-CN", "供应商编码", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),
            // entity.supplierevaluationheader.suppliercode
            new CultureLineSeedItem("entity.supplierevaluationheader.suppliercode", "zh-HK", "供应商编码_hk", "供应商编码（选项 TaktSuppliers/options；DictValue=SupplierCode）"),

            // entity.supplierevaluationheader.evaluationdate
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdate", "en-US", "评价日期_us", "评价日期"),
            // entity.supplierevaluationheader.evaluationdate
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdate", "ja-JP", "评价日期_jp", "评价日期"),
            // entity.supplierevaluationheader.evaluationdate
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdate", "zh-CN", "评价日期", "评价日期"),
            // entity.supplierevaluationheader.evaluationdate
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdate", "zh-HK", "评价日期_hk", "评价日期"),

            // entity.supplierevaluationheader.evaluationperiod
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationperiod", "en-US", "评价周期_us", "评价周期（字典 logistics_quality_period）"),
            // entity.supplierevaluationheader.evaluationperiod
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationperiod", "ja-JP", "评价周期_jp", "评价周期（字典 logistics_quality_period）"),
            // entity.supplierevaluationheader.evaluationperiod
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationperiod", "zh-CN", "评价周期", "评价周期（字典 logistics_quality_period）"),
            // entity.supplierevaluationheader.evaluationperiod
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationperiod", "zh-HK", "评价周期_hk", "评价周期（字典 logistics_quality_period）"),

            // entity.supplierevaluationheader.evaluationtype
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationtype", "en-US", "评价类型_us", "评价类型（0=常规评价，1=准入评价，2=年度评审，3=专项评价）"),
            // entity.supplierevaluationheader.evaluationtype
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationtype", "ja-JP", "评价类型_jp", "评价类型（0=常规评价，1=准入评价，2=年度评审，3=专项评价）"),
            // entity.supplierevaluationheader.evaluationtype
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationtype", "zh-CN", "评价类型", "评价类型（0=常规评价，1=准入评价，2=年度评审，3=专项评价）"),
            // entity.supplierevaluationheader.evaluationtype
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationtype", "zh-HK", "评价类型_hk", "评价类型（0=常规评价，1=准入评价，2=年度评审，3=专项评价）"),

            // entity.supplierevaluationheader.evaluatorbygroupcode
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupcode", "en-US", "评价组编码_us", "评价组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=4；DictValue=ComplaintGroupCode）"),
            // entity.supplierevaluationheader.evaluatorbygroupcode
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupcode", "ja-JP", "评价组编码_jp", "评价组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=4；DictValue=ComplaintGroupCode）"),
            // entity.supplierevaluationheader.evaluatorbygroupcode
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupcode", "zh-CN", "评价组编码", "评价组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=4；DictValue=ComplaintGroupCode）"),
            // entity.supplierevaluationheader.evaluatorbygroupcode
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupcode", "zh-HK", "评价组编码_hk", "评价组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=4；DictValue=ComplaintGroupCode）"),

            // entity.supplierevaluationheader.evaluatorbygroupname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupname", "en-US", "评价组名称_us", "评价组名称（冗余：按 EvaluatorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.supplierevaluationheader.evaluatorbygroupname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupname", "ja-JP", "评价组名称_jp", "评价组名称（冗余：按 EvaluatorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.supplierevaluationheader.evaluatorbygroupname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupname", "zh-CN", "评价组名称", "评价组名称（冗余：按 EvaluatorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.supplierevaluationheader.evaluatorbygroupname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluatorbygroupname", "zh-HK", "评价组名称_hk", "评价组名称（冗余：按 EvaluatorByGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),

            // entity.supplierevaluationheader.evaluationdeptid
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptid", "en-US", "评价部门ID_us", "评价部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.supplierevaluationheader.evaluationdeptid
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptid", "ja-JP", "评价部门ID_jp", "评价部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.supplierevaluationheader.evaluationdeptid
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptid", "zh-CN", "评价部门ID", "评价部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.supplierevaluationheader.evaluationdeptid
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptid", "zh-HK", "评价部门ID_hk", "评价部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.supplierevaluationheader.evaluationdeptname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptname", "en-US", "评价部门名称_us", "评价部门名称（冗余：按 EvaluationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.supplierevaluationheader.evaluationdeptname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptname", "ja-JP", "评价部门名称_jp", "评价部门名称（冗余：按 EvaluationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.supplierevaluationheader.evaluationdeptname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptname", "zh-CN", "评价部门名称", "评价部门名称（冗余：按 EvaluationDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.supplierevaluationheader.evaluationdeptname
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationdeptname", "zh-HK", "评价部门名称_hk", "评价部门名称（冗余：按 EvaluationDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.supplierevaluationheader.overallrating
            new CultureLineSeedItem("entity.supplierevaluationheader.overallrating", "en-US", "总体评级_us", "总体评级（字典 logistics_quality_supplier_rating）"),
            // entity.supplierevaluationheader.overallrating
            new CultureLineSeedItem("entity.supplierevaluationheader.overallrating", "ja-JP", "总体评级_jp", "总体评级（字典 logistics_quality_supplier_rating）"),
            // entity.supplierevaluationheader.overallrating
            new CultureLineSeedItem("entity.supplierevaluationheader.overallrating", "zh-CN", "总体评级", "总体评级（字典 logistics_quality_supplier_rating）"),
            // entity.supplierevaluationheader.overallrating
            new CultureLineSeedItem("entity.supplierevaluationheader.overallrating", "zh-HK", "总体评级_hk", "总体评级（字典 logistics_quality_supplier_rating）"),

            // entity.supplierevaluationheader.totalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.totalscore", "en-US", "综合评分_us", "综合评分（0-100分）"),
            // entity.supplierevaluationheader.totalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.totalscore", "ja-JP", "综合评分_jp", "综合评分（0-100分）"),
            // entity.supplierevaluationheader.totalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.totalscore", "zh-CN", "综合评分", "综合评分（0-100分）"),
            // entity.supplierevaluationheader.totalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.totalscore", "zh-HK", "综合评分_hk", "综合评分（0-100分）"),

            // entity.supplierevaluationheader.qualityscore
            new CultureLineSeedItem("entity.supplierevaluationheader.qualityscore", "en-US", "质量评分_us", "质量评分（0-100分）"),
            // entity.supplierevaluationheader.qualityscore
            new CultureLineSeedItem("entity.supplierevaluationheader.qualityscore", "ja-JP", "质量评分_jp", "质量评分（0-100分）"),
            // entity.supplierevaluationheader.qualityscore
            new CultureLineSeedItem("entity.supplierevaluationheader.qualityscore", "zh-CN", "质量评分", "质量评分（0-100分）"),
            // entity.supplierevaluationheader.qualityscore
            new CultureLineSeedItem("entity.supplierevaluationheader.qualityscore", "zh-HK", "质量评分_hk", "质量评分（0-100分）"),

            // entity.supplierevaluationheader.deliveryscore
            new CultureLineSeedItem("entity.supplierevaluationheader.deliveryscore", "en-US", "交付评分_us", "交付评分（0-100分）"),
            // entity.supplierevaluationheader.deliveryscore
            new CultureLineSeedItem("entity.supplierevaluationheader.deliveryscore", "ja-JP", "交付评分_jp", "交付评分（0-100分）"),
            // entity.supplierevaluationheader.deliveryscore
            new CultureLineSeedItem("entity.supplierevaluationheader.deliveryscore", "zh-CN", "交付评分", "交付评分（0-100分）"),
            // entity.supplierevaluationheader.deliveryscore
            new CultureLineSeedItem("entity.supplierevaluationheader.deliveryscore", "zh-HK", "交付评分_hk", "交付评分（0-100分）"),

            // entity.supplierevaluationheader.pricescore
            new CultureLineSeedItem("entity.supplierevaluationheader.pricescore", "en-US", "价格评分_us", "价格评分（0-100分）"),
            // entity.supplierevaluationheader.pricescore
            new CultureLineSeedItem("entity.supplierevaluationheader.pricescore", "ja-JP", "价格评分_jp", "价格评分（0-100分）"),
            // entity.supplierevaluationheader.pricescore
            new CultureLineSeedItem("entity.supplierevaluationheader.pricescore", "zh-CN", "价格评分", "价格评分（0-100分）"),
            // entity.supplierevaluationheader.pricescore
            new CultureLineSeedItem("entity.supplierevaluationheader.pricescore", "zh-HK", "价格评分_hk", "价格评分（0-100分）"),

            // entity.supplierevaluationheader.servicescore
            new CultureLineSeedItem("entity.supplierevaluationheader.servicescore", "en-US", "服务评分_us", "服务评分（0-100分）"),
            // entity.supplierevaluationheader.servicescore
            new CultureLineSeedItem("entity.supplierevaluationheader.servicescore", "ja-JP", "服务评分_jp", "服务评分（0-100分）"),
            // entity.supplierevaluationheader.servicescore
            new CultureLineSeedItem("entity.supplierevaluationheader.servicescore", "zh-CN", "服务评分", "服务评分（0-100分）"),
            // entity.supplierevaluationheader.servicescore
            new CultureLineSeedItem("entity.supplierevaluationheader.servicescore", "zh-HK", "服务评分_hk", "服务评分（0-100分）"),

            // entity.supplierevaluationheader.technicalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.technicalscore", "en-US", "技术能力评分_us", "技术能力评分（0-100分）"),
            // entity.supplierevaluationheader.technicalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.technicalscore", "ja-JP", "技术能力评分_jp", "技术能力评分（0-100分）"),
            // entity.supplierevaluationheader.technicalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.technicalscore", "zh-CN", "技术能力评分", "技术能力评分（0-100分）"),
            // entity.supplierevaluationheader.technicalscore
            new CultureLineSeedItem("entity.supplierevaluationheader.technicalscore", "zh-HK", "技术能力评分_hk", "技术能力评分（0-100分）"),

            // entity.supplierevaluationheader.mainstrengths
            new CultureLineSeedItem("entity.supplierevaluationheader.mainstrengths", "en-US", "主要优点_us", "主要优点"),
            // entity.supplierevaluationheader.mainstrengths
            new CultureLineSeedItem("entity.supplierevaluationheader.mainstrengths", "ja-JP", "主要优点_jp", "主要优点"),
            // entity.supplierevaluationheader.mainstrengths
            new CultureLineSeedItem("entity.supplierevaluationheader.mainstrengths", "zh-CN", "主要优点", "主要优点"),
            // entity.supplierevaluationheader.mainstrengths
            new CultureLineSeedItem("entity.supplierevaluationheader.mainstrengths", "zh-HK", "主要优点_hk", "主要优点"),

            // entity.supplierevaluationheader.mainissues
            new CultureLineSeedItem("entity.supplierevaluationheader.mainissues", "en-US", "主要问题_us", "主要问题/不足"),
            // entity.supplierevaluationheader.mainissues
            new CultureLineSeedItem("entity.supplierevaluationheader.mainissues", "ja-JP", "主要问题_jp", "主要问题/不足"),
            // entity.supplierevaluationheader.mainissues
            new CultureLineSeedItem("entity.supplierevaluationheader.mainissues", "zh-CN", "主要问题", "主要问题/不足"),
            // entity.supplierevaluationheader.mainissues
            new CultureLineSeedItem("entity.supplierevaluationheader.mainissues", "zh-HK", "主要问题_hk", "主要问题/不足"),

            // entity.supplierevaluationheader.improvementrequirements
            new CultureLineSeedItem("entity.supplierevaluationheader.improvementrequirements", "en-US", "改进要求_us", "改进要求/建议"),
            // entity.supplierevaluationheader.improvementrequirements
            new CultureLineSeedItem("entity.supplierevaluationheader.improvementrequirements", "ja-JP", "改进要求_jp", "改进要求/建议"),
            // entity.supplierevaluationheader.improvementrequirements
            new CultureLineSeedItem("entity.supplierevaluationheader.improvementrequirements", "zh-CN", "改进要求", "改进要求/建议"),
            // entity.supplierevaluationheader.improvementrequirements
            new CultureLineSeedItem("entity.supplierevaluationheader.improvementrequirements", "zh-HK", "改进要求_hk", "改进要求/建议"),

            // entity.supplierevaluationheader.evaluationconclusion
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationconclusion", "en-US", "考核结论_us", "考核结论（字典 logistics_quality_evaluation_conclusion）"),
            // entity.supplierevaluationheader.evaluationconclusion
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationconclusion", "ja-JP", "考核结论_jp", "考核结论（字典 logistics_quality_evaluation_conclusion）"),
            // entity.supplierevaluationheader.evaluationconclusion
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationconclusion", "zh-CN", "考核结论", "考核结论（字典 logistics_quality_evaluation_conclusion）"),
            // entity.supplierevaluationheader.evaluationconclusion
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationconclusion", "zh-HK", "考核结论_hk", "考核结论（字典 logistics_quality_evaluation_conclusion）"),

            // entity.supplierevaluationheader.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationdeadline", "en-US", "整改期限_us", "整改期限（要求完成日期）"),
            // entity.supplierevaluationheader.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationdeadline", "ja-JP", "整改期限_jp", "整改期限（要求完成日期）"),
            // entity.supplierevaluationheader.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationdeadline", "zh-CN", "整改期限", "整改期限（要求完成日期）"),
            // entity.supplierevaluationheader.rectificationdeadline
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationdeadline", "zh-HK", "整改期限_hk", "整改期限（要求完成日期）"),

            // entity.supplierevaluationheader.attachments
            new CultureLineSeedItem("entity.supplierevaluationheader.attachments", "en-US", "附件JSON_us", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.supplierevaluationheader.attachments
            new CultureLineSeedItem("entity.supplierevaluationheader.attachments", "ja-JP", "附件JSON_jp", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.supplierevaluationheader.attachments
            new CultureLineSeedItem("entity.supplierevaluationheader.attachments", "zh-CN", "附件JSON", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.supplierevaluationheader.attachments
            new CultureLineSeedItem("entity.supplierevaluationheader.attachments", "zh-HK", "附件JSON_hk", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),

            // entity.supplierevaluationheader.evaluationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationstatus", "en-US", "评价状态_us", "评价状态（字典 logistics_quality_evaluation_status）"),
            // entity.supplierevaluationheader.evaluationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationstatus", "ja-JP", "评价状态_jp", "评价状态（字典 logistics_quality_evaluation_status）"),
            // entity.supplierevaluationheader.evaluationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationstatus", "zh-CN", "评价状态", "评价状态（字典 logistics_quality_evaluation_status）"),
            // entity.supplierevaluationheader.evaluationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.evaluationstatus", "zh-HK", "评价状态_hk", "评价状态（字典 logistics_quality_evaluation_status）"),

            // entity.supplierevaluationheader.sortorder
            new CultureLineSeedItem("entity.supplierevaluationheader.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.supplierevaluationheader.sortorder
            new CultureLineSeedItem("entity.supplierevaluationheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.supplierevaluationheader.sortorder
            new CultureLineSeedItem("entity.supplierevaluationheader.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.supplierevaluationheader.sortorder
            new CultureLineSeedItem("entity.supplierevaluationheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.supplierevaluationheader.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationstatus", "en-US", "整改跟进状态_us", "整改跟进状态（字典 logistics_quality_rectification_status）"),
            // entity.supplierevaluationheader.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationstatus", "ja-JP", "整改跟进状态_jp", "整改跟进状态（字典 logistics_quality_rectification_status）"),
            // entity.supplierevaluationheader.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationstatus", "zh-CN", "整改跟进状态", "整改跟进状态（字典 logistics_quality_rectification_status）"),
            // entity.supplierevaluationheader.rectificationstatus
            new CultureLineSeedItem("entity.supplierevaluationheader.rectificationstatus", "zh-HK", "整改跟进状态_hk", "整改跟进状态（字典 logistics_quality_rectification_status）"),

            // entity.supplierevaluationheader.lines
            new CultureLineSeedItem("entity.supplierevaluationheader.lines", "en-US", "评价项目明细列表_us", "评价项目明细列表（主子表关系）"),
            // entity.supplierevaluationheader.lines
            new CultureLineSeedItem("entity.supplierevaluationheader.lines", "ja-JP", "评价项目明细列表_jp", "评价项目明细列表（主子表关系）"),
            // entity.supplierevaluationheader.lines
            new CultureLineSeedItem("entity.supplierevaluationheader.lines", "zh-CN", "评价项目明细列表", "评价项目明细列表（主子表关系）"),
            // entity.supplierevaluationheader.lines
            new CultureLineSeedItem("entity.supplierevaluationheader.lines", "zh-HK", "评价项目明细列表_hk", "评价项目明细列表（主子表关系）"),
        };
    }

    /// <summary>
    /// 填充 TaktCultureLine 全部业务字段（含租户基类字段）
    /// </summary>
    private static void ApplyCultureLineFields(
        TaktCultureLine cultureLine,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        cultureLine.TenantCode = tenantCode;
        cultureLine.CultureHeaderId = cultureHeaderId;
        cultureLine.CultureCode = item.CultureCode;
        cultureLine.I18nKey = item.I18nKey;
        cultureLine.CultureLineText = item.CultureLineText;
        cultureLine.ResourceGroup = "Complaint";
        cultureLine.ResourceType = "frontend";
        cultureLine.ContextNote = item.ContextNote;
        cultureLine.ExtField = null;
        cultureLine.Remark = null;
        cultureLine.IsDeleted = 0;
        cultureLine.DeletedBy = null;
        cultureLine.DeletedAt = null;
    }

    private static async Task<(TaktCultureLine CultureLine, int InsertCount, int UpdateCount)> CreateOrUpdateCultureLineAsync(
        ITaktTenantSeedRepository<TaktCultureLine> repository,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        var cultureLine = await repository.FirstAsync(t =>
            t.TenantCode == tenantCode &&
            t.I18nKey == item.I18nKey &&
            t.CultureCode == item.CultureCode);

        if (cultureLine == null)
        {
            cultureLine = new TaktCultureLine();
            ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
            cultureLine = await repository.CreateAsync(cultureLine);
            return (cultureLine, 1, 0);
        }

        ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
        await repository.UpdateAsync(cultureLine);
        return (cultureLine, 0, 1);
    }

    /// <summary>
    /// 翻译种子项（对应 TaktCultureLine 全部可写字段，CultureHeaderId 由 SeedAsync 解析）
    /// </summary>
    private sealed record CultureLineSeedItem(
        string I18nKey,
        string CultureCode,
        string CultureLineText,
        string? ContextNote);
}
