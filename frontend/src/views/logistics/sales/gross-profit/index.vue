<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/gross-profit -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料管理页面，含查询、增删改，由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成 -->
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

    <!-- 工具栏 -->
    <TaktToolsBar
      create-permission="logistics:sales:gross:profit:create"
      update-permission="logistics:sales:gross:profit:update"
      delete-permission="logistics:sales:gross:profit:delete"
      import-permission="logistics:sales:gross:profit:import"
      export-permission="logistics:sales:gross:profit:export"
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
      entity-scope="company"
      :columns="columns"
      :visible-column-keys="visibleColumnKeys"
      :id-column-key="'salesGrossProfitId'"
      table-mode="single"
      :data-source="dataSource"
      :loading="loading"
      :stripe="true"
      :virtual="true"
      :row-key="getSalesGrossProfitId"
      :row-selection="rowSelection"
      :custom-row="onClickRow"

      @change="handleTableChange"
      @resize-column="handleResizeColumn"
    >
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'materialType'">
          <TaktDictTag
            :value="getSalesGrossProfitDictValue(record, 'materialType')"
            dict-type="logistics_materials_material_type"
          />
        </template>
        <template v-else-if="column.key === 'discontinuedStatus'">
          <TaktDictTag
            :value="getSalesGrossProfitDictValue(record, 'discontinuedStatus')"
            dict-type="logistics_discontinued_status"
          />
        </template>
        <template v-else-if="column.key === 'originalCurrencyCode'">
          <TaktDictTag
            :value="getSalesGrossProfitDictValue(record, 'originalCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'localCurrencyCode'">
          <TaktDictTag
            :value="getSalesGrossProfitDictValue(record, 'localCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'priceUnit'">
          <TaktDictTag
            :value="getSalesGrossProfitDictValue(record, 'priceUnit')"
            dict-type="logistics_materials_price_unit_param"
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
      <SalesGrossProfitForm
        :key="formData?.salesGrossProfitId ?? 'create'"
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
      :storage-key="'takt-query-fields-logistics-sales-gross-profit'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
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
      <div v-show="isFieldVisible('materialCode')">
      <a-form-item :label="pi.queryLabel('materialCode')">
        <a-input
          v-model:value="advancedQueryForm.materialCode"
          :placeholder="pi.queryPh('materialCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialDescription')">
      <a-form-item :label="pi.queryLabel('materialDescription')">
        <a-textarea
          v-model:value="advancedQueryForm.materialDescription"
          :placeholder="pi.queryPh('materialDescription', 'optional')"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('modelCode')">
      <a-form-item :label="pi.queryLabel('modelCode')">
        <a-input
          v-model:value="advancedQueryForm.modelCode"
          :placeholder="pi.queryPh('modelCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialType')">
      <a-form-item :label="pi.queryLabel('materialType')">
        <TaktSelect
          v-model:value="advancedQueryForm.materialType"
          dict-type="logistics_materials_material_type"
          :placeholder="pi.queryPh('materialType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('discontinuedStatus')">
      <a-form-item :label="pi.queryLabel('discontinuedStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.discontinuedStatus"
          dict-type="logistics_discontinued_status"
          :placeholder="pi.queryPh('discontinuedStatus', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('originalFobAmount')">
      <a-form-item :label="pi.queryLabel('originalFobAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.originalFobAmount"
          :placeholder="pi.queryPh('originalFobAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('originalCurrencyCode')">
      <a-form-item :label="pi.queryLabel('originalCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.originalCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('originalCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('localFobAmount')">
      <a-form-item :label="pi.queryLabel('localFobAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.localFobAmount"
          :placeholder="pi.queryPh('localFobAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('localCurrencyCode')">
      <a-form-item :label="pi.queryLabel('localCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.localCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('localCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('localMovingPrice')">
      <a-form-item :label="pi.queryLabel('localMovingPrice')">
        <a-input-number
          v-model:value="advancedQueryForm.localMovingPrice"
          :placeholder="pi.queryPh('localMovingPrice', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('priceUnit')">
      <a-form-item :label="pi.queryLabel('priceUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.priceUnit"
          dict-type="logistics_materials_price_unit_param"
          :placeholder="pi.queryPh('priceUnit', 'select')"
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
      <div v-show="isFieldVisible('localGrossProfitAmount')">
      <a-form-item :label="pi.queryLabel('localGrossProfitAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.localGrossProfitAmount"
          :placeholder="pi.queryPh('localGrossProfitAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('localGrossProfitRate')">
      <a-form-item :label="pi.queryLabel('localGrossProfitRate')">
        <a-input-number
          v-model:value="advancedQueryForm.localGrossProfitRate"
          :placeholder="pi.queryPh('localGrossProfitRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('originalFobLocalAmount')">
      <a-form-item :label="pi.queryLabel('originalFobLocalAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.originalFobLocalAmount"
          :placeholder="pi.queryPh('originalFobLocalAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('originalGrossProfitAmount')">
      <a-form-item :label="pi.queryLabel('originalGrossProfitAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.originalGrossProfitAmount"
          :placeholder="pi.queryPh('originalGrossProfitAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('originalGrossProfitRate')">
      <a-form-item :label="pi.queryLabel('originalGrossProfitRate')">
        <a-input-number
          v-model:value="advancedQueryForm.originalGrossProfitRate"
          :placeholder="pi.queryPh('originalGrossProfitRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('combinedGrossProfitAmount')">
      <a-form-item :label="pi.queryLabel('combinedGrossProfitAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.combinedGrossProfitAmount"
          :placeholder="pi.queryPh('combinedGrossProfitAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('combinedGrossProfitRate')">
      <a-form-item :label="pi.queryLabel('combinedGrossProfitRate')">
        <a-input-number
          v-model:value="advancedQueryForm.combinedGrossProfitRate"
          :placeholder="pi.queryPh('combinedGrossProfitRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('previousGrossProfitAmount')">
      <a-form-item :label="pi.queryLabel('previousGrossProfitAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.previousGrossProfitAmount"
          :placeholder="pi.queryPh('previousGrossProfitAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('periodChangeAmount')">
      <a-form-item :label="pi.queryLabel('periodChangeAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.periodChangeAmount"
          :placeholder="pi.queryPh('periodChangeAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('bomCost')">
      <a-form-item :label="pi.queryLabel('bomCost')">
        <a-input-number
          v-model:value="advancedQueryForm.bomCost"
          :placeholder="pi.queryPh('bomCost', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('currentMonthFcQuantity')">
      <a-form-item :label="pi.queryLabel('currentMonthFcQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.currentMonthFcQuantity"
          :placeholder="pi.queryPh('currentMonthFcQuantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('remainingFcQuantity')">
      <a-form-item :label="pi.queryLabel('remainingFcQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.remainingFcQuantity"
          :placeholder="pi.queryPh('remainingFcQuantity', 'required')"
          style="width: 100%"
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
        :entity-i18n-key="SALESGROSSPROFIT_SELF_I18N_KEY"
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
      :id-column-key="'salesGrossProfitId'"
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
 * 销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料管理页 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/sales/gross-profit
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import SalesGrossProfitForm from './components/SalesGrossProfitForm.vue'
import { getSalesGrossProfitList, getSalesGrossProfitById, createSalesGrossProfit, updateSalesGrossProfit, deleteSalesGrossProfitById, deleteSalesGrossProfitBatch, getSalesGrossProfitTemplate, importSalesGrossProfit, exportSalesGrossProfit, updateSalesGrossProfitStatus } from '@/api/logistics/sales/grossProfit.api'
import type { SalesGrossProfit, SalesGrossProfitQuery } from '@/types/logistics/sales/grossProfit.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  useSalesGrossProfitI18n,
  SALESGROSSPROFIT_LIST_FIELDS,
  SALESGROSSPROFIT_QUERY_STRING_FIELDS,
  SALESGROSSPROFIT_QUERY_FIELDS,
  SALESGROSSPROFIT_SELF_I18N_KEY,
} from './composables/useGrossProfitI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useSalesGrossProfitI18n()
/** 表格行类型（TaktSingleTable slot record 与 dataSource 行兼容） */
type SalesGrossProfitRowRecord = SalesGrossProfit | Record<string, unknown>
/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktSalesGrossProfit')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<SalesGrossProfit[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<SalesGrossProfitRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<SalesGrossProfitRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<SalesGrossProfit> | null>(null)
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
  for (const key of SALESGROSSPROFIT_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.originalFobAmount !== undefined && form.originalFobAmount !== null) {
    return true
  }
  if (form.localFobAmount !== undefined && form.localFobAmount !== null) {
    return true
  }
  if (form.localMovingPrice !== undefined && form.localMovingPrice !== null) {
    return true
  }
  if (form.priceUnit !== undefined && form.priceUnit !== null) {
    return true
  }
  if (form.exchangeRate !== undefined && form.exchangeRate !== null) {
    return true
  }
  if (form.localGrossProfitAmount !== undefined && form.localGrossProfitAmount !== null) {
    return true
  }
  if (form.localGrossProfitRate !== undefined && form.localGrossProfitRate !== null) {
    return true
  }
  if (form.originalFobLocalAmount !== undefined && form.originalFobLocalAmount !== null) {
    return true
  }
  if (form.originalGrossProfitAmount !== undefined && form.originalGrossProfitAmount !== null) {
    return true
  }
  if (form.originalGrossProfitRate !== undefined && form.originalGrossProfitRate !== null) {
    return true
  }
  if (form.combinedGrossProfitAmount !== undefined && form.combinedGrossProfitAmount !== null) {
    return true
  }
  if (form.combinedGrossProfitRate !== undefined && form.combinedGrossProfitRate !== null) {
    return true
  }
  if (form.previousGrossProfitAmount !== undefined && form.previousGrossProfitAmount !== null) {
    return true
  }
  if (form.periodChangeAmount !== undefined && form.periodChangeAmount !== null) {
    return true
  }
  if (form.bomCost !== undefined && form.bomCost !== null) {
    return true
  }
  if (form.currentMonthFcQuantity !== undefined && form.currentMonthFcQuantity !== null) {
    return true
  }
  if (form.remainingFcQuantity !== undefined && form.remainingFcQuantity !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(SALESGROSSPROFIT_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof SALESGROSSPROFIT_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    originalFobAmount: undefined as number | undefined,
    localFobAmount: undefined as number | undefined,
    localMovingPrice: undefined as number | undefined,
    priceUnit: undefined as number | undefined,
    exchangeRate: undefined as number | undefined,
    localGrossProfitAmount: undefined as number | undefined,
    localGrossProfitRate: undefined as number | undefined,
    originalFobLocalAmount: undefined as number | undefined,
    originalGrossProfitAmount: undefined as number | undefined,
    originalGrossProfitRate: undefined as number | undefined,
    combinedGrossProfitAmount: undefined as number | undefined,
    combinedGrossProfitRate: undefined as number | undefined,
    previousGrossProfitAmount: undefined as number | undefined,
    periodChangeAmount: undefined as number | undefined,
    bomCost: undefined as number | undefined,
    currentMonthFcQuantity: undefined as number | undefined,
    remainingFcQuantity: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  SALESGROSSPROFIT_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'salesGrossProfitId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；创建日期） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 createdAtStart / createdAtEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'createdAtStart', 'createdAtEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()


/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {SalesGrossProfitQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<SalesGrossProfitQuery>): SalesGrossProfitQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: SalesGrossProfitQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof SalesGrossProfitQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of SALESGROSSPROFIT_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.originalFobAmount !== undefined && form.originalFobAmount !== null) {
    query.originalFobAmount = form.originalFobAmount
  }
  if (form.localFobAmount !== undefined && form.localFobAmount !== null) {
    query.localFobAmount = form.localFobAmount
  }
  if (form.localMovingPrice !== undefined && form.localMovingPrice !== null) {
    query.localMovingPrice = form.localMovingPrice
  }
  if (form.priceUnit !== undefined && form.priceUnit !== null) {
    query.priceUnit = form.priceUnit
  }
  if (form.exchangeRate !== undefined && form.exchangeRate !== null) {
    query.exchangeRate = form.exchangeRate
  }
  if (form.localGrossProfitAmount !== undefined && form.localGrossProfitAmount !== null) {
    query.localGrossProfitAmount = form.localGrossProfitAmount
  }
  if (form.localGrossProfitRate !== undefined && form.localGrossProfitRate !== null) {
    query.localGrossProfitRate = form.localGrossProfitRate
  }
  if (form.originalFobLocalAmount !== undefined && form.originalFobLocalAmount !== null) {
    query.originalFobLocalAmount = form.originalFobLocalAmount
  }
  if (form.originalGrossProfitAmount !== undefined && form.originalGrossProfitAmount !== null) {
    query.originalGrossProfitAmount = form.originalGrossProfitAmount
  }
  if (form.originalGrossProfitRate !== undefined && form.originalGrossProfitRate !== null) {
    query.originalGrossProfitRate = form.originalGrossProfitRate
  }
  if (form.combinedGrossProfitAmount !== undefined && form.combinedGrossProfitAmount !== null) {
    query.combinedGrossProfitAmount = form.combinedGrossProfitAmount
  }
  if (form.combinedGrossProfitRate !== undefined && form.combinedGrossProfitRate !== null) {
    query.combinedGrossProfitRate = form.combinedGrossProfitRate
  }
  if (form.previousGrossProfitAmount !== undefined && form.previousGrossProfitAmount !== null) {
    query.previousGrossProfitAmount = form.previousGrossProfitAmount
  }
  if (form.periodChangeAmount !== undefined && form.periodChangeAmount !== null) {
    query.periodChangeAmount = form.periodChangeAmount
  }
  if (form.bomCost !== undefined && form.bomCost !== null) {
    query.bomCost = form.bomCost
  }
  if (form.currentMonthFcQuantity !== undefined && form.currentMonthFcQuantity !== null) {
    query.currentMonthFcQuantity = form.currentMonthFcQuantity
  }
  if (form.remainingFcQuantity !== undefined && form.remainingFcQuantity !== null) {
    query.remainingFcQuantity = form.remainingFcQuantity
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


/**
 * 构建列表标准文本列
 * @param key 列 key / dataIndex
 * @param title 列标题
 * @param options 宽度与固定列
 */
function buildSalesGrossProfitListColumn(
  key: string,
  title: string,
  options?: { width?: number; fixed?: 'left' },
) {
  return {
    title,
    dataIndex: key,
    key,
    width: options?.width ?? 120,
    resizable: true,
    ellipsis: true,
    ...(options?.fixed ? { fixed: options.fixed } : {}),
  }
}

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  buildSalesGrossProfitListColumn('salesGrossProfitId', t('common.page.entity.id'), { width: 80, fixed: 'left' }),
  ...SALESGROSSPROFIT_LIST_FIELDS.map((key) => buildSalesGrossProfitListColumn(key, pi.label(key))),
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:sales:gross:profit:update',
        onClick: (record: SalesGrossProfitRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:sales:gross:profit:delete',
        onClick: (record: SalesGrossProfitRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getSalesGrossProfitId = (record: SalesGrossProfitRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getSalesGrossProfitDictValue = (
  record: SalesGrossProfitRowRecord,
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
  onChange: (keys: (string | number)[], rows: SalesGrossProfitRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: SalesGrossProfitRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getSalesGrossProfitId(selecmedRow.value) === getSalesGrossProfitId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: SalesGrossProfitRowRecord[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  }
}))

/** 行点击切换选中（与 rowSelection 联动） */
const onClickRow = (record: SalesGrossProfitRowRecord) => ({
  onClick: () => {
    const key = getSalesGrossProfitId(record)
    const index = selecmedRowKeys.value.indexOf(key)
    if (index > -1) {
      selecmedRowKeys.value.splice(index, 1)
    } else {
      selecmedRowKeys.value.push(key)
    }
    selecmedRows.value = dataSource.value.filter((item) => selecmedRowKeys.value.includes(getSalesGrossProfitId(item)))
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
    if (!hasAnyListQueryFilter()) {
      dataSource.value = []
      total.value = 0
      return
    }
    const res = await getSalesGrossProfitList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[SalesGrossProfit] 加载数据失败', { error })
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
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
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
/** 打开编辑弹窗（拉取详情，避免列表列裁剪字段） */
async function handleEdit(record: SalesGrossProfitRowRecord) {
  const id = getSalesGrossProfitId(record)
  if (!id) {
    return
  }
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getSalesGrossProfitById(id)
    formData.value = detail ?? ({ ...record } as Partial<SalesGrossProfit>)
    formVisible.value = true
  } catch (error: unknown) {
    message.error(t('common.feedback.load.data.failed'))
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
      await updateSalesGrossProfit(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createSalesGrossProfit(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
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
  const res = await getSalesGrossProfitTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importSalesGrossProfit(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()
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
    const exportMeta = await exportSalesGrossProfit(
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
    message.success(t('common.feedback.export.success', { target: pi.self() }))
  } catch (error: unknown) {
    logger.error('[SalesGrossProfit] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: SalesGrossProfitRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteSalesGrossProfitById(id)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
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
      await deleteSalesGrossProfitBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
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
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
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
