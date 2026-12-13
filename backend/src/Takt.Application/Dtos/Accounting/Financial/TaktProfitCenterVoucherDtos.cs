// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Financial
// 文件名称：TaktProfitCenterVoucherDtos.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：ProfitCenterVoucher 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktProfitCenterVoucher 生成，请按需审阅）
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
// ProfitCenterVoucher 响应 DTO
// ========================================

/// <summary>
/// 利润中心凭证 一行对应一个工厂、一张凭证的一个序号。名称类字段为冗余快照。
/// 对应前端 TaktProfitCenterVoucherDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktProfitCenterVoucherDto : TaktCompanyDtoBase
{
    /// <summary>
    /// ProfitCenterVoucherID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProfitCenterVoucherId { get; set; }

    /// <summary>
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime PostingDate { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司+工厂内与序号共同唯一）
    /// </summary>
    public string ProfitCenterVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 序号（凭证行号）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
    /// </summary>
    public string ProfitCenterName { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量（基本单位数量）
    /// </summary>
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string TransactionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 参考凭证
    /// </summary>
    public string ReferenceVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 参考序号
    /// </summary>
    public int ReferenceLineNumber { get; set; } = 0;

    /// <summary>
    /// 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
    /// </summary>
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
    /// </summary>
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
    /// </summary>
    public string ProfitCenterVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
    /// </summary>
    public string ProfitCenterVoucherName { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
    /// </summary>
    public string? ProdOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
    /// </summary>
    public string? ProdOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
    /// </summary>
    public string? MovementType { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
    /// </summary>
    public string? PurchaseOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单序号（对应采购订单行 LineNumber）
    /// </summary>
    public int? PurchaseOrderLineNumber { get; set; }

    /// <summary>
    /// 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
    /// </summary>
    public string? SalesOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售订单序号（对应销售订单行 LineNumber）
    /// </summary>
    public int? SalesOrderLineNumber { get; set; }

    /// <summary>
    /// 过帐人
    /// </summary>
    public string PostedBy { get; set; } = string.Empty;

}

// ========================================
// ProfitCenterVoucher 查询 DTO
// ========================================

/// <summary>
/// ProfitCenterVoucher 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktProfitCenterVoucherQueryDto : TaktPagedQuery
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
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）（范围查询-开始）
    /// </summary>
    public DateTime? DocumentDateStart { get; set; }

    /// <summary>
    /// 凭证日期（业务制单日）（范围查询-结束）
    /// </summary>
    public DateTime? DocumentDateEnd { get; set; }

    /// <summary>
    /// 过帐日期（范围查询-开始）
    /// </summary>
    public DateTime? PostingDateStart { get; set; }

    /// <summary>
    /// 过帐日期（范围查询-结束）
    /// </summary>
    public DateTime? PostingDateEnd { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司+工厂内与序号共同唯一）
    /// </summary>
    public string? ProfitCenterVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 序号（凭证行号）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
    /// </summary>
    public string? ProfitCenterName { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量（基本单位数量）
    /// </summary>
    public decimal? TransactionQuantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string? TransactionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal? TransactionAmount { get; set; }

    /// <summary>
    /// 参考凭证
    /// </summary>
    public string? ReferenceVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 参考序号
    /// </summary>
    public int? ReferenceLineNumber { get; set; }

    /// <summary>
    /// 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
    /// </summary>
    public string? AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
    /// </summary>
    public string? ProfitCenterVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
    /// </summary>
    public string? ProfitCenterVoucherName { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
    /// </summary>
    public string? ProdOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
    /// </summary>
    public string? ProdOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
    /// </summary>
    public string? MovementType { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
    /// </summary>
    public string? PurchaseOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单序号（对应采购订单行 LineNumber）
    /// </summary>
    public int? PurchaseOrderLineNumber { get; set; }

    /// <summary>
    /// 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
    /// </summary>
    public string? SalesOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售订单序号（对应销售订单行 LineNumber）
    /// </summary>
    public int? SalesOrderLineNumber { get; set; }

    /// <summary>
    /// 过帐人
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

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
// 创建ProfitCenterVoucher DTO
// ========================================

/// <summary>
/// 创建ProfitCenterVoucher DTO
/// </summary>
public class TaktProfitCenterVoucherCreateDto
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
    /// 会计期间（YYYY-MM）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime PostingDate { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司+工厂内与序号共同唯一）
    /// </summary>
    [Required(ErrorMessage = "凭证编号（租户+公司+工厂内与序号共同唯一）不能为空")]
    public string ProfitCenterVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 序号（凭证行号）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    [Required(ErrorMessage = "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）不能为空")]
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
    /// </summary>
    [Required(ErrorMessage = "利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）不能为空")]
    public string ProfitCenterName { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    [Required(ErrorMessage = "机种编码不能为空")]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    [Required(ErrorMessage = "物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    [Required(ErrorMessage = "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量（基本单位数量）
    /// </summary>
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [Required(ErrorMessage = "基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）不能为空")]
    public string BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    [Required(ErrorMessage = "交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）不能为空")]
    public string TransactionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 参考凭证
    /// </summary>
    [Required(ErrorMessage = "参考凭证不能为空")]
    public string ReferenceVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 参考序号
    /// </summary>
    public int ReferenceLineNumber { get; set; } = 0;

    /// <summary>
    /// 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
    /// </summary>
    [Required(ErrorMessage = "借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）不能为空")]
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
    /// </summary>
    [Required(ErrorMessage = "科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）不能为空")]
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    [Required(ErrorMessage = "科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）不能为空")]
    public string AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
    /// </summary>
    [Required(ErrorMessage = "凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）不能为空")]
    public string ProfitCenterVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
    /// </summary>
    [Required(ErrorMessage = "凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）不能为空")]
    public string ProfitCenterVoucherName { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
    /// </summary>
    public string? ProdOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
    /// </summary>
    public string? ProdOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    [Required(ErrorMessage = "物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）不能为空")]
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
    /// </summary>
    public string? MovementType { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
    /// </summary>
    public string? PurchaseOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单序号（对应采购订单行 LineNumber）
    /// </summary>
    public int? PurchaseOrderLineNumber { get; set; }

    /// <summary>
    /// 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
    /// </summary>
    public string? SalesOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售订单序号（对应销售订单行 LineNumber）
    /// </summary>
    public int? SalesOrderLineNumber { get; set; }

    /// <summary>
    /// 过帐人
    /// </summary>
    [Required(ErrorMessage = "过帐人不能为空")]
    public string PostedBy { get; set; } = string.Empty;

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
// 更新ProfitCenterVoucher DTO
// ========================================

/// <summary>
/// 更新ProfitCenterVoucher DTO
/// 继承 TaktProfitCenterVoucherCreateDto，添加 ProfitCenterVoucherId 字段
/// </summary>
public class TaktProfitCenterVoucherUpdateDto : TaktProfitCenterVoucherCreateDto
{
    /// <summary>
    /// ProfitCenterVoucherID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProfitCenterVoucherId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// ProfitCenterVoucher 导入模板行 DTO
/// </summary>
public class TaktProfitCenterVoucherTemplateDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime? DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime? PostingDate { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司+工厂内与序号共同唯一）
    /// </summary>
    public string? ProfitCenterVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 序号（凭证行号）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
    /// </summary>
    public string? ProfitCenterName { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量（基本单位数量）
    /// </summary>
    public decimal? TransactionQuantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string? TransactionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal? TransactionAmount { get; set; }

    /// <summary>
    /// 参考凭证
    /// </summary>
    public string? ReferenceVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 参考序号
    /// </summary>
    public int? ReferenceLineNumber { get; set; }

    /// <summary>
    /// 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
    /// </summary>
    public string? AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
    /// </summary>
    public string? ProfitCenterVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
    /// </summary>
    public string? ProfitCenterVoucherName { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
    /// </summary>
    public string? ProdOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
    /// </summary>
    public string? ProdOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
    /// </summary>
    public string? MovementType { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
    /// </summary>
    public string? PurchaseOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单序号（对应采购订单行 LineNumber）
    /// </summary>
    public int? PurchaseOrderLineNumber { get; set; }

    /// <summary>
    /// 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
    /// </summary>
    public string? SalesOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售订单序号（对应销售订单行 LineNumber）
    /// </summary>
    public int? SalesOrderLineNumber { get; set; }

    /// <summary>
    /// 过帐人
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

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
/// ProfitCenterVoucher 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktProfitCenterVoucherImportDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime? DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime? PostingDate { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司+工厂内与序号共同唯一）
    /// </summary>
    public string? ProfitCenterVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 序号（凭证行号）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
    /// </summary>
    public string? ProfitCenterName { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量（基本单位数量）
    /// </summary>
    public decimal? TransactionQuantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string? TransactionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal? TransactionAmount { get; set; }

    /// <summary>
    /// 参考凭证
    /// </summary>
    public string? ReferenceVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 参考序号
    /// </summary>
    public int? ReferenceLineNumber { get; set; }

    /// <summary>
    /// 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
    /// </summary>
    public string? DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
    /// </summary>
    public string? AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string? AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
    /// </summary>
    public string? ProfitCenterVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
    /// </summary>
    public string? ProfitCenterVoucherName { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
    /// </summary>
    public string? ProdOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
    /// </summary>
    public string? ProdOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
    /// </summary>
    public string? MovementType { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
    /// </summary>
    public string? PurchaseOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单序号（对应采购订单行 LineNumber）
    /// </summary>
    public int? PurchaseOrderLineNumber { get; set; }

    /// <summary>
    /// 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
    /// </summary>
    public string? SalesOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售订单序号（对应销售订单行 LineNumber）
    /// </summary>
    public int? SalesOrderLineNumber { get; set; }

    /// <summary>
    /// 过帐人
    /// </summary>
    public string? PostedBy { get; set; } = string.Empty;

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
/// ProfitCenterVoucher 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktProfitCenterVoucherExportDto
{
    /// <summary>
    /// ProfitCenterVoucherID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProfitCenterVoucherId { get; set; }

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
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 凭证日期（业务制单日）
    /// </summary>
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// 过帐日期
    /// </summary>
    public DateTime PostingDate { get; set; }

    /// <summary>
    /// 凭证编号（租户+公司+工厂内与序号共同唯一）
    /// </summary>
    public string ProfitCenterVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 序号（凭证行号）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户名称（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）
    /// </summary>
    public string? CustomerName1 { get; set; } = string.Empty;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）
    /// </summary>
    public string? SupplierName1 { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心描述（冗余：按 ProfitCenterCode 取 TaktProfitCenter.ProfitCenterName 联动）
    /// </summary>
    public string ProfitCenterName { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码；选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量（基本单位数量）
    /// </summary>
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 基本单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 交易币种（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）
    /// </summary>
    public string TransactionCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 参考凭证
    /// </summary>
    public string ReferenceVoucherCode { get; set; } = string.Empty;

    /// <summary>
    /// 参考序号
    /// </summary>
    public int ReferenceLineNumber { get; set; } = 0;

    /// <summary>
    /// 借贷方（字典 logistics_accounting_debit_credit；DictValue=H/S；H=贷方 S=借方）
    /// </summary>
    public string DebitCreditIndicator { get; set; } = string.Empty;

    /// <summary>
    /// 科目编码（选项 TaktAccountTitles/options；DictValue=AccountTitleCode；与会计科目同长 50）
    /// </summary>
    public string AccountTitleCode { get; set; } = string.Empty;

    /// <summary>
    /// 科目描述（冗余：按 AccountTitleCode 取 TaktAccountTitle.AccountTitleName 联动）
    /// </summary>
    public string AccountTitleName { get; set; } = string.Empty;

    /// <summary>
    /// 凭证类型（字典 logistics_accounting_document_type；DictValue=AA/AB/…/ZZ）
    /// </summary>
    public string ProfitCenterVoucherType { get; set; } = string.Empty;

    /// <summary>
    /// 凭证名称（冗余：按 ProfitCenterVoucherType 取凭证类型字典项标签联动）
    /// </summary>
    public string ProfitCenterVoucherName { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单类别（字典 logistics_manufacturing_prod_order_type；DictValue=ZDTA/ZDTB 等）
    /// </summary>
    public string? ProdOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 生产工单（选项 TaktProductionOrders/options；DictValue=ProdOrderCode）
    /// </summary>
    public string? ProdOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 移动类型（字典 logistics_materials_movement_type；DictValue=101 等）
    /// </summary>
    public string? MovementType { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单（选项 TaktPurchaseOrderHeaders/options；DictValue=PurchaseOrderCode）
    /// </summary>
    public string? PurchaseOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购订单序号（对应采购订单行 LineNumber）
    /// </summary>
    public int? PurchaseOrderLineNumber { get; set; }

    /// <summary>
    /// 销售订单（选项 TaktSalesOrderHeaders/options；DictValue=SalesOrderCode）
    /// </summary>
    public string? SalesOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售订单序号（对应销售订单行 LineNumber）
    /// </summary>
    public int? SalesOrderLineNumber { get; set; }

    /// <summary>
    /// 过帐人
    /// </summary>
    public string PostedBy { get; set; } = string.Empty;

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
