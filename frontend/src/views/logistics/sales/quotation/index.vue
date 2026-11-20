<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/quotation -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：销售报价实体管理页面；上下主子表 Header→Product→(Component/Operation/Mold)；成本汇总在 Product -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="p-4 flex flex-col min-h-0 h-full">
    <!-- 上主下从：Header → Product（下栏内再关联 Component/Operation/Mold） -->
    <TaktHeaderLineTableTb
      v-model:master-current="currentPage"
      v-model:master-page-size="pageSize"
      v-model:selecmed-master-key="selecmedMasterKey"
      class="min-h-0 flex-1"
      :master-columns="columns"
      :master-data-source="dataSource"
      :master-loading="loading"
      :master-row-key="getSalesQuotationId"
      :master-row-selection="rowSelection"
      master-id-column-key="salesQuotationHeaderId"
      :master-visible-column-keys="visibleColumnKeys"
      master-table-mode="masterDetailMaster"
      master-scroll-layout="lineTbMaster"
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
        />
        <TaktToolsBar
          create-permission="logistics:sales:quotation:create"
          update-permission="logistics:sales:quotation:update"
          delete-permission="logistics:sales:quotation:delete"
          import-permission="logistics:sales:quotation:import"
          export-permission="logistics:sales:quotation:export"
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
              v-permission="'logistics:sales:quotation:update'"
              class="takt-button-calculate"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="recalculateLoading"
              @click="handleRecalculateCost"
            >
              <template #icon>
                <RiCalculatorLine class="takt-remix-icon" />
              </template>
              {{ t('logistics.sales.quotation.page.costRecalculate') }}
            </a-button>
            <a-button
              v-permission="'logistics:sales:quotation:submit'"
              class="takt-button-submit"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="submitApprovalLoading"
              @click="handleSubmitApproval"
            >
              <template #icon>
                <RiSendPlane2Line class="takt-remix-icon" />
              </template>
              {{ t('logistics.sales.quotation.page.submitApproval') }}
            </a-button>
            <a-button
              v-permission="'logistics:sales:quotation:confirm'"
              class="takt-button-confirm"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="confirmCustomerLoading"
              @click="handleConfirmCustomer"
            >
              <template #icon>
                <RiCheckboxCircleLine class="takt-remix-icon" />
              </template>
              {{ t('logistics.sales.quotation.page.confirmCustomer') }}
            </a-button>
            <a-button
              v-permission="'logistics:sales:quotation:convert'"
              class="takt-button-release"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="convertToOrderLoading"
              @click="openConvertToOrderModal"
            >
              <template #icon>
                <RiShareForwardBoxLine class="takt-remix-icon" />
              </template>
              {{ t('logistics.sales.quotation.page.convertToOrder') }}
            </a-button>
          </template>
        </TaktToolsBar>
      </template>
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'salesQuotationType'">
          <TaktDictTag
            :value="getSalesQuotationDictValue(record, 'salesQuotationType')"
            dict-type="logistics_order_type"
            dict-group="2"
          />
        </template>
        <template v-else-if="column.key === 'pricingProcedure'">
          <TaktDictTag
            :value="getSalesQuotationDictValue(record, 'pricingProcedure')"
            dict-type="logistics_pricing_procedure"
            dict-group="V"
          />
        </template>
        <template v-else-if="column.key === 'currencyCode'">
          <TaktDictTag
            :value="getSalesQuotationDictValue(record, 'currencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'taxCode'">
          {{ record.taxCode }}
        </template>
        <template v-else-if="column.key === 'taxRate'">
          {{ record.taxRate }}
        </template>
        <template v-else-if="column.key === 'hasSalesOrder'">
          <TaktDictTag
            :value="getSalesQuotationDictValue(record, 'hasSalesOrder')"
            dict-type="sys_yes_no"
          />
        </template>
        <template v-else-if="column.key === 'quotationStatus'">
          <TaktDictTag
            :value="getSalesQuotationDictValue(record, 'quotationStatus')"
            dict-type="logistics_order_status"
            dict-group="2"
          />
        </template>
        <template v-else-if="column.key === 'approvalStatus'">
          <TaktDictTag
            :value="getSalesQuotationDictValue(record, 'approvalStatus')"
            dict-type="sys_approval_status"
          />
        </template>
      </template>
      <template #detail>
        <SalesQuotationProductPanel
          ref="salesQuotationProductPanelRef"
          class="h-full min-h-0 flex-1"
        />
      </template>
    </TaktHeaderLineTableTb>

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
      <SalesQuotationForm
        :key="formData?.salesQuotationHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-logistics-sales-quotation'"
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
      <div v-show="isFieldVisible('salesQuotationCode')">
      <a-form-item :label="pi.queryLabel('salesQuotationCode')">
        <a-input
          v-model:value="advancedQueryForm.salesQuotationCode"
          :placeholder="pi.queryPh('salesQuotationCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('customerCode')">
      <a-form-item :label="pi.queryLabel('customerCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.customerCode"
          api-url="TaktCustomers/options"
          :placeholder="pi.queryPh('customerCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('customerName1')">
      <a-form-item :label="pi.queryLabel('customerName1')">
        <a-input
          v-model:value="advancedQueryForm.customerName1"
          :placeholder="pi.queryPh('customerName1', 'required')"
          show-count
          :maxlength="140"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationDateStart')">
      <a-form-item :label="pi.queryLabel('quotationDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.quotationDateStart"
          :placeholder="pi.queryPh('quotationDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationDateEnd')">
      <a-form-item :label="pi.queryLabel('quotationDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.quotationDateEnd"
          :placeholder="pi.queryPh('quotationDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('validFromStart')">
      <a-form-item :label="pi.queryLabel('validFromStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.validFromStart"
          :placeholder="pi.queryPh('validFromStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('validFromEnd')">
      <a-form-item :label="pi.queryLabel('validFromEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.validFromEnd"
          :placeholder="pi.queryPh('validFromEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('validToStart')">
      <a-form-item :label="pi.queryLabel('validToStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.validToStart"
          :placeholder="pi.queryPh('validToStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('validToEnd')">
      <a-form-item :label="pi.queryLabel('validToEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.validToEnd"
          :placeholder="pi.queryPh('validToEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('plannedDeliveryTime')">
      <a-form-item :label="pi.queryLabel('plannedDeliveryTime')">
        <a-input-number
          v-model:value="advancedQueryForm.plannedDeliveryTime"
          :placeholder="pi.queryPh('plannedDeliveryTime', 'optional')"
          :min="0"
          :precision="0"
          style="width: 100%"
        />
      </a-form-item>
      </div>
<div v-show="isFieldVisible('minOrderQuantity')">
      <a-form-item :label="pi.queryLabel('minOrderQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.minOrderQuantity"
          :placeholder="pi.queryPh('minOrderQuantity', 'optional')"
          :min="0"
          :precision="4"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesGroup')">
      <a-form-item :label="pi.queryLabel('salesGroup')">
        <TaktSelect
          v-model:value="advancedQueryForm.salesGroup"
          api-url="TaktSalesGroups/options"
          :placeholder="pi.queryPh('salesGroup', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesQuotationType')">
      <a-form-item :label="pi.queryLabel('salesQuotationType')">
        <TaktSelect
          v-model:value="advancedQueryForm.salesQuotationType"
          dict-type="logistics_order_type"
          dict-group="2"
          :placeholder="pi.queryPh('salesQuotationType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingProcedure')">
      <a-form-item :label="pi.queryLabel('pricingProcedure')">
        <TaktSelect
          v-model:value="advancedQueryForm.pricingProcedure"
          dict-type="logistics_pricing_procedure"
          dict-group="V"
          :placeholder="pi.queryPh('pricingProcedure', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingConditionCode')">
      <a-form-item :label="pi.queryLabel('pricingConditionCode')">
        <a-input
          v-model:value="advancedQueryForm.pricingConditionCode"
          :placeholder="pi.queryPh('pricingConditionCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalQuantity')">
      <a-form-item :label="pi.queryLabel('totalQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.totalQuantity"
          :placeholder="pi.queryPh('totalQuantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('discountAmount')">
      <a-form-item :label="pi.queryLabel('discountAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.discountAmount"
          :placeholder="pi.queryPh('discountAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('currencyCode')">
      <a-form-item :label="pi.queryLabel('currencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.currencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('currencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxCode')">
      <a-form-item :label="pi.queryLabel('taxCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.taxCode"
          api-url="TaktTaxCodes/options"
          :placeholder="pi.queryPh('taxCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxRate')">
      <a-form-item :label="pi.queryLabel('taxRate')">
        <a-input-number
          v-model:value="advancedQueryForm.taxRate"
          :placeholder="pi.queryPh('taxRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxAmount')">
      <a-form-item :label="pi.queryLabel('taxAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.taxAmount"
          :placeholder="pi.queryPh('taxAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('hasSalesOrder')">
      <a-form-item :label="pi.queryLabel('hasSalesOrder')">
        <TaktSelect
          v-model:value="advancedQueryForm.hasSalesOrder"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('hasSalesOrder', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('quotationStatus')">
      <a-form-item :label="pi.queryLabel('quotationStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.quotationStatus"
          dict-type="logistics_order_status"
          dict-group="2"
          :placeholder="pi.queryPh('quotationStatus', 'select')"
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
        :entity-i18n-key="SALESQUOTATION_SELF_I18N_KEY"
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
      :id-column-key="'salesQuotationHeaderId'"
      :action-column-key="'action'"
      entity-scope="company"
      table-mode="masterDetailMaster"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
    <!-- 转销售订单：选择编码规则 -->
    <TaktModal
      v-model:open="convertModalVisible"
      :title="t('logistics.sales.quotation.page.convertToOrder')"
      :width="480"
      :use-viewport-size="false"
      :confirm-loading="convertToOrderLoading"
      @ok="handleConvertToOrderSubmit"
      @cancel="handleConvertToOrderCancel"
    >
      <span>{{ t('logistics.sales.quotation.page.convertToOrder') }}</span>
    </TaktModal>
  </div>
</template>

<script setup lang="ts">
/**
 * Takt销售报价实体管理页 · 由 generate-vue-master-detail-from-api.cjs 根据 types/api 生成
 * @module views/logistics/sales/quotation
 */
import { message, Modal } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import SalesQuotationForm from './components/QuotationForm.vue'
import SalesQuotationProductPanel from './components/QuotationItemPanel.vue'
import { provideSalesQuotationMasterContext, type SalesQuotationRowRecord } from './composables/useQuotationMasterContext'
import {
  getSalesQuotationList,
  getSalesQuotationById,
  createSalesQuotationHeader,
  updateSalesQuotationHeader,
  deleteSalesQuotationById,
  deleteSalesQuotationBatch,
  getSalesQuotationTemplate,
  importSalesQuotationHeader,
  exportSalesQuotationHeader,
  updateSalesQuotationStatus,
  recalculateSalesQuotationCost,
  submitSalesQuotationForApproval,
  confirmSalesQuotation,
  convertSalesQuotationToOrder,
} from '@/api/logistics/sales/quotationHeader.api'
import type { SalesQuotationHeader, SalesQuotationQuery } from '@/types/logistics/sales/quotationHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import {
  RiEditLine,
  RiDeleteBinLine,
  RiQuestionLine,
  RiCalculatorLine,
  RiSendPlane2Line,
  RiCheckboxCircleLine,
  RiShareForwardBoxLine,
} from '@remixicon/vue'

import {
  useSalesQuotationI18n,
  SALESQUOTATION_LIST_FIELDS,
  SALESQUOTATION_QUERY_STRING_FIELDS,
  SALESQUOTATION_QUERY_FIELDS,
  SALESQUOTATION_SELF_I18N_KEY,
} from './composables/useQuotationI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useSalesQuotationI18n()

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktSalesQuotationHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<SalesQuotationHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<SalesQuotationRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<SalesQuotationRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<SalesQuotationHeader> | null>(null)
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
  for (const key of SALESQUOTATION_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.totalQuantity !== undefined && form.totalQuantity !== null) {
    return true
  }
  if (form.discountAmount !== undefined && form.discountAmount !== null) {
    return true
  }
  if (form.taxRate !== undefined && form.taxRate !== null) {
    return true
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    return true
  }
  if (form.plannedDeliveryTime !== undefined && form.plannedDeliveryTime !== null) {
    return true
  }
  if (form.minOrderQuantity !== undefined && form.minOrderQuantity !== null) {
    return true
  }
  if (form.salesQuotationType !== undefined && form.salesQuotationType !== null) {
    return true
  }
  if (form.hasSalesOrder !== undefined && form.hasSalesOrder !== null) {
    return true
  }
  if (form.quotationStatus !== undefined && form.quotationStatus !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(SALESQUOTATION_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof SALESQUOTATION_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    salesQuotationType: undefined as number | undefined,
    totalQuantity: undefined as number | undefined,
    discountAmount: undefined as number | undefined,
    taxRate: undefined as number | undefined,
    taxAmount: undefined as number | undefined,
    plannedDeliveryTime: undefined as number | undefined,
  minOrderQuantity: undefined as number | undefined,
    hasSalesOrder: undefined as number | undefined,
    quotationStatus: undefined as number | undefined,
  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  SALESQUOTATION_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'salesQuotationHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideSalesQuotationMasterContext()
const salesQuotationProductPanelRef = ref<InstanceType<typeof SalesQuotationProductPanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {SalesQuotationQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<SalesQuotationQuery>): SalesQuotationQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: SalesQuotationQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof SalesQuotationQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of SALESQUOTATION_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.totalQuantity !== undefined && form.totalQuantity !== null) {
    query.totalQuantity = form.totalQuantity
  }
  if (form.discountAmount !== undefined && form.discountAmount !== null) {
    query.discountAmount = form.discountAmount
  }
  if (form.taxRate !== undefined && form.taxRate !== null) {
    query.taxRate = form.taxRate
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    query.taxAmount = form.taxAmount
  }
  if (form.plannedDeliveryTime !== undefined && form.plannedDeliveryTime !== null) {
    query.plannedDeliveryTime = form.plannedDeliveryTime
  }
  if (form.minOrderQuantity !== undefined && form.minOrderQuantity !== null) {
    query.minOrderQuantity = form.minOrderQuantity
  }
  if (form.salesQuotationType !== undefined && form.salesQuotationType !== null) {
    query.salesQuotationType = form.salesQuotationType
  }
  if (form.hasSalesOrder !== undefined && form.hasSalesOrder !== null) {
    query.hasSalesOrder = form.hasSalesOrder
  }
  if (form.quotationStatus !== undefined && form.quotationStatus !== null) {
    query.quotationStatus = form.quotationStatus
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
function syncMasterSelection(record: SalesQuotationRowRecord | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getSalesQuotationId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = record as unknown as SalesQuotationRowRecord
  const key = getSalesQuotationId(row)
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
async function loadSalesQuotationDetail(record: SalesQuotationRowRecord): Promise<SalesQuotationHeader | null> {
  const id = getSalesQuotationId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getSalesQuotationById(id)
    const index = dataSource.value.findIndex((row) => getSalesQuotationId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as SalesQuotationHeader
    }
    return detail
  } catch (error: any) {
    message.error(error?.message || t('common.feedback.load.data.failed'))
    return null
  }
}

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'salesQuotationHeaderId',
    key: 'salesQuotationHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'salesQuotationHeaderId') ?? ''
  },
  {
    title: pi.label('salesQuotationCode'),
    dataIndex: 'salesQuotationCode',
    key: 'salesQuotationCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'salesQuotationCode') ?? ''
  },
  {
    title: pi.label('customerCode'),
    dataIndex: 'customerCode',
    key: 'customerCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'customerCode') ?? ''
  },
  {
    title: pi.label('customerName1'),
    dataIndex: 'customerName1',
    key: 'customerName1',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'customerName1') ?? ''
  },
  {
    title: pi.label('quotationDate'),
    dataIndex: 'quotationDate',
    key: 'quotationDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'quotationDate') ?? ''
  },
  {
    title: pi.label('validFrom'),
    dataIndex: 'validFrom',
    key: 'validFrom',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'validFrom') ?? ''
  },
  {
    title: pi.label('validTo'),
    dataIndex: 'validTo',
    key: 'validTo',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'validTo') ?? ''
  },
  {
    title: pi.label('plannedDeliveryTime'),
    dataIndex: 'plannedDeliveryTime',
    key: 'plannedDeliveryTime',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'plannedDeliveryTime') ?? ''
  },
  {
    title: pi.label('minOrderQuantity'),
    dataIndex: 'minOrderQuantity',
    key: 'minOrderQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'minOrderQuantity') ?? ''
  },
  {
    title: pi.label('salesGroup'),
    dataIndex: 'salesGroup',
    key: 'salesGroup',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'salesGroup') ?? ''
  },
  {
    title: pi.label('salesQuotationType'),
    dataIndex: 'salesQuotationType',
    key: 'salesQuotationType',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('pricingProcedure'),
    dataIndex: 'pricingProcedure',
    key: 'pricingProcedure',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('pricingConditionCode'),
    dataIndex: 'pricingConditionCode',
    key: 'pricingConditionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'pricingConditionCode') ?? ''
  },
  {
    title: pi.label('totalQuantity'),
    dataIndex: 'totalQuantity',
    key: 'totalQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'totalQuantity') ?? ''
  },
  {
    title: pi.label('discountAmount'),
    dataIndex: 'discountAmount',
    key: 'discountAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'discountAmount') ?? ''
  },
  {
    title: pi.label('currencyCode'),
    dataIndex: 'currencyCode',
    key: 'currencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('taxCode'),
    dataIndex: 'taxCode',
    key: 'taxCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('taxRate'),
    dataIndex: 'taxRate',
    key: 'taxRate',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('taxAmount'),
    dataIndex: 'taxAmount',
    key: 'taxAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'taxAmount') ?? ''
  },
  {
    title: pi.label('quotationAmountMoving'),
    dataIndex: 'quotationAmountMoving',
    key: 'quotationAmountMoving',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'quotationAmountMoving') ?? ''
  },
  {
    title: pi.label('totalAmountMoving'),
    dataIndex: 'totalAmountMoving',
    key: 'totalAmountMoving',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'totalAmountMoving') ?? ''
  },
  {
    title: pi.label('actualAmountMoving'),
    dataIndex: 'actualAmountMoving',
    key: 'actualAmountMoving',
    width: 150,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'actualAmountMoving') ?? ''
  },
  {
    title: pi.label('quotationAmountStandard'),
    dataIndex: 'quotationAmountStandard',
    key: 'quotationAmountStandard',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'quotationAmountStandard') ?? ''
  },
  {
    title: pi.label('totalAmountStandard'),
    dataIndex: 'totalAmountStandard',
    key: 'totalAmountStandard',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'totalAmountStandard') ?? ''
  },
  {
    title: pi.label('actualAmountStandard'),
    dataIndex: 'actualAmountStandard',
    key: 'actualAmountStandard',
    width: 150,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'actualAmountStandard') ?? ''
  },
  {
    title: pi.label('quotationAmountPurchase'),
    dataIndex: 'quotationAmountPurchase',
    key: 'quotationAmountPurchase',
    width: 130,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'quotationAmountPurchase') ?? ''
  },
  {
    title: pi.label('totalAmountPurchase'),
    dataIndex: 'totalAmountPurchase',
    key: 'totalAmountPurchase',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'totalAmountPurchase') ?? ''
  },
  {
    title: pi.label('actualAmountPurchase'),
    dataIndex: 'actualAmountPurchase',
    key: 'actualAmountPurchase',
    width: 150,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'actualAmountPurchase') ?? ''
  },
  {
    title: pi.label('laborHourRate'),
    dataIndex: 'laborHourRate',
    key: 'laborHourRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'laborHourRate') ?? ''
  },
  {
    title: pi.label('manufacturingHourRate'),
    dataIndex: 'manufacturingHourRate',
    key: 'manufacturingHourRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'manufacturingHourRate') ?? ''
  },
  {
    title: pi.label('costingDate'),
    dataIndex: 'costingDate',
    key: 'costingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: any }) => getSalesQuotationField(record, 'costingDate') ?? ''
  },
  {
    title: pi.label('hasSalesOrder'),
    dataIndex: 'hasSalesOrder',
    key: 'hasSalesOrder',
    width: 140,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('quotationStatus'),
    dataIndex: 'quotationStatus',
    key: 'quotationStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('common.page.entity.approvalstatus'),
    dataIndex: 'approvalStatus',
    key: 'approvalStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:sales:quotation:update',
        onClick: (record: SalesQuotationRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:sales:quotation:delete',
        onClick: (record: SalesQuotationRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getSalesQuotationId = (record: SalesQuotationRowRecord): string => {
  const id = (record as Record<string, unknown>)?.[entityIdName]
  return id != null ? String(id) : ''
}
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getSalesQuotationField = (record: any, field: string): any => record?.[field]
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getSalesQuotationDictValue = (
  record: SalesQuotationRowRecord,
  field: string,
): string | number | undefined => {
  const value = (record as Record<string, unknown>)?.[field]
  if (value === null || value === undefined) return undefined
  if (typeof value === 'string' || typeof value === 'number') return value
  return String(value)
}

/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: SalesQuotationRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: SalesQuotationRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (selecmedRow.value && getSalesQuotationId(selecmedRow.value) === getSalesQuotationId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: SalesQuotationRowRecord[]) => {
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
    const res = await getSalesQuotationList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: any) {
    logger.error('[SalesQuotationHeader] 加载数据失败', { error })
    message.error(error?.message || t('common.feedback.load.data.failed'))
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
  cultureCode: '',
  plantCode: '',
  salesQuotationCode: '',
  customerCode: '',
  customerName1: '',
  quotationDateStart: '',
  quotationDateEnd: '',
  validFromStart: '',
  validFromEnd: '',
  validToStart: '',
  validToEnd: '',
  plannedDeliveryTime: undefined as number | undefined,
  minOrderQuantity: undefined as number | undefined,
  salesGroup: '',
  salesQuotationType: undefined as number | undefined,
  pricingProcedure: '',
  pricingConditionCode: '',
  totalQuantity: undefined as number | undefined,
  discountAmount: undefined as number | undefined,
  currencyCode: '',
  taxCode: '',
  taxRate: undefined as number | undefined,
  taxAmount: undefined as number | undefined,
  hasSalesOrder: undefined as number | undefined,
  quotationStatus: undefined as number | undefined,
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
async function handleEdit(record: SalesQuotationRowRecord) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await loadSalesQuotationDetail(record)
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
    const payload = refInst.getValues?.() ?? { ...(formData.value as any) }
    const id = (formData.value as any)?.[entityIdName]
    if (id) {
      await updateSalesQuotationHeader(id, payload as any)
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createSalesQuotationHeader(payload as any)
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  salesQuotationProductPanelRef.value?.reload?.()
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
  const res = await getSalesQuotationTemplate(sheetName, fileName)
  return (res as any)?.data ?? res
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importSalesQuotationHeader(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()

      if (selecmedMasterKey.value) {
    salesQuotationProductPanelRef.value?.reload?.()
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
    const exportMeta = await exportSalesQuotationHeader(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const fileName = resolveExportDownloadFileName({
      contentDisposition: (exportMeta as any).contentDisposition ?? null,
      contentType: (exportMeta as any).contentType ?? null,
      fallbackBase
    })
    const blob = (exportMeta as any).blob ?? exportMeta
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
  } catch (error: any) {
    logger.error('[SalesQuotationHeader] 导出失败', { error })
    message.error(error?.message || t('common.feedback.export.failed', { target: pi.self() }))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: SalesQuotationRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteSalesQuotationById((record as any)[entityIdName])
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
      const ids = selecmedRows.value.map((r: any) => r[entityIdName]).filter(Boolean)
      await deleteSalesQuotationBatch(ids)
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
  plantCode: '',
  salesQuotationCode: '',
  customerCode: '',
  customerName1: '',
  quotationDateStart: '',
  quotationDateEnd: '',
  validFromStart: '',
  validFromEnd: '',
  validToStart: '',
  validToEnd: '',
  plannedDeliveryTime: undefined as number | undefined,
  minOrderQuantity: undefined as number | undefined,
  salesGroup: '',
  salesQuotationType: undefined as number | undefined,
  pricingProcedure: '',
  pricingConditionCode: '',
  totalQuantity: undefined as number | undefined,
  discountAmount: undefined as number | undefined,
  currencyCode: '',
  taxCode: '',
  taxRate: undefined as number | undefined,
  taxAmount: undefined as number | undefined,
  hasSalesOrder: undefined as number | undefined,
  quotationStatus: undefined as number | undefined,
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

/** 重算成本 loading */
const recalculateLoading = ref(false)
/** 提交审批 loading */
const submitApprovalLoading = ref(false)
/** 客户确认 loading */
const confirmCustomerLoading = ref(false)
/** 转销售订单 loading */
const convertToOrderLoading = ref(false)
/** 转单弹窗是否打开 */
const convertModalVisible = ref(false)

/**
 * BOM 驱动重算当前选中报价成本
 * @returns {Promise<void>}
 */
async function handleRecalculateCost(): Promise<void> {
  const id = String(selecmedRowKeys.value[0] ?? '')
  if (!id) {
    return
  }
  Modal.confirm({
    title: t('logistics.sales.quotation.page.costRecalculateConfirmTitle'),
    content: t('logistics.sales.quotation.page.costRecalculateConfirmContent'),
    onOk: async () => {
      recalculateLoading.value = true
      try {
        await recalculateSalesQuotationCost(id)
        message.success(t('logistics.sales.quotation.page.costRecalculateSuccess'))
        await loadData()
        salesQuotationProductPanelRef.value?.reload?.()
      } finally {
        recalculateLoading.value = false
      }
    },
  })
}

/**
 * 提交当前选中报价审批
 * @returns {Promise<void>}
 */
async function handleSubmitApproval(): Promise<void> {
  const id = String(selecmedRowKeys.value[0] ?? '')
  if (!id) {
    return
  }
  submitApprovalLoading.value = true
  try {
    await submitSalesQuotationForApproval(id)
    message.success(t('logistics.sales.quotation.page.submitApprovalSuccess'))
    await loadData()
  } finally {
    submitApprovalLoading.value = false
  }
}

/**
 * 客户确认当前选中报价
 * @returns {Promise<void>}
 */
async function handleConfirmCustomer(): Promise<void> {
  const id = String(selecmedRowKeys.value[0] ?? '')
  if (!id) {
    return
  }
  confirmCustomerLoading.value = true
  try {
    await confirmSalesQuotation(id)
    message.success(t('logistics.sales.quotation.page.confirmCustomerSuccess'))
    await loadData()
  } finally {
    confirmCustomerLoading.value = false
  }
}

/** 打开转销售订单弹窗 */
function openConvertToOrderModal(): void {
  if (selecmedRowKeys.value.length !== 1) {
    return
  }
  convertModalVisible.value = true
}

/** 关闭转销售订单弹窗 */
function handleConvertToOrderCancel(): void {
  convertModalVisible.value = false
}

/**
 * 确认转销售订单
 * @returns {Promise<void>}
 */
async function handleConvertToOrderSubmit(): Promise<void> {
  const id = String(selecmedRowKeys.value[0] ?? '')
  if (!id) {
    return
  }
  convertToOrderLoading.value = true
  try {
    await convertSalesQuotationToOrder({
      salesQuotationHeaderId: id,
      numberingRuleCode: '',
    })
    message.success(t('logistics.sales.quotation.page.convertToOrderSuccess'))
    convertModalVisible.value = false
    await loadData()
  } finally {
    convertToOrderLoading.value = false
  }
}

/** 表格 change 占位 */
function handleTableChange() {}
/** 列宽拖拽回调占位 */
function handleResizeColumn() {}
</script>
