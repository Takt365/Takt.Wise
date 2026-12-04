<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/aps/parameter/components -->
<!-- 文件名称：ApsParameterForm.vue -->
<!-- 功能描述：APS 参数设置维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="parameter-form-tabs"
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
                :label="pi.label('parameterCode')"
                name="parameterCode"
              >
                <a-input
                  v-model:value="formState.parameterCode"
                  :placeholder="pi.ph('parameterCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.apsParameterId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('parameterName')"
                name="parameterName"
              >
                <a-input
                  v-model:value="formState.parameterName"
                  :placeholder="pi.ph('parameterName')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('defaultHorizonDays')"
                name="defaultHorizonDays"
              >
                <a-input-number
                  v-model:value="formState.defaultHorizonDays"
                  :placeholder="pi.ph('defaultHorizonDays')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('allowOverload')"
                name="allowOverload"
              >
                <TaktSelect
                  v-model:value="formState.allowOverload"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('allowOverload')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('considerChangeover')"
                name="considerChangeover"
              >
                <TaktSelect
                  v-model:value="formState.considerChangeover"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('considerChangeover')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('forwardScheduling')"
                name="forwardScheduling"
              >
                <TaktSelect
                  v-model:value="formState.forwardScheduling"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('forwardScheduling')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('maxSplitCount')"
                name="maxSplitCount"
              >
                <a-input-number
                  v-model:value="formState.maxSplitCount"
                  :placeholder="pi.ph('maxSplitCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('scheduleRuleCode')"
                name="scheduleRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.scheduleRuleCode"
                  api-url="TaktApsScheduleRules/options"
                  :placeholder="pi.ph('scheduleRuleCode')"
                  :disabled="!!formData?.apsParameterId"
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
                :label="pi.label('parameterDescription')"
                name="parameterDescription"
              >
                <a-textarea
                  v-model:value="formState.parameterDescription"
                  :placeholder="pi.ph('parameterDescription')"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('parameterStatus')"
                name="parameterStatus"
              >
                <TaktSelect
                  v-model:value="formState.parameterStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('parameterStatus')"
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
 * APS 参数设置维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/aps/parameter/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useApsParameterI18n } from '../composables/useParameterI18n'

/** 实体字段 i18n */
const pi = useApsParameterI18n()
import type { ApsParameterCreate } from '@/types/logistics/manufacturing/aps/parameter.types'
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
  formData?: Partial<ApsParameterCreate & { apsParameterId?: string }> | null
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
  parameterStatus: 1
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 apsParameterId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.apsParameterId) {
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
    if (!props.formData?.apsParameterId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  parameterCode: [
    {
      required: true,
      message: pi.ph('parameterCode'),
      trigger: 'blur'
    }
  ],
  parameterName: [
    {
      required: true,
      message: pi.ph('parameterName'),
      trigger: 'blur'
    }
  ],
  defaultHorizonDays: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('defaultHorizonDays'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('defaultHorizonDays'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  allowOverload: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('allowOverload'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('allowOverload'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  considerChangeover: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('considerChangeover'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('considerChangeover'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  forwardScheduling: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('forwardScheduling'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('forwardScheduling'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maxSplitCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('maxSplitCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('maxSplitCount'))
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
  parameterStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('parameterStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('parameterStatus'))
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
  if ('defaultHorizonDays' in payload) {
    const rawdefaultHorizonDays = payload.defaultHorizonDays
    if (rawdefaultHorizonDays === undefined || rawdefaultHorizonDays === null || rawdefaultHorizonDays === '') {
      delete payload.defaultHorizonDays
    } else {
      const numdefaultHorizonDays = typeof rawdefaultHorizonDays === 'number' ? rawdefaultHorizonDays : Number(rawdefaultHorizonDays)
      if (Number.isFinite(numdefaultHorizonDays)) payload.defaultHorizonDays = numdefaultHorizonDays
      else delete payload.defaultHorizonDays
    }
  }
  if ('allowOverload' in payload) {
    const rawallowOverload = payload.allowOverload
    if (rawallowOverload === undefined || rawallowOverload === null || rawallowOverload === '') {
      delete payload.allowOverload
    } else {
      const numallowOverload = typeof rawallowOverload === 'number' ? rawallowOverload : Number(rawallowOverload)
      if (Number.isFinite(numallowOverload)) payload.allowOverload = numallowOverload
      else delete payload.allowOverload
    }
  }
  if ('considerChangeover' in payload) {
    const rawconsiderChangeover = payload.considerChangeover
    if (rawconsiderChangeover === undefined || rawconsiderChangeover === null || rawconsiderChangeover === '') {
      delete payload.considerChangeover
    } else {
      const numconsiderChangeover = typeof rawconsiderChangeover === 'number' ? rawconsiderChangeover : Number(rawconsiderChangeover)
      if (Number.isFinite(numconsiderChangeover)) payload.considerChangeover = numconsiderChangeover
      else delete payload.considerChangeover
    }
  }
  if ('forwardScheduling' in payload) {
    const rawforwardScheduling = payload.forwardScheduling
    if (rawforwardScheduling === undefined || rawforwardScheduling === null || rawforwardScheduling === '') {
      delete payload.forwardScheduling
    } else {
      const numforwardScheduling = typeof rawforwardScheduling === 'number' ? rawforwardScheduling : Number(rawforwardScheduling)
      if (Number.isFinite(numforwardScheduling)) payload.forwardScheduling = numforwardScheduling
      else delete payload.forwardScheduling
    }
  }
  if ('maxSplitCount' in payload) {
    const rawmaxSplitCount = payload.maxSplitCount
    if (rawmaxSplitCount === undefined || rawmaxSplitCount === null || rawmaxSplitCount === '') {
      delete payload.maxSplitCount
    } else {
      const nummaxSplitCount = typeof rawmaxSplitCount === 'number' ? rawmaxSplitCount : Number(rawmaxSplitCount)
      if (Number.isFinite(nummaxSplitCount)) payload.maxSplitCount = nummaxSplitCount
      else delete payload.maxSplitCount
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
  if ('parameterStatus' in payload) {
    const rawparameterStatus = payload.parameterStatus
    if (rawparameterStatus === undefined || rawparameterStatus === null || rawparameterStatus === '') {
      delete payload.parameterStatus
    } else {
      const numparameterStatus = typeof rawparameterStatus === 'number' ? rawparameterStatus : Number(rawparameterStatus)
      if (Number.isFinite(numparameterStatus)) payload.parameterStatus = numparameterStatus
      else delete payload.parameterStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.apsParameterId) {
    payload.apsParameterId = props.formData.apsParameterId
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
  applyScopeDefaults(formState, !props.formData?.apsParameterId)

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
