# workflow/wf-execution Specification

## Purpose

定义 TaktWise 自研审批工作流运行时执行能力（`workflow/wf-execution`）：表单、方案节点路由、审批人、条件分支与异常动作；固化已实现行为及与简化状态机的差距；与设变执行能力相互独立。

## Requirements

### Requirement: Five-factor approval composition
系统 SHALL 以「表单数据 + 流程节点路由 + 审批人权限 + 条件分支 + 异常动作」组成审批工作流，且不得以 BPMN/Activiti/Flowable 替换现有树形引擎。

#### Scenario: Form and scheme bind at start
- **WHEN** 用户以已发布流程键发起实例并提交表单数据
- **THEN** 系统 MUST 持久化表单 JSON，并快照流程定义树供在途使用

#### Scenario: Approver and gateway participate
- **WHEN** 实例进入审批节点或条件网关
- **THEN** 系统 MUST 按节点审批人配置解析办理人，并按条件列表选择分支（含默认分支）

### Requirement: Happy-path lifecycle
系统 SHALL 支持草稿保存后提交、逐级审批、会签/或签、终审完成，并在终态触发业务回写分发。

#### Scenario: Draft to running
- **WHEN** 用户将草稿实例提交
- **THEN** 实例状态 MUST 变为运行中并产生发起类流转记录

#### Scenario: Approve advances or completes
- **WHEN** 办理人对待办执行同意
- **THEN** 系统 MUST 按会签/或签规则推进下一节点，或在无后续审批节点时将实例置为已完成

#### Scenario: Terminal business writeback
- **WHEN** 实例到达已完成、已驳回或已终止等终态
- **THEN** 系统 MUST 分发业务回写（由业务集成层处理单据状态，引擎不内置通用 ERP 回调）

### Requirement: Exception actions
系统 SHALL 提供驳回、撤回、加签、减签、转办、挂起、恢复、终止；未实现的委托/催办/独立退回 API MUST NOT 以已实现能力对外宣称。

#### Scenario: Reject without target ends rejected
- **WHEN** 办理人驳回且未指定有效驳回目标节点
- **THEN** 实例状态 MUST 变为已驳回并记录驳回流转

#### Scenario: Reject with target re-enters running
- **WHEN** 办理人驳回且指定有效驳回目标节点
- **THEN** 实例 MUST 保持运行中并在目标节点重建待办

#### Scenario: Withdraw by starter
- **WHEN** 发起人对运行中实例执行撤回
- **THEN** 系统 MUST 取消待办与未完成加签、将实例置为草稿（Form_Draft）、记录撤回流转，并回写业务 ApprovalStatus 为待审批（不走终态回写）；强制结束 MUST 使用终止

#### Scenario: Transfer and add-sign
- **WHEN** 办理人执行转办或加签
- **THEN** 系统 MUST 更新待办办理人关系或创建加签任务，并写入对应动作流转

### Requirement: Form runtime modes
系统 SHALL 以同一 `TaktFlowForm` + `FrmData` 按实例态呈现 Form_Draft（草稿可编）、Form_Approval（运行中待办）、Form_View（终态只读）；MUST NOT 再建三套独立表单定义。

#### Scenario: Draft editable after withdraw
- **WHEN** 实例处于草稿（含撤回后）
- **THEN** 发起人 MUST 可编辑表单并再次 start-from-draft

#### Scenario: Terminal readonly
- **WHEN** 实例为已完成、已驳回或已终止
- **THEN** 表单展示 MUST 为只读（Form_View）

### Requirement: Transition audit trail
系统 SHALL 对发起、同意、驳回、撤回、转办、加签、减签、挂起、恢复、终止等引擎动作写入流转历史记录。

#### Scenario: Action leaves trail
- **WHEN** 用户完成上述任一引擎动作
- **THEN** 系统 MUST 新增一条含动作类型、操作人、时间与意见的流转记录

### Requirement: Limited reversibility
系统 SHALL 允许有限可逆：撤回→草稿再提交、挂起↔恢复、驳回至节点保持运行中、撤销审批可将已办改回待办；MUST NOT 将撤回实现为已终止。

#### Scenario: State not absolutely irreversible
- **WHEN** 对照「状态不可逆」验收模型
- **THEN** 当前实现 MUST 被记为有限可逆（含撤回→草稿）

### Requirement: Separated from engineering-change execution
审批工作流执行 SHALL NOT 承担设变部门执行派生或 `EcStatus` 回写；设变行为由 `logistics/manufacturing/ec-execution` 覆盖。

#### Scenario: No EC orchestrator coupling
- **WHEN** 流程实例 complete / withdraw / terminate
- **THEN** 引擎 MUST 不调用设变 `TaktEcScopeExecOrchestrator` 或部门执行持久化
