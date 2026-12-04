<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mps/period-scheme/components -->
<!-- 文件名称：MpsPeriodSchemeForm.vue -->
<!-- 功能描述：MPS 周期方案维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="period-scheme-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plantCode')"
                name="plantCode"
              >
                <TaktSelect
                  v-model:value="formState.plantCode"
                  api-url="TaktPlants/options"
                  :placeholder="pi.ph('plantCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cultureCode')"
                name="cultureCode"
              >
                <TaktSelect
                  v-model:value="formState.cultureCode"
                  dict-type="sys_culture_code"
                  :placeholder="pi.ph('cultureCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('periodSchemeCode')"
                name="periodSchemeCode"
              >
                <a-input
                  v-model:value="formState.periodSchemeCode"
                  :placeholder="pi.ph('periodSchemeCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.mpsPeriodSchemeId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('periodSchemeName')"
                name="periodSchemeName"
              >
                <a-input
                  v-model:value="formState.periodSchemeName"
                  :placeholder="pi.ph('periodSchemeName')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('bucketType')"
                name="bucketType"
              >
                <a-input-number
                  v-model:value="formState.bucketType"
                  :placeholder="pi.ph('bucketType')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('horizonPeriods')"
                name="horizonPeriods"
              >
                <a-input-number
                  v-model:value="formState.horizonPeriods"
                  :placeholder="pi.ph('horizonPeriods')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('horizonDays')"
                name="horizonDays"
              >
                <a-input-number
                  v-model:value="formState.horizonDays"
                  :placeholder="pi.ph('horizonDays')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('anchorType')"
                name="anchorType"
              >
                <a-input-number
                  v-model:value="formState.anchorType"
                  :placeholder="pi.ph('anchorType')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isDefault')"
                name="isDefault"
              >
                <TaktSelect
                  v-model:value="formState.isDefault"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isDefault')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('schemeDescription')"
                name="schemeDescription"
              >
                <a-textarea
                  v-model:value="formState.schemeDescription"
                  :placeholder="pi.ph('schemeDescription')"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('periodSchemeStatus')"
                name="periodSchemeStatus"
              >
                <TaktSelect
                  v-model:value="formState.periodSchemeStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('periodSchemeStatus')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('tenantCode')"
                name="tenantCode"
              >
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="pi.ph('tenantCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('companyCode')"
                name="companyCode"
              >
                <TaktSelect
                  v-model:value="formState.companyCode"
                  api-url="TaktCompanies/options"
                  :placeholder="pi.ph('companyCode')"
                  disabled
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
    </TaktFormTabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * MPS 周期方案维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mps/period-scheme/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useMpsPeriodSchemeI18n } from '../composables/usePeriodSchemeI18n'

/** 实体字段 i18n */
const pi = useMpsPeriodSchemeI18n()
import type { MpsPeriodSchemeCreate } from '@/types/logistics/manufacturing/mps/periodScheme.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文（当前公司 CultureCode 注入源） */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / CultureCode / PlantCode（登录或公司切换注入；工厂可选改）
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
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')


/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<MpsPeriodSchemeCreate & { mpsPeriodSchemeId?: string }> | null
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
  periodSchemeStatus: 1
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 mpsPeriodSchemeId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.mpsPeriodSchemeId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      applyScopeDefaults(next)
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
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.mpsPeriodSchemeId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  periodSchemeCode: [
    {
      required: true,
      message: pi.ph('periodSchemeCode'),
      trigger: 'blur'
    }
  ],
  periodSchemeName: [
    {
      required: true,
      message: pi.ph('periodSchemeName'),
      trigger: 'blur'
    }
  ],
  bucketType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('bucketType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('bucketType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  horizonPeriods: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('horizonPeriods'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('horizonPeriods'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  anchorType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('anchorType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('anchorType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isDefault: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isDefault'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isDefault'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  periodSchemeStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('periodSchemeStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('periodSchemeStatus'))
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
  if ('bucketType' in payload) {
    const rawbucketType = payload.bucketType
    if (rawbucketType === undefined || rawbucketType === null || rawbucketType === '') {
      delete payload.bucketType
    } else {
      const numbucketType = typeof rawbucketType === 'number' ? rawbucketType : Number(rawbucketType)
      if (Number.isFinite(numbucketType)) payload.bucketType = numbucketType
      else delete payload.bucketType
    }
  }
  if ('horizonPeriods' in payload) {
    const rawhorizonPeriods = payload.horizonPeriods
    if (rawhorizonPeriods === undefined || rawhorizonPeriods === null || rawhorizonPeriods === '') {
      delete payload.horizonPeriods
    } else {
      const numhorizonPeriods = typeof rawhorizonPeriods === 'number' ? rawhorizonPeriods : Number(rawhorizonPeriods)
      if (Number.isFinite(numhorizonPeriods)) payload.horizonPeriods = numhorizonPeriods
      else delete payload.horizonPeriods
    }
  }
  if ('horizonDays' in payload) {
    const rawhorizonDays = payload.horizonDays
    if (rawhorizonDays === undefined || rawhorizonDays === null || rawhorizonDays === '') {
      delete payload.horizonDays
    } else {
      const numhorizonDays = typeof rawhorizonDays === 'number' ? rawhorizonDays : Number(rawhorizonDays)
      if (Number.isFinite(numhorizonDays)) payload.horizonDays = numhorizonDays
      else delete payload.horizonDays
    }
  }
  if ('anchorType' in payload) {
    const rawanchorType = payload.anchorType
    if (rawanchorType === undefined || rawanchorType === null || rawanchorType === '') {
      delete payload.anchorType
    } else {
      const numanchorType = typeof rawanchorType === 'number' ? rawanchorType : Number(rawanchorType)
      if (Number.isFinite(numanchorType)) payload.anchorType = numanchorType
      else delete payload.anchorType
    }
  }
  if ('isDefault' in payload) {
    const rawisDefault = payload.isDefault
    if (rawisDefault === undefined || rawisDefault === null || rawisDefault === '') {
      delete payload.isDefault
    } else {
      const numisDefault = typeof rawisDefault === 'number' ? rawisDefault : Number(rawisDefault)
      if (Number.isFinite(numisDefault)) payload.isDefault = numisDefault
      else delete payload.isDefault
    }
  }
  if ('periodSchemeStatus' in payload) {
    const rawperiodSchemeStatus = payload.periodSchemeStatus
    if (rawperiodSchemeStatus === undefined || rawperiodSchemeStatus === null || rawperiodSchemeStatus === '') {
      delete payload.periodSchemeStatus
    } else {
      const numperiodSchemeStatus = typeof rawperiodSchemeStatus === 'number' ? rawperiodSchemeStatus : Number(rawperiodSchemeStatus)
      if (Number.isFinite(numperiodSchemeStatus)) payload.periodSchemeStatus = numperiodSchemeStatus
      else delete payload.periodSchemeStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.mpsPeriodSchemeId) {
    payload.mpsPeriodSchemeId = props.formData.mpsPeriodSchemeId
    delete payload.numberingRuleCode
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
  applyScopeDefaults(formState, !props.formData?.mpsPeriodSchemeId)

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
