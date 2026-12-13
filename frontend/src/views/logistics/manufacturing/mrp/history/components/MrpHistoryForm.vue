<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mrp/history/components -->
<!-- 文件名称：MrpHistoryForm.vue -->
<!-- 功能描述：MRP 历史记录维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="history-form-tabs"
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
                :label="pi.label('historyCode')"
                name="historyCode"
              >
                <a-input
                  v-model:value="formState.historyCode"
                  :placeholder="pi.ph('historyCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.mrpHistoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialRequirementsPlanningHeaderId')"
                name="materialRequirementsPlanningHeaderId"
              >
                <a-input
                  v-model:value="formState.materialRequirementsPlanningHeaderId"
                  :placeholder="pi.ph('materialRequirementsPlanningHeaderId')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialRequirementsPlanningCode')"
                name="materialRequirementsPlanningCode"
              >
                <a-input
                  v-model:value="formState.materialRequirementsPlanningCode"
                  :placeholder="pi.ph('materialRequirementsPlanningCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('mpsCode')"
                name="mpsCode"
              >
                <a-input
                  v-model:value="formState.mpsCode"
                  :placeholder="pi.ph('mpsCode')"
                  show-count
                  :maxlength="20"
                  disabled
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
                :label="pi.label('runAt')"
                name="runAt"
              >
                <a-date-picker
                  v-model:value="formState.runAt"
                  :placeholder="pi.ph('runAt')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('elapsedMs')"
                name="elapsedMs"
              >
                <a-input-number
                  v-model:value="formState.elapsedMs"
                  :placeholder="pi.ph('elapsedMs')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('resultStatus')"
                name="resultStatus"
              >
                <a-input-number
                  v-model:value="formState.resultStatus"
                  :placeholder="pi.ph('resultStatus')"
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
                :label="pi.label('lineCount')"
                name="lineCount"
              >
                <a-input-number
                  v-model:value="formState.lineCount"
                  :placeholder="pi.ph('lineCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('bomType')"
                name="bomType"
              >
                <a-input-number
                  v-model:value="formState.bomType"
                  :placeholder="pi.ph('bomType')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('maxBomLevel')"
                name="maxBomLevel"
              >
                <a-input-number
                  v-model:value="formState.maxBomLevel"
                  :placeholder="pi.ph('maxBomLevel')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('includeOpenPurchaseOrders')"
                name="includeOpenPurchaseOrders"
              >
                <TaktSelect
                  v-model:value="formState.includeOpenPurchaseOrders"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('includeOpenPurchaseOrders')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('includePlannedOrders')"
                name="includePlannedOrders"
              >
                <TaktSelect
                  v-model:value="formState.includePlannedOrders"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('includePlannedOrders')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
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
                  :disabled="!!formData?.mrpHistoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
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
                  :disabled="!!formData?.mrpHistoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('errorMessage')"
                name="errorMessage"
              >
                <a-input
                  v-model:value="formState.errorMessage"
                  :placeholder="pi.ph('errorMessage')"
                  show-count
                  :maxlength="500"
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
 * MRP 历史记录维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mrp/history/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useMrpHistoryI18n } from '../composables/useHistoryI18n'

/** 实体字段 i18n */
const pi = useMrpHistoryI18n()
import type { MrpHistoryCreate } from '@/types/logistics/manufacturing/mrp/history.types'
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
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')


/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<MrpHistoryCreate & { mrpHistoryId?: string }> | null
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
/** 表单字段默认值（无字典默认项） */
function applyFormDefaults(target: Record<string, unknown>) {
  if (!target.tenantCode) target.tenantCode = tenantStore.tenantCode
  if (!target.companyCode) target.companyCode = tenantStore.companyCode
  if (!target.cultureCode) target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  if (!target.plantCode) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) target.plantCode = nextPlant
  }
  if (!target.relatedPlant) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) target.relatedPlant = nextPlant
  }
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})



/** 编辑态灌入 formData；新增态恢复默认值（须含 mrpHistoryId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.mrpHistoryId) {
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
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.mrpHistoryId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  historyCode: [
    {
      required: true,
      message: pi.ph('historyCode'),
      trigger: 'blur'
    }
  ],
  materialRequirementsPlanningHeaderId: [
    {
      required: true,
      message: pi.ph('materialRequirementsPlanningHeaderId'),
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
  runAt: [
    {
      required: true,
      message: pi.ph('runAt'),
      trigger: 'change'
    }
  ],
  elapsedMs: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('elapsedMs'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('elapsedMs'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  resultStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('resultStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('resultStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  lineCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('lineCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('lineCount'))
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
  if ('elapsedMs' in payload) {
    const rawelapsedMs = payload.elapsedMs
    if (rawelapsedMs === undefined || rawelapsedMs === null || rawelapsedMs === '') {
      delete payload.elapsedMs
    } else {
      const numelapsedMs = typeof rawelapsedMs === 'number' ? rawelapsedMs : Number(rawelapsedMs)
      if (Number.isFinite(numelapsedMs)) payload.elapsedMs = numelapsedMs
      else delete payload.elapsedMs
    }
  }
  if ('resultStatus' in payload) {
    const rawresultStatus = payload.resultStatus
    if (rawresultStatus === undefined || rawresultStatus === null || rawresultStatus === '') {
      delete payload.resultStatus
    } else {
      const numresultStatus = typeof rawresultStatus === 'number' ? rawresultStatus : Number(rawresultStatus)
      if (Number.isFinite(numresultStatus)) payload.resultStatus = numresultStatus
      else delete payload.resultStatus
    }
  }
  if ('lineCount' in payload) {
    const rawlineCount = payload.lineCount
    if (rawlineCount === undefined || rawlineCount === null || rawlineCount === '') {
      delete payload.lineCount
    } else {
      const numlineCount = typeof rawlineCount === 'number' ? rawlineCount : Number(rawlineCount)
      if (Number.isFinite(numlineCount)) payload.lineCount = numlineCount
      else delete payload.lineCount
    }
  }
  if ('bomType' in payload) {
    const rawbomType = payload.bomType
    if (rawbomType === undefined || rawbomType === null || rawbomType === '') {
      delete payload.bomType
    } else {
      const numbomType = typeof rawbomType === 'number' ? rawbomType : Number(rawbomType)
      if (Number.isFinite(numbomType)) payload.bomType = numbomType
      else delete payload.bomType
    }
  }
  if ('maxBomLevel' in payload) {
    const rawmaxBomLevel = payload.maxBomLevel
    if (rawmaxBomLevel === undefined || rawmaxBomLevel === null || rawmaxBomLevel === '') {
      delete payload.maxBomLevel
    } else {
      const nummaxBomLevel = typeof rawmaxBomLevel === 'number' ? rawmaxBomLevel : Number(rawmaxBomLevel)
      if (Number.isFinite(nummaxBomLevel)) payload.maxBomLevel = nummaxBomLevel
      else delete payload.maxBomLevel
    }
  }
  if ('includeOpenPurchaseOrders' in payload) {
    const rawincludeOpenPurchaseOrders = payload.includeOpenPurchaseOrders
    if (rawincludeOpenPurchaseOrders === undefined || rawincludeOpenPurchaseOrders === null || rawincludeOpenPurchaseOrders === '') {
      delete payload.includeOpenPurchaseOrders
    } else {
      const numincludeOpenPurchaseOrders = typeof rawincludeOpenPurchaseOrders === 'number' ? rawincludeOpenPurchaseOrders : Number(rawincludeOpenPurchaseOrders)
      if (Number.isFinite(numincludeOpenPurchaseOrders)) payload.includeOpenPurchaseOrders = numincludeOpenPurchaseOrders
      else delete payload.includeOpenPurchaseOrders
    }
  }
  if ('includePlannedOrders' in payload) {
    const rawincludePlannedOrders = payload.includePlannedOrders
    if (rawincludePlannedOrders === undefined || rawincludePlannedOrders === null || rawincludePlannedOrders === '') {
      delete payload.includePlannedOrders
    } else {
      const numincludePlannedOrders = typeof rawincludePlannedOrders === 'number' ? rawincludePlannedOrders : Number(rawincludePlannedOrders)
      if (Number.isFinite(numincludePlannedOrders)) payload.includePlannedOrders = numincludePlannedOrders
      else delete payload.includePlannedOrders
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.mrpHistoryId) {
    payload.mrpHistoryId = props.formData.mrpHistoryId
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
  if (!props.formData?.mrpHistoryId) {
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
