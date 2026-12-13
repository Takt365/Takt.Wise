<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/human-resource/performance/perf-assessment/components -->
<!-- 文件名称：PerfAssessmentForm.vue -->
<!-- 功能描述：员工绩效考核维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="perf-assessment-form-tabs"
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
                :label="t('entity.perfassessment.relatedplant')"
                name="plantCode"
              >
                <a-input
                  v-model:value="formState.plantCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.relatedplant') })"
                  show-count
                  :maxlength="4"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="t('common.page.entity.tenantcode')" name="tenantCode">
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.tenantcode') })"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="t('common.page.entity.companycode')" name="companyCode">
                <TaktSelect
                  v-model:value="formState.companyCode"
                  api-url="TaktCompanies/options"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.companycode') })"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.employeeid')"
                name="employeeHeaderId"
              >
                <a-input
                  v-model:value="formState.employeeHeaderId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.employeeid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.employeename')"
                name="employeeName"
              >
                <a-input
                  v-model:value="formState.employeeName"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.employeename') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.assessmentperiod')"
                name="assessmentPeriod"
              >
                <a-input
                  v-model:value="formState.assessmentPeriod"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.assessmentperiod') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.assessmentdate')"
                name="assessmentDate"
              >
                <a-date-picker
                  v-model:value="formState.assessmentDate"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.perfassessment.assessmentdate') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.schememetricid')"
                name="perfPlanId"
              >
                <a-input
                  v-model:value="formState.perfPlanId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.schememetricid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.selfscore')"
                name="selfScore"
              >
                <a-input-number
                  v-model:value="formState.selfScore"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.selfscore') })"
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
                :label="t('entity.perfassessment.selfevaluationnotes')"
                name="selfEvaluationNotes"
              >
                <a-textarea
                  v-model:value="formState.selfEvaluationNotes"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.perfassessment.selfevaluationnotes') })"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.supervisorscore')"
                name="supervisorScore"
              >
                <a-input-number
                  v-model:value="formState.supervisorScore"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.supervisorscore') })"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.supervisorcomments')"
                name="supervisorComments"
              >
                <a-input
                  v-model:value="formState.supervisorComments"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.supervisorcomments') })"
                  show-count
                  :maxlength="1000"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.finalscore')"
                name="finalScore"
              >
                <a-input-number
                  v-model:value="formState.finalScore"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.finalscore') })"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.performancegrade')"
                name="performanceGrade"
              >
                <a-input
                  v-model:value="formState.performanceGrade"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.performancegrade') })"
                  show-count
                  :maxlength="10"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.reviewerid')"
                name="reviewerId"
              >
                <a-input
                  v-model:value="formState.reviewerId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.reviewerid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.interviewdate')"
                name="interviewDate"
              >
                <a-date-picker
                  v-model:value="formState.interviewDate"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.perfassessment.interviewdate') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('entity.perfassessment.interviewnotes')"
                name="interviewNotes"
              >
                <a-textarea
                  v-model:value="formState.interviewNotes"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.perfassessment.interviewnotes') })"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.perfassessment.assessmentstatus')"
                name="assessmentStatus"
              >
                <a-input-number
                  v-model:value="formState.assessmentStatus"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.perfassessment.assessmentstatus') })"
                  style="width: 100%"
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
                    <span>{{ t('common.page.entity.extfield') }}</span>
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
                :label="t('common.page.entity.remark')"
                name="remark"
              >
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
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
 * 员工绩效考核维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/human-resource/performance/perf-assessment/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import type { PerfAssessmentCreate } from '@/types/human-resource/performance/perfAssessment.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户/公司上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文 */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / 公司默认语言（登录或公司切换注入，表单只读）
 * @param target 表单数据
 * @param force 为 true 时强制覆盖（新增态或公司切换）
 */
function applyScopeDefaults(target: Record<string, unknown>, force = false) {
  if (formFields.includes('tenantCode') && (force || !target.tenantCode)) {
    target.tenantCode = tenantStore.tenantCode
  }
  if (formFields.includes('companyCode') && (force || !target.companyCode)) {
    target.companyCode = tenantStore.companyCode
  }
  if (formFields.includes('cultureCode') && (force || !target.cultureCode)) {
    target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  }
  if (force || !target.plantCode) {
    target.plantCode = tenantStore.currentCompanyRelatedPlant || ''
  }

}
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["plantCode","tenantCode","companyCode","employeeHeaderId","employeeName","assessmentPeriod","assessmentDate","perfPlanId","selfScore","selfEvaluationNotes","supervisorScore","supervisorComments","finalScore","performanceGrade","reviewerId","interviewDate","interviewNotes","assessmentStatus","cultureCode","extField","remark"]

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<PerfAssessmentCreate & { perfAssessmentId?: string }> | null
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 perfAssessmentId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.perfAssessmentId) {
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
    const isCreate = !props.formData?.perfAssessmentId
    if (isCreate) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  employeeHeaderId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.employeeid') }),
      trigger: 'blur'
    }
  ],
  employeeName: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.employeename') }),
      trigger: 'blur'
    }
  ],
  assessmentPeriod: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.assessmentperiod') }),
      trigger: 'blur'
    }
  ],
  assessmentDate: [
    {
      required: true,
      message: t('common.page.form.placeholder.select', { field: t('entity.perfassessment.assessmentdate') }),
      trigger: 'change'
    }
  ],
  perfPlanId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.schememetricid') }),
      trigger: 'blur'
    }
  ],
  selfScore: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.selfscore') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.selfscore') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  selfEvaluationNotes: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.selfevaluationnotes') }),
      trigger: 'blur'
    }
  ],
  supervisorScore: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.supervisorscore') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.supervisorscore') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  supervisorComments: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.supervisorcomments') }),
      trigger: 'blur'
    }
  ],
  finalScore: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.finalscore') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.finalscore') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  performanceGrade: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.performancegrade') }),
      trigger: 'blur'
    }
  ],
  reviewerId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.reviewerid') }),
      trigger: 'blur'
    }
  ],
  interviewDate: [
    {
      required: true,
      message: t('common.page.form.placeholder.select', { field: t('entity.perfassessment.interviewdate') }),
      trigger: 'change'
    }
  ],
  interviewNotes: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.perfassessment.interviewnotes') }),
      trigger: 'blur'
    }
  ],
  assessmentStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.assessmentstatus') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.perfassessment.assessmentstatus') }))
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
  if ('selfScore' in payload) {
    const rawselfScore = payload.selfScore
    payload.selfScore = typeof rawselfScore === 'number' ? rawselfScore : Number(rawselfScore)
  }
  if ('supervisorScore' in payload) {
    const rawsupervisorScore = payload.supervisorScore
    payload.supervisorScore = typeof rawsupervisorScore === 'number' ? rawsupervisorScore : Number(rawsupervisorScore)
  }
  if ('finalScore' in payload) {
    const rawfinalScore = payload.finalScore
    payload.finalScore = typeof rawfinalScore === 'number' ? rawfinalScore : Number(rawfinalScore)
  }
  if ('assessmentStatus' in payload) {
    const rawassessmentStatus = payload.assessmentStatus
    payload.assessmentStatus = typeof rawassessmentStatus === 'number' ? rawassessmentStatus : Number(rawassessmentStatus)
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
  if (!props.formData?.perfAssessmentId) {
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
