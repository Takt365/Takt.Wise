// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesGrossProfitDtos.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesGrossProfit 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSalesGrossProfit 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Sales;

// ========================================
// SalesGrossProfit 响应 DTO
// ========================================

/// <summary>
/// 销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料。金额由业务计算后写入。
/// 对应前端 TaktSalesGrossProfitDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSalesGrossProfitDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SalesGrossProfitID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesGrossProfitId { get; set; }

    /// <summary>
    /// 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品物料（本厂物料编码）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 原币 FOB
    /// </summary>
    public decimal OriginalFobAmount { get; set; }

    /// <summary>
    /// 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
    /// </summary>
    public string OriginalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位 FOB
    /// </summary>
    public decimal LocalFobAmount { get; set; }

    /// <summary>
    /// 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
    /// </summary>
    public string LocalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位移动价格
    /// </summary>
    public decimal LocalMovingPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 汇率（1 单位原币 = ExchangeRate 单位本币）
    /// </summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>
    /// 本币毛利额
    /// </summary>
    public decimal LocalGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal LocalGrossProfitRate { get; set; }

    /// <summary>
    /// 原币 FOB 折本币
    /// </summary>
    public decimal OriginalFobLocalAmount { get; set; }

    /// <summary>
    /// 原币毛利额
    /// </summary>
    public decimal OriginalGrossProfitAmount { get; set; }

    /// <summary>
    /// 原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal OriginalGrossProfitRate { get; set; }

    /// <summary>
    /// 本币与原币毛利额合计
    /// </summary>
    public decimal CombinedGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币与原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal CombinedGrossProfitRate { get; set; }

    /// <summary>
    /// 前回毛利额
    /// </summary>
    public decimal PreviousGrossProfitAmount { get; set; }

    /// <summary>
    /// 环比增减（本币+原币毛利额相对前回毛利额）
    /// </summary>
    public decimal PeriodChangeAmount { get; set; }

    /// <summary>
    /// BOM 成本
    /// </summary>
    public decimal BomCost { get; set; }

    /// <summary>
    /// 本月 FC 台数（预测台数）
    /// </summary>
    public decimal CurrentMonthFcQuantity { get; set; }

    /// <summary>
    /// 剩余 FC 台数（预测台数）
    /// </summary>
    public decimal RemainingFcQuantity { get; set; }

}

// ========================================
// SalesGrossProfit 查询 DTO
// ========================================

/// <summary>
/// SalesGrossProfit 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSalesGrossProfitQueryDto : TaktPagedQuery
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
    /// 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品物料（本厂物料编码）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 原币 FOB
    /// </summary>
    public decimal? OriginalFobAmount { get; set; }

    /// <summary>
    /// 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
    /// </summary>
    public string? OriginalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位 FOB
    /// </summary>
    public decimal? LocalFobAmount { get; set; }

    /// <summary>
    /// 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
    /// </summary>
    public string? LocalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位移动价格
    /// </summary>
    public decimal? LocalMovingPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 汇率（1 单位原币 = ExchangeRate 单位本币）
    /// </summary>
    public decimal? ExchangeRate { get; set; }

    /// <summary>
    /// 本币毛利额
    /// </summary>
    public decimal? LocalGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? LocalGrossProfitRate { get; set; }

    /// <summary>
    /// 原币 FOB 折本币
    /// </summary>
    public decimal? OriginalFobLocalAmount { get; set; }

    /// <summary>
    /// 原币毛利额
    /// </summary>
    public decimal? OriginalGrossProfitAmount { get; set; }

    /// <summary>
    /// 原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? OriginalGrossProfitRate { get; set; }

    /// <summary>
    /// 本币与原币毛利额合计
    /// </summary>
    public decimal? CombinedGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币与原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? CombinedGrossProfitRate { get; set; }

    /// <summary>
    /// 前回毛利额
    /// </summary>
    public decimal? PreviousGrossProfitAmount { get; set; }

    /// <summary>
    /// 环比增减（本币+原币毛利额相对前回毛利额）
    /// </summary>
    public decimal? PeriodChangeAmount { get; set; }

    /// <summary>
    /// BOM 成本
    /// </summary>
    public decimal? BomCost { get; set; }

    /// <summary>
    /// 本月 FC 台数（预测台数）
    /// </summary>
    public decimal? CurrentMonthFcQuantity { get; set; }

    /// <summary>
    /// 剩余 FC 台数（预测台数）
    /// </summary>
    public decimal? RemainingFcQuantity { get; set; }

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
// 创建SalesGrossProfit DTO
// ========================================

/// <summary>
/// 创建SalesGrossProfit DTO
/// </summary>
public class TaktSalesGrossProfitCreateDto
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
    /// 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品物料（本厂物料编码）
    /// </summary>
    [Required(ErrorMessage = "成品物料（本厂物料编码）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    [Required(ErrorMessage = "物料描述不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    [Required(ErrorMessage = "机种编码不能为空")]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
    /// </summary>
    [Required(ErrorMessage = "物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）不能为空")]
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    [Required(ErrorMessage = "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）不能为空")]
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 原币 FOB
    /// </summary>
    public decimal OriginalFobAmount { get; set; }

    /// <summary>
    /// 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
    /// </summary>
    [Required(ErrorMessage = "原币（字典 accounting_financial_currency_code；DictValue=USD 等）不能为空")]
    public string OriginalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位 FOB
    /// </summary>
    public decimal LocalFobAmount { get; set; }

    /// <summary>
    /// 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
    /// </summary>
    [Required(ErrorMessage = "本币（字典 accounting_financial_currency_code；DictValue=CNY 等）不能为空")]
    public string LocalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位移动价格
    /// </summary>
    public decimal LocalMovingPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 汇率（1 单位原币 = ExchangeRate 单位本币）
    /// </summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>
    /// 本币毛利额
    /// </summary>
    public decimal LocalGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal LocalGrossProfitRate { get; set; }

    /// <summary>
    /// 原币 FOB 折本币
    /// </summary>
    public decimal OriginalFobLocalAmount { get; set; }

    /// <summary>
    /// 原币毛利额
    /// </summary>
    public decimal OriginalGrossProfitAmount { get; set; }

    /// <summary>
    /// 原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal OriginalGrossProfitRate { get; set; }

    /// <summary>
    /// 本币与原币毛利额合计
    /// </summary>
    public decimal CombinedGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币与原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal CombinedGrossProfitRate { get; set; }

    /// <summary>
    /// 前回毛利额
    /// </summary>
    public decimal PreviousGrossProfitAmount { get; set; }

    /// <summary>
    /// 环比增减（本币+原币毛利额相对前回毛利额）
    /// </summary>
    public decimal PeriodChangeAmount { get; set; }

    /// <summary>
    /// BOM 成本
    /// </summary>
    public decimal BomCost { get; set; }

    /// <summary>
    /// 本月 FC 台数（预测台数）
    /// </summary>
    public decimal CurrentMonthFcQuantity { get; set; }

    /// <summary>
    /// 剩余 FC 台数（预测台数）
    /// </summary>
    public decimal RemainingFcQuantity { get; set; }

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
// 更新SalesGrossProfit DTO
// ========================================

/// <summary>
/// 更新SalesGrossProfit DTO
/// 继承 TaktSalesGrossProfitCreateDto，添加 SalesGrossProfitId 字段
/// </summary>
public class TaktSalesGrossProfitUpdateDto : TaktSalesGrossProfitCreateDto
{
    /// <summary>
    /// SalesGrossProfitID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesGrossProfitId { get; set; }

}

// ========================================
// SalesGrossProfit 状态 DTO
// ========================================

/// <summary>
/// SalesGrossProfit 状态更新 DTO
/// </summary>
public class TaktSalesGrossProfitStatusDto
{
    /// <summary>
    /// SalesGrossProfitID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesGrossProfitId { get; set; }

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    [Required(ErrorMessage = "停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）不能为空")]
    public string DiscontinuedStatus { get; set; } = string.Empty;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SalesGrossProfit 导入模板行 DTO
/// </summary>
public class TaktSalesGrossProfitTemplateDto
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
    /// 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品物料（本厂物料编码）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 原币 FOB
    /// </summary>
    public decimal? OriginalFobAmount { get; set; }

    /// <summary>
    /// 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
    /// </summary>
    public string? OriginalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位 FOB
    /// </summary>
    public decimal? LocalFobAmount { get; set; }

    /// <summary>
    /// 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
    /// </summary>
    public string? LocalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位移动价格
    /// </summary>
    public decimal? LocalMovingPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 汇率（1 单位原币 = ExchangeRate 单位本币）
    /// </summary>
    public decimal? ExchangeRate { get; set; }

    /// <summary>
    /// 本币毛利额
    /// </summary>
    public decimal? LocalGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? LocalGrossProfitRate { get; set; }

    /// <summary>
    /// 原币 FOB 折本币
    /// </summary>
    public decimal? OriginalFobLocalAmount { get; set; }

    /// <summary>
    /// 原币毛利额
    /// </summary>
    public decimal? OriginalGrossProfitAmount { get; set; }

    /// <summary>
    /// 原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? OriginalGrossProfitRate { get; set; }

    /// <summary>
    /// 本币与原币毛利额合计
    /// </summary>
    public decimal? CombinedGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币与原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? CombinedGrossProfitRate { get; set; }

    /// <summary>
    /// 前回毛利额
    /// </summary>
    public decimal? PreviousGrossProfitAmount { get; set; }

    /// <summary>
    /// 环比增减（本币+原币毛利额相对前回毛利额）
    /// </summary>
    public decimal? PeriodChangeAmount { get; set; }

    /// <summary>
    /// BOM 成本
    /// </summary>
    public decimal? BomCost { get; set; }

    /// <summary>
    /// 本月 FC 台数（预测台数）
    /// </summary>
    public decimal? CurrentMonthFcQuantity { get; set; }

    /// <summary>
    /// 剩余 FC 台数（预测台数）
    /// </summary>
    public decimal? RemainingFcQuantity { get; set; }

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
/// SalesGrossProfit 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSalesGrossProfitImportDto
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
    /// 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品物料（本厂物料编码）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 原币 FOB
    /// </summary>
    public decimal? OriginalFobAmount { get; set; }

    /// <summary>
    /// 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
    /// </summary>
    public string? OriginalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位 FOB
    /// </summary>
    public decimal? LocalFobAmount { get; set; }

    /// <summary>
    /// 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
    /// </summary>
    public string? LocalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位移动价格
    /// </summary>
    public decimal? LocalMovingPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 汇率（1 单位原币 = ExchangeRate 单位本币）
    /// </summary>
    public decimal? ExchangeRate { get; set; }

    /// <summary>
    /// 本币毛利额
    /// </summary>
    public decimal? LocalGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? LocalGrossProfitRate { get; set; }

    /// <summary>
    /// 原币 FOB 折本币
    /// </summary>
    public decimal? OriginalFobLocalAmount { get; set; }

    /// <summary>
    /// 原币毛利额
    /// </summary>
    public decimal? OriginalGrossProfitAmount { get; set; }

    /// <summary>
    /// 原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? OriginalGrossProfitRate { get; set; }

    /// <summary>
    /// 本币与原币毛利额合计
    /// </summary>
    public decimal? CombinedGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币与原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal? CombinedGrossProfitRate { get; set; }

    /// <summary>
    /// 前回毛利额
    /// </summary>
    public decimal? PreviousGrossProfitAmount { get; set; }

    /// <summary>
    /// 环比增减（本币+原币毛利额相对前回毛利额）
    /// </summary>
    public decimal? PeriodChangeAmount { get; set; }

    /// <summary>
    /// BOM 成本
    /// </summary>
    public decimal? BomCost { get; set; }

    /// <summary>
    /// 本月 FC 台数（预测台数）
    /// </summary>
    public decimal? CurrentMonthFcQuantity { get; set; }

    /// <summary>
    /// 剩余 FC 台数（预测台数）
    /// </summary>
    public decimal? RemainingFcQuantity { get; set; }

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
/// SalesGrossProfit 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSalesGrossProfitExportDto
{
    /// <summary>
    /// SalesGrossProfitID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesGrossProfitId { get; set; }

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
    /// 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品物料（本厂物料编码）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 原币 FOB
    /// </summary>
    public decimal OriginalFobAmount { get; set; }

    /// <summary>
    /// 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
    /// </summary>
    public string OriginalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位 FOB
    /// </summary>
    public decimal LocalFobAmount { get; set; }

    /// <summary>
    /// 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
    /// </summary>
    public string LocalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位移动价格
    /// </summary>
    public decimal LocalMovingPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 汇率（1 单位原币 = ExchangeRate 单位本币）
    /// </summary>
    public decimal ExchangeRate { get; set; }

    /// <summary>
    /// 本币毛利额
    /// </summary>
    public decimal LocalGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal LocalGrossProfitRate { get; set; }

    /// <summary>
    /// 原币 FOB 折本币
    /// </summary>
    public decimal OriginalFobLocalAmount { get; set; }

    /// <summary>
    /// 原币毛利额
    /// </summary>
    public decimal OriginalGrossProfitAmount { get; set; }

    /// <summary>
    /// 原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal OriginalGrossProfitRate { get; set; }

    /// <summary>
    /// 本币与原币毛利额合计
    /// </summary>
    public decimal CombinedGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币与原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    public decimal CombinedGrossProfitRate { get; set; }

    /// <summary>
    /// 前回毛利额
    /// </summary>
    public decimal PreviousGrossProfitAmount { get; set; }

    /// <summary>
    /// 环比增减（本币+原币毛利额相对前回毛利额）
    /// </summary>
    public decimal PeriodChangeAmount { get; set; }

    /// <summary>
    /// BOM 成本
    /// </summary>
    public decimal BomCost { get; set; }

    /// <summary>
    /// 本月 FC 台数（预测台数）
    /// </summary>
    public decimal CurrentMonthFcQuantity { get; set; }

    /// <summary>
    /// 剩余 FC 台数（预测台数）
    /// </summary>
    public decimal RemainingFcQuantity { get; set; }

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
