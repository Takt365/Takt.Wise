<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/engineering-change/source-ec/components -->
<!-- 文件名称：SourceEcLineForm.vue -->
<!-- 功能描述：设变来源明细列表子表 sourceEcLine 独立 CRUD 弹窗表单；defineExpose validate/getValues/resetFields。由 generate-vue-header-line-from-api.cjs 生成，风格与主表 *-form 一致 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form source-ec-detail-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="source-ec-detail-form-tabs"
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
                :label="pi.label('lineNumber')"
                name="lineNumber"
              >
                <a-input-number
                  v-model:value="formState.lineNumber"
                  :placeholder="pi.ph('lineNumber')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceRootMaterialCode')"
                name="sourceRootMaterialCode"
              >
                <a-input
                  v-model:value="formState.sourceRootMaterialCode"
                  :placeholder="pi.ph('sourceRootMaterialCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceParentMaterialCode')"
                name="sourceParentMaterialCode"
              >
                <a-input
                  v-model:value="formState.sourceParentMaterialCode"
                  :placeholder="pi.ph('sourceParentMaterialCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceOldMaterialCode')"
                name="sourceOldMaterialCode"
              >
                <a-input
                  v-model:value="formState.sourceOldMaterialCode"
                  :placeholder="pi.ph('sourceOldMaterialCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.sourceEcLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceOldMaterialDescription')"
                name="sourceOldMaterialDescription"
              >
                <a-input
                  v-model:value="formState.sourceOldMaterialDescription"
                  :placeholder="pi.ph('sourceOldMaterialDescription')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceOldUsageQuantity')"
                name="sourceOldUsageQuantity"
              >
                <a-input-number
                  v-model:value="formState.sourceOldUsageQuantity"
                  :placeholder="pi.ph('sourceOldUsageQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceOldItemPosition')"
                name="sourceOldItemPosition"
              >
                <a-input
                  v-model:value="formState.sourceOldItemPosition"
                  :placeholder="pi.ph('sourceOldItemPosition')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceNewMaterialCode')"
                name="sourceNewMaterialCode"
              >
                <a-input
                  v-model:value="formState.sourceNewMaterialCode"
                  :placeholder="pi.ph('sourceNewMaterialCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.sourceEcLineId"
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
                :label="pi.label('sourceNewMaterialDescription')"
                name="sourceNewMaterialDescription"
              >
                <a-input
                  v-model:value="formState.sourceNewMaterialDescription"
                  :placeholder="pi.ph('sourceNewMaterialDescription')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceNewUsageQuantity')"
                name="sourceNewUsageQuantity"
              >
                <a-input-number
                  v-model:value="formState.sourceNewUsageQuantity"
                  :placeholder="pi.ph('sourceNewUsageQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceNewItemPosition')"
                name="sourceNewItemPosition"
              >
                <a-input
                  v-model:value="formState.sourceNewItemPosition"
                  :placeholder="pi.ph('sourceNewItemPosition')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceBomCode')"
                name="sourceBomCode"
              >
                <a-input
                  v-model:value="formState.sourceBomCode"
                  :placeholder="pi.ph('sourceBomCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.sourceEcLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceCompatibility')"
                name="sourceCompatibility"
              >
                <a-input
                  v-model:value="formState.sourceCompatibility"
                  :placeholder="pi.ph('sourceCompatibility')"
                  show-count
                  :maxlength="4"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('source2ndVendor')"
                name="source2ndVendor"
              >
                <TaktSelect
                  v-model:value="formState.source2ndVendor"
                  dict-type="logistics_manufacturing_ec_2nd_vendor"
                  :placeholder="pi.ph('source2ndVendor')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceInstruction')"
                name="sourceInstruction"
              >
                <TaktSelect
                  v-model:value="formState.sourceInstruction"
                  dict-type="logistics_manufacturing_ec_source_instruction"
                  :placeholder="pi.ph('sourceInstruction')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceOldPartDisposition')"
                name="sourceOldPartDisposition"
              >
                <TaktSelect
                  v-model:value="formState.sourceOldPartDisposition"
                  dict-type="logistics_manufacturing_ec_old_part_disposition"
                  :placeholder="pi.ph('sourceOldPartDisposition')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('sourceBomValidFrom')"
                name="sourceBomValidFrom"
              >
                <a-date-picker
                  v-model:value="formState.sourceBomValidFrom"
                  :placeholder="pi.ph('sourceBomValidFrom')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isObsolete')"
                name="isObsolete"
              >
                <TaktSelect
                  v-model:value="formState.isObsolete"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isObsolete')"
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
          </a-row>
        </div>
      </a-tab-pane>
    </TaktFormTabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 设变来源明细列表子表 sourceEcLine 维护表单 · 由 generate-vue-header-line-from-api.cjs 生成
 * @module views/logistics/manufacturing/engineering-change/source-ec/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useSourceEcLineI18n } from '../composables/useSourceEcLineI18n'

/** 实体字段 i18n */
const pi = useSourceEcLineI18n()

import type { SourceEcLineCreate } from '@/types/logistics/manufacturing/engineering-change/sourceEcLine.types'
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
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["plantCode","lineNumber","sourceRootMaterialCode","sourceParentMaterialCode","sourceOldMaterialCode","sourceOldMaterialDescription","sourceOldUsageQuantity","sourceOldItemPosition","sourceNewMaterialCode","sourceNewMaterialDescription","sourceNewUsageQuantity","sourceNewItemPosition","sourceBomCode","sourceCompatibility","source2ndVendor","sourceInstruction","sourceOldPartDisposition","sourceBomValidFrom","isObsolete","tenantCode","companyCode","cultureCode"]

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<SourceEcLineCreate & { sourceEcLineId?: string }> | null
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 sourceEcLineId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.sourceEcLineId) {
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
    if (!props.formData?.sourceEcLineId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  lineNumber: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('lineNumber'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('lineNumber'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  sourceRootMaterialCode: [
    {
      required: true,
      message: pi.ph('sourceRootMaterialCode'),
      trigger: 'blur'
    }
  ],
  sourceParentMaterialCode: [
    {
      required: true,
      message: pi.ph('sourceParentMaterialCode'),
      trigger: 'blur'
    }
  ],
  isObsolete: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isObsolete'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isObsolete'))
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

/** 映射为 Create/Update DTO（含主表外键 sourceEcHeaderId） */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('lineNumber' in payload) {
    const rawlineNumber = payload.lineNumber
    if (rawlineNumber === undefined || rawlineNumber === null || rawlineNumber === '') {
      delete payload.lineNumber
    } else {
      const numlineNumber = typeof rawlineNumber === 'number' ? rawlineNumber : Number(rawlineNumber)
      if (Number.isFinite(numlineNumber)) payload.lineNumber = numlineNumber
      else delete payload.lineNumber
    }
  }
  if ('sourceOldUsageQuantity' in payload) {
    const rawsourceOldUsageQuantity = payload.sourceOldUsageQuantity
    if (rawsourceOldUsageQuantity === undefined || rawsourceOldUsageQuantity === null || rawsourceOldUsageQuantity === '') {
      delete payload.sourceOldUsageQuantity
    } else {
      const numsourceOldUsageQuantity = typeof rawsourceOldUsageQuantity === 'number' ? rawsourceOldUsageQuantity : Number(rawsourceOldUsageQuantity)
      if (Number.isFinite(numsourceOldUsageQuantity)) payload.sourceOldUsageQuantity = numsourceOldUsageQuantity
      else delete payload.sourceOldUsageQuantity
    }
  }
  if ('sourceNewUsageQuantity' in payload) {
    const rawsourceNewUsageQuantity = payload.sourceNewUsageQuantity
    if (rawsourceNewUsageQuantity === undefined || rawsourceNewUsageQuantity === null || rawsourceNewUsageQuantity === '') {
      delete payload.sourceNewUsageQuantity
    } else {
      const numsourceNewUsageQuantity = typeof rawsourceNewUsageQuantity === 'number' ? rawsourceNewUsageQuantity : Number(rawsourceNewUsageQuantity)
      if (Number.isFinite(numsourceNewUsageQuantity)) payload.sourceNewUsageQuantity = numsourceNewUsageQuantity
      else delete payload.sourceNewUsageQuantity
    }
  }
  if ('isObsolete' in payload) {
    const rawisObsolete = payload.isObsolete
    if (rawisObsolete === undefined || rawisObsolete === null || rawisObsolete === '') {
      delete payload.isObsolete
    } else {
      const numisObsolete = typeof rawisObsolete === 'number' ? rawisObsolete : Number(rawisObsolete)
      if (Number.isFinite(numisObsolete)) payload.isObsolete = numisObsolete
      else delete payload.isObsolete
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }
  if (props.formData?.sourceEcLineId) {
    payload.sourceEcLineId = props.formData.sourceEcLineId
  }
  payload.sourceEcHeaderId = props.masterId
  // 主表冗余码/名：左侧选中行回填（后端 Stamp 仍按主表 FK 兜底；不限人事）
  const masterRow = props.masterRow as Record<string, unknown> | null | undefined
  if (masterRow) {
    const masterCode = masterRow.sourceEcCode ?? masterRow.SourceEcCode
    const masterName = masterRow.sourceEcHeaderName ?? masterRow.SourceEcHeaderName
    if (masterCode != null && masterCode !== '' && !payload.sourceEcCode) {
      payload.sourceEcCode = masterCode
    }
    if (masterName != null && masterName !== '' && !payload.sourceEcHeaderName) {
      payload.sourceEcHeaderName = masterName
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
  if (!props.formData?.sourceEcLineId) {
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
