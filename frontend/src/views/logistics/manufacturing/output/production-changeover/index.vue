<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/output/production-changeover -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：生产切换记录实体管理页面，含查询、增删改，由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成 -->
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
          v-model:value="prodPeriodRange"
          picker="month"
          format="YYYY-MM"
          value-format="YYYY-MM"
          :placeholder="[t(PROD_PERIOD_I18N_KEY), t(PROD_PERIOD_I18N_KEY)]"
          :disabled-date="prodPeriodLimit.disabledDate"
          @calendar-change="prodPeriodLimit.onCalendarChange"
          @open-change="prodPeriodLimit.onOpenChange"
        />
      </template>
    </TaktQueryBar>

    <!-- 工具栏 -->
    <TaktToolsBar
      create-permission="logistics:manufacturing:output:production:changeover:create"
      update-permission="logistics:manufacturing:output:production:changeover:update"
      delete-permission="logistics:manufacturing:output:production:changeover:delete"
      import-permission="logistics:manufacturing:output:production:changeover:import"
      export-permission="logistics:manufacturing:output:production:changeover:export"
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
      :id-column-key="'productionChangeoverId'"
      table-mode="single"
      :data-source="dataSource"
      :loading="loading"
      :stripe="true"
      :row-key="getProductionChangeoverId"
      :row-selection="rowSelection"
      :custom-row="onClickRow"

      @change="handleTableChange"
      @resize-column="handleResizeColumn"
    >
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'prodCategory'">
          <TaktDictTag
            :value="getProductionChangeoverDictValue(record, 'prodCategory')"
            dict-type="logistics_manufacturing_prod_category"
          />
        </template>
        <template v-else-if="column.key === 'changeoverCategory'">
          <TaktDictTag
            :value="getProductionChangeoverDictValue(record, 'changeoverCategory')"
            dict-type="logistics_manufacturing_changeover_category"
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
      <ProductionChangeoverForm
        :key="formData?.productionChangeoverId ?? 'create'"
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
      :storage-key="'takt-query-fields-logistics-manufacturing-output-production-changeover'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('prodCategory')">
      <a-form-item :label="pi.queryLabel('prodCategory')">
        <TaktSelect
          v-model:value="advancedQueryForm.prodCategory"
          dict-type="logistics_manufacturing_prod_category"
          :placeholder="pi.queryPh('prodCategory', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('changeoverCategory')">
      <a-form-item :label="pi.queryLabel('changeoverCategory')">
        <TaktSelect
          v-model:value="advancedQueryForm.changeoverCategory"
          dict-type="logistics_manufacturing_changeover_category"
          :placeholder="pi.queryPh('changeoverCategory', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('prodDateStart')">
      <a-form-item :label="pi.queryLabel('prodDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.prodDateStart"
          :placeholder="pi.queryPh('prodDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('prodDateEnd')">
      <a-form-item :label="pi.queryLabel('prodDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.prodDateEnd"
          :placeholder="pi.queryPh('prodDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('TeamCode')">
      <a-form-item :label="pi.queryLabel('TeamCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.TeamCode"
          :api-url="queryPcbaTeamOptions ? undefined : 'TaktProductionTeams/options'"
          :api-params="queryTeamOptionsParams"
          :options="queryPcbaTeamOptions"
          :placeholder="pi.queryPh('TeamCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('currentProdOrderCode')">
      <a-form-item :label="pi.queryLabel('currentProdOrderCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.currentProdOrderCode"
          api-url="TaktProductionOrders/options"
          :placeholder="pi.queryPh('currentProdOrderCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('currentModelCode')">
      <a-form-item :label="pi.queryLabel('currentModelCode')">
        <a-input
          v-model:value="advancedQueryForm.currentModelCode"
          :placeholder="pi.queryPh('currentModelCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('changeoverProdOrderCode')">
      <a-form-item :label="pi.queryLabel('changeoverProdOrderCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.changeoverProdOrderCode"
          api-url="TaktProductionOrders/options"
          :placeholder="pi.queryPh('changeoverProdOrderCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('changeoverModelCode')">
      <a-form-item :label="pi.queryLabel('changeoverModelCode')">
        <a-input
          v-model:value="advancedQueryForm.changeoverModelCode"
          :placeholder="pi.queryPh('changeoverModelCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('changeoverCount')">
      <a-form-item :label="pi.queryLabel('changeoverCount')">
        <a-input-number
          v-model:value="advancedQueryForm.changeoverCount"
          :placeholder="pi.queryPh('changeoverCount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('changeoverTime')">
      <a-form-item :label="pi.queryLabel('changeoverTime')">
        <a-input-number
          v-model:value="advancedQueryForm.changeoverTime"
          :placeholder="pi.queryPh('changeoverTime', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('instrumentSetupTime')">
      <a-form-item :label="pi.queryLabel('instrumentSetupTime')">
        <a-input-number
          v-model:value="advancedQueryForm.instrumentSetupTime"
          :placeholder="pi.queryPh('instrumentSetupTime', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalChangeoverTime')">
      <a-form-item :label="pi.queryLabel('totalChangeoverTime')">
        <a-input-number
          v-model:value="advancedQueryForm.totalChangeoverTime"
          :placeholder="pi.queryPh('totalChangeoverTime', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('readSopTime')">
      <a-form-item :label="pi.queryLabel('readSopTime')">
        <a-input-number
          v-model:value="advancedQueryForm.readSopTime"
          :placeholder="pi.queryPh('readSopTime', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('learningTime')">
      <a-form-item :label="pi.queryLabel('learningTime')">
        <a-input-number
          v-model:value="advancedQueryForm.learningTime"
          :placeholder="pi.queryPh('learningTime', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('personCount')">
      <a-form-item :label="pi.queryLabel('personCount')">
        <a-input-number
          v-model:value="advancedQueryForm.personCount"
          :placeholder="pi.queryPh('personCount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalLearningTime')">
      <a-form-item :label="pi.queryLabel('totalLearningTime')">
        <a-input-number
          v-model:value="advancedQueryForm.totalLearningTime"
          :placeholder="pi.queryPh('totalLearningTime', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('totalSopTime')">
      <a-form-item :label="pi.queryLabel('totalSopTime')">
        <a-input-number
          v-model:value="advancedQueryForm.totalSopTime"
          :placeholder="pi.queryPh('totalSopTime', 'required')"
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
        :entity-i18n-key="PRODUCTIONCHANGEOVER_SELF_I18N_KEY"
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
      :id-column-key="'productionChangeoverId'"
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
 * 生产切换记录实体管理页 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/output/production-changeover
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { PROD_PERIOD_I18N_KEY, useProdPeriodQuery } from '@/views/logistics/manufacturing/composables/useProdPeriodQuery'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import ProductionChangeoverForm from './components/ProductionChangeoverForm.vue'
import { getProductionChangeoverList, getProductionChangeoverById, createProductionChangeover, updateProductionChangeover, deleteProductionChangeoverById, deleteProductionChangeoverBatch, getProductionChangeoverTemplate, importProductionChangeover, exportProductionChangeover } from '@/api/logistics/manufacturing/output/productionChangeover.api'
import type { ProductionChangeover, ProductionChangeoverQuery } from '@/types/logistics/manufacturing/output/productionChangeover.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'
import {
  getOutputProdDateYmdFromRecord,
  isOutputProdDateLocked,
} from '../composables/taktOutputProdDateEditLock'
import { useOutputProdDateI18n } from '../composables/useOutputProdDateI18n'

import {
  teamCategoryForChangeover,
  useProductionChangeoverI18n,
  PRODUCTIONCHANGEOVER_LIST_FIELDS,
  PRODUCTIONCHANGEOVER_QUERY_STRING_FIELDS,
  PRODUCTIONCHANGEOVER_QUERY_FIELDS,
  PRODUCTIONCHANGEOVER_SELF_I18N_KEY,
} from './composables/useProductionChangeoverI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useProductionChangeoverI18n()
const prodDateI18n = useOutputProdDateI18n()
/** 表格行类型（TaktSingleTable slot record 与 dataSource 行兼容） */
type ProductionChangeoverRowRecord = ProductionChangeover | Record<string, unknown>
/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktProductionChangeover')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 生产期间：默认当前月，查询栏在关键字之前 */
const {
  range: prodPeriodRange,
  limit: prodPeriodLimit,
  reset: resetProdPeriod,
  hasPeriod: hasProdPeriod,
  applyToQuery: applyProdPeriodToQuery,
} = useProdPeriodQuery()
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<ProductionChangeover[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<ProductionChangeoverRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<ProductionChangeoverRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<ProductionChangeover> | null>(null)
/** 表单提交 loading */
const formLoading = ref(false)
/** 内嵌表单组件 ref（validate / getValues / resetFields） */
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

/** 高级查询抽屉是否打开 */
const advancedQueryVisible = ref(false)
/**
 * 创建空的高级查询表单
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(PRODUCTIONCHANGEOVER_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof PRODUCTIONCHANGEOVER_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    changeoverCount: undefined as number | undefined,
    changeoverTime: undefined as number | undefined,
    instrumentSetupTime: undefined as number | undefined,
    totalChangeoverTime: undefined as number | undefined,
    readSopTime: undefined as number | undefined,
    learningTime: undefined as number | undefined,
    personCount: undefined as number | undefined,
    totalLearningTime: undefined as number | undefined,
    totalSopTime: undefined as number | undefined,
  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 查询抽屉：已选切换类别时只列对应班组；未选时不带分类，仍可查全部 */
const queryTeamOptionsParams = computed(() => {
  const teamCategory = teamCategoryForChangeover(advancedQueryForm.value.changeoverCategory)
  return teamCategory ? { teamCategory } : undefined
})
/** 切换查询班组与录入列一致：组立 1班/8班/加工班，PCBA 为 SMT/AI/MI/RWC */
const queryPcbaTeamOptions = computed(() => {
  const category = teamCategoryForChangeover(advancedQueryForm.value.changeoverCategory)
  if (category === 'P') {
    return ['SMT', 'AI', 'MI', 'RWC'].map((code) => ({ label: code, value: code }))
  }
  if (category === 'A') {
    return [
      { label: '1班', value: '1' },
      { label: '8班', value: '8' },
      { label: '加工班', value: 'SUB' },
    ]
  }
  return undefined
})

/** 查询条件中切换类别变化后清空班组 */
watch(
  () => teamCategoryForChangeover(advancedQueryForm.value.changeoverCategory),
  (next, prev) => {
    if (prev && next !== prev) {
      advancedQueryForm.value.TeamCode = ''
    }
  },
)
/**
 * 是否存在任一业务查询条件（分页除外）；无参时不请求列表/导出
 * @returns {boolean}
 */
function hasAnyListQueryFilter(): boolean {
  if (hasProdPeriod()) {
    return true
  }
  const kw = (queryKeyword.value ?? '').trim()
  if (kw.length > 0) {
    return true
  }
  const form = advancedQueryForm.value
  for (const key of PRODUCTIONCHANGEOVER_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.changeoverCount !== undefined && form.changeoverCount !== null) {
    return true
  }
  if (form.changeoverTime !== undefined && form.changeoverTime !== null) {
    return true
  }
  if (form.instrumentSetupTime !== undefined && form.instrumentSetupTime !== null) {
    return true
  }
  if (form.totalChangeoverTime !== undefined && form.totalChangeoverTime !== null) {
    return true
  }
  if (form.readSopTime !== undefined && form.readSopTime !== null) {
    return true
  }
  if (form.learningTime !== undefined && form.learningTime !== null) {
    return true
  }
  if (form.personCount !== undefined && form.personCount !== null) {
    return true
  }
  if (form.totalLearningTime !== undefined && form.totalLearningTime !== null) {
    return true
  }
  if (form.totalSopTime !== undefined && form.totalSopTime !== null) {
    return true
  }
  return false
}
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  PRODUCTIONCHANGEOVER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'productionChangeoverId'
/** 工具栏「编辑」是否禁用（须恰好选中一行且生产日期未锁定） */
const updateDisabled = computed(() => {
  if (selecmedRows.value.length !== 1) {
    return true
  }
  return isProductionChangeoverRowProdDateLocked(selecmedRows.value[0])
})
/** 工具栏「删除」是否禁用（未选中或含已锁定生产日期行） */
const deleteDisabled = computed(() => {
  if (selecmedRows.value.length === 0) {
    return true
  }
  return selecmedRows.value.some((row) => isProductionChangeoverRowProdDateLocked(row))
})

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {ProductionChangeoverQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<ProductionChangeoverQuery>): ProductionChangeoverQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: ProductionChangeoverQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof ProductionChangeoverQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of PRODUCTIONCHANGEOVER_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.changeoverCount !== undefined && form.changeoverCount !== null) {
    query.changeoverCount = form.changeoverCount
  }
  if (form.changeoverTime !== undefined && form.changeoverTime !== null) {
    query.changeoverTime = form.changeoverTime
  }
  if (form.instrumentSetupTime !== undefined && form.instrumentSetupTime !== null) {
    query.instrumentSetupTime = form.instrumentSetupTime
  }
  if (form.totalChangeoverTime !== undefined && form.totalChangeoverTime !== null) {
    query.totalChangeoverTime = form.totalChangeoverTime
  }
  if (form.readSopTime !== undefined && form.readSopTime !== null) {
    query.readSopTime = form.readSopTime
  }
  if (form.learningTime !== undefined && form.learningTime !== null) {
    query.learningTime = form.learningTime
  }
  if (form.personCount !== undefined && form.personCount !== null) {
    query.personCount = form.personCount
  }
  if (form.totalLearningTime !== undefined && form.totalLearningTime !== null) {
    query.totalLearningTime = form.totalLearningTime
  }
  if (form.totalSopTime !== undefined && form.totalSopTime !== null) {
    query.totalSopTime = form.totalSopTime
  }
  applyProdPeriodToQuery(query)
  return query
}
/** 页面挂载：租户上下文就绪后加载分页配置，再拉列表 */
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
function buildProductionChangeoverListColumn(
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
  buildProductionChangeoverListColumn('productionChangeoverId', t('common.page.entity.id'), { width: 80, fixed: 'left' }),
  ...PRODUCTIONCHANGEOVER_LIST_FIELDS.map((key) => buildProductionChangeoverListColumn(key, pi.label(key))),
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:manufacturing:output:production:changeover:update',
        disabled: (record: ProductionChangeoverRowRecord) => isProductionChangeoverRowProdDateLocked(record),
        onClick: (record: ProductionChangeoverRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:manufacturing:output:production:changeover:delete',
        disabled: (record: ProductionChangeoverRowRecord) => isProductionChangeoverRowProdDateLocked(record),
        onClick: (record: ProductionChangeoverRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getProductionChangeoverId = (record: ProductionChangeoverRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getProductionChangeoverDictValue = (
  record: ProductionChangeoverRowRecord,
  field: string,
): string | number | undefined => {
  const value = readRecordField(record, field)
  if (value === null || value === undefined) return undefined
  if (typeof value === 'string' || typeof value === 'number') return value
  return String(value)
}

/**
 * 主表行生产日期是否已锁定
 * @param record 主表行
 */
function isProductionChangeoverRowProdDateLocked(record: ProductionChangeoverRowRecord | null | undefined): boolean {
  if (!record) {
    return false
  }
  const ymd = getOutputProdDateYmdFromRecord(record as Record<string, unknown>)
  return ymd !== '' && isOutputProdDateLocked(ymd)
}
/**
 * 锁定行操作时提示
 * @param record 主表行
 */
function warnProductionChangeoverProdDateLocked(record: ProductionChangeoverRowRecord): boolean {
  if (!isProductionChangeoverRowProdDateLocked(record)) {
    return false
  }
  const ymd = getOutputProdDateYmdFromRecord(record as Record<string, unknown>)
  message.warning(prodDateI18n.prodDateLockedMessage(ymd))
  return true
}

/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: ProductionChangeoverRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: ProductionChangeoverRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getProductionChangeoverId(selecmedRow.value) === getProductionChangeoverId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: ProductionChangeoverRowRecord[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  }
}))

/** 行点击切换选中（与 rowSelection 联动） */
const onClickRow = (record: ProductionChangeoverRowRecord) => ({
  onClick: () => {
    const key = getProductionChangeoverId(record)
    const index = selecmedRowKeys.value.indexOf(key)
    if (index > -1) {
      selecmedRowKeys.value.splice(index, 1)
    } else {
      selecmedRowKeys.value.push(key)
    }
    selecmedRows.value = dataSource.value.filter((item) => selecmedRowKeys.value.includes(getProductionChangeoverId(item)))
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
    const res = await getProductionChangeoverList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[ProductionChangeover] 加载数据失败', { error })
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
  resetProdPeriod()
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
async function handleEdit(record: ProductionChangeoverRowRecord) {
  if (warnProductionChangeoverProdDateLocked(record)) {
    return
  }
  const id = getProductionChangeoverId(record)
  if (!id) {
    return
  }
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getProductionChangeoverById(id)
    formData.value = detail ?? ({ ...record } as Partial<ProductionChangeover>)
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
      await updateProductionChangeover(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else if (Array.isArray(payload)) {
      for (const item of payload) {
        await createProductionChangeover(adaptGeneratedRecord(item))
      }
      message.success(t('common.feedback.created', { target: pi.self() }))
    } else {
      await createProductionChangeover(adaptGeneratedRecord(payload))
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

/** 关闭新增/编辑弹窗（不提交）。清空留到下次打开新增，避免关闭过程中表单先被重置 */
function handleFormCancel() {
  formVisible.value = false
}
/** 打开导入对话框 */
function handleImport() {
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getProductionChangeoverTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importProductionChangeover(file, sheetName)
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
    const exportMeta = await exportProductionChangeover(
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
    logger.error('[ProductionChangeover] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: ProductionChangeoverRowRecord) {
  if (warnProductionChangeoverProdDateLocked(record)) {
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteProductionChangeoverById(id)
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
  const lockedRow = selecmedRows.value.find((row) => isProductionChangeoverRowProdDateLocked(row))
  if (lockedRow) {
    warnProductionChangeoverProdDateLocked(lockedRow)
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: pi.self(), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteProductionChangeoverBatch(ids)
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
