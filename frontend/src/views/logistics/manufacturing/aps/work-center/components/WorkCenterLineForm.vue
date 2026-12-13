<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/aps/work-center/components -->
<!-- 文件名称：WorkCenterLineForm.vue -->
<!-- 功能描述：工作中心子表 workCenterLine 独立 CRUD 弹窗表单；defineExpose validate/getValues/resetFields。由 generate-vue-header-line-from-api.cjs 生成，风格与主表 *Form 一致 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form work-center-line-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="work-center-line-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/2)'"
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
                :label="pi.label('workCenterCode')"
                name="workCenterCode"
              >
                <TaktSelect
                  v-model:value="formState.workCenterCode"
                  api-url="TaktWorkCenterHeaders/options"
                  :placeholder="pi.ph('workCenterCode')"
                  :disabled="!!formData?.workCenterLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '工作中心' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.workCenterLineId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('resourceName')"
                name="resourceName"
              >
                <a-input
                  v-model:value="formState.resourceName"
                  :placeholder="pi.ph('resourceName')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('resourceType')"
                name="resourceType"
              >
                <TaktSelect
                  v-model:value="formState.resourceType"
                  dict-type="work_center_resource_type"
                  :placeholder="pi.ph('resourceType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('parallelCapacity')"
                name="parallelCapacity"
              >
                <a-input-number
                  v-model:value="formState.parallelCapacity"
                  :placeholder="pi.ph('parallelCapacity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('efficiencyRate')"
                name="efficiencyRate"
              >
                <a-input-number
                  v-model:value="formState.efficiencyRate"
                  :placeholder="pi.ph('efficiencyRate')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('resourceStatus')"
                name="resourceStatus"
              >
                <TaktSelect
                  v-model:value="formState.resourceStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('resourceStatus')"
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
            <a-col :span="12">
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
                  :rows="4"
                  show-count
                  :maxlength="500"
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
import { RiQuestionLine } from '@remixicon/vue'
/**
 * 工作中心子表 workCenterLine 维护表单 · 由 generate-vue-header-line-from-api.cjs 生成
 * @module views/logistics/manufacturing/aps/work-center/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useWorkCenterLineI18n } from '../composables/useWorkCenterLineI18n'

/** 实体字段 i18n */
const pi = useWorkCenterLineI18n()

import type { WorkCenterLineCreate } from '@/types/logistics/manufacturing/aps/workCenterLine.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'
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
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["plantCode","workCenterCode","numberingRuleCode","resourceName","resourceType","parallelCapacity","efficiencyRate","resourceStatus","tenantCode","companyCode","cultureCode","extField","remark"]



/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<WorkCenterLineCreate & { workCenterLineId?: string }> | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
  /** 主表选中行 Id（Create/Update 提交时写入外键） */
  masterId?: string
  /** 主表选中行快照（冗余 {主表}Code/Name、plantCode 等，供 Stamp 前前端回填） */
  masterRow?: Record<string, unknown> | null
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
  masterId: '',
  masterRow: null,
})

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, unknown>>({})
/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  resourceStatus: 1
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


/** 是否编辑态（编码规则取号仅新增） */
const isEditMode = computed(() => !!props.formData?.workCenterLineId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'resourceCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 workCenterLineId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.workCenterLineId) {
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
    if (!props.formData?.workCenterLineId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  workCenterCode: [
    {
      required: true,
      message: pi.ph('workCenterCode'),
      trigger: 'change'
    }
  ],
  numberingRuleCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingRuleRequired'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  resourceName: [
    {
      required: true,
      message: pi.ph('resourceName'),
      trigger: 'blur'
    }
  ],
  resourceType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('resourceType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('resourceType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  parallelCapacity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('parallelCapacity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('parallelCapacity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  efficiencyRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('efficiencyRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('efficiencyRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  resourceStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('resourceStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('resourceStatus'))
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

/** 映射为 Create/Update DTO（含主表外键 workCenterHeaderId） */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('resourceType' in payload) {
    const rawresourceType = payload.resourceType
    if (rawresourceType === undefined || rawresourceType === null || rawresourceType === '') {
      delete payload.resourceType
    } else {
      const numresourceType = typeof rawresourceType === 'number' ? rawresourceType : Number(rawresourceType)
      if (Number.isFinite(numresourceType)) payload.resourceType = numresourceType
      else delete payload.resourceType
    }
  }
  if ('parallelCapacity' in payload) {
    const rawparallelCapacity = payload.parallelCapacity
    if (rawparallelCapacity === undefined || rawparallelCapacity === null || rawparallelCapacity === '') {
      delete payload.parallelCapacity
    } else {
      const numparallelCapacity = typeof rawparallelCapacity === 'number' ? rawparallelCapacity : Number(rawparallelCapacity)
      if (Number.isFinite(numparallelCapacity)) payload.parallelCapacity = numparallelCapacity
      else delete payload.parallelCapacity
    }
  }
  if ('efficiencyRate' in payload) {
    const rawefficiencyRate = payload.efficiencyRate
    if (rawefficiencyRate === undefined || rawefficiencyRate === null || rawefficiencyRate === '') {
      delete payload.efficiencyRate
    } else {
      const numefficiencyRate = typeof rawefficiencyRate === 'number' ? rawefficiencyRate : Number(rawefficiencyRate)
      if (Number.isFinite(numefficiencyRate)) payload.efficiencyRate = numefficiencyRate
      else delete payload.efficiencyRate
    }
  }
  if ('resourceStatus' in payload) {
    const rawresourceStatus = payload.resourceStatus
    if (rawresourceStatus === undefined || rawresourceStatus === null || rawresourceStatus === '') {
      delete payload.resourceStatus
    } else {
      const numresourceStatus = typeof rawresourceStatus === 'number' ? rawresourceStatus : Number(rawresourceStatus)
      if (Number.isFinite(numresourceStatus)) payload.resourceStatus = numresourceStatus
      else delete payload.resourceStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.workCenterLineId) {
    payload.workCenterLineId = props.formData.workCenterLineId
    delete payload.numberingRuleCode
  }
  payload.workCenterHeaderId = props.masterId
  // 主表冗余码/名：左侧选中行回填（后端 Stamp 仍按主表 FK 兜底；不限人事）
  const masterRow = props.masterRow as Record<string, unknown> | null | undefined
  if (masterRow) {
    const masterCode = masterRow.workCenterHeaderCode ?? masterRow.WorkCenterHeaderCode
    const masterName = masterRow.workCenterHeaderName ?? masterRow.WorkCenterHeaderName
    if (masterCode != null && masterCode !== '' && !payload.workCenterHeaderCode) {
      payload.workCenterHeaderCode = masterCode
    }
    if (masterName != null && masterName !== '' && !payload.workCenterHeaderName) {
      payload.workCenterHeaderName = masterName
    }
    const masterPlant = masterRow.plantCode ?? masterRow.PlantCode
    if (masterPlant != null && masterPlant !== '' && !payload.plantCode) {
      payload.plantCode = masterPlant
    }
    const masterCulture = masterRow.cultureCode ?? masterRow.CultureCode
    if (masterCulture != null && masterCulture !== '' && !payload.cultureCode) {
      payload.cultureCode = masterCulture
    }
  }
  return payload
}

/** 重置表单（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.workCenterLineId) {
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
