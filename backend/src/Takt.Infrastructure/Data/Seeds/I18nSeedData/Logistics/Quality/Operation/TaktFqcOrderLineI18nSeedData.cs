// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktFqcOrderLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktFqcOrderLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktFqcOrderLine 实体国际化翻译种子（键前缀 entity.fqcorderline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktFqcOrderLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktFqcOrderLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 fqcorderline 实体翻译...", tenantCode);

        foreach (var item in GetFqcOrderLineTranslations())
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

        TaktLogger.Information("TaktFqcOrderLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktFqcOrderLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.fqcorderline._self / entity.fqcorderline.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetFqcOrderLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.fqcorderline._self
            new CultureLineSeedItem("entity.fqcorderline._self", "en-US", "Fqc Order Line Information_us", "实体名称"),
            // entity.fqcorderline._self
            new CultureLineSeedItem("entity.fqcorderline._self", "ja-JP", "FQC出货检验单明细信息_jp", "实体名称"),
            // entity.fqcorderline._self
            new CultureLineSeedItem("entity.fqcorderline._self", "zh-CN", "FQC出货检验单明细信息", "实体名称"),
            // entity.fqcorderline._self
            new CultureLineSeedItem("entity.fqcorderline._self", "zh-HK", "FQC出货检验单明细信息_hk", "实体名称"),

            // entity.fqcorderline.fqcorderheaderid
            new CultureLineSeedItem("entity.fqcorderline.fqcorderheaderid", "en-US", "FQC检验单ID_us", "FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id）"),
            // entity.fqcorderline.fqcorderheaderid
            new CultureLineSeedItem("entity.fqcorderline.fqcorderheaderid", "ja-JP", "FQC检验单ID_jp", "FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id）"),
            // entity.fqcorderline.fqcorderheaderid
            new CultureLineSeedItem("entity.fqcorderline.fqcorderheaderid", "zh-CN", "FQC检验单ID", "FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id）"),
            // entity.fqcorderline.fqcorderheaderid
            new CultureLineSeedItem("entity.fqcorderline.fqcorderheaderid", "zh-HK", "FQC检验单ID_hk", "FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id）"),

            // entity.fqcorderline.fqcordercode
            new CultureLineSeedItem("entity.fqcorderline.fqcordercode", "en-US", "FQC检验单编码_us", "FQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.fqcorderline.fqcordercode
            new CultureLineSeedItem("entity.fqcorderline.fqcordercode", "ja-JP", "FQC检验单编码_jp", "FQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.fqcorderline.fqcordercode
            new CultureLineSeedItem("entity.fqcorderline.fqcordercode", "zh-CN", "FQC检验单编码", "FQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.fqcorderline.fqcordercode
            new CultureLineSeedItem("entity.fqcorderline.fqcordercode", "zh-HK", "FQC检验单编码_hk", "FQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.fqcorderline.linenumber
            new CultureLineSeedItem("entity.fqcorderline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.fqcorderline.linenumber
            new CultureLineSeedItem("entity.fqcorderline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.fqcorderline.linenumber
            new CultureLineSeedItem("entity.fqcorderline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.fqcorderline.linenumber
            new CultureLineSeedItem("entity.fqcorderline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.fqcorderline.materialcode
            new CultureLineSeedItem("entity.fqcorderline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.fqcorderline.materialcode
            new CultureLineSeedItem("entity.fqcorderline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.fqcorderline.materialcode
            new CultureLineSeedItem("entity.fqcorderline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.fqcorderline.materialcode
            new CultureLineSeedItem("entity.fqcorderline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.fqcorderline.materialdescription
            new CultureLineSeedItem("entity.fqcorderline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.fqcorderline.materialdescription
            new CultureLineSeedItem("entity.fqcorderline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.fqcorderline.materialdescription
            new CultureLineSeedItem("entity.fqcorderline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.fqcorderline.materialdescription
            new CultureLineSeedItem("entity.fqcorderline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.fqcorderline.prodbatch
            new CultureLineSeedItem("entity.fqcorderline.prodbatch", "en-US", "批次号_us", "批次号"),
            // entity.fqcorderline.prodbatch
            new CultureLineSeedItem("entity.fqcorderline.prodbatch", "ja-JP", "批次号_jp", "批次号"),
            // entity.fqcorderline.prodbatch
            new CultureLineSeedItem("entity.fqcorderline.prodbatch", "zh-CN", "批次号", "批次号"),
            // entity.fqcorderline.prodbatch
            new CultureLineSeedItem("entity.fqcorderline.prodbatch", "zh-HK", "批次号_hk", "批次号"),

            // entity.fqcorderline.warehousequantity
            new CultureLineSeedItem("entity.fqcorderline.warehousequantity", "en-US", "入库数量_us", "入库数量"),
            // entity.fqcorderline.warehousequantity
            new CultureLineSeedItem("entity.fqcorderline.warehousequantity", "ja-JP", "入库数量_jp", "入库数量"),
            // entity.fqcorderline.warehousequantity
            new CultureLineSeedItem("entity.fqcorderline.warehousequantity", "zh-CN", "入库数量", "入库数量"),
            // entity.fqcorderline.warehousequantity
            new CultureLineSeedItem("entity.fqcorderline.warehousequantity", "zh-HK", "入库数量_hk", "入库数量"),

            // entity.fqcorderline.standardcode
            new CultureLineSeedItem("entity.fqcorderline.standardcode", "en-US", "检验标准编码_us", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.fqcorderline.standardcode
            new CultureLineSeedItem("entity.fqcorderline.standardcode", "ja-JP", "检验标准编码_jp", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.fqcorderline.standardcode
            new CultureLineSeedItem("entity.fqcorderline.standardcode", "zh-CN", "检验标准编码", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.fqcorderline.standardcode
            new CultureLineSeedItem("entity.fqcorderline.standardcode", "zh-HK", "检验标准编码_hk", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),

            // entity.fqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.fqcorderline.samplingschemecode", "en-US", "抽样方案编码_us", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.fqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.fqcorderline.samplingschemecode", "ja-JP", "抽样方案编码_jp", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.fqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.fqcorderline.samplingschemecode", "zh-CN", "抽样方案编码", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.fqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.fqcorderline.samplingschemecode", "zh-HK", "抽样方案编码_hk", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),

            // entity.fqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.fqcorderline.inspectionmethod", "en-US", "检验方式_us", "检验方式（字典 logistics_quality_inspection_method）"),
            // entity.fqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.fqcorderline.inspectionmethod", "ja-JP", "检验方式_jp", "检验方式（字典 logistics_quality_inspection_method）"),
            // entity.fqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.fqcorderline.inspectionmethod", "zh-CN", "检验方式", "检验方式（字典 logistics_quality_inspection_method）"),
            // entity.fqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.fqcorderline.inspectionmethod", "zh-HK", "检验方式_hk", "检验方式（字典 logistics_quality_inspection_method）"),

            // entity.fqcorderline.samplequantity
            new CultureLineSeedItem("entity.fqcorderline.samplequantity", "en-US", "抽样数量_us", "抽样数量"),
            // entity.fqcorderline.samplequantity
            new CultureLineSeedItem("entity.fqcorderline.samplequantity", "ja-JP", "抽样数量_jp", "抽样数量"),
            // entity.fqcorderline.samplequantity
            new CultureLineSeedItem("entity.fqcorderline.samplequantity", "zh-CN", "抽样数量", "抽样数量"),
            // entity.fqcorderline.samplequantity
            new CultureLineSeedItem("entity.fqcorderline.samplequantity", "zh-HK", "抽样数量_hk", "抽样数量"),

            // entity.fqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.qualifiedquantity", "en-US", "合格数量_us", "合格数量"),
            // entity.fqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.qualifiedquantity", "ja-JP", "合格数量_jp", "合格数量"),
            // entity.fqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.qualifiedquantity", "zh-CN", "合格数量", "合格数量"),
            // entity.fqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.qualifiedquantity", "zh-HK", "合格数量_hk", "合格数量"),

            // entity.fqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.unqualifiedquantity", "en-US", "不合格数量_us", "不合格数量"),
            // entity.fqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.unqualifiedquantity", "ja-JP", "不合格数量_jp", "不合格数量"),
            // entity.fqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.unqualifiedquantity", "zh-CN", "不合格数量", "不合格数量"),
            // entity.fqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.fqcorderline.unqualifiedquantity", "zh-HK", "不合格数量_hk", "不合格数量"),

            // entity.fqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderline.inspectionreturnquantity", "en-US", "验退数量_us", "验退数量"),
            // entity.fqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderline.inspectionreturnquantity", "ja-JP", "验退数量_jp", "验退数量"),
            // entity.fqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderline.inspectionreturnquantity", "zh-CN", "验退数量", "验退数量"),
            // entity.fqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.fqcorderline.inspectionreturnquantity", "zh-HK", "验退数量_hk", "验退数量"),

            // entity.fqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.fqcorderline.sampleserialcode", "en-US", "抽检序列号_us", "抽检序列号"),
            // entity.fqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.fqcorderline.sampleserialcode", "ja-JP", "抽检序列号_jp", "抽检序列号"),
            // entity.fqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.fqcorderline.sampleserialcode", "zh-CN", "抽检序列号", "抽检序列号"),
            // entity.fqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.fqcorderline.sampleserialcode", "zh-HK", "抽检序列号_hk", "抽检序列号"),

            // entity.fqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.fqcorderline.inspectiondescription", "en-US", "检验说明_us", "检验说明"),
            // entity.fqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.fqcorderline.inspectiondescription", "ja-JP", "检验说明_jp", "检验说明"),
            // entity.fqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.fqcorderline.inspectiondescription", "zh-CN", "检验说明", "检验说明"),
            // entity.fqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.fqcorderline.inspectiondescription", "zh-HK", "检验说明_hk", "检验说明"),

            // entity.fqcorderline.inspectorid
            new CultureLineSeedItem("entity.fqcorderline.inspectorid", "en-US", "检验员ID_us", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.fqcorderline.inspectorid
            new CultureLineSeedItem("entity.fqcorderline.inspectorid", "ja-JP", "检验员ID_jp", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.fqcorderline.inspectorid
            new CultureLineSeedItem("entity.fqcorderline.inspectorid", "zh-CN", "检验员ID", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.fqcorderline.inspectorid
            new CultureLineSeedItem("entity.fqcorderline.inspectorid", "zh-HK", "检验员ID_hk", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.fqcorderline.inspectorname
            new CultureLineSeedItem("entity.fqcorderline.inspectorname", "en-US", "检验员名称_us", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.fqcorderline.inspectorname
            new CultureLineSeedItem("entity.fqcorderline.inspectorname", "ja-JP", "检验员名称_jp", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.fqcorderline.inspectorname
            new CultureLineSeedItem("entity.fqcorderline.inspectorname", "zh-CN", "检验员名称", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.fqcorderline.inspectorname
            new CultureLineSeedItem("entity.fqcorderline.inspectorname", "zh-HK", "检验员名称_hk", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.fqcorderline.inspectiondate
            new CultureLineSeedItem("entity.fqcorderline.inspectiondate", "en-US", "检验日期_us", "检验日期"),
            // entity.fqcorderline.inspectiondate
            new CultureLineSeedItem("entity.fqcorderline.inspectiondate", "ja-JP", "检验日期_jp", "检验日期"),
            // entity.fqcorderline.inspectiondate
            new CultureLineSeedItem("entity.fqcorderline.inspectiondate", "zh-CN", "检验日期", "检验日期"),
            // entity.fqcorderline.inspectiondate
            new CultureLineSeedItem("entity.fqcorderline.inspectiondate", "zh-HK", "检验日期_hk", "检验日期"),

            // entity.fqcorderline.judgestatus
            new CultureLineSeedItem("entity.fqcorderline.judgestatus", "en-US", "判定状态_us", "判定状态（字典 logistics_quality_judge_status）"),
            // entity.fqcorderline.judgestatus
            new CultureLineSeedItem("entity.fqcorderline.judgestatus", "ja-JP", "判定状态_jp", "判定状态（字典 logistics_quality_judge_status）"),
            // entity.fqcorderline.judgestatus
            new CultureLineSeedItem("entity.fqcorderline.judgestatus", "zh-CN", "判定状态", "判定状态（字典 logistics_quality_judge_status）"),
            // entity.fqcorderline.judgestatus
            new CultureLineSeedItem("entity.fqcorderline.judgestatus", "zh-HK", "判定状态_hk", "判定状态（字典 logistics_quality_judge_status）"),

            // entity.fqcorderline.isobsolete
            new CultureLineSeedItem("entity.fqcorderline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.fqcorderline.isobsolete
            new CultureLineSeedItem("entity.fqcorderline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.fqcorderline.isobsolete
            new CultureLineSeedItem("entity.fqcorderline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.fqcorderline.isobsolete
            new CultureLineSeedItem("entity.fqcorderline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.fqcorderline.order
            new CultureLineSeedItem("entity.fqcorderline.order", "en-US", "FQC检验单_us", "FQC检验单（主表）"),
            // entity.fqcorderline.order
            new CultureLineSeedItem("entity.fqcorderline.order", "ja-JP", "FQC检验单_jp", "FQC检验单（主表）"),
            // entity.fqcorderline.order
            new CultureLineSeedItem("entity.fqcorderline.order", "zh-CN", "FQC检验单", "FQC检验单（主表）"),
            // entity.fqcorderline.order
            new CultureLineSeedItem("entity.fqcorderline.order", "zh-HK", "FQC检验单_hk", "FQC检验单（主表）"),

            // entity.fqcorderline.defecthandlings
            new CultureLineSeedItem("entity.fqcorderline.defecthandlings", "en-US", "不良处理记录列表_us", "不良处理记录列表（主子表关系）"),
            // entity.fqcorderline.defecthandlings
            new CultureLineSeedItem("entity.fqcorderline.defecthandlings", "ja-JP", "不良处理记录列表_jp", "不良处理记录列表（主子表关系）"),
            // entity.fqcorderline.defecthandlings
            new CultureLineSeedItem("entity.fqcorderline.defecthandlings", "zh-CN", "不良处理记录列表", "不良处理记录列表（主子表关系）"),
            // entity.fqcorderline.defecthandlings
            new CultureLineSeedItem("entity.fqcorderline.defecthandlings", "zh-HK", "不良处理记录列表_hk", "不良处理记录列表（主子表关系）"),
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
