// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Procurement
// 文件名称：TaktSourceOfSupply.cs
// 创建时间：2026-06-15
// 创建人：Takt365(Cursor AI)
// 功能描述：货源清单实体（工厂物料与供应商采购货源；唯一键：物料+行号+供应商）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Procurement;

/// <summary>
/// Takt货源清单实体（公司级；PlantCode=采购工厂；唯一键 Tenant+Company+MaterialCode+LineNumber+SupplierCode；LineNumber 同物料下如 10/20）
/// </summary>
[SugarTable("takt_logistics_procurement_source_of_supply", "货源清单表")]
[SugarIndex("ix_source_of_supply_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_source_of_supply_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_source_of_supply_material_line_supplier_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, nameof(LineNumber), OrderByType.Asc, nameof(SupplierCode), OrderByType.Asc, true)]
[SugarIndex("ix_source_of_supply_plant_material", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, false)]
[SugarIndex("ix_source_of_supply_supplier", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(SupplierCode), OrderByType.Asc, false)]
public class TaktSourceOfSupply : TaktCompanyEntityBase
{
    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料", ColumnDataType = "varchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（同一物料下货源行序号，手输；例：物料 A + 10 + 供应商 H20000，下一供应商 H20001 为 20；与物料、供应商组合唯一）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 供应商（选项 TaktSuppliers/options；DictValue=SupplierCode；Length=10）
    /// </summary>
    [SugarColumn(ColumnName = "supplier_code", ColumnDescription = "供应商", ColumnDataType = "varchar", Length = 10, IsNullable = false)]
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 固定的供应商（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "fixed_supplier", ColumnDescription = "固定的供应商", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int FixedSupplier { get; set; } = 0;

    /// <summary>
    /// 有效起始日
    /// </summary>
    [SugarColumn(ColumnName = "valid_from", ColumnDescription = "有效起始日", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ValidFrom { get; set; } = DateTime.Today;

    /// <summary>
    /// 有效截止日
    /// </summary>
    [SugarColumn(ColumnName = "valid_to", ColumnDescription = "有效截止日", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 采购组织（选项 TaktPlants/options；DictValue=PlantCode；Length=4）
    /// </summary>
    [SugarColumn(ColumnName = "purchasing_organization", ColumnDescription = "采购组织", ColumnDataType = "varchar", Length = 4, IsNullable = true)]
    public string? PurchasingOrganization { get; set; }

    /// <summary>
    /// 采购凭证类别（A=询价 B=申请 F=订单 K=合同 L=计划协议；Length=1）
    /// </summary>
    [SugarColumn(ColumnName = "purchasing_document_category", ColumnDescription = "采购凭证类别", ColumnDataType = "varchar", Length = 1, IsNullable = true)]
    public string? PurchasingDocumentCategory { get; set; }

    /// <summary>
    /// 控制标识（字典 logistics_procurement_control_indicator；0=标准 1=寄售 2=外协 3=管道）
    /// </summary>
    [SugarColumn(ColumnName = "control_indicator", ColumnDescription = "控制标识", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ControlIndicator { get; set; } = 0;

    /// <summary>
    /// 物料计划（字典 logistics_procurement_material_planning；0=资源清单记录与MRP无关 1=与MRP有关的记录 2=与MRP计划表自动生成的计划行有关的记录）
    /// </summary>
    [SugarColumn(ColumnName = "material_planning", ColumnDescription = "物料计划", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int MaterialPlanning { get; set; } = 0;

    /// <summary>
    /// 订单单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；Length=3）
    /// </summary>
    [SugarColumn(ColumnName = "order_unit", ColumnDescription = "订单单位", ColumnDataType = "varchar", Length = 3, IsNullable = true)]
    public string? OrderUnit { get; set; }

    /// <summary>
    /// 逻辑系统（Length=10）
    /// </summary>
    [SugarColumn(ColumnName = "logical_system", ColumnDescription = "逻辑系统", ColumnDataType = "varchar", Length = 10, IsNullable = true)]
    public string? LogicalSystem { get; set; }

    /// <summary>
    /// 特殊库存（字典 logistics_materials_special_stock_type；Length=1）
    /// </summary>
    [SugarColumn(ColumnName = "special_stock", ColumnDescription = "特殊库存", ColumnDataType = "varchar", Length = 1, IsNullable = true)]
    public string? SpecialStock { get; set; }

    /// <summary>
    /// 中心合同（Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "central_contract_code", ColumnDescription = "中心合同", ColumnDataType = "varchar", Length = 20, IsNullable = true)]
    public string? CentralContractCode { get; set; }

    /// <summary>
    /// 中心合同项目（Length=5）
    /// </summary>
    [SugarColumn(ColumnName = "central_contract_item", ColumnDescription = "中心合同项目", ColumnDataType = "varchar", Length = 5, IsNullable = true)]
    public string? CentralContractItem { get; set; }

    /// <summary>
    /// 固定的发货工厂（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "fixed_supplying_plant", ColumnDescription = "固定的发货工厂", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int FixedSupplyingPlant { get; set; } = 0;

    /// <summary>
    /// MPN 物料（选项/制造商物料编码；Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "mpn_material_code", ColumnDescription = "MPN物料", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? MpnMaterialCode { get; set; }

    /// <summary>
    /// 已冻结（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_blocked", ColumnDescription = "已冻结", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsBlocked { get; set; } = 0;

    /// <summary>
    /// 协议（Length=20）
    /// </summary>
    [SugarColumn(ColumnName = "agreement_code", ColumnDescription = "协议", ColumnDataType = "varchar", Length = 20, IsNullable = true)]
    public string? AgreementCode { get; set; }

    /// <summary>
    /// 协议项目（Length=5）
    /// </summary>
    [SugarColumn(ColumnName = "agreement_item", ColumnDescription = "协议项目", ColumnDataType = "varchar", Length = 5, IsNullable = true)]
    public string? AgreementItem { get; set; }

    /// <summary>
    /// 固定协议条款（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "fixed_agreement_terms", ColumnDescription = "固定协议条款", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int FixedAgreementTerms { get; set; } = 0;
}
