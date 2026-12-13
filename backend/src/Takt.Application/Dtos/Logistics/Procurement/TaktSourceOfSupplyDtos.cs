// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Procurement
// 文件名称：TaktSourceOfSupplyDtos.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Auto Generated)
// 功能描述：SourceOfSupply 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSourceOfSupply 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Procurement;

// ========================================
// SourceOfSupply 响应 DTO
// ========================================

/// <summary>
/// Takt货源清单实体（公司级；PlantCode=采购工厂；唯一键 Tenant+Company+MaterialCode+LineNumber+SupplierCode；LineNumber 同物料下如 10/20）
/// 对应前端 TaktSourceOfSupplyDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSourceOfSupplyDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SourceOfSupplyID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SourceOfSupplyId { get; set; }

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 固定的供应商（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedSupplier { get; set; } = 0;

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
    /// </summary>
    public string? PurchasingOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
    /// </summary>
    public string? PurchasingDocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
    /// </summary>
    public int ControlIndicator { get; set; } = 0;

    /// <summary>
    /// 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
    /// </summary>
    public int MaterialPlanning { get; set; } = 0;

    /// <summary>
    /// 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? OrderUnit { get; set; } = string.Empty;

    /// <summary>
    /// 逻辑系统（Length=10）
    /// </summary>
    public string? LogicalSystem { get; set; } = string.Empty;

    /// <summary>
    /// 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
    /// </summary>
    public string? SpecialStock { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同（Length=20）
    /// </summary>
    public string? CentralContractCode { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同项目（Length=5）
    /// </summary>
    public string? CentralContractItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedSupplyingPlant { get; set; } = 0;

    /// <summary>
    /// MPN 物料（选项/制造商物料编码；Length=40）
    /// </summary>
    public string? MpnMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 已冻结（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsBlocked { get; set; } = 0;

    /// <summary>
    /// 协议（Length=20）
    /// </summary>
    public string? AgreementCode { get; set; } = string.Empty;

    /// <summary>
    /// 协议项目（Length=5）
    /// </summary>
    public string? AgreementItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定协议条款（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedAgreementTerms { get; set; } = 0;

}

// ========================================
// SourceOfSupply 查询 DTO
// ========================================

/// <summary>
/// SourceOfSupply 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSourceOfSupplyQueryDto : TaktPagedQuery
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
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 固定的供应商（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedSupplier { get; set; }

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
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
    /// </summary>
    public string? PurchasingOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
    /// </summary>
    public string? PurchasingDocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
    /// </summary>
    public int? ControlIndicator { get; set; }

    /// <summary>
    /// 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
    /// </summary>
    public int? MaterialPlanning { get; set; }

    /// <summary>
    /// 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? OrderUnit { get; set; } = string.Empty;

    /// <summary>
    /// 逻辑系统（Length=10）
    /// </summary>
    public string? LogicalSystem { get; set; } = string.Empty;

    /// <summary>
    /// 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
    /// </summary>
    public string? SpecialStock { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同（Length=20）
    /// </summary>
    public string? CentralContractCode { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同项目（Length=5）
    /// </summary>
    public string? CentralContractItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedSupplyingPlant { get; set; }

    /// <summary>
    /// MPN 物料（选项/制造商物料编码；Length=40）
    /// </summary>
    public string? MpnMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 已冻结（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsBlocked { get; set; }

    /// <summary>
    /// 协议（Length=20）
    /// </summary>
    public string? AgreementCode { get; set; } = string.Empty;

    /// <summary>
    /// 协议项目（Length=5）
    /// </summary>
    public string? AgreementItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定协议条款（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedAgreementTerms { get; set; }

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
// 创建SourceOfSupply DTO
// ========================================

/// <summary>
/// 创建SourceOfSupply DTO
/// </summary>
public class TaktSourceOfSupplyCreateDto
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
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    [Required(ErrorMessage = "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    [Required(ErrorMessage = "供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）不能为空")]
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 固定的供应商（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedSupplier { get; set; } = 0;

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
    /// </summary>
    public string? PurchasingOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
    /// </summary>
    public string? PurchasingDocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
    /// </summary>
    public int ControlIndicator { get; set; } = 0;

    /// <summary>
    /// 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
    /// </summary>
    public int MaterialPlanning { get; set; } = 0;

    /// <summary>
    /// 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? OrderUnit { get; set; } = string.Empty;

    /// <summary>
    /// 逻辑系统（Length=10）
    /// </summary>
    public string? LogicalSystem { get; set; } = string.Empty;

    /// <summary>
    /// 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
    /// </summary>
    public string? SpecialStock { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同（Length=20）
    /// </summary>
    public string? CentralContractCode { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同项目（Length=5）
    /// </summary>
    public string? CentralContractItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedSupplyingPlant { get; set; } = 0;

    /// <summary>
    /// MPN 物料（选项/制造商物料编码；Length=40）
    /// </summary>
    public string? MpnMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 已冻结（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsBlocked { get; set; } = 0;

    /// <summary>
    /// 协议（Length=20）
    /// </summary>
    public string? AgreementCode { get; set; } = string.Empty;

    /// <summary>
    /// 协议项目（Length=5）
    /// </summary>
    public string? AgreementItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定协议条款（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedAgreementTerms { get; set; } = 0;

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
// 更新SourceOfSupply DTO
// ========================================

/// <summary>
/// 更新SourceOfSupply DTO
/// 继承 TaktSourceOfSupplyCreateDto，添加 SourceOfSupplyId 字段
/// </summary>
public class TaktSourceOfSupplyUpdateDto : TaktSourceOfSupplyCreateDto
{
    /// <summary>
    /// SourceOfSupplyID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SourceOfSupplyId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SourceOfSupply 导入模板行 DTO
/// </summary>
public class TaktSourceOfSupplyTemplateDto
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
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 固定的供应商（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedSupplier { get; set; }

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime? ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime? ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
    /// </summary>
    public string? PurchasingOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
    /// </summary>
    public string? PurchasingDocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
    /// </summary>
    public int? ControlIndicator { get; set; }

    /// <summary>
    /// 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
    /// </summary>
    public int? MaterialPlanning { get; set; }

    /// <summary>
    /// 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? OrderUnit { get; set; } = string.Empty;

    /// <summary>
    /// 逻辑系统（Length=10）
    /// </summary>
    public string? LogicalSystem { get; set; } = string.Empty;

    /// <summary>
    /// 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
    /// </summary>
    public string? SpecialStock { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同（Length=20）
    /// </summary>
    public string? CentralContractCode { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同项目（Length=5）
    /// </summary>
    public string? CentralContractItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedSupplyingPlant { get; set; }

    /// <summary>
    /// MPN 物料（选项/制造商物料编码；Length=40）
    /// </summary>
    public string? MpnMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 已冻结（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsBlocked { get; set; }

    /// <summary>
    /// 协议（Length=20）
    /// </summary>
    public string? AgreementCode { get; set; } = string.Empty;

    /// <summary>
    /// 协议项目（Length=5）
    /// </summary>
    public string? AgreementItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定协议条款（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedAgreementTerms { get; set; }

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
/// SourceOfSupply 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSourceOfSupplyImportDto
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
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string? SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 固定的供应商（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedSupplier { get; set; }

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime? ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime? ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
    /// </summary>
    public string? PurchasingOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
    /// </summary>
    public string? PurchasingDocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
    /// </summary>
    public int? ControlIndicator { get; set; }

    /// <summary>
    /// 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
    /// </summary>
    public int? MaterialPlanning { get; set; }

    /// <summary>
    /// 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? OrderUnit { get; set; } = string.Empty;

    /// <summary>
    /// 逻辑系统（Length=10）
    /// </summary>
    public string? LogicalSystem { get; set; } = string.Empty;

    /// <summary>
    /// 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
    /// </summary>
    public string? SpecialStock { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同（Length=20）
    /// </summary>
    public string? CentralContractCode { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同项目（Length=5）
    /// </summary>
    public string? CentralContractItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedSupplyingPlant { get; set; }

    /// <summary>
    /// MPN 物料（选项/制造商物料编码；Length=40）
    /// </summary>
    public string? MpnMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 已冻结（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? IsBlocked { get; set; }

    /// <summary>
    /// 协议（Length=20）
    /// </summary>
    public string? AgreementCode { get; set; } = string.Empty;

    /// <summary>
    /// 协议项目（Length=5）
    /// </summary>
    public string? AgreementItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定协议条款（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int? FixedAgreementTerms { get; set; }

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
/// SourceOfSupply 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSourceOfSupplyExportDto
{
    /// <summary>
    /// SourceOfSupplyID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SourceOfSupplyId { get; set; }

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
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 固定的供应商（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedSupplier { get; set; } = 0;

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
    /// </summary>
    public string? PurchasingOrganization { get; set; } = string.Empty;

    /// <summary>
    /// 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
    /// </summary>
    public string? PurchasingDocumentCategory { get; set; } = string.Empty;

    /// <summary>
    /// 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
    /// </summary>
    public int ControlIndicator { get; set; } = 0;

    /// <summary>
    /// 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
    /// </summary>
    public int MaterialPlanning { get; set; } = 0;

    /// <summary>
    /// 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    public string? OrderUnit { get; set; } = string.Empty;

    /// <summary>
    /// 逻辑系统（Length=10）
    /// </summary>
    public string? LogicalSystem { get; set; } = string.Empty;

    /// <summary>
    /// 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
    /// </summary>
    public string? SpecialStock { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同（Length=20）
    /// </summary>
    public string? CentralContractCode { get; set; } = string.Empty;

    /// <summary>
    /// 中心合同项目（Length=5）
    /// </summary>
    public string? CentralContractItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedSupplyingPlant { get; set; } = 0;

    /// <summary>
    /// MPN 物料（选项/制造商物料编码；Length=40）
    /// </summary>
    public string? MpnMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 已冻结（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int IsBlocked { get; set; } = 0;

    /// <summary>
    /// 协议（Length=20）
    /// </summary>
    public string? AgreementCode { get; set; } = string.Empty;

    /// <summary>
    /// 协议项目（Length=5）
    /// </summary>
    public string? AgreementItem { get; set; } = string.Empty;

    /// <summary>
    /// 固定协议条款（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    public int FixedAgreementTerms { get; set; } = 0;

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
