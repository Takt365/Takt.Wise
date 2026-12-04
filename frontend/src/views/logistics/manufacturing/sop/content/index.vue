<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/sop/content -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：SOP 版本实体管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="p-4 flex flex-col min-h-0 h-full">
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
      create-permission="logistics:manufacturing:sop:revision:create"
      update-permission="logistics:manufacturing:sop:revision:update"
      delete-permission="logistics:manufacturing:sop:revision:delete"
      import-permission="logistics:manufacturing:sop:revision:import"
      export-permission="logistics:manufacturing:sop:revision:export"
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

    <!-- 左主右从 -->
    <TaktHeaderLineTableLr
      v-model:master-current="currentPage"
      v-model:master-page-size="pageSize"
      v-model:selecmed-master-key="selecmedMasterKey"
      class="min-h-0 flex-1"
      :master-columns="columns"
      :master-data-source="dataSource"
      :master-loading="loading"
      :master-row-key="getSopRevisionId"
      :master-row-selection="rowSelection"
      master-id-column-key="sopDocRevisionId"
      :master-visible-column-keys="visibleColumnKeys"
      :master-total="total"
      master-entity-scope="company"
      @master-change="handleTableChange"
      @master-resize-column="handleResizeColumn"
      @master-pagination-change="handleMasterPaginationChange"
      @master-select="handleMasterSelect"
    >
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'isLocked'">
          <TaktDictTag
            :value="getSopRevisionField(record, 'isLocked')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'forceLeaderAck'">
          <TaktDictTag
            :value="getSopRevisionField(record, 'forceLeaderAck')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'revisionStatus'">
          <TaktDictTag
            :value="getSopRevisionField(record, 'revisionStatus')"
            dict-type="sys_lifecycle_status"
          />
        </template>
        <template v-else-if="column.key === 'effectiveRule'">
          <TaktDictTag
            :value="getSopRevisionField(record, 'effectiveRule')"
            dict-type="logistics_sop_effective_rule"
          />
        </template>
      </template>
      <template #detail>
        <SopContentPanel
          ref="sopContentPanelRef"
          class="h-full min-h-0 flex-1"
        />
      </template>
    </TaktHeaderLineTableLr>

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
      <SopRevisionForm
        :key="formData?.sopDocRevisionId ?? 'create'"
        ref="formRef"
        :form-data="formData"
        :loading="formLoading"
      />
    </TaktModal>
    <!-- 高级查询抽屉 -->
    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      :storage-key="'takt-query-fields-logistics-manufacturing-sop-content'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('sopDocHeaderId')">
      <a-form-item :label="t('entity.sopdocrevision.sopid')">
        <a-input
          v-model:value="advancedQueryForm.sopDocHeaderId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopdocrevision.sopid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('revision')">
      <a-form-item :label="t('entity.sopdocrevision.revision')">
        <a-input
          v-model:value="advancedQueryForm.revision"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopdocrevision.revision') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('fileUrl')">
      <a-form-item :label="t('entity.sopdocrevision.fileurl')">
        <a-input
          v-model:value="advancedQueryForm.fileUrl"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopdocrevision.fileurl') })"
          show-count
          :maxlength="500"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('changeDesc')">
      <a-form-item :label="t('entity.sopdocrevision.changedesc')">
        <a-input
          v-model:value="advancedQueryForm.changeDesc"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopdocrevision.changedesc') })"
          show-count
          :maxlength="1000"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('ecnId')">
      <a-form-item :label="t('entity.sopdocrevision.ecnid')">
        <a-input
          v-model:value="advancedQueryForm.ecnId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopdocrevision.ecnid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isLocked')">
      <a-form-item :label="t('entity.sopdocrevision.islocked')">
        <TaktSelect
          v-model:value="advancedQueryForm.isLocked"
          dict-type="sys_yes_no"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopdocrevision.islocked') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('forceLeaderAck')">
      <a-form-item :label="t('entity.sopdocrevision.forceleaderack')">
        <TaktSelect
          v-model:value="advancedQueryForm.forceLeaderAck"
          dict-type="sys_yes_no"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopdocrevision.forceleaderack') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('revisionStatus')">
      <a-form-item :label="t('entity.sopdocrevision.revisionstatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.revisionStatus"
          dict-type="sys_lifecycle_status"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopdocrevision.revisionstatus') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('effectiveRule')">
      <a-form-item :label="t('entity.sopdocrevision.effectiverule')">
        <TaktSelect
          v-model:value="advancedQueryForm.effectiveRule"
          dict-type="logistics_sop_effective_rule"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopdocrevision.effectiverule') })"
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

    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: t('entity.sopdocrevision._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        entity-i18n-key="entity.sopdocrevision._self"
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
      :id-column-key="'sopDocRevisionId'"
      :action-column-key="'action'"
      entity-scope="company"
      table-mode="single"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * SOP 版本实体管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/sop/content
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import SopRevisionForm from './components/RevisionForm.vue'
import SopContentPanel from './components/ContentPanel.vue'
import { provideSopRevisionMasterContext } from './composables/useRevisionMasterContext'
import { getSopRevisionList, getSopRevisionById, createSopDocRevision, updateSopDocRevision, deleteSopRevisionById, deleteSopRevisionBatch, getSopRevisionTemplate, importSopDocRevision, exportSopDocRevision, updateSopRevisionStatus } from '@/api/logistics/manufacturing/sop/revision.api'
import type { SopDocRevision, SopRevisionQuery } from '@/types/logistics/manufacturing/sop/revision.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktSopDocRevision')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.sopdocrevision._self') })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<SopDocRevision[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<SopDocRevision | null>(null)
/** 表格多选行 */
const selecmedRows = ref<SopDocRevision[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<SopDocRevision> | null>(null)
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
  sopDocHeaderId: '',
  revision: '',
  fileUrl: '',
  changeDesc: '',
  ecnId: '',
  isLocked: undefined as number | undefined,
  forceLeaderAck: undefined as number | undefined,
  revisionStatus: undefined as number | undefined,
  effectiveRule: undefined as number | undefined,
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() => [
  { key: 'sopDocHeaderId', label: t('entity.sopdocrevision.sopid') },
  { key: 'revision', label: t('entity.sopdocrevision.revision') },
  { key: 'fileUrl', label: t('entity.sopdocrevision.fileurl') },
  { key: 'changeDesc', label: t('entity.sopdocrevision.changedesc') },
  { key: 'ecnId', label: t('entity.sopdocrevision.ecnid') },
  { key: 'isLocked', label: t('entity.sopdocrevision.islocked') },
  { key: 'forceLeaderAck', label: t('entity.sopdocrevision.forceleaderack') },
  { key: 'revisionStatus', label: t('entity.sopdocrevision.revisionstatus') },
  { key: 'effectiveRule', label: t('entity.sopdocrevision.effectiverule') },
  { key: 'createdAtStart', label: t('common.page.entity.createdatstart') },
  { key: 'createdAtEnd', label: t('common.page.entity.createdatend') },
  { key: 'extField', label: t('common.page.entity.extfield') },
  { key: 'remark', label: t('common.page.entity.remark') }])
/** 高级查询当前可见字段 key */
const visibleQueryFieldKeys = ref<string[]>([])
/** 列设置抽屉是否打开 */
const columnSettingVisible = ref(false)
/** 导入对话框是否打开 */
const importVisible = ref(false)
/** 表格当前可见列 key */
const visibleColumnKeys = ref<string[]>([])
/** 实体主键字段名（row-key、API 路径参数） */
const entityIdName = 'sopDocRevisionId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideSopRevisionMasterContext()
const sopContentPanelRef = ref<InstanceType<typeof SopContentPanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {SopRevisionQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<SopRevisionQuery>): SopRevisionQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: SopRevisionQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof SopRevisionQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  assignTrimmed('sopDocHeaderId', form.sopDocHeaderId)
  assignTrimmed('revision', form.revision)
  assignTrimmed('fileUrl', form.fileUrl)
  assignTrimmed('changeDesc', form.changeDesc)
  assignTrimmed('ecnId', form.ecnId)
  if (form.isLocked !== undefined && form.isLocked !== null) {
    query.isLocked = form.isLocked
  }
  if (form.forceLeaderAck !== undefined && form.forceLeaderAck !== null) {
    query.forceLeaderAck = form.forceLeaderAck
  }
  if (form.revisionStatus !== undefined && form.revisionStatus !== null) {
    query.revisionStatus = form.revisionStatus
  }
  if (form.effectiveRule !== undefined && form.effectiveRule !== null) {
    query.effectiveRule = form.effectiveRule
  }
  assignTrimmed('createdAtStart', form.createdAtStart)
  assignTrimmed('createdAtEnd', form.createdAtEnd)
  assignTrimmed('extField', form.extField)
  assignTrimmed('remark', form.remark)
  return query
}
/** 页面挂载：租户上下文就绪后加载分页配置，再拉列表 */
onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  void dictLineStore.loadAllDictLineAsync()
  loadData()
})

/** 主表行点击选中 key（左右主子表高亮） */
const selecmedMasterKey = ref('')

/** 同步主表选中行到右侧明细（子表由 *-panel watch 自动 reload） */
function syncMasterSelection(record: SopDocRevision | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getSopRevisionId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<SopDocRevision>(record)
  const key = getSopRevisionId(row)
  selecmedRowKeys.value = [key]
  selecmedRows.value = [row]
  selecmedRow.value = row
  syncMasterSelection(row)
}

/**
 * 主表分页变更（v-model 已同步页码与 pageSize）
 * @param _page 页码
 * @param _pageSize 每页条数
 */
function handleMasterPaginationChange(_page: number, _pageSize: number) {
  loadData()
}

/** 加载主表详情并回填当前页 dataSource */
async function loadSopRevisionDetail(record: SopDocRevision): Promise<SopDocRevision | null> {
  const id = getSopRevisionId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getSopRevisionById(id)
    const index = dataSource.value.findIndex((row) => getSopRevisionId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as SopDocRevision
    }
    return detail
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    return null
  }
}

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'sopDocRevisionId',
    key: 'sopDocRevisionId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopRevisionField(record, 'sopDocRevisionId') ?? ''
  },
  {
    title: t('entity.sopdocrevision.sopid'),
    dataIndex: 'sopDocHeaderId',
    key: 'sopDocHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopRevisionField(record, 'sopDocHeaderId') ?? ''
  },
  {
    title: t('entity.sopdocrevision.revision'),
    dataIndex: 'revision',
    key: 'revision',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopRevisionField(record, 'revision') ?? ''
  },
  {
    title: t('entity.sopdocrevision.fileurl'),
    dataIndex: 'fileUrl',
    key: 'fileUrl',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopRevisionField(record, 'fileUrl') ?? ''
  },
  {
    title: t('entity.sopdocrevision.changedesc'),
    dataIndex: 'changeDesc',
    key: 'changeDesc',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopRevisionField(record, 'changeDesc') ?? ''
  },
  {
    title: t('entity.sopdocrevision.ecnid'),
    dataIndex: 'ecnId',
    key: 'ecnId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopRevisionField(record, 'ecnId') ?? ''
  },
  {
    title: t('entity.sopdocrevision.islocked'),
    dataIndex: 'isLocked',
    key: 'isLocked',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.sopdocrevision.forceleaderack'),
    dataIndex: 'forceLeaderAck',
    key: 'forceLeaderAck',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.sopdocrevision.revisionstatus'),
    dataIndex: 'revisionStatus',
    key: 'revisionStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.sopdocrevision.effectiverule'),
    dataIndex: 'effectiveRule',
    key: 'effectiveRule',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.sopdocrevision.sopdoc'),
    dataIndex: 'sopDocHeader',
    key: 'sopDocHeader',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopRevisionField(record, 'sopDocHeader') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:manufacturing:sop:revision:update',
        onClick: (record: SopDocRevision) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:manufacturing:sop:revision:delete',
        onClick: (record: SopDocRevision) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getSopRevisionId = (record: Record<string, unknown>): string => readRecordId(record, entityIdName)
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getSopRevisionField = (record: Record<string, unknown>, field: string): unknown => record?.[field]

/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: SopDocRevision[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: SopDocRevision, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (getSopRevisionId(selecmedRow.value) === getSopRevisionId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: SopDocRevision[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
    syncMasterSelection(selecmedRow.value)
  }
}))

/** 加载分页列表 */
async function loadData() {
  loading.value = true
  try {
    const res = await getSopRevisionList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[SopDocRevision] 加载数据失败', { error })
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

/** 重置查询条件并刷新列表 */
function handleReset() {
  queryKeyword.value = ''
  advancedQueryForm.value = {
  sopDocHeaderId: '',
  revision: '',
  fileUrl: '',
  changeDesc: '',
  ecnId: '',
  isLocked: undefined as number | undefined,
  forceLeaderAck: undefined as number | undefined,
  revisionStatus: undefined as number | undefined,
  effectiveRule: undefined as number | undefined,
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
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.sopdocrevision._self') })
  formData.value = null
  formVisible.value = true
  nextTick(() => formRef.value?.resetFields())
}
/** 打开编辑弹窗（主子表：先拉详情含子表） */
async function handleEdit(record: SopDocRevision) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.sopdocrevision._self') })
  formLoading.value = true
  try {
    const detail = await loadSopRevisionDetail(record)
    formData.value = detail ? { ...detail } : { ...record }
    formVisible.value = true
  } finally {
    formLoading.value = false
  }
}

/** 工具栏编辑：打开当前单选行 */
function handleUpdate() {
  if (selecmedRow.value) {
    void handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: t('entity.sopdocrevision._self') }))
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
      await updateSopDocRevision(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: t('entity.sopdocrevision._self') }))
    } else {
      await createSopDocRevision(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: t('entity.sopdocrevision._self') }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  sopContentPanelRef.value?.reload?.()
    }
    loadData()
  } finally {
    formLoading.value = false
  }
}

/** 关闭新增/编辑弹窗（不提交） */
function handleFormCancel() {
  formVisible.value = false
  formData.value = null
  nextTick(() => formRef.value?.resetFields())
}
/** 打开导入对话框 */
function handleImport() {
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getSopRevisionTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件 */
async function handleImportFile(file: File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  return await importSopDocRevision(file, sheetName)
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
    const exportMeta = await exportSopDocRevision(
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
    message.success(t('common.feedback.export.success', { target: t('entity.sopdocrevision._self') }))
  } catch (error: unknown) {
    logger.error('[SopDocRevision] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: t('entity.sopdocrevision._self') })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: SopDocRevision) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: t('entity.sopdocrevision._self'), name: t('common.tip.this.target', { target: t('entity.sopdocrevision._self') }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteSopRevisionById(id)
      message.success(t('common.feedback.deleted', { target: t('entity.sopdocrevision._self') }))
      selecmedRowKeys.value = []
      selecmedRows.value = []
      selecmedRow.value = null
      syncMasterSelection(null)
      loadData()
    }
  })
}
/** 批量删除选中行 */
async function handleDelete() {
  if (selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: t('entity.sopdocrevision._self') }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: t('entity.sopdocrevision._self'), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteSopRevisionBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.sopdocrevision._self') }))
      selecmedRowKeys.value = []
      selecmedRows.value = []
      selecmedRow.value = null
      syncMasterSelection(null)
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
  sopDocHeaderId: '',
  revision: '',
  fileUrl: '',
  changeDesc: '',
  ecnId: '',
  isLocked: undefined as number | undefined,
  forceLeaderAck: undefined as number | undefined,
  revisionStatus: undefined as number | undefined,
  effectiveRule: undefined as number | undefined,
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
</script>
