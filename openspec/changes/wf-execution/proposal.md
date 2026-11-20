# Proposal

## Why

审批工作流引擎已在 `workflow/` 域落地，但 OpenSpec 能力路径曾误用 `workflow/runtime-parity`，与项目目录及设变侧 `logistics/manufacturing/ec-execution` 命名方式不一致。需要将能力固化为 **`workflow/wf-execution`**，目录对齐 `views/workflow`、`api/workflow`、`Services/Workflow`，并记录与简化状态机的已知差距。

## What Changes

- 新增能力 `workflow/wf-execution`：表单+方案树+审批人+条件网关+异常动作；草稿提交、逐级审批、会签/或签、终态回写、流转留痕。
- 变更命名对齐：change=`wf-execution`；capability=`workflow/wf-execution`（对标 `ec-execution` / `logistics/manufacturing/ec-execution`）。
- 废弃误开 change `audit-workflow-mainstream-parity`（内容迁入本 change）。
- 明确与设变执行切割：不描述 `EngineeringChange`；不接入设变部门执行表。
- 对照规则：`09-workflow`、`00-project`、`16-permission-i18n`、`08-overflow-fullstack`、`12-crud`（方案/表单/实例管理页）。

## Capabilities

### New Capabilities

- `workflow/wf-execution`: 审批工作流运行时执行契约（五要素、主/异常链路、实例状态、流转痕迹、与简化状态机差距）

### Modified Capabilities

- （无）

## Impact

- 主规范：`openspec/specs/workflow/wf-execution/spec.md`
- 代码事实源（默认只读对账）：`TaktFlowEngineService`、`TaktFlowEngineController`、`TaktFlowEnums`、`TaktFlowTransition`、`TaktFlowForm`/`TaktFlowScheme`、`TaktFlowConditionEvaluator`、`TaktFlowApproverResolver`、`TaktApprovalFlowBusinessService`
- 前端：`views/workflow/{todo,my,processed,instance,scheme,form,flow-instance}`、`api/workflow/flowEngine.api.ts` 等
- **BREAKING**：无（as-is）；若日后改「撤回→草稿」另开 change
