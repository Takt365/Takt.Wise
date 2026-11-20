# foundation/crud Specification

## Purpose

定义 TaktWise 通用单表 CRUD 全栈基线：命名与路由、标准能力（含导入导出）、分页与权限、页面壳；所有列表模块必须先满足本能力，再叠加主子表或树表扩展。

## Requirements

### Requirement: Naming and route alignment
应用服务 SHALL 使用单数 `TaktXxxService`；控制器 SHALL 使用复数 `TaktXxxsController` 与路由 `api/TaktXxxs`；前端 API 基路径与控制器一致；公开方法名 MUST 带实体前缀。

#### Scenario: User module naming
- **WHEN** 审查用户模块命名
- **THEN** 服务为 `TaktUserService`，控制器为 `TaktUsersController`，前端列表 API 为 `getUserList`

### Requirement: Standard CRUD capability map
单表模块 SHALL 提供分页列表、详情、选项、新增、更新、单删、批删、状态（若有）、导入模板、导入、导出；不支持的能力 MUST 在服务类注释说明。

#### Scenario: List is paged
- **WHEN** 客户端请求列表
- **THEN** 服务 MUST 返回 `TaktPagedResult`，并在入口 clamp `pageIndex`/`pageSize`，禁止一次全表 ToList 返前端

#### Scenario: Import export blob
- **WHEN** 用户下载模板、导入或导出
- **THEN** 模板与导出 MUST 为文件流（blob）；导入 MUST 接受 FormData；权限末段分别为 `import` / `export`

### Requirement: Permission four-way consistency
列表与写操作权限码 SHALL 为 `领域:目录[:子目录…]:实体:操作`；菜单种子、按钮种子、`[TaktPermission]`、前端 `v-permission`/工具栏 MUST 同码。

#### Scenario: Create permission
- **WHEN** 暴露新增按钮与 POST 接口
- **THEN** 权限末段 MUST 为 `create`，且前后端及菜单四处字符串完全一致

### Requirement: Frontend page shell
单表页 SHALL 使用查询栏、工具栏、虚拟表格、外置分页、弹窗表单；主键与 long 型 Id MUST 为 string；禁止硬编码中文与 pageSize 打满全量拉数。

#### Scenario: Standard shell components
- **WHEN** 打开标准单表列表页
- **THEN** 页面 MUST 包含 QueryBar、ToolsBar、SingleTable（virtual）、Pagination、Modal+Form，且表格 `:pagination="false"`

### Requirement: Primary key string through API
出站 DTO 与前端 types 中业务主键 / 雪花 Id SHALL 使用 string，禁止对业务 Id 做 `Number()` 比较。

#### Scenario: Row key string
- **WHEN** 表格绑定 row-key
- **THEN** 取值 MUST 为字符串主键
