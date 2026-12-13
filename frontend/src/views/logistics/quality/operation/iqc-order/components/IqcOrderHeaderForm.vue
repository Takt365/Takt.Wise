<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/quality/operation/iqc-order/components -->
<!-- 文件名称：IqcOrderHeaderForm.vue -->
<!-- 功能描述：IQC进货检验单实体维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form iqc-order-form flex flex-col min-h-0 overflow-visible"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs v-model:active-key="activeTab" class="iqc-order-form-tabs">
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/2)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item :label="pi.label('plantCode')" name="plantCode">
                <TaktSelect
                  v-model:value="formState.plantCode"
                  api-url="TaktPlants/options"
                  :placeholder="pi.ph('plantCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('tenantCode')" name="tenantCode">
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="pi.ph('tenantCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('companyCode')" name="companyCode">
                <TaktSelect
                  v-model:value="formState.companyCode"
                  api-url="TaktCompanies/options"
                  :placeholder="pi.ph('companyCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col v-if="!isEditMode" :span="12">
              <a-form-item :label="t('common.page.form.numberingRule')" name="numberingRuleCode">
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '进货检验', keyword: 'IQC检验单编码' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('iqcOrderCode')" name="iqcOrderCode">
                <a-input
                  v-model:value="formState.iqcOrderCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('sourceCode')" name="sourceCode">
                <TaktSelect
                  v-model:value="formState.sourceCode"
                  api-url="TaktPurchaseOrderHeaders/options"
                  :placeholder="pi.ph('sourceCode')"
                  :disabled="loading"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('supplierCode')" name="supplierCode">
                <TaktSelect
                  v-model:value="formState.supplierCode"
                  api-url="TaktSuppliers/options"
                  :placeholder="pi.ph('supplierCode')"
                  :disabled="loading"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('inspectionDate')" name="inspectionDate">
                <a-date-picker
                  v-model:value="formState.inspectionDate"
                  :placeholder="pi.ph('inspectionDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalPurchaseQuantity')" name="totalPurchaseQuantity">
                <a-input-number
                  v-model:value="formState.totalPurchaseQuantity"
                  disabled
                  :precision="4"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('judgeStatus')" name="judgeStatus">
                <TaktSelect
                  v-model:value="formState.judgeStatus"
                  dict-type="logistics_quality_judge_status"
                  :placeholder="pi.ph('judgeStatus')"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('judgeByEmployeeName')" name="judgeByEmployeeName">
                <a-input
                  v-model:value="formState.judgeByEmployeeName"
                  :placeholder="pi.ph('judgeByEmployeeName')"
                  show-count
                  :maxlength="80"
                  allow-clear
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/2)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item :label="pi.label('totalSampleQuantity')" name="totalSampleQuantity">
                <a-input-number
                  v-model:value="formState.totalSampleQuantity"
                  :placeholder="pi.ph('totalSampleQuantity')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalQualifiedQuantity')" name="totalQualifiedQuantity">
                <a-input-number
                  v-model:value="formState.totalQualifiedQuantity"
                  :placeholder="pi.ph('totalQualifiedQuantity')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalUnqualifiedQuantity')" name="totalUnqualifiedQuantity">
                <a-input-number
                  v-model:value="formState.totalUnqualifiedQuantity"
                  :placeholder="pi.ph('totalUnqualifiedQuantity')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalInspectionReturnQuantity')" name="totalInspectionReturnQuantity">
                <a-input-number
                  v-model:value="formState.totalInspectionReturnQuantity"
                  :placeholder="pi.ph('totalInspectionReturnQuantity')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('judgeDate')" name="judgeDate">
                <a-date-picker
                  v-model:value="formState.judgeDate"
                  :placeholder="pi.ph('judgeDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('judgeDescription')" name="judgeDescription">
                <a-textarea
                  v-model:value="formState.judgeDescription"
                  :placeholder="pi.ph('judgeDescription')"
                  :rows="2"
                  :maxlength="70"
                  show-count
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('cultureCode')" name="cultureCode">
                <TaktSelect
                  v-model:value="formState.cultureCode"
                  dict-type="sys_culture_code"
                  :placeholder="pi.ph('cultureCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item name="extField" class="takt-form-item-ext-field">
                <template #label>
                  <span class="takt-form-ext-field-label">
                    <a-tooltip :title="t('common.page.entity.extfieldhint')" placement="top">
                      <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
                    </a-tooltip>
                    <span>{{ pi.label('extField') }}</span>
                  </span>
                </template>
                <a-textarea
                  v-model:value="formState.extField"
                  :placeholder="t('common.page.form.placeholder.extfield')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('remark')" name="remark">
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="pi.ph('remark')"
                  :rows="2"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
    </TaktFormTabs>
    <!-- 下：子表 items -->
    <TaktEditableTable
      ref="iqcOrderLineTableRef"
      v-model="childIqcOrderLineRows"
      :columns="iqcOrderLineFormColumns"
      :title="iqcOrderLinePi.self()"
      :add-button-entity="iqcOrderLinePi.self()"
      id-field="iqcOrderLineId"
      :default-row="createDefaultIqcOrderLineRow"
      :disabled="loading"
      :enable-vertical-scroll="false"
      section-border
      class="w-full min-w-0"
    >
      <template #cell-materialCode="{ record }">
        <TaktSelect
          v-model:value="record.materialCode"
          api-url="TaktGeneralMaterials/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="iqcOrderLinePi.queryPh('materialCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-standardCode="{ record }">
        <TaktSelect
          v-model:value="record.standardCode"
          api-url="TaktInspectionStandardHeaders/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="iqcOrderLinePi.queryPh('standardCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-samplingSchemeCode="{ record }">
        <TaktSelect
          v-model:value="record.samplingSchemeCode"
          api-url="TaktSamplingSchemes/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="iqcOrderLinePi.queryPh('samplingSchemeCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-isObsolete="{ record }">
        <TaktSelect
          v-model:value="record.isObsolete"
          dict-type="sys_yes_no"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="iqcOrderLinePi.ph('isObsolete')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
  </a-form>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
/**
 * IQC进货检验单实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/quality/operation/iqc-order/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'
import type { Rule } from 'ant-design-vue/es/form'
import { useIqcOrderHeaderI18n } from '../composables/useIqcOrderHeaderI18n'

/** 实体字段 i18n */
const pi = useIqcOrderHeaderI18n()

import type { IqcOrderHeaderCreate } from '@/types/logistics/quality/operation/iqcOrderHeader.types'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文（当前公司 CultureCode 注入源） */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / CultureCode / PlantCode（登录或公司切换注入；只读）
 * @param target 表单数据
 * @param force 为 true 时强制覆盖（新增态或上下文切换）
 */
function applyScopeDefaults(target: Record<string, unknown>, force = false) {
  if (force || !target.tenantCode) {
    target.tenantCode = tenantStore.tenantCode
  }
  if (force || !target.companyCode) {
    target.companyCode = tenantStore.companyCode
  }
  if (force || !target.cultureCode) {
    target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  }
  if (force || !target.plantCode) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) {
      target.plantCode = nextPlant
    }
  }
}
/** 当前表单 Tab */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = [
  'plantCode',
  'cultureCode',
  'numberingRuleCode',
  'iqcOrderCode',
  'sourceCode',
  'supplierCode',
  'inspectionDate',
  'totalPurchaseQuantity',
  'judgeStatus',
  'judgeByEmployeeName',
  'totalSampleQuantity',
  'totalQualifiedQuantity',
  'totalUnqualifiedQuantity',
  'totalInspectionReturnQuantity',
  'judgeDate',
  'judgeDescription',
  'remark',
]
/** 主表字段区高度（每 Tab 不超过 10 项） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { useIqcOrderLineI18n } from '../composables/useIqcOrderLineI18n'

const iqcOrderLinePi = useIqcOrderLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childIqcOrderLineRows = ref<Record<string, unknown>[]>([])
const iqcOrderLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedIqcOrderLineRow(row: Record<string, unknown>): boolean {
  const id = row.iqcOrderLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextIqcOrderLineNumber(): number {
  const rows = iqcOrderLineTableRef.value?.getRows?.() ?? childIqcOrderLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 iqcOrderLine 可编辑列 */
const iqcOrderLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'lineNumber',
    title: iqcOrderLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'materialCode',
    title: iqcOrderLinePi.label('materialCode'),
    width: 140,
  },
  {
    key: 'materialDescription',
    title: iqcOrderLinePi.label('materialDescription'),
    editor: 'textarea',
    rows: 1,
    placeholder: iqcOrderLinePi.ph('materialDescription'),
    width: 180,
  },
  {
    key: 'prodBatch',
    title: iqcOrderLinePi.label('prodBatch'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: iqcOrderLinePi.ph('prodBatch'),
  },
  {
    key: 'purchaseQuantity',
    title: iqcOrderLinePi.label('purchaseQuantity'),
    width: 140,
  },
  {
    key: 'standardCode',
    title: iqcOrderLinePi.label('standardCode'),
    width: 140,
  },
  {
    key: 'samplingSchemeCode',
    title: iqcOrderLinePi.label('samplingSchemeCode'),
    width: 140,
  },
  {
    key: 'inspectionMethod',
    title: iqcOrderLinePi.label('inspectionMethod'),
    width: 140,
  },
  {
    key: 'sampleQuantity',
    title: iqcOrderLinePi.label('sampleQuantity'),
    width: 140,
  },
  {
    key: 'qualifiedQuantity',
    title: iqcOrderLinePi.label('qualifiedQuantity'),
    width: 140,
  },
  {
    key: 'unqualifiedQuantity',
    title: iqcOrderLinePi.label('unqualifiedQuantity'),
    width: 140,
  },
  {
    key: 'inspectionReturnQuantity',
    title: iqcOrderLinePi.label('inspectionReturnQuantity'),
    width: 140,
  },
  {
    key: 'sampleSerialCode',
    title: iqcOrderLinePi.label('sampleSerialCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: iqcOrderLinePi.ph('sampleSerialCode'),
  },
  {
    key: 'inspectionDescription',
    title: iqcOrderLinePi.label('inspectionDescription'),
    editor: 'textarea',
    rows: 1,
    placeholder: iqcOrderLinePi.ph('inspectionDescription'),
    width: 180,
  },
  {
    key: 'inspectorBy',
    title: iqcOrderLinePi.label('inspectorBy'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'inspectionDate',
    title: iqcOrderLinePi.label('inspectionDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'judgeStatus',
    title: iqcOrderLinePi.label('judgeStatus'),
    width: 140,
  },
  {
    key: 'isObsolete',
    title: iqcOrderLinePi.label('isObsolete'),
    width: 140,
  },
  {
    key: 'defectHandlings',
    title: iqcOrderLinePi.label('defectHandlings'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: iqcOrderLinePi.ph('defectHandlings'),
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<IqcOrderHeaderCreate & { iqcOrderHeaderId?: string }> | null | undefined) {
  const rows_iqcOrderHeaderItem = readUnknownRecordList(copyUnknownRecord(val).items)
  childIqcOrderLineRows.value = rows_iqcOrderHeaderItem
}

function createDefaultIqcOrderLineRow(): Record<string, unknown> {
  return {
    lineNumber: allocateNextIqcOrderLineNumber(),
    materialCode: '',
    materialDescription: '',
    prodBatch: '',
    purchaseQuantity: 0,
    standardCode: '',
    samplingSchemeCode: '',
    inspectionMethod: 0,
    sampleQuantity: 0,
    qualifiedQuantity: 0,
    unqualifiedQuantity: 0,
    inspectionReturnQuantity: 0,
    sampleSerialCode: '',
    inspectionDescription: '',
    inspectorBy: '',
    inspectionDate: '',
    judgeStatus: 0,
    isObsolete: 0,
    defectHandlings: '',
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.iqcOrderHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    items: iqcOrderLineTableRef.value?.getRows?.() ?? childIqcOrderLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        iqcOrderHeaderId: masterId,
      }
      if (isUpdate && isPersistedIqcOrderLineRow(row)) {
        normalized.iqcOrderLineId = row.iqcOrderLineId
      } else {
        delete normalized.iqcOrderLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<IqcOrderHeaderCreate & { iqcOrderHeaderId?: string }> | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
})

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, unknown>>({})
/** 表单字段默认值：IQC 检验单编码规则 LG-QLT-IQC-ORD（前缀 24 + 8 位） */
function applyFormDefaults(target: Record<string, unknown>) {
  target.numberingRuleCode = 'LG-QLT-IQC-ORD'
  if (target.sourceCode == null) target.sourceCode = ''
  if (target.supplierCode == null) target.supplierCode = ''
  if (target.inspectionDate == null) target.inspectionDate = ''
  if (target.totalPurchaseQuantity == null) target.totalPurchaseQuantity = 0
  if (target.totalSampleQuantity == null) target.totalSampleQuantity = 0
  if (target.totalQualifiedQuantity == null) target.totalQualifiedQuantity = 0
  if (target.totalUnqualifiedQuantity == null) target.totalUnqualifiedQuantity = 0
  if (target.totalInspectionReturnQuantity == null) target.totalInspectionReturnQuantity = 0
  if (target.judgeByEmployeeName == null) target.judgeByEmployeeName = ''
  if (target.judgeDate == null) target.judgeDate = ''
  if (target.judgeDescription == null) target.judgeDescription = ''
  if (target.judgeStatus == null) target.judgeStatus = 0
  if (target.remark == null) target.remark = ''
}

/** 是否编辑态 */
const isEditMode = computed(() => !!props.formData?.iqcOrderHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'iqcOrderCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 iqcOrderHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.iqcOrderHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.items
      Object.assign(formState, next)
    syncChildRowsFromFormData(val)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState, true)
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.iqcOrderHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  iqcOrderCode: [
    {
      required: true,
      message: t('common.page.form.numberingCodePreview'),
      trigger: 'change',
    },
  ],
  sourceCode: [
    {
      required: true,
      message: pi.ph('sourceCode'),
      trigger: 'change',
    },
  ],
  supplierCode: [
    {
      required: true,
      message: pi.ph('supplierCode'),
      trigger: 'change',
    },
  ],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await iqcOrderLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('sortOrder' in payload) delete payload.sortOrder

  if (props.formData?.iqcOrderHeaderId) {
    payload.iqcOrderHeaderId = props.formData.iqcOrderHeaderId
  }
  return payload
}

/** 重置表单与子表行（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.iqcOrderHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childIqcOrderLineRows.value = []
  iqcOrderLineTableRef.value?.resetRows?.()
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

