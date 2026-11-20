# Tasks

## 1. 代码对账（后端 · 规则 01 / 09 切割）

- [x] 1.1 核对 `TaktEcTeService` 保存后调用 `TaktEcScopeExecOrchestrator.ApplyAsync`，确认无 `ITaktFlowEngine` 依赖；在 tasks 备注中写明入口方法名
  - 入口：`TaktEcTeService` → `_ecImplScopeExecOrchestrator.ApplyAsync`（约 L1585）；无 FlowEngine 引用
- [x] 1.2 核对 `TaktEcScopeRowGrain` + `TaktEcExecPersistence`：EcCode+EcGrainKey 去重、KanbanOrder 部门、Mtl 与 Mfg2 分流；验证与 spec「Grain key / eligibility」一致
- [x] 1.3 核对 `TaktEcTeStatusSynchronizer`：发行/执行中/完成三态回写条件与 `TaktEcTeStatusConstants` 一致
- [x] 1.4 核对 `TaktEcChangeFlowService`：派发→确认→任务进度→`TryCloseEcChangeAsync`；与 `TaktEcFlowConstants` 投递/任务状态一致
- [x] 1.5 核对 `TaktEcKanbanService` / `TaktEcImplementationStatusConstants`：正式完成=品管全部已实施；验证分页查询存在（`08-overflow-fullstack`）
  - `GetPagedAsync` + `TaktPagedClamp` 已存在

## 2. 前端对账（规则 02 / 13）

- [x] 2.1 核对 `engineering-change/ec-te`、各部门 `ec-*`、`ec-kanban`、`ec-notification`、`ec-impl-ctrl` 页面入口存在且列表走分页 API
  - 已存在 18 个 `index.vue`（含 ec-te/pc/pur/iqc/mc/mtl/mfg1/mfg2/qc/me/kanban/notification/impl-ctrl 等）
- [x] 2.2 确认前端无把设变执行状态映射为 `TaktFlowInstanceStatus`；主键 id 为 string
  - engineering-change 视图内无 `TaktFlowInstanceStatus` / `getFlowInstance` 引用

## 3. 规范归档

- [x] 3.1 确认 `proposal` / `specs/logistics/manufacturing/ec-execution/spec.md` / `design` 与 1.x～2.x 对账无冲突
- [x] 3.2 已将能力同步到主规范 `openspec/specs/logistics/manufacturing/ec-execution/spec.md`（change 目录仍可随后 `/opsx-archive` 移入 archive）
- [x] 3.3 对照规则自检：Logistics=后勤语义；未混用 Permission/I18n；未引入 BPMN/工作流耦合；与审批引擎切割句已写入 Requirement 1

## Workflow follow-up

- 可选：关闭或归档误开的 `audit-workflow-mainstream-parity`（与设变无关）须用户确认后再处理
