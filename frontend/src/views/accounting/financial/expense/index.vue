<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/expense -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：费用单实体管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="p-4 flex flex-col min-h-0 h-full">
    <!-- 左主右从 -->
    <TaktHeaderLineTableLr
      v-model:master-current="currentPage"
      v-model:master-page-size="pageSize"
      v-model:selecmed-master-key="selecmedMasterKey"
      class="min-h-0 flex-1"
      :master-columns="columns"
      :master-data-source="dataSource"
      :master-loading="loading"
      :master-row-key="getExpenseHeaderId"
      :master-row-selection="rowSelection"
      master-id-column-key="expenseHeaderId"
      :master-visible-column-keys="visibleColumnKeys"
      master-table-mode="masterDetailMaster"
      master-scroll-layout="headerLineLr"
      :master-total="total"
      master-entity-scope="approval"
      @master-change="handleTableChange"
      @master-resize-column="handleResizeColumn"
      @master-pagination-change="handleMasterPaginationChange"
      @master-select="handleMasterSelect"
    >
      <template #master-toolbar>
        <TaktQueryBar
          v-model="queryKeyword"
          :placeholder="searchPlaceholder"
          :loading="loading"
          @search="handleSearch"
          @reset="handleReset"
        />
        <TaktToolsBar
      create-permission="accounting:financial:expense:create"
      update-permission="accounting:financial:expense:update"
      delete-permission="accounting:financial:expense:delete"
      import-permission="accounting:financial:expense:import"
      export-permission="accounting:financial:expense:export"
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
        >
          <template #before-import>
            <a-button
              v-permission="'accounting:financial:expense:submit'"
              class="takt-button-submit"
              :disabled="!canSubmitApproval"
              :loading="submitApprovalLoading"
              @click="handleSubmitApproval"
            >
              <template #icon>
                <RiSendPlane2Line class="takt-remix-icon" />
              </template>
              {{ t('accounting.financial.expense.page.submitApproval') }}
            </a-button>
            <a-button
              v-permission="'accounting:financial:expense:withdraw'"
              class="takt-button-withdraw"
              :disabled="!canWithdrawApproval"
              :loading="withdrawApprovalLoading"
              @click="handleWithdrawApproval"
            >
              <template #icon>
                <RiArrowGoBackLine class="takt-remix-icon" />
              </template>
              {{ t('accounting.financial.expense.page.withdrawApproval') }}
            </a-button>
          </template>
        </TaktToolsBar>
      </template>
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'expenseType'">
          <TaktDictTag
            :value="getExpenseHeaderDictValue(record, 'expenseType')"
            dict-type="accounting_financial_expense_type"
          />
        </template>
        <template v-else-if="column.key === 'taxRate'">
          <TaktDictTag
            :value="getExpenseHeaderDictValue(record, 'taxRate')"
            dict-type="accounting_tax_rate"
          />
        </template>
        <template v-else-if="column.key === 'expenseStatus'">
          <TaktDictTag
            :value="getExpenseHeaderDictValue(record, 'expenseStatus')"
            dict-type="sys_approval_status"
          />
        </template>
      </template>
      <template #detail>
        <ExpenseLinePanel
          ref="expenseLinePanelRef"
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
      <ExpenseHeaderForm
        :key="formData?.expenseHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-accounting-financial-expense'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('expenseCode')">
      <a-form-item :label="pi.queryLabel('expenseCode')">
        <a-input
          v-model:value="advancedQueryForm.expenseCode"
          :placeholder="pi.queryPh('expenseCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('expenseTitle')">
      <a-form-item :label="pi.queryLabel('expenseTitle')">
        <a-input
          v-model:value="advancedQueryForm.expenseTitle"
          :placeholder="pi.queryPh('expenseTitle', 'required')"
          show-count
          :maxlength="200"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('expenseType')">
      <a-form-item :label="pi.queryLabel('expenseType')">
        <TaktSelect
          v-model:value="advancedQueryForm.expenseType"
          dict-type="accounting_financial_expense_type"
          :placeholder="pi.queryPh('expenseType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('applicantBy')">
      <a-form-item :label="pi.queryLabel('applicantBy')">
        <TaktSelect
          v-model:value="advancedQueryForm.applicantBy"
          api-url="TaktEmployeeHeaders/options"
          :placeholder="pi.queryPh('applicantBy', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('applicantName')">
      <a-form-item :label="pi.queryLabel('applicantName')">
        <a-input
          v-model:value="advancedQueryForm.applicantName"
          :placeholder="pi.queryPh('applicantName', 'required')"
          show-count
          :maxlength="80"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('applicationDeptId')">
      <a-form-item :label="pi.queryLabel('applicationDeptId')">
        <TaktTreeSelect
          v-model:value="advancedQueryForm.applicationDeptId"
          api-url="TaktDepts/tree-options"
          :lazy="true"
          allow-clear
          :field-names="{ label: 'dictLabel', value: 'dictValue' }"
          :placeholder="pi.queryPh('applicationDeptId', 'select')"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('applicationDeptName')">
      <a-form-item :label="pi.queryLabel('applicationDeptName')">
        <a-input
          v-model:value="advancedQueryForm.applicationDeptName"
          :placeholder="pi.queryPh('applicationDeptName', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costBearerDeptId')">
      <a-form-item :label="pi.queryLabel('costBearerDeptId')">
        <TaktTreeSelect
          v-model:value="advancedQueryForm.costBearerDeptId"
          api-url="TaktDepts/tree-options"
          :lazy="true"
          allow-clear
          :field-names="{ label: 'dictLabel', value: 'dictValue' }"
          :placeholder="pi.queryPh('costBearerDeptId', 'select')"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costBearerDeptName')">
      <a-form-item :label="pi.queryLabel('costBearerDeptName')">
        <a-input
          v-model:value="advancedQueryForm.costBearerDeptName"
          :placeholder="pi.queryPh('costBearerDeptName', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('fileName')">
      <a-form-item :label="pi.queryLabel('fileName')">
        <a-input
          v-model:value="advancedQueryForm.fileName"
          :placeholder="pi.queryPh('fileName', 'required')"
          show-count
          :maxlength="200"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('accessUrl')">
      <a-form-item :label="pi.queryLabel('accessUrl')">
        <a-input
          v-model:value="advancedQueryForm.accessUrl"
          :placeholder="pi.queryPh('accessUrl', 'required')"
          show-count
          :maxlength="1000"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('expenseStatus')">
      <a-form-item :label="pi.queryLabel('expenseStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.expenseStatus"
          dict-type="sys_approval_status"
          :placeholder="pi.queryPh('expenseStatus', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      </template>
    </TaktQueryDrawer>

    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: pi.self() })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        v-if="importVisible"
        :entity-i18n-key="EXPENSE_HEADER_SELF_I18N_KEY"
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
      :id-column-key="'expenseHeaderId'"
      :action-column-key="'action'"
      entity-scope="approval"
      table-mode="masterDetailMaster"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * 费用单实体管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/expense
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import ExpenseHeaderForm from './components/ExpenseHeaderForm.vue'
import ExpenseLinePanel from './components/ExpenseLinePanel.vue'
import { provideExpenseHeaderMasterContext, type ExpenseHeaderRowRecord } from './composables/useExpenseHeaderMasterContext'
import { getExpenseHeaderList, getExpenseHeaderById, createExpenseHeader, updateExpenseHeader, deleteExpenseHeaderById, deleteExpenseHeaderBatch, getExpenseHeaderTemplate, importExpenseHeader, exportExpenseHeader, updateExpenseHeaderStatus, submitExpenseHeaderForApproval, withdrawExpenseHeader } from '@/api/accounting/financial/expenseHeader.api'
import type { ExpenseHeader, ExpenseHeaderQuery } from '@/types/accounting/financial/expenseHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiSendPlane2Line, RiArrowGoBackLine } from '@remixicon/vue'

import {
  useExpenseHeaderI18n,
  EXPENSE_LIST_FIELDS,
  EXPENSE_QUERY_STRING_FIELDS,
  EXPENSE_HEADER_QUERY_FIELDS,
  EXPENSE_HEADER_SELF_I18N_KEY,
} from './composables/useExpenseHeaderI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useExpenseHeaderI18n()

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktExpenseHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktExpenseHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<ExpenseHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<ExpenseHeaderRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<ExpenseHeaderRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<ExpenseHeader> | null>(null)
/** 表单提交 loading */
const formLoading = ref(false)
/** 内嵌表单组件 ref（validate / getValues / resetFields） */
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

/** 高级查询抽屉是否打开 */
const advancedQueryVisible = ref(false)
/**
 * 是否存在任一业务查询条件（分页除外）；无参时不请求列表/导出
 * @returns {boolean}
 */
function hasAnyListQueryFilter(): boolean {
  const kw = (queryKeyword.value ?? '').trim()
  if (kw.length > 0) {
    return true
  }
  const form = advancedQueryForm.value
  for (const key of EXPENSE_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.expenseType !== undefined && form.expenseType !== null) {
    return true
  }
  if (form.expenseAmount !== undefined && form.expenseAmount !== null) {
    return true
  }
  if (form.taxRate !== undefined && form.taxRate !== null) {
    return true
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    return true
  }
  if (form.expenseDateStart !== undefined && form.expenseDateStart !== null && String(form.expenseDateStart).trim().length > 0) {
    return true
  }
  if (form.expenseDateEnd !== undefined && form.expenseDateEnd !== null && String(form.expenseDateEnd).trim().length > 0) {
    return true
  }
  if (form.expenseStatus !== undefined && form.expenseStatus !== null) {
    return true
  }
  if (form.approvalStatus !== undefined && form.approvalStatus !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(EXPENSE_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof EXPENSE_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    expenseType: undefined as number | undefined,
    expenseAmount: undefined as number | undefined,
    taxRate: undefined as number | undefined,
    taxAmount: undefined as number | undefined,
    expenseDateStart: undefined as string | undefined,
    expenseDateEnd: undefined as string | undefined,
    expenseStatus: undefined as number | undefined,
    approvalStatus: undefined as number | undefined,
  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  EXPENSE_HEADER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
)
/** 高级查询当前可见字段 key */
const visibleQueryFieldKeys = ref<string[]>([])
/** 列设置抽屉是否打开 */
const columnSettingVisible = ref(false)
/** 导入对话框是否打开 */
const importVisible = ref(false)
/** 表格当前可见列 key */
const visibleColumnKeys = ref<string[]>([])
/** 实体主键字段名（row-key、API 路径参数） */
const entityIdName = 'expenseHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
/** 审批中/已通过不可编辑；其余单选可编辑 */
const updateDisabled = computed(() => {
  if (selecmedRows.value.length !== 1) return true
  const status = Number((selecmedRows.value[0] as ExpenseHeader)?.expenseStatus ?? (selecmedRows.value[0] as ExpenseHeader)?.approvalStatus)
  return status === 1 || status === 2
})

/** 提交审批 loading */
const submitApprovalLoading = ref(false)
/** 撤回审批 loading */
const withdrawApprovalLoading = ref(false)

/** 待审批/已驳回可提交 */
const canSubmitApproval = computed(() => {
  if (selecmedRows.value.length !== 1) return false
  const status = Number((selecmedRows.value[0] as ExpenseHeader)?.expenseStatus ?? (selecmedRows.value[0] as ExpenseHeader)?.approvalStatus ?? 0)
  return status === 0 || status === 3
})

/** 审批中可撤回 */
const canWithdrawApproval = computed(() => {
  if (selecmedRows.value.length !== 1) return false
  const row = selecmedRows.value[0] as ExpenseHeader
  const status = Number(row?.expenseStatus ?? row?.approvalStatus)
  return status === 1 && !!row?.flowInstanceId
})

/**
 * 提交选中费用单审批
 * @returns {Promise<void>}
 */
async function handleSubmitApproval(): Promise<void> {
  const id = String(selecmedRowKeys.value[0] ?? '')
  if (!id || !canSubmitApproval.value) {
    return
  }
  Modal.confirm({
    title: t('accounting.financial.expense.page.submitApproval'),
    content: t('accounting.financial.expense.page.submitApprovalConfirm'),
    onOk: async () => {
      submitApprovalLoading.value = true
      try {
        await submitExpenseHeaderForApproval(id)
        message.success(t('accounting.financial.expense.page.submitApprovalSuccess'))
        await loadData()
      } catch (error: unknown) {
        message.error(readErrorMessage(error, t('common.feedback.failed')))
      } finally {
        submitApprovalLoading.value = false
      }
    },
  })
}

/**
 * 撤回选中费用单为草稿
 * @returns {Promise<void>}
 */
async function handleWithdrawApproval(): Promise<void> {
  const id = String(selecmedRowKeys.value[0] ?? '')
  if (!id || !canWithdrawApproval.value) {
    return
  }
  Modal.confirm({
    title: t('accounting.financial.expense.page.withdrawApproval'),
    content: t('accounting.financial.expense.page.withdrawApprovalConfirm'),
    onOk: async () => {
      withdrawApprovalLoading.value = true
      try {
        await withdrawExpenseHeader(id)
        message.success(t('accounting.financial.expense.page.withdrawApprovalSuccess'))
        await loadData()
      } catch (error: unknown) {
        message.error(readErrorMessage(error, t('common.feedback.failed')))
      } finally {
        withdrawApprovalLoading.value = false
      }
    },
  })
}
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideExpenseHeaderMasterContext()
const expenseLinePanelRef = ref<InstanceType<typeof ExpenseLinePanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {ExpenseHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<ExpenseHeaderQuery>): ExpenseHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: ExpenseHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof ExpenseHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of EXPENSE_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.expenseType !== undefined && form.expenseType !== null) {
    query.expenseType = form.expenseType
  }
  if (form.expenseAmount !== undefined && form.expenseAmount !== null) {
    query.expenseAmount = form.expenseAmount
  }
  if (form.taxRate !== undefined && form.taxRate !== null) {
    query.taxRate = form.taxRate
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    query.taxAmount = form.taxAmount
  }
  if (form.expenseDateStart !== undefined && form.expenseDateStart !== null && String(form.expenseDateStart).trim().length > 0) {
    query.expenseDateStart = form.expenseDateStart
  }
  if (form.expenseDateEnd !== undefined && form.expenseDateEnd !== null && String(form.expenseDateEnd).trim().length > 0) {
    query.expenseDateEnd = form.expenseDateEnd
  }
  if (form.expenseStatus !== undefined && form.expenseStatus !== null) {
    query.expenseStatus = form.expenseStatus
  }
  if (form.approvalStatus !== undefined && form.approvalStatus !== null) {
    query.approvalStatus = form.approvalStatus
  }
  return query
}
/** 页面挂载：租户上下文就绪后加载分页配置；无查询条件时 loadData 保持空表 */
onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  void dictLineStore.loadAllDictLineAsync()
  loadData()
})

/** 主表行点击选中 key（左右主子表高亮） */
const selecmedMasterKey = ref('')

/** 同步主表选中行到右侧明细（子表由 *-panel watch 自动 reload） */
function syncMasterSelection(record: ExpenseHeaderRowRecord | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getExpenseHeaderId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<ExpenseHeaderRowRecord>(record)
  const key = getExpenseHeaderId(row)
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
async function loadExpenseLine(record: ExpenseHeaderRowRecord): Promise<ExpenseHeader | null> {
  const id = getExpenseHeaderId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getExpenseHeaderById(id)
    const index = dataSource.value.findIndex((row) => getExpenseHeaderId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as ExpenseHeader
    }
    return detail
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    return null
  }
}

/** 字典列（由 #bodyCell TaktDictTag 渲染） */
const EXPENSE_DICT_COLUMN_KEYS = new Set(['expenseType', 'taxRate', 'expenseStatus'])

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'expenseHeaderId',
    key: 'expenseHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getExpenseHeaderField(record, 'expenseHeaderId') ?? ''
  },
  ...EXPENSE_LIST_FIELDS.map((field) => ({
    title: pi.label(field),
    dataIndex: field,
    key: field,
    width: 120,
    resizable: true,
    ellipsis: true,
    ...(EXPENSE_DICT_COLUMN_KEYS.has(field)
      ? {}
      : {
          customRender: ({ record }: { record: Record<string, unknown> }) => getExpenseHeaderField(record, field) ?? '',
        }),
  })),
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'accounting:financial:expense:update',
        onClick: (record: ExpenseHeaderRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:expense:delete',
        onClick: (record: ExpenseHeaderRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getExpenseHeaderId = (record: ExpenseHeaderRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getExpenseHeaderField = (record: Record<string, unknown>, field: string): unknown => record?.[field]
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getExpenseHeaderDictValue = (
  record: ExpenseHeaderRowRecord,
  field: string,
): string | number | undefined => {
  const value = readRecordField(record, field)
  if (value === null || value === undefined) return undefined
  if (typeof value === 'string' || typeof value === 'number') return value
  return String(value)
}

/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: ExpenseHeaderRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: ExpenseHeaderRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (selecmedRow.value && getExpenseHeaderId(selecmedRow.value) === getExpenseHeaderId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: ExpenseHeaderRowRecord[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
    syncMasterSelection(selecmedRow.value)
  }
}))

/** 加载分页列表 */
async function loadData() {
  loading.value = true
  try {
    if (!hasAnyListQueryFilter()) {
      dataSource.value = []
      total.value = 0
      return
    }
    const res = await getExpenseHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[ExpenseHeader] 加载数据失败', { error })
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

  }
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

/** 打开新增弹窗 */
function handleCreate() {
  formTitle.value = t('common.dialog.title.create', { entity: pi.self() })
  formData.value = null
  formVisible.value = true
  nextTick(() => formRef.value?.resetFields())
}
/** 打开编辑弹窗（主子表：先拉详情含子表） */
async function handleEdit(record: ExpenseHeaderRowRecord) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await loadExpenseLine(record)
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
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: pi.self() }))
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
      await updateExpenseHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createExpenseHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  expenseLinePanelRef.value?.reload?.()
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
  const res = await getExpenseHeaderTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importExpenseHeader(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()

      if (selecmedMasterKey.value) {
    expenseLinePanelRef.value?.reload?.()
      }
  if (result.fail === 0 && result.success > 0) {
    setTimeout(() => { importVisible.value = false }, 2000)
  }
}

/** 关闭导入对话框 */
function handleImportCancel() {
  importVisible.value = false
}
/** 导出当前查询条件下的 Excel */
async function handleExport() {
  try {
    loading.value = true
    if (!hasAnyListQueryFilter()) {
      return
    }
    const exportMeta = await exportExpenseHeader(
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
    message.success(t('common.feedback.export.success', { target: pi.self() }))
  } catch (error: unknown) {
    logger.error('[ExpenseHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: ExpenseHeaderRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteExpenseHeaderById(id)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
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
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: pi.self() }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: pi.self(), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteExpenseHeaderBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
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
