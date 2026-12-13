<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/budget-actual/components -->
<!-- 文件名称：BudgetActualForm.vue -->
<!-- 功能描述：预算实绩实体维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <a-tabs
      v-model:active-key="activeTab"
      class="budget-actual-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
                            <a-col :span="24">
                <a-form-item :label="pi.label('plantCode')" name="plantCode">
                  <a-input
                    v-model:value="formState.plantCode"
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
<a-col :span="12">
                <a-form-item
                  :label="t('common.page.entity.culturecode')"
                  name="cultureCode"
                >
                  <a-input
                    v-model:value="formState.cultureCode"
                    disabled
                    :placeholder="t('common.page.form.placeholder.input')"
                  />
                </a-form-item>
              </a-col>
            <a-col :span="24">
              <a-form-item
                name="extField"
                class="takt-form-item-ext-field"
              >
                <template #label>
                  <span class="takt-form-ext-field-label">
                    <a-tooltip
                      :title="t('common.page.entity.extfieldhint')"
                      placement="top"
                    >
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
              <a-form-item
                :label="pi.label('remark')"
                name="remark"
              >
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="pi.ph('remark')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
    </a-tabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 预算实绩实体维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/budget-actual/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useBudgetActualI18n } from '../composables/useBudgetActualI18n'

/** 实体字段 i18n */
const pi = useBudgetActualI18n()
import type { BudgetActualCreate } from '@/types/accounting/financial/budgetActual.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文 */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / 公司默认语言（登录或公司切换注入，表单只读）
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
    target.plantCode = tenantStore.currentCompanyRelatedPlant || ''
  }

}
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<BudgetActualCreate & { budgetActualId?: string }> | null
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
/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  budgetType: 1,
  measureType: 1,
  currencyCode: "CNY"
}

/** 写入表单默认值（新增 / resetFields / 弹窗再次打开时） */
function applyFormDefaults(target: Record<string, unknown>) {
  Object.assign(target, FORM_FIELD_DEFAULTS)
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 budgetActualId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.budgetActualId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      Object.assign(formState, next)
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
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture] as const,
  () => {
    if (!props.formData?.budgetActualId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  plantCode: [
    {
      required: true,
      message: pi.ph('plantCode'),
      trigger: 'change'
    }
  ],
  periodCode: [
    {
      required: true,
      message: pi.ph('periodCode'),
      trigger: 'blur'
    }
  ],
  costCenterCode: [
    {
      required: true,
      message: pi.ph('costCenterCode'),
      trigger: 'change'
    }
  ],
  budgetItemCode: [
    {
      required: true,
      message: pi.ph('budgetItemCode'),
      trigger: 'blur'
    }
  ],
  budgetItemName: [
    {
      required: true,
      message: pi.ph('budgetItemName'),
      trigger: 'blur'
    }
  ],
  budgetType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('budgetType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('budgetType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  measureType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('measureType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('measureType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  budgetAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('budgetAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('budgetAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  actualAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('actualAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('actualAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  varianceAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('varianceAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('varianceAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  variancePercent: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('variancePercent'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('variancePercent'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorPeriodActual: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorPeriodActual'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorPeriodActual'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  ytdBudgetAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('ytdBudgetAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('ytdBudgetAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  ytdActualAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('ytdActualAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('ytdActualAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  ytdVarianceAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('ytdVarianceAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('ytdVarianceAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  currencyCode: [
    {
      required: true,
      message: pi.ph('currencyCode'),
      trigger: 'change'
    }
  ],
  budgetActualStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('budgetActualStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('budgetActualStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('budgetType' in payload) {
    const rawbudgetType = payload.budgetType
    payload.budgetType = typeof rawbudgetType === 'number' ? rawbudgetType : Number(rawbudgetType)
  }
  if ('measureType' in payload) {
    const rawmeasureType = payload.measureType
    payload.measureType = typeof rawmeasureType === 'number' ? rawmeasureType : Number(rawmeasureType)
  }
  if ('budgetAmount' in payload) {
    const rawbudgetAmount = payload.budgetAmount
    payload.budgetAmount = typeof rawbudgetAmount === 'number' ? rawbudgetAmount : Number(rawbudgetAmount)
  }
  if ('actualAmount' in payload) {
    const rawactualAmount = payload.actualAmount
    payload.actualAmount = typeof rawactualAmount === 'number' ? rawactualAmount : Number(rawactualAmount)
  }
  if ('varianceAmount' in payload) {
    const rawvarianceAmount = payload.varianceAmount
    payload.varianceAmount = typeof rawvarianceAmount === 'number' ? rawvarianceAmount : Number(rawvarianceAmount)
  }
  if ('variancePercent' in payload) {
    const rawvariancePercent = payload.variancePercent
    payload.variancePercent = typeof rawvariancePercent === 'number' ? rawvariancePercent : Number(rawvariancePercent)
  }
  if ('priorPeriodActual' in payload) {
    const rawpriorPeriodActual = payload.priorPeriodActual
    payload.priorPeriodActual = typeof rawpriorPeriodActual === 'number' ? rawpriorPeriodActual : Number(rawpriorPeriodActual)
  }
  if ('ytdBudgetAmount' in payload) {
    const rawytdBudgetAmount = payload.ytdBudgetAmount
    payload.ytdBudgetAmount = typeof rawytdBudgetAmount === 'number' ? rawytdBudgetAmount : Number(rawytdBudgetAmount)
  }
  if ('ytdActualAmount' in payload) {
    const rawytdActualAmount = payload.ytdActualAmount
    payload.ytdActualAmount = typeof rawytdActualAmount === 'number' ? rawytdActualAmount : Number(rawytdActualAmount)
  }
  if ('ytdVarianceAmount' in payload) {
    const rawytdVarianceAmount = payload.ytdVarianceAmount
    payload.ytdVarianceAmount = typeof rawytdVarianceAmount === 'number' ? rawytdVarianceAmount : Number(rawytdVarianceAmount)
  }
  if ('budgetActualStatus' in payload) {
    const rawbudgetActualStatus = payload.budgetActualStatus
    payload.budgetActualStatus = typeof rawbudgetActualStatus === 'number' ? rawbudgetActualStatus : Number(rawbudgetActualStatus)
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  return payload
}

/** 重置表单与子表行（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.budgetActualId) {
    applyScopeDefaults(formState, true)
  }

  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
:deep(.ant-tabs-content-holder) {
  min-height: 50vh;
}

:deep(.ant-tabs-tabpane) {
  min-height: 50vh;
}
</style>
