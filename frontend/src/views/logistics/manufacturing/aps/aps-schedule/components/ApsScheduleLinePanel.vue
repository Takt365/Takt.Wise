<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/aps/aps-schedule/components -->
<!-- 文件名称：ApsScheduleLinePanel.vue -->
<!-- 功能描述：APS排程主表主表实体右侧明细 apsScheduleLine 独立 CRUD（按主表选中 apsScheduleHeaderId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="aps-schedule-item-panel flex h-full min-h-0 flex-col overflow-hidden">
    <div class="mb-2 text-sm font-medium text-text">
      {{ t('entity.apsscheduleline._self') }}
    </div>
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleQueryReset"
    />
    <TaktToolsBar
      create-permission="logistics:manufacturing:aps:schedule:create"
      update-permission="logistics:manufacturing:aps:schedule:update"
      delete-permission="logistics:manufacturing:aps:schedule:delete"
      import-permission="logistics:manufacturing:aps:schedule:import"
      export-permission="logistics:manufacturing:aps:schedule:export"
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
    <div class="aps-schedule-item-panel__table-wrap min-h-0 flex-1 overflow-hidden">
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :row-key="getApsScheduleLineId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="apsScheduleLineId"
        :show-pagination="true"
        v-model:current="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        scroll-layout="headerLineLr"
        table-mode="masterDetailDetail"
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
      <ApsScheduleLineForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterApsScheduleHeaderId"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-logistics-manufacturing-scheduling-aps-schedule-aps-schedule-item"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('apsScheduleCode')">
      <a-form-item :label="t('entity.apsscheduleline.apsschedulecode')">
        <a-input
          v-model:value="advancedQueryForm.apsScheduleCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.apsschedulecode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('apsOrderId')">
      <a-form-item :label="t('entity.apsscheduleline.apsorderid')">
        <a-input
          v-model:value="advancedQueryForm.apsOrderId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.apsorderid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('apsOperationId')">
      <a-form-item :label="t('entity.apsscheduleline.apsoperationid')">
        <a-input
          v-model:value="advancedQueryForm.apsOperationId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.apsoperationid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('routingLineId')">
      <a-form-item :label="t('entity.apsscheduleline.routingitemid')">
        <a-input
          v-model:value="advancedQueryForm.routingLineId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.routingitemid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('lineNumber')">
      <a-form-item :label="t('entity.apsscheduleline.linenumber')">
        <a-input-number
          v-model:value="advancedQueryForm.lineNumber"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.linenumber') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('workOrderCode')">
      <a-form-item :label="t('entity.apsscheduleline.workordercode')">
        <a-input
          v-model:value="advancedQueryForm.workOrderCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.workordercode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productCode')">
      <a-form-item :label="t('entity.apsscheduleline.productcode')">
        <a-input
          v-model:value="advancedQueryForm.productCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.productcode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productName')">
      <a-form-item :label="t('entity.apsscheduleline.productname')">
        <a-input
          v-model:value="advancedQueryForm.productName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.productname') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('workCenterCode')">
      <a-form-item :label="t('entity.apsscheduleline.workcentercode')">
        <a-input
          v-model:value="advancedQueryForm.workCenterCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.workcentercode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('workCenterName')">
      <a-form-item :label="t('entity.apsscheduleline.workcentername')">
        <a-input
          v-model:value="advancedQueryForm.workCenterName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.workcentername') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processCode')">
      <a-form-item :label="t('entity.apsscheduleline.processcode')">
        <a-input
          v-model:value="advancedQueryForm.processCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.processcode') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processName')">
      <a-form-item :label="t('entity.apsscheduleline.processname')">
        <a-input
          v-model:value="advancedQueryForm.processName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.processname') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processSequence')">
      <a-form-item :label="t('entity.apsscheduleline.processsequence')">
        <a-input-number
          v-model:value="advancedQueryForm.processSequence"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.processsequence') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processStandardST')">
      <a-form-item :label="t('entity.apsscheduleline.processstandardst')">
        <a-input-number
          v-model:value="advancedQueryForm.processStandardST"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.processstandardst') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processStandardSTUnit')">
      <a-form-item :label="t('entity.apsscheduleline.processstandardstunit')">
        <a-input-number
          v-model:value="advancedQueryForm.processStandardSTUnit"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.processstandardstunit') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('extraMinutes')">
      <a-form-item :label="t('entity.apsscheduleline.extraminutes')">
        <a-input-number
          v-model:value="advancedQueryForm.extraMinutes"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.extraminutes') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('planQuantity')">
      <a-form-item :label="t('entity.apsscheduleline.planquantity')">
        <a-input-number
          v-model:value="advancedQueryForm.planQuantity"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.planquantity') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('planStartTimeStart')">
      <a-form-item :label="t('entity.apsscheduleline.planstarttimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.planStartTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.planstarttimestart') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('planStartTimeEnd')">
      <a-form-item :label="t('entity.apsscheduleline.planstarttimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.planStartTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.planstarttimeend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('planEndTimeStart')">
      <a-form-item :label="t('entity.apsscheduleline.planendtimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.planEndTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.planendtimestart') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('planEndTimeEnd')">
      <a-form-item :label="t('entity.apsscheduleline.planendtimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.planEndTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.planendtimeend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualStartTimeStart')">
      <a-form-item :label="t('entity.apsscheduleline.actualstarttimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualStartTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.actualstarttimestart') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualStartTimeEnd')">
      <a-form-item :label="t('entity.apsscheduleline.actualstarttimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualStartTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.actualstarttimeend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualEndTimeStart')">
      <a-form-item :label="t('entity.apsscheduleline.actualendtimestart')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualEndTimeStart"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.actualendtimestart') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('actualEndTimeEnd')">
      <a-form-item :label="t('entity.apsscheduleline.actualendtimeend')">
        <a-date-picker
          v-model:value="advancedQueryForm.actualEndTimeEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.apsscheduleline.actualendtimeend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processStatus')">
      <a-form-item :label="t('entity.apsscheduleline.processstatus')">
        <a-input-number
          v-model:value="advancedQueryForm.processStatus"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.processstatus') })"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('priority')">
      <a-form-item :label="t('entity.apsscheduleline.priority')">
        <a-input-number
          v-model:value="advancedQueryForm.priority"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.apsscheduleline.priority') })"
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
    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: t('entity.apsscheduleline._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        v-if="importVisible"
        entity-i18n-key="entity.apsscheduleline._self"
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
      id-column-key="apsScheduleLineId"
      action-column-key="action"
      entity-scope="company"
      table-mode="masterDetailDetail"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * APS排程主表子表 apsScheduleLine 右栏面板
 * @module views/logistics/manufacturing/aps/aps-schedule/components
 */
import { message, Modal } from 'ant-design-vue'
import { readTemplateBlob, readErrorMessage } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'
import ApsScheduleLineForm from './ApsScheduleLineForm.vue'
import { useApsScheduleHeaderMasterContext } from '../composables/useApsScheduleHeaderMasterContext'
import {
  getApsScheduleLineList,
  getApsScheduleLineById,
  createApsScheduleLine,
  updateApsScheduleLine,
  deleteApsScheduleLineById,
  deleteApsScheduleLineBatch,
  getApsScheduleLineTemplate,
  importApsScheduleLine,
  exportApsScheduleLine,
} from '@/api/logistics/manufacturing/aps/apsScheduleLine.api'
import type { ApsScheduleLine, ApsScheduleLineQuery } from '@/types/logistics/manufacturing/aps/apsScheduleLine.types'

const { t } = useI18n()
const { selecmedMasterRow } = useApsScheduleHeaderMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktApsScheduleLine')
/** 快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.apsscheduleline._self') }),
)

const loading = ref(false)
const dataSource = ref<ApsScheduleLine[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')
const selecmedRow = ref<ApsScheduleLine | null>(null)
const selecmedRows = ref<ApsScheduleLine[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<ApsScheduleLine>>({})
const formLoading = ref(false)
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

const advancedQueryVisible = ref(false)
const advancedQueryForm = ref({
  apsScheduleCode: '',
  apsOrderId: '',
  apsOperationId: '',
  routingLineId: '',
  lineNumber: undefined as number | undefined,
  workOrderCode: '',
  productCode: '',
  productName: '',
  workCenterCode: '',
  workCenterName: '',
  processCode: '',
  processName: '',
  processSequence: undefined as number | undefined,
  processStandardST: undefined as number | undefined,
  processStandardSTUnit: undefined as number | undefined,
  extraMinutes: undefined as number | undefined,
  planQuantity: undefined as number | undefined,
  planStartTimeStart: '',
  planStartTimeEnd: '',
  planEndTimeStart: '',
  planEndTimeEnd: '',
  actualStartTimeStart: '',
  actualStartTimeEnd: '',
  actualEndTimeStart: '',
  actualEndTimeEnd: '',
  processStatus: undefined as number | undefined,
  priority: undefined as number | undefined,
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() => [
  { key: 'apsScheduleCode', label: t('entity.apsscheduleline.apsschedulecode') },
  { key: 'apsOrderId', label: t('entity.apsscheduleline.apsorderid') },
  { key: 'apsOperationId', label: t('entity.apsscheduleline.apsoperationid') },
  { key: 'routingLineId', label: t('entity.apsscheduleline.routingitemid') },
  { key: 'lineNumber', label: t('entity.apsscheduleline.linenumber') },
  { key: 'workOrderCode', label: t('entity.apsscheduleline.workordercode') },
  { key: 'productCode', label: t('entity.apsscheduleline.productcode') },
  { key: 'productName', label: t('entity.apsscheduleline.productname') },
  { key: 'workCenterCode', label: t('entity.apsscheduleline.workcentercode') },
  { key: 'workCenterName', label: t('entity.apsscheduleline.workcentername') },
  { key: 'processCode', label: t('entity.apsscheduleline.processcode') },
  { key: 'processName', label: t('entity.apsscheduleline.processname') },
  { key: 'processSequence', label: t('entity.apsscheduleline.processsequence') },
  { key: 'processStandardST', label: t('entity.apsscheduleline.processstandardst') },
  { key: 'processStandardSTUnit', label: t('entity.apsscheduleline.processstandardstunit') },
  { key: 'extraMinutes', label: t('entity.apsscheduleline.extraminutes') },
  { key: 'planQuantity', label: t('entity.apsscheduleline.planquantity') },
  { key: 'planStartTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.planstarttime')) },
  { key: 'planStartTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.planstarttime')) },
  { key: 'planEndTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.planendtime')) },
  { key: 'planEndTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.planendtime')) },
  { key: 'actualStartTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.actualstarttime')) },
  { key: 'actualStartTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.actualstarttime')) },
  { key: 'actualEndTimeStart', label: t('common.page.entity.createdatstart').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.actualendtime')) },
  { key: 'actualEndTimeEnd', label: t('common.page.entity.createdatend').replace(t('common.page.entity.createdat'), t('entity.apsscheduleline.actualendtime')) },
  { key: 'processStatus', label: t('entity.apsscheduleline.processstatus') },
  { key: 'priority', label: t('entity.apsscheduleline.priority') },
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
  apsScheduleCode: '',
  apsOrderId: '',
  apsOperationId: '',
  routingLineId: '',
  lineNumber: undefined as number | undefined,
  workOrderCode: '',
  productCode: '',
  productName: '',
  workCenterCode: '',
  workCenterName: '',
  processCode: '',
  processName: '',
  processSequence: undefined as number | undefined,
  processStandardST: undefined as number | undefined,
  processStandardSTUnit: undefined as number | undefined,
  extraMinutes: undefined as number | undefined,
  planQuantity: undefined as number | undefined,
  planStartTimeStart: '',
  planStartTimeEnd: '',
  planEndTimeStart: '',
  planEndTimeEnd: '',
  actualStartTimeStart: '',
  actualStartTimeEnd: '',
  actualEndTimeStart: '',
  actualEndTimeEnd: '',
  processStatus: undefined as number | undefined,
  priority: undefined as number | undefined,
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
  }
}
const columnSettingVisible = ref(false)
/** 表格当前可见列 key（空数组时按 tableMode=masterDetailDetail 默认 id+4 业务列） */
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

const entityIdName = 'apsScheduleLineId'
const hasMasterSelection = computed(() => !!selecmedMasterRow.value?.apsScheduleHeaderId)
const masterApsScheduleHeaderId = computed(() => selecmedMasterRow.value?.apsScheduleHeaderId ?? '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getApsScheduleLineId(record: ApsScheduleLine | Record<string, unknown>): string {
  return String((record as ApsScheduleLine)?.[entityIdName] ?? '')
}

function getApsScheduleLineField(record: ApsScheduleLine | Record<string, unknown>, field: string): unknown {
  return (record as ApsScheduleLine)?.[field as keyof ApsScheduleLine]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'apsScheduleLineId',
    key: 'apsScheduleLineId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'apsScheduleLineId') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.apsschedulecode'),
    dataIndex: 'apsScheduleCode',
    key: 'apsScheduleCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'apsScheduleCode') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.apsorderid'),
    dataIndex: 'apsOrderId',
    key: 'apsOrderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'apsOrderId') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.apsoperationid'),
    dataIndex: 'apsOperationId',
    key: 'apsOperationId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'apsOperationId') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.routingitemid'),
    dataIndex: 'routingLineId',
    key: 'routingLineId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'routingLineId') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.linenumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'lineNumber') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.workordercode'),
    dataIndex: 'workOrderCode',
    key: 'workOrderCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'workOrderCode') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.productcode'),
    dataIndex: 'productCode',
    key: 'productCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'productCode') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.productname'),
    dataIndex: 'productName',
    key: 'productName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'productName') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.workcentercode'),
    dataIndex: 'workCenterCode',
    key: 'workCenterCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'workCenterCode') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.workcentername'),
    dataIndex: 'workCenterName',
    key: 'workCenterName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'workCenterName') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.processcode'),
    dataIndex: 'processCode',
    key: 'processCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'processCode') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.processname'),
    dataIndex: 'processName',
    key: 'processName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'processName') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.processsequence'),
    dataIndex: 'processSequence',
    key: 'processSequence',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'processSequence') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.processstandardst'),
    dataIndex: 'processStandardST',
    key: 'processStandardST',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'processStandardST') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.processstandardstunit'),
    dataIndex: 'processStandardSTUnit',
    key: 'processStandardSTUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'processStandardSTUnit') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.extraminutes'),
    dataIndex: 'extraMinutes',
    key: 'extraMinutes',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'extraMinutes') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.planquantity'),
    dataIndex: 'planQuantity',
    key: 'planQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'planQuantity') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.planstarttime'),
    dataIndex: 'planStartTime',
    key: 'planStartTime',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'planStartTime') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.planendtime'),
    dataIndex: 'planEndTime',
    key: 'planEndTime',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'planEndTime') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.actualstarttime'),
    dataIndex: 'actualStartTime',
    key: 'actualStartTime',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'actualStartTime') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.actualendtime'),
    dataIndex: 'actualEndTime',
    key: 'actualEndTime',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'actualEndTime') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.processstatus'),
    dataIndex: 'processStatus',
    key: 'processStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'processStatus') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.priority'),
    dataIndex: 'priority',
    key: 'priority',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'priority') ?? ''),
  },
  {
    title: t('entity.apsscheduleline.schedule'),
    dataIndex: 'schedule',
    key: 'schedule',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: ApsScheduleLine }) =>
      String(getApsScheduleLineField(record, 'schedule') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:manufacturing:aps:schedule:update',
        onClick: (record: ApsScheduleLine) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:manufacturing:aps:schedule:delete',
        onClick: (record: ApsScheduleLine) => void handleDeleteOne(record),
      }],
  })])

const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: ApsScheduleLine[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: ApsScheduleLine, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getApsScheduleLineId(selecmedRow.value) === getApsScheduleLineId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: ApsScheduleLine[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: ApsScheduleLine) {
  const key = getApsScheduleLineId(record)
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
 * @returns {ApsScheduleLineQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<ApsScheduleLineQuery>): ApsScheduleLineQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: ApsScheduleLineQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    apsScheduleHeaderId: masterApsScheduleHeaderId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof ApsScheduleLineQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  assignTrimmed('apsScheduleCode', form.apsScheduleCode)
  assignTrimmed('apsOrderId', form.apsOrderId)
  assignTrimmed('apsOperationId', form.apsOperationId)
  assignTrimmed('routingLineId', form.routingLineId)
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  assignTrimmed('workOrderCode', form.workOrderCode)
  assignTrimmed('productCode', form.productCode)
  assignTrimmed('productName', form.productName)
  assignTrimmed('workCenterCode', form.workCenterCode)
  assignTrimmed('workCenterName', form.workCenterName)
  assignTrimmed('processCode', form.processCode)
  assignTrimmed('processName', form.processName)
  if (form.processSequence !== undefined && form.processSequence !== null) {
    query.processSequence = form.processSequence
  }
  if (form.processStandardST !== undefined && form.processStandardST !== null) {
    query.processStandardST = form.processStandardST
  }
  if (form.processStandardSTUnit !== undefined && form.processStandardSTUnit !== null) {
    query.processStandardSTUnit = form.processStandardSTUnit
  }
  if (form.extraMinutes !== undefined && form.extraMinutes !== null) {
    query.extraMinutes = form.extraMinutes
  }
  if (form.planQuantity !== undefined && form.planQuantity !== null) {
    query.planQuantity = form.planQuantity
  }
  assignTrimmed('planStartTimeStart', form.planStartTimeStart)
  assignTrimmed('planStartTimeEnd', form.planStartTimeEnd)
  assignTrimmed('planEndTimeStart', form.planEndTimeStart)
  assignTrimmed('planEndTimeEnd', form.planEndTimeEnd)
  assignTrimmed('actualStartTimeStart', form.actualStartTimeStart)
  assignTrimmed('actualStartTimeEnd', form.actualStartTimeEnd)
  assignTrimmed('actualEndTimeStart', form.actualEndTimeStart)
  assignTrimmed('actualEndTimeEnd', form.actualEndTimeEnd)
  if (form.processStatus !== undefined && form.processStatus !== null) {
    query.processStatus = form.processStatus
  }
  if (form.priority !== undefined && form.priority !== null) {
    query.priority = form.priority
  }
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
    const res = await getApsScheduleLineList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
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
watch(masterApsScheduleHeaderId, () => {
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
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.apsscheduleline._self') })
  formData.value = {}
  formVisible.value = true
}

async function handleEdit(record: ApsScheduleLine) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.apsscheduleline._self') })
  formLoading.value = true
  try {
    const detail = await getApsScheduleLineById(getApsScheduleLineId(record))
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
      entity: t('entity.apsscheduleline._self'),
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
    const id = formData.value?.apsScheduleLineId
    if (id) {
      await updateApsScheduleLine(id, payload)
      message.success(t('common.feedback.updated', { target: t('entity.apsscheduleline._self') }))
    } else {
      await createApsScheduleLine(payload)
      message.success(t('common.feedback.created', { target: t('entity.apsscheduleline._self') }))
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

async function handleDeleteOne(record: ApsScheduleLine) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: t('entity.apsscheduleline._self'),
      name: t('common.tip.this.target', { target: t('entity.apsscheduleline._self') }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteApsScheduleLineById(getApsScheduleLineId(record))
      message.success(t('common.feedback.deleted', { target: t('entity.apsscheduleline._self') }))
      await loadData()
    },
  })
}

async function handleDelete() {
  if (!hasMasterSelection.value || selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.delete'),
      entity: t('entity.apsscheduleline._self'),
    }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', {
      entity: t('entity.apsscheduleline._self'),
      count: selecmedRows.value.length,
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = selecmedRows.value.map((r) => getApsScheduleLineId(r)).filter(Boolean)
      await deleteApsScheduleLineBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.apsscheduleline._self') }))
      await loadData()
    },
  })
}

function handleRefresh() {
  void loadData()
}

/** 打开导入对话框 */
function handleImport() {
  if (!hasMasterSelection.value) {
      message.warning(t('common.status.empty'))
      return
    }
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getApsScheduleLineTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importApsScheduleLine(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  void loadData()
  if (result.fail === 0 && result.success > 0) {
    setTimeout(() => { importVisible.value = false }, 2000)
  }
}

/** 关闭导入对话框 */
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
    const exportMeta = await exportApsScheduleLine(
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
    message.success(t('common.feedback.export.success', { target: t('entity.apsscheduleline._self') }))
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: t('entity.apsscheduleline._self') })))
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
