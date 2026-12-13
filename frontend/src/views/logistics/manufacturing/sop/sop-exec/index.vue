<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/sop/sop-exec -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：SOP 工位执行追溯实体管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="logistics-manufacturing-sop-sop-exec">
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
      create-permission="logistics:manufacturing:sop:exec:create"
      update-permission="logistics:manufacturing:sop:exec:update"
      delete-permission="logistics:manufacturing:sop:exec:delete"
      import-permission="logistics:manufacturing:sop:exec:import"
      export-permission="logistics:manufacturing:sop:exec:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-import="true"
      :show-export="true"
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
    <div class="logistics-manufacturing-sop-sop-exec-table-wrap">
      <TaktSingleTable
        :scroll="tableScroll"
        :columns="columns"
        entity-scope="company"
        :visible-column-keys="visibleColumnKeys"
        :id-column-key="'sopExecHeaderId'"
        table-mode="single"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :row-key="getSopExecId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"

      :expanded-row-keys="expandedRowKeys"
      @expand="handleExpand"
        @change="handleTableChange"
        @resize-column="handleResizeColumn"
      >
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'processSegmentType'">
          <TaktDictTag
            :value="getSopExecField(record, 'processSegmentType')"
            dict-type="logistics_manufacturing_process_segment_type"
          />
        </template>
        <template v-else-if="column.key === 'selfCheckResult'">
          <TaktDictTag
            :value="getSopExecField(record, 'selfCheckResult')"
            dict-type="logistics_manufacturing_sop_check_result"
          />
        </template>
        <template v-else-if="column.key === 'execStatus'">
          <TaktDictTag
            :value="getSopExecField(record, 'execStatus')"
            dict-type="logistics_manufacturing_sop_exec_status"
          />
        </template>
      </template>
      <!-- 展开行渲染 -->
      <template #expandedRowRender="{ record }">
        <div class="p-4">
          <div class="mb-2 text-sm font-medium">{{ t('entity.sopexecstep._self') }}</div>
          <a-table
            v-if="hasSopExecStepRows(record)"
            :columns="sopExecStepExpandColumns"
            :data-source="getSopExecStepRows(record)"
            :row-key="(row: SopExecStep, index?: number) => row?.sopExecStepId || String(index ?? 0)"
            :pagination="false"
            size="small"
            bordered
            class="mb-4"
          />
          <a-empty v-else class="mb-4" />
          <div class="mb-2 text-sm font-medium">{{ t('entity.sopexecscan._self') }}</div>
          <a-table
            v-if="hasSopExecScanRows(record)"
            :columns="sopExecScanExpandColumns"
            :data-source="getSopExecScanRows(record)"
            :row-key="(row: SopExecScan, index?: number) => row?.sopExecScanId || String(index ?? 0)"
            :pagination="false"
            size="small"
            bordered
            class="mb-4"
          />
          <a-empty v-else class="mb-4" />
          <div class="mb-2 text-sm font-medium">{{ t('entity.sopexecargument._self') }}</div>
          <a-table
            v-if="hasSopArgumentRows(record)"
            :columns="sopArgumentExpandColumns"
            :data-source="getSopArgumentRows(record)"
            :row-key="(row: SopExecArgument, index?: number) => row?.sopExecArgumentId || String(index ?? 0)"
            :pagination="false"
            size="small"
            bordered
            class="mb-4"
          />
          <a-empty v-else class="mb-4" />
        </div>
      </template>
      </TaktSingleTable>
    </div>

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
      <SopExecForm
        :key="formData?.sopExecHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-logistics-manufacturing-sop-sop-exec'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('productionOrderId')">
      <a-form-item :label="t('entity.sopexecheader.productionorderid')">
        <a-input
          v-model:value="advancedQueryForm.productionOrderId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.productionorderid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('workOrderCode')">
      <a-form-item :label="t('entity.sopexecheader.workorderCode')">
        <a-input
          v-model:value="advancedQueryForm.workOrderCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.workorderCode') })"
          show-count
          :maxlength="50"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('serialNumber')">
      <a-form-item :label="t('entity.sopexecheader.serialnumber')">
        <a-input
          v-model:value="advancedQueryForm.serialNumber"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.serialnumber') })"
          show-count
          :maxlength="100"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialCode')">
      <a-form-item :label="t('entity.sopexecheader.materialcode')">
        <a-input
          v-model:value="advancedQueryForm.materialCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.materialcode') })"
          show-count
          :maxlength="50"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('routingLineId')">
      <a-form-item :label="t('entity.sopexecheader.routingitemid')">
        <a-input
          v-model:value="advancedQueryForm.routingLineId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.routingitemid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('processSegmentType')">
      <a-form-item :label="t('entity.sopexecheader.processsegmenttype')">
        <TaktSelect
          v-model:value="advancedQueryForm.processSegmentType"
          dict-type="logistics_manufacturing_process_segment_type"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.processsegmenttype') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('workstationId')">
      <a-form-item :label="t('entity.sopexecheader.workstationid')">
        <a-input
          v-model:value="advancedQueryForm.workstationId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.workstationid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('employeeHeaderId')">
      <a-form-item :label="t('entity.sopexecheader.employeeid')">
        <a-input
          v-model:value="advancedQueryForm.employeeHeaderId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.employeeid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('sopDocHeaderId')">
      <a-form-item :label="t('entity.sopexecheader.sopid')">
        <a-input
          v-model:value="advancedQueryForm.sopDocHeaderId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.sopid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('sopDocRevisionId')">
      <a-form-item :label="t('entity.sopexecheader.revisionid')">
        <a-input
          v-model:value="advancedQueryForm.sopDocRevisionId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.revisionid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('revision')">
      <a-form-item :label="t('entity.sopexecheader.revision')">
        <a-input
          v-model:value="advancedQueryForm.revision"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.revision') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('startedAtStart')">
      <a-form-item :label="t('entity.sopexecheader.startedatstart')">
        <a-input
          v-model:value="advancedQueryForm.startedAtStart"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.startedatstart') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('startedAtEnd')">
      <a-form-item :label="t('entity.sopexecheader.startedatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.startedAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.startedatend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('endedAtStart')">
      <a-form-item :label="t('entity.sopexecheader.endedatstart')">
        <a-input
          v-model:value="advancedQueryForm.endedAtStart"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.endedatstart') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('endedAtEnd')">
      <a-form-item :label="t('entity.sopexecheader.endedatend')">
        <a-date-picker
          v-model:value="advancedQueryForm.endedAtEnd"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.endedatend') })"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('selfCheckResult')">
      <a-form-item :label="t('entity.sopexecheader.selfcheckresult')">
        <TaktSelect
          v-model:value="advancedQueryForm.selfCheckResult"
          dict-type="logistics_manufacturing_sop_check_result"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.selfcheckresult') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('execStatus')">
      <a-form-item :label="t('entity.sopexecheader.execstatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.execStatus"
          dict-type="logistics_manufacturing_sop_exec_status"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.execstatus') })"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('currentSopDocStepId')">
      <a-form-item :label="t('entity.sopexecheader.currentstepid')">
        <a-input
          v-model:value="advancedQueryForm.currentSopDocStepId"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.currentstepid') })"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cultureCode')">
      <a-form-item :label="t('entity.sopexecheader.culturecode')">
        <a-textarea
          v-model:value="advancedQueryForm.cultureCode"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.sopexecheader.culturecode') })"
          :rows="2"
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
      :title="t('common.dialog.title.import', { entity: t('entity.sopexecheader._self') })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        entity-i18n-key="entity.sopexecheader._self"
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
      :id-column-key="'sopExecHeaderId'"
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
 * SOP 工位执行追溯实体管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/sop/sop-exec
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload, readRecordField, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import SopExecForm from './components/SopExecForm.vue'
import { getSopExecList, getSopExecById, createSopExecHeader, updateSopExecHeader, deleteSopExecById, deleteSopExecBatch, getSopExecTemplate, importSopExecHeader, exportSopExecHeader, updateSopExecStatus } from '@/api/logistics/manufacturing/sop/sopExecHeader.api'
import * as sopExecStepApi from '@/api/logistics/manufacturing/sop/sopExecStep.api'
import * as sopExecScanApi from '@/api/logistics/manufacturing/sop/sopExecScan.api'
import * as sopArgumentApi from '@/api/logistics/manufacturing/sop/sopExecArgument.api'
import type { SopExecStep, SopExecStepQuery } from '@/types/logistics/manufacturing/sop/sopExecStep.types'
import type { SopExecScan, SopExecScanQuery } from '@/types/logistics/manufacturing/sop/sopExecScan.types'
import type { SopExecArgument, SopArgumentQuery } from '@/types/logistics/manufacturing/sop/sopExecArgument.types'
import type { SopExecHeader, SopExecQuery, SopExecCreate, SopExecUpdate } from '@/types/logistics/manufacturing/sop/sopExecHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktSopExecHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktSopExecHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: t('entity.sopexecheader._self') })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<SopExecHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<SopExecHeader | null>(null)
/** 表格多选行 */
const selecmedRows = ref<SopExecHeader[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<SopExecHeader> | null>(null)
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
  productionOrderId: '',
  workOrderCode: '',
  serialNumber: '',
  materialCode: '',
  routingLineId: '',
  processSegmentType: undefined as number | undefined,
  workstationId: '',
  employeeHeaderId: '',
  sopDocHeaderId: '',
  sopDocRevisionId: '',
  revision: '',
  cultureCode: '',
  startedAtStart: '',
  startedAtEnd: '',
  endedAtStart: '',
  endedAtEnd: '',
  selfCheckResult: undefined as number | undefined,
  execStatus: undefined as number | undefined,
  currentSopDocStepId: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
})
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() => [
  { key: 'productionOrderId', label: t('entity.sopexecheader.productionorderid') },
  { key: 'workOrderCode', label: t('entity.sopexecheader.workorderCode') },
  { key: 'serialNumber', label: t('entity.sopexecheader.serialnumber') },
  { key: 'materialCode', label: t('entity.sopexecheader.materialcode') },
  { key: 'routingLineId', label: t('entity.sopexecheader.routingitemid') },
  { key: 'processSegmentType', label: t('entity.sopexecheader.processsegmenttype') },
  { key: 'workstationId', label: t('entity.sopexecheader.workstationid') },
  { key: 'employeeHeaderId', label: t('entity.sopexecheader.employeeid') },
  { key: 'sopDocHeaderId', label: t('entity.sopexecheader.sopid') },
  { key: 'sopDocRevisionId', label: t('entity.sopexecheader.revisionid') },
  { key: 'revision', label: t('entity.sopexecheader.revision') },
  { key: 'cultureCode', label: t('entity.sopexecheader.culturecode') },
  { key: 'startedAtStart', label: t('entity.sopexecheader.startedatstart') },
  { key: 'startedAtEnd', label: t('entity.sopexecheader.startedatend') },
  { key: 'endedAtStart', label: t('entity.sopexecheader.endedatstart') },
  { key: 'endedAtEnd', label: t('entity.sopexecheader.endedatend') },
  { key: 'selfCheckResult', label: t('entity.sopexecheader.selfcheckresult') },
  { key: 'execStatus', label: t('entity.sopexecheader.execstatus') },
  { key: 'currentSopDocStepId', label: t('entity.sopexecheader.currentstepid') },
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
const entityIdName = 'sopExecHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主子表展开行 keys（手风琴，仅一行展开） */
const expandedRowKeys = ref<string[]>([])

/** 表格 scroll.y（服务端分页固定视口高度；scroll.x 由 TaktSingleTable 按列宽累计） */
const tableScroll = { y: 'calc(100vh - 300px)' } as const

/**
 * 构建列表/导出查询参数
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {SopExecQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<SopExecQuery>): SopExecQuery {
  const kw = (queryKeyword.value ?? '').trim()
  const query: SopExecQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...advancedQueryForm.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  return query
}
/** 页面挂载：租户上下文就绪后加载分页配置，再拉列表 */
onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  void dictLineStore.loadAllDictLineAsync()
  loadData()
})

/** 展开行预览：sopExecStep 列 */
const sopExecStepExpandColumns = computed(() => [
  {
    title: t('entity.sopexecstep.execid'),
    dataIndex: 'sopExecHeaderId',
    key: 'sopExecHeaderId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecstep.stepid'),
    dataIndex: 'sopDocStepId',
    key: 'sopDocStepId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecstep.stepno'),
    dataIndex: 'stepNo',
    key: 'stepNo',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecstep.startedat'),
    dataIndex: 'startedAt',
    key: 'startedAt',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecstep.endedat'),
    dataIndex: 'endedAt',
    key: 'endedAt',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecstep.stepresult'),
    dataIndex: 'stepResult',
    key: 'stepResult',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecstep.confirmedby'),
    dataIndex: 'confirmedBy',
    key: 'confirmedBy',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecstep.confirmedat'),
    dataIndex: 'confirmedAt',
    key: 'confirmedAt',
    ellipsis: true,
  }])

/** 展开行预览：sopExecScan 列 */
const sopExecScanExpandColumns = computed(() => [
  {
    title: t('entity.sopexecscan.execid'),
    dataIndex: 'sopExecHeaderId',
    key: 'sopExecHeaderId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecscan.execstepid'),
    dataIndex: 'execStepId',
    key: 'execStepId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecscan.stepid'),
    dataIndex: 'sopDocStepId',
    key: 'sopDocStepId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecscan.scannedbarcode'),
    dataIndex: 'scannedBarcode',
    key: 'scannedBarcode',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecscan.expectedmaterialcode'),
    dataIndex: 'expectedMaterialCode',
    key: 'expectedMaterialCode',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecscan.scanresult'),
    dataIndex: 'scanResult',
    key: 'scanResult',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecscan.matchmessage'),
    dataIndex: 'matchMessage',
    key: 'matchMessage',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecscan.scannedat'),
    dataIndex: 'scannedAt',
    key: 'scannedAt',
    ellipsis: true,
  }])

/** 展开行预览：sopExecArgument 列 */
const sopArgumentExpandColumns = computed(() => [
  {
    title: t('entity.sopexecargument.execid'),
    dataIndex: 'sopExecHeaderId',
    key: 'sopExecHeaderId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecargument.execstepid'),
    dataIndex: 'execStepId',
    key: 'execStepId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecargument.routinglineargumentid'),
    dataIndex: 'routingLineArgumentId',
    key: 'routingLineArgumentId',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecargument.paramcode'),
    dataIndex: 'paramCode',
    key: 'paramCode',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecargument.actualvalue'),
    dataIndex: 'actualValue',
    key: 'actualValue',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecargument.isoutofrange'),
    dataIndex: 'isOutOfRange',
    key: 'isOutOfRange',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecargument.recordedat'),
    dataIndex: 'recordedAt',
    key: 'recordedAt',
    ellipsis: true,
  },
  {
    title: t('entity.sopexecargument.exec'),
    dataIndex: 'exec',
    key: 'exec',
    ellipsis: true,
  }])

/** 读取主表行上的 sopExecStep 子表缓存 */
function getSopExecStepRows(record: SopExecHeader): SopExecStep[] {
  return readUnknownRecordList(readRecordField(record, 'steps'))
}

/** 主表行是否已加载 sopExecStep 子表 */
function hasSopExecStepRows(record: SopExecHeader): boolean {
  return getSopExecStepRows(record).length > 0
}

/** 读取主表行上的 sopExecScan 子表缓存 */
function getSopExecScanRows(record: SopExecHeader): SopExecScan[] {
  return readUnknownRecordList(readRecordField(record, 'scans'))
}

/** 主表行是否已加载 sopExecScan 子表 */
function hasSopExecScanRows(record: SopExecHeader): boolean {
  return getSopExecScanRows(record).length > 0
}

/** 读取主表行上的 sopExecArgument 子表缓存 */
function getSopArgumentRows(record: SopExecHeader): SopExecArgument[] {
  return readUnknownRecordList(readRecordField(record, 'arguments'))
}

/** 主表行是否已加载 sopExecArgument 子表 */
function hasSopArgumentRows(record: SopExecHeader): boolean {
  return getSopArgumentRows(record).length > 0
}

/** 加载主表详情并回填当前页 dataSource */
async function loadSopExecDetail(record: SopExecHeader): Promise<SopExecHeader | null> {
  const id = getSopExecId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getSopExecById(id)
    const index = dataSource.value.findIndex((row) => getSopExecId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as SopExecHeader
    }
    return detail
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    return null
  }
}
/** 懒加载 sopExecStep 子表（SopExecStepQuery + sopExecStepApi，与主表 SopExecQuery 分离） */
async function loadSopExecStepForSopExec(record: SopExecHeader): Promise<SopExecStep[]> {
  const masterId = getSopExecId(record)
  if (!masterId) {
    return []
  }
  try {
    const childQuery: SopExecStepQuery = {
      pageIndex: 1,
      pageSize: 500,
      sopExecHeaderId: masterId,
    }
    const result = await sopExecStepApi.getSopExecStepList(childQuery)
    const rows = result?.data ?? []
    const index = dataSource.value.findIndex((row) => getSopExecId(row) === masterId)
    if (index !== -1) {
      const row = dataSource.value[index]
      dataSource.value[index] = { ...row, steps: rows } as SopExecHeader
    }
    return rows
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    return []
  }
}

/** 懒加载 sopExecScan 子表（SopExecScanQuery + sopExecScanApi，与主表 SopExecQuery 分离） */
async function loadSopExecScanForSopExec(record: SopExecHeader): Promise<SopExecScan[]> {
  const masterId = getSopExecId(record)
  if (!masterId) {
    return []
  }
  try {
    const childQuery: SopExecScanQuery = {
      pageIndex: 1,
      pageSize: 500,
      sopExecHeaderId: masterId,
    }
    const result = await sopExecScanApi.getSopExecScanList(childQuery)
    const rows = result?.data ?? []
    const index = dataSource.value.findIndex((row) => getSopExecId(row) === masterId)
    if (index !== -1) {
      const row = dataSource.value[index]
      dataSource.value[index] = { ...row, scans: rows } as SopExecHeader
    }
    return rows
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    return []
  }
}

/** 懒加载 sopExecArgument 子表（SopArgumentQuery + sopArgumentApi，与主表 SopExecQuery 分离） */
async function loadSopArgumentForSopExec(record: SopExecHeader): Promise<SopExecArgument[]> {
  const masterId = getSopExecId(record)
  if (!masterId) {
    return []
  }
  try {
    const childQuery: SopArgumentQuery = {
      pageIndex: 1,
      pageSize: 500,
      sopExecHeaderId: masterId,
    }
    const result = await sopArgumentApi.getSopArgumentList(childQuery)
    const rows = result?.data ?? []
    const index = dataSource.value.findIndex((row) => getSopExecId(row) === masterId)
    if (index !== -1) {
      const row = dataSource.value[index]
      dataSource.value[index] = { ...row, arguments: rows } as SopExecHeader
    }
    return rows
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    return []
  }
}

/** 展开前确保各子表已懒加载 */
async function ensureSopExecChildrenLoaded(record: SopExecHeader) {
  if (!hasSopExecStepRows(record)) {
    await loadSopExecStepForSopExec(record)
  }
  if (!hasSopExecScanRows(record)) {
    await loadSopExecScanForSopExec(record)
  }
  if (!hasSopArgumentRows(record)) {
    await loadSopArgumentForSopExec(record)
  }
}

/** 主表展开行：手风琴懒加载子表 */
async function handleExpand(expanded: boolean, record: SopExecHeader) {
  const key = getSopExecId(record)
  if (!expanded || !key) {
    expandedRowKeys.value = []
    return
  }
  if (expandedRowKeys.value.length > 0 && expandedRowKeys.value[0] !== key) {
    expandedRowKeys.value = []
  }
  await ensureSopExecChildrenLoaded(record)
  expandedRowKeys.value = [key]
}

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'sopExecHeaderId',
    key: 'sopExecHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'sopExecHeaderId') ?? ''
  },
  {
    title: t('entity.sopexecheader.productionorderid'),
    dataIndex: 'productionOrderId',
    key: 'productionOrderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'productionOrderId') ?? ''
  },
  {
    title: t('entity.sopexecheader.workorderCode'),
    dataIndex: 'workOrderCode',
    key: 'workOrderCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'workOrderCode') ?? ''
  },
  {
    title: t('entity.sopexecheader.serialnumber'),
    dataIndex: 'serialNumber',
    key: 'serialNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'serialNumber') ?? ''
  },
  {
    title: t('entity.sopexecheader.materialcode'),
    dataIndex: 'materialCode',
    key: 'materialCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'materialCode') ?? ''
  },
  {
    title: t('entity.sopexecheader.routingitemid'),
    dataIndex: 'routingLineId',
    key: 'routingLineId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'routingLineId') ?? ''
  },
  {
    title: t('entity.sopexecheader.processsegmenttype'),
    dataIndex: 'processSegmentType',
    key: 'processSegmentType',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.sopexecheader.workstationid'),
    dataIndex: 'workstationId',
    key: 'workstationId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'workstationId') ?? ''
  },
  {
    title: t('entity.sopexecheader.employeeid'),
    dataIndex: 'employeeHeaderId',
    key: 'employeeHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'employeeHeaderId') ?? ''
  },
  {
    title: t('entity.sopexecheader.sopid'),
    dataIndex: 'sopDocHeaderId',
    key: 'sopDocHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'sopDocHeaderId') ?? ''
  },
  {
    title: t('entity.sopexecheader.revisionid'),
    dataIndex: 'sopDocRevisionId',
    key: 'sopDocRevisionId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'sopDocRevisionId') ?? ''
  },
  {
    title: t('entity.sopexecheader.revision'),
    dataIndex: 'revision',
    key: 'revision',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'revision') ?? ''
  },
  {
    title: t('entity.sopexecheader.culturecode'),
    dataIndex: 'cultureCode',
    key: 'cultureCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'cultureCode') ?? ''
  },
  {
    title: t('entity.sopexecheader.startedat'),
    dataIndex: 'startedAt',
    key: 'startedAt',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'startedAt') ?? ''
  },
  {
    title: t('entity.sopexecheader.endedat'),
    dataIndex: 'endedAt',
    key: 'endedAt',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'endedAt') ?? ''
  },
  {
    title: t('entity.sopexecheader.selfcheckresult'),
    dataIndex: 'selfCheckResult',
    key: 'selfCheckResult',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.sopexecheader.execstatus'),
    dataIndex: 'execStatus',
    key: 'execStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: t('entity.sopexecheader.currentstepid'),
    dataIndex: 'currentSopDocStepId',
    key: 'currentSopDocStepId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'currentSopDocStepId') ?? ''
  },
  {
    title: t('entity.sopexecheader.workstation'),
    dataIndex: 'workstation',
    key: 'workstation',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSopExecField(record, 'workstation') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:manufacturing:sop:exec:update',
        onClick: (record: SopExecHeader) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:manufacturing:sop:exec:delete',
        onClick: (record: SopExecHeader) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getSopExecId = (record: Record<string, unknown>): string => readRecordId(record, entityIdName)
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getSopExecField = (record: Record<string, unknown>, field: string): unknown => record?.[field]

/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: SopExecHeader[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: SopExecHeader, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (getSopExecId(selecmedRow.value) === getSopExecId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: SopExecHeader[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  }
}))

/** 行点击切换选中（与 rowSelection 联动） */
const onClickRow = (record: SopExecHeader) => ({
  onClick: () => {
    const key = getSopExecId(record)
    const index = selecmedRowKeys.value.indexOf(key)
    if (index > -1) {
      selecmedRowKeys.value.splice(index, 1)
    } else {
      selecmedRowKeys.value.push(key)
    }
    selecmedRows.value = dataSource.value.filter((item) => selecmedRowKeys.value.includes(getSopExecId(item)))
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
    const res = await getSopExecList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[SopExecHeader] 加载数据失败', { error })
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
  productionOrderId: '',
  workOrderCode: '',
  serialNumber: '',
  materialCode: '',
  routingLineId: '',
  processSegmentType: undefined as number | undefined,
  workstationId: '',
  employeeHeaderId: '',
  sopDocHeaderId: '',
  sopDocRevisionId: '',
  revision: '',
  cultureCode: '',
  startedAtStart: '',
  startedAtEnd: '',
  endedAtStart: '',
  endedAtEnd: '',
  selfCheckResult: undefined as number | undefined,
  execStatus: undefined as number | undefined,
  currentSopDocStepId: '',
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
  formTitle.value = t('common.dialog.title.create', { entity: t('entity.sopexecheader._self') })
  formData.value = null
  formVisible.value = true
  nextTick(() => formRef.value?.resetFields())
}
/** 打开编辑弹窗（主子表：先拉详情含子表） */
async function handleEdit(record: SopExecHeader) {
  formTitle.value = t('common.dialog.title.edit', { entity: t('entity.sopexecheader._self') })
  formLoading.value = true
  try {
    const detail = await loadSopExecDetail(record)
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
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: t('entity.sopexecheader._self') }))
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
      await updateSopExecHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: t('entity.sopexecheader._self') }))
    } else {
      await createSopExecHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: t('entity.sopexecheader._self') }))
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
  const res = await getSopExecTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件 */
async function handleImportFile(file: File, sheetName?: string): Promise<{ success: number; fail: number; errors: string[] }> {
  return await importSopExecHeader(file, sheetName)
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
    const exportMeta = await exportSopExecHeader(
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
    message.success(t('common.feedback.export.success', { target: t('entity.sopexecheader._self') }))
  } catch (error: unknown) {
    logger.error('[SopExecHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: t('entity.sopexecheader._self') })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: SopExecHeader) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: t('entity.sopexecheader._self'), name: t('common.tip.this.target', { target: t('entity.sopexecheader._self') }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteSopExecById(id)
      message.success(t('common.feedback.deleted', { target: t('entity.sopexecheader._self') }))
      loadData()
    }
  })
}
/** 批量删除选中行 */
async function handleDelete() {
  if (selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: t('entity.sopexecheader._self') }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: t('entity.sopexecheader._self'), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteSopExecBatch(ids)
      message.success(t('common.feedback.deleted', { target: t('entity.sopexecheader._self') }))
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
  productionOrderId: '',
  workOrderCode: '',
  serialNumber: '',
  materialCode: '',
  routingLineId: '',
  processSegmentType: undefined as number | undefined,
  workstationId: '',
  employeeHeaderId: '',
  sopDocHeaderId: '',
  sopDocRevisionId: '',
  revision: '',
  cultureCode: '',
  startedAtStart: '',
  startedAtEnd: '',
  endedAtStart: '',
  endedAtEnd: '',
  selfCheckResult: undefined as number | undefined,
  execStatus: undefined as number | undefined,
  currentSopDocStepId: '',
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

<style scoped lang="css">
.logistics-manufacturing-sop-sop-exec {
  padding: 0 4px 0 0;
  display: flex;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.logistics-manufacturing-sop-sop-exec-table-wrap {
  flex: 1;
  min-height: 0;
  min-width: 0;
}
</style>
