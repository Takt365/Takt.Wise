// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Operation
// 文件名称：TaktIpqcDefectHandlingI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktIpqcDefectHandling 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktIpqcDefectHandling 实体国际化翻译种子（键前缀 entity.ipqcdefecthandling.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktIpqcDefectHandlingI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktIpqcDefectHandling 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ipqcdefecthandling 实体翻译...", tenantCode);

        foreach (var item in GetIpqcDefectHandlingTranslations())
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

        TaktLogger.Information("TaktIpqcDefectHandling 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktIpqcDefectHandling 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ipqcdefecthandling._self / entity.ipqcdefecthandling.{{field}}；ResourceGroup=Operation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetIpqcDefectHandlingTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ipqcdefecthandling._self
            new CultureLineSeedItem("entity.ipqcdefecthandling._self", "en-US", "Ipqc Defect Handling Information_us", "实体名称"),
            // entity.ipqcdefecthandling._self
            new CultureLineSeedItem("entity.ipqcdefecthandling._self", "ja-JP", "IPQC制程检验不良处理记录信息_jp", "实体名称"),
            // entity.ipqcdefecthandling._self
            new CultureLineSeedItem("entity.ipqcdefecthandling._self", "zh-CN", "IPQC制程检验不良处理记录信息", "实体名称"),
            // entity.ipqcdefecthandling._self
            new CultureLineSeedItem("entity.ipqcdefecthandling._self", "zh-HK", "IPQC制程检验不良处理记录信息_hk", "实体名称"),

            // entity.ipqcdefecthandling.code
            new CultureLineSeedItem("entity.ipqcdefecthandling.code", "en-US", "IPQC不良处理编码_us", "IPQC不良处理编码（前缀 22 + 8 位序号；创建时由规则 LG-QLT-IPQC-DEF 生成，非手输）"),
            // entity.ipqcdefecthandling.code
            new CultureLineSeedItem("entity.ipqcdefecthandling.code", "ja-JP", "IPQC不良处理编码_jp", "IPQC不良处理编码（前缀 22 + 8 位序号；创建时由规则 LG-QLT-IPQC-DEF 生成，非手输）"),
            // entity.ipqcdefecthandling.code
            new CultureLineSeedItem("entity.ipqcdefecthandling.code", "zh-CN", "IPQC不良处理编码", "IPQC不良处理编码（前缀 22 + 8 位序号；创建时由规则 LG-QLT-IPQC-DEF 生成，非手输）"),
            // entity.ipqcdefecthandling.code
            new CultureLineSeedItem("entity.ipqcdefecthandling.code", "zh-HK", "IPQC不良处理编码_hk", "IPQC不良处理编码（前缀 22 + 8 位序号；创建时由规则 LG-QLT-IPQC-DEF 生成，非手输）"),

            // entity.ipqcdefecthandling.ipqcorderlineid
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcorderlineid", "en-US", "IPQC检验单明细ID_us", "IPQC检验单明细 ID（选项 TaktIpqcOrderLines/options；DictValue=Id）"),
            // entity.ipqcdefecthandling.ipqcorderlineid
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcorderlineid", "ja-JP", "IPQC检验单明细ID_jp", "IPQC检验单明细 ID（选项 TaktIpqcOrderLines/options；DictValue=Id）"),
            // entity.ipqcdefecthandling.ipqcorderlineid
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcorderlineid", "zh-CN", "IPQC检验单明细ID", "IPQC检验单明细 ID（选项 TaktIpqcOrderLines/options；DictValue=Id）"),
            // entity.ipqcdefecthandling.ipqcorderlineid
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcorderlineid", "zh-HK", "IPQC检验单明细ID_hk", "IPQC检验单明细 ID（选项 TaktIpqcOrderLines/options；DictValue=Id）"),

            // entity.ipqcdefecthandling.ipqcordercode
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcordercode", "en-US", "IPQC检验单编码_us", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.ipqcdefecthandling.ipqcordercode
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcordercode", "ja-JP", "IPQC检验单编码_jp", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.ipqcdefecthandling.ipqcordercode
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcordercode", "zh-CN", "IPQC检验单编码", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),
            // entity.ipqcdefecthandling.ipqcordercode
            new CultureLineSeedItem("entity.ipqcdefecthandling.ipqcordercode", "zh-HK", "IPQC检验单编码_hk", "IPQC检验单编码（冗余：按对应 Id 取主数据名称联动）"),

            // entity.ipqcdefecthandling.linenumber
            new CultureLineSeedItem("entity.ipqcdefecthandling.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.ipqcdefecthandling.linenumber
            new CultureLineSeedItem("entity.ipqcdefecthandling.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.ipqcdefecthandling.linenumber
            new CultureLineSeedItem("entity.ipqcdefecthandling.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.ipqcdefecthandling.linenumber
            new CultureLineSeedItem("entity.ipqcdefecthandling.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.ipqcdefecthandling.defecttype
            new CultureLineSeedItem("entity.ipqcdefecthandling.defecttype", "en-US", "不良类型_us", "不良类型（0=轻微，1=一般，2=严重，3=致命）"),
            // entity.ipqcdefecthandling.defecttype
            new CultureLineSeedItem("entity.ipqcdefecthandling.defecttype", "ja-JP", "不良类型_jp", "不良类型（0=轻微，1=一般，2=严重，3=致命）"),
            // entity.ipqcdefecthandling.defecttype
            new CultureLineSeedItem("entity.ipqcdefecthandling.defecttype", "zh-CN", "不良类型", "不良类型（0=轻微，1=一般，2=严重，3=致命）"),
            // entity.ipqcdefecthandling.defecttype
            new CultureLineSeedItem("entity.ipqcdefecthandling.defecttype", "zh-HK", "不良类型_hk", "不良类型（0=轻微，1=一般，2=严重，3=致命）"),

            // entity.ipqcdefecthandling.defectcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectcode", "en-US", "不良现象编码_us", "不良现象编码"),
            // entity.ipqcdefecthandling.defectcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectcode", "ja-JP", "不良现象编码_jp", "不良现象编码"),
            // entity.ipqcdefecthandling.defectcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectcode", "zh-CN", "不良现象编码", "不良现象编码"),
            // entity.ipqcdefecthandling.defectcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectcode", "zh-HK", "不良现象编码_hk", "不良现象编码"),

            // entity.ipqcdefecthandling.defectdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectdescription", "en-US", "不良现象描述_us", "不良现象描述"),
            // entity.ipqcdefecthandling.defectdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectdescription", "ja-JP", "不良现象描述_jp", "不良现象描述"),
            // entity.ipqcdefecthandling.defectdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectdescription", "zh-CN", "不良现象描述", "不良现象描述"),
            // entity.ipqcdefecthandling.defectdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectdescription", "zh-HK", "不良现象描述_hk", "不良现象描述"),

            // entity.ipqcdefecthandling.defectquantity
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectquantity", "en-US", "不良数量_us", "不良数量"),
            // entity.ipqcdefecthandling.defectquantity
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectquantity", "ja-JP", "不良数量_jp", "不良数量"),
            // entity.ipqcdefecthandling.defectquantity
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectquantity", "zh-CN", "不良数量", "不良数量"),
            // entity.ipqcdefecthandling.defectquantity
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectquantity", "zh-HK", "不良数量_hk", "不良数量"),

            // entity.ipqcdefecthandling.handlingmethod
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingmethod", "en-US", "处理方式_us", "处理方式（0=返工，1=返修，2=让步接收，3=退货，4=报废，5=挑选使用）"),
            // entity.ipqcdefecthandling.handlingmethod
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingmethod", "ja-JP", "处理方式_jp", "处理方式（0=返工，1=返修，2=让步接收，3=退货，4=报废，5=挑选使用）"),
            // entity.ipqcdefecthandling.handlingmethod
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingmethod", "zh-CN", "处理方式", "处理方式（0=返工，1=返修，2=让步接收，3=退货，4=报废，5=挑选使用）"),
            // entity.ipqcdefecthandling.handlingmethod
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingmethod", "zh-HK", "处理方式_hk", "处理方式（0=返工，1=返修，2=让步接收，3=退货，4=报废，5=挑选使用）"),

            // entity.ipqcdefecthandling.handlingdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingdescription", "en-US", "处理说明_us", "处理说明"),
            // entity.ipqcdefecthandling.handlingdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingdescription", "ja-JP", "处理说明_jp", "处理说明"),
            // entity.ipqcdefecthandling.handlingdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingdescription", "zh-CN", "处理说明", "处理说明"),
            // entity.ipqcdefecthandling.handlingdescription
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingdescription", "zh-HK", "处理说明_hk", "处理说明"),

            // entity.ipqcdefecthandling.responsibledeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptid", "en-US", "责任部门ID_us", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.ipqcdefecthandling.responsibledeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptid", "ja-JP", "责任部门ID_jp", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.ipqcdefecthandling.responsibledeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptid", "zh-CN", "责任部门ID", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.ipqcdefecthandling.responsibledeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptid", "zh-HK", "责任部门ID_hk", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.ipqcdefecthandling.responsibledeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptname", "en-US", "责任部门名称_us", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.ipqcdefecthandling.responsibledeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptname", "ja-JP", "责任部门名称_jp", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.ipqcdefecthandling.responsibledeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptname", "zh-CN", "责任部门名称", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.ipqcdefecthandling.responsibledeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsibledeptname", "zh-HK", "责任部门名称_hk", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.ipqcdefecthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupcode", "en-US", "责任组编码_us", "责任组编码（选项 TaktQualityGroups/options?qualityGroupCategory=3；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupcode", "ja-JP", "责任组编码_jp", "责任组编码（选项 TaktQualityGroups/options?qualityGroupCategory=3；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupcode", "zh-CN", "责任组编码", "责任组编码（选项 TaktQualityGroups/options?qualityGroupCategory=3；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.responsiblegroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupcode", "zh-HK", "责任组编码_hk", "责任组编码（选项 TaktQualityGroups/options?qualityGroupCategory=3；DictValue=QualityGroupCode）"),

            // entity.ipqcdefecthandling.responsiblegroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupname", "en-US", "责任组名称_us", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.responsiblegroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupname", "ja-JP", "责任组名称_jp", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.responsiblegroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupname", "zh-CN", "责任组名称", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.responsiblegroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.responsiblegroupname", "zh-HK", "责任组名称_hk", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),

            // entity.ipqcdefecthandling.handlergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupcode", "en-US", "处理组编码_us", "处理组编码（选项 TaktQualityGroups/options?qualityGroupCategory=4；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.handlergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupcode", "ja-JP", "处理组编码_jp", "处理组编码（选项 TaktQualityGroups/options?qualityGroupCategory=4；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.handlergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupcode", "zh-CN", "处理组编码", "处理组编码（选项 TaktQualityGroups/options?qualityGroupCategory=4；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.handlergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupcode", "zh-HK", "处理组编码_hk", "处理组编码（选项 TaktQualityGroups/options?qualityGroupCategory=4；DictValue=QualityGroupCode）"),

            // entity.ipqcdefecthandling.handlergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupname", "en-US", "处理组名称_us", "处理组名称（冗余：按 HandlerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.handlergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupname", "ja-JP", "处理组名称_jp", "处理组名称（冗余：按 HandlerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.handlergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupname", "zh-CN", "处理组名称", "处理组名称（冗余：按 HandlerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.handlergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlergroupname", "zh-HK", "处理组名称_hk", "处理组名称（冗余：按 HandlerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),

            // entity.ipqcdefecthandling.handlingat
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingat", "en-US", "处理时间_us", "处理时间"),
            // entity.ipqcdefecthandling.handlingat
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingat", "ja-JP", "处理时间_jp", "处理时间"),
            // entity.ipqcdefecthandling.handlingat
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingat", "zh-CN", "处理时间", "处理时间"),
            // entity.ipqcdefecthandling.handlingat
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingat", "zh-HK", "处理时间_hk", "处理时间"),

            // entity.ipqcdefecthandling.verifydeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptid", "en-US", "验证部门ID_us", "验证部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.ipqcdefecthandling.verifydeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptid", "ja-JP", "验证部门ID_jp", "验证部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.ipqcdefecthandling.verifydeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptid", "zh-CN", "验证部门ID", "验证部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.ipqcdefecthandling.verifydeptid
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptid", "zh-HK", "验证部门ID_hk", "验证部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.ipqcdefecthandling.verifydeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptname", "en-US", "验证部门名称_us", "验证部门名称（冗余：按 VerifyDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.ipqcdefecthandling.verifydeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptname", "ja-JP", "验证部门名称_jp", "验证部门名称（冗余：按 VerifyDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.ipqcdefecthandling.verifydeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptname", "zh-CN", "验证部门名称", "验证部门名称（冗余：按 VerifyDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.ipqcdefecthandling.verifydeptname
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifydeptname", "zh-HK", "验证部门名称_hk", "验证部门名称（冗余：按 VerifyDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.ipqcdefecthandling.qualityownergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupcode", "en-US", "质量负责人组编码_us", "质量负责人组编码（选项 TaktQualityGroups/options?qualityGroupCategory=5；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.qualityownergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupcode", "ja-JP", "质量负责人组编码_jp", "质量负责人组编码（选项 TaktQualityGroups/options?qualityGroupCategory=5；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.qualityownergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupcode", "zh-CN", "质量负责人组编码", "质量负责人组编码（选项 TaktQualityGroups/options?qualityGroupCategory=5；DictValue=QualityGroupCode）"),
            // entity.ipqcdefecthandling.qualityownergroupcode
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupcode", "zh-HK", "质量负责人组编码_hk", "质量负责人组编码（选项 TaktQualityGroups/options?qualityGroupCategory=5；DictValue=QualityGroupCode）"),

            // entity.ipqcdefecthandling.qualityownergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupname", "en-US", "质量负责人组名称_us", "质量负责人组名称（冗余：按 QualityOwnerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.qualityownergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupname", "ja-JP", "质量负责人组名称_jp", "质量负责人组名称（冗余：按 QualityOwnerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.qualityownergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupname", "zh-CN", "质量负责人组名称", "质量负责人组名称（冗余：按 QualityOwnerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),
            // entity.ipqcdefecthandling.qualityownergroupname
            new CultureLineSeedItem("entity.ipqcdefecthandling.qualityownergroupname", "zh-HK", "质量负责人组名称_hk", "质量负责人组名称（冗余：按 QualityOwnerGroupCode 取 TaktQualityGroups.QualityGroupName 联动）"),

            // entity.ipqcdefecthandling.verifyat
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifyat", "en-US", "验证时间_us", "验证时间"),
            // entity.ipqcdefecthandling.verifyat
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifyat", "ja-JP", "验证时间_jp", "验证时间"),
            // entity.ipqcdefecthandling.verifyat
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifyat", "zh-CN", "验证时间", "验证时间"),
            // entity.ipqcdefecthandling.verifyat
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifyat", "zh-HK", "验证时间_hk", "验证时间"),

            // entity.ipqcdefecthandling.verifystatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifystatus", "en-US", "验证结果_us", "验证结果（字典 logistics_quality_defect_verify_status；0=待验证 1=合格 2=不合格）"),
            // entity.ipqcdefecthandling.verifystatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifystatus", "ja-JP", "验证结果_jp", "验证结果（字典 logistics_quality_defect_verify_status；0=待验证 1=合格 2=不合格）"),
            // entity.ipqcdefecthandling.verifystatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifystatus", "zh-CN", "验证结果", "验证结果（字典 logistics_quality_defect_verify_status；0=待验证 1=合格 2=不合格）"),
            // entity.ipqcdefecthandling.verifystatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.verifystatus", "zh-HK", "验证结果_hk", "验证结果（字典 logistics_quality_defect_verify_status；0=待验证 1=合格 2=不合格）"),

            // entity.ipqcdefecthandling.correctiveaction
            new CultureLineSeedItem("entity.ipqcdefecthandling.correctiveaction", "en-US", "纠正措施_us", "预防措施/纠正措施"),
            // entity.ipqcdefecthandling.correctiveaction
            new CultureLineSeedItem("entity.ipqcdefecthandling.correctiveaction", "ja-JP", "纠正措施_jp", "预防措施/纠正措施"),
            // entity.ipqcdefecthandling.correctiveaction
            new CultureLineSeedItem("entity.ipqcdefecthandling.correctiveaction", "zh-CN", "纠正措施", "预防措施/纠正措施"),
            // entity.ipqcdefecthandling.correctiveaction
            new CultureLineSeedItem("entity.ipqcdefecthandling.correctiveaction", "zh-HK", "纠正措施_hk", "预防措施/纠正措施"),

            // entity.ipqcdefecthandling.defectimages
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectimages", "en-US", "不良图片_us", "不良图片（JSON格式，存储不良图片URL列表）"),
            // entity.ipqcdefecthandling.defectimages
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectimages", "ja-JP", "不良图片_jp", "不良图片（JSON格式，存储不良图片URL列表）"),
            // entity.ipqcdefecthandling.defectimages
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectimages", "zh-CN", "不良图片", "不良图片（JSON格式，存储不良图片URL列表）"),
            // entity.ipqcdefecthandling.defectimages
            new CultureLineSeedItem("entity.ipqcdefecthandling.defectimages", "zh-HK", "不良图片_hk", "不良图片（JSON格式，存储不良图片URL列表）"),

            // entity.ipqcdefecthandling.attachments
            new CultureLineSeedItem("entity.ipqcdefecthandling.attachments", "en-US", "附件JSON_us", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.ipqcdefecthandling.attachments
            new CultureLineSeedItem("entity.ipqcdefecthandling.attachments", "ja-JP", "附件JSON_jp", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.ipqcdefecthandling.attachments
            new CultureLineSeedItem("entity.ipqcdefecthandling.attachments", "zh-CN", "附件JSON", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.ipqcdefecthandling.attachments
            new CultureLineSeedItem("entity.ipqcdefecthandling.attachments", "zh-HK", "附件JSON_hk", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),

            // entity.ipqcdefecthandling.handlingstatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingstatus", "en-US", "处理状态_us", "处理结果（0=待处理，1=处理中，2=已完成，3=已关闭）"),
            // entity.ipqcdefecthandling.handlingstatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingstatus", "ja-JP", "处理状态_jp", "处理结果（0=待处理，1=处理中，2=已完成，3=已关闭）"),
            // entity.ipqcdefecthandling.handlingstatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingstatus", "zh-CN", "处理状态", "处理结果（0=待处理，1=处理中，2=已完成，3=已关闭）"),
            // entity.ipqcdefecthandling.handlingstatus
            new CultureLineSeedItem("entity.ipqcdefecthandling.handlingstatus", "zh-HK", "处理状态_hk", "处理结果（0=待处理，1=处理中，2=已完成，3=已关闭）"),

            // entity.ipqcdefecthandling.isobsolete
            new CultureLineSeedItem("entity.ipqcdefecthandling.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ipqcdefecthandling.isobsolete
            new CultureLineSeedItem("entity.ipqcdefecthandling.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ipqcdefecthandling.isobsolete
            new CultureLineSeedItem("entity.ipqcdefecthandling.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ipqcdefecthandling.isobsolete
            new CultureLineSeedItem("entity.ipqcdefecthandling.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.ipqcdefecthandling.orderitem
            new CultureLineSeedItem("entity.ipqcdefecthandling.orderitem", "en-US", "IPQC检验单明细_us", "IPQC检验单明细（主表）"),
            // entity.ipqcdefecthandling.orderitem
            new CultureLineSeedItem("entity.ipqcdefecthandling.orderitem", "ja-JP", "IPQC检验单明细_jp", "IPQC检验单明细（主表）"),
            // entity.ipqcdefecthandling.orderitem
            new CultureLineSeedItem("entity.ipqcdefecthandling.orderitem", "zh-CN", "IPQC检验单明细", "IPQC检验单明细（主表）"),
            // entity.ipqcdefecthandling.orderitem
            new CultureLineSeedItem("entity.ipqcdefecthandling.orderitem", "zh-HK", "IPQC检验单明细_hk", "IPQC检验单明细（主表）"),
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
