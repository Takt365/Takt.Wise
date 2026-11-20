// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Materials
// 文件名称：TaktWarehouseBinLocation.cs
// 创建时间：2026-06-15
// 创建人：Takt365(Cursor AI)
// 功能描述：仓库库位子表实体，定义仓库下存储库位（与序列号入出库 LocationCode 对齐；主表 TaktWarehouseHeader）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Materials;

/// <summary>
/// Takt仓库库位子表实体（公司级；从属于 TaktWarehouseHeader）
/// </summary>
[SugarTable("takt_logistics_materials_warehouse_bin_location", "仓库库位表")]
[SugarIndex("ix_warehouse_bin_location_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_warehouse_bin_location_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_materials_warehouse_bin_location_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(WarehouseCode), OrderByType.Asc, nameof(LocationCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_materials_warehouse_bin_location_line_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(WarehouseHeaderId), OrderByType.Asc, nameof(LineNumber), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_materials_warehouse_bin_location_header_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(WarehouseHeaderId), OrderByType.Asc, false)]
public class TaktWarehouseBinLocation : TaktCompanyEntityBase
{
    /// <summary>
    /// 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "warehouse_header_id", ColumnDescription = "仓库主表ID", ColumnDataType = "bigint", IsNullable = false)]
    public long WarehouseHeaderId { get; set; }
    /// <summary>
    /// 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
    /// </summary>
    [SugarColumn(ColumnName = "warehouse_code", ColumnDescription = "存货地点编码", ColumnDataType = "nvarchar", Length = 4, IsNullable = false)]
    public string WarehouseCode { get; set; } = string.Empty;
    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    [SugarColumn(ColumnName = "line_number", ColumnDescription = "行号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineNumber { get; set; } = 0;
    /// <summary>
    /// 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
    /// </summary>
    [SugarColumn(ColumnName = "location_code", ColumnDescription = "库位编码", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string LocationCode { get; set; } = string.Empty;
    /// <summary>
    /// 库位名称
    /// </summary>
    [SugarColumn(ColumnName = "location_name", ColumnDescription = "库位名称", ColumnDataType = "nvarchar", Length = 100, IsNullable = false)]
    public string LocationName { get; set; } = string.Empty;
    /// <summary>
    /// 库位类型（字典 logistics_materials_bin_location_type）
    /// </summary>
    [SugarColumn(ColumnName = "location_type", ColumnDescription = "库位类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LocationType { get; set; } = 0;
    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    [SugarColumn(ColumnName = "is_built_in", ColumnDescription = "内置", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsBuiltIn { get; set; } = 0;
    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    [SugarColumn(ColumnName = "is_obsolete", ColumnDescription = "是否作废", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 所属仓库主表（主子表关系）
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(WarehouseHeaderId))]
    public TaktWarehouseHeader? WarehouseHeader { get; set; }
}
