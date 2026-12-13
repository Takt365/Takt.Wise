// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastHeaderDtos.cs
// 创建时间：2026-12-09
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesForecastHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSalesForecastHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mds;

// ========================================
// SalesForecastHeader 响应 DTO
// ========================================

/// <summary>
/// 销售预测主表（公司级）。一张主表对应一个计划版本、一个财年、一个计划月份。 本位货币与采购供应商在主表。产品类别、利润中心、机种、物料在明细。
/// 对应前端 TaktSalesForecastHeaderDto
/// 继承 TaktApprovalDtoBase
/// </summary>
public class TaktSalesForecastHeaderDto : TaktApprovalDtoBase
{
    /// <summary>
    /// SalesForecastHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
    /// </summary>
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划编制日期（与接收日期分离）
    /// </summary>
    public DateTime PlanDate { get; set; }

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）
    /// </summary>
    public DateTime ReceiveDate { get; set; }

    /// <summary>
    /// 财年（如 FY2027。与计划月份一起标识本张主表）
    /// </summary>
    public string FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
    /// </summary>
    public int PlanMonth { get; set; } = 0;

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
    /// </summary>
    public string PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
    /// </summary>
    public string PlanVersionName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品
    /// </summary>
    public string SalesProduct { get; set; } = string.Empty;

    /// <summary>
    /// 计划说明
    /// </summary>
    public string? PlanDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    public int PlanStatus { get; set; } = 0;

    /// <summary>
    /// 销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）
    /// （子表：TaktSalesForecastLine）
    /// </summary>
    public List<TaktSalesForecastLineDto>? Lines { get; set; }

}

// ========================================
// SalesForecastHeader 查询 DTO
// ========================================

/// <summary>
/// SalesForecastHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSalesForecastHeaderQueryDto : TaktPagedQuery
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
    /// 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
    /// </summary>
    public string? SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划编制日期（与接收日期分离）（范围查询-开始）
    /// </summary>
    public DateTime? PlanDateStart { get; set; }

    /// <summary>
    /// 计划编制日期（与接收日期分离）（范围查询-结束）
    /// </summary>
    public DateTime? PlanDateEnd { get; set; }

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）（范围查询-开始）
    /// </summary>
    public DateTime? ReceiveDateStart { get; set; }

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）（范围查询-结束）
    /// </summary>
    public DateTime? ReceiveDateEnd { get; set; }

    /// <summary>
    /// 财年（如 FY2027。与计划月份一起标识本张主表）
    /// </summary>
    public string? FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
    /// </summary>
    public int? PlanMonth { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
    /// </summary>
    public string? PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
    /// </summary>
    public string? PlanVersionName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品
    /// </summary>
    public string? SalesProduct { get; set; } = string.Empty;

    /// <summary>
    /// 计划说明
    /// </summary>
    public string? PlanDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    public int? PlanStatus { get; set; }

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
// 创建SalesForecastHeader DTO
// ========================================

/// <summary>
/// 创建SalesForecastHeader DTO
/// </summary>
public class TaktSalesForecastHeaderCreateDto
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
    /// 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
    /// </summary>
    [Required(ErrorMessage = "销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）不能为空")]
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 计划编制日期（与接收日期分离）
    /// </summary>
    public DateTime PlanDate { get; set; }

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）
    /// </summary>
    public DateTime ReceiveDate { get; set; }

    /// <summary>
    /// 财年（如 FY2027。与计划月份一起标识本张主表）
    /// </summary>
    [Required(ErrorMessage = "财年（如 FY2027。与计划月份一起标识本张主表）不能为空")]
    public string FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
    /// </summary>
    public int PlanMonth { get; set; } = 0;

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    [Required(ErrorMessage = "本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
    /// </summary>
    [Required(ErrorMessage = "供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）不能为空")]
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    [Required(ErrorMessage = "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）不能为空")]
    public string SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
    /// </summary>
    [Required(ErrorMessage = "计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）不能为空")]
    public string PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
    /// </summary>
    [Required(ErrorMessage = "计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）不能为空")]
    public string PlanVersionName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品
    /// </summary>
    [Required(ErrorMessage = "销售产品不能为空")]
    public string SalesProduct { get; set; } = string.Empty;

    /// <summary>
    /// 计划说明
    /// </summary>
    public string? PlanDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    public int PlanStatus { get; set; } = 0;

    /// <summary>
    /// 销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）（子表，级联保存）
    /// </summary>
    public List<TaktSalesForecastLineCreateDto>? Lines { get; set; }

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
// 更新SalesForecastHeader DTO
// ========================================

/// <summary>
/// 更新SalesForecastHeader DTO
/// 继承 TaktSalesForecastHeaderCreateDto，添加 SalesForecastHeaderId 字段
/// </summary>
public class TaktSalesForecastHeaderUpdateDto : TaktSalesForecastHeaderCreateDto
{
    /// <summary>
    /// SalesForecastHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）（子表，级联保存）
    /// </summary>
    public new List<TaktSalesForecastLineUpdateDto>? Lines { get; set; }

}

// ========================================
// SalesForecastHeader 状态 DTO
// ========================================

/// <summary>
/// SalesForecastHeader 状态更新 DTO
/// </summary>
public class TaktSalesForecastHeaderStatusDto
{
    /// <summary>
    /// SalesForecastHeaderID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    [Required(ErrorMessage = "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）不能为空")]
    public int PlanStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SalesForecastHeader 导入模板行 DTO
/// </summary>
public class TaktSalesForecastHeaderTemplateDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
    /// </summary>
    public string? SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划编制日期（与接收日期分离）
    /// </summary>
    public DateTime? PlanDate { get; set; }

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）
    /// </summary>
    public DateTime? ReceiveDate { get; set; }

    /// <summary>
    /// 财年（如 FY2027。与计划月份一起标识本张主表）
    /// </summary>
    public string? FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
    /// </summary>
    public int? PlanMonth { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
    /// </summary>
    public string? PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
    /// </summary>
    public string? PlanVersionName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品
    /// </summary>
    public string? SalesProduct { get; set; } = string.Empty;

    /// <summary>
    /// 计划说明
    /// </summary>
    public string? PlanDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    public int? PlanStatus { get; set; }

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
/// SalesForecastHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSalesForecastHeaderImportDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
    /// </summary>
    public string? SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划编制日期（与接收日期分离）
    /// </summary>
    public DateTime? PlanDate { get; set; }

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）
    /// </summary>
    public DateTime? ReceiveDate { get; set; }

    /// <summary>
    /// 财年（如 FY2027。与计划月份一起标识本张主表）
    /// </summary>
    public string? FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
    /// </summary>
    public int? PlanMonth { get; set; }

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
    /// </summary>
    public string? PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
    /// </summary>
    public string? PlanVersionName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品
    /// </summary>
    public string? SalesProduct { get; set; } = string.Empty;

    /// <summary>
    /// 计划说明
    /// </summary>
    public string? PlanDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    public int? PlanStatus { get; set; }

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
/// SalesForecastHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSalesForecastHeaderExportDto
{
    /// <summary>
    /// SalesForecastHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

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
    /// 销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）
    /// </summary>
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划编制日期（与接收日期分离）
    /// </summary>
    public DateTime PlanDate { get; set; }

    /// <summary>
    /// 接收日期（收到该版销售预测的日期）
    /// </summary>
    public DateTime ReceiveDate { get; set; }

    /// <summary>
    /// 财年（如 FY2027。与计划月份一起标识本张主表）
    /// </summary>
    public string FiscalYear { get; set; } = string.Empty;

    /// <summary>
    /// 计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）
    /// </summary>
    public int PlanMonth { get; set; } = 0;

    /// <summary>
    /// 本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）
    /// </summary>
    public string PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）
    /// </summary>
    public string PlanVersionName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品
    /// </summary>
    public string SalesProduct { get; set; } = string.Empty;

    /// <summary>
    /// 计划说明
    /// </summary>
    public string? PlanDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
    /// </summary>
    public int PlanStatus { get; set; } = 0;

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
