// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Sales
// 文件名称：TaktSalesQuotationHeaderDtos.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesQuotationHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSalesQuotationHeader 生成，请按需审阅）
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
// SalesQuotationHeader 响应 DTO
// ========================================

/// <summary>
/// Takt销售报价实体
/// 对应前端 TaktSalesQuotationHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSalesQuotationHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SalesQuotationID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价编码（唯一索引）
    /// </summary>
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 报价日期
    /// </summary>
    public DateTime QuotationDate { get; set; }

    /// <summary>
    /// 有效起始日（必填；创建缺省取报价日期）
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日（必填；创建缺省取报价日期加一个月再减一天）
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int PlannedDeliveryTime { get; set; } = 30;
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
    /// </summary>
    public string? SalesGroup { get; set; } = string.Empty;

    /// <summary>
    /// 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
    /// </summary>
    public int SalesQuotationType { get; set; } = 0;

    /// <summary>
    /// 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 定价条件编码
    /// </summary>
    public string? PricingConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 报价总数量（基本单位数量）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;


    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 移动材料金额（重算回填）
    /// </summary>
    public decimal QuotationAmountMoving { get; set; }

    /// <summary>
    /// 标准材料金额（重算回填）
    /// </summary>
    public decimal QuotationAmountStandard { get; set; }

    /// <summary>
    /// 采购材料金额（重算回填）
    /// </summary>
    public decimal QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 移动报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountMoving { get; set; }

    /// <summary>
    /// 移动报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountMoving { get; set; }

    /// <summary>
    /// 标准报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountStandard { get; set; }

    /// <summary>
    /// 标准报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountStandard { get; set; }

    /// <summary>
    /// 采购报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountPurchase { get; set; }

    /// <summary>
    /// 采购报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountPurchase { get; set; }

    /// <summary>
    /// 工时费率（元/小时）
    /// </summary>
    public decimal LaborHourRate { get; set; }

    /// <summary>
    /// 制造费率（元/小时）
    /// </summary>
    public decimal ManufacturingHourRate { get; set; }

    /// <summary>
    /// 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
    /// </summary>
    public int HasSalesOrder { get; set; }

    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    public int QuotationStatus { get; set; } = 0;

    /// <summary>
    /// 审批状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int ApprovalStatus { get; set; } = 0;

    /// <summary>
    /// 流程实例 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? FlowInstanceId { get; set; }

    /// <summary>
    /// 销售报价明细列表（主子表关系）
    /// （子表：TaktSalesQuotationProduct）
    /// </summary>
    public List<TaktSalesQuotationProductDto>? Items { get; set; }

    /// <summary>
    /// BOM 构成组件快照（子表 TaktSalesQuotationComponent；挂成品行，详情只读）
    /// </summary>
    public List<TaktSalesQuotationComponentDto>? Components { get; set; }

    /// <summary>
    /// 工序快照（子表 TaktSalesQuotationOperation；挂成品行，详情只读）
    /// </summary>
    public List<TaktSalesQuotationOperationDto>? Operations { get; set; }

    /// <summary>
    /// 模具装备明细（子表 TaktSalesQuotationTooling；挂成品行）
    /// </summary>
    public List<TaktSalesQuotationToolingDto>? Toolings { get; set; }

}

// ========================================
// SalesQuotationHeader 查询 DTO
// ========================================

/// <summary>
/// SalesQuotationHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSalesQuotationHeaderQueryDto : TaktPagedQuery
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
    /// 销售报价编码（唯一索引）
    /// </summary>
    public string? SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 报价日期（范围查询-开始）
    /// </summary>
    public DateTime? QuotationDateStart { get; set; }

    /// <summary>
    /// 报价日期（范围查询-结束）
    /// </summary>
    public DateTime? QuotationDateEnd { get; set; }

    /// <summary>
    /// 有效起始日（范围查询-开始）
    /// </summary>
    public DateTime? ValidFromStart { get; set; }

    /// <summary>
    /// 有效起始日（范围查询-结束）
    /// </summary>
    public DateTime? ValidFromEnd { get; set; }

    /// <summary>
    /// 有效截止日（范围查询-开始）
    /// </summary>
    public DateTime? ValidToStart { get; set; }

    /// <summary>
    /// 有效截止日（范围查询-结束）
    /// </summary>
    public DateTime? ValidToEnd { get; set; }

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int? PlannedDeliveryTime { get; set; }
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    public int? MinOrderQuantity { get; set; }

    /// <summary>
    /// 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
    /// </summary>
    public string? SalesGroup { get; set; } = string.Empty;

    /// <summary>
    /// 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
    /// </summary>
    public int? SalesQuotationType { get; set; }

    /// <summary>
    /// 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 定价条件编码
    /// </summary>
    public string? PricingConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 报价总数量（基本单位数量）
    /// </summary>
    public decimal? TotalQuantity { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
    /// </summary>
    public int? HasSalesOrder { get; set; }

    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    public int? QuotationStatus { get; set; }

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
// 创建SalesQuotationHeader DTO
// ========================================

/// <summary>
/// 创建SalesQuotationHeader DTO
/// </summary>
public class TaktSalesQuotationHeaderCreateDto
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
    /// 销售报价编码（唯一索引；前缀 45 + 8 位序号；创建时由规则 LG-SLS-QUO 生成，非手输）
    /// </summary>
    [Required(ErrorMessage = "销售报价编码（唯一索引）不能为空")]
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（新增时选择销售报价编码规则后取号；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 定价条件编码规则（新增时选择定价条件编码规则后取号；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? PricingConditionNumberingRuleCode { get; set; }

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    [Required(ErrorMessage = "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）不能为空")]
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    [Required(ErrorMessage = "客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）不能为空")]
    public string CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 报价日期
    /// </summary>
    public DateTime QuotationDate { get; set; }

    /// <summary>
    /// 有效起始日（必填；创建缺省取报价日期）
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日（必填；创建缺省取报价日期加一个月再减一天）
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int PlannedDeliveryTime { get; set; } = 30;
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
    /// </summary>
    public string? SalesGroup { get; set; } = string.Empty;

    /// <summary>
    /// 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
    /// </summary>
    public int SalesQuotationType { get; set; } = 0;

    /// <summary>
    /// 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 定价条件编码
    /// </summary>
    public string? PricingConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 报价总数量（基本单位数量）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
    /// </summary>
    [Required(ErrorMessage = "结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;


    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 移动材料金额（重算回填）
    /// </summary>
    public decimal QuotationAmountMoving { get; set; }

    /// <summary>
    /// 标准材料金额（重算回填）
    /// </summary>
    public decimal QuotationAmountStandard { get; set; }

    /// <summary>
    /// 采购材料金额（重算回填）
    /// </summary>
    public decimal QuotationAmountPurchase { get; set; }

    /// <summary>
    /// 移动报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountMoving { get; set; }

    /// <summary>
    /// 移动报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountMoving { get; set; }

    /// <summary>
    /// 标准报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountStandard { get; set; }

    /// <summary>
    /// 标准报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountStandard { get; set; }

    /// <summary>
    /// 采购报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountPurchase { get; set; }

    /// <summary>
    /// 采购报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountPurchase { get; set; }

    /// <summary>
    /// 工时费率（元/小时）
    /// </summary>
    public decimal LaborHourRate { get; set; }

    /// <summary>
    /// 制造费率（元/小时）
    /// </summary>
    public decimal ManufacturingHourRate { get; set; }

    /// <summary>
    /// 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
    /// </summary>
    public int HasSalesOrder { get; set; }

    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    public int QuotationStatus { get; set; } = 0;

    /// <summary>
    /// 销售报价明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesQuotationProductCreateDto>? Items { get; set; }

    /// <summary>
    /// 模具装备明细（按成品行号归属；数量固定为 1）
    /// </summary>
    public List<TaktSalesQuotationToolingSubmitDto>? Toolings { get; set; }

    /// <summary>
    /// 已维护模具装备清单的成品行号（含删空；这些行重算时不再按 BOM 补回）
    /// </summary>
    public List<int>? SubmittedToolingLineNumbers { get; set; }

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
// 更新SalesQuotationHeader DTO
// ========================================

/// <summary>
/// 更新SalesQuotationHeader DTO
/// 继承 TaktSalesQuotationHeaderCreateDto，添加 SalesQuotationHeaderId 字段
/// </summary>
public class TaktSalesQuotationHeaderUpdateDto : TaktSalesQuotationHeaderCreateDto
{
    /// <summary>
    /// SalesQuotationID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 销售报价明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktSalesQuotationProductUpdateDto>? Items { get; set; }

}

// ========================================
// SalesQuotationHeader 状态 DTO
// ========================================

/// <summary>
/// SalesQuotationHeader 状态更新 DTO
/// </summary>
public class TaktSalesQuotationHeaderStatusDto
{
    /// <summary>
    /// SalesQuotationID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    [Required(ErrorMessage = "报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）不能为空")]
    public int QuotationStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SalesQuotationHeader 导入模板行 DTO
/// </summary>
public class TaktSalesQuotationHeaderTemplateDto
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
    /// 销售报价编码（唯一索引）
    /// </summary>
    public string? SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 报价日期
    /// </summary>
    public DateTime? QuotationDate { get; set; }

    /// <summary>
    /// 有效起始日（必填；创建缺省取报价日期）
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日（必填；创建缺省取报价日期加一个月再减一天）
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int PlannedDeliveryTime { get; set; } = 30;
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
    /// </summary>
    public string? SalesGroup { get; set; } = string.Empty;

    /// <summary>
    /// 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
    /// </summary>
    public int SalesQuotationType { get; set; } = 0;

    /// <summary>
    /// 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 定价条件编码
    /// </summary>
    public string? PricingConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 报价总数量（基本单位数量）
    /// </summary>
    public decimal? TotalQuantity { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
    /// </summary>
    public int? HasSalesOrder { get; set; }

    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    public int? QuotationStatus { get; set; }

    /// <summary>
    /// 销售报价明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesQuotationProductCreateDto>? Items { get; set; }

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
/// SalesQuotationHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSalesQuotationHeaderImportDto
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
    /// 销售报价编码（唯一索引）
    /// </summary>
    public string? SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 报价日期
    /// </summary>
    public DateTime? QuotationDate { get; set; }

    /// <summary>
    /// 有效起始日（必填；创建缺省取报价日期）
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日（必填；创建缺省取报价日期加一个月再减一天）
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int PlannedDeliveryTime { get; set; } = 30;
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
    /// </summary>
    public string? SalesGroup { get; set; } = string.Empty;

    /// <summary>
    /// 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
    /// </summary>
    public int SalesQuotationType { get; set; } = 0;

    /// <summary>
    /// 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 定价条件编码
    /// </summary>
    public string? PricingConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 报价总数量（基本单位数量）
    /// </summary>
    public decimal? TotalQuantity { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal? DiscountAmount { get; set; }

    /// <summary>
    /// 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
    /// </summary>
    public int? HasSalesOrder { get; set; }

    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    public int? QuotationStatus { get; set; }

    /// <summary>
    /// 销售报价明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktSalesQuotationProductCreateDto>? Items { get; set; }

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
/// SalesQuotationHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSalesQuotationHeaderExportDto
{
    /// <summary>
    /// SalesQuotationID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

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
    /// 销售报价编码（唯一索引）
    /// </summary>
    public string SalesQuotationCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称1（冗余，与 TaktCustomer.CustomerName1 对齐）
    /// </summary>
    public string CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 报价日期
    /// </summary>
    public DateTime QuotationDate { get; set; }

    /// <summary>
    /// 有效起始日（必填；创建缺省取报价日期）
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日（必填；创建缺省取报价日期加一个月再减一天）
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int PlannedDeliveryTime { get; set; } = 30;
    /// <summary>
    /// 最小起订量（基本单位数量，整数）
    /// </summary>
    public int MinOrderQuantity { get; set; } = 0;

    /// <summary>
    /// 销售组（选项 TaktSalesGroups/options；DictValue=SalesGroupCode）
    /// </summary>
    public string? SalesGroup { get; set; } = string.Empty;

    /// <summary>
    /// 销售报价类型（字典 logistics_order_type；字典组 DictGroup=2；DictValue=0标准报价/1协议报价/2样品报价/3促销报价）
    /// </summary>
    public int SalesQuotationType { get; set; } = 0;

    /// <summary>
    /// 定价过程（字典 logistics_pricing_procedure；DictValue=Z10010～Z91001/ZCAA01/ZVAA97/ZVAA98/ZVAA99；ExtLabel=A；ExtValue=V；默认 Z10010）
    /// </summary>
    public string? PricingProcedure { get; set; } = string.Empty;

    /// <summary>
    /// 定价条件编码
    /// </summary>
    public string? PricingConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 报价总数量（基本单位数量）
    /// </summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>
    /// 折扣金额
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// 结算币种（字典 accounting_financial_currency_code；DictValue=CNY/USD 等；一单一币种）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 税码（选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;


    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 移动报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountMoving { get; set; }

    /// <summary>
    /// 移动报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountMoving { get; set; }

    /// <summary>
    /// 标准报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountStandard { get; set; }

    /// <summary>
    /// 标准报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountStandard { get; set; }

    /// <summary>
    /// 采购报价总金额（重算回填）
    /// </summary>
    public decimal TotalAmountPurchase { get; set; }

    /// <summary>
    /// 采购报价实付金额（重算回填）
    /// </summary>
    public decimal ActualAmountPurchase { get; set; }

    /// <summary>
    /// 是否有销售订单（字典 sys_yes_no；0=否 1=是；创建销售订单后回填）
    /// </summary>
    public int HasSalesOrder { get; set; }

    /// <summary>
    /// 报价状态（字典 logistics_order_status；字典组 DictGroup=2；0=草稿 1=已发送 2=已接受 3=已拒绝 4=已过期 5=已作废）
    /// </summary>
    public int QuotationStatus { get; set; } = 0;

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

/// <summary>
/// 更新成品行利润率（写入 Product.ProfitRate 后触发重算）
/// </summary>
public class TaktSalesQuotationProductProfitDto
{
    /// <summary>销售报价成品行 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationProductId { get; set; }

    /// <summary>利润率（0-100）</summary>
    public decimal ProfitRate { get; set; }
}

/// <summary>
/// 报价转销售订单请求
/// </summary>
public class TaktSalesQuotationConvertToOrderDto
{
    /// <summary>销售报价主表 Id</summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesQuotationHeaderId { get; set; }

    /// <summary>销售订单编码规则（转单固定使用 LG-SLS-ORD，此字段不参与取号）</summary>
    public string NumberingRuleCode { get; set; } = string.Empty;
}

/// <summary>
/// 选中工厂物料后的当期 BOM / 标准工时 / 模具装备预览（不落库）
/// </summary>
public class TaktSalesQuotationMaterialBreakdownDto
{
    /// <summary>物料描述（工厂物料 MaterialDescription）</summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>物料规格（工厂物料 MaterialSpecification）</summary>
    public string MaterialSpecification { get; set; } = string.Empty;

    /// <summary>海关编码（包装物料 HsCode）</summary>
    public string HsCode { get; set; } = string.Empty;

    /// <summary>销售单位（工厂物料 BaseUnit）</summary>
    public string SalesUnit { get; set; } = "PC";

    /// <summary>标准工时合计（分钟；标准工时 ConvertedMinutes，否则 StandardMinutes）</summary>
    public decimal StdMinutes { get; set; }

    /// <summary>标准点数合计（标准工时 StandardShorts）</summary>
    public int StdShorts { get; set; }

    /// <summary>毛重（包装物料 GrossWeight）</summary>
    public decimal GrossWeight { get; set; }

    /// <summary>净重（包装物料 NetWeight）</summary>
    public decimal NetWeight { get; set; }

    /// <summary>重量单位（包装物料 WeightUnit）</summary>
    public string WeightUnit { get; set; } = string.Empty;

    /// <summary>体积（包装物料 BusinessVolume）</summary>
    public decimal Volume { get; set; }

    /// <summary>体积单位（包装物料 VolumeUnit）</summary>
    public string VolumeUnit { get; set; } = string.Empty;

    /// <summary>利润中心（工厂物料 ProfitCenter）</summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>上月最后核算日的 BOM 构成</summary>
    public List<TaktSalesQuotationComponentDto> Components { get; set; } = new();

    /// <summary>当前有效标准工时</summary>
    public List<TaktSalesQuotationOperationDto> Operations { get; set; } = new();

    /// <summary>模具装备清单（组件编码 M/3M/B/E90 开头，批量空、生产相关 X、PCB SECT 空、采购类型 F，按组件编码去重）</summary>
    public List<TaktSalesQuotationToolingDto> Toolings { get; set; } = new();
}

/// <summary>
/// 按机种展开上月成品/半成品、各自 BOM、工序和去重后的模具装备（不落库）
/// </summary>
public class TaktSalesQuotationModelBreakdownDto
{
    /// <summary>机种编码</summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>成品/半成品行（一行对应成本头上的一个产品）</summary>
    public List<TaktSalesQuotationProductDto> Products { get; set; } = new();

    /// <summary>构成当前页（禁止一次返回 10万+ 整树；配合 ComponentTotal 分页）</summary>
    public List<TaktSalesQuotationComponentDto> Components { get; set; } = new();

    /// <summary>构成总行数（整树或仅采购件 F 判定集）</summary>
    public int ComponentTotal { get; set; }

    /// <summary>构成页码（从 1 起）</summary>
    public int ComponentPageIndex { get; set; } = 1;

    /// <summary>构成每页大小</summary>
    public int ComponentPageSize { get; set; } = 100;

    /// <summary>各成品工序，有几行保留几行</summary>
    public List<TaktSalesQuotationOperationDto> Operations { get; set; } = new();

    /// <summary>模具装备（跨成品按模具装备编码去重）</summary>
    public List<TaktSalesQuotationToolingDto> Toolings { get; set; } = new();
}
