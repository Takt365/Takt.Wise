<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/accounting-voucher -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：会计凭证主表管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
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
      :master-row-key="getAccountingVoucherHeaderId"
      :master-row-selection="rowSelection"
      master-id-column-key="accountingVoucherHeaderId"
      :master-visible-column-keys="visibleColumnKeys"
      master-table-mode="masterDetailMaster"
      master-scroll-layout="headerLineLr"
      :master-total="total"
      master-entity-scope="company"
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
        >
          <template #leading>
            <a-range-picker
              v-model:value="listPeriodRange"
              picker="month"
              format="YYYY-MM"
              value-format="YYYY-MM"
              :placeholder="[t('common.page.form.periodRange'), t('common.page.form.periodRange')]"
              :disabled-date="listPeriodLimit.disabledDate"
              @calendar-change="listPeriodLimit.onCalendarChange"
              @open-change="listPeriodLimit.onOpenChange"
            />
          </template>
        </TaktQueryBar>
        <TaktToolsBar
      create-permission="accounting:financial:voucher:create"
      update-permission="accounting:financial:voucher:update"
      delete-permission="accounting:financial:voucher:delete"
      import-permission="accounting:financial:voucher:import"
      export-permission="accounting:financial:voucher:export"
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
      </template>
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'accountingVoucherType'">
          <TaktDictTag
            :value="getAccountingVoucherHeaderDictValue(record, 'accountingVoucherType')"
            dict-type="logistics_accounting_document_type"
          />
        </template>
        <template v-else-if="column.key === 'voucherCurrencyCode'">
          <TaktDictTag
            :value="getAccountingVoucherHeaderDictValue(record, 'voucherCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'exchangeRateType'">
          <TaktDictTag
            :value="getAccountingVoucherHeaderDictValue(record, 'exchangeRateType')"
            dict-type="accounting_financial_exchange_rate_type"
          />
        </template>
        <template v-else-if="column.key === 'baseCurrencyCode'">
          <TaktDictTag
            :value="getAccountingVoucherHeaderDictValue(record, 'baseCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'isCalculateTax'">
          <TaktDictTag
            :value="getAccountingVoucherHeaderDictValue(record, 'isCalculateTax')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'isTaxDetailChanged'">
          <TaktDictTag
            :value="getAccountingVoucherHeaderDictValue(record, 'isTaxDetailChanged')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'isReversal'">
          <TaktDictTag
            :value="getAccountingVoucherHeaderDictValue(record, 'isReversal')"
            dict-type="sys_yes_no"
          />
        </template>
      </template>
      <template #detail>
        <AccountingVoucherLinePanel
          ref="accountingVoucherLinePanelRef"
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
      <AccountingVoucherHeaderForm
        :key="formData?.accountingVoucherHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-accounting-financial-accounting-voucher'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('accountingVoucherCode')">
      <a-form-item :label="pi.queryLabel('accountingVoucherCode')">
        <a-input
          v-model:value="advancedQueryForm.accountingVoucherCode"
          :placeholder="pi.queryPh('accountingVoucherCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('accountingVoucherType')">
      <a-form-item :label="pi.queryLabel('accountingVoucherType')">
        <TaktSelect
          v-model:value="advancedQueryForm.accountingVoucherType"
          dict-type="logistics_accounting_document_type"
          :placeholder="pi.queryPh('accountingVoucherType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('controllingAreaCode')">
      <a-form-item :label="pi.queryLabel('controllingAreaCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.controllingAreaCode"
          api-url="TaktCompanies/options"
          :placeholder="pi.queryPh('controllingAreaCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('periodCode')">
      <a-form-item :label="pi.queryLabel('periodCode')">
        <a-input
          v-model:value="advancedQueryForm.periodCode"
          :placeholder="pi.queryPh('periodCode', 'required')"
          show-count
          :maxlength="7"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('documentDateStart')">
      <a-form-item :label="pi.queryLabel('documentDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.documentDateStart"
          :placeholder="pi.queryPh('documentDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('documentDateEnd')">
      <a-form-item :label="pi.queryLabel('documentDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.documentDateEnd"
          :placeholder="pi.queryPh('documentDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postingDateStart')">
      <a-form-item :label="pi.queryLabel('postingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.postingDateStart"
          :placeholder="pi.queryPh('postingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postingDateEnd')">
      <a-form-item :label="pi.queryLabel('postingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.postingDateEnd"
          :placeholder="pi.queryPh('postingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('voucherAmount')">
      <a-form-item :label="pi.queryLabel('voucherAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.voucherAmount"
          :placeholder="pi.queryPh('voucherAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('voucherCurrencyCode')">
      <a-form-item :label="pi.queryLabel('voucherCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.voucherCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('voucherCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('exchangeRate')">
      <a-form-item :label="pi.queryLabel('exchangeRate')">
        <a-input-number
          v-model:value="advancedQueryForm.exchangeRate"
          :placeholder="pi.queryPh('exchangeRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('exchangeRateType')">
      <a-form-item :label="pi.queryLabel('exchangeRateType')">
        <TaktSelect
          v-model:value="advancedQueryForm.exchangeRateType"
          dict-type="accounting_financial_exchange_rate_type"
          :placeholder="pi.queryPh('exchangeRateType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('referenceCode')">
      <a-form-item :label="pi.queryLabel('referenceCode')">
        <a-input
          v-model:value="advancedQueryForm.referenceCode"
          :placeholder="pi.queryPh('referenceCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('headerText')">
      <a-form-item :label="pi.queryLabel('headerText')">
        <a-input
          v-model:value="advancedQueryForm.headerText"
          :placeholder="pi.queryPh('headerText', 'required')"
          show-count
          :maxlength="200"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('amount')">
      <a-form-item :label="pi.queryLabel('amount')">
        <a-input-number
          v-model:value="advancedQueryForm.amount"
          :placeholder="pi.queryPh('amount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('baseCurrencyCode')">
      <a-form-item :label="pi.queryLabel('baseCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.baseCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('baseCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isCalculateTax')">
      <a-form-item :label="pi.queryLabel('isCalculateTax')">
        <TaktSelect
          v-model:value="advancedQueryForm.isCalculateTax"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isCalculateTax', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isTaxDetailChanged')">
      <a-form-item :label="pi.queryLabel('isTaxDetailChanged')">
        <TaktSelect
          v-model:value="advancedQueryForm.isTaxDetailChanged"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isTaxDetailChanged', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isReversal')">
      <a-form-item :label="pi.queryLabel('isReversal')">
        <TaktSelect
          v-model:value="advancedQueryForm.isReversal"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isReversal', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('reversalReason')">
      <a-form-item :label="pi.queryLabel('reversalReason')">
        <a-input
          v-model:value="advancedQueryForm.reversalReason"
          :placeholder="pi.queryPh('reversalReason', 'required')"
          show-count
          :maxlength="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('reversalIndicator')">
      <a-form-item :label="pi.queryLabel('reversalIndicator')">
        <a-input
          v-model:value="advancedQueryForm.reversalIndicator"
          :placeholder="pi.queryPh('reversalIndicator', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('reversalAbout')">
      <a-form-item :label="pi.queryLabel('reversalAbout')">
        <a-input
          v-model:value="advancedQueryForm.reversalAbout"
          :placeholder="pi.queryPh('reversalAbout', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('referenceTransaction')">
      <a-form-item :label="pi.queryLabel('referenceTransaction')">
        <a-input
          v-model:value="advancedQueryForm.referenceTransaction"
          :placeholder="pi.queryPh('referenceTransaction', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('fieldReferenceKey')">
      <a-form-item :label="pi.queryLabel('fieldReferenceKey')">
        <a-input
          v-model:value="advancedQueryForm.fieldReferenceKey"
          :placeholder="pi.queryPh('fieldReferenceKey', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('transactionCode')">
      <a-form-item :label="pi.queryLabel('transactionCode')">
        <a-input
          v-model:value="advancedQueryForm.transactionCode"
          :placeholder="pi.queryPh('transactionCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postedBy')">
      <a-form-item :label="pi.queryLabel('postedBy')">
        <a-input
          v-model:value="advancedQueryForm.postedBy"
          :placeholder="pi.queryPh('postedBy', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cultureCode')">
      <a-form-item :label="pi.queryLabel('cultureCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.cultureCode"
          dict-type="sys_culture_code"
          :placeholder="pi.queryPh('cultureCode', 'select')"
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
            <span>{{ pi.queryLabel('extField') }}</span>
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
      <a-form-item :label="pi.queryLabel('remark')">
        <a-textarea
          v-model:value="advancedQueryForm.remark"
          :placeholder="pi.queryPh('remark', 'optional')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtStart')">
      <a-form-item :label="pi.queryLabel('createdAtStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtStart"
          :placeholder="pi.queryPh('createdAtStart', 'select')"
          value-format="YYYY-MM-DD HH:mm:ss"
            show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtEnd')">
      <a-form-item :label="pi.queryLabel('createdAtEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtEnd"
          :placeholder="pi.queryPh('createdAtEnd', 'select')"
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
      :title="t('common.dialog.title.import', { entity: pi.self() })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        v-if="importVisible"
        :entity-i18n-key="ACCOUNTINGVOUCHERHEADER_SELF_I18N_KEY"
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
      :id-column-key="'accountingVoucherHeaderId'"
      :action-column-key="'action'"
      entity-scope="company"
      table-mode="masterDetailMaster"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * 会计凭证主表管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/accounting-voucher
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import AccountingVoucherHeaderForm from './components/AccountingVoucherHeaderForm.vue'
import AccountingVoucherLinePanel from './components/AccountingVoucherLinePanel.vue'
import { provideAccountingVoucherHeaderMasterContext, type AccountingVoucherHeaderRowRecord } from './composables/useAccountingVoucherHeaderMasterContext'
import { getAccountingVoucherHeaderList, getAccountingVoucherHeaderById, createAccountingVoucherHeader, updateAccountingVoucherHeader, deleteAccountingVoucherHeaderById, deleteAccountingVoucherHeaderBatch, getAccountingVoucherHeaderTemplate, importAccountingVoucherHeader, exportAccountingVoucherHeader } from '@/api/accounting/financial/voucherHeader.api'
import type { AccountingVoucherHeader, AccountingVoucherHeaderQuery } from '@/types/accounting/financial/voucherHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  useAccountingVoucherHeaderI18n,
  ACCOUNTINGVOUCHERHEADER_LIST_FIELDS,
  ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS,
  ACCOUNTINGVOUCHERHEADER_QUERY_FIELDS,
  ACCOUNTINGVOUCHERHEADER_SELF_I18N_KEY,
} from './composables/useVoucherI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useAccountingVoucherHeaderI18n()

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktAccountingVoucherHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktAccountingVoucherHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<AccountingVoucherHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<AccountingVoucherHeaderRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<AccountingVoucherHeaderRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<AccountingVoucherHeader> | null>(null)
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
  if (hasListPeriod()) {
    return true
  }
  const form = advancedQueryForm.value
  for (const key of ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.voucherAmount !== undefined && form.voucherAmount !== null) {
    return true
  }
  if (form.exchangeRate !== undefined && form.exchangeRate !== null) {
    return true
  }
  if (form.amount !== undefined && form.amount !== null) {
    return true
  }
  if (form.isCalculateTax !== undefined && form.isCalculateTax !== null) {
    return true
  }
  if (form.isTaxDetailChanged !== undefined && form.isTaxDetailChanged !== null) {
    return true
  }
  if (form.isReversal !== undefined && form.isReversal !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    voucherAmount: undefined as number | undefined,
    exchangeRate: undefined as number | undefined,
    amount: undefined as number | undefined,
    isCalculateTax: undefined as number | undefined,
    isTaxDetailChanged: undefined as number | undefined,
    isReversal: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  ACCOUNTINGVOUCHERHEADER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'accountingVoucherHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；documentDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 documentDateStart / documentDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'documentDateStart', 'documentDateEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideAccountingVoucherHeaderMasterContext(listPeriodRange)
const accountingVoucherLinePanelRef = ref<InstanceType<typeof AccountingVoucherLinePanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {AccountingVoucherHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<AccountingVoucherHeaderQuery>): AccountingVoucherHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: AccountingVoucherHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof AccountingVoucherHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of ACCOUNTINGVOUCHERHEADER_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.voucherAmount !== undefined && form.voucherAmount !== null) {
    query.voucherAmount = form.voucherAmount
  }
  if (form.exchangeRate !== undefined && form.exchangeRate !== null) {
    query.exchangeRate = form.exchangeRate
  }
  if (form.amount !== undefined && form.amount !== null) {
    query.amount = form.amount
  }
  if (form.isCalculateTax !== undefined && form.isCalculateTax !== null) {
    query.isCalculateTax = form.isCalculateTax
  }
  if (form.isTaxDetailChanged !== undefined && form.isTaxDetailChanged !== null) {
    query.isTaxDetailChanged = form.isTaxDetailChanged
  }
  if (form.isReversal !== undefined && form.isReversal !== null) {
    query.isReversal = form.isReversal
  }
  applyListPeriod(query)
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
function syncMasterSelection(record: AccountingVoucherHeaderRowRecord | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getAccountingVoucherHeaderId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<AccountingVoucherHeaderRowRecord>(record)
  const key = getAccountingVoucherHeaderId(row)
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
async function loadAccountingVoucherHeaderDetail(record: AccountingVoucherHeaderRowRecord): Promise<AccountingVoucherHeader | null> {
  const id = getAccountingVoucherHeaderId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getAccountingVoucherHeaderById(id)
    const index = dataSource.value.findIndex((row) => getAccountingVoucherHeaderId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as AccountingVoucherHeader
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
    dataIndex: 'accountingVoucherHeaderId',
    key: 'accountingVoucherHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'accountingVoucherHeaderId') ?? ''
  },
  {
    title: pi.label('accountingVoucherCode'),
    dataIndex: 'accountingVoucherCode',
    key: 'accountingVoucherCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'accountingVoucherCode') ?? ''
  },
  {
    title: pi.label('accountingVoucherType'),
    dataIndex: 'accountingVoucherType',
    key: 'accountingVoucherType',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('controllingAreaCode'),
    dataIndex: 'controllingAreaCode',
    key: 'controllingAreaCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'controllingAreaCode') ?? ''
  },
  {
    title: pi.label('periodCode'),
    dataIndex: 'periodCode',
    key: 'periodCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'periodCode') ?? ''
  },
  {
    title: pi.label('documentDate'),
    dataIndex: 'documentDate',
    key: 'documentDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'documentDate') ?? ''
  },
  {
    title: pi.label('postingDate'),
    dataIndex: 'postingDate',
    key: 'postingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'postingDate') ?? ''
  },
  {
    title: pi.label('voucherAmount'),
    dataIndex: 'voucherAmount',
    key: 'voucherAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'voucherAmount') ?? ''
  },
  {
    title: pi.label('voucherCurrencyCode'),
    dataIndex: 'voucherCurrencyCode',
    key: 'voucherCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('exchangeRate'),
    dataIndex: 'exchangeRate',
    key: 'exchangeRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'exchangeRate') ?? ''
  },
  {
    title: pi.label('exchangeRateType'),
    dataIndex: 'exchangeRateType',
    key: 'exchangeRateType',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('referenceCode'),
    dataIndex: 'referenceCode',
    key: 'referenceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'referenceCode') ?? ''
  },
  {
    title: pi.label('headerText'),
    dataIndex: 'headerText',
    key: 'headerText',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'headerText') ?? ''
  },
  {
    title: pi.label('amount'),
    dataIndex: 'amount',
    key: 'amount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'amount') ?? ''
  },
  {
    title: pi.label('baseCurrencyCode'),
    dataIndex: 'baseCurrencyCode',
    key: 'baseCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('isCalculateTax'),
    dataIndex: 'isCalculateTax',
    key: 'isCalculateTax',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('isTaxDetailChanged'),
    dataIndex: 'isTaxDetailChanged',
    key: 'isTaxDetailChanged',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('isReversal'),
    dataIndex: 'isReversal',
    key: 'isReversal',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('reversalReason'),
    dataIndex: 'reversalReason',
    key: 'reversalReason',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'reversalReason') ?? ''
  },
  {
    title: pi.label('reversalIndicator'),
    dataIndex: 'reversalIndicator',
    key: 'reversalIndicator',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'reversalIndicator') ?? ''
  },
  {
    title: pi.label('reversalAbout'),
    dataIndex: 'reversalAbout',
    key: 'reversalAbout',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'reversalAbout') ?? ''
  },
  {
    title: pi.label('referenceTransaction'),
    dataIndex: 'referenceTransaction',
    key: 'referenceTransaction',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'referenceTransaction') ?? ''
  },
  {
    title: pi.label('fieldReferenceKey'),
    dataIndex: 'fieldReferenceKey',
    key: 'fieldReferenceKey',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'fieldReferenceKey') ?? ''
  },
  {
    title: pi.label('transactionCode'),
    dataIndex: 'transactionCode',
    key: 'transactionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'transactionCode') ?? ''
  },
  {
    title: pi.label('postedBy'),
    dataIndex: 'postedBy',
    key: 'postedBy',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getAccountingVoucherHeaderField(record, 'postedBy') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'accounting:financial:voucher:update',
        onClick: (record: AccountingVoucherHeaderRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:voucher:delete',
        onClick: (record: AccountingVoucherHeaderRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getAccountingVoucherHeaderId = (record: AccountingVoucherHeaderRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getAccountingVoucherHeaderField = (record: Record<string, unknown>, field: string): unknown => record?.[field]
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getAccountingVoucherHeaderDictValue = (
  record: AccountingVoucherHeaderRowRecord,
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
  onChange: (keys: (string | number)[], rows: AccountingVoucherHeaderRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: AccountingVoucherHeaderRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (selecmedRow.value && getAccountingVoucherHeaderId(selecmedRow.value) === getAccountingVoucherHeaderId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: AccountingVoucherHeaderRowRecord[]) => {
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
    const res = await getAccountingVoucherHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[AccountingVoucherHeader] 加载数据失败', { error })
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
  resetListPeriod()
  advancedQueryForm.value = {
  cultureCode: '',
  accountingVoucherCode: '',
  accountingVoucherType: '',
  controllingAreaCode: '',
  periodCode: '',
  documentDateStart: '',
  documentDateEnd: '',
  postingDateStart: '',
  postingDateEnd: '',
  voucherAmount: undefined as number | undefined,
  voucherCurrencyCode: '',
  exchangeRate: undefined as number | undefined,
  exchangeRateType: '',
  referenceCode: '',
  headerText: '',
  amount: undefined as number | undefined,
  baseCurrencyCode: '',
  isCalculateTax: undefined as number | undefined,
  isTaxDetailChanged: undefined as number | undefined,
  isReversal: undefined as number | undefined,
  reversalReason: '',
  reversalIndicator: '',
  reversalAbout: '',
  referenceTransaction: '',
  fieldReferenceKey: '',
  transactionCode: '',
  postedBy: '',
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
  formTitle.value = t('common.dialog.title.create', { entity: pi.self() })
  formData.value = null
  formVisible.value = true
  nextTick(() => formRef.value?.resetFields())
}
/** 打开编辑弹窗（主子表：先拉详情含子表） */
async function handleEdit(record: AccountingVoucherHeaderRowRecord) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await loadAccountingVoucherHeaderDetail(record)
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
      await updateAccountingVoucherHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createAccountingVoucherHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  accountingVoucherLinePanelRef.value?.reload?.()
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
  const res = await getAccountingVoucherHeaderTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importAccountingVoucherHeader(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()

      if (selecmedMasterKey.value) {
    accountingVoucherLinePanelRef.value?.reload?.()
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
    const exportMeta = await exportAccountingVoucherHeader(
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
    logger.error('[AccountingVoucherHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: AccountingVoucherHeaderRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteAccountingVoucherHeaderById(id)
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
      await deleteAccountingVoucherHeaderBatch(ids)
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
  cultureCode: '',
  accountingVoucherCode: '',
  accountingVoucherType: '',
  controllingAreaCode: '',
  periodCode: '',
  documentDateStart: '',
  documentDateEnd: '',
  postingDateStart: '',
  postingDateEnd: '',
  voucherAmount: undefined as number | undefined,
  voucherCurrencyCode: '',
  exchangeRate: undefined as number | undefined,
  exchangeRateType: '',
  referenceCode: '',
  headerText: '',
  amount: undefined as number | undefined,
  baseCurrencyCode: '',
  isCalculateTax: undefined as number | undefined,
  isTaxDetailChanged: undefined as number | undefined,
  isReversal: undefined as number | undefined,
  reversalReason: '',
  reversalIndicator: '',
  reversalAbout: '',
  referenceTransaction: '',
  fieldReferenceKey: '',
  transactionCode: '',
  postedBy: '',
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
