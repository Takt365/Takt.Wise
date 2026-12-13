<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/controlling/standard-wage-rate/components -->
<!-- 文件名称：StandardWageRateForm.vue -->
<!-- 功能描述：标准工资率实体 直接工资率 =维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="standard-wage-rate-form-tabs"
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
                :label="pi.label('yearMonth')"
                name="yearMonth"
              >
                <a-input
                  v-model:value="formState.yearMonth"
                  :placeholder="pi.ph('yearMonth')"
                  show-count
                  :maxlength="6"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('workingDays')"
                name="workingDays"
              >
                <a-input-number
                  v-model:value="formState.workingDays"
                  :placeholder="pi.ph('workingDays')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesAmount')"
                name="salesAmount"
              >
                <a-input-number
                  v-model:value="formState.salesAmount"
                  :placeholder="pi.ph('salesAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('directLaborCount')"
                name="directLaborCount"
              >
                <a-input-number
                  v-model:value="formState.directLaborCount"
                  :placeholder="pi.ph('directLaborCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('directLaborWage')"
                name="directLaborWage"
              >
                <a-input-number
                  v-model:value="formState.directLaborWage"
                  :placeholder="pi.ph('directLaborWage')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('directOvertimeHours')"
                name="directOvertimeHours"
              >
                <a-input-number
                  v-model:value="formState.directOvertimeHours"
                  :placeholder="pi.ph('directOvertimeHours')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('directOvertimeTotal')"
                name="directOvertimeTotal"
              >
                <a-input-number
                  v-model:value="formState.directOvertimeTotal"
                  :placeholder="pi.ph('directOvertimeTotal')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('directLaborCost')"
                name="directLaborCost"
              >
                <a-input-number
                  v-model:value="formState.directLaborCost"
                  :placeholder="pi.ph('directLaborCost')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('directWageRate')"
                name="directWageRate"
              >
                <a-input-number
                  v-model:value="formState.directWageRate"
                  :placeholder="pi.ph('directWageRate')"
                  style="width: 100%"
                  disabled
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
            <a-col :span="12">
              <a-form-item
                :label="pi.label('indirectLaborCount')"
                name="indirectLaborCount"
              >
                <a-input-number
                  v-model:value="formState.indirectLaborCount"
                  :placeholder="pi.ph('indirectLaborCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('indirectLaborWage')"
                name="indirectLaborWage"
              >
                <a-input-number
                  v-model:value="formState.indirectLaborWage"
                  :placeholder="pi.ph('indirectLaborWage')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('indirectOvertimeHours')"
                name="indirectOvertimeHours"
              >
                <a-input-number
                  v-model:value="formState.indirectOvertimeHours"
                  :placeholder="pi.ph('indirectOvertimeHours')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('indirectOvertimeTotal')"
                name="indirectOvertimeTotal"
              >
                <a-input-number
                  v-model:value="formState.indirectOvertimeTotal"
                  :placeholder="pi.ph('indirectOvertimeTotal')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('indirectLaborCost')"
                name="indirectLaborCost"
              >
                <a-input-number
                  v-model:value="formState.indirectLaborCost"
                  :placeholder="pi.ph('indirectLaborCost')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('indirectWageRate')"
                name="indirectWageRate"
              >
                <a-input-number
                  v-model:value="formState.indirectWageRate"
                  :placeholder="pi.ph('indirectWageRate')"
                  style="width: 100%"
                  disabled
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
 * 标准工资率实体 直接工资率 =维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/accounting/controlling/standard-wage-rate/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useStandardWageRateI18n } from '../composables/useStandardWageRateI18n'

/** 实体字段 i18n */
const pi = useStandardWageRateI18n()
import type { StandardWageRateCreate } from '@/types/accounting/controlling/standardWageRate.types'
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
  formData?: Partial<StandardWageRateCreate & { standardWageRateId?: string }> | null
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 standardWageRateId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.standardWageRateId) {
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
    if (!props.formData?.standardWageRateId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  yearMonth: [
    {
      required: true,
      message: pi.ph('yearMonth'),
      trigger: 'blur'
    }
  ],
  workingDays: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('workingDays'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('workingDays'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  salesAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('salesAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('salesAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  directLaborCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('directLaborCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('directLaborCount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  directLaborWage: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('directLaborWage'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('directLaborWage'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  directOvertimeHours: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('directOvertimeHours'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('directOvertimeHours'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  directOvertimeTotal: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('directOvertimeTotal'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('directOvertimeTotal'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  indirectLaborCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('indirectLaborCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('indirectLaborCount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  indirectLaborWage: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('indirectLaborWage'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('indirectLaborWage'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  indirectOvertimeHours: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('indirectOvertimeHours'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('indirectOvertimeHours'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  indirectOvertimeTotal: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('indirectOvertimeTotal'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('indirectOvertimeTotal'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/**
 * 前端即时预览人工费与工资率（与后端 ApplyStandardWageRateFormulas 同口径；提交以后端回填为准）
 */
function applyWageRateFormulasPreview() {
  const sales = Number(formState.salesAmount)
  const directWage = Number(formState.directLaborWage)
  const directOt = Number(formState.directOvertimeTotal)
  const indirectWage = Number(formState.indirectLaborWage)
  const indirectOt = Number(formState.indirectOvertimeTotal)
  const directCost = (Number.isFinite(directWage) ? directWage : 0) + (Number.isFinite(directOt) ? directOt : 0)
  const indirectCost = (Number.isFinite(indirectWage) ? indirectWage : 0) + (Number.isFinite(indirectOt) ? indirectOt : 0)
  formState.directLaborCost = directCost
  formState.indirectLaborCost = indirectCost
  formState.directWageRate = Number.isFinite(sales) && sales !== 0 ? directCost / sales : 0
  formState.indirectWageRate = Number.isFinite(sales) && sales !== 0 ? indirectCost / sales : 0
}

watch(
  () => [
    formState.salesAmount,
    formState.directLaborWage,
    formState.directOvertimeTotal,
    formState.indirectLaborWage,
    formState.indirectOvertimeTotal,
  ] as const,
  () => {
    applyWageRateFormulasPreview()
  },
  { immediate: true },
)

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('workingDays' in payload) {
    const rawworkingDays = payload.workingDays
    if (rawworkingDays === undefined || rawworkingDays === null || rawworkingDays === '') {
      delete payload.workingDays
    } else {
      const numworkingDays = typeof rawworkingDays === 'number' ? rawworkingDays : Number(rawworkingDays)
      if (Number.isFinite(numworkingDays)) payload.workingDays = numworkingDays
      else delete payload.workingDays
    }
  }
  if ('salesAmount' in payload) {
    const rawsalesAmount = payload.salesAmount
    if (rawsalesAmount === undefined || rawsalesAmount === null || rawsalesAmount === '') {
      delete payload.salesAmount
    } else {
      const numsalesAmount = typeof rawsalesAmount === 'number' ? rawsalesAmount : Number(rawsalesAmount)
      if (Number.isFinite(numsalesAmount)) payload.salesAmount = numsalesAmount
      else delete payload.salesAmount
    }
  }
  if ('directLaborCount' in payload) {
    const rawdirectLaborCount = payload.directLaborCount
    if (rawdirectLaborCount === undefined || rawdirectLaborCount === null || rawdirectLaborCount === '') {
      delete payload.directLaborCount
    } else {
      const numdirectLaborCount = typeof rawdirectLaborCount === 'number' ? rawdirectLaborCount : Number(rawdirectLaborCount)
      if (Number.isFinite(numdirectLaborCount)) payload.directLaborCount = numdirectLaborCount
      else delete payload.directLaborCount
    }
  }
  if ('directLaborWage' in payload) {
    const rawdirectLaborWage = payload.directLaborWage
    if (rawdirectLaborWage === undefined || rawdirectLaborWage === null || rawdirectLaborWage === '') {
      delete payload.directLaborWage
    } else {
      const numdirectLaborWage = typeof rawdirectLaborWage === 'number' ? rawdirectLaborWage : Number(rawdirectLaborWage)
      if (Number.isFinite(numdirectLaborWage)) payload.directLaborWage = numdirectLaborWage
      else delete payload.directLaborWage
    }
  }
  if ('directOvertimeHours' in payload) {
    const rawdirectOvertimeHours = payload.directOvertimeHours
    if (rawdirectOvertimeHours === undefined || rawdirectOvertimeHours === null || rawdirectOvertimeHours === '') {
      delete payload.directOvertimeHours
    } else {
      const numdirectOvertimeHours = typeof rawdirectOvertimeHours === 'number' ? rawdirectOvertimeHours : Number(rawdirectOvertimeHours)
      if (Number.isFinite(numdirectOvertimeHours)) payload.directOvertimeHours = numdirectOvertimeHours
      else delete payload.directOvertimeHours
    }
  }
  if ('directOvertimeTotal' in payload) {
    const rawdirectOvertimeTotal = payload.directOvertimeTotal
    if (rawdirectOvertimeTotal === undefined || rawdirectOvertimeTotal === null || rawdirectOvertimeTotal === '') {
      delete payload.directOvertimeTotal
    } else {
      const numdirectOvertimeTotal = typeof rawdirectOvertimeTotal === 'number' ? rawdirectOvertimeTotal : Number(rawdirectOvertimeTotal)
      if (Number.isFinite(numdirectOvertimeTotal)) payload.directOvertimeTotal = numdirectOvertimeTotal
      else delete payload.directOvertimeTotal
    }
  }
  if ('directLaborCost' in payload) {
    const rawdirectLaborCost = payload.directLaborCost
    if (rawdirectLaborCost === undefined || rawdirectLaborCost === null || rawdirectLaborCost === '') {
      delete payload.directLaborCost
    } else {
      const numdirectLaborCost = typeof rawdirectLaborCost === 'number' ? rawdirectLaborCost : Number(rawdirectLaborCost)
      if (Number.isFinite(numdirectLaborCost)) payload.directLaborCost = numdirectLaborCost
      else delete payload.directLaborCost
    }
  }
  if ('directWageRate' in payload) {
    const rawdirectWageRate = payload.directWageRate
    if (rawdirectWageRate === undefined || rawdirectWageRate === null || rawdirectWageRate === '') {
      delete payload.directWageRate
    } else {
      const numdirectWageRate = typeof rawdirectWageRate === 'number' ? rawdirectWageRate : Number(rawdirectWageRate)
      if (Number.isFinite(numdirectWageRate)) payload.directWageRate = numdirectWageRate
      else delete payload.directWageRate
    }
  }
  if ('indirectLaborCount' in payload) {
    const rawindirectLaborCount = payload.indirectLaborCount
    if (rawindirectLaborCount === undefined || rawindirectLaborCount === null || rawindirectLaborCount === '') {
      delete payload.indirectLaborCount
    } else {
      const numindirectLaborCount = typeof rawindirectLaborCount === 'number' ? rawindirectLaborCount : Number(rawindirectLaborCount)
      if (Number.isFinite(numindirectLaborCount)) payload.indirectLaborCount = numindirectLaborCount
      else delete payload.indirectLaborCount
    }
  }
  if ('indirectLaborWage' in payload) {
    const rawindirectLaborWage = payload.indirectLaborWage
    if (rawindirectLaborWage === undefined || rawindirectLaborWage === null || rawindirectLaborWage === '') {
      delete payload.indirectLaborWage
    } else {
      const numindirectLaborWage = typeof rawindirectLaborWage === 'number' ? rawindirectLaborWage : Number(rawindirectLaborWage)
      if (Number.isFinite(numindirectLaborWage)) payload.indirectLaborWage = numindirectLaborWage
      else delete payload.indirectLaborWage
    }
  }
  if ('indirectOvertimeHours' in payload) {
    const rawindirectOvertimeHours = payload.indirectOvertimeHours
    if (rawindirectOvertimeHours === undefined || rawindirectOvertimeHours === null || rawindirectOvertimeHours === '') {
      delete payload.indirectOvertimeHours
    } else {
      const numindirectOvertimeHours = typeof rawindirectOvertimeHours === 'number' ? rawindirectOvertimeHours : Number(rawindirectOvertimeHours)
      if (Number.isFinite(numindirectOvertimeHours)) payload.indirectOvertimeHours = numindirectOvertimeHours
      else delete payload.indirectOvertimeHours
    }
  }
  if ('indirectOvertimeTotal' in payload) {
    const rawindirectOvertimeTotal = payload.indirectOvertimeTotal
    if (rawindirectOvertimeTotal === undefined || rawindirectOvertimeTotal === null || rawindirectOvertimeTotal === '') {
      delete payload.indirectOvertimeTotal
    } else {
      const numindirectOvertimeTotal = typeof rawindirectOvertimeTotal === 'number' ? rawindirectOvertimeTotal : Number(rawindirectOvertimeTotal)
      if (Number.isFinite(numindirectOvertimeTotal)) payload.indirectOvertimeTotal = numindirectOvertimeTotal
      else delete payload.indirectOvertimeTotal
    }
  }
  if ('indirectLaborCost' in payload) {
    const rawindirectLaborCost = payload.indirectLaborCost
    if (rawindirectLaborCost === undefined || rawindirectLaborCost === null || rawindirectLaborCost === '') {
      delete payload.indirectLaborCost
    } else {
      const numindirectLaborCost = typeof rawindirectLaborCost === 'number' ? rawindirectLaborCost : Number(rawindirectLaborCost)
      if (Number.isFinite(numindirectLaborCost)) payload.indirectLaborCost = numindirectLaborCost
      else delete payload.indirectLaborCost
    }
  }
  if ('indirectWageRate' in payload) {
    const rawindirectWageRate = payload.indirectWageRate
    if (rawindirectWageRate === undefined || rawindirectWageRate === null || rawindirectWageRate === '') {
      delete payload.indirectWageRate
    } else {
      const numindirectWageRate = typeof rawindirectWageRate === 'number' ? rawindirectWageRate : Number(rawindirectWageRate)
      if (Number.isFinite(numindirectWageRate)) payload.indirectWageRate = numindirectWageRate
      else delete payload.indirectWageRate
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.standardWageRateId) {
    payload.standardWageRateId = props.formData.standardWageRateId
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
  if (!props.formData?.standardWageRateId) {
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
