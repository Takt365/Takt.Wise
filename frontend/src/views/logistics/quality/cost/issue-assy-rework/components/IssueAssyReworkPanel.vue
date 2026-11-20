<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/quality/cost/issue-assy-rework/components -->
<!-- 文件名称：IssueAssyReworkPanel.vue -->
<!-- 功能描述：品质问题应对主表主表实体右侧明细 qualityIssueAssyRework 独立 CRUD（按主表选中 qualityIssueHeaderId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="issue-assy-rework-panel flex h-full min-h-0 flex-col overflow-hidden">
    <div class="mb-2 text-sm font-medium text-text">
      {{ t('entity.qualityissueassyrework._self') }}
    </div>
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleQueryReset"
    />
    <TaktToolsBar
      create-permission="logistics:quality:cost:issue:create"
      update-permission="logistics:quality:cost:issue:update"
      delete-permission="logistics:quality:cost:issue:delete"
      import-permission="logistics:quality:cost:issue:import"
      export-permission="logistics:quality:cost:issue:export"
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
    <div class="issue-assy-rework-panel__table-wrap min-h-0 flex-1 overflow-hidden">
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :row-key="getQualityIssueAssyReworkId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="qualityIssueAssyReworkId"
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
      <QualityIssueAssyReworkForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterQualityIssueId"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-logistics-quality-cost-issue-assy-rework-issue-assy-rework"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('qualityIssueCode')">
      <a-form-item :label="t('entity.qualityissueassyrework.qualityissuecode')">
        <a-input
          v-model:value="advancedQueryForm.qualityIssueCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.qualityissuecode') })"
          show-count
          :maxlength="30"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('lineNumber')">
      <a-form-item :label="t('entity.qualityissueassyrework.linenumber')">
        <a-input-number
          v-model:value="advancedQueryForm.lineNumber"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.linenumber') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyDefectParts')">
      <a-form-item :label="t('entity.qualityissueassyrework.assydefectparts')">
        <a-input
          v-model:value="advancedQueryForm.assyDefectParts"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assydefectparts') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyReworkCost')">
      <a-form-item :label="t('entity.qualityissueassyrework.assyreworkcost')">
        <a-input-number
          v-model:value="advancedQueryForm.assyReworkCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assyreworkcost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyReworkTimeMinutes')">
      <a-form-item :label="t('entity.qualityissueassyrework.assyreworktimeminutes')">
        <a-input-number
          v-model:value="advancedQueryForm.assyReworkTimeMinutes"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assyreworktimeminutes') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyReinspectionTimeMinutes')">
      <a-form-item :label="t('entity.qualityissueassyrework.assyreinspectiontimeminutes')">
        <a-input-number
          v-model:value="advancedQueryForm.assyReinspectionTimeMinutes"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assyreinspectiontimeminutes') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyTravelCost')">
      <a-form-item :label="t('entity.qualityissueassyrework.assytravelcost')">
        <a-input-number
          v-model:value="advancedQueryForm.assyTravelCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assytravelcost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyWarehouseCost')">
      <a-form-item :label="t('entity.qualityissueassyrework.assywarehousecost')">
        <a-input-number
          v-model:value="advancedQueryForm.assyWarehouseCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assywarehousecost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyOtherExpenses')">
      <a-form-item :label="t('entity.qualityissueassyrework.assyotherexpenses')">
        <a-input-number
          v-model:value="advancedQueryForm.assyOtherExpenses"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assyotherexpenses') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyReworkNote')">
      <a-form-item :label="t('entity.qualityissueassyrework.assyreworknote')">
        <a-textarea
          v-model:value="advancedQueryForm.assyReworkNote"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.qualityissueassyrework.assyreworknote') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyScrapCost')">
      <a-form-item :label="t('entity.qualityissueassyrework.assyscrapcost')">
        <a-input-number
          v-model:value="advancedQueryForm.assyScrapCost"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assyscrapcost') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyCustomerName')">
      <a-form-item :label="t('entity.qualityissueassyrework.assycustomername')">
        <a-input
          v-model:value="advancedQueryForm.assyCustomerName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assycustomername') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyDebitNoteCode')">
      <a-form-item :label="t('entity.qualityissueassyrework.assydebitnoteCode')">
        <a-textarea
          v-model:value="advancedQueryForm.assyDebitNoteCode"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.qualityissueassyrework.assydebitnoteCode') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyOtherExpenses2')">
      <a-form-item :label="t('entity.qualityissueassyrework.assyotherexpenses2')">
        <a-input-number
          v-model:value="advancedQueryForm.assyOtherExpenses2"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.assyotherexpenses2') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assyNote')">
      <a-form-item :label="t('entity.qualityissueassyrework.assynote')">
        <a-textarea
          v-model:value="advancedQueryForm.assyNote"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.qualityissueassyrework.assynote') })"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('responseGroupName')">
      <a-form-item :label="t('entity.qualityissueassyrework.responsegroupname')">
        <a-input
          v-model:value="advancedQueryForm.responseGroupName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.qualityissueassyrework.responsegroupname') })"
          show-count
          :maxlength="20"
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
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: t('entity.qualityissueassyrework._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        entity-i18n-key="entity.qualityissueassyrework._self"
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
      id-column-key="qualityIssueAssyReworkId"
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
 * 品质问题应对主表子表 qualityIssueAssyRework 右栏面板
 * @module views/logistics/quality/cost/issue-assy-rework/components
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
import QualityIssueAssyReworkForm from './IssueAssyReworkForm.vue'
import { useQualityIssueMasterContext } from '../composables/useIssueMasterContext'
import {
  getQualityIssueAssyReworkList,
  getQualityIssueAssyReworkById,
  createQualityIssueAssyRework,
  updateQualityIssueAssyRework,
  deleteQualityIssueAssyReworkById,
  deleteQualityIssueAssyReworkBatch,
  getQualityIssueAssyReworkTemplate,
  importQualityIssueAssyRework,
  exportQualityIssueAssyRework,
} from '@/api/logistics/quality/cost/issueAssyRework.api'
import type { QualityIssueAssyRework, QualityIssueAssyReworkQuery } from '@/types/logistics/quality/cost/issueAssyRework.types'

const { t } = useI18n()
const { selecmedMasterRow } = useQualityIssueMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktQualityIssueAssyRework')
/** 快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.qualityissueassyrework._self') }),
)

const loading = ref(false)
const dataSource = ref<QualityIssueAssyRework[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')
const selecmedRow = ref<QualityIssueAssyRework | null>(null)
const selecmedRows = ref<QualityIssueAssyRework[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<QualityIssueAssyRework>>({})
const formLoading = ref(false)
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

const advancedQueryVisible = ref(false)
const advancedQueryForm = ref({
  qualityIssueCode: '',
  lineNumber: undefined as number | undefined,
  assyDefectParts: '',
  assyReworkCost: undefined as number | undefined,
  assyReworkTimeMinutes: undefined as number | undefined,
  assyReinspectionTimeMinutes: undefined as number | undefined,
  assyTravelCost: undefined as number | undefined,
  assyWarehouseCost: undefined as number | undefined,
  assyOtherExpenses: undefined as number | undefined,
  assyReworkNote: '',
  assyScrapCost: undefined as number | undefined,
  assyCustomerName: '',
  assyDebitNoteCode: '',
  assyOtherExpenses2: undefined as number | undefined,
  assyNote: '',
  responseGroupName: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() => [
  { key: 'qualityIssueCode', label: t('entity.qualityissueassyrework.qualityissuecode') },
  { key: 'lineNumber', label: t('entity.qualityissueassyrework.linenumber') },
  { key: 'assyDefectParts', label: t('entity.qualityissueassyrework.assydefectparts') },
  { key: 'assyReworkCost', label: t('entity.qualityissueassyrework.assyreworkcost') },
  { key: 'assyReworkTimeMinutes', label: t('entity.qualityissueassyrework.assyreworktimeminutes') },
  { key: 'assyReinspectionTimeMinutes', label: t('entity.qualityissueassyrework.assyreinspectiontimeminutes') },
  { key: 'assyTravelCost', label: t('entity.qualityissueassyrework.assytravelcost') },
  { key: 'assyWarehouseCost', label: t('entity.qualityissueassyrework.assywarehousecost') },
  { key: 'assyOtherExpenses', label: t('entity.qualityissueassyrework.assyotherexpenses') },
  { key: 'assyReworkNote', label: t('entity.qualityissueassyrework.assyreworknote') },
  { key: 'assyScrapCost', label: t('entity.qualityissueassyrework.assyscrapcost') },
  { key: 'assyCustomerName', label: t('entity.qualityissueassyrework.assycustomername') },
  { key: 'assyDebitNoteCode', label: t('entity.qualityissueassyrework.assydebitnoteCode') },
  { key: 'assyOtherExpenses2', label: t('entity.qualityissueassyrework.assyotherexpenses2') },
  { key: 'assyNote', label: t('entity.qualityissueassyrework.assynote') },
  { key: 'responseGroupName', label: t('entity.qualityissueassyrework.responsegroupname') },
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
  qualityIssueCode: '',
  lineNumber: undefined as number | undefined,
  assyDefectParts: '',
  assyReworkCost: undefined as number | undefined,
  assyReworkTimeMinutes: undefined as number | undefined,
  assyReinspectionTimeMinutes: undefined as number | undefined,
  assyTravelCost: undefined as number | undefined,
  assyWarehouseCost: undefined as number | undefined,
  assyOtherExpenses: undefined as number | undefined,
  assyReworkNote: '',
  assyScrapCost: undefined as number | undefined,
  assyCustomerName: '',
  assyDebitNoteCode: '',
  assyOtherExpenses2: undefined as number | undefined,
  assyNote: '',
  responseGroupName: '',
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

const entityIdName = 'qualityIssueAssyReworkId'
const hasMasterSelection = computed(() => !!selecmedMasterRow.value?.qualityIssueHeaderId)
const masterQualityIssueId = computed(() => selecmedMasterRow.value?.qualityIssueHeaderId ?? '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getQualityIssueAssyReworkId(record: QualityIssueAssyRework | Record<string, unknown>): string {
  return String((record as QualityIssueAssyRework)?.[entityIdName] ?? '')
}

function getQualityIssueAssyReworkField(record: QualityIssueAssyRework | Record<string, unknown>, field: string): unknown {
  return (record as QualityIssueAssyRework)?.[field as keyof QualityIssueAssyRework]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'qualityIssueAssyReworkId',
    key: 'qualityIssueAssyReworkId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'qualityIssueAssyReworkId') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.qualityissuecode'),
    dataIndex: 'qualityIssueCode',
    key: 'qualityIssueCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'qualityIssueCode') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.linenumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'lineNumber') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.assydefectparts'),
    dataIndex: 'assyDefectParts',
    key: 'assyDefectParts',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'assyDefectParts') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.assyreworkcost'),
    dataIndex: 'assyReworkCost',
    key: 'assyReworkCost',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'assyReworkCost') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.assyreworktimeminutes'),
    dataIndex: 'assyReworkTimeMinutes',
    key: 'assyReworkTimeMinutes',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'assyReworkTimeMinutes') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.assyreinspectiontimeminutes'),
    dataIndex: 'assyReinspectionTimeMinutes',
    key: 'assyReinspectionTimeMinutes',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'assyReinspectionTimeMinutes') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.assytravelcost'),
    dataIndex: 'assyTravelCost',
    key: 'assyTravelCost',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'assyTravelCost') ?? ''),
  },
  {
    title: t('entity.qualityissueassyrework.assywarehousecost'),
    dataIndex: 'assyWarehouseCost',
    key: 'assyWarehouseCost',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: QualityIssueAssyRework }) =>
      String(getQualityIssueAssyReworkField(record, 'assyWarehouseCost') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:quality:cost:issue:update',
        onClick: (record: QualityIssueAssyRework) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:quality:cost:issue:delete',
        onClick: (record: QualityIssueAssyRework) => void handleDeleteOne(record),
      }],
  })])

const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: QualityIssueAssyRework[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: QualityIssueAssyRework, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (getQualityIssueAssyReworkId(selecmedRow.value) === getQualityIssueAssyReworkId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: QualityIssueAssyRework[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: QualityIssueAssyRework) {
  const key = getQualityIssueAssyReworkId(record)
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
 * @returns {QualityIssueAssyReworkQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<QualityIssueAssyReworkQuery>): QualityIssueAssyReworkQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: QualityIssueAssyReworkQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    qualityIssueHeaderId: masterQualityIssueId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof QualityIssueAssyReworkQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  assignTrimmed('qualityIssueCode', form.qualityIssueCode)
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  assignTrimmed('assyDefectParts', form.assyDefectParts)
  if (form.assyReworkCost !== undefined && form.assyReworkCost !== null) {
    query.assyReworkCost = form.assyReworkCost
  }
  if (form.assyReworkTimeMinutes !== undefined && form.assyReworkTimeMinutes !== null) {
    query.assyReworkTimeMinutes = form.assyReworkTimeMinutes
  }
  if (form.assyReinspectionTimeMinutes !== undefined && form.assyReinspectionTimeMinutes !== null) {
    query.assyReinspectionTimeMinutes = form.assyReinspectionTimeMinutes
  }
  if (form.assyTravelCost !== undefined && form.assyTravelCost !== null) {
    query.assyTravelCost = form.assyTravelCost
  }
  if (form.assyWarehouseCost !== undefined && form.assyWarehouseCost !== null) {
    query.assyWarehouseCost = form.assyWarehouseCost
  }
  if (form.assyOtherExpenses !== undefined && form.assyOtherExpenses !== null) {
    query.assyOtherExpenses = form.assyOtherExpenses
  }
  assignTrimmed('assyReworkNote', form.assyReworkNote)
  if (form.assyScrapCost !== undefined && form.assyScrapCost !== null) {
    query.assyScrapCost = form.assyScrapCost
  }
  assignTrimmed('assyCustomerName', form.assyCustomerName)
  assignTrimmed('assyDebitNoteCode', form.assyDebitNoteCode)
  if (form.assyOtherExpenses2 !== undefined && form.assyOtherExpenses2 !== null) {
    query.assyOtherExpenses2 = form.assyOtherExpenses2
  }
  assignTrimmed('assyNote', form.assyNote)
  assignTrimmed('responseGroupName', form.responseGroupName)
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
    const res = await getQualityIssueAssyReworkList(buildListQuery())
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
watch(masterQualityIssueId, () => {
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
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.qualityissueassyrework._self') })
  formData.value = {}
  formVisible.value = true
}

async function handleEdit(record: QualityIssueAssyRework) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.qualityissueassyrework._self') })
  formLoading.value = true
  try {
    const detail = await getQualityIssueAssyReworkById(getQualityIssueAssyReworkId(record))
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
      entity: t('entity.qualityissueassyrework._self'),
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
    const id = formData.value?.qualityIssueAssyReworkId
    if (id) {
      await updateQualityIssueAssyRework(id, payload)
      message.success(t('common.feedback.updated', { target: t('entity.qualityissueassyrework._self') }))
    } else {
      await createQualityIssueAssyRework(payload)
      message.success(t('common.feedback.created', { target: t('entity.qualityissueassyrework._self') }))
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

async function handleDeleteOne(record: QualityIssueAssyRework) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: t('entity.qualityissueassyrework._self'),
      name: t('common.tip.this.target', { target: t('entity.qualityissueassyrework._self') }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteQualityIssueAssyReworkById(getQualityIssueAssyReworkId(record))
      message.success(t('common.feedback.deleted', { target: t('entity.qualityissueassyrework._self') }))
      await loadData()
    },
  })
}

async function handleDelete() {
  if (!hasMasterSelection.value || selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.delete'),
      entity: t('entity.qualityissueassyrework._self'),
    }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', {
      entity: t('entity.qualityissueassyrework._self'),
      count: selecmedRows.value.length,
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = selecmedRows.value.map((r) => getQualityIssueAssyReworkId(r)).filter(Boolean)
      await deleteQualityIssueAssyReworkBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.qualityissueassyrework._self') }))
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
  const res = await getQualityIssueAssyReworkTemplate(sheetName, fileName)
  return (res as { data?: Blob }).data ?? (res as Blob)
}

async function handleImportFile(
  file: File,
  sheetName?: string,
): Promise<{ success: number; fail: number; errors: string[] }> {
  return await importQualityIssueAssyRework(file, sheetName)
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
    const exportMeta = await exportQualityIssueAssyRework(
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
    message.success(t('common.feedback.export.success', { target: t('entity.qualityissueassyrework._self') }))
  } catch (error: unknown) {
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.export.failed', { target: t('entity.qualityissueassyrework._self') }))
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
