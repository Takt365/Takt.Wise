# Tasks

## 1. 目录与命名对齐

- [x] 1.1 新建 change `wf-execution`，capability 路径 `workflow/wf-execution`（对齐 `views/workflow`、`api/workflow`、`Services/Workflow`）
- [x] 1.2 废弃 `audit-workflow-mainstream-parity` 与旧 capability `workflow/runtime-parity`（内容迁入本 change）

## 2. 代码对账（规则 09）

- [x] 2.1 核对引擎五要素与 API：`TaktFlowEngineService` / `TaktFlowEngineController`（start、start-from-draft、complete、withdraw、transfer、add-sign、suspend、terminate 等）
- [x] 2.2 核对撤回→Draft（Form_Draft）、驳回双模式、流转 `TaktFlowTransition`；终止仍为 Terminated
- [x] 2.3 核对与设变无耦合：FlowEngine 无 `TaktEcScopeExecOrchestrator` 调用

## 3. 主规范落地

- [x] 3.1 写入 `openspec/specs/workflow/wf-execution/spec.md`
- [x] 3.2 对照自检：目录 kebab 与项目 `workflow/` 一致；Logistics 语义不混入；Permission `workflow:*` 点名规则 `09`/`16`

## Workflow follow-up

- 可选：`/opsx-archive wf-execution` 将 change 移入 archive（主规范已存在即可用）
