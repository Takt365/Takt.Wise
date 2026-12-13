// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterHeaderDtos.cs
// 创建时间：2026-11-26
// 创建人：Takt365(Auto Generated)
// 功能描述：WorkCenterHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktWorkCenterHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Aps;

// ========================================
// WorkCenterHeader 响应 DTO
// ========================================

/// <summary>
/// 工作中心（WC；PlantCode 对齐 TaktCalendar.RelatedPlant）
/// 对应前端 TaktWorkCenterHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktWorkCenterHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// WorkCenterHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心描述
    /// </summary>
    public string WorkCenterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时）
    /// </summary>
    public string WorkCenterCategory { get; set; } = "0003";

    /// <summary>
    /// 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
    /// </summary>
    public string UsageCategory { get; set; } = "009";

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime ValidFrom { get; set; } = DateTime.Today;

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int WorkCenterStatus { get; set; } = 1;

    /// <summary>
    /// 工作中心明细列表
    /// （子表：TaktWorkCenterLine）
    /// </summary>
    public List<TaktWorkCenterLineDto>? Lines { get; set; }

}

// ========================================
// WorkCenterHeader 查询 DTO
// ========================================

/// <summary>
/// WorkCenterHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktWorkCenterHeaderQueryDto : TaktPagedQuery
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
    /// 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心描述
    /// </summary>
    public string? WorkCenterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
    /// </summary>
    public string? WorkCenterCategory { get; set; } = string.Empty;

    /// <summary>
    /// 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
    /// </summary>
    public string? UsageCategory { get; set; } = string.Empty;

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
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? WorkCenterStatus { get; set; }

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
// 创建WorkCenterHeader DTO
// ========================================

/// <summary>
/// 创建WorkCenterHeader DTO
/// </summary>
public class TaktWorkCenterHeaderCreateDto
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
    /// 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    [Required(ErrorMessage = "工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）不能为空")]
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 工作中心描述
    /// </summary>
    [Required(ErrorMessage = "工作中心描述不能为空")]
    public string WorkCenterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时）
    /// </summary>
    [Required(ErrorMessage = "工作中心类别不能为空")]
    public string WorkCenterCategory { get; set; } = "0003";

    /// <summary>
    /// 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
    /// </summary>
    [Required(ErrorMessage = "用途类别不能为空")]
    public string UsageCategory { get; set; } = "009";

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime ValidFrom { get; set; } = DateTime.Today;

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int WorkCenterStatus { get; set; } = 1;

    /// <summary>
    /// 工作中心明细列表（子表，级联保存）
    /// </summary>
    public List<TaktWorkCenterLineCreateDto>? Lines { get; set; }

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
// 更新WorkCenterHeader DTO
// ========================================

/// <summary>
/// 更新WorkCenterHeader DTO
/// 继承 TaktWorkCenterHeaderCreateDto，添加 WorkCenterHeaderId 字段
/// </summary>
public class TaktWorkCenterHeaderUpdateDto : TaktWorkCenterHeaderCreateDto
{
    /// <summary>
    /// WorkCenterHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 工作中心明细列表（子表，级联保存）
    /// </summary>
    public new List<TaktWorkCenterLineUpdateDto>? Lines { get; set; }

}

// ========================================
// WorkCenterHeader 状态 DTO
// ========================================

/// <summary>
/// WorkCenterHeader 状态更新 DTO
/// </summary>
public class TaktWorkCenterHeaderStatusDto
{
    /// <summary>
    /// WorkCenterHeaderID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterHeaderId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；1=启用，0=禁用）不能为空")]
    public int WorkCenterStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// WorkCenterHeader 导入模板行 DTO
/// </summary>
public class TaktWorkCenterHeaderTemplateDto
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
    /// 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心描述
    /// </summary>
    public string? WorkCenterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
    /// </summary>
    public string? WorkCenterCategory { get; set; } = string.Empty;

    /// <summary>
    /// 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
    /// </summary>
    public string? UsageCategory { get; set; } = string.Empty;

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime? ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime? ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? WorkCenterStatus { get; set; }

    /// <summary>
    /// 工作中心明细列表（子表，级联保存）
    /// </summary>
    public List<TaktWorkCenterLineCreateDto>? Lines { get; set; }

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
/// WorkCenterHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktWorkCenterHeaderImportDto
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
    /// 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string? WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心描述
    /// </summary>
    public string? WorkCenterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
    /// </summary>
    public string? WorkCenterCategory { get; set; } = string.Empty;

    /// <summary>
    /// 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
    /// </summary>
    public string? UsageCategory { get; set; } = string.Empty;

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime? ValidFrom { get; set; }

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime? ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? WorkCenterStatus { get; set; }

    /// <summary>
    /// 工作中心明细列表（子表，级联保存）
    /// </summary>
    public List<TaktWorkCenterLineCreateDto>? Lines { get; set; }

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
/// WorkCenterHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktWorkCenterHeaderExportDto
{
    /// <summary>
    /// WorkCenterHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WorkCenterHeaderId { get; set; }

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
    /// 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心描述
    /// </summary>
    public string WorkCenterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时）
    /// </summary>
    public string WorkCenterCategory { get; set; } = "0003";

    /// <summary>
    /// 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
    /// </summary>
    public string UsageCategory { get; set; } = "009";

    /// <summary>
    /// 有效起始日
    /// </summary>
    public DateTime ValidFrom { get; set; } = DateTime.Today;

    /// <summary>
    /// 有效截止日
    /// </summary>
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int WorkCenterStatus { get; set; } = 1;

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
