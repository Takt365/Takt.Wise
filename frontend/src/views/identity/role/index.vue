<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/identity/role -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：角色实体 代表系统角色管理页面，含查询、增删改，由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="p-4">
    <!-- 查询栏 -->
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleReset"
    />

    <!-- 工具栏 -->
    <TaktToolsBar
      create-permission="identity:role:create"
      update-permission="identity:role:update"
      delete-permission="identity:role:delete"
      import-permission="identity:role:import"
      export-permission="identity:role:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-import="true"
      :show-export="true"
      :show-expand="false"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-fullscreen="true"
      :show-refresh="true"
      :create-disabled="false"
      :create-loading="loading"
      :update-disabled="updateDisabled"
      :update-loading="loading"
      :delete-disabled="deleteDisabled"
      :delete-loading="loading"
      :refresh-loading="loading"
      @create="handleCreate"
      @update="handleUpdate"
      @delete="handleDelete"
      @import="handleImport"
      @export="handleExport"
      @advanced-query="handleAdvancedQuery"
      @column-setting="handleColumnSetting"
      @refresh="handleRefresh"
    />

    <!-- 表格 -->
    <TaktSingleTable
      :columns="columns"
      entity-scope="tenant-core"
      :visible-column-keys="visibleColumnKeys"
      :id-column-key="'roleId'"
      table-mode="single"
      :data-source="dataSource"
      :loading="loading"
      :stripe="true"
      :row-key="getRoleId"
      :row-selection="rowSelection"
      :custom-row="onClickRow"

      @change="handleTableChange"
      @resize-column="handleResizeColumn"
    >
      <!-- 字典列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'dataScope'">
          <TaktDictTag
            :value="getRoleField(record, 'dataScope')"
            dict-type="sys_data_scope"
          />
        </template>
        <template v-else-if="column.key === 'isBuiltIn'">
          <a-switch
            :checked="getRoleField(record, 'isBuiltIn') === 1"
            :disabled="getRoleField(record, 'isBuiltIn') === 1"
            :checked-children="t('dict.sys.yes.no.1')"
            :un-checked-children="t('dict.sys.yes.no.0')"
            @change="(checked: unknown) => handleRoleBuiltInChange(record, Boolean(checked))"
          />
        </template>
        <template v-else-if="column.key === 'roleStatus'">
          <a-switch
            :checked="getRoleField(record, 'roleStatus') === 1"
            :disabled="getRoleField(record, 'isBuiltIn') === 1"
            :checked-children="t('common.page.button.enable')"
            :un-checked-children="t('common.page.button.disable')"
            @change="(checked: unknown) => handleRoleStatusChange(record, Boolean(checked))"
          />
        </template>
      </template>

    </TaktSingleTable>

    <!-- 分页（服务端分页，外置 TaktPagination） -->
    <TaktPagination
      v-model:current="currentPage"
      v-model:page-size="pageSize"
      :total="total"
      @change="handlePaginationChange"
      @show-size-change="handlePaginationSizeChange"
    />

    <!-- 新增/编辑对话框 -->
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      wrap-class-name="takt-form-modal-resizable"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <RoleForm
        :key="formData?.roleId ?? 'create'"
        ref="formRef"
        :form-data="formData"
        :loading="formLoading"
      />
    </TaktModal>

    <!-- 分配可访问公司（RBAC：api/TaktRbacs/roles/{roleId}/companies） -->
    <AssignRoleCompanies
      v-model:open="assignRoleCompaniesVisible"
      :role="currentAssignRole"
      @success="handleAssignRoleSuccess"
    />

    <!-- 分配菜单（RBAC：api/TaktRbacs/roles/{roleId}/menus） -->
    <AssignRoleMenus
      v-model:open="assignRoleMenusVisible"
      :role="currentAssignRole"
      @success="handleAssignRoleSuccess"
    />

    <!-- 高级查询抽屉 -->
    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      :storage-key="'takt-query-fields-identity-role'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('roleCode')">
      <a-form-item :label="t('entity.role.code')">
        <a-input
          v-model:value="advancedQueryForm.roleCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.role.code') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('roleName')">
      <a-form-item :label="t('entity.role.name')">
        <a-input
          v-model:value="advancedQueryForm.roleName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.role.name') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('dataScope')">
      <a-form-item :label="t('entity.role.datascope')">
        <TaktSelect
          v-model:value="advancedQueryForm.dataScope"
          dict-type="sys_data_scope"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.datascope') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('sortOrder')">
      <a-form-item :label="t('entity.role.sortorder')">
        <a-input-number
          v-model:value="advancedQueryForm.sortOrder"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.role.sortorder') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isBuiltIn')">
      <a-form-item :label="t('entity.role.isbuiltin')">
        <TaktSelect
          v-model:value="advancedQueryForm.isBuiltIn"
          dict-type="sys_yes_no"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.isbuiltin') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('roleStatus')">
      <a-form-item :label="t('entity.role.status')">
        <TaktSelect
          v-model:value="advancedQueryForm.roleStatus"
          dict-type="sys_normal_disable"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.status') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('description')">
      <a-form-item :label="t('entity.role.description')">
        <a-textarea
          v-model:value="advancedQueryForm.description"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.role.description') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtStart')">
      <a-form-item :label="t('common.page.entity.createdatstart')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('common.page.entity.createdatstart') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtEnd')">
      <a-form-item :label="t('common.page.entity.createdatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('common.page.entity.createdatend') })"
          value-format="YYYY-MM-DD HH:mm:ss"
          show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('extField')">
      <a-form-item :label="t('common.page.entity.extfield')">
        <a-input
          v-model:value="advancedQueryForm.extField"
          :placeholder="t('common.page.form.placeholder.required', { field: t('common.page.entity.extfield') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('remark')">
      <a-form-item :label="t('common.page.entity.remark')">
        <a-textarea
          v-model:value="advancedQueryForm.remark"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      </template>
    </TaktQueryDrawer>

    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: t('entity.role._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        entity-i18n-key="entity.role._self"
        file-type="xlsx"
        :sheet-name="excelNames.sheet"
        :template-file-name="excelNames.fileBase"
        :download-template="handleDownloadTemplate"
        :import-file="handleImportFile"
        :max-size="10"
        :max-rows="1000"
        @success="handleImportSuccess"
      />
    </TaktModal>
    <!-- 列设置抽屉 -->
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      :id-column-key="'roleId'"
      :action-column-key="'action'"
      entity-scope="tenant-core"
      table-mode="single"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
/**
 * 角色实体 代表系统角色管理页 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/identity/role
 */
import { message, Modal } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import RoleForm from './components/RoleForm.vue'
import AssignRoleCompanies from './components/AssignRoleCompanies.vue'
import AssignRoleMenus from './components/AssignRoleMenus.vue'
import { getRoleList, getRoleById, createRole, updateRole, deleteRoleById, deleteRoleBatch, updateRoleStatus, updateRoleBuiltIn, getRoleTemplate, importRole, exportRole } from '@/api/identity/role.api'
import type { Role, RoleQuery, RoleCreate, RoleUpdate } from '@/types/identity/role.types'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { RiEditLine, RiDeleteBinLine, RiBuilding2Line, RiMenuLine } from '@remixicon/vue'

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktRole')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.role._self') })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<Role[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<Role | null>(null)
/** 表格多选行 */
const selecmedRows = ref<Role[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<Role>>({})
/** 表单提交 loading */
const formLoading = ref(false)
/** 内嵌表单组件 ref（validate / getValues / resetFields） */
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()
/** 高级查询抽屉是否打开 */
const advancedQueryVisible = ref(false)
/** 高级查询表单模型 */
const advancedQueryForm = ref({
  roleCode: '',
  roleName: '',
  dataScope: undefined as number | undefined,
  sortOrder: undefined as number | undefined,
  isBuiltIn: undefined as number | undefined,
  roleStatus: undefined as number | undefined,
  description: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() => [
  { key: 'roleCode', label: t('entity.role.code') },
  { key: 'roleName', label: t('entity.role.name') },
  { key: 'dataScope', label: t('entity.role.datascope') },
  { key: 'sortOrder', label: t('entity.role.sortorder') },
  { key: 'isBuiltIn', label: t('entity.role.isbuiltin') },
  { key: 'roleStatus', label: t('entity.role.status') },
  { key: 'description', label: t('entity.role.description') },
  { key: 'createdAtStart', label: t('common.page.entity.createdatstart') },
  { key: 'createdAtEnd', label: t('common.page.entity.createdatend') },
  { key: 'extField', label: t('common.page.entity.extfield') },
  { key: 'remark', label: t('common.page.entity.remark') }])
/** 高级查询当前可见字段 key */
const visibleQueryFieldKeys = ref<string[]>([])
/** 列设置抽屉是否打开 */
const columnSettingVisible = ref(false)
/** 分配角色公司弹窗 */
const assignRoleCompaniesVisible = ref(false)
/** 分配角色菜单弹窗 */
const assignRoleMenusVisible = ref(false)
/** 当前分配操作的目标角色 */
const currentAssignRole = ref<Role | null>(null)
/** 导入对话框是否打开 */
const importVisible = ref(false)
/** 表格当前可见列 key */
const visibleColumnKeys = ref<string[]>([])
/** 实体主键字段名（row-key、API 路径参数） */
const entityIdName = 'roleId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端模型绑定 400）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {RoleQuery} 查询 DTO
 */
type RoleQueryTrimmedKey =
  | 'roleCode'
  | 'roleName'
  | 'description'
  | 'createdAtStart'
  | 'createdAtEnd'
  | 'extField'
  | 'remark'

function buildListQuery(overrides?: Partial<RoleQuery>): RoleQuery {
  const form = advancedQueryForm.value
  const query: RoleQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  const kw = (queryKeyword.value ?? '').trim()
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: RoleQueryTrimmedKey, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v
    }
  }
  assignTrimmed('roleCode', form.roleCode)
  assignTrimmed('roleName', form.roleName)
  assignTrimmed('description', form.description)
  assignTrimmed('createdAtStart', form.createdAtStart)
  assignTrimmed('createdAtEnd', form.createdAtEnd)
  assignTrimmed('extField', form.extField)
  assignTrimmed('remark', form.remark)
  if (form.dataScope !== undefined && form.dataScope !== null) {
    query.dataScope = form.dataScope
  }
  if (form.sortOrder !== undefined && form.sortOrder !== null) {
    query.sortOrder = form.sortOrder
  }
  if (form.isBuiltIn !== undefined && form.isBuiltIn !== null) {
    query.isBuiltIn = form.isBuiltIn
  }
  if (form.roleStatus !== undefined && form.roleStatus !== null) {
    query.roleStatus = form.roleStatus
  }
  return query
}

/** 页面挂载：加载分页配置后拉列表 */
onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  loadData()
})

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'roleId',
    key: 'roleId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getRoleField(record, 'roleId') ?? ''
  },
  {
    title: t('entity.role.code'),
    dataIndex: 'roleCode',
    key: 'roleCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getRoleField(record, 'roleCode') ?? ''
  },
  {
    title: t('entity.role.name'),
    dataIndex: 'roleName',
    key: 'roleName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getRoleField(record, 'roleName') ?? ''
  },
  {
    title: t('entity.role.datascope'),
    dataIndex: 'dataScope',
    key: 'dataScope',
    width: 140,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.role.isbuiltin'),
    dataIndex: 'isBuiltIn',
    key: 'isBuiltIn',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.role.status'),
    dataIndex: 'roleStatus',
    key: 'roleStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.role.description'),
    dataIndex: 'description',
    key: 'description',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getRoleField(record, 'description') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'identity:role:update',
        onClick: (record: Role) => handleEdit(record)
      },
      {
        key: 'allocate-role-company',
        label: t('common.page.button.allocate') + t('entity.company._self'),
        shape: 'plain',
        icon: RiBuilding2Line,
        permission: 'identity:role:update',
        onClick: (record: Role) => handleAssignRoleCompanies(record)
      },
      {
        key: 'allocate-role-menu',
        label: t('common.page.button.allocate') + t('entity.menu._self'),
        shape: 'plain',
        icon: RiMenuLine,
        permission: 'identity:role:update',
        onClick: (record: Role) => handleAssignRoleMenus(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'identity:role:delete',
        onClick: (record: Role) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getRoleId = (record: Record<string, unknown>): string => readRecordId(record, entityIdName)
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getRoleField = (record: Record<string, unknown>, field: string): unknown => record?.[field]

/** 打开分配角色可访问公司弹窗 */
function handleAssignRoleCompanies(record: Role) {
  currentAssignRole.value = record
  assignRoleCompaniesVisible.value = true
}

/** 打开分配角色菜单弹窗 */
function handleAssignRoleMenus(record: Role) {
  currentAssignRole.value = record
  assignRoleMenusVisible.value = true
}

/** 分配角色公司/菜单成功后刷新列表 */
function handleAssignRoleSuccess() {
  loadData()
}

/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: Role[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: Role, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (getRoleId(selecmedRow.value) === getRoleId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: Role[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  }
}))

/** 行点击切换选中（与 rowSelection 联动） */
const onClickRow = (record: Role) => ({
  onClick: () => {
    const key = getRoleId(record)
    const index = selecmedRowKeys.value.indexOf(key)
    if (index > -1) {
      selecmedRowKeys.value.splice(index, 1)
    } else {
      selecmedRowKeys.value.push(key)
    }
    selecmedRows.value = dataSource.value.filter((item) => selecmedRowKeys.value.includes(getRoleId(item)))
    selecmedRow.value = selecmedRowKeys.value.length === 1 ? (selecmedRows.value[0] ?? null) : null
    if (rowSelection.value.onChange) {
      rowSelection.value.onChange(selecmedRowKeys.value, selecmedRows.value)
    }
  }
})

/** 加载分页列表 */
async function loadData() {
  loading.value = true
  try {
    const res = await getRoleList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[Role] 加载数据失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    dataSource.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

/** 租户/公司切换时由 bootstrap 发出 table:refresh，自动重载列表 */
useTableRefresh(loadData)

/** 快捷查询 */
function handleSearch() {
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

/**
 * 表格行内切换角色状态（sys_normal_disable：1=启用，0=禁用）
 * @param record 当前行
 * @param checked 开关是否选中（启用）
 */
async function handleRoleStatusChange(record: Role, checked: boolean) {
  const id = getRoleId(record)
  if (!id || getRoleField(record, 'isBuiltIn') === 1) return
  const newStatus = checked ? 1 : 0
  const oldStatus = getRoleField(record, 'roleStatus')
  const row = dataSource.value.find((item) => getRoleId(item) === id)
  if (row) {
    row.roleStatus = newStatus
  }
  try {
    await updateRoleStatus({ roleId: id, roleStatus: newStatus })
    message.success(t('common.feedback.updated'))
  } catch (error: unknown) {
    if (row) {
      row.roleStatus = oldStatus as number
    }
    const err = error as { message?: string }
    logger.error('[Role] 状态更新失败', { error })
    message.error(err?.message || t('common.feedback.failed'))
  }
}

/**
 * 表格行内切换内置（sys_yes_no：1=是，0=否；已为内置时不可取消）
 * @param record 当前行
 * @param checked 开关是否选中（内置）
 */
async function handleRoleBuiltInChange(record: Role, checked: boolean) {
  const id = getRoleId(record)
  if (!id || getRoleField(record, 'isBuiltIn') === 1) {
    return
  }
  const newBuiltIn = checked ? 1 : 0
  if (newBuiltIn === 0) {
    return
  }
  const oldBuiltIn = getRoleField(record, 'isBuiltIn')
  const row = dataSource.value.find((item) => getRoleId(item) === id)
  if (row) {
    row.isBuiltIn = newBuiltIn
  }
  try {
    await updateRoleBuiltIn({ roleId: id, isBuiltIn: newBuiltIn })
    message.success(t('common.feedback.updated'))
  } catch (error: unknown) {
    if (row) {
      row.isBuiltIn = oldBuiltIn as number
    }
    const err = error as { message?: string }
    logger.error('[Role] 内置标识更新失败', { error })
    message.error(err?.message || t('common.feedback.failed'))
  }
}

/** 重置查询条件并刷新列表 */
function handleReset() {
  queryKeyword.value = ''
  advancedQueryForm.value = {
  roleCode: '',
  roleName: '',
  dataScope: undefined as number | undefined,
  sortOrder: undefined as number | undefined,
  isBuiltIn: undefined as number | undefined,
  roleStatus: undefined as number | undefined,
  description: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
  }
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

/** 打开新增弹窗 */
function handleCreate() {
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.role._self') })
  formData.value = {}
  formVisible.value = true
}
/** 打开编辑弹窗 */
function handleEdit(record: Role) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.role._self') })
  formData.value = { ...record }
  formVisible.value = true
}

/** 工具栏编辑：打开当前单选行 */
function handleUpdate() {
  if (selecmedRow.value) {
    handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: t('entity.role._self') }))
  }
}
/** 提交新增/编辑表单 */
async function handleFormSubmit() {
  const refInst = formRef.value
  if (!refInst?.validate) return
  try {
    await refInst.validate()
  } catch {
    return
  }
  formLoading.value = true
  try {
    const payload = refInst.getValues?.() ?? copyUnknownRecord(formData.value)
    const id = readRecordId(formData.value, entityIdName)
    if (id) {
      await updateRole(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: t('entity.role._self') }))
    } else {
      await createRole(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: t('entity.role._self') }))
    }
    formVisible.value = false
    loadData()
  } finally {
    formLoading.value = false
  }
}

/** 关闭新增/编辑弹窗（不提交） */
function handleFormCancel() {
  formVisible.value = false
}
/** 打开导入对话框 */
function handleImport() {
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getRoleTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件 */
async function handleImportFile(file: File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  return await importRole(file, sheetName)
}

/** 导入完成回调：刷新列表并可选关闭对话框 */
function handleImportSuccess(result: { success: number; fail: number; errors: string[] }) {
  loadData()
  if (result.fail === 0) setTimeout(() => { importVisible.value = false }, 2000)
}

/** 关闭导入对话框 */
function handleImportCancel() {
  importVisible.value = false
}
/** 导出当前查询条件下的 Excel */
async function handleExport() {
  try {
    loading.value = true
    const exportMeta = await exportRole(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const download = readExportDownload(exportMeta)
    const fileName = resolveExportDownloadFileName({
      contentDisposition: download.contentDisposition,
      contentType: download.contentType,
      fallbackBase
    })
    const blob = download.blob
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    setTimeout(() => window.URL.revokeObjectURL(url), 100)
    message.success(t('common.feedback.export.success', { target: t('entity.role._self') }))
  } catch (error: unknown) {
    logger.error('[Role] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: t('entity.role._self') })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: Role) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: t('entity.role._self'), name: t('common.tip.this.target', { target: t('entity.role._self') }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteRoleById(id)
      message.success(t('common.feedback.deleted', { target: t('entity.role._self') }))
      loadData()
    }
  })
}
/** 批量删除选中行 */
async function handleDelete() {
  if (selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: t('entity.role._self') }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: t('entity.role._self'), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteRoleBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.role._self') }))
      loadData()
    }
  })
}
/** 打开高级查询抽屉 */
function handleAdvancedQuery() {
  advancedQueryVisible.value = true
}

/** 高级查询提交：关闭抽屉并重置分页 */
function handleAdvancedQuerySubmit() {
  advancedQueryVisible.value = false
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

function handleAdvancedQueryReset() {
  advancedQueryForm.value = {
  roleCode: '',
  roleName: '',
  dataScope: undefined as number | undefined,
  sortOrder: undefined as number | undefined,
  isBuiltIn: undefined as number | undefined,
  roleStatus: undefined as number | undefined,
  description: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
  }
}

/** 打开列设置抽屉 */
function handleColumnSetting() {
  columnSettingVisible.value = true
}

/** 列设置：更新可见列 key */
function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

/** 列设置：恢复默认可见列 */
function handleColumnSettingReset() {
  visibleColumnKeys.value = []
}

/** 刷新列表 */
function handleRefresh() {
  loadData()
}

/** 表格 change 占位 */
function handleTableChange() {}
/** 列宽拖拽回调占位 */
function handleResizeColumn() {}
/** 分页页码变更 */
function handlePaginationChange(page: number, size: number) {
  currentPage.value = page
  pageSize.value = size
  loadData()
}

/** 分页每页条数变更（重置到第 1 页） */
function handlePaginationSizeChange(_current: number, size: number) {
  currentPage.value = getTaktDefaultPageIndex()
  pageSize.value = size
  loadData()
}
</script>
