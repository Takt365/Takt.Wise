// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Maintenance
// 文件名称：TaktEquipment.cs
// 创建时间：2025-01-20
// 创建人：Takt365(Cursor AI)
// 功能描述：工厂设备实体，定义工厂设备领域模型
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;
using Takt.Domain.Entities.Accounting.Financial;

namespace Takt.Domain.Entities.Logistics.Maintenance;

/// <summary>
/// Takt工厂设备实体（可关联财务固定资产 TaktAsset；非固定资产时 AssetId 为空）
/// </summary>
[SugarTable("takt_logistics_maintenance_equipment", "工厂设备表")]
[SugarIndex("ix_equipment_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_equipment_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_equipment_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(EquipCode), OrderByType.Asc, true)]
[SugarIndex("ix_equipment_asset_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(AssetId), OrderByType.Asc, false)]
public class TaktEquipment : TaktCompanyEntityBase
{

    /// <summary>
    /// 设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 设备编码规则生成并展示，非手输；单据类型菜单：设备信息）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_code", ColumnDescription = "设备编码", ColumnDataType = "nvarchar", Length = 18, IsNullable = false)]
    public string EquipCode { get; set; } = string.Empty;

    /// <summary>
    /// 设备名称
    /// </summary>
    [SugarColumn(ColumnName = "equipment_name", ColumnDescription = "设备名称", ColumnDataType = "nvarchar", Length = 200, IsNullable = false)]
    public string EquipmentName { get; set; } = string.Empty;

    /// <summary>
    /// 是否固定资产（字典 sys_yes_no；0=否 1=是；为 1 时应关联 TaktAsset）
    /// </summary>
    [SugarColumn(ColumnName = "is_fixed_asset", ColumnDescription = "是否固定资产", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsFixedAsset { get; set; } = 0;

    /// <summary>
    /// 固定资产 ID（选项 TaktAssets/options；DictValue=Id；非固定资产可空）
    /// </summary>
    [SugarColumn(ColumnName = "asset_id", ColumnDescription = "固定资产ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? AssetId { get; set; }

    /// <summary>
    /// 资产代码（冗余：按 AssetId 取 TaktAsset.AssetCode 联动；Length 与 TaktAsset.AssetCode 对齐）
    /// </summary>
    [SugarColumn(ColumnName = "asset_code", ColumnDescription = "资产代码", ColumnDataType = "varchar", Length = 50, IsNullable = true)]
    public string? AssetCode { get; set; }

    /// <summary>
    /// 资产名称（冗余：按 AssetId 取 TaktAsset.AssetName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "asset_name", ColumnDescription = "资产名称", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? AssetName { get; set; }

    /// <summary>
    /// 登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_type", ColumnDescription = "登录设备", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int EquipmentType { get; set; } = 0;

    /// <summary>
    /// 设备型号
    /// </summary>
    [SugarColumn(ColumnName = "equipment_model", ColumnDescription = "设备型号", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? EquipmentModel { get; set; }

    /// <summary>
    /// 设备规格
    /// </summary>
    [SugarColumn(ColumnName = "equip_specification", ColumnDescription = "设备规格", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? EquipSpecification { get; set; }

    /// <summary>
    /// 设备品牌
    /// </summary>
    [SugarColumn(ColumnName = "equip_brand", ColumnDescription = "设备品牌", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? EquipBrand { get; set; }

    /// <summary>
    /// 制造商
    /// </summary>
    [SugarColumn(ColumnName = "manufacturer", ColumnDescription = "制造商", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? Manufacturer { get; set; }

    /// <summary>
    /// 经销商
    /// </summary>
    [SugarColumn(ColumnName = "dealer_by", ColumnDescription = "经销商", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? DealerBy { get; set; }

    /// <summary>
    /// 序列号/出厂编码
    /// </summary>
    [SugarColumn(ColumnName = "serial_number", ColumnDescription = "序列号", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? SerialNumber { get; set; }

    /// <summary>
    /// 所属车间
    /// </summary>
    [SugarColumn(ColumnName = "workshop_by", ColumnDescription = "所属车间", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? WorkshopBy { get; set; }

    /// <summary>
    /// 所属产线
    /// </summary>
    [SugarColumn(ColumnName = "production_line_by", ColumnDescription = "所属产线", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? ProductionLineBy { get; set; }

    /// <summary>
    /// 所属工位
    /// </summary>
    [SugarColumn(ColumnName = "workstation_by", ColumnDescription = "所属工位", ColumnDataType = "nvarchar", Length = 100, IsNullable = true)]
    public string? WorkstationBy { get; set; }

    /// <summary>
    /// 所属部门（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "dept_id", ColumnDescription = "所属部门ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? DeptId { get; set; }
    /// <summary>
    /// 所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）
    /// </summary>
    [SugarColumn(ColumnName = "dept_name", ColumnDescription = "所属部门名称", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? DeptName { get; set; }

    /// <summary>
    /// 安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation）
    /// </summary>
    [SugarColumn(ColumnName = "placement_location", ColumnDescription = "安置位置", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? PlacementLocation { get; set; }

    /// <summary>
    /// 负责人（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "responsible_user_id", ColumnDescription = "负责人用户ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ResponsibleUserId { get; set; }
    /// <summary>
    /// 负责人名称（冗余：按 ResponsibleUserId 取 TaktUser.UserName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "responsible_user_name", ColumnDescription = "负责人名称", ColumnDataType = "nvarchar", Length = 80, IsNullable = true)]
    public string? ResponsibleUserName { get; set; }

    /// <summary>
    /// 操作人（选项 TaktEmployeeHeaders/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "operator_employee_id", ColumnDescription = "操作人员工ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? OperatorEmployeeId { get; set; }
    /// <summary>
    /// 操作人名称（冗余：按 OperatorEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "operator_employee_name", ColumnDescription = "操作人名称", ColumnDataType = "nvarchar", Length = 80, IsNullable = true)]
    public string? OperatorEmployeeName { get; set; }

    /// <summary>
    /// 购买日期
    /// </summary>
    [SugarColumn(ColumnName = "purchase_date", ColumnDescription = "购买日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PurchaseDate { get; set; }

    /// <summary>
    /// 安装日期
    /// </summary>
    [SugarColumn(ColumnName = "installation_date", ColumnDescription = "安装日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? InstallationDate { get; set; }

    /// <summary>
    /// 启用日期
    /// </summary>
    [SugarColumn(ColumnName = "start_date", ColumnDescription = "启用日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// 保修开始日期
    /// </summary>
    [SugarColumn(ColumnName = "warranty_start_date", ColumnDescription = "保修开始日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? WarrantyStartDate { get; set; }

    /// <summary>
    /// 保修结束日期
    /// </summary>
    [SugarColumn(ColumnName = "warranty_end_date", ColumnDescription = "保修结束日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? WarrantyEndDate { get; set; }

    /// <summary>
    /// 保修类型（字典 sys_warranty_type；0=原厂保修 1=延长保修 2=上门保修 3=寄修保修 4=维保合同 5=付费保养）
    /// </summary>
    [SugarColumn(ColumnName = "warranty_type", ColumnDescription = "保修类型", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int WarrantyType { get; set; } = 0;

    /// <summary>
    /// 保修服务商/厂商（Length=200：服务商全称）
    /// </summary>
    [SugarColumn(ColumnName = "warranty_provider", ColumnDescription = "保修服务商", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? WarrantyProvider { get; set; }

    /// <summary>
    /// 保修合同编码
    /// </summary>
    [SugarColumn(ColumnName = "warranty_contract_code", ColumnDescription = "保修合同编码", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? WarrantyContractCode { get; set; }

    /// <summary>
    /// 服务电话
    /// </summary>
    [SugarColumn(ColumnName = "service_hotline", ColumnDescription = "服务电话", ColumnDataType = "varchar", Length = 40, IsNullable = true)]
    public string? ServiceHotline { get; set; }

    /// <summary>
    /// 服务邮箱（Length=100：邮箱地址）
    /// </summary>
    [SugarColumn(ColumnName = "service_email", ColumnDescription = "服务邮箱", ColumnDataType = "varchar", Length = 100, IsNullable = true)]
    public string? ServiceEmail { get; set; }

    /// <summary>
    /// 维保到期日
    /// </summary>
    [SugarColumn(ColumnName = "maintenance_expiry_date", ColumnDescription = "维保到期日", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? MaintenanceExpiryDate { get; set; }

    /// <summary>
    /// 上次维保日期
    /// </summary>
    [SugarColumn(ColumnName = "last_maintenance_date", ColumnDescription = "上次维保日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? LastMaintenanceDate { get; set; }

    /// <summary>
    /// 下次维保日期
    /// </summary>
    [SugarColumn(ColumnName = "next_maintenance_date", ColumnDescription = "下次维保日期", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? NextMaintenanceDate { get; set; }

    /// <summary>
    /// 保修/维保说明（Length=1000：长说明）
    /// </summary>
    [SugarColumn(ColumnName = "warranty_remark", ColumnDescription = "保修说明", ColumnDataType = "nvarchar", Length = 1000, IsNullable = true)]
    public string? WarrantyRemark { get; set; }

    /// <summary>
    /// 设备原值（精确到分，存储为整数，单位为分）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_original_value", ColumnDescription = "设备原值", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal EquipmentOriginalValue { get; set; } = 0;

    /// <summary>
    /// 设备技术参数（JSON格式，存储设备技术参数配置）
    /// </summary>
    [SugarColumn(ColumnName = "technical_parameters", ColumnDescription = "设备技术参数", ColumnDataType = "nvarchar", Length = 4000, IsNullable = true)]
    public string? TechnicalParameters { get; set; }

    /// <summary>
    /// 设备图片（JSON格式，存储设备图片URL列表）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_images", ColumnDescription = "设备图片", ColumnDataType = "nvarchar", Length = 2000, IsNullable = true)]
    public string? EquipmentImages { get; set; }

    /// <summary>
    /// 设备文档（JSON格式，存储设备文档ID列表）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_documents", ColumnDescription = "设备文档", ColumnDataType = "nvarchar", Length = 2000, IsNullable = true)]
    public string? EquipmentDocuments { get; set; }

    /// <summary>
    /// 是否关键设备（0=否，1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_critical", ColumnDescription = "是否关键设备", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsCritical { get; set; } = 0;

    /// <summary>
    /// 保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中）
    /// </summary>
    [SugarColumn(ColumnName = "warranty_status", ColumnDescription = "保修状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int WarrantyStatus { get; set; } = 0;

    /// <summary>
    /// 设备状态（字典 sys_equipment_status）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_status", ColumnDescription = "设备状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int EquipmentStatus { get; set; } = 0;

    /// <summary>
    /// 关联固定资产（非固定资产时为空）
    /// </summary>
    [Navigate(NavigateType.ManyToOne, nameof(AssetId))]
    public TaktAsset? Asset { get; set; }

    /// <summary>
    /// 维护通知单列表
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktMaintenanceNotification.EquipmentId))]
    public List<TaktMaintenanceNotification>? MaintenanceNotifications { get; set; }

    /// <summary>
    /// 维护工单列表
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktMaintenanceTicketHeader.EquipmentId))]
    public List<TaktMaintenanceTicketHeader>? MaintenanceTicketHeaders { get; set; }

    /// <summary>
    /// 维护履历列表（由维护工单完工归档生成，只读）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktMaintenanceHistory.EquipmentId))]
    public List<TaktMaintenanceHistory>? MaintenanceHistories { get; set; }
}
