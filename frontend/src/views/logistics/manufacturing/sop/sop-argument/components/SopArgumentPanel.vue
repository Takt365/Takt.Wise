<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/sop/sop-argument/components -->
<!-- 文件名称：SopArgumentPanel.vue -->
<!-- 功能描述：SOP 工位执行追溯实体主表实体右侧明细 sopExecArgument 独立 CRUD（按主表选中 sopExecHeaderId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="sop-argument-panel flex h-full min-h-0 flex-col overflow-hidden">
    <div class="mb-2 text-sm font-medium text-text">
      {{ t('entity.sopexecargument._self') }}
    </div>
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleQueryReset"
    />
    <TaktToolsBar
      create-permission="logistics:manufacturing:sop:exec:create"
      update-permission="logistics:manufacturing:sop:exec:update"
      delete-permission="logistics:manufacturing:sop:exec:delete"
      import-permission="logistics:manufacturing:sop:exec:import"
      export-permission="logistics:manufacturing:sop:exec:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-expand="false"
      :show-refresh="true"

      :show-import="true"
      :show-export="true"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-fullscreen="true"
      :import-disabled="!hasMasterSelection"
      :export-disabled="!hasMasterSelection"
      :import-loading="loading"
      :export-loading="loading"
      @import="handleImport"
      @export="handleExport"
      @advanced-query="handleAdvancedQuery"
      @column-setting="handleColumnSetting"
      :create-disabled="!hasMasterSelection"
      :update-disabled="updateDisabled"
      :delete-disabled="deleteDisabled"
      :create-loading="loading"
      :update-loading="loading"
      :delete-loading="loading"
      :refresh-loading="loading"
      @create="handleCreate"
      @update="handleUpdate"
      @delete="handleDelete"
      @refresh="handleRefresh"
    />
    <div class="sop-argument-panel__table-wrap min-h-0 flex-1 overflow-hidden">
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :row-key="getSopArgumentId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="sopExecArgumentId"
        :show-pagination="true"
        v-model:current="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        scroll-layout="headerLineLr"
        table-mode="single"
        :show-row-selection="true"
        @change="handleTableChange"
        @pagination-change="handleMasterDetailPaginationChange"
        @resize-column="handleResizeColumn"
      />
    </div>
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <SopArgumentForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterSopExecId"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-logistics-manufacturing-sop-sop-argument-sop-argument"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('sopExecHeaderId')">
      <a-form-item :label="t('entity.sopexecargument.execid')">
        <a-input
          v-model:value="advancedQueryForm.sopExecHeaderId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecargument.execid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('execStepId')">
      <a-form-item :label="t('entity.sopexecargument.execstepid')">
        <a-input
          v-model:value="advancedQueryForm.execStepId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecargument.execstepid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('routingLineArgumentId')">
      <a-form-item :label="t('entity.sopexecargument.routinglineargumentid')">
        <a-input
          v-model:value="advancedQueryForm.routingLineArgumentId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecargument.routinglineargumentid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('paramCode')">
      <a-form-item :label="t('entity.sopexecargument.paramcode')">
        <a-input
          v-model:value="advancedQueryForm.paramCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecargument.paramcode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualValue')">
      <a-form-item :label="t('entity.sopexecargument.actualvalue')">
        <a-input-number
          v-model:value="advancedQueryForm.actualValue"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecargument.actualvalue') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isOutOfRange')">
      <a-form-item :label="t('entity.sopexecargument.isoutofrange')">
        <TaktSelect
          v-model:value="advancedQueryForm.isOutOfRange"
          dict-type="sys_yes_no"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecargument.isoutofrange') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('recordedAtStart')">
      <a-form-item :label="t('entity.sopexecargument.recordedatstart')">
        <a-input
          v-model:value="advancedQueryForm.recordedAtStart"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecargument.recordedatstart') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('recordedAtEnd')">
      <a-form-item :label="t('entity.sopexecargument.recordedatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.recordedAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecargument.recordedatend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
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
      <a-form-item
        name="extField"
        class="takt-form-item-ext-field"
        :label-col="{ style: { width: 'auto', maxWidth: 'none', flex: '0 0 auto' } }"
        :wrapper-col="{ style: { flex: '1 1 0', minWidth: 0 } }"
      >
        <template #label>
          <span class="takt-form-ext-field-label">
            <a-tooltip
              :title="t('common.page.entity.extfieldhint')"
              placement="top"
            >
              <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
            </a-tooltip>
            <span>{{ t('common.page.entity.extfield') }}</span>
          </span>
        </template>
        <a-textarea
          v-model:value="advancedQueryForm.extField"
          :placeholder="t('common.page.form.placeholder.extfield')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('remark')">
      <a-form-item :label="t('common.page.entity.remark')">
        <a-textarea
          v-model:value="advancedQueryForm.remark"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      </template>
    </TaktQueryDrawer>
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: t('entity.sopexecargument._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        entity-i18n-key="entity.sopexecargument._self"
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
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      id-column-key="sopExecArgumentId"
      action-column-key="action"
      entity-scope="company"
      table-mode="single"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * SOP 工位执行追溯实体子表 sopExecArgument 右栏面板
 * @module views/logistics/manufacturing/sop/sop-argument/components
 */
import { message, Modal } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'
import SopArgumentForm from './SopArgumentForm.vue'
import { useSopExecMasterContext } from '../composables/useExecMasterContext'
import {
  getSopArgumentList,
  getSopArgumentById,
  createSopExecArgument,
  updateSopExecArgument,
  deleteSopArgumentById,
  deleteSopArgumentBatch,
  getSopArgumentTemplate,
  importSopExecArgument,
  exportSopExecArgument,
} from '@/api/logistics/manufacturing/sop/sopExecArgument.api'
import type { SopExecArgument, SopArgumentQuery } from '@/types/logistics/manufacturing/sop/sopExecArgument.types'

const { t } = useI18n()
const { selecmedMasterRow } = useSopExecMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktSopExecArgument')
/** 快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.sopexecargument._self') }),
)

const loading = ref(false)
const dataSource = ref<SopExecArgument[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')
const selecmedRow = ref<SopExecArgument | null>(null)
const selecmedRows = ref<SopExecArgument[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<SopExecArgument>>({})
const formLoading = ref(false)
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

const advancedQueryVisible = ref(false)
const advancedQueryForm = ref({
  sopExecHeaderId: '',
  execStepId: '',
  routingLineArgumentId: '',
  paramCode: '',
  actualValue: undefined as number | undefined,
  isOutOfRange: undefined as number | undefined,
  recordedAtStart: '',
  recordedAtEnd: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() => [
  { key: 'sopExecHeaderId', label: t('entity.sopexecargument.execid') },
  { key: 'execStepId', label: t('entity.sopexecargument.execstepid') },
  { key: 'routingLineArgumentId', label: t('entity.sopexecargument.routinglineargumentid') },
  { key: 'paramCode', label: t('entity.sopexecargument.paramcode') },
  { key: 'actualValue', label: t('entity.sopexecargument.actualvalue') },
  { key: 'isOutOfRange', label: t('entity.sopexecargument.isoutofrange') },
  { key: 'recordedAtStart', label: t('entity.sopexecargument.recordedatstart') },
  { key: 'recordedAtEnd', label: t('entity.sopexecargument.recordedatend') },
  { key: 'createdAtStart', label: t('common.page.entity.createdatstart') },
  { key: 'createdAtEnd', label: t('common.page.entity.createdatend') },
  { key: 'extField', label: t('common.page.entity.extfield') },
  { key: 'remark', label: t('common.page.entity.remark') }])

/**
 * 高级查询字段标签
 * @param key 字段 key
 */
function fieldLabel(key: string): string {
  return queryFieldsMeta.value.find((f) => f.key === key)?.label ?? key
}

function handleAdvancedQuery() {
  advancedQueryVisible.value = true
}

function handleAdvancedQuerySubmit() {
  advancedQueryVisible.value = false
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleAdvancedQueryReset() {
  advancedQueryForm.value = {
  sopExecHeaderId: '',
  execStepId: '',
  routingLineArgumentId: '',
  paramCode: '',
  actualValue: undefined as number | undefined,
  isOutOfRange: undefined as number | undefined,
  recordedAtStart: '',
  recordedAtEnd: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
  }
}
const columnSettingVisible = ref(false)
const visibleColumnKeys = ref<string[]>([])

function handleColumnSetting() {
  columnSettingVisible.value = true
}

function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

function handleColumnSettingReset() {
  visibleColumnKeys.value = []
}
const importVisible = ref(false)

const entityIdName = 'sopExecArgumentId'
const hasMasterSelection = computed(() => !!selecmedMasterRow.value?.sopExecHeaderId)
const masterSopExecId = computed(() => selecmedMasterRow.value?.sopExecHeaderId ?? '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getSopArgumentId(record: SopExecArgument | Record<string, unknown>): string {
  return String((record as SopExecArgument)?.[entityIdName] ?? '')
}

function getSopArgumentField(record: SopExecArgument | Record<string, unknown>, field: string): unknown {
  return (record as SopExecArgument)?.[field as keyof SopExecArgument]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'sopExecArgumentId',
    key: 'sopExecArgumentId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'sopExecArgumentId') ?? ''),
  },
  {
    title: t('entity.sopexecargument.execid'),
    dataIndex: 'sopExecHeaderId',
    key: 'sopExecHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'sopExecHeaderId') ?? ''),
  },
  {
    title: t('entity.sopexecargument.execstepid'),
    dataIndex: 'execStepId',
    key: 'execStepId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'execStepId') ?? ''),
  },
  {
    title: t('entity.sopexecargument.routinglineargumentid'),
    dataIndex: 'routingLineArgumentId',
    key: 'routingLineArgumentId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'routingLineArgumentId') ?? ''),
  },
  {
    title: t('entity.sopexecargument.paramcode'),
    dataIndex: 'paramCode',
    key: 'paramCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'paramCode') ?? ''),
  },
  {
    title: t('entity.sopexecargument.actualvalue'),
    dataIndex: 'actualValue',
    key: 'actualValue',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'actualValue') ?? ''),
  },
  {
    title: t('entity.sopexecargument.isoutofrange'),
    dataIndex: 'isOutOfRange',
    key: 'isOutOfRange',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'isOutOfRange') ?? ''),
  },
  {
    title: t('entity.sopexecargument.recordedat'),
    dataIndex: 'recordedAt',
    key: 'recordedAt',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'recordedAt') ?? ''),
  },
  {
    title: t('entity.sopexecargument.exec'),
    dataIndex: 'exec',
    key: 'exec',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: SopExecArgument }) =>
      String(getSopArgumentField(record, 'exec') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:manufacturing:sop:exec:update',
        onClick: (record: SopExecArgument) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:manufacturing:sop:exec:delete',
        onClick: (record: SopExecArgument) => void handleDeleteOne(record),
      }],
  })])

const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: SopExecArgument[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: SopExecArgument, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (getSopArgumentId(selecmedRow.value) === getSopArgumentId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: SopExecArgument[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: SopExecArgument) {
  const key = getSopArgumentId(record)
  return {
    onClick: () => {
      selecmedRowKeys.value = [key]
      selecmedRows.value = [record]
      selecmedRow.value = record
    },
    class: selecmedRowKeys.value.includes(key)
      ? 'takt-header-line-table-row-selecmed cursor-pointer'
      : 'cursor-pointer',
  }
}

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {SopArgumentQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<SopArgumentQuery>): SopArgumentQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: SopArgumentQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    sopExecHeaderId: masterSopExecId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof SopArgumentQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  assignTrimmed('sopExecHeaderId', form.sopExecHeaderId)
  assignTrimmed('execStepId', form.execStepId)
  assignTrimmed('routingLineArgumentId', form.routingLineArgumentId)
  assignTrimmed('paramCode', form.paramCode)
  if (form.actualValue !== undefined && form.actualValue !== null) {
    query.actualValue = form.actualValue
  }
  if (form.isOutOfRange !== undefined && form.isOutOfRange !== null) {
    query.isOutOfRange = form.isOutOfRange
  }
  assignTrimmed('recordedAtStart', form.recordedAtStart)
  assignTrimmed('recordedAtEnd', form.recordedAtEnd)
  assignTrimmed('createdAtStart', form.createdAtStart)
  assignTrimmed('createdAtEnd', form.createdAtEnd)
  assignTrimmed('extField', form.extField)
  assignTrimmed('remark', form.remark)
  return query
}

async function loadData() {
  if (!hasMasterSelection.value) {
    dataSource.value = []
    total.value = 0
    selecmedRowKeys.value = []
    selecmedRows.value = []
    selecmedRow.value = null
    return
  }
  loading.value = true
  try {
    const res = await getSopArgumentList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.load.data.failed'))
    dataSource.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

function reload() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

/** 主表选中变更时自动加载子表 */
watch(masterSopExecId, () => {
  reload()
}, { immediate: true })

/** 租户/公司切换时刷新子表 */
useTableRefresh(loadData)

function handleSearch() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleQueryReset() {
  queryKeyword.value = ''
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleCreate() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.sopexecargument._self') })
  formData.value = {}
  formVisible.value = true
}

async function handleEdit(record: SopExecArgument) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.sopexecargument._self') })
  formLoading.value = true
  try {
    const detail = await getSopArgumentById(getSopArgumentId(record))
    formData.value = detail ? { ...detail } : { ...record }
    formVisible.value = true
  } finally {
    formLoading.value = false
  }
}

function handleUpdate() {
  if (selecmedRow.value) {
    void handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.edit'),
      entity: t('entity.sopexecargument._self'),
    }))
  }
}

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
    const payload = refInst.getValues?.()
    const id = formData.value?.sopExecArgumentId
    if (id) {
      await updateSopExecArgument(id, payload)
      message.success(t('common.feedback.updated', { target: t('entity.sopexecargument._self') }))
    } else {
      await createSopExecArgument(payload)
      message.success(t('common.feedback.created', { target: t('entity.sopexecargument._self') }))
    }
    formVisible.value = false
    await loadData()
  } finally {
    formLoading.value = false
  }
}

function handleFormCancel() {
  formVisible.value = false
}

async function handleDeleteOne(record: SopExecArgument) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: t('entity.sopexecargument._self'),
      name: t('common.tip.this.target', { target: t('entity.sopexecargument._self') }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteSopArgumentById(getSopArgumentId(record))
      message.success(t('common.feedback.deleted', { target: t('entity.sopexecargument._self') }))
      await loadData()
    },
  })
}

async function handleDelete() {
  if (!hasMasterSelection.value || selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.delete'),
      entity: t('entity.sopexecargument._self'),
    }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', {
      entity: t('entity.sopexecargument._self'),
      count: selecmedRows.value.length,
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = selecmedRows.value.map((r) => getSopArgumentId(r)).filter(Boolean)
      await deleteSopArgumentBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.sopexecargument._self') }))
      await loadData()
    },
  })
}

function handleRefresh() {
  void loadData()
}

function handleImport() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  importVisible.value = true
}

async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getSopArgumentTemplate(sheetName, fileName)
  return (res as { data?: Blob }).data ?? (res as Blob)
}

async function handleImportFile(
  file: File,
  sheetName?: string,
): Promise<{ success: number; fail: number; errors: string[] }> {
  return await importSopExecArgument(file, sheetName)
}

function handleImportSuccess(result: { success: number; fail: number; errors: string[] }) {
  void loadData()
  if (result.fail === 0) {
    setTimeout(() => {
      importVisible.value = false
    }, 2000)
  }
}

function handleImportCancel() {
  importVisible.value = false
}
async function handleExport() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  try {
    loading.value = true
    const exportMeta = await exportSopExecArgument(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const fileName = resolveExportDownloadFileName({
      contentDisposition: (exportMeta as { contentDisposition?: string | null }).contentDisposition ?? null,
      contentType: (exportMeta as { contentType?: string | null }).contentType ?? null,
      fallbackBase,
    })
    const blob = (exportMeta as { blob?: Blob }).blob ?? (exportMeta as Blob)
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    setTimeout(() => window.URL.revokeObjectURL(url), 100)
    message.success(t('common.feedback.export.success', { target: t('entity.sopexecargument._self') }))
  } catch (error: unknown) {
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.export.failed', { target: t('entity.sopexecargument._self') }))
  } finally {
    loading.value = false
  }
}
function handleTableChange() {}

function handleResizeColumn() {}

/**
 * 主子表内嵌分页变更
 * @param page 页码
 * @param size 每页条数
 */
function handleMasterDetailPaginationChange(page: number, size: number) {
  currentPage.value = page
  pageSize.value = size
  void loadData()
}

defineExpose({ reload, loadData })
</script>
