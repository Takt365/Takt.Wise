# Proposal

## Why

设变（工程变更）执行链路已在后勤·生产执行域落地，但 `openspec/specs/` 尚无对应能力契约。此前误用审批工作流公式去套设变，导致验收模型错位。需要把**已核对的设变执行行为**固化为 `logistics/manufacturing/ec-execution`，与 `TaktFlowEngine` 明确切割。

## What Changes

- 新增能力 `logistics/manufacturing/ec-execution`：描述技术主表→派生部门执行行→状态回写→通知/任务监测→看板完成判定的可观察行为。
- 明确非目标：不改造审批工作流；不把设变接入 `TaktFlowEngine`；本变更以**规范固化 + 代码对账**为主（实现已存在于 Application/Domain/Vue）。
- 对照规则：`00-project`、`01-backend`、`12-crud`、`10-header-line`（主子明细）、`08-overflow-fullstack`（看板/列表分页）、`17-field-length`（物料/批次等 Length）。

## Capabilities

### New Capabilities

- `logistics/manufacturing/ec-execution`: 设变执行全链路（主表/明细派生、部门执行去重、EcStatus 回写、通知投递与执行任务、实施路径完成判定）

### Modified Capabilities

- （无）

## Impact

- 文档/OpenSpec：`openspec/specs/logistics/manufacturing/ec-execution/spec.md`（归档后）
- 代码事实源（只读对账，默认不改）：`TaktEcTeService`、`TaktEcScopeExecOrchestrator`、`TaktEcExecPersistence`、`TaktEcTeStatusSynchronizer`、`TaktEcChangeFlowService`、`TaktEcKanbanService`、各部门 `TaktEc*Service`、前端 `engineering-change/*`
- 菜单/权限：现有 `logistics:manufacturing:…` 设变相关码；本提案不改种子
- **BREAKING**：无（不改变运行时行为）
