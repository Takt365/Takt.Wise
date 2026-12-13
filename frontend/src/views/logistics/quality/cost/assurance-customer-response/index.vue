<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/quality/cost/assurance-customer-response -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：品质业务主表管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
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
      create-permission="logistics:quality:cost:assurance:create"
      update-permission="logistics:quality:cost:assurance:update"
      delete-permission="logistics:quality:cost:assurance:delete"
      import-permission="logistics:quality:cost:assurance:import"
      export-permission="logistics:quality:cost:assurance:export"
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
      :master-row-key="getQualityAssuranceHeaderId"
      :master-row-selection="rowSelection"
      master-id-column-key="qualityAssuranceHeaderId"
      :master-visible-column-keys="visibleColumnKeys"
      :master-total="total"
      master-entity-scope="company"
      @master-change="handleTableChange"
      @master-resize-column="handleResizeColumn"
      @master-pagination-change="handleMasterPaginationChange"
      @master-select="handleMasterSelect"
    >
      <template #detail>
        <QualityAssuranceCustomerResponsePanel
          ref="qualityAssuranceCustomerResponsePanelRef"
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
      <QualityAssuranceHeaderForm
        :key="formData?.qualityAssuranceHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-logistics-quality-cost-assurance-customer-response'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('qualityAssuranceCode')">
      <a-form-item :label="t('entity.qualityassuranceheader.code')">
        <a-input
          v-model:value="advancedQueryForm.qualityAssuranceCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityassuranceheader.code') })"
          show-count
          :maxlength="30"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assuranceMonth')">
      <a-form-item :label="t('entity.qualityassuranceheader.assurancemonth')">
        <a-input
          v-model:value="advancedQueryForm.assuranceMonth"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityassuranceheader.assurancemonth') })"
          show-count
          :maxlength="7"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('customerName')">
      <a-form-item :label="t('entity.qualityassuranceheader.customername')">
        <a-input
          v-model:value="advancedQueryForm.customerName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityassuranceheader.customername') })"
          show-count
          :maxlength="50"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('debitNoteCode')">
      <a-form-item :label="t('entity.qualityassuranceheader.debitnoteCode')">
        <a-textarea
          v-model:value="advancedQueryForm.debitNoteCode"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.qualityassuranceheader.debitnoteCode') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('recordGroupName')">
      <a-form-item :label="t('entity.qualityassuranceheader.recordgroupname')">
        <a-input
          v-model:value="advancedQueryForm.recordGroupName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityassuranceheader.recordgroupname') })"
          show-count
          :maxlength="30"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalQualityCost')">
      <a-form-item :label="t('entity.qualityassuranceheader.totalqualitycost')">
        <a-input-number
          v-model:value="advancedQueryForm.totalQualityCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityassuranceheader.totalqualitycost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('currencyCode')">
      <a-form-item :label="t('entity.qualityassuranceheader.currencyCode')">
        <a-input
          v-model:value="advancedQueryForm.currencyCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityassuranceheader.currencyCode') })"
          show-count
          :maxlength="3"
          allow-clear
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
      </template>
    </TaktQueryDrawer>

    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: t('entity.qualityassuranceheader._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        entity-i18n-key="entity.qualityassuranceheader._self"
        file-type="xlsx"
        :sheet-name="workbookNames.templateSheet"
        :template-file-name="workbookNames.fileBase"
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
      :id-column-key="'qualityAssuranceHeaderId'"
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
 * 品质业务主表管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/quality/cost/assurance-customer-response
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import QualityAssuranceHeaderForm from './components/AssuranceForm.vue'
import QualityAssuranceCustomerResponsePanel from './components/AssuranceCustomerResponsePanel.vue'
import { provideQualityAssuranceMasterContext } from './composables/useAssuranceMasterContext'
import { getQualityAssuranceHeaderList, getQualityAssuranceHeaderById, createQualityAssuranceHeader, updateQualityAssuranceHeader, deleteQualityAssuranceHeaderById, deleteQualityAssuranceHeaderBatch, getQualityAssuranceHeaderTemplate, importQualityAssuranceHeader, exportQualityAssuranceHeader } from '@/api/logistics/quality/cost/assuranceHeader.api'
import type { QualityAssuranceHeader, QualityAssuranceHeaderQuery } from '@/types/logistics/quality/cost/assuranceHeader.types'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktQualityAssuranceHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktQualityAssuranceHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.qualityassuranceheader._self') })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<QualityAssuranceHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<QualityAssuranceHeader | null>(null)
/** 表格多选行 */
const selecmedRows = ref<QualityAssuranceHeader[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<QualityAssuranceHeader> | null>(null)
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
  plantCode: '',
  qualityAssuranceCode: '',
  assuranceMonth: '',
  customerName: '',
  debitNoteCode: '',
  recordGroupName: '',
  totalQualityCost: undefined as number | undefined,
  currencyCode: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() => [
  { key: 'qualityAssuranceCode', label: t('entity.qualityassuranceheader.code') },
  { key: 'assuranceMonth', label: t('entity.qualityassuranceheader.assurancemonth') },
  { key: 'customerName', label: t('entity.qualityassuranceheader.customername') },
  { key: 'debitNoteCode', label: t('entity.qualityassuranceheader.debitnoteCode') },
  { key: 'recordGroupName', label: t('entity.qualityassuranceheader.recordgroupname') },
  { key: 'totalQualityCost', label: t('entity.qualityassuranceheader.totalqualitycost') },
  { key: 'currencyCode', label: t('entity.qualityassuranceheader.currencyCode') },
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
const entityIdName = 'qualityAssuranceHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideQualityAssuranceMasterContext()
const qualityAssuranceCustomerResponsePanelRef = ref<InstanceType<typeof QualityAssuranceCustomerResponsePanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {QualityAssuranceHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<QualityAssuranceHeaderQuery>): QualityAssuranceHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: QualityAssuranceHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof QualityAssuranceHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  assignTrimmed('plantCode', form.plantCode)
  assignTrimmed('qualityAssuranceCode', form.qualityAssuranceCode)
  assignTrimmed('assuranceMonth', form.assuranceMonth)
  assignTrimmed('customerName', form.customerName)
  assignTrimmed('debitNoteCode', form.debitNoteCode)
  assignTrimmed('recordGroupName', form.recordGroupName)
  if (form.totalQualityCost !== undefined && form.totalQualityCost !== null) {
    query.totalQualityCost = form.totalQualityCost
  }
  assignTrimmed('currencyCode', form.currencyCode)
  assignTrimmed('createdAtStart', form.createdAtStart)
  assignTrimmed('createdAtEnd', form.createdAtEnd)
  assignTrimmed('extField', form.extField)
  assignTrimmed('remark', form.remark)
  return query
}
/** 页面挂载：租户上下文就绪后加载分页配置，再拉列表 */
onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  loadData()
})

/** 主表行点击选中 key（左右主子表高亮） */
const selecmedMasterKey = ref('')

/** 同步主表选中行到右侧明细（子表由 *-panel watch 自动 reload） */
function syncMasterSelection(record: QualityAssuranceHeader | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getQualityAssuranceHeaderId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<QualityAssuranceHeader>(record)
  const key = getQualityAssuranceHeaderId(row)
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
async function loadQualityAssuranceDetail(record: QualityAssuranceHeader): Promise<QualityAssuranceHeader | null> {
  const id = getQualityAssuranceHeaderId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getQualityAssuranceHeaderById(id)
    const index = dataSource.value.findIndex((row) => getQualityAssuranceHeaderId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as QualityAssuranceHeader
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
    dataIndex: 'qualityAssuranceHeaderId',
    key: 'qualityAssuranceHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'qualityAssuranceHeaderId') ?? ''
  },
  {
    title: t('common.page.entity.plantcode'),
    dataIndex: 'plantCode',
    key: 'plantCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'plantCode') ?? ''
  },
  {
    title: t('entity.qualityassuranceheader.code'),
    dataIndex: 'qualityAssuranceCode',
    key: 'qualityAssuranceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'qualityAssuranceCode') ?? ''
  },
  {
    title: t('entity.qualityassuranceheader.assurancemonth'),
    dataIndex: 'assuranceMonth',
    key: 'assuranceMonth',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'assuranceMonth') ?? ''
  },
  {
    title: t('entity.qualityassuranceheader.customername'),
    dataIndex: 'customerName',
    key: 'customerName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'customerName') ?? ''
  },
  {
    title: t('entity.qualityassuranceheader.debitnoteCode'),
    dataIndex: 'debitNoteCode',
    key: 'debitNoteCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'debitNoteCode') ?? ''
  },
  {
    title: t('entity.qualityassuranceheader.recordgroupname'),
    dataIndex: 'recordGroupName',
    key: 'recordGroupName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'recordGroupName') ?? ''
  },
  {
    title: t('entity.qualityassuranceheader.totalqualitycost'),
    dataIndex: 'totalQualityCost',
    key: 'totalQualityCost',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'totalQualityCost') ?? ''
  },
  {
    title: t('entity.qualityassuranceheader.currencyCode'),
    dataIndex: 'currencyCode',
    key: 'currencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getQualityAssuranceHeaderField(record, 'currencyCode') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:quality:cost:assurance:update',
        onClick: (record: QualityAssuranceHeader) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:quality:cost:assurance:delete',
        onClick: (record: QualityAssuranceHeader) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getQualityAssuranceHeaderId = (record: Record<string, unknown>): string => readRecordId(record, entityIdName)
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getQualityAssuranceHeaderField = (record: Record<string, unknown>, field: string): unknown => record?.[field]

/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: QualityAssuranceHeader[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: QualityAssuranceHeader, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (getQualityAssuranceHeaderId(selecmedRow.value) === getQualityAssuranceHeaderId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: QualityAssuranceHeader[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
    syncMasterSelection(selecmedRow.value)
  }
}))

/** 加载分页列表 */
async function loadData() {
  loading.value = true
  try {
    const res = await getQualityAssuranceHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[QualityAssuranceHeader] 加载数据失败', { error })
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
  plantCode: '',
  qualityAssuranceCode: '',
  assuranceMonth: '',
  customerName: '',
  debitNoteCode: '',
  recordGroupName: '',
  totalQualityCost: undefined as number | undefined,
  currencyCode: '',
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
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.qualityassuranceheader._self') })
  formData.value = null
  formVisible.value = true
  nextTick(() => formRef.value?.resetFields())
}
/** 打开编辑弹窗（主子表：先拉详情含子表） */
async function handleEdit(record: QualityAssuranceHeader) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.qualityassuranceheader._self') })
  formLoading.value = true
  try {
    const detail = await loadQualityAssuranceDetail(record)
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
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: t('entity.qualityassuranceheader._self') }))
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
      await updateQualityAssuranceHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: t('entity.qualityassuranceheader._self') }))
    } else {
      await createQualityAssuranceHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: t('entity.qualityassuranceheader._self') }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  qualityAssuranceCustomerResponsePanelRef.value?.reload?.()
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
  const res = await getQualityAssuranceHeaderTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件 */
async function handleImportFile(file: File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  return await importQualityAssuranceHeader(file, sheetName)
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
    const exportMeta = await exportQualityAssuranceHeader(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      workbookNames.exportFileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${workbookNames.exportFileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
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
    message.success(t('common.feedback.export.success', { target: t('entity.qualityassuranceheader._self') }))
  } catch (error: unknown) {
    logger.error('[QualityAssuranceHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: t('entity.qualityassuranceheader._self') })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: QualityAssuranceHeader) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: t('entity.qualityassuranceheader._self'), name: t('common.tip.this.target', { target: t('entity.qualityassuranceheader._self') }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteQualityAssuranceHeaderById(id)
      message.success(t('common.feedback.deleted', { target: t('entity.qualityassuranceheader._self') }))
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
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: t('entity.qualityassuranceheader._self') }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: t('entity.qualityassuranceheader._self'), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteQualityAssuranceHeaderBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.qualityassuranceheader._self') }))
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
  plantCode: '',
  qualityAssuranceCode: '',
  assuranceMonth: '',
  customerName: '',
  debitNoteCode: '',
  recordGroupName: '',
  totalQualityCost: undefined as number | undefined,
  currencyCode: '',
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
