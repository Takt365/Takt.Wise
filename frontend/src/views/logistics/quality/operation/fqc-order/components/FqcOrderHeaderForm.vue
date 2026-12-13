<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/quality/operation/fqc-order/components -->
<!-- 文件名称：FqcOrderHeaderForm.vue -->
<!-- 功能描述：FQC出货检验单实体维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form fqc-order-form flex flex-col min-h-0 overflow-visible"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs v-model:active-key="activeTab" class="fqc-order-form-tabs">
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
                  :api-params="{ documentType: '入库检验', keyword: 'FQC检验单编码' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('fqcOrderCode')" name="fqcOrderCode">
                <a-input
                  v-model:value="formState.fqcOrderCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('sourceCode')" name="sourceCode">
                <TaktSelect
                  v-model:value="formState.sourceCode"
                  api-url="TaktSalesOrderHeaders/options"
                  :placeholder="pi.ph('sourceCode')"
                  :disabled="loading"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('customerCode')" name="customerCode">
                <TaktSelect
                  v-model:value="formState.customerCode"
                  api-url="TaktCustomers/options"
                  :placeholder="pi.ph('customerCode')"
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
              <a-form-item :label="pi.label('totalWarehouseQuantity')" name="totalWarehouseQuantity">
                <a-input-number
                  v-model:value="formState.totalWarehouseQuantity"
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
                <a-input-number v-model:value="formState.totalSampleQuantity" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalQualifiedQuantity')" name="totalQualifiedQuantity">
                <a-input-number v-model:value="formState.totalQualifiedQuantity" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalUnqualifiedQuantity')" name="totalUnqualifiedQuantity">
                <a-input-number v-model:value="formState.totalUnqualifiedQuantity" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalInspectionReturnQuantity')" name="totalInspectionReturnQuantity">
                <a-input-number v-model:value="formState.totalInspectionReturnQuantity" style="width: 100%" disabled />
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
      ref="fqcOrderLineTableRef"
      v-model="childFqcOrderLineRows"
      :columns="fqcOrderLineFormColumns"
      :title="fqcOrderLinePi.self()"
      :add-button-entity="fqcOrderLinePi.self()"
      id-field="fqcOrderLineId"
      :default-row="createDefaultFqcOrderLineRow"
      :disabled="loading"
      :enable-vertical-scroll="false"
      section-border
      class="w-full min-w-0"
    >    </TaktEditableTable>
  </a-form>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
/**
 * FQC出货检验单实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/quality/operation/fqc-order/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'
import type { Rule } from 'ant-design-vue/es/form'
import { useFqcOrderHeaderI18n } from '../composables/useFqcOrderHeaderI18n'

/** 实体字段 i18n */
const pi = useFqcOrderHeaderI18n()

import type { FqcOrderHeaderCreate } from '@/types/logistics/quality/operation/fqcOrderHeader.types'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

/** i18n 翻译函数 */
const { t } = useI18n()
/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文（当前公司 CultureCode 注入源） */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / CultureCode / PlantCode（登录或公司切换注入）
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
  'fqcOrderCode',
  'sourceCode',
  'customerCode',
  'inspectionDate',
  'totalWarehouseQuantity',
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
const formContentClass = computed(() => 'takt-form-content-rows-10')

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { useFqcOrderLineI18n } from '../composables/useFqcOrderLineI18n'

const fqcOrderLinePi = useFqcOrderLineI18n()

const childFqcOrderLineRows = ref<Record<string, unknown>[]>([])
const fqcOrderLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 子表 fqcOrderLine 可编辑列 */
const fqcOrderLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
,
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<FqcOrderHeaderCreate & { fqcOrderHeaderId?: string }> | null | undefined) {
  const rows_fqcOrderHeaderItem = readUnknownRecordList(copyUnknownRecord(val).items)
  childFqcOrderLineRows.value = rows_fqcOrderHeaderItem
}

function createDefaultFqcOrderLineRow(): Record<string, unknown> {
  return {

  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.fqcOrderHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    items: fqcOrderLineTableRef.value?.getRows?.() ?? childFqcOrderLineRows.value.map((rest) => ({
      ...rest,
      tenantCode: tenantStore.tenantCode,
      companyCode: tenantStore.companyCode,
      cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
      fqcOrderHeaderId: masterId,
    })),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<FqcOrderHeaderCreate & { fqcOrderHeaderId?: string }> | null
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
/** 表单字段默认值：FQC 检验单编码规则 LG-QLT-FQC-ORD（前缀 26 + 8 位） */
function applyFormDefaults(target: Record<string, unknown>) {
  target.numberingRuleCode = 'LG-QLT-FQC-ORD'
  if (target.sourceCode == null) target.sourceCode = ''
  if (target.customerCode == null) target.customerCode = ''
  if (target.inspectionDate == null) target.inspectionDate = ''
  if (target.totalWarehouseQuantity == null) target.totalWarehouseQuantity = 0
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
const isEditMode = computed(() => !!props.formData?.fqcOrderHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'fqcOrderCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 fqcOrderHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.fqcOrderHeaderId) {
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
    if (!props.formData?.fqcOrderHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  fqcOrderCode: [
    {
      required: true,
      message: t('common.page.form.numberingCodePreview'),
      trigger: 'change',
    },
  ],
  sourceCode: [{ required: true, message: pi.ph('sourceCode'), trigger: 'change' }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await fqcOrderLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('sortOrder' in payload) delete payload.sortOrder

  if (props.formData?.fqcOrderHeaderId) {
    payload.fqcOrderHeaderId = props.formData.fqcOrderHeaderId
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
  if (!props.formData?.fqcOrderHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childFqcOrderLineRows.value = []
  fqcOrderLineTableRef.value?.resetRows?.()
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

