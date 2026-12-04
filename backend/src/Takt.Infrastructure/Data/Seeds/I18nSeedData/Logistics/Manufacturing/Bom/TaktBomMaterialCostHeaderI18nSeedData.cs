// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktBomMaterialCostHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Bom;

/// <summary>
/// TaktBomMaterialCostHeader 实体国际化翻译种子（键前缀 entity.bommaterialcostheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktBomMaterialCostHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktBomMaterialCostHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 bommaterialcostheader 实体翻译...", tenantCode);

        foreach (var item in GetBomMaterialCostHeaderTranslations())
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

        TaktLogger.Information("TaktBomMaterialCostHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktBomMaterialCostHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.bommaterialcostheader._self / entity.bommaterialcostheader.{{field}}；ResourceGroup=Bom；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetBomMaterialCostHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.bommaterialcostheader._self
            new CultureLineSeedItem("entity.bommaterialcostheader._self", "en-US", "Bom Material Cost Header Information_us", "实体名称"),
            // entity.bommaterialcostheader._self
            new CultureLineSeedItem("entity.bommaterialcostheader._self", "ja-JP", "BOM 物料成本汇总表信息_jp", "实体名称"),
            // entity.bommaterialcostheader._self
            new CultureLineSeedItem("entity.bommaterialcostheader._self", "zh-CN", "BOM 物料成本汇总表信息", "实体名称"),
            // entity.bommaterialcostheader._self
            new CultureLineSeedItem("entity.bommaterialcostheader._self", "zh-HK", "BOM 物料成本汇总表信息_hk", "实体名称"),

            // entity.bommaterialcostheader.modelcode
            new CultureLineSeedItem("entity.bommaterialcostheader.modelcode", "en-US", "机种编码_us", "机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>"),
            // entity.bommaterialcostheader.modelcode
            new CultureLineSeedItem("entity.bommaterialcostheader.modelcode", "ja-JP", "机种编码_jp", "机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>"),
            // entity.bommaterialcostheader.modelcode
            new CultureLineSeedItem("entity.bommaterialcostheader.modelcode", "zh-CN", "机种编码", "机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>"),
            // entity.bommaterialcostheader.modelcode
            new CultureLineSeedItem("entity.bommaterialcostheader.modelcode", "zh-HK", "机种编码_hk", "机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>"),

            // entity.bommaterialcostheader.modelmonthlyaveragecost
            new CultureLineSeedItem("entity.bommaterialcostheader.modelmonthlyaveragecost", "en-US", "机种月成本_us", "机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）"),
            // entity.bommaterialcostheader.modelmonthlyaveragecost
            new CultureLineSeedItem("entity.bommaterialcostheader.modelmonthlyaveragecost", "ja-JP", "机种月成本_jp", "机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）"),
            // entity.bommaterialcostheader.modelmonthlyaveragecost
            new CultureLineSeedItem("entity.bommaterialcostheader.modelmonthlyaveragecost", "zh-CN", "机种月成本", "机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）"),
            // entity.bommaterialcostheader.modelmonthlyaveragecost
            new CultureLineSeedItem("entity.bommaterialcostheader.modelmonthlyaveragecost", "zh-HK", "机种月成本_hk", "机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）"),

            // entity.bommaterialcostheader.materialtype
            new CultureLineSeedItem("entity.bommaterialcostheader.materialtype", "en-US", "物料类型_us", "物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>"),
            // entity.bommaterialcostheader.materialtype
            new CultureLineSeedItem("entity.bommaterialcostheader.materialtype", "ja-JP", "物料类型_jp", "物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>"),
            // entity.bommaterialcostheader.materialtype
            new CultureLineSeedItem("entity.bommaterialcostheader.materialtype", "zh-CN", "物料类型", "物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>"),
            // entity.bommaterialcostheader.materialtype
            new CultureLineSeedItem("entity.bommaterialcostheader.materialtype", "zh-HK", "物料类型_hk", "物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>"),

            // entity.bommaterialcostheader.productcode
            new CultureLineSeedItem("entity.bommaterialcostheader.productcode", "en-US", "产品编码_us", "产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>"),
            // entity.bommaterialcostheader.productcode
            new CultureLineSeedItem("entity.bommaterialcostheader.productcode", "ja-JP", "产品编码_jp", "产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>"),
            // entity.bommaterialcostheader.productcode
            new CultureLineSeedItem("entity.bommaterialcostheader.productcode", "zh-CN", "产品编码", "产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>"),
            // entity.bommaterialcostheader.productcode
            new CultureLineSeedItem("entity.bommaterialcostheader.productcode", "zh-HK", "产品编码_hk", "产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>"),

            // entity.bommaterialcostheader.productdescription
            new CultureLineSeedItem("entity.bommaterialcostheader.productdescription", "en-US", "产品描述_us", "产品描述"),
            // entity.bommaterialcostheader.productdescription
            new CultureLineSeedItem("entity.bommaterialcostheader.productdescription", "ja-JP", "产品描述_jp", "产品描述"),
            // entity.bommaterialcostheader.productdescription
            new CultureLineSeedItem("entity.bommaterialcostheader.productdescription", "zh-CN", "产品描述", "产品描述"),
            // entity.bommaterialcostheader.productdescription
            new CultureLineSeedItem("entity.bommaterialcostheader.productdescription", "zh-HK", "产品描述_hk", "产品描述"),

            // entity.bommaterialcostheader.productmonthlycost
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycost", "en-US", "产品月成本_us", "产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）"),
            // entity.bommaterialcostheader.productmonthlycost
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycost", "ja-JP", "产品月成本_jp", "产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）"),
            // entity.bommaterialcostheader.productmonthlycost
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycost", "zh-CN", "产品月成本", "产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）"),
            // entity.bommaterialcostheader.productmonthlycost
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycost", "zh-HK", "产品月成本_hk", "产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）"),

            // entity.bommaterialcostheader.productmonthlycalculation
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycalculation", "en-US", "产品月计算_us", "产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）"),
            // entity.bommaterialcostheader.productmonthlycalculation
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycalculation", "ja-JP", "产品月计算_jp", "产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）"),
            // entity.bommaterialcostheader.productmonthlycalculation
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycalculation", "zh-CN", "产品月计算", "产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）"),
            // entity.bommaterialcostheader.productmonthlycalculation
            new CultureLineSeedItem("entity.bommaterialcostheader.productmonthlycalculation", "zh-HK", "产品月计算_hk", "产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）"),

            // entity.bommaterialcostheader.latestpurchasecost
            new CultureLineSeedItem("entity.bommaterialcostheader.latestpurchasecost", "en-US", "最近采购成本_us", "最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）"),
            // entity.bommaterialcostheader.latestpurchasecost
            new CultureLineSeedItem("entity.bommaterialcostheader.latestpurchasecost", "ja-JP", "最近采购成本_jp", "最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）"),
            // entity.bommaterialcostheader.latestpurchasecost
            new CultureLineSeedItem("entity.bommaterialcostheader.latestpurchasecost", "zh-CN", "最近采购成本", "最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）"),
            // entity.bommaterialcostheader.latestpurchasecost
            new CultureLineSeedItem("entity.bommaterialcostheader.latestpurchasecost", "zh-HK", "最近采购成本_hk", "最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）"),

            // entity.bommaterialcostheader.standardcost
            new CultureLineSeedItem("entity.bommaterialcostheader.standardcost", "en-US", "标准成本_us", "标准成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(标准价格÷标准价格单位)）"),
            // entity.bommaterialcostheader.standardcost
            new CultureLineSeedItem("entity.bommaterialcostheader.standardcost", "ja-JP", "标准成本_jp", "标准成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(标准价格÷标准价格单位)）"),
            // entity.bommaterialcostheader.standardcost
            new CultureLineSeedItem("entity.bommaterialcostheader.standardcost", "zh-CN", "标准成本", "标准成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(标准价格÷标准价格单位)）"),
            // entity.bommaterialcostheader.standardcost
            new CultureLineSeedItem("entity.bommaterialcostheader.standardcost", "zh-HK", "标准成本_hk", "标准成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(标准价格÷标准价格单位)）"),

            // entity.bommaterialcostheader.currencycode
            new CultureLineSeedItem("entity.bommaterialcostheader.currencycode", "en-US", "币种_us", "币种（字典 accounting_financial_currency_code；如 CNY/USD）"),
            // entity.bommaterialcostheader.currencycode
            new CultureLineSeedItem("entity.bommaterialcostheader.currencycode", "ja-JP", "币种_jp", "币种（字典 accounting_financial_currency_code；如 CNY/USD）"),
            // entity.bommaterialcostheader.currencycode
            new CultureLineSeedItem("entity.bommaterialcostheader.currencycode", "zh-CN", "币种", "币种（字典 accounting_financial_currency_code；如 CNY/USD）"),
            // entity.bommaterialcostheader.currencycode
            new CultureLineSeedItem("entity.bommaterialcostheader.currencycode", "zh-HK", "币种_hk", "币种（字典 accounting_financial_currency_code；如 CNY/USD）"),

            // entity.bommaterialcostheader.periodcode
            new CultureLineSeedItem("entity.bommaterialcostheader.periodcode", "en-US", "会计期间_us", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),
            // entity.bommaterialcostheader.periodcode
            new CultureLineSeedItem("entity.bommaterialcostheader.periodcode", "ja-JP", "会计期间_jp", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),
            // entity.bommaterialcostheader.periodcode
            new CultureLineSeedItem("entity.bommaterialcostheader.periodcode", "zh-CN", "会计期间", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),
            // entity.bommaterialcostheader.periodcode
            new CultureLineSeedItem("entity.bommaterialcostheader.periodcode", "zh-HK", "会计期间_hk", "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）"),

            // entity.bommaterialcostheader.costingdate
            new CultureLineSeedItem("entity.bommaterialcostheader.costingdate", "en-US", "核算日期_us", "核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）"),
            // entity.bommaterialcostheader.costingdate
            new CultureLineSeedItem("entity.bommaterialcostheader.costingdate", "ja-JP", "核算日期_jp", "核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）"),
            // entity.bommaterialcostheader.costingdate
            new CultureLineSeedItem("entity.bommaterialcostheader.costingdate", "zh-CN", "核算日期", "核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）"),
            // entity.bommaterialcostheader.costingdate
            new CultureLineSeedItem("entity.bommaterialcostheader.costingdate", "zh-HK", "核算日期_hk", "核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）"),

            // entity.bommaterialcostheader.lines
            new CultureLineSeedItem("entity.bommaterialcostheader.lines", "en-US", "材料成本明细_us", "材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）"),
            // entity.bommaterialcostheader.lines
            new CultureLineSeedItem("entity.bommaterialcostheader.lines", "ja-JP", "材料成本明细_jp", "材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）"),
            // entity.bommaterialcostheader.lines
            new CultureLineSeedItem("entity.bommaterialcostheader.lines", "zh-CN", "材料成本明细", "材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）"),
            // entity.bommaterialcostheader.lines
            new CultureLineSeedItem("entity.bommaterialcostheader.lines", "zh-HK", "材料成本明细_hk", "材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）"),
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
        cultureLine.ResourceGroup = "Bom";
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
