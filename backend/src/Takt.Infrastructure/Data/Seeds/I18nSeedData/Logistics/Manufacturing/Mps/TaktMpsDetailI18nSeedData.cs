// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsDetailI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMpsDetail 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps;

/// <summary>
/// TaktMpsDetail 实体国际化翻译种子（键前缀 entity.mpsdetail.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMpsDetailI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMpsDetail 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mpsdetail 实体翻译...", tenantCode);

        foreach (var item in GetMpsDetailTranslations())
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

        TaktLogger.Information("TaktMpsDetail 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMpsDetail 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mpsdetail._self / entity.mpsdetail.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMpsDetailTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mpsdetail._self
            new CultureLineSeedItem("entity.mpsdetail._self", "en-US", "Mps Detail Information_us", "实体名称"),
            // entity.mpsdetail._self
            new CultureLineSeedItem("entity.mpsdetail._self", "ja-JP", "MPS 明细信息_jp", "实体名称"),
            // entity.mpsdetail._self
            new CultureLineSeedItem("entity.mpsdetail._self", "zh-CN", "MPS 明细信息", "实体名称"),
            // entity.mpsdetail._self
            new CultureLineSeedItem("entity.mpsdetail._self", "zh-HK", "MPS 明细信息_hk", "实体名称"),

            // entity.mpsdetail.detailcode
            new CultureLineSeedItem("entity.mpsdetail.detailcode", "en-US", "明细编码_us", "明细编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsdetail.detailcode
            new CultureLineSeedItem("entity.mpsdetail.detailcode", "ja-JP", "明细编码_jp", "明细编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsdetail.detailcode
            new CultureLineSeedItem("entity.mpsdetail.detailcode", "zh-CN", "明细编码", "明细编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsdetail.detailcode
            new CultureLineSeedItem("entity.mpsdetail.detailcode", "zh-HK", "明细编码_hk", "明细编码（租户+公司+工厂内业务唯一）"),

            // entity.mpsdetail.mpscode
            new CultureLineSeedItem("entity.mpsdetail.mpscode", "en-US", "MPS编码_us", "MPS 编码"),
            // entity.mpsdetail.mpscode
            new CultureLineSeedItem("entity.mpsdetail.mpscode", "ja-JP", "MPS编码_jp", "MPS 编码"),
            // entity.mpsdetail.mpscode
            new CultureLineSeedItem("entity.mpsdetail.mpscode", "zh-CN", "MPS编码", "MPS 编码"),
            // entity.mpsdetail.mpscode
            new CultureLineSeedItem("entity.mpsdetail.mpscode", "zh-HK", "MPS编码_hk", "MPS 编码"),

            // entity.mpsdetail.linenumber
            new CultureLineSeedItem("entity.mpsdetail.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.mpsdetail.linenumber
            new CultureLineSeedItem("entity.mpsdetail.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.mpsdetail.linenumber
            new CultureLineSeedItem("entity.mpsdetail.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.mpsdetail.linenumber
            new CultureLineSeedItem("entity.mpsdetail.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.mpsdetail.materialcode
            new CultureLineSeedItem("entity.mpsdetail.materialcode", "en-US", "物料编码_us", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.mpsdetail.materialcode
            new CultureLineSeedItem("entity.mpsdetail.materialcode", "ja-JP", "物料编码_jp", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.mpsdetail.materialcode
            new CultureLineSeedItem("entity.mpsdetail.materialcode", "zh-CN", "物料编码", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.mpsdetail.materialcode
            new CultureLineSeedItem("entity.mpsdetail.materialcode", "zh-HK", "物料编码_hk", "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.mpsdetail.plannedbatch
            new CultureLineSeedItem("entity.mpsdetail.plannedbatch", "en-US", "计划批次_us", "计划批次"),
            // entity.mpsdetail.plannedbatch
            new CultureLineSeedItem("entity.mpsdetail.plannedbatch", "ja-JP", "计划批次_jp", "计划批次"),
            // entity.mpsdetail.plannedbatch
            new CultureLineSeedItem("entity.mpsdetail.plannedbatch", "zh-CN", "计划批次", "计划批次"),
            // entity.mpsdetail.plannedbatch
            new CultureLineSeedItem("entity.mpsdetail.plannedbatch", "zh-HK", "计划批次_hk", "计划批次"),

            // entity.mpsdetail.bucketstart
            new CultureLineSeedItem("entity.mpsdetail.bucketstart", "en-US", "时间桶开始_us", "时间桶开始"),
            // entity.mpsdetail.bucketstart
            new CultureLineSeedItem("entity.mpsdetail.bucketstart", "ja-JP", "时间桶开始_jp", "时间桶开始"),
            // entity.mpsdetail.bucketstart
            new CultureLineSeedItem("entity.mpsdetail.bucketstart", "zh-CN", "时间桶开始", "时间桶开始"),
            // entity.mpsdetail.bucketstart
            new CultureLineSeedItem("entity.mpsdetail.bucketstart", "zh-HK", "时间桶开始_hk", "时间桶开始"),

            // entity.mpsdetail.bucketend
            new CultureLineSeedItem("entity.mpsdetail.bucketend", "en-US", "时间桶结束_us", "时间桶结束"),
            // entity.mpsdetail.bucketend
            new CultureLineSeedItem("entity.mpsdetail.bucketend", "ja-JP", "时间桶结束_jp", "时间桶结束"),
            // entity.mpsdetail.bucketend
            new CultureLineSeedItem("entity.mpsdetail.bucketend", "zh-CN", "时间桶结束", "时间桶结束"),
            // entity.mpsdetail.bucketend
            new CultureLineSeedItem("entity.mpsdetail.bucketend", "zh-HK", "时间桶结束_hk", "时间桶结束"),

            // entity.mpsdetail.grossrequirement
            new CultureLineSeedItem("entity.mpsdetail.grossrequirement", "en-US", "毛需求数量_us", "毛需求数量"),
            // entity.mpsdetail.grossrequirement
            new CultureLineSeedItem("entity.mpsdetail.grossrequirement", "ja-JP", "毛需求数量_jp", "毛需求数量"),
            // entity.mpsdetail.grossrequirement
            new CultureLineSeedItem("entity.mpsdetail.grossrequirement", "zh-CN", "毛需求数量", "毛需求数量"),
            // entity.mpsdetail.grossrequirement
            new CultureLineSeedItem("entity.mpsdetail.grossrequirement", "zh-HK", "毛需求数量_hk", "毛需求数量"),

            // entity.mpsdetail.netrequirement
            new CultureLineSeedItem("entity.mpsdetail.netrequirement", "en-US", "净需求数量_us", "净需求数量"),
            // entity.mpsdetail.netrequirement
            new CultureLineSeedItem("entity.mpsdetail.netrequirement", "ja-JP", "净需求数量_jp", "净需求数量"),
            // entity.mpsdetail.netrequirement
            new CultureLineSeedItem("entity.mpsdetail.netrequirement", "zh-CN", "净需求数量", "净需求数量"),
            // entity.mpsdetail.netrequirement
            new CultureLineSeedItem("entity.mpsdetail.netrequirement", "zh-HK", "净需求数量_hk", "净需求数量"),

            // entity.mpsdetail.plannedorderquantity
            new CultureLineSeedItem("entity.mpsdetail.plannedorderquantity", "en-US", "计划订单数量_us", "计划订单数量"),
            // entity.mpsdetail.plannedorderquantity
            new CultureLineSeedItem("entity.mpsdetail.plannedorderquantity", "ja-JP", "计划订单数量_jp", "计划订单数量"),
            // entity.mpsdetail.plannedorderquantity
            new CultureLineSeedItem("entity.mpsdetail.plannedorderquantity", "zh-CN", "计划订单数量", "计划订单数量"),
            // entity.mpsdetail.plannedorderquantity
            new CultureLineSeedItem("entity.mpsdetail.plannedorderquantity", "zh-HK", "计划订单数量_hk", "计划订单数量"),

            // entity.mpsdetail.atpquantity
            new CultureLineSeedItem("entity.mpsdetail.atpquantity", "en-US", "可承诺量ATP_us", "可承诺量 ATP"),
            // entity.mpsdetail.atpquantity
            new CultureLineSeedItem("entity.mpsdetail.atpquantity", "ja-JP", "可承诺量ATP_jp", "可承诺量 ATP"),
            // entity.mpsdetail.atpquantity
            new CultureLineSeedItem("entity.mpsdetail.atpquantity", "zh-CN", "可承诺量ATP", "可承诺量 ATP"),
            // entity.mpsdetail.atpquantity
            new CultureLineSeedItem("entity.mpsdetail.atpquantity", "zh-HK", "可承诺量ATP_hk", "可承诺量 ATP"),

            // entity.mpsdetail.unitofmeasure
            new CultureLineSeedItem("entity.mpsdetail.unitofmeasure", "en-US", "计量单位_us", "计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）"),
            // entity.mpsdetail.unitofmeasure
            new CultureLineSeedItem("entity.mpsdetail.unitofmeasure", "ja-JP", "计量单位_jp", "计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）"),
            // entity.mpsdetail.unitofmeasure
            new CultureLineSeedItem("entity.mpsdetail.unitofmeasure", "zh-CN", "计量单位", "计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）"),
            // entity.mpsdetail.unitofmeasure
            new CultureLineSeedItem("entity.mpsdetail.unitofmeasure", "zh-HK", "计量单位_hk", "计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）"),

            // entity.mpsdetail.detailstatus
            new CultureLineSeedItem("entity.mpsdetail.detailstatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsdetail.detailstatus
            new CultureLineSeedItem("entity.mpsdetail.detailstatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsdetail.detailstatus
            new CultureLineSeedItem("entity.mpsdetail.detailstatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsdetail.detailstatus
            new CultureLineSeedItem("entity.mpsdetail.detailstatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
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
        cultureLine.ResourceGroup = "Mps";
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
