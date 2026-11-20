// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Routine.HelpDesk
// 文件名称：TaktHelpTicketHeader.cs
// 创建时间：2025-02-26
// 创建人：Takt365(Cursor AI)
// 功能描述：工单实体，服务台工单领域模型
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Routine.HelpDesk;

/// <summary>
/// 服务台工单实体
/// </summary>
[SugarTable("takt_routine_help_desk_help_ticket_header", "工单表")]
[SugarIndex("ix_help_ticket_header_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_help_ticket_header_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_help_ticket_header_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(TicketCode), OrderByType.Asc, true)]
[SugarIndex("ix_help_ticket_header_status", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(TicketStatus), OrderByType.Asc, false)]
[SugarIndex("ix_help_ticket_header_parent_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(ParentHelpTicketHeaderId), OrderByType.Asc, false)]
[SugarIndex("ix_help_ticket_header_source", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(TicketSource), OrderByType.Asc, false)]
[SugarIndex("ix_help_ticket_header_flow_instance_id", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(FlowInstanceId), OrderByType.Asc, false)]
public class TaktHelpTicketHeader : TaktCompanyEntityBase
{
    /// <summary>
    /// 工单编码（前缀 71 + 8 位序号；创建时由规则 HD-TICKET 生成）
    /// </summary>
    [SugarColumn(ColumnName = "ticket_code", ColumnDescription = "工单编码", ColumnDataType = "nvarchar", Length = 50, IsNullable = false)]
    public string TicketCode { get; set; } = string.Empty;
    /// <summary>
    /// 工单标题
    /// </summary>
    [SugarColumn(ColumnName = "ticket_title", ColumnDescription = "工单标题", ColumnDataType = "nvarchar", Length = 200, IsNullable = false)]
    public string TicketTitle { get; set; } = string.Empty;
    /// <summary>
    /// 工单内容描述
    /// </summary>
    [SugarColumn(ColumnName = "ticket_content", ColumnDescription = "工单内容", ColumnDataType = "nvarchar", Length = -1, IsNullable = true)]
    public string? TicketContent { get; set; }
    /// <summary>
    /// 附件（JSON 列表形式，由 TaktFile 统一上传到服务器）
    /// </summary>
    [SugarColumn(ColumnName = "attachments", ColumnDescription = "附件列表JSON", ColumnDataType = "nvarchar", Length = -1, IsNullable = true)]
    public string? attachments { get; set; }
    /// <summary>
    /// 优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）
    /// </summary>
    [SugarColumn(ColumnName = "priority", ColumnDescription = "优先级", ColumnDataType = "int", IsNullable = false, DefaultValue = "3")]
    public int Priority { get; set; } = 3;
    /// <summary>
    /// 紧急度（字典 sys_urgency_level；1=高 2=中 3=低）
    /// </summary>
    [SugarColumn(ColumnName = "urgency", ColumnDescription = "紧急度", ColumnDataType = "int", IsNullable = false, DefaultValue = "3")]
    public int Urgency { get; set; } = 3;
    /// <summary>
    /// 影响范围（字典 sys_impact_level；1=高 2=中 3=低）
    /// </summary>
    [SugarColumn(ColumnName = "impact", ColumnDescription = "影响范围", ColumnDataType = "int", IsNullable = false, DefaultValue = "3")]
    public int Impact { get; set; } = 3;
    /// <summary>
    /// 分类编码（业务编码；与 TaktHelpTicketCategoryAssign.CategoryCode 一致）
    /// </summary>
    [SugarColumn(ColumnName = "category_code", ColumnDescription = "分类编码", ColumnDataType = "nvarchar", Length = 50, IsNullable = true)]
    public string? CategoryCode { get; set; }
    /// <summary>
    /// 工单来源（字典 routine_help_desk_ticket_source；0=门户 1=邮件 2=电话 3=API）
    /// </summary>
    [SugarColumn(ColumnName = "ticket_source", ColumnDescription = "工单来源", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TicketSource { get; set; } = 0;
    /// <summary>
    /// 提交人 ID（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "submitter_id", ColumnDescription = "提交人ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SubmitterId { get; set; }
    /// <summary>
    /// 提交人姓名（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    [SugarColumn(ColumnName = "submitter_name", ColumnDescription = "提交人姓名", ColumnDataType = "varchar", Length = 20, IsNullable = true)]
    public string? SubmitterName { get; set; }
    /// <summary>
    /// 处理人 ID（选项 TaktUsers/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "assignee_id", ColumnDescription = "处理人ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? AssigneeId { get; set; }
    /// <summary>
    /// 处理人姓名（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    [SugarColumn(ColumnName = "assignee_name", ColumnDescription = "处理人姓名", ColumnDataType = "varchar", Length = 20, IsNullable = true)]
    public string? AssigneeName { get; set; }
    /// <summary>
    /// 关联知识 ID（选项 TaktKnowledges/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "knowledge_id", ColumnDescription = "关联知识ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? KnowledgeId { get; set; }
    /// <summary>
    /// 父工单 ID（选项 TaktHelpTicketHeaders/options；为空表示顶级工单，DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "parent_help_ticket_header_id", ColumnDescription = "父工单ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ParentHelpTicketHeaderId { get; set; }
    /// <summary>
    /// 首次响应时间（支持人员首次回复用户的时间，SLA/OLA 时间追踪）
    /// </summary>
    [SugarColumn(ColumnName = "first_response_at", ColumnDescription = "首次响应时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? FirstResponseAt { get; set; }
    /// <summary>
    /// 首次响应期限（根据 SLA 计算出的首次响应截止时间）
    /// </summary>
    [SugarColumn(ColumnName = "first_response_due_by", ColumnDescription = "首次响应期限", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? FirstResponseDueBy { get; set; }
    /// <summary>
    /// 解决时间（问题被标记为已解决的时间）
    /// </summary>
    [SugarColumn(ColumnName = "resolved_at", ColumnDescription = "解决时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ResolvedAt { get; set; }
    /// <summary>
    /// 解决期限（根据 SLA 计算出的解决截止时间）
    /// </summary>
    [SugarColumn(ColumnName = "resolution_due_by", ColumnDescription = "解决期限", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ResolutionDueBy { get; set; }
    /// <summary>
    /// 关闭时间（工单最终关闭的时间）
    /// </summary>
    [SugarColumn(ColumnName = "closed_at", ColumnDescription = "关闭时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? ClosedAt { get; set; }
    /// <summary>
    /// 设备 ID（选项 TaktEquipments/options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_id", ColumnDescription = "设备ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EquipmentId { get; set; }
    /// <summary>
    /// 设备编码（冗余字段，便于查询；与 TaktEquipment.EquipCode 一致）
    /// </summary>
    [SugarColumn(ColumnName = "equipment_code", ColumnDescription = "设备编码", ColumnDataType = "nvarchar", Length = 18, IsNullable = true)]
    public string? EquipCode { get; set; }
    /// <summary>
    /// 流程实例 ID（选项 TaktFlowInstances/options；DictValue=Id；BusinessType=HelpTicketHeader、BusinessKey=本表 Id）
    /// </summary>
    [SugarColumn(ColumnName = "flow_instance_id", ColumnDescription = "流程实例ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? FlowInstanceId { get; set; }
    /// <summary>
    /// 申请部门 ID（选项 TaktDepts/tree-options；DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "applicant_dept_id", ColumnDescription = "申请部门ID", ColumnDataType = "bigint", IsNullable = true)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ApplicantDeptId { get; set; }
    /// <summary>
    /// 申请部门名称（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    [SugarColumn(ColumnName = "applicant_dept_name", ColumnDescription = "申请部门名称", Length = 100, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? ApplicantDeptName { get; set; }
    /// <summary>
    /// 申请人 ID（选项 TaktUsers/options；代理人代提时填被代理人，DictValue=Id）
    /// </summary>
    [SugarColumn(ColumnName = "applicant_by", ColumnDescription = "申请人ID", ColumnDataType = "bigint", IsNullable = false)]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApplicantBy { get; set; }
    /// <summary>
    /// 申请人名称（冗余：按 ApplicantBy 取 TaktUser.UserName 联动）
    /// </summary>
    [SugarColumn(ColumnName = "applicant_name", ColumnDescription = "申请人名称", ColumnDataType = "varchar", Length = 20, IsNullable = true)]
    public string? ApplicantName { get; set; }
    /// <summary>
    /// 工单状态（字典 sys_ticket_status；0=新建 1=已分配 2=处理中 3=待确认 4=已完成 5=已关闭 6=已取消 7=重新打开）
    /// </summary>
    [SugarColumn(ColumnName = "ticket_status", ColumnDescription = "工单状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int TicketStatus { get; set; } = 0;

    // ========================================
    // 导航属性区域
    // ========================================
    /// <summary>
    /// 子工单列表（父工单时有效；外键：本表 Id = 子工单 ParentHelpTicketHeaderId）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(ParentHelpTicketHeaderId))]
    public List<TaktHelpTicketHeader>? ChildHelpTicketHeaders { get; set; }
    /// <summary>
    /// 工单回复列表（主子表关系）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktHelpTicketReply.HelpTicketHeaderId))]
    public List<TaktHelpTicketReply>? Replies { get; set; }
    /// <summary>
    /// 服务评价（工单关闭后的评价，一对一）
    /// </summary>
    [Navigate(NavigateType.OneToOne, nameof(TaktHelpTicketEvaluation.HelpTicketHeaderId))]
    public TaktHelpTicketEvaluation? Evaluation { get; set; }
}
