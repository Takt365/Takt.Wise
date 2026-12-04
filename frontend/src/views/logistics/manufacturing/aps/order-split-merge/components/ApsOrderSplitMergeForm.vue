<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/aps/order-split-merge/components -->
<!-- 文件名称：ApsOrderSplitMergeForm.vue -->
<!-- 功能描述：APS 订单拆分与合并维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="order-split-merge-form-tabs"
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
                :label="pi.label('splitMergeCode')"
                name="splitMergeCode"
              >
                <a-input
                  v-model:value="formState.splitMergeCode"
                  :placeholder="pi.ph('splitMergeCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.apsOrderSplitMergeId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('actionType')"
                name="actionType"
              >
                <a-input-number
                  v-model:value="formState.actionType"
                  :placeholder="pi.ph('actionType')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceApsOrderCode')"
                name="sourceApsOrderCode"
              >
                <TaktSelect
                  v-model:value="formState.sourceApsOrderCode"
                  api-url="TaktApsOrders/options"
                  :placeholder="pi.ph('sourceApsOrderCode')"
                  :disabled="!!formData?.apsOrderSplitMergeId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('resultApsOrderCodeGroup')"
                name="resultApsOrderCodeGroup"
              >
                <a-input
                  v-model:value="formState.resultApsOrderCodeGroup"
                  :placeholder="pi.ph('resultApsOrderCodeGroup')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('workCenterCode')"
                name="workCenterCode"
              >
                <TaktSelect
                  v-model:value="formState.workCenterCode"
                  api-url="TaktWorkCenterHeaders/options"
                  :placeholder="pi.ph('workCenterCode')"
                  :disabled="!!formData?.apsOrderSplitMergeId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceQuantity')"
                name="sourceQuantity"
              >
                <a-input-number
                  v-model:value="formState.sourceQuantity"
                  :placeholder="pi.ph('sourceQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('resultQuantity')"
                name="resultQuantity"
              >
                <a-input-number
                  v-model:value="formState.resultQuantity"
                  :placeholder="pi.ph('resultQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('actionAt')"
                name="actionAt"
              >
                <a-date-picker
                  v-model:value="formState.actionAt"
                  :placeholder="pi.ph('actionAt')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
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
                :label="pi.label('operatorEmployeeName')"
                name="operatorEmployeeName"
              >
                <a-input
                  v-model:value="formState.operatorEmployeeName"
                  :placeholder="pi.ph('operatorEmployeeName')"
                  show-count
                  :maxlength="80"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('actionReason')"
                name="actionReason"
              >
                <a-input
                  v-model:value="formState.actionReason"
                  :placeholder="pi.ph('actionReason')"
                  show-count
                  :maxlength="200"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('resultMessage')"
                name="resultMessage"
              >
                <a-input
                  v-model:value="formState.resultMessage"
                  :placeholder="pi.ph('resultMessage')"
                  show-count
                  :maxlength="200"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('splitMergeStatus')"
                name="splitMergeStatus"
              >
                <TaktSelect
                  v-model:value="formState.splitMergeStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('splitMergeStatus')"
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
 * APS 订单拆分与合并维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/aps/order-split-merge/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useApsOrderSplitMergeI18n } from '../composables/useOrderSplitMergeI18n'

/** 实体字段 i18n */
const pi = useApsOrderSplitMergeI18n()
import type { ApsOrderSplitMergeCreate } from '@/types/logistics/manufacturing/aps/orderSplitMerge.types'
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
  formData?: Partial<ApsOrderSplitMergeCreate & { apsOrderSplitMergeId?: string }> | null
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
  splitMergeStatus: 1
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 apsOrderSplitMergeId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.apsOrderSplitMergeId) {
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
    if (!props.formData?.apsOrderSplitMergeId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  splitMergeCode: [
    {
      required: true,
      message: pi.ph('splitMergeCode'),
      trigger: 'blur'
    }
  ],
  actionType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('actionType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('actionType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  sourceApsOrderCode: [
    {
      required: true,
      message: pi.ph('sourceApsOrderCode'),
      trigger: 'change'
    }
  ],
  sourceQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('sourceQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('sourceQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  resultQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('resultQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('resultQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  actionAt: [
    {
      required: true,
      message: pi.ph('actionAt'),
      trigger: 'change'
    }
  ],
  splitMergeStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('splitMergeStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('splitMergeStatus'))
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
  if ('actionType' in payload) {
    const rawactionType = payload.actionType
    if (rawactionType === undefined || rawactionType === null || rawactionType === '') {
      delete payload.actionType
    } else {
      const numactionType = typeof rawactionType === 'number' ? rawactionType : Number(rawactionType)
      if (Number.isFinite(numactionType)) payload.actionType = numactionType
      else delete payload.actionType
    }
  }
  if ('sourceQuantity' in payload) {
    const rawsourceQuantity = payload.sourceQuantity
    if (rawsourceQuantity === undefined || rawsourceQuantity === null || rawsourceQuantity === '') {
      delete payload.sourceQuantity
    } else {
      const numsourceQuantity = typeof rawsourceQuantity === 'number' ? rawsourceQuantity : Number(rawsourceQuantity)
      if (Number.isFinite(numsourceQuantity)) payload.sourceQuantity = numsourceQuantity
      else delete payload.sourceQuantity
    }
  }
  if ('resultQuantity' in payload) {
    const rawresultQuantity = payload.resultQuantity
    if (rawresultQuantity === undefined || rawresultQuantity === null || rawresultQuantity === '') {
      delete payload.resultQuantity
    } else {
      const numresultQuantity = typeof rawresultQuantity === 'number' ? rawresultQuantity : Number(rawresultQuantity)
      if (Number.isFinite(numresultQuantity)) payload.resultQuantity = numresultQuantity
      else delete payload.resultQuantity
    }
  }
  if ('splitMergeStatus' in payload) {
    const rawsplitMergeStatus = payload.splitMergeStatus
    if (rawsplitMergeStatus === undefined || rawsplitMergeStatus === null || rawsplitMergeStatus === '') {
      delete payload.splitMergeStatus
    } else {
      const numsplitMergeStatus = typeof rawsplitMergeStatus === 'number' ? rawsplitMergeStatus : Number(rawsplitMergeStatus)
      if (Number.isFinite(numsplitMergeStatus)) payload.splitMergeStatus = numsplitMergeStatus
      else delete payload.splitMergeStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.apsOrderSplitMergeId) {
    payload.apsOrderSplitMergeId = props.formData.apsOrderSplitMergeId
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
  applyScopeDefaults(formState, !props.formData?.apsOrderSplitMergeId)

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
