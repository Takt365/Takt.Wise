// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostHeaderDtos.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：BomMaterialCostHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktBomMaterialCostHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Bom;

// ========================================
// BomMaterialCostHeader 响应 DTO
// ========================================

/// <summary>
/// BOM 物料成本汇总表（由明细按工厂+产品+核算日聚合写入；与明细按产品编码+核算日期关联，子表不存主表 Id） <para>业务唯一键（新增/更新匹配）：TenantCode+CompanyCode+PlantCode+ProductCode+CostingDate；ModelCode/PeriodCode 为业务字段，不参与唯一匹配。</para> <para>软删除：本表 IsDeleted 可为 0/1；列表读隔离不显示已删；合计/重算/机种平均须 includeSoftDeleted 含已删主表。</para>
/// 对应前端 TaktBomMaterialCostHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktBomMaterialCostHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// BomMaterialCostHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long BomMaterialCostHeaderId { get; set; }

    /// <summary>
    /// 机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）
    /// </summary>
    public decimal ModelMonthlyAverageCost { get; set; }

    /// <summary>
    /// 物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// 产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）
    /// </summary>
    public decimal ProductMonthlyCost { get; set; }

    /// <summary>
    /// 产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）
    /// </summary>
    public decimal ProductMonthlyCalculation { get; set; }

    /// <summary>
    /// 最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）
    /// </summary>
    public decimal LatestPurchaseCost { get; set; }

    /// <summary>
    /// 标准成本（5 位小数）
    /// </summary>
    public decimal StandardCost { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；如 CNY/USD）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）
    /// </summary>
    public DateTime CostingDate { get; set; }

    /// <summary>
    /// 材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）
    /// （子表：TaktBomMaterialCostLine）
    /// </summary>
    public List<TaktBomMaterialCostLineDto>? Lines { get; set; }

}

// ========================================
// BomMaterialCostHeader 查询 DTO
// ========================================

/// <summary>
/// BomMaterialCostHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktBomMaterialCostHeaderQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）
    /// </summary>
    public decimal? ModelMonthlyAverageCost { get; set; }

    /// <summary>
    /// 物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>
    /// </summary>
    public string? ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// 产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）
    /// </summary>
    public decimal? ProductMonthlyCost { get; set; }

    /// <summary>
    /// 产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）
    /// </summary>
    public decimal? ProductMonthlyCalculation { get; set; }

    /// <summary>
    /// 最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）
    /// </summary>
    public decimal? LatestPurchaseCost { get; set; }

    /// <summary>
    /// 标准成本（5 位小数）
    /// </summary>
    public decimal? StandardCost { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；如 CNY/USD）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）（范围查询-开始）
    /// </summary>
    public DateTime? CostingDateStart { get; set; }

    /// <summary>
    /// 核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）（范围查询-结束）
    /// </summary>
    public DateTime? CostingDateEnd { get; set; }

    /// <summary>
    /// 创建时间（范围查询-开始）
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间（范围查询-结束）
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注（模糊查询）
    /// </summary>
    public string? Remark { get; set; }
}

// ========================================
// 创建BomMaterialCostHeader DTO
// ========================================

/// <summary>
/// 创建BomMaterialCostHeader DTO
/// </summary>
public class TaktBomMaterialCostHeaderCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>
    /// </summary>
    [Required(ErrorMessage = "机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>不能为空")]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）
    /// </summary>
    public decimal ModelMonthlyAverageCost { get; set; }

    /// <summary>
    /// 物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>
    /// </summary>
    [Required(ErrorMessage = "物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>不能为空")]
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>
    /// </summary>
    [Required(ErrorMessage = "产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>不能为空")]
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    [Required(ErrorMessage = "产品描述不能为空")]
    public string ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// 产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）
    /// </summary>
    public decimal ProductMonthlyCost { get; set; }

    /// <summary>
    /// 产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）
    /// </summary>
    public decimal ProductMonthlyCalculation { get; set; }

    /// <summary>
    /// 最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）
    /// </summary>
    public decimal LatestPurchaseCost { get; set; }

    /// <summary>
    /// 标准成本（5 位小数）
    /// </summary>
    public decimal StandardCost { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；如 CNY/USD）
    /// </summary>
    [Required(ErrorMessage = "币种（字典 accounting_financial_currency_code；如 CNY/USD）不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）
    /// </summary>
    public DateTime CostingDate { get; set; }

    /// <summary>
    /// 材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）（子表，级联保存）
    /// </summary>
    public List<TaktBomMaterialCostLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

// ========================================
// 更新BomMaterialCostHeader DTO
// ========================================

/// <summary>
/// 更新BomMaterialCostHeader DTO
/// 继承 TaktBomMaterialCostHeaderCreateDto，添加 BomMaterialCostHeaderId 字段
/// </summary>
public class TaktBomMaterialCostHeaderUpdateDto : TaktBomMaterialCostHeaderCreateDto
{
    /// <summary>
    /// BomMaterialCostHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long BomMaterialCostHeaderId { get; set; }

    /// <summary>
    /// 材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）（子表，级联保存）
    /// </summary>
    public new List<TaktBomMaterialCostLineUpdateDto>? Lines { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// BomMaterialCostHeader 导入模板行 DTO
/// </summary>
public class TaktBomMaterialCostHeaderTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）
    /// </summary>
    public decimal? ModelMonthlyAverageCost { get; set; }

    /// <summary>
    /// 物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>
    /// </summary>
    public string? ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// 产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）
    /// </summary>
    public decimal? ProductMonthlyCost { get; set; }

    /// <summary>
    /// 产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）
    /// </summary>
    public decimal? ProductMonthlyCalculation { get; set; }

    /// <summary>
    /// 最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）
    /// </summary>
    public decimal? LatestPurchaseCost { get; set; }

    /// <summary>
    /// 标准成本（5 位小数）
    /// </summary>
    public decimal? StandardCost { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；如 CNY/USD）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）
    /// </summary>
    public DateTime? CostingDate { get; set; }

    /// <summary>
    /// 材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）（子表，级联保存）
    /// </summary>
    public List<TaktBomMaterialCostLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

/// <summary>
/// BomMaterialCostHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktBomMaterialCostHeaderImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）
    /// </summary>
    public decimal? ModelMonthlyAverageCost { get; set; }

    /// <summary>
    /// 物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>
    /// </summary>
    public string? ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// 产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）
    /// </summary>
    public decimal? ProductMonthlyCost { get; set; }

    /// <summary>
    /// 产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）
    /// </summary>
    public decimal? ProductMonthlyCalculation { get; set; }

    /// <summary>
    /// 最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）
    /// </summary>
    public decimal? LatestPurchaseCost { get; set; }

    /// <summary>
    /// 标准成本（5 位小数）
    /// </summary>
    public decimal? StandardCost { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；如 CNY/USD）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）
    /// </summary>
    public DateTime? CostingDate { get; set; }

    /// <summary>
    /// 材料成本明细（按产品编码+核算日期关联；同工厂。子表不存主表 Id）（子表，级联保存）
    /// </summary>
    public List<TaktBomMaterialCostLineCreateDto>? Lines { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

// ========================================
// 导出 DTO
// ========================================

/// <summary>
/// BomMaterialCostHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktBomMaterialCostHeaderExportDto
{
    /// <summary>
    /// BomMaterialCostHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long BomMaterialCostHeaderId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码（选项 TaktModelDestinations/model-options；DictValue=ModelCode） <para>分析/成本推移查询栏「机种」下拉：须用 TaktBomCostOptions/model-options（本表 ModelCode 去重，可按 PlantCode/MaterialType 过滤），❌ 勿用 TaktModelDestinations/model-options。</para>
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种月平均材料成本（同工厂+核算月+机种+物料类型下各产品金额算术平均； 固定口径：核算月 &lt; 2026-06 用产品月成本，≥ 2026-06 用产品月计算；比较后有变化才更新并记 ExtField 前后值）
    /// </summary>
    public decimal ModelMonthlyAverageCost { get; set; }

    /// <summary>
    /// 物料类型（存 ROH/HALB/FERT 等码） <para>CRUD 表单：字典 logistics_materials_material_type。</para> <para>分析/推移查询栏：本表 MaterialType 去重 options（TaktBomCostOptions/material-type-options，含全部类型），❌ 勿与 CRUD 字典下拉混用；查询栏可空=不过滤。</para>
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码（父件物料编码；本表业务主键之一） <para>分析/成本推移查询栏「物料」下拉：须用 TaktBomCostOptions/product-options（本表 ProductCode 去重，可按 PlantCode/MaterialType/ModelCode 过滤），❌ 勿用 TaktMaterialPlants/options 或字典 logistics_materials_material_type。</para> <para>导入时 18 位纯数字自动归一化为后 10 位。</para>
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string ProductDescription { get; set; } = string.Empty;

    /// <summary>
    /// 产品月成本（外部系统计算后的月成本；合计/重算/零价回填不得覆盖）
    /// </summary>
    public decimal ProductMonthlyCost { get; set; }

    /// <summary>
    /// 产品月计算（本系统按明细合计：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空；行成本=组件数量×(移动平均价÷移动价格单位) 保留 5 位小数）
    /// </summary>
    public decimal ProductMonthlyCalculation { get; set; }

    /// <summary>
    /// 最近采购成本（与产品月计算同一快照口径：批量标识为空、生产相关=X、PCB SECT 标识为空、采购类型=F、特殊采购类为空、用量 &gt; 0.001；行金额=组件数量×(净价÷采购价格单位)）
    /// </summary>
    public decimal LatestPurchaseCost { get; set; }

    /// <summary>
    /// 标准成本（5 位小数）
    /// </summary>
    public decimal StandardCost { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；如 CNY/USD）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；由核算日期推导；展示/筛选用，不参与唯一匹配）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 核算日期（必须与本次成本合计/重算所用明细 TaktBomMaterialCostLine.CostingDate 一致；与 ProductCode 构成业务唯一键之一）
    /// </summary>
    public DateTime CostingDate { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
