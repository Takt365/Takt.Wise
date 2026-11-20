# logistics/manufacturing/ec-execution Specification

## Purpose

定义后勤·生产执行域「设变执行」能力：技术课主单与明细驱动各部门执行行派生、状态自动回写、通知与任务监测、看板实施路径判定；本能力独立于审批工作流引擎。

## Requirements

### Requirement: Isolated from approval workflow engine
设变执行 SHALL NOT 依赖 `TaktFlowEngine` 实例推进；业务状态以设变主表与部门执行表为准。

#### Scenario: No flow instance required
- **WHEN** 用户保存设变技术主单并派生部门执行行
- **THEN** 系统 MUST 在不创建审批流程实例的情况下完成派生与落库

### Requirement: Master and detail drive execution rows
系统 SHALL 在技术课主表（含实施范围、控制范围）与有效明细保存后，按部门顺序派生或刷新各部门执行行。

#### Scenario: Orchestrator applies after te persist
- **WHEN** 设变技术主单创建或更新且存在未作废明细
- **THEN** 系统 MUST 调用实施范围编排，按看板部门顺序写入对应执行表（物料与制二按采购类型/仓库规则分流）

### Requirement: Grain key deduplication
同一设变单号下，部门执行行 SHALL 按执行去重键区分；同一键共用一行；键由控制范围与明细字段生成。

#### Scenario: Same grain reuses row
- **WHEN** 多条明细解析为同一执行去重键
- **THEN** 系统 MUST 合并到同一部门执行行（编码组等聚合字段），而不是每条明细各建一行

### Requirement: Department eligibility and auto-complete
系统 SHALL 按实施范围与采购类型/仓库等资格规则决定是否落行，以及是否自动填写执行内容并标记已实施。

#### Scenario: Full shipment waits for manual fill
- **WHEN** 实施范围为全仕向且部门需人工实施
- **THEN** 派生行 MUST 允许待填执行内容，不得伪造成已全部自动完成（停产/非 FERT 等自动文案规则除外）

#### Scenario: Internal or technical auto content
- **WHEN** 实施范围为内部或技术且部门适用自动规则
- **THEN** 系统 MUST 写入对应实施范围自动执行内容，并将实施标记写为已实施

### Requirement: EcStatus auto synchronization
主表设变状态 SHALL 由各部门执行填写情况自动回写：无人工输入为发行；任一部门有输入为执行中；全部未作废执行行已填写为完成。

#### Scenario: Progress to in-progress
- **WHEN** 任一责任部门对执行行产生人工输入
- **THEN** 主表 `EcStatus` MUST 变为执行中

#### Scenario: Progress to completed
- **WHEN** 全部未作废部门执行行均已填写
- **THEN** 主表 `EcStatus` MUST 变为完成

### Requirement: Notification and execution task monitoring
系统 SHALL 支持变更通知派发、部门确认投递、执行任务进度上报与超时扫描；全部任务完成后可闭环通知。

#### Scenario: Dispatch and confirm
- **WHEN** 对通知单派发且目标部门确认投递
- **THEN** 系统 MUST 更新投递状态，并按规则创建或推进执行任务

#### Scenario: Report progress
- **WHEN** 部门上报执行任务进度或完成
- **THEN** 系统 MUST 持久化任务状态与进度，并推送运行时通知

### Requirement: Implementation path completion for kanban
看板与统计 SHALL 能按实施路径状态汇总：未开始、实施中、正式完成（品管全部已实施）、全部完成（含制技）。

#### Scenario: Official completion by QC
- **WHEN** 品管课该设变下执行行全部已实施，且制技尚未全部完成
- **THEN** 实施路径状态 MUST 可判定为正式完成

### Requirement: List and board pagination
设变主表列表、部门执行列表与看板取数 SHALL 使用服务端分页或按条件受限查询，禁止一次拉全库执行表到前端渲染。

#### Scenario: Kanban list paged
- **WHEN** 用户打开设变看板或部门执行列表翻页
- **THEN** 接口 MUST 按页返回数据，主键以字符串贯通前后端
