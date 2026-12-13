<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/sop/sop-exec-scan/components -->
<!-- 文件名称：SopExecScanForm.vue -->
<!-- 功能描述：SOP 工位执行追溯实体子表 sopExecScan 独立 CRUD 弹窗表单；defineExpose validate/getValues/resetFields。由 generate-vue-header-line-from-api.cjs 生成，风格与主表 *-form 一致 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form sop-exec-scan-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <a-tabs
      v-model:active-key="activeTab"
      class="sop-exec-scan-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo')"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.execid')"
                name="sopExecHeaderId"
              >
                <a-input
                  v-model:value="formState.sopExecHeaderId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.execid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.execstepid')"
                name="execStepId"
              >
                <a-input
                  v-model:value="formState.execStepId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.execstepid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.stepid')"
                name="sopDocStepId"
              >
                <a-input
                  v-model:value="formState.sopDocStepId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.stepid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.scannedbarcode')"
                name="scannedBarcode"
              >
                <a-input
                  v-model:value="formState.scannedBarcode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.scannedbarcode') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.expectedmaterialcode')"
                name="expectedMaterialCode"
              >
                <a-input
                  v-model:value="formState.expectedMaterialCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.expectedmaterialcode') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.sopExecScanId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.scanresult')"
                name="scanResult"
              >
                <TaktSelect
                  v-model:value="formState.scanResult"
                  dict-type="logistics_manufacturing_sop_scan_result"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecscan.scanresult') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.matchmessage')"
                name="matchMessage"
              >
                <a-input
                  v-model:value="formState.matchMessage"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.matchmessage') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecscan.scannedat')"
                name="scannedAt"
              >
                <a-input
                  v-model:value="formState.scannedAt"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.scannedat') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="t('common.page.entity.plantcode')" name="plantCode">
                <a-input
                  v-model:value="formState.plantCode"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.plantcode') })"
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
            <a-col :span="24">
              <a-form-item :label="t('common.page.entity.culturecode')" name="cultureCode">
                <TaktSelect
                  v-model:value="formState.cultureCode"
                  dict-type="sys_culture_code"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.culturecode') })"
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
            <a-col :span="24">
              <a-form-item :label="t('common.page.entity.remark')" name="remark">
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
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
    </a-tabs>
  </a-form>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
/**
 * SOP 工位执行追溯实体子表 sopExecScan 维护表单 · 由 generate-vue-header-line-from-api.cjs 生成
 * @module views/logistics/manufacturing/sop/sop-exec-scan/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import type { SopExecScanCreate } from '@/types/logistics/manufacturing/sop/sopExecScan.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'

/** i18n 翻译函数 */
const { t } = useI18n()
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["sopExecHeaderId","execStepId","sopDocStepId","scannedBarcode","expectedMaterialCode","scanResult","matchMessage","scannedAt","plantCode","tenantCode","companyCode","cultureCode","extField","remark"]

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<SopExecScanCreate & { sopExecScanId?: string }> | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
  /** 主表选中行 Id（Create/Update 提交时写入外键） */
  masterId?: string
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
  masterId: '',
})

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, unknown>>({})
/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  scanResult: 1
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 sopExecScanId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.sopExecScanId) {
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
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  sopExecHeaderId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.execid') }),
      trigger: 'blur'
    }
  ],
  sopDocStepId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.stepid') }),
      trigger: 'blur'
    }
  ],
  scannedBarcode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.scannedbarcode') }),
      trigger: 'blur'
    }
  ],
  scanResult: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.sopexecscan.scanresult') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.sopexecscan.scanresult') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  scannedAt: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecscan.scannedat') }),
      trigger: 'blur'
    }
  ],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO（含主表外键 sopExecHeaderId） */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('scanResult' in payload) {
    const rawscanResult = payload.scanResult
    payload.scanResult = typeof rawscanResult === 'number' ? rawscanResult : Number(rawscanResult)
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  payload.sopExecHeaderId = props.masterId
  return payload
}

/** 重置表单（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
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
