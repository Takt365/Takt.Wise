// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcQcDtos.cs
// 创建时间：2026-10-29
// 创建人：Takt365(Auto Generated)
// 功能描述：EcQc 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktEcQc 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.EngineeringChange;

// ========================================
// EcQc 响应 DTO
// ========================================

/// <summary>
/// 设变品管课（部门 D0820）执行表。未作废明细均落行。按成品去重键为设变单号+根物料（机种写入编码组）；按机种为设变单号+机种（根物料写入编码组）；按设变为仅设变单号（机种与根物料写入编码组）
/// 对应前端 TaktEcQcDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktEcQcDto : TaktCompanyDtoBase
{
    /// <summary>
    /// EcQcID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long EcQcId { get; set; }

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 设变单号（冗余：来自 TaktEcDetail.EcCode）
    /// </summary>
    public string EcCode { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）
    /// </summary>
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码组（单个或多个机种，分号分隔；ntext）
    /// </summary>
    public string EcModelCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）
    /// </summary>
    public string EcRootMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 新物料编码组（同去重键下的新物料编码，分号分隔；ntext）
    /// </summary>
    public string EcNewMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）
    /// </summary>
    public string EcOldMaterialCodeGroup { get; set; } = string.Empty;
    /// <summary>
    /// 生产班组（冗余：来自制一 TaktEcMfg1.ProductionTeam；多选 TeamCode 分号分隔；只读；Length=200）
    /// </summary>
    public string? ProductionTeam { get; set; } = string.Empty;

    /// <summary>
    /// 生产日期（冗余：来自制一 TaktEcMfg1.ProductionDate；只读；空则空）
    /// </summary>
    public DateTime? ProductionDate { get; set; }

    /// <summary>
    /// 生产批次（冗余：来自制一 TaktEcMfg1.ProductionBatch；只读）
    /// </summary>
    public string? ProductionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 是否实施（0=否 1=是，字典 sys_yes_no）
    /// </summary>
    public int IsImplemented { get; set; } = 0;

    /// <summary>
    /// 检验日期（品管自填）
    /// </summary>
    public DateTime? InspectionDate { get; set; }

    /// <summary>
    /// 检验批次（品管自填）
    /// </summary>
    public string? InspectionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 执行内容（各部门通用；抽样号码写入本字段，不单列）
    /// </summary>
    public string? ExecContent { get; set; } = string.Empty;

    /// <summary>
    /// 部门编码（TaktDept.DeptCode；本表固定课别）
    /// </summary>
    public string DeptCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope）
    /// </summary>
    public int EcImplScope { get; set; } = 0;

    /// <summary>
    /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）
    /// </summary>
    public int EcControlScope { get; set; } = 0;

    /// <summary>
    /// 执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext）
    /// </summary>
    public string EcGrainKey { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 关联明细（视图主从：执行表为主；一对多）
    /// </summary>
    public List<TaktEcDetailDto>? EcDetails { get; set; }
}

// ========================================
// EcQc 查询 DTO
// ========================================

/// <summary>
/// EcQc 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktEcQcQueryDto : TaktPagedQuery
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
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 设变单号（冗余：来自 TaktEcDetail.EcCode）
    /// </summary>
    public string? EcCode { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码组（单个或多个机种，分号分隔；ntext）
    /// </summary>
    public string? EcModelCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）
    /// </summary>
    public string? EcRootMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 新物料编码组（同去重键下的新物料编码，分号分隔；ntext）
    /// </summary>
    public string? EcNewMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）
    /// </summary>
    public string? EcOldMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 生产班组（冗余：来自制一 TaktEcMfg1.ProductionTeam；多选 TeamCode 分号分隔；只读；Length=200）
    /// </summary>
    public string? ProductionTeam { get; set; } = string.Empty;

    /// <summary>
    /// 生产日期（冗余：来自制一 TaktEcMfg1.ProductionDate；只读；空则空）（范围查询-开始）
    /// </summary>
    public DateTime? ProductionDateStart { get; set; }

    /// <summary>
    /// 生产日期（冗余：来自制一 TaktEcMfg1.ProductionDate；只读；空则空）（范围查询-结束）
    /// </summary>
    public DateTime? ProductionDateEnd { get; set; }

    /// <summary>
    /// 生产批次（冗余：来自制一 TaktEcMfg1.ProductionBatch；只读）
    /// </summary>
    public string? ProductionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 是否实施（0=否 1=是，字典 sys_yes_no）
    /// </summary>
    public int? IsImplemented { get; set; }

    /// <summary>
    /// 检验日期（范围查询-开始）
    /// </summary>
    public DateTime? InspectionDateStart { get; set; }

    /// <summary>
    /// 检验日期（范围查询-结束）
    /// </summary>
    public DateTime? InspectionDateEnd { get; set; }

    /// <summary>
    /// 检验批次（品管自填）
    /// </summary>
    public string? InspectionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 执行内容（各部门通用；抽样号码写入本字段，不单列）
    /// </summary>
    public string? ExecContent { get; set; } = string.Empty;

    /// <summary>
    /// 部门编码（TaktDept.DeptCode；本表固定课别）
    /// </summary>
    public string? DeptCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope）
    /// </summary>
    public int? EcImplScope { get; set; }

    /// <summary>
    /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）
    /// </summary>
    public int? EcControlScope { get; set; }

    /// <summary>
    /// 执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext）
    /// </summary>
    public string? EcGrainKey { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
// 创建EcQc DTO
// ========================================

/// <summary>
/// 创建EcQc DTO
/// </summary>
public class TaktEcQcCreateDto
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
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 设变单号（冗余：来自 TaktEcDetail.EcCode）
    /// </summary>
    [Required(ErrorMessage = "设变单号（冗余：来自 TaktEcDetail.EcCode）不能为空")]
    public string EcCode { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）
    /// </summary>
    [Required(ErrorMessage = "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）不能为空")]
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码组（单个或多个机种，分号分隔；ntext）
    /// </summary>
    [Required(ErrorMessage = "机种编码组（单个或多个机种，分号分隔；ntext）不能为空")]
    public string EcModelCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）
    /// </summary>
    [Required(ErrorMessage = "根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）不能为空")]
    public string EcRootMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 新物料编码组（同去重键下的新物料编码，分号分隔；ntext）
    /// </summary>
    [Required(ErrorMessage = "新物料编码组（同去重键下的新物料编码，分号分隔；ntext）不能为空")]
    public string EcNewMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）
    /// </summary>
    [Required(ErrorMessage = "旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）不能为空")]
    public string EcOldMaterialCodeGroup { get; set; } = string.Empty;
    /// <summary>
    /// 生产班组（冗余：来自制一 TaktEcMfg1.ProductionTeam；多选 TeamCode 分号分隔；只读；Length=200）
    /// </summary>
    public string? ProductionTeam { get; set; } = string.Empty;

    /// <summary>
    /// 生产日期（冗余：来自制一 TaktEcMfg1.ProductionDate；只读；空则空）
    /// </summary>
    public DateTime? ProductionDate { get; set; }

    /// <summary>
    /// 生产批次（冗余：来自制一 TaktEcMfg1.ProductionBatch；只读）
    /// </summary>
    public string? ProductionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 是否实施（0=否 1=是，字典 sys_yes_no）
    /// </summary>
    public int IsImplemented { get; set; } = 0;

    /// <summary>
    /// 检验日期（品管自填）
    /// </summary>
    public DateTime? InspectionDate { get; set; }

    /// <summary>
    /// 检验批次（品管自填）
    /// </summary>
    public string? InspectionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 执行内容（各部门通用；抽样号码写入本字段，不单列）
    /// </summary>
    public string? ExecContent { get; set; } = string.Empty;

    /// <summary>
    /// 部门编码（TaktDept.DeptCode；本表固定课别）
    /// </summary>
    [Required(ErrorMessage = "部门编码（TaktDept.DeptCode；本表固定课别）不能为空")]
    public string DeptCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）
    /// </summary>
    [Required(ErrorMessage = "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）不能为空")]
    public string DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope）
    /// </summary>
    public int EcImplScope { get; set; } = 0;

    /// <summary>
    /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）
    /// </summary>
    public int EcControlScope { get; set; } = 0;

    /// <summary>
    /// 执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext）
    /// </summary>
    [Required(ErrorMessage = "执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext）不能为空")]
    public string EcGrainKey { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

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
// 更新EcQc DTO
// ========================================

/// <summary>
/// 更新EcQc DTO
/// 继承 TaktEcQcCreateDto，添加 EcQcId 字段
/// </summary>
public class TaktEcQcUpdateDto : TaktEcQcCreateDto
{
    /// <summary>
    /// EcQcID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long EcQcId { get; set; }

}

// ========================================
// EcQc 状态 DTO
// ========================================

/// <summary>
/// EcQc 状态更新 DTO
/// </summary>
public class TaktEcQcStatusDto
{
    /// <summary>
    /// EcQcID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long EcQcId { get; set; }

    /// <summary>
    /// 停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）
    /// </summary>
    [Required(ErrorMessage = "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）不能为空")]
    public string DiscontinuedStatus { get; set; } = string.Empty;
}

// ========================================
// EcQc 停产状态 DTO
// ========================================

/// <summary>
/// EcQc 停产状态更新 DTO
/// </summary>
public class TaktEcQcDiscontinuedStatusDto
{
    /// <summary>
    /// EcQcID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long EcQcId { get; set; }

    /// <summary>
    /// 根物料停产状态（字典 logistics_discontinued_status；Z0=在产；停产按钮默认 ZQ）
    /// </summary>
    [Required(ErrorMessage = "停产状态不能为空")]
    public string DiscontinuedStatus { get; set; } = "Z0";

    /// <summary>
    /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope）
    /// </summary>
    public int EcImplScope { get; set; }

    /// <summary>
    /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category）
    /// </summary>
    public int EcControlScope { get; set; } = 2;
}

// ========================================
// EcQc 作废 DTO
// ========================================

/// <summary>
/// EcQc 作废/撤销作废 DTO
/// </summary>
public class TaktEcQcObsoleteDto
{
    /// <summary>
    /// EcQcID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long EcQcId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// EcQc 导入模板行 DTO
/// </summary>
public class TaktEcQcTemplateDto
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
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 设变单号（冗余：来自 TaktEcDetail.EcCode）
    /// </summary>
    public string? EcCode { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码组（单个或多个机种，分号分隔；ntext）
    /// </summary>
    public string? EcModelCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）
    /// </summary>
    public string? EcRootMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 新物料编码组（同去重键下的新物料编码，分号分隔；ntext）
    /// </summary>
    public string? EcNewMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）
    /// </summary>
    public string? EcOldMaterialCodeGroup { get; set; } = string.Empty;
    /// <summary>
    /// 生产班组（冗余：来自制一 TaktEcMfg1.ProductionTeam；多选 TeamCode 分号分隔；只读；Length=200）
    /// </summary>
    public string? ProductionTeam { get; set; } = string.Empty;

    /// <summary>
    /// 生产日期（冗余：来自制一 TaktEcMfg1.ProductionDate；只读；空则空）
    /// </summary>
    public DateTime? ProductionDate { get; set; }

    /// <summary>
    /// 生产批次（冗余：来自制一 TaktEcMfg1.ProductionBatch；只读）
    /// </summary>
    public string? ProductionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 是否实施（0=否 1=是，字典 sys_yes_no）
    /// </summary>
    public int? IsImplemented { get; set; }

    /// <summary>
    /// 检验日期（品管自填）
    /// </summary>
    public DateTime? InspectionDate { get; set; }

    /// <summary>
    /// 检验批次（品管自填）
    /// </summary>
    public string? InspectionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 执行内容（各部门通用；抽样号码写入本字段，不单列）
    /// </summary>
    public string? ExecContent { get; set; } = string.Empty;

    /// <summary>
    /// 部门编码（TaktDept.DeptCode；本表固定课别）
    /// </summary>
    public string? DeptCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope）
    /// </summary>
    public int? EcImplScope { get; set; }

    /// <summary>
    /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）
    /// </summary>
    public int? EcControlScope { get; set; }

    /// <summary>
    /// 执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext）
    /// </summary>
    public string? EcGrainKey { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
/// EcQc 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktEcQcImportDto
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
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 设变单号（冗余：来自 TaktEcDetail.EcCode）
    /// </summary>
    public string? EcCode { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码组（单个或多个机种，分号分隔；ntext）
    /// </summary>
    public string? EcModelCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）
    /// </summary>
    public string? EcRootMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 新物料编码组（同去重键下的新物料编码，分号分隔；ntext）
    /// </summary>
    public string? EcNewMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）
    /// </summary>
    public string? EcOldMaterialCodeGroup { get; set; } = string.Empty;
    /// <summary>
    /// 生产班组（冗余：来自制一 TaktEcMfg1.ProductionTeam；多选 TeamCode 分号分隔；只读；Length=200）
    /// </summary>
    public string? ProductionTeam { get; set; } = string.Empty;

    /// <summary>
    /// 生产日期（冗余：来自制一 TaktEcMfg1.ProductionDate；只读；空则空）
    /// </summary>
    public DateTime? ProductionDate { get; set; }

    /// <summary>
    /// 生产批次（冗余：来自制一 TaktEcMfg1.ProductionBatch；只读）
    /// </summary>
    public string? ProductionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 是否实施（0=否 1=是，字典 sys_yes_no）
    /// </summary>
    public int? IsImplemented { get; set; }

    /// <summary>
    /// 检验日期（品管自填）
    /// </summary>
    public DateTime? InspectionDate { get; set; }

    /// <summary>
    /// 检验批次（品管自填）
    /// </summary>
    public string? InspectionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 执行内容（各部门通用；抽样号码写入本字段，不单列）
    /// </summary>
    public string? ExecContent { get; set; } = string.Empty;

    /// <summary>
    /// 部门编码（TaktDept.DeptCode；本表固定课别）
    /// </summary>
    public string? DeptCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string? DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope）
    /// </summary>
    public int? EcImplScope { get; set; }

    /// <summary>
    /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）
    /// </summary>
    public int? EcControlScope { get; set; }

    /// <summary>
    /// 执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext）
    /// </summary>
    public string? EcGrainKey { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
/// EcQc 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktEcQcExportDto
{
    /// <summary>
    /// EcQcID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long EcQcId { get; set; }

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
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 设变单号（冗余：来自 TaktEcDetail.EcCode）
    /// </summary>
    public string EcCode { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）
    /// </summary>
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码组（单个或多个机种，分号分隔；ntext）
    /// </summary>
    public string EcModelCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）
    /// </summary>
    public string EcRootMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 新物料编码组（同去重键下的新物料编码，分号分隔；ntext）
    /// </summary>
    public string EcNewMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）
    /// </summary>
    public string EcOldMaterialCodeGroup { get; set; } = string.Empty;

    /// <summary>
    /// 生产班组（冗余：来自制一 TaktEcMfg1.ProductionTeam；多选 TeamCode 分号分隔；只读；Length=200）
    /// </summary>
    public string? ProductionTeam { get; set; } = string.Empty;

    /// <summary>
    /// 生产日期（冗余：来自制一 TaktEcMfg1.ProductionDate；只读；空则空）
    /// </summary>
    public DateTime? ProductionDate { get; set; }

    /// <summary>
    /// 生产批次（冗余：来自制一 TaktEcMfg1.ProductionBatch；只读）
    /// </summary>
    public string? ProductionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 是否实施（0=否 1=是，字典 sys_yes_no）
    /// </summary>
    public int IsImplemented { get; set; } = 0;

    /// <summary>
    /// 检验日期（品管自填）
    /// </summary>
    public DateTime? InspectionDate { get; set; }

    /// <summary>
    /// 检验批次（品管自填）
    /// </summary>
    public string? InspectionBatch { get; set; } = string.Empty;

    /// <summary>
    /// 执行内容（各部门通用；抽样号码写入本字段，不单列）
    /// </summary>
    public string? ExecContent { get; set; } = string.Empty;

    /// <summary>
    /// 部门编码（TaktDept.DeptCode；本表固定课别）
    /// </summary>
    public string DeptCode { get; set; } = string.Empty;

    /// <summary>
    /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）
    /// </summary>
    public string DeptName { get; set; } = string.Empty;

    /// <summary>
    /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope）
    /// </summary>
    public int EcImplScope { get; set; } = 0;

    /// <summary>
    /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）
    /// </summary>
    public int EcControlScope { get; set; } = 0;

    /// <summary>
    /// 执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext）
    /// </summary>
    public string EcGrainKey { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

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
