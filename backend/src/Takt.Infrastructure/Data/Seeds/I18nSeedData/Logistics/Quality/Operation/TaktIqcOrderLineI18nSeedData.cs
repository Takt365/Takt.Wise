// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktIqcOrderLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktIqcOrderLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation;

/// <summary>
/// TaktIqcOrderLine 实体国际化翻译种子（键前缀 entity.iqcorderline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktIqcOrderLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktIqcOrderLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 iqcorderline 实体翻译...", tenantCode);

        foreach (var item in GetIqcOrderLineTranslations())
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

        TaktLogger.Information("TaktIqcOrderLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktIqcOrderLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.iqcorderline._self / entity.iqcorderline.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetIqcOrderLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.iqcorderline._self
            new CultureLineSeedItem("entity.iqcorderline._self", "en-US", "Iqc Order Line Information_us", "实体名称"),
            // entity.iqcorderline._self
            new CultureLineSeedItem("entity.iqcorderline._self", "ja-JP", "IQC进货检验单明细信息_jp", "实体名称"),
            // entity.iqcorderline._self
            new CultureLineSeedItem("entity.iqcorderline._self", "zh-CN", "IQC进货检验单明细信息", "实体名称"),
            // entity.iqcorderline._self
            new CultureLineSeedItem("entity.iqcorderline._self", "zh-HK", "IQC进货检验单明细信息_hk", "实体名称"),

            // entity.iqcorderline.iqcorderheaderid
            new CultureLineSeedItem("entity.iqcorderline.iqcorderheaderid", "en-US", "IQC检验单ID_us", "IQC检验单 ID（选项 TaktIqcOrderHeaders/options，DictValue=Id）"),
            // entity.iqcorderline.iqcorderheaderid
            new CultureLineSeedItem("entity.iqcorderline.iqcorderheaderid", "ja-JP", "IQC检验单ID_jp", "IQC检验单 ID（选项 TaktIqcOrderHeaders/options，DictValue=Id）"),
            // entity.iqcorderline.iqcorderheaderid
            new CultureLineSeedItem("entity.iqcorderline.iqcorderheaderid", "zh-CN", "IQC检验单ID", "IQC检验单 ID（选项 TaktIqcOrderHeaders/options，DictValue=Id）"),
            // entity.iqcorderline.iqcorderheaderid
            new CultureLineSeedItem("entity.iqcorderline.iqcorderheaderid", "zh-HK", "IQC检验单ID_hk", "IQC检验单 ID（选项 TaktIqcOrderHeaders/options，DictValue=Id）"),

            // entity.iqcorderline.iqcordercode
            new CultureLineSeedItem("entity.iqcorderline.iqcordercode", "en-US", "IQC检验单编码_us", "IQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.iqcorderline.iqcordercode
            new CultureLineSeedItem("entity.iqcorderline.iqcordercode", "ja-JP", "IQC检验单编码_jp", "IQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.iqcorderline.iqcordercode
            new CultureLineSeedItem("entity.iqcorderline.iqcordercode", "zh-CN", "IQC检验单编码", "IQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.iqcorderline.iqcordercode
            new CultureLineSeedItem("entity.iqcorderline.iqcordercode", "zh-HK", "IQC检验单编码_hk", "IQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.iqcorderline.linenumber
            new CultureLineSeedItem("entity.iqcorderline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.iqcorderline.linenumber
            new CultureLineSeedItem("entity.iqcorderline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.iqcorderline.linenumber
            new CultureLineSeedItem("entity.iqcorderline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.iqcorderline.linenumber
            new CultureLineSeedItem("entity.iqcorderline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.iqcorderline.materialcode
            new CultureLineSeedItem("entity.iqcorderline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.iqcorderline.materialcode
            new CultureLineSeedItem("entity.iqcorderline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.iqcorderline.materialcode
            new CultureLineSeedItem("entity.iqcorderline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.iqcorderline.materialcode
            new CultureLineSeedItem("entity.iqcorderline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.iqcorderline.materialdescription
            new CultureLineSeedItem("entity.iqcorderline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.iqcorderline.materialdescription
            new CultureLineSeedItem("entity.iqcorderline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.iqcorderline.materialdescription
            new CultureLineSeedItem("entity.iqcorderline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.iqcorderline.materialdescription
            new CultureLineSeedItem("entity.iqcorderline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.iqcorderline.prodbatch
            new CultureLineSeedItem("entity.iqcorderline.prodbatch", "en-US", "批次号_us", "批次号"),
            // entity.iqcorderline.prodbatch
            new CultureLineSeedItem("entity.iqcorderline.prodbatch", "ja-JP", "批次号_jp", "批次号"),
            // entity.iqcorderline.prodbatch
            new CultureLineSeedItem("entity.iqcorderline.prodbatch", "zh-CN", "批次号", "批次号"),
            // entity.iqcorderline.prodbatch
            new CultureLineSeedItem("entity.iqcorderline.prodbatch", "zh-HK", "批次号_hk", "批次号"),

            // entity.iqcorderline.purchasequantity
            new CultureLineSeedItem("entity.iqcorderline.purchasequantity", "en-US", "进货数量_us", "进货数量"),
            // entity.iqcorderline.purchasequantity
            new CultureLineSeedItem("entity.iqcorderline.purchasequantity", "ja-JP", "进货数量_jp", "进货数量"),
            // entity.iqcorderline.purchasequantity
            new CultureLineSeedItem("entity.iqcorderline.purchasequantity", "zh-CN", "进货数量", "进货数量"),
            // entity.iqcorderline.purchasequantity
            new CultureLineSeedItem("entity.iqcorderline.purchasequantity", "zh-HK", "进货数量_hk", "进货数量"),

            // entity.iqcorderline.standardcode
            new CultureLineSeedItem("entity.iqcorderline.standardcode", "en-US", "检验标准编码_us", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.iqcorderline.standardcode
            new CultureLineSeedItem("entity.iqcorderline.standardcode", "ja-JP", "检验标准编码_jp", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.iqcorderline.standardcode
            new CultureLineSeedItem("entity.iqcorderline.standardcode", "zh-CN", "检验标准编码", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.iqcorderline.standardcode
            new CultureLineSeedItem("entity.iqcorderline.standardcode", "zh-HK", "检验标准编码_hk", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),

            // entity.iqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.iqcorderline.samplingschemecode", "en-US", "抽样方案编码_us", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.iqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.iqcorderline.samplingschemecode", "ja-JP", "抽样方案编码_jp", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.iqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.iqcorderline.samplingschemecode", "zh-CN", "抽样方案编码", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.iqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.iqcorderline.samplingschemecode", "zh-HK", "抽样方案编码_hk", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),

            // entity.iqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.iqcorderline.inspectionmethod", "en-US", "检验方式_us", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),
            // entity.iqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.iqcorderline.inspectionmethod", "ja-JP", "检验方式_jp", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),
            // entity.iqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.iqcorderline.inspectionmethod", "zh-CN", "检验方式", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),
            // entity.iqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.iqcorderline.inspectionmethod", "zh-HK", "检验方式_hk", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),

            // entity.iqcorderline.samplequantity
            new CultureLineSeedItem("entity.iqcorderline.samplequantity", "en-US", "抽样数量_us", "抽样数量"),
            // entity.iqcorderline.samplequantity
            new CultureLineSeedItem("entity.iqcorderline.samplequantity", "ja-JP", "抽样数量_jp", "抽样数量"),
            // entity.iqcorderline.samplequantity
            new CultureLineSeedItem("entity.iqcorderline.samplequantity", "zh-CN", "抽样数量", "抽样数量"),
            // entity.iqcorderline.samplequantity
            new CultureLineSeedItem("entity.iqcorderline.samplequantity", "zh-HK", "抽样数量_hk", "抽样数量"),

            // entity.iqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.qualifiedquantity", "en-US", "合格数量_us", "合格数量"),
            // entity.iqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.qualifiedquantity", "ja-JP", "合格数量_jp", "合格数量"),
            // entity.iqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.qualifiedquantity", "zh-CN", "合格数量", "合格数量"),
            // entity.iqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.qualifiedquantity", "zh-HK", "合格数量_hk", "合格数量"),

            // entity.iqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.unqualifiedquantity", "en-US", "不合格数量_us", "不合格数量"),
            // entity.iqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.unqualifiedquantity", "ja-JP", "不合格数量_jp", "不合格数量"),
            // entity.iqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.unqualifiedquantity", "zh-CN", "不合格数量", "不合格数量"),
            // entity.iqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.iqcorderline.unqualifiedquantity", "zh-HK", "不合格数量_hk", "不合格数量"),

            // entity.iqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderline.inspectionreturnquantity", "en-US", "验退数量_us", "验退数量"),
            // entity.iqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderline.inspectionreturnquantity", "ja-JP", "验退数量_jp", "验退数量"),
            // entity.iqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderline.inspectionreturnquantity", "zh-CN", "验退数量", "验退数量"),
            // entity.iqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.iqcorderline.inspectionreturnquantity", "zh-HK", "验退数量_hk", "验退数量"),

            // entity.iqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.iqcorderline.sampleserialcode", "en-US", "抽检序列号_us", "抽检序列号"),
            // entity.iqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.iqcorderline.sampleserialcode", "ja-JP", "抽检序列号_jp", "抽检序列号"),
            // entity.iqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.iqcorderline.sampleserialcode", "zh-CN", "抽检序列号", "抽检序列号"),
            // entity.iqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.iqcorderline.sampleserialcode", "zh-HK", "抽检序列号_hk", "抽检序列号"),

            // entity.iqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.iqcorderline.inspectiondescription", "en-US", "检验说明_us", "检验说明"),
            // entity.iqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.iqcorderline.inspectiondescription", "ja-JP", "检验说明_jp", "检验说明"),
            // entity.iqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.iqcorderline.inspectiondescription", "zh-CN", "检验说明", "检验说明"),
            // entity.iqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.iqcorderline.inspectiondescription", "zh-HK", "检验说明_hk", "检验说明"),

            // entity.iqcorderline.inspectorid
            new CultureLineSeedItem("entity.iqcorderline.inspectorid", "en-US", "检验员ID_us", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.iqcorderline.inspectorid
            new CultureLineSeedItem("entity.iqcorderline.inspectorid", "ja-JP", "检验员ID_jp", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.iqcorderline.inspectorid
            new CultureLineSeedItem("entity.iqcorderline.inspectorid", "zh-CN", "检验员ID", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.iqcorderline.inspectorid
            new CultureLineSeedItem("entity.iqcorderline.inspectorid", "zh-HK", "检验员ID_hk", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.iqcorderline.inspectorname
            new CultureLineSeedItem("entity.iqcorderline.inspectorname", "en-US", "检验员名称_us", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.iqcorderline.inspectorname
            new CultureLineSeedItem("entity.iqcorderline.inspectorname", "ja-JP", "检验员名称_jp", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.iqcorderline.inspectorname
            new CultureLineSeedItem("entity.iqcorderline.inspectorname", "zh-CN", "检验员名称", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.iqcorderline.inspectorname
            new CultureLineSeedItem("entity.iqcorderline.inspectorname", "zh-HK", "检验员名称_hk", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.iqcorderline.inspectiondate
            new CultureLineSeedItem("entity.iqcorderline.inspectiondate", "en-US", "检验日期_us", "检验日期"),
            // entity.iqcorderline.inspectiondate
            new CultureLineSeedItem("entity.iqcorderline.inspectiondate", "ja-JP", "检验日期_jp", "检验日期"),
            // entity.iqcorderline.inspectiondate
            new CultureLineSeedItem("entity.iqcorderline.inspectiondate", "zh-CN", "检验日期", "检验日期"),
            // entity.iqcorderline.inspectiondate
            new CultureLineSeedItem("entity.iqcorderline.inspectiondate", "zh-HK", "检验日期_hk", "检验日期"),

            // entity.iqcorderline.judgestatus
            new CultureLineSeedItem("entity.iqcorderline.judgestatus", "en-US", "判定状态_us", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),
            // entity.iqcorderline.judgestatus
            new CultureLineSeedItem("entity.iqcorderline.judgestatus", "ja-JP", "判定状态_jp", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),
            // entity.iqcorderline.judgestatus
            new CultureLineSeedItem("entity.iqcorderline.judgestatus", "zh-CN", "判定状态", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),
            // entity.iqcorderline.judgestatus
            new CultureLineSeedItem("entity.iqcorderline.judgestatus", "zh-HK", "判定状态_hk", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=退货）"),

            // entity.iqcorderline.isobsolete
            new CultureLineSeedItem("entity.iqcorderline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.iqcorderline.isobsolete
            new CultureLineSeedItem("entity.iqcorderline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.iqcorderline.isobsolete
            new CultureLineSeedItem("entity.iqcorderline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.iqcorderline.isobsolete
            new CultureLineSeedItem("entity.iqcorderline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.iqcorderline.order
            new CultureLineSeedItem("entity.iqcorderline.order", "en-US", "IQC检验单_us", "IQC检验单（主表）"),
            // entity.iqcorderline.order
            new CultureLineSeedItem("entity.iqcorderline.order", "ja-JP", "IQC检验单_jp", "IQC检验单（主表）"),
            // entity.iqcorderline.order
            new CultureLineSeedItem("entity.iqcorderline.order", "zh-CN", "IQC检验单", "IQC检验单（主表）"),
            // entity.iqcorderline.order
            new CultureLineSeedItem("entity.iqcorderline.order", "zh-HK", "IQC检验单_hk", "IQC检验单（主表）"),

            // entity.iqcorderline.defecthandlings
            new CultureLineSeedItem("entity.iqcorderline.defecthandlings", "en-US", "不良处理记录列表_us", "不良处理记录列表（主子表关系）"),
            // entity.iqcorderline.defecthandlings
            new CultureLineSeedItem("entity.iqcorderline.defecthandlings", "ja-JP", "不良处理记录列表_jp", "不良处理记录列表（主子表关系）"),
            // entity.iqcorderline.defecthandlings
            new CultureLineSeedItem("entity.iqcorderline.defecthandlings", "zh-CN", "不良处理记录列表", "不良处理记录列表（主子表关系）"),
            // entity.iqcorderline.defecthandlings
            new CultureLineSeedItem("entity.iqcorderline.defecthandlings", "zh-HK", "不良处理记录列表_hk", "不良处理记录列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Operation";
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
