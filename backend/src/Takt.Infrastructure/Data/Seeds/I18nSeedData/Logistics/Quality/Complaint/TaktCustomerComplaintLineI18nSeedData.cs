// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktCustomerComplaintLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCustomerComplaintLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktCustomerComplaintLine 实体国际化翻译种子（键前缀 entity.customercomplaintline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerComplaintLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerComplaintLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customercomplaintline 实体翻译...", tenantCode);

        foreach (var item in GetCustomerComplaintLineTranslations())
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

        TaktLogger.Information("TaktCustomerComplaintLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerComplaintLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customercomplaintline._self / entity.customercomplaintline.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerComplaintLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customercomplaintline._self
            new CultureLineSeedItem("entity.customercomplaintline._self", "en-US", "Customer Complaint Line Information_us", "实体名称"),
            // entity.customercomplaintline._self
            new CultureLineSeedItem("entity.customercomplaintline._self", "ja-JP", "客诉明细信息_jp", "实体名称"),
            // entity.customercomplaintline._self
            new CultureLineSeedItem("entity.customercomplaintline._self", "zh-CN", "客诉明细信息", "实体名称"),
            // entity.customercomplaintline._self
            new CultureLineSeedItem("entity.customercomplaintline._self", "zh-HK", "客诉明细信息_hk", "实体名称"),

            // entity.customercomplaintline.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintheaderid", "en-US", "客诉ID_us", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customercomplaintline.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintheaderid", "ja-JP", "客诉ID_jp", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customercomplaintline.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintheaderid", "zh-CN", "客诉ID", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),
            // entity.customercomplaintline.customercomplaintheaderid
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintheaderid", "zh-HK", "客诉ID_hk", "客诉 ID（选项 TaktCustomerComplaintHeaders/options；DictValue=Id）"),

            // entity.customercomplaintline.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintcode", "en-US", "客诉单号_us", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customercomplaintline.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintcode", "ja-JP", "客诉单号_jp", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customercomplaintline.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintcode", "zh-CN", "客诉单号", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),
            // entity.customercomplaintline.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintline.customercomplaintcode", "zh-HK", "客诉单号_hk", "客诉单号（冗余：按对应 Id 取主数据名称联动）"),

            // entity.customercomplaintline.linenumber
            new CultureLineSeedItem("entity.customercomplaintline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.customercomplaintline.linenumber
            new CultureLineSeedItem("entity.customercomplaintline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.customercomplaintline.linenumber
            new CultureLineSeedItem("entity.customercomplaintline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.customercomplaintline.linenumber
            new CultureLineSeedItem("entity.customercomplaintline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.customercomplaintline.productcode
            new CultureLineSeedItem("entity.customercomplaintline.productcode", "en-US", "产品编码_us", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.customercomplaintline.productcode
            new CultureLineSeedItem("entity.customercomplaintline.productcode", "ja-JP", "产品编码_jp", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.customercomplaintline.productcode
            new CultureLineSeedItem("entity.customercomplaintline.productcode", "zh-CN", "产品编码", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.customercomplaintline.productcode
            new CultureLineSeedItem("entity.customercomplaintline.productcode", "zh-HK", "产品编码_hk", "产品编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.customercomplaintline.productname
            new CultureLineSeedItem("entity.customercomplaintline.productname", "en-US", "产品名称_us", "产品名称"),
            // entity.customercomplaintline.productname
            new CultureLineSeedItem("entity.customercomplaintline.productname", "ja-JP", "产品名称_jp", "产品名称"),
            // entity.customercomplaintline.productname
            new CultureLineSeedItem("entity.customercomplaintline.productname", "zh-CN", "产品名称", "产品名称"),
            // entity.customercomplaintline.productname
            new CultureLineSeedItem("entity.customercomplaintline.productname", "zh-HK", "产品名称_hk", "产品名称"),

            // entity.customercomplaintline.prodbatch
            new CultureLineSeedItem("entity.customercomplaintline.prodbatch", "en-US", "批次号_us", "批次号"),
            // entity.customercomplaintline.prodbatch
            new CultureLineSeedItem("entity.customercomplaintline.prodbatch", "ja-JP", "批次号_jp", "批次号"),
            // entity.customercomplaintline.prodbatch
            new CultureLineSeedItem("entity.customercomplaintline.prodbatch", "zh-CN", "批次号", "批次号"),
            // entity.customercomplaintline.prodbatch
            new CultureLineSeedItem("entity.customercomplaintline.prodbatch", "zh-HK", "批次号_hk", "批次号"),

            // entity.customercomplaintline.itemtype
            new CultureLineSeedItem("entity.customercomplaintline.itemtype", "en-US", "不良项目类型_us", "不良项目类型（字典 logistics_quality_complaint_item_type）"),
            // entity.customercomplaintline.itemtype
            new CultureLineSeedItem("entity.customercomplaintline.itemtype", "ja-JP", "不良项目类型_jp", "不良项目类型（字典 logistics_quality_complaint_item_type）"),
            // entity.customercomplaintline.itemtype
            new CultureLineSeedItem("entity.customercomplaintline.itemtype", "zh-CN", "不良项目类型", "不良项目类型（字典 logistics_quality_complaint_item_type）"),
            // entity.customercomplaintline.itemtype
            new CultureLineSeedItem("entity.customercomplaintline.itemtype", "zh-HK", "不良项目类型_hk", "不良项目类型（字典 logistics_quality_complaint_item_type）"),

            // entity.customercomplaintline.defectdescription
            new CultureLineSeedItem("entity.customercomplaintline.defectdescription", "en-US", "不良现象描述_us", "不良现象描述"),
            // entity.customercomplaintline.defectdescription
            new CultureLineSeedItem("entity.customercomplaintline.defectdescription", "ja-JP", "不良现象描述_jp", "不良现象描述"),
            // entity.customercomplaintline.defectdescription
            new CultureLineSeedItem("entity.customercomplaintline.defectdescription", "zh-CN", "不良现象描述", "不良现象描述"),
            // entity.customercomplaintline.defectdescription
            new CultureLineSeedItem("entity.customercomplaintline.defectdescription", "zh-HK", "不良现象描述_hk", "不良现象描述"),

            // entity.customercomplaintline.defectlevel
            new CultureLineSeedItem("entity.customercomplaintline.defectlevel", "en-US", "缺点等级_us", "缺点等级（字典 logistics_quality_defect_severity_code；DictValue=CR/MA/MI）"),
            // entity.customercomplaintline.defectlevel
            new CultureLineSeedItem("entity.customercomplaintline.defectlevel", "ja-JP", "缺点等级_jp", "缺点等级（字典 logistics_quality_defect_severity_code；DictValue=CR/MA/MI）"),
            // entity.customercomplaintline.defectlevel
            new CultureLineSeedItem("entity.customercomplaintline.defectlevel", "zh-CN", "缺点等级", "缺点等级（字典 logistics_quality_defect_severity_code；DictValue=CR/MA/MI）"),
            // entity.customercomplaintline.defectlevel
            new CultureLineSeedItem("entity.customercomplaintline.defectlevel", "zh-HK", "缺点等级_hk", "缺点等级（字典 logistics_quality_defect_severity_code；DictValue=CR/MA/MI）"),

            // entity.customercomplaintline.defectquantity
            new CultureLineSeedItem("entity.customercomplaintline.defectquantity", "en-US", "不良数量_us", "不良数量"),
            // entity.customercomplaintline.defectquantity
            new CultureLineSeedItem("entity.customercomplaintline.defectquantity", "ja-JP", "不良数量_jp", "不良数量"),
            // entity.customercomplaintline.defectquantity
            new CultureLineSeedItem("entity.customercomplaintline.defectquantity", "zh-CN", "不良数量", "不良数量"),
            // entity.customercomplaintline.defectquantity
            new CultureLineSeedItem("entity.customercomplaintline.defectquantity", "zh-HK", "不良数量_hk", "不良数量"),

            // entity.customercomplaintline.defectrate
            new CultureLineSeedItem("entity.customercomplaintline.defectrate", "en-US", "不良率_us", "不良率（%）"),
            // entity.customercomplaintline.defectrate
            new CultureLineSeedItem("entity.customercomplaintline.defectrate", "ja-JP", "不良率_jp", "不良率（%）"),
            // entity.customercomplaintline.defectrate
            new CultureLineSeedItem("entity.customercomplaintline.defectrate", "zh-CN", "不良率", "不良率（%）"),
            // entity.customercomplaintline.defectrate
            new CultureLineSeedItem("entity.customercomplaintline.defectrate", "zh-HK", "不良率_hk", "不良率（%）"),

            // entity.customercomplaintline.causeanalysis
            new CultureLineSeedItem("entity.customercomplaintline.causeanalysis", "en-US", "原因分析_us", "原因分析"),
            // entity.customercomplaintline.causeanalysis
            new CultureLineSeedItem("entity.customercomplaintline.causeanalysis", "ja-JP", "原因分析_jp", "原因分析"),
            // entity.customercomplaintline.causeanalysis
            new CultureLineSeedItem("entity.customercomplaintline.causeanalysis", "zh-CN", "原因分析", "原因分析"),
            // entity.customercomplaintline.causeanalysis
            new CultureLineSeedItem("entity.customercomplaintline.causeanalysis", "zh-HK", "原因分析_hk", "原因分析"),

            // entity.customercomplaintline.improvementaction
            new CultureLineSeedItem("entity.customercomplaintline.improvementaction", "en-US", "改善对策_us", "改善对策"),
            // entity.customercomplaintline.improvementaction
            new CultureLineSeedItem("entity.customercomplaintline.improvementaction", "ja-JP", "改善对策_jp", "改善对策"),
            // entity.customercomplaintline.improvementaction
            new CultureLineSeedItem("entity.customercomplaintline.improvementaction", "zh-CN", "改善对策", "改善对策"),
            // entity.customercomplaintline.improvementaction
            new CultureLineSeedItem("entity.customercomplaintline.improvementaction", "zh-HK", "改善对策_hk", "改善对策"),

            // entity.customercomplaintline.improvementresponsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupcode", "en-US", "改善组编码_us", "改善组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=3；DictValue=ComplaintGroupCode）"),
            // entity.customercomplaintline.improvementresponsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupcode", "ja-JP", "改善组编码_jp", "改善组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=3；DictValue=ComplaintGroupCode）"),
            // entity.customercomplaintline.improvementresponsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupcode", "zh-CN", "改善组编码", "改善组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=3；DictValue=ComplaintGroupCode）"),
            // entity.customercomplaintline.improvementresponsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupcode", "zh-HK", "改善组编码_hk", "改善组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=3；DictValue=ComplaintGroupCode）"),

            // entity.customercomplaintline.improvementresponsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupname", "en-US", "改善组名称_us", "改善组名称（冗余：按 ImprovementResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplaintline.improvementresponsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupname", "ja-JP", "改善组名称_jp", "改善组名称（冗余：按 ImprovementResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplaintline.improvementresponsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupname", "zh-CN", "改善组名称", "改善组名称（冗余：按 ImprovementResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplaintline.improvementresponsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintline.improvementresponsiblegroupname", "zh-HK", "改善组名称_hk", "改善组名称（冗余：按 ImprovementResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),

            // entity.customercomplaintline.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.plannedcompletiondate", "en-US", "计划完成日期_us", "计划完成日期"),
            // entity.customercomplaintline.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.plannedcompletiondate", "ja-JP", "计划完成日期_jp", "计划完成日期"),
            // entity.customercomplaintline.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.plannedcompletiondate", "zh-CN", "计划完成日期", "计划完成日期"),
            // entity.customercomplaintline.plannedcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.plannedcompletiondate", "zh-HK", "计划完成日期_hk", "计划完成日期"),

            // entity.customercomplaintline.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.actualcompletiondate", "en-US", "实际完成日期_us", "实际完成日期"),
            // entity.customercomplaintline.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.actualcompletiondate", "ja-JP", "实际完成日期_jp", "实际完成日期"),
            // entity.customercomplaintline.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.actualcompletiondate", "zh-CN", "实际完成日期", "实际完成日期"),
            // entity.customercomplaintline.actualcompletiondate
            new CultureLineSeedItem("entity.customercomplaintline.actualcompletiondate", "zh-HK", "实际完成日期_hk", "实际完成日期"),

            // entity.customercomplaintline.filename
            new CultureLineSeedItem("entity.customercomplaintline.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.customercomplaintline.filename
            new CultureLineSeedItem("entity.customercomplaintline.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.customercomplaintline.filename
            new CultureLineSeedItem("entity.customercomplaintline.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.customercomplaintline.filename
            new CultureLineSeedItem("entity.customercomplaintline.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.customercomplaintline.accessurl
            new CultureLineSeedItem("entity.customercomplaintline.accessurl", "en-US", "访问地址_us", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.customercomplaintline.accessurl
            new CultureLineSeedItem("entity.customercomplaintline.accessurl", "ja-JP", "访问地址_jp", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.customercomplaintline.accessurl
            new CultureLineSeedItem("entity.customercomplaintline.accessurl", "zh-CN", "访问地址", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.customercomplaintline.accessurl
            new CultureLineSeedItem("entity.customercomplaintline.accessurl", "zh-HK", "访问地址_hk", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),

            // entity.customercomplaintline.improvementstatus
            new CultureLineSeedItem("entity.customercomplaintline.improvementstatus", "en-US", "改善状态_us", "改善状态（字典 logistics_quality_improvement_status）"),
            // entity.customercomplaintline.improvementstatus
            new CultureLineSeedItem("entity.customercomplaintline.improvementstatus", "ja-JP", "改善状态_jp", "改善状态（字典 logistics_quality_improvement_status）"),
            // entity.customercomplaintline.improvementstatus
            new CultureLineSeedItem("entity.customercomplaintline.improvementstatus", "zh-CN", "改善状态", "改善状态（字典 logistics_quality_improvement_status）"),
            // entity.customercomplaintline.improvementstatus
            new CultureLineSeedItem("entity.customercomplaintline.improvementstatus", "zh-HK", "改善状态_hk", "改善状态（字典 logistics_quality_improvement_status）"),

            // entity.customercomplaintline.isobsolete
            new CultureLineSeedItem("entity.customercomplaintline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.customercomplaintline.isobsolete
            new CultureLineSeedItem("entity.customercomplaintline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.customercomplaintline.isobsolete
            new CultureLineSeedItem("entity.customercomplaintline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.customercomplaintline.isobsolete
            new CultureLineSeedItem("entity.customercomplaintline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.customercomplaintline.complaint
            new CultureLineSeedItem("entity.customercomplaintline.complaint", "en-US", "客诉主表_us", "客诉主表"),
            // entity.customercomplaintline.complaint
            new CultureLineSeedItem("entity.customercomplaintline.complaint", "ja-JP", "客诉主表_jp", "客诉主表"),
            // entity.customercomplaintline.complaint
            new CultureLineSeedItem("entity.customercomplaintline.complaint", "zh-CN", "客诉主表", "客诉主表"),
            // entity.customercomplaintline.complaint
            new CultureLineSeedItem("entity.customercomplaintline.complaint", "zh-HK", "客诉主表_hk", "客诉主表"),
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
