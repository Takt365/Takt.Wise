// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktIpqcOrderLineI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktIpqcOrderLine 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktIpqcOrderLine 实体国际化翻译种子（键前缀 entity.ipqcorderline.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktIpqcOrderLineI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktIpqcOrderLine 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ipqcorderline 实体翻译...", tenantCode);

        foreach (var item in GetIpqcOrderLineTranslations())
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

        TaktLogger.Information("TaktIpqcOrderLine 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktIpqcOrderLine 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ipqcorderline._self / entity.ipqcorderline.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetIpqcOrderLineTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ipqcorderline._self
            new CultureLineSeedItem("entity.ipqcorderline._self", "en-US", "Ipqc Order Line Information_us", "实体名称"),
            // entity.ipqcorderline._self
            new CultureLineSeedItem("entity.ipqcorderline._self", "ja-JP", "IPQC制程检验单明细信息_jp", "实体名称"),
            // entity.ipqcorderline._self
            new CultureLineSeedItem("entity.ipqcorderline._self", "zh-CN", "IPQC制程检验单明细信息", "实体名称"),
            // entity.ipqcorderline._self
            new CultureLineSeedItem("entity.ipqcorderline._self", "zh-HK", "IPQC制程检验单明细信息_hk", "实体名称"),

            // entity.ipqcorderline.ipqcorderheaderid
            new CultureLineSeedItem("entity.ipqcorderline.ipqcorderheaderid", "en-US", "IPQC检验单ID_us", "IPQC检验单 ID（选项 TaktIpqcOrderHeaders/options，DictValue=Id）"),
            // entity.ipqcorderline.ipqcorderheaderid
            new CultureLineSeedItem("entity.ipqcorderline.ipqcorderheaderid", "ja-JP", "IPQC检验单ID_jp", "IPQC检验单 ID（选项 TaktIpqcOrderHeaders/options，DictValue=Id）"),
            // entity.ipqcorderline.ipqcorderheaderid
            new CultureLineSeedItem("entity.ipqcorderline.ipqcorderheaderid", "zh-CN", "IPQC检验单ID", "IPQC检验单 ID（选项 TaktIpqcOrderHeaders/options，DictValue=Id）"),
            // entity.ipqcorderline.ipqcorderheaderid
            new CultureLineSeedItem("entity.ipqcorderline.ipqcorderheaderid", "zh-HK", "IPQC检验单ID_hk", "IPQC检验单 ID（选项 TaktIpqcOrderHeaders/options，DictValue=Id）"),

            // entity.ipqcorderline.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderline.ipqcordercode", "en-US", "IPQC检验单编码_us", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.ipqcorderline.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderline.ipqcordercode", "ja-JP", "IPQC检验单编码_jp", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.ipqcorderline.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderline.ipqcordercode", "zh-CN", "IPQC检验单编码", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.ipqcorderline.ipqcordercode
            new CultureLineSeedItem("entity.ipqcorderline.ipqcordercode", "zh-HK", "IPQC检验单编码_hk", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.ipqcorderline.linenumber
            new CultureLineSeedItem("entity.ipqcorderline.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.ipqcorderline.linenumber
            new CultureLineSeedItem("entity.ipqcorderline.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.ipqcorderline.linenumber
            new CultureLineSeedItem("entity.ipqcorderline.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.ipqcorderline.linenumber
            new CultureLineSeedItem("entity.ipqcorderline.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.ipqcorderline.materialcode
            new CultureLineSeedItem("entity.ipqcorderline.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.ipqcorderline.materialcode
            new CultureLineSeedItem("entity.ipqcorderline.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.ipqcorderline.materialcode
            new CultureLineSeedItem("entity.ipqcorderline.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.ipqcorderline.materialcode
            new CultureLineSeedItem("entity.ipqcorderline.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.ipqcorderline.materialdescription
            new CultureLineSeedItem("entity.ipqcorderline.materialdescription", "en-US", "物料描述_us", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.ipqcorderline.materialdescription
            new CultureLineSeedItem("entity.ipqcorderline.materialdescription", "ja-JP", "物料描述_jp", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.ipqcorderline.materialdescription
            new CultureLineSeedItem("entity.ipqcorderline.materialdescription", "zh-CN", "物料描述", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),
            // entity.ipqcorderline.materialdescription
            new CultureLineSeedItem("entity.ipqcorderline.materialdescription", "zh-HK", "物料描述_hk", "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）"),

            // entity.ipqcorderline.prodbatch
            new CultureLineSeedItem("entity.ipqcorderline.prodbatch", "en-US", "批次号_us", "批次号"),
            // entity.ipqcorderline.prodbatch
            new CultureLineSeedItem("entity.ipqcorderline.prodbatch", "ja-JP", "批次号_jp", "批次号"),
            // entity.ipqcorderline.prodbatch
            new CultureLineSeedItem("entity.ipqcorderline.prodbatch", "zh-CN", "批次号", "批次号"),
            // entity.ipqcorderline.prodbatch
            new CultureLineSeedItem("entity.ipqcorderline.prodbatch", "zh-HK", "批次号_hk", "批次号"),

            // entity.ipqcorderline.productionquantity
            new CultureLineSeedItem("entity.ipqcorderline.productionquantity", "en-US", "生产数量_us", "生产数量"),
            // entity.ipqcorderline.productionquantity
            new CultureLineSeedItem("entity.ipqcorderline.productionquantity", "ja-JP", "生产数量_jp", "生产数量"),
            // entity.ipqcorderline.productionquantity
            new CultureLineSeedItem("entity.ipqcorderline.productionquantity", "zh-CN", "生产数量", "生产数量"),
            // entity.ipqcorderline.productionquantity
            new CultureLineSeedItem("entity.ipqcorderline.productionquantity", "zh-HK", "生产数量_hk", "生产数量"),

            // entity.ipqcorderline.standardcode
            new CultureLineSeedItem("entity.ipqcorderline.standardcode", "en-US", "检验标准编码_us", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.ipqcorderline.standardcode
            new CultureLineSeedItem("entity.ipqcorderline.standardcode", "ja-JP", "检验标准编码_jp", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.ipqcorderline.standardcode
            new CultureLineSeedItem("entity.ipqcorderline.standardcode", "zh-CN", "检验标准编码", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),
            // entity.ipqcorderline.standardcode
            new CultureLineSeedItem("entity.ipqcorderline.standardcode", "zh-HK", "检验标准编码_hk", "检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）"),

            // entity.ipqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.ipqcorderline.samplingschemecode", "en-US", "抽样方案编码_us", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.ipqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.ipqcorderline.samplingschemecode", "ja-JP", "抽样方案编码_jp", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.ipqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.ipqcorderline.samplingschemecode", "zh-CN", "抽样方案编码", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),
            // entity.ipqcorderline.samplingschemecode
            new CultureLineSeedItem("entity.ipqcorderline.samplingschemecode", "zh-HK", "抽样方案编码_hk", "抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）"),

            // entity.ipqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.ipqcorderline.inspectionmethod", "en-US", "检验方式_us", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),
            // entity.ipqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.ipqcorderline.inspectionmethod", "ja-JP", "检验方式_jp", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),
            // entity.ipqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.ipqcorderline.inspectionmethod", "zh-CN", "检验方式", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),
            // entity.ipqcorderline.inspectionmethod
            new CultureLineSeedItem("entity.ipqcorderline.inspectionmethod", "zh-HK", "检验方式_hk", "检验方式（0=免检，1=减量，2=正常，3=加严，4=全检）"),

            // entity.ipqcorderline.samplequantity
            new CultureLineSeedItem("entity.ipqcorderline.samplequantity", "en-US", "抽样数量_us", "抽样数量"),
            // entity.ipqcorderline.samplequantity
            new CultureLineSeedItem("entity.ipqcorderline.samplequantity", "ja-JP", "抽样数量_jp", "抽样数量"),
            // entity.ipqcorderline.samplequantity
            new CultureLineSeedItem("entity.ipqcorderline.samplequantity", "zh-CN", "抽样数量", "抽样数量"),
            // entity.ipqcorderline.samplequantity
            new CultureLineSeedItem("entity.ipqcorderline.samplequantity", "zh-HK", "抽样数量_hk", "抽样数量"),

            // entity.ipqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.qualifiedquantity", "en-US", "合格数量_us", "合格数量"),
            // entity.ipqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.qualifiedquantity", "ja-JP", "合格数量_jp", "合格数量"),
            // entity.ipqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.qualifiedquantity", "zh-CN", "合格数量", "合格数量"),
            // entity.ipqcorderline.qualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.qualifiedquantity", "zh-HK", "合格数量_hk", "合格数量"),

            // entity.ipqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.unqualifiedquantity", "en-US", "不合格数量_us", "不合格数量"),
            // entity.ipqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.unqualifiedquantity", "ja-JP", "不合格数量_jp", "不合格数量"),
            // entity.ipqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.unqualifiedquantity", "zh-CN", "不合格数量", "不合格数量"),
            // entity.ipqcorderline.unqualifiedquantity
            new CultureLineSeedItem("entity.ipqcorderline.unqualifiedquantity", "zh-HK", "不合格数量_hk", "不合格数量"),

            // entity.ipqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderline.inspectionreturnquantity", "en-US", "验退数量_us", "验退数量"),
            // entity.ipqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderline.inspectionreturnquantity", "ja-JP", "验退数量_jp", "验退数量"),
            // entity.ipqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderline.inspectionreturnquantity", "zh-CN", "验退数量", "验退数量"),
            // entity.ipqcorderline.inspectionreturnquantity
            new CultureLineSeedItem("entity.ipqcorderline.inspectionreturnquantity", "zh-HK", "验退数量_hk", "验退数量"),

            // entity.ipqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.ipqcorderline.sampleserialcode", "en-US", "抽检序列号_us", "抽检序列号"),
            // entity.ipqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.ipqcorderline.sampleserialcode", "ja-JP", "抽检序列号_jp", "抽检序列号"),
            // entity.ipqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.ipqcorderline.sampleserialcode", "zh-CN", "抽检序列号", "抽检序列号"),
            // entity.ipqcorderline.sampleserialcode
            new CultureLineSeedItem("entity.ipqcorderline.sampleserialcode", "zh-HK", "抽检序列号_hk", "抽检序列号"),

            // entity.ipqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondescription", "en-US", "检验说明_us", "检验说明"),
            // entity.ipqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondescription", "ja-JP", "检验说明_jp", "检验说明"),
            // entity.ipqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondescription", "zh-CN", "检验说明", "检验说明"),
            // entity.ipqcorderline.inspectiondescription
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondescription", "zh-HK", "检验说明_hk", "检验说明"),

            // entity.ipqcorderline.inspectorid
            new CultureLineSeedItem("entity.ipqcorderline.inspectorid", "en-US", "检验员ID_us", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.ipqcorderline.inspectorid
            new CultureLineSeedItem("entity.ipqcorderline.inspectorid", "ja-JP", "检验员ID_jp", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.ipqcorderline.inspectorid
            new CultureLineSeedItem("entity.ipqcorderline.inspectorid", "zh-CN", "检验员ID", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.ipqcorderline.inspectorid
            new CultureLineSeedItem("entity.ipqcorderline.inspectorid", "zh-HK", "检验员ID_hk", "检验员（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.ipqcorderline.inspectorname
            new CultureLineSeedItem("entity.ipqcorderline.inspectorname", "en-US", "检验员名称_us", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.ipqcorderline.inspectorname
            new CultureLineSeedItem("entity.ipqcorderline.inspectorname", "ja-JP", "检验员名称_jp", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.ipqcorderline.inspectorname
            new CultureLineSeedItem("entity.ipqcorderline.inspectorname", "zh-CN", "检验员名称", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.ipqcorderline.inspectorname
            new CultureLineSeedItem("entity.ipqcorderline.inspectorname", "zh-HK", "检验员名称_hk", "检验员名称（冗余：按 InspectorId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.ipqcorderline.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondate", "en-US", "检验日期_us", "检验日期"),
            // entity.ipqcorderline.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondate", "ja-JP", "检验日期_jp", "检验日期"),
            // entity.ipqcorderline.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondate", "zh-CN", "检验日期", "检验日期"),
            // entity.ipqcorderline.inspectiondate
            new CultureLineSeedItem("entity.ipqcorderline.inspectiondate", "zh-HK", "检验日期_hk", "检验日期"),

            // entity.ipqcorderline.judgestatus
            new CultureLineSeedItem("entity.ipqcorderline.judgestatus", "en-US", "判定状态_us", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),
            // entity.ipqcorderline.judgestatus
            new CultureLineSeedItem("entity.ipqcorderline.judgestatus", "ja-JP", "判定状态_jp", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),
            // entity.ipqcorderline.judgestatus
            new CultureLineSeedItem("entity.ipqcorderline.judgestatus", "zh-CN", "判定状态", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),
            // entity.ipqcorderline.judgestatus
            new CultureLineSeedItem("entity.ipqcorderline.judgestatus", "zh-HK", "判定状态_hk", "判定状态（0=待判定，1=合格，2=不合格，3=让步接收，4=返工）"),

            // entity.ipqcorderline.isobsolete
            new CultureLineSeedItem("entity.ipqcorderline.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ipqcorderline.isobsolete
            new CultureLineSeedItem("entity.ipqcorderline.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ipqcorderline.isobsolete
            new CultureLineSeedItem("entity.ipqcorderline.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ipqcorderline.isobsolete
            new CultureLineSeedItem("entity.ipqcorderline.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.ipqcorderline.order
            new CultureLineSeedItem("entity.ipqcorderline.order", "en-US", "IPQC检验单_us", "IPQC检验单（主表）"),
            // entity.ipqcorderline.order
            new CultureLineSeedItem("entity.ipqcorderline.order", "ja-JP", "IPQC检验单_jp", "IPQC检验单（主表）"),
            // entity.ipqcorderline.order
            new CultureLineSeedItem("entity.ipqcorderline.order", "zh-CN", "IPQC检验单", "IPQC检验单（主表）"),
            // entity.ipqcorderline.order
            new CultureLineSeedItem("entity.ipqcorderline.order", "zh-HK", "IPQC检验单_hk", "IPQC检验单（主表）"),

            // entity.ipqcorderline.defecthandlings
            new CultureLineSeedItem("entity.ipqcorderline.defecthandlings", "en-US", "不良处理记录列表_us", "不良处理记录列表（主子表关系）"),
            // entity.ipqcorderline.defecthandlings
            new CultureLineSeedItem("entity.ipqcorderline.defecthandlings", "ja-JP", "不良处理记录列表_jp", "不良处理记录列表（主子表关系）"),
            // entity.ipqcorderline.defecthandlings
            new CultureLineSeedItem("entity.ipqcorderline.defecthandlings", "zh-CN", "不良处理记录列表", "不良处理记录列表（主子表关系）"),
            // entity.ipqcorderline.defecthandlings
            new CultureLineSeedItem("entity.ipqcorderline.defecthandlings", "zh-HK", "不良处理记录列表_hk", "不良处理记录列表（主子表关系）"),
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
