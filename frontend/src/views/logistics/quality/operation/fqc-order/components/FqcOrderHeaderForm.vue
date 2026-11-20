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
    <div :class="formContentClass">
      <a-row :gutter="24">
        <a-col :span="12">
          <a-form-item
            :label="pi.label('fqcOrderCode')"
            name="fqcOrderCode"
          >
            <a-input
              v-model:value="formState.fqcOrderCode"
              :placeholder="t('common.page.form.numberingCodePreview')"
              disabled
            />
          </a-form-item>
        </a-col>
      </a-row>
    </div>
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
/**
 * FQC出货检验单实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/quality/operation/fqc-order/components
 */
import { useI18n } from 'vue-i18n'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'
import type { Rule } from 'ant-design-vue/es/form'
import { useFqcOrderHeaderI18n } from '../composables/useFqcOrderHeaderI18n'

/** 实体字段 i18n */
const pi = useFqcOrderHeaderI18n()

import type { FqcOrderHeaderCreate } from '@/types/logistics/quality/operation/fqcOrderHeader.types'

/** i18n 翻译函数 */
const { t } = useI18n()
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = []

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
  const rows_fqcOrderHeaderItem = ((val as any)?.items ?? []) as Record<string, unknown>[]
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
const formState = reactive<Record<string, any>>({})
/** 表单字段默认值：FQC 检验单编码规则 LG-QLT-FQC-ORD（前缀 26 + 8 位） */
function applyFormDefaults(target: Record<string, unknown>) {
  target.numberingRuleCode = 'LG-QLT-FQC-ORD'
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
      const next = { ...val } as Record<string, unknown>
      Object.keys(formState).forEach((k) => delete formState[k])
    delete (next as any).items
      applyScopeDefaults(next)
      Object.assign(formState, next)
    syncChildRowsFromFormData(val)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState as Record<string, unknown>, true)
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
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
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await fqcOrderLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, any> {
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
  applyScopeDefaults(formState as Record<string, unknown>, !props.formData?.fqcOrderHeaderId)
  childFqcOrderLineRows.value = []
  fqcOrderLineTableRef.value?.resetRows?.()
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

