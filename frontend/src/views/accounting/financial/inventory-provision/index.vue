<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/inventory-provision -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：存货跌价准备计提单据主表管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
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
      :master-row-key="getInventoryProvisionHeaderId"
      :master-row-selection="rowSelection"
      master-id-column-key="inventoryProvisionHeaderId"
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
      create-permission="accounting:financial:inventory:provision:create"
      update-permission="accounting:financial:inventory:provision:update"
      delete-permission="accounting:financial:inventory:provision:delete"
      import-permission="accounting:financial:inventory:provision:import"
      export-permission="accounting:financial:inventory:provision:export"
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
        <template v-if="column.key === 'measurementBasis'">
          <TaktDictTag
            :value="getInventoryProvisionHeaderDictValue(record, 'measurementBasis')"
            dict-type="accounting_financial_inventory_provision_basis"
          />
        </template>
        <template v-else-if="column.key === 'provisionScope'">
          <TaktDictTag
            :value="getInventoryProvisionHeaderDictValue(record, 'provisionScope')"
            dict-type="logistics_materials_inventory_reserve_scope"
          />
        </template>
        <template v-else-if="column.key === 'currencyCode'">
          <TaktDictTag
            :value="getInventoryProvisionHeaderDictValue(record, 'currencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'inventoryProvisionStatus'">
          <TaktDictTag
            :value="getInventoryProvisionHeaderDictValue(record, 'inventoryProvisionStatus')"
            dict-type="sys_approval_status"
          />
        </template>
      </template>
      <template #detail>
        <InventoryProvisionLinePanel
          ref="inventoryProvisionLinePanelRef"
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
      <InventoryProvisionHeaderForm
        :key="formData?.inventoryProvisionHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-accounting-financial-inventory-provision'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('inventoryProvisionCode')">
      <a-form-item :label="pi.queryLabel('inventoryProvisionCode')">
        <a-input
          v-model:value="advancedQueryForm.inventoryProvisionCode"
          :placeholder="pi.queryPh('inventoryProvisionCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('inventoryProvisionTitle')">
      <a-form-item :label="pi.queryLabel('inventoryProvisionTitle')">
        <a-input
          v-model:value="advancedQueryForm.inventoryProvisionTitle"
          :placeholder="pi.queryPh('inventoryProvisionTitle', 'required')"
          show-count
          :maxlength="200"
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
      <div v-show="isFieldVisible('provisionDateStart')">
      <a-form-item :label="pi.queryLabel('provisionDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.provisionDateStart"
          :placeholder="pi.queryPh('provisionDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('provisionDateEnd')">
      <a-form-item :label="pi.queryLabel('provisionDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.provisionDateEnd"
          :placeholder="pi.queryPh('provisionDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('measurementBasis')">
      <a-form-item :label="pi.queryLabel('measurementBasis')">
        <TaktSelect
          v-model:value="advancedQueryForm.measurementBasis"
          dict-type="accounting_financial_inventory_provision_basis"
          :placeholder="pi.queryPh('measurementBasis', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('provisionScope')">
      <a-form-item :label="pi.queryLabel('provisionScope')">
        <TaktSelect
          v-model:value="advancedQueryForm.provisionScope"
          dict-type="logistics_materials_inventory_reserve_scope"
          :placeholder="pi.queryPh('provisionScope', 'select')"
          allow-clear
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
      <div v-show="isFieldVisible('totalExtendedCost')">
      <a-form-item :label="pi.queryLabel('totalExtendedCost')">
        <a-input-number
          v-model:value="advancedQueryForm.totalExtendedCost"
          :placeholder="pi.queryPh('totalExtendedCost', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalAgingReserve')">
      <a-form-item :label="pi.queryLabel('totalAgingReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalAgingReserve"
          :placeholder="pi.queryPh('totalAgingReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalNrvReserve')">
      <a-form-item :label="pi.queryLabel('totalNrvReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalNrvReserve"
          :placeholder="pi.queryPh('totalNrvReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalFinalReserve')">
      <a-form-item :label="pi.queryLabel('totalFinalReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalFinalReserve"
          :placeholder="pi.queryPh('totalFinalReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalAdjustmentsReserve')">
      <a-form-item :label="pi.queryLabel('totalAdjustmentsReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalAdjustmentsReserve"
          :placeholder="pi.queryPh('totalAdjustmentsReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalBStockReserve')">
      <a-form-item :label="pi.queryLabel('totalBStockReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalBStockReserve"
          :placeholder="pi.queryPh('totalBStockReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalCStockReserve')">
      <a-form-item :label="pi.queryLabel('totalCStockReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalCStockReserve"
          :placeholder="pi.queryPh('totalCStockReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalReserve')">
      <a-form-item :label="pi.queryLabel('totalReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalReserve"
          :placeholder="pi.queryPh('totalReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalCurrentReserve')">
      <a-form-item :label="pi.queryLabel('totalCurrentReserve')">
        <a-input-number
          v-model:value="advancedQueryForm.totalCurrentReserve"
          :placeholder="pi.queryPh('totalCurrentReserve', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalAddReserveRequired')">
      <a-form-item :label="pi.queryLabel('totalAddReserveRequired')">
        <a-input-number
          v-model:value="advancedQueryForm.totalAddReserveRequired"
          :placeholder="pi.queryPh('totalAddReserveRequired', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('inventoryProvisionStatus')">
      <a-form-item :label="pi.queryLabel('inventoryProvisionStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.inventoryProvisionStatus"
          dict-type="sys_approval_status"
          :placeholder="pi.queryPh('inventoryProvisionStatus', 'select')"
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
      <div v-show="isFieldVisible('approvalStatus')">
      <a-form-item :label="pi.queryLabel('approvalStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.approvalStatus"
          dict-type="sys_approval_status"
          :placeholder="pi.queryPh('approvalStatus', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('flowInstanceId')">
      <a-form-item :label="pi.queryLabel('flowInstanceId')">
        <a-input
          v-model:value="advancedQueryForm.flowInstanceId"
          :placeholder="pi.queryPh('flowInstanceId', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('initiatorId')">
      <a-form-item :label="pi.queryLabel('initiatorId')">
        <a-input
          v-model:value="advancedQueryForm.initiatorId"
          :placeholder="pi.queryPh('initiatorId', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('initiatedAtStart')">
      <a-form-item :label="pi.queryLabel('initiatedAtStart')">
        <a-input
          v-model:value="advancedQueryForm.initiatedAtStart"
          :placeholder="pi.queryPh('initiatedAtStart', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('initiatedAtEnd')">
      <a-form-item :label="pi.queryLabel('initiatedAtEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.initiatedAtEnd"
          :placeholder="pi.queryPh('initiatedAtEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('approvedBy')">
      <a-form-item :label="pi.queryLabel('approvedBy')">
        <a-input
          v-model:value="advancedQueryForm.approvedBy"
          :placeholder="pi.queryPh('approvedBy', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('approvedAtStart')">
      <a-form-item :label="pi.queryLabel('approvedAtStart')">
        <a-input
          v-model:value="advancedQueryForm.approvedAtStart"
          :placeholder="pi.queryPh('approvedAtStart', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('approvedAtEnd')">
      <a-form-item :label="pi.queryLabel('approvedAtEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.approvedAtEnd"
          :placeholder="pi.queryPh('approvedAtEnd', 'select')"
          value-format="YYYY-MM-DD"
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
        :entity-i18n-key="INVENTORYPROVISIONHEADER_SELF_I18N_KEY"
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
      :id-column-key="'inventoryProvisionHeaderId'"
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
 * 存货跌价准备计提单据主表管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/inventory-provision
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import InventoryProvisionHeaderForm from './components/InventoryProvisionHeaderForm.vue'
import InventoryProvisionLinePanel from './components/InventoryProvisionLinePanel.vue'
import { provideInventoryProvisionHeaderMasterContext, type InventoryProvisionHeaderRowRecord } from './composables/useInventoryProvisionHeaderMasterContext'
import { getInventoryProvisionHeaderList, getInventoryProvisionHeaderById, createInventoryProvisionHeader, updateInventoryProvisionHeader, deleteInventoryProvisionHeaderById, deleteInventoryProvisionHeaderBatch, getInventoryProvisionHeaderTemplate, importInventoryProvisionHeader, exportInventoryProvisionHeader, updateInventoryProvisionHeaderStatus } from '@/api/accounting/financial/inventoryProvisionHeader.api'
import type { InventoryProvisionHeader, InventoryProvisionHeaderQuery } from '@/types/accounting/financial/inventoryProvisionHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  useInventoryProvisionHeaderI18n,
  INVENTORYPROVISIONHEADER_LIST_FIELDS,
  INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS,
  INVENTORYPROVISIONHEADER_QUERY_FIELDS,
  INVENTORYPROVISIONHEADER_SELF_I18N_KEY,
} from './composables/useInventoryProvisionI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useInventoryProvisionHeaderI18n()

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktInventoryProvisionHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktInventoryProvisionHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<InventoryProvisionHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<InventoryProvisionHeaderRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<InventoryProvisionHeaderRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<InventoryProvisionHeader> | null>(null)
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
  for (const key of INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.measurementBasis !== undefined && form.measurementBasis !== null) {
    return true
  }
  if (form.provisionScope !== undefined && form.provisionScope !== null) {
    return true
  }
  if (form.totalExtendedCost !== undefined && form.totalExtendedCost !== null) {
    return true
  }
  if (form.totalAgingReserve !== undefined && form.totalAgingReserve !== null) {
    return true
  }
  if (form.totalNrvReserve !== undefined && form.totalNrvReserve !== null) {
    return true
  }
  if (form.totalFinalReserve !== undefined && form.totalFinalReserve !== null) {
    return true
  }
  if (form.totalAdjustmentsReserve !== undefined && form.totalAdjustmentsReserve !== null) {
    return true
  }
  if (form.totalBStockReserve !== undefined && form.totalBStockReserve !== null) {
    return true
  }
  if (form.totalCStockReserve !== undefined && form.totalCStockReserve !== null) {
    return true
  }
  if (form.totalReserve !== undefined && form.totalReserve !== null) {
    return true
  }
  if (form.totalCurrentReserve !== undefined && form.totalCurrentReserve !== null) {
    return true
  }
  if (form.totalAddReserveRequired !== undefined && form.totalAddReserveRequired !== null) {
    return true
  }
  if (form.inventoryProvisionStatus !== undefined && form.inventoryProvisionStatus !== null) {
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
  const form = Object.fromEntries(INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    measurementBasis: undefined as number | undefined,
    provisionScope: undefined as number | undefined,
    totalExtendedCost: undefined as number | undefined,
    totalAgingReserve: undefined as number | undefined,
    totalNrvReserve: undefined as number | undefined,
    totalFinalReserve: undefined as number | undefined,
    totalAdjustmentsReserve: undefined as number | undefined,
    totalBStockReserve: undefined as number | undefined,
    totalCStockReserve: undefined as number | undefined,
    totalReserve: undefined as number | undefined,
    totalCurrentReserve: undefined as number | undefined,
    totalAddReserveRequired: undefined as number | undefined,
    inventoryProvisionStatus: undefined as number | undefined,
    approvalStatus: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  INVENTORYPROVISIONHEADER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'inventoryProvisionHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；provisionDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 provisionDateStart / provisionDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'provisionDateStart', 'provisionDateEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideInventoryProvisionHeaderMasterContext(listPeriodRange)
const inventoryProvisionLinePanelRef = ref<InstanceType<typeof InventoryProvisionLinePanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {InventoryProvisionHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<InventoryProvisionHeaderQuery>): InventoryProvisionHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: InventoryProvisionHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof InventoryProvisionHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of INVENTORYPROVISIONHEADER_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.measurementBasis !== undefined && form.measurementBasis !== null) {
    query.measurementBasis = form.measurementBasis
  }
  if (form.provisionScope !== undefined && form.provisionScope !== null) {
    query.provisionScope = form.provisionScope
  }
  if (form.totalExtendedCost !== undefined && form.totalExtendedCost !== null) {
    query.totalExtendedCost = form.totalExtendedCost
  }
  if (form.totalAgingReserve !== undefined && form.totalAgingReserve !== null) {
    query.totalAgingReserve = form.totalAgingReserve
  }
  if (form.totalNrvReserve !== undefined && form.totalNrvReserve !== null) {
    query.totalNrvReserve = form.totalNrvReserve
  }
  if (form.totalFinalReserve !== undefined && form.totalFinalReserve !== null) {
    query.totalFinalReserve = form.totalFinalReserve
  }
  if (form.totalAdjustmentsReserve !== undefined && form.totalAdjustmentsReserve !== null) {
    query.totalAdjustmentsReserve = form.totalAdjustmentsReserve
  }
  if (form.totalBStockReserve !== undefined && form.totalBStockReserve !== null) {
    query.totalBStockReserve = form.totalBStockReserve
  }
  if (form.totalCStockReserve !== undefined && form.totalCStockReserve !== null) {
    query.totalCStockReserve = form.totalCStockReserve
  }
  if (form.totalReserve !== undefined && form.totalReserve !== null) {
    query.totalReserve = form.totalReserve
  }
  if (form.totalCurrentReserve !== undefined && form.totalCurrentReserve !== null) {
    query.totalCurrentReserve = form.totalCurrentReserve
  }
  if (form.totalAddReserveRequired !== undefined && form.totalAddReserveRequired !== null) {
    query.totalAddReserveRequired = form.totalAddReserveRequired
  }
  if (form.inventoryProvisionStatus !== undefined && form.inventoryProvisionStatus !== null) {
    query.inventoryProvisionStatus = form.inventoryProvisionStatus
  }
  if (form.approvalStatus !== undefined && form.approvalStatus !== null) {
    query.approvalStatus = form.approvalStatus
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
function syncMasterSelection(record: InventoryProvisionHeaderRowRecord | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getInventoryProvisionHeaderId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<InventoryProvisionHeaderRowRecord>(record)
  const key = getInventoryProvisionHeaderId(row)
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
async function loadInventoryProvisionHeaderDetail(record: InventoryProvisionHeaderRowRecord): Promise<InventoryProvisionHeader | null> {
  const id = getInventoryProvisionHeaderId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getInventoryProvisionHeaderById(id)
    const index = dataSource.value.findIndex((row) => getInventoryProvisionHeaderId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as InventoryProvisionHeader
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
    dataIndex: 'inventoryProvisionHeaderId',
    key: 'inventoryProvisionHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'inventoryProvisionHeaderId') ?? ''
  },
  {
    title: pi.label('inventoryProvisionCode'),
    dataIndex: 'inventoryProvisionCode',
    key: 'inventoryProvisionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'inventoryProvisionCode') ?? ''
  },
  {
    title: pi.label('inventoryProvisionTitle'),
    dataIndex: 'inventoryProvisionTitle',
    key: 'inventoryProvisionTitle',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'inventoryProvisionTitle') ?? ''
  },
  {
    title: pi.label('periodCode'),
    dataIndex: 'periodCode',
    key: 'periodCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'periodCode') ?? ''
  },
  {
    title: pi.label('provisionDate'),
    dataIndex: 'provisionDate',
    key: 'provisionDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'provisionDate') ?? ''
  },
  {
    title: pi.label('measurementBasis'),
    dataIndex: 'measurementBasis',
    key: 'measurementBasis',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('provisionScope'),
    dataIndex: 'provisionScope',
    key: 'provisionScope',
    width: 120,
    resizable: true,
    ellipsis: true,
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
    title: pi.label('totalExtendedCost'),
    dataIndex: 'totalExtendedCost',
    key: 'totalExtendedCost',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalExtendedCost') ?? ''
  },
  {
    title: pi.label('totalAgingReserve'),
    dataIndex: 'totalAgingReserve',
    key: 'totalAgingReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalAgingReserve') ?? ''
  },
  {
    title: pi.label('totalNrvReserve'),
    dataIndex: 'totalNrvReserve',
    key: 'totalNrvReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalNrvReserve') ?? ''
  },
  {
    title: pi.label('totalFinalReserve'),
    dataIndex: 'totalFinalReserve',
    key: 'totalFinalReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalFinalReserve') ?? ''
  },
  {
    title: pi.label('totalAdjustmentsReserve'),
    dataIndex: 'totalAdjustmentsReserve',
    key: 'totalAdjustmentsReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalAdjustmentsReserve') ?? ''
  },
  {
    title: pi.label('totalBStockReserve'),
    dataIndex: 'totalBStockReserve',
    key: 'totalBStockReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalBStockReserve') ?? ''
  },
  {
    title: pi.label('totalCStockReserve'),
    dataIndex: 'totalCStockReserve',
    key: 'totalCStockReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalCStockReserve') ?? ''
  },
  {
    title: pi.label('totalReserve'),
    dataIndex: 'totalReserve',
    key: 'totalReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalReserve') ?? ''
  },
  {
    title: pi.label('totalCurrentReserve'),
    dataIndex: 'totalCurrentReserve',
    key: 'totalCurrentReserve',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalCurrentReserve') ?? ''
  },
  {
    title: pi.label('totalAddReserveRequired'),
    dataIndex: 'totalAddReserveRequired',
    key: 'totalAddReserveRequired',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getInventoryProvisionHeaderField(record, 'totalAddReserveRequired') ?? ''
  },
  {
    title: pi.label('inventoryProvisionStatus'),
    dataIndex: 'inventoryProvisionStatus',
    key: 'inventoryProvisionStatus',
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
        permission: 'accounting:financial:inventory:provision:update',
        onClick: (record: InventoryProvisionHeaderRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:inventory:provision:delete',
        onClick: (record: InventoryProvisionHeaderRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getInventoryProvisionHeaderId = (record: InventoryProvisionHeaderRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getInventoryProvisionHeaderField = (record: Record<string, unknown>, field: string): unknown => record?.[field]
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getInventoryProvisionHeaderDictValue = (
  record: InventoryProvisionHeaderRowRecord,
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
  onChange: (keys: (string | number)[], rows: InventoryProvisionHeaderRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: InventoryProvisionHeaderRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (selecmedRow.value && getInventoryProvisionHeaderId(selecmedRow.value) === getInventoryProvisionHeaderId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: InventoryProvisionHeaderRowRecord[]) => {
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
    const res = await getInventoryProvisionHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[InventoryProvisionHeader] 加载数据失败', { error })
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
  inventoryProvisionCode: '',
  inventoryProvisionTitle: '',
  periodCode: '',
  provisionDateStart: '',
  provisionDateEnd: '',
  measurementBasis: undefined as number | undefined,
  provisionScope: undefined as number | undefined,
  currencyCode: '',
  totalExtendedCost: undefined as number | undefined,
  totalAgingReserve: undefined as number | undefined,
  totalNrvReserve: undefined as number | undefined,
  totalFinalReserve: undefined as number | undefined,
  totalAdjustmentsReserve: undefined as number | undefined,
  totalBStockReserve: undefined as number | undefined,
  totalCStockReserve: undefined as number | undefined,
  totalReserve: undefined as number | undefined,
  totalCurrentReserve: undefined as number | undefined,
  totalAddReserveRequired: undefined as number | undefined,
  inventoryProvisionStatus: undefined as number | undefined,
  approvalStatus: undefined as number | undefined,
  initiatorId: '',
  initiatedAtStart: '',
  initiatedAtEnd: '',
  approvedBy: '',
  approvedAtStart: '',
  approvedAtEnd: '',
  flowInstanceId: '',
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
async function handleEdit(record: InventoryProvisionHeaderRowRecord) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await loadInventoryProvisionHeaderDetail(record)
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
      await updateInventoryProvisionHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createInventoryProvisionHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  inventoryProvisionLinePanelRef.value?.reload?.()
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
  const res = await getInventoryProvisionHeaderTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importInventoryProvisionHeader(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()

      if (selecmedMasterKey.value) {
    inventoryProvisionLinePanelRef.value?.reload?.()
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
    const exportMeta = await exportInventoryProvisionHeader(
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
    logger.error('[InventoryProvisionHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: InventoryProvisionHeaderRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteInventoryProvisionHeaderById(id)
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
      await deleteInventoryProvisionHeaderBatch(ids)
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
  inventoryProvisionCode: '',
  inventoryProvisionTitle: '',
  periodCode: '',
  provisionDateStart: '',
  provisionDateEnd: '',
  measurementBasis: undefined as number | undefined,
  provisionScope: undefined as number | undefined,
  currencyCode: '',
  totalExtendedCost: undefined as number | undefined,
  totalAgingReserve: undefined as number | undefined,
  totalNrvReserve: undefined as number | undefined,
  totalFinalReserve: undefined as number | undefined,
  totalAdjustmentsReserve: undefined as number | undefined,
  totalBStockReserve: undefined as number | undefined,
  totalCStockReserve: undefined as number | undefined,
  totalReserve: undefined as number | undefined,
  totalCurrentReserve: undefined as number | undefined,
  totalAddReserveRequired: undefined as number | undefined,
  inventoryProvisionStatus: undefined as number | undefined,
  approvalStatus: undefined as number | undefined,
  initiatorId: '',
  initiatedAtStart: '',
  initiatedAtEnd: '',
  approvedBy: '',
  approvedAtStart: '',
  approvedAtEnd: '',
  flowInstanceId: '',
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
