<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mrp/supply-demand-trace/components -->
<!-- 文件名称：MrpSupplyDemandTraceForm.vue -->
<!-- 功能描述：MRP 供需追溯行维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="supply-demand-trace-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/4)'"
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
                :label="pi.label('traceCode')"
                name="traceCode"
              >
                <a-input
                  v-model:value="formState.traceCode"
                  :placeholder="pi.ph('traceCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.mrpSupplyDemandTraceId"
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
                :label="pi.label('materialRequirementsPlanningLineId')"
                name="materialRequirementsPlanningLineId"
              >
                <a-input
                  v-model:value="formState.materialRequirementsPlanningLineId"
                  :placeholder="pi.ph('materialRequirementsPlanningLineId')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <a-input
                  v-model:value="formState.materialCode"
                  :placeholder="pi.ph('materialCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.mrpSupplyDemandTraceId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('materialDescription')"
                name="materialDescription"
              >
                <a-textarea
                  v-model:value="formState.materialDescription"
                  :placeholder="pi.ph('materialDescription')"
                  :rows="2"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('parentMaterialCode')"
                name="parentMaterialCode"
              >
                <a-input
                  v-model:value="formState.parentMaterialCode"
                  :placeholder="pi.ph('parentMaterialCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.mrpSupplyDemandTraceId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('bomLevel')"
                name="bomLevel"
              >
                <a-input-number
                  v-model:value="formState.bomLevel"
                  :placeholder="pi.ph('bomLevel')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/4)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('requirementDate')"
                name="requirementDate"
              >
                <a-date-picker
                  v-model:value="formState.requirementDate"
                  :placeholder="pi.ph('requirementDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plannedBatch')"
                name="plannedBatch"
              >
                <a-input
                  v-model:value="formState.plannedBatch"
                  :placeholder="pi.ph('plannedBatch')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('demandType')"
                name="demandType"
              >
                <a-input-number
                  v-model:value="formState.demandType"
                  :placeholder="pi.ph('demandType')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('demandSourceCode')"
                name="demandSourceCode"
              >
                <a-input
                  v-model:value="formState.demandSourceCode"
                  :placeholder="pi.ph('demandSourceCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.mrpSupplyDemandTraceId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('demandQuantity')"
                name="demandQuantity"
              >
                <a-input-number
                  v-model:value="formState.demandQuantity"
                  :placeholder="pi.ph('demandQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('supplyType')"
                name="supplyType"
              >
                <a-input-number
                  v-model:value="formState.supplyType"
                  :placeholder="pi.ph('supplyType')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('supplySourceCode')"
                name="supplySourceCode"
              >
                <a-input
                  v-model:value="formState.supplySourceCode"
                  :placeholder="pi.ph('supplySourceCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.mrpSupplyDemandTraceId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('supplyQuantity')"
                name="supplyQuantity"
              >
                <a-input-number
                  v-model:value="formState.supplyQuantity"
                  :placeholder="pi.ph('supplyQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('peggingQuantity')"
                name="peggingQuantity"
              >
                <a-input-number
                  v-model:value="formState.peggingQuantity"
                  :placeholder="pi.ph('peggingQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('grossRequirement')"
                name="grossRequirement"
              >
                <a-input-number
                  v-model:value="formState.grossRequirement"
                  :placeholder="pi.ph('grossRequirement')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/4)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('onHandQuantity')"
                name="onHandQuantity"
              >
                <a-input-number
                  v-model:value="formState.onHandQuantity"
                  :placeholder="pi.ph('onHandQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('scheduledReceipts')"
                name="scheduledReceipts"
              >
                <a-input-number
                  v-model:value="formState.scheduledReceipts"
                  :placeholder="pi.ph('scheduledReceipts')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('netRequirement')"
                name="netRequirement"
              >
                <a-input-number
                  v-model:value="formState.netRequirement"
                  :placeholder="pi.ph('netRequirement')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('procurementType')"
                name="procurementType"
              >
                <TaktSelect
                  v-model:value="formState.procurementType"
                  dict-type="logistics_procurement_type"
                  :placeholder="pi.ph('procurementType')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-3"
        :tab="t('common.page.form.tabs.basicinfo') + ' (4/4)'"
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
 * MRP 供需追溯行维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mrp/supply-demand-trace/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useMrpSupplyDemandTraceI18n } from '../composables/useSupplyDemandTraceI18n'

/** 实体字段 i18n */
const pi = useMrpSupplyDemandTraceI18n()
import type { MrpSupplyDemandTraceCreate } from '@/types/logistics/manufacturing/mrp/supplyDemandTrace.types'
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
  formData?: Partial<MrpSupplyDemandTraceCreate & { mrpSupplyDemandTraceId?: string }> | null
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 mrpSupplyDemandTraceId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.mrpSupplyDemandTraceId) {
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
    if (!props.formData?.mrpSupplyDemandTraceId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  traceCode: [
    {
      required: true,
      message: pi.ph('traceCode'),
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
  materialCode: [
    {
      required: true,
      message: pi.ph('materialCode'),
      trigger: 'blur'
    }
  ],
  bomLevel: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('bomLevel'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('bomLevel'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  requirementDate: [
    {
      required: true,
      message: pi.ph('requirementDate'),
      trigger: 'change'
    }
  ],
  demandType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('demandType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('demandType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  demandQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('demandQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('demandQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  supplyType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('supplyType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('supplyType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  supplyQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('supplyQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('supplyQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  peggingQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('peggingQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('peggingQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  grossRequirement: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('grossRequirement'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('grossRequirement'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  onHandQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('onHandQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('onHandQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  scheduledReceipts: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('scheduledReceipts'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('scheduledReceipts'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netRequirement: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netRequirement'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netRequirement'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  procurementType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('procurementType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('procurementType'))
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
  if ('bomLevel' in payload) {
    const rawbomLevel = payload.bomLevel
    if (rawbomLevel === undefined || rawbomLevel === null || rawbomLevel === '') {
      delete payload.bomLevel
    } else {
      const numbomLevel = typeof rawbomLevel === 'number' ? rawbomLevel : Number(rawbomLevel)
      if (Number.isFinite(numbomLevel)) payload.bomLevel = numbomLevel
      else delete payload.bomLevel
    }
  }
  if ('demandType' in payload) {
    const rawdemandType = payload.demandType
    if (rawdemandType === undefined || rawdemandType === null || rawdemandType === '') {
      delete payload.demandType
    } else {
      const numdemandType = typeof rawdemandType === 'number' ? rawdemandType : Number(rawdemandType)
      if (Number.isFinite(numdemandType)) payload.demandType = numdemandType
      else delete payload.demandType
    }
  }
  if ('demandQuantity' in payload) {
    const rawdemandQuantity = payload.demandQuantity
    if (rawdemandQuantity === undefined || rawdemandQuantity === null || rawdemandQuantity === '') {
      delete payload.demandQuantity
    } else {
      const numdemandQuantity = typeof rawdemandQuantity === 'number' ? rawdemandQuantity : Number(rawdemandQuantity)
      if (Number.isFinite(numdemandQuantity)) payload.demandQuantity = numdemandQuantity
      else delete payload.demandQuantity
    }
  }
  if ('supplyType' in payload) {
    const rawsupplyType = payload.supplyType
    if (rawsupplyType === undefined || rawsupplyType === null || rawsupplyType === '') {
      delete payload.supplyType
    } else {
      const numsupplyType = typeof rawsupplyType === 'number' ? rawsupplyType : Number(rawsupplyType)
      if (Number.isFinite(numsupplyType)) payload.supplyType = numsupplyType
      else delete payload.supplyType
    }
  }
  if ('supplyQuantity' in payload) {
    const rawsupplyQuantity = payload.supplyQuantity
    if (rawsupplyQuantity === undefined || rawsupplyQuantity === null || rawsupplyQuantity === '') {
      delete payload.supplyQuantity
    } else {
      const numsupplyQuantity = typeof rawsupplyQuantity === 'number' ? rawsupplyQuantity : Number(rawsupplyQuantity)
      if (Number.isFinite(numsupplyQuantity)) payload.supplyQuantity = numsupplyQuantity
      else delete payload.supplyQuantity
    }
  }
  if ('peggingQuantity' in payload) {
    const rawpeggingQuantity = payload.peggingQuantity
    if (rawpeggingQuantity === undefined || rawpeggingQuantity === null || rawpeggingQuantity === '') {
      delete payload.peggingQuantity
    } else {
      const numpeggingQuantity = typeof rawpeggingQuantity === 'number' ? rawpeggingQuantity : Number(rawpeggingQuantity)
      if (Number.isFinite(numpeggingQuantity)) payload.peggingQuantity = numpeggingQuantity
      else delete payload.peggingQuantity
    }
  }
  if ('grossRequirement' in payload) {
    const rawgrossRequirement = payload.grossRequirement
    if (rawgrossRequirement === undefined || rawgrossRequirement === null || rawgrossRequirement === '') {
      delete payload.grossRequirement
    } else {
      const numgrossRequirement = typeof rawgrossRequirement === 'number' ? rawgrossRequirement : Number(rawgrossRequirement)
      if (Number.isFinite(numgrossRequirement)) payload.grossRequirement = numgrossRequirement
      else delete payload.grossRequirement
    }
  }
  if ('onHandQuantity' in payload) {
    const rawonHandQuantity = payload.onHandQuantity
    if (rawonHandQuantity === undefined || rawonHandQuantity === null || rawonHandQuantity === '') {
      delete payload.onHandQuantity
    } else {
      const numonHandQuantity = typeof rawonHandQuantity === 'number' ? rawonHandQuantity : Number(rawonHandQuantity)
      if (Number.isFinite(numonHandQuantity)) payload.onHandQuantity = numonHandQuantity
      else delete payload.onHandQuantity
    }
  }
  if ('scheduledReceipts' in payload) {
    const rawscheduledReceipts = payload.scheduledReceipts
    if (rawscheduledReceipts === undefined || rawscheduledReceipts === null || rawscheduledReceipts === '') {
      delete payload.scheduledReceipts
    } else {
      const numscheduledReceipts = typeof rawscheduledReceipts === 'number' ? rawscheduledReceipts : Number(rawscheduledReceipts)
      if (Number.isFinite(numscheduledReceipts)) payload.scheduledReceipts = numscheduledReceipts
      else delete payload.scheduledReceipts
    }
  }
  if ('netRequirement' in payload) {
    const rawnetRequirement = payload.netRequirement
    if (rawnetRequirement === undefined || rawnetRequirement === null || rawnetRequirement === '') {
      delete payload.netRequirement
    } else {
      const numnetRequirement = typeof rawnetRequirement === 'number' ? rawnetRequirement : Number(rawnetRequirement)
      if (Number.isFinite(numnetRequirement)) payload.netRequirement = numnetRequirement
      else delete payload.netRequirement
    }
  }
  if ('procurementType' in payload) {
    const rawprocurementType = payload.procurementType
    if (rawprocurementType === undefined || rawprocurementType === null || rawprocurementType === '') {
      delete payload.procurementType
    } else {
      const numprocurementType = typeof rawprocurementType === 'number' ? rawprocurementType : Number(rawprocurementType)
      if (Number.isFinite(numprocurementType)) payload.procurementType = numprocurementType
      else delete payload.procurementType
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.mrpSupplyDemandTraceId) {
    payload.mrpSupplyDemandTraceId = props.formData.mrpSupplyDemandTraceId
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
  if (!props.formData?.mrpSupplyDemandTraceId) {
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
