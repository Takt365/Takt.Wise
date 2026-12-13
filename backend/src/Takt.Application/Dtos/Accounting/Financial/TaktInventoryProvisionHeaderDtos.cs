// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktInventoryProvisionHeaderDtos.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：InventoryProvisionHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktInventoryProvisionHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Accounting.Financial;

// ========================================
// InventoryProvisionHeader 响应 DTO
// ========================================

/// <summary>
/// 存货跌价准备计提单据主表（国际通用 IAS 2 Inventories / 中国 CAS《企业会计准则第1号——存货》： 资产负债表日按成本与可变现净值孰低计量；成本高于可变现净值时计提跌价准备； IFRS/CAS 允许在原计提范围内转回；审批态与 ApprovalStatus 对齐）
/// 对应前端 TaktInventoryProvisionHeaderDto
/// 继承 TaktApprovalDtoBase
/// </summary>
public class TaktInventoryProvisionHeaderDto : TaktApprovalDtoBase
{
    /// <summary>
    /// InventoryProvisionHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
    /// </summary>
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 跌价准备标题
    /// </summary>
    public string InventoryProvisionTitle { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）
    /// </summary>
    public DateTime ProvisionDate { get; set; }

    /// <summary>
    /// 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
    /// </summary>
    public int MeasurementBasis { get; set; } = 0;

    /// <summary>
    /// 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
    /// </summary>
    public int ProvisionScope { get; set; } = 0;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货成本金额合计（明细 ExtendedCost 汇总）
    /// </summary>
    public decimal TotalExtendedCost { get; set; }

    /// <summary>
    /// 库龄跌价准备合计（明细 AgingReserve 汇总）
    /// </summary>
    public decimal TotalAgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备合计（明细 NrvReserve 汇总）
    /// </summary>
    public decimal TotalNrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备合计（明细 FinalReserve 汇总）
    /// </summary>
    public decimal TotalFinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
    /// </summary>
    public decimal TotalAdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备合计（明细 BStockReserve 汇总）
    /// </summary>
    public decimal TotalBStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备合计（明细 CStockReserve 汇总）
    /// </summary>
    public decimal TotalCStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（明细 TotalReserve 汇总）
    /// </summary>
    public decimal TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备合计（明细 CurrentReserve 汇总）
    /// </summary>
    public decimal TotalCurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备合计（明细 AddReserveRequired 汇总）
    /// </summary>
    public decimal TotalAddReserveRequired { get; set; }

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    public int InventoryProvisionStatus { get; set; } = 0;

    /// <summary>
    /// 存货跌价准备明细列表（主子表关系）
    /// （子表：TaktInventoryProvisionLine）
    /// </summary>
    public List<TaktInventoryProvisionLineDto>? Lines { get; set; }

}

// ========================================
// InventoryProvisionHeader 查询 DTO
// ========================================

/// <summary>
/// InventoryProvisionHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktInventoryProvisionHeaderQueryDto : TaktPagedQuery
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
    /// 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
    /// </summary>
    public string? InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 跌价准备标题
    /// </summary>
    public string? InventoryProvisionTitle { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）（范围查询-开始）
    /// </summary>
    public DateTime? ProvisionDateStart { get; set; }

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）（范围查询-结束）
    /// </summary>
    public DateTime? ProvisionDateEnd { get; set; }

    /// <summary>
    /// 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
    /// </summary>
    public int? MeasurementBasis { get; set; }

    /// <summary>
    /// 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
    /// </summary>
    public int? ProvisionScope { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货成本金额合计（明细 ExtendedCost 汇总）
    /// </summary>
    public decimal? TotalExtendedCost { get; set; }

    /// <summary>
    /// 库龄跌价准备合计（明细 AgingReserve 汇总）
    /// </summary>
    public decimal? TotalAgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备合计（明细 NrvReserve 汇总）
    /// </summary>
    public decimal? TotalNrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备合计（明细 FinalReserve 汇总）
    /// </summary>
    public decimal? TotalFinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
    /// </summary>
    public decimal? TotalAdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备合计（明细 BStockReserve 汇总）
    /// </summary>
    public decimal? TotalBStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备合计（明细 CStockReserve 汇总）
    /// </summary>
    public decimal? TotalCStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（明细 TotalReserve 汇总）
    /// </summary>
    public decimal? TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备合计（明细 CurrentReserve 汇总）
    /// </summary>
    public decimal? TotalCurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备合计（明细 AddReserveRequired 汇总）
    /// </summary>
    public decimal? TotalAddReserveRequired { get; set; }

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    public int? InventoryProvisionStatus { get; set; }

    /// <summary>
    /// 审批状态（字典 sys_approval_status；与 TaktApprovalEntityBase.ApprovalStatus 一致）
    /// </summary>
    public TaktApprovalStatus? ApprovalStatus { get; set; }

    /// <summary>
    /// 发起人ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? InitiatorId { get; set; }

    /// <summary>
    /// 发起时间（范围查询-开始）
    /// </summary>
    public DateTime? InitiatedAtStart { get; set; }

    /// <summary>
    /// 发起时间（范围查询-结束）
    /// </summary>
    public DateTime? InitiatedAtEnd { get; set; }

    /// <summary>
    /// 最终审批人ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ApprovedBy { get; set; }

    /// <summary>
    /// 最终审批时间（范围查询-开始）
    /// </summary>
    public DateTime? ApprovedAtStart { get; set; }

    /// <summary>
    /// 最终审批时间（范围查询-结束）
    /// </summary>
    public DateTime? ApprovedAtEnd { get; set; }

    /// <summary>
    /// 流程实例 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? FlowInstanceId { get; set; }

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
// 创建InventoryProvisionHeader DTO
// ========================================

/// <summary>
/// 创建InventoryProvisionHeader DTO
/// </summary>
public class TaktInventoryProvisionHeaderCreateDto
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
    /// 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
    /// </summary>
    [Required(ErrorMessage = "跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）不能为空")]
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 跌价准备标题
    /// </summary>
    [Required(ErrorMessage = "跌价准备标题不能为空")]
    public string InventoryProvisionTitle { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM；Length=7；资产负债表日所属期间）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）
    /// </summary>
    public DateTime ProvisionDate { get; set; }

    /// <summary>
    /// 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
    /// </summary>
    public int MeasurementBasis { get; set; } = 0;

    /// <summary>
    /// 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
    /// </summary>
    public int ProvisionScope { get; set; } = 0;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    [Required(ErrorMessage = "币种（字典 accounting_financial_currency_code；ISO 4217）不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货成本金额合计（明细 ExtendedCost 汇总）
    /// </summary>
    public decimal TotalExtendedCost { get; set; }

    /// <summary>
    /// 库龄跌价准备合计（明细 AgingReserve 汇总）
    /// </summary>
    public decimal TotalAgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备合计（明细 NrvReserve 汇总）
    /// </summary>
    public decimal TotalNrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备合计（明细 FinalReserve 汇总）
    /// </summary>
    public decimal TotalFinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
    /// </summary>
    public decimal TotalAdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备合计（明细 BStockReserve 汇总）
    /// </summary>
    public decimal TotalBStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备合计（明细 CStockReserve 汇总）
    /// </summary>
    public decimal TotalCStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（明细 TotalReserve 汇总）
    /// </summary>
    public decimal TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备合计（明细 CurrentReserve 汇总）
    /// </summary>
    public decimal TotalCurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备合计（明细 AddReserveRequired 汇总）
    /// </summary>
    public decimal TotalAddReserveRequired { get; set; }

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    public int InventoryProvisionStatus { get; set; } = 0;

    /// <summary>
    /// 存货跌价准备明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktInventoryProvisionLineCreateDto>? Lines { get; set; }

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
// 更新InventoryProvisionHeader DTO
// ========================================

/// <summary>
/// 更新InventoryProvisionHeader DTO
/// 继承 TaktInventoryProvisionHeaderCreateDto，添加 InventoryProvisionHeaderId 字段
/// </summary>
public class TaktInventoryProvisionHeaderUpdateDto : TaktInventoryProvisionHeaderCreateDto
{
    /// <summary>
    /// InventoryProvisionHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 存货跌价准备明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public new List<TaktInventoryProvisionLineUpdateDto>? Lines { get; set; }

}

// ========================================
// InventoryProvisionHeader 状态 DTO
// ========================================

/// <summary>
/// InventoryProvisionHeader 状态更新 DTO
/// </summary>
public class TaktInventoryProvisionHeaderStatusDto
{
    /// <summary>
    /// InventoryProvisionHeaderID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    [Required(ErrorMessage = "跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）不能为空")]
    public int InventoryProvisionStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// InventoryProvisionHeader 导入模板行 DTO
/// </summary>
public class TaktInventoryProvisionHeaderTemplateDto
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
    /// 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
    /// </summary>
    public string? InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 跌价准备标题
    /// </summary>
    public string? InventoryProvisionTitle { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）
    /// </summary>
    public DateTime? ProvisionDate { get; set; }

    /// <summary>
    /// 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
    /// </summary>
    public int? MeasurementBasis { get; set; }

    /// <summary>
    /// 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
    /// </summary>
    public int? ProvisionScope { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货成本金额合计（明细 ExtendedCost 汇总）
    /// </summary>
    public decimal? TotalExtendedCost { get; set; }

    /// <summary>
    /// 库龄跌价准备合计（明细 AgingReserve 汇总）
    /// </summary>
    public decimal? TotalAgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备合计（明细 NrvReserve 汇总）
    /// </summary>
    public decimal? TotalNrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备合计（明细 FinalReserve 汇总）
    /// </summary>
    public decimal? TotalFinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
    /// </summary>
    public decimal? TotalAdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备合计（明细 BStockReserve 汇总）
    /// </summary>
    public decimal? TotalBStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备合计（明细 CStockReserve 汇总）
    /// </summary>
    public decimal? TotalCStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（明细 TotalReserve 汇总）
    /// </summary>
    public decimal? TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备合计（明细 CurrentReserve 汇总）
    /// </summary>
    public decimal? TotalCurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备合计（明细 AddReserveRequired 汇总）
    /// </summary>
    public decimal? TotalAddReserveRequired { get; set; }

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    public int? InventoryProvisionStatus { get; set; }

    /// <summary>
    /// 存货跌价准备明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktInventoryProvisionLineCreateDto>? Lines { get; set; }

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
/// InventoryProvisionHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktInventoryProvisionHeaderImportDto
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
    /// 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
    /// </summary>
    public string? InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 跌价准备标题
    /// </summary>
    public string? InventoryProvisionTitle { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）
    /// </summary>
    public DateTime? ProvisionDate { get; set; }

    /// <summary>
    /// 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
    /// </summary>
    public int? MeasurementBasis { get; set; }

    /// <summary>
    /// 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
    /// </summary>
    public int? ProvisionScope { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货成本金额合计（明细 ExtendedCost 汇总）
    /// </summary>
    public decimal? TotalExtendedCost { get; set; }

    /// <summary>
    /// 库龄跌价准备合计（明细 AgingReserve 汇总）
    /// </summary>
    public decimal? TotalAgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备合计（明细 NrvReserve 汇总）
    /// </summary>
    public decimal? TotalNrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备合计（明细 FinalReserve 汇总）
    /// </summary>
    public decimal? TotalFinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
    /// </summary>
    public decimal? TotalAdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备合计（明细 BStockReserve 汇总）
    /// </summary>
    public decimal? TotalBStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备合计（明细 CStockReserve 汇总）
    /// </summary>
    public decimal? TotalCStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（明细 TotalReserve 汇总）
    /// </summary>
    public decimal? TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备合计（明细 CurrentReserve 汇总）
    /// </summary>
    public decimal? TotalCurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备合计（明细 AddReserveRequired 汇总）
    /// </summary>
    public decimal? TotalAddReserveRequired { get; set; }

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    public int? InventoryProvisionStatus { get; set; }

    /// <summary>
    /// 存货跌价准备明细列表（主子表关系）（子表，级联保存）
    /// </summary>
    public List<TaktInventoryProvisionLineCreateDto>? Lines { get; set; }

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
/// InventoryProvisionHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktInventoryProvisionHeaderExportDto
{
    /// <summary>
    /// InventoryProvisionHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long InventoryProvisionHeaderId { get; set; }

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
    /// 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
    /// </summary>
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 跌价准备标题
    /// </summary>
    public string InventoryProvisionTitle { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）
    /// </summary>
    public DateTime ProvisionDate { get; set; }

    /// <summary>
    /// 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
    /// </summary>
    public int MeasurementBasis { get; set; } = 0;

    /// <summary>
    /// 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
    /// </summary>
    public int ProvisionScope { get; set; } = 0;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 存货成本金额合计（明细 ExtendedCost 汇总）
    /// </summary>
    public decimal TotalExtendedCost { get; set; }

    /// <summary>
    /// 库龄跌价准备合计（明细 AgingReserve 汇总）
    /// </summary>
    public decimal TotalAgingReserve { get; set; }

    /// <summary>
    /// 可变现净值跌价准备合计（明细 NrvReserve 汇总）
    /// </summary>
    public decimal TotalNrvReserve { get; set; }

    /// <summary>
    /// 最终跌价准备合计（明细 FinalReserve 汇总）
    /// </summary>
    public decimal TotalFinalReserve { get; set; }

    /// <summary>
    /// 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
    /// </summary>
    public decimal TotalAdjustmentsReserve { get; set; }

    /// <summary>
    /// B类跌价准备合计（明细 BStockReserve 汇总）
    /// </summary>
    public decimal TotalBStockReserve { get; set; }

    /// <summary>
    /// C类跌价准备合计（明细 CStockReserve 汇总）
    /// </summary>
    public decimal TotalCStockReserve { get; set; }

    /// <summary>
    /// 跌价准备合计（明细 TotalReserve 汇总）
    /// </summary>
    public decimal TotalReserve { get; set; }

    /// <summary>
    /// 现有跌价准备合计（明细 CurrentReserve 汇总）
    /// </summary>
    public decimal TotalCurrentReserve { get; set; }

    /// <summary>
    /// 应补提跌价准备合计（明细 AddReserveRequired 汇总）
    /// </summary>
    public decimal TotalAddReserveRequired { get; set; }

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    public int InventoryProvisionStatus { get; set; } = 0;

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
