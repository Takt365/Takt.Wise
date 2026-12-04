<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/sop/sop-argument/components -->
<!-- 文件名称：ExecForm.vue -->
<!-- 功能描述：SOP 工位执行追溯实体维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form exec-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <a-tabs
      v-model:active-key="activeTab"
      class="exec-form-tabs"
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
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.productionorderid')"
                name="productionOrderId"
              >
                <a-input
                  v-model:value="formState.productionOrderId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.productionorderid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.workorderCode')"
                name="workOrderCode"
              >
                <a-input
                  v-model:value="formState.workOrderCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.workorderCode') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.serialnumber')"
                name="serialNumber"
              >
                <a-input
                  v-model:value="formState.serialNumber"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.serialnumber') })"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.materialcode')"
                name="materialCode"
              >
                <a-input
                  v-model:value="formState.materialCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.materialcode') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                  :disabled="!!formData?.sopExecHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.routingitemid')"
                name="routingLineId"
              >
                <a-input
                  v-model:value="formState.routingLineId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.routingitemid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.processsegmenttype')"
                name="processSegmentType"
              >
                <TaktSelect
                  v-model:value="formState.processSegmentType"
                  dict-type="logistics_manufacturing_process_segment_type"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.processsegmenttype') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.workstationid')"
                name="workstationId"
              >
                <a-input
                  v-model:value="formState.workstationId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.workstationid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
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
                :label="t('entity.sopexecheader.employeeid')"
                name="employeeHeaderId"
              >
                <a-input
                  v-model:value="formState.employeeHeaderId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.employeeid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.sopid')"
                name="sopDocHeaderId"
              >
                <a-input
                  v-model:value="formState.sopDocHeaderId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.sopid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.revisionid')"
                name="sopDocRevisionId"
              >
                <a-input
                  v-model:value="formState.sopDocRevisionId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.revisionid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.revision')"
                name="revision"
              >
                <a-input
                  v-model:value="formState.revision"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.revision') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.startedat')"
                name="startedAt"
              >
                <a-input
                  v-model:value="formState.startedAt"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.startedat') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.endedat')"
                name="endedAt"
              >
                <a-input
                  v-model:value="formState.endedAt"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.endedat') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.selfcheckresult')"
                name="selfCheckResult"
              >
                <TaktSelect
                  v-model:value="formState.selfCheckResult"
                  dict-type="logistics_manufacturing_sop_check_result"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.selfcheckresult') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.execstatus')"
                name="execStatus"
              >
                <TaktSelect
                  v-model:value="formState.execStatus"
                  dict-type="logistics_manufacturing_sop_exec_status"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.execstatus') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.sopexecheader.currentstepid')"
                name="currentSopDocStepId"
              >
                <a-input
                  v-model:value="formState.currentSopDocStepId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.currentstepid') })"
                  show-count
                  :maxlength="20"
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
    <!-- 下：子表 arguments -->
    <TaktEditableTable
      ref="sopArgumentTableRef"
      v-model="childSopArgumentRows"
      :columns="sopArgumentFormColumns"
      :title="t('entity.sopexecargument._self')"
      :add-button-entity="t('entity.sopexecargument._self')"
      id-field="sopExecArgumentId"
      :default-row="createDefaultSopArgumentRow"
      :disabled="loading"
      section-border
    />
  </a-form>
</template>

<script setup lang="ts">
/**
 * SOP 工位执行追溯实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/sop/sop-argument/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import type { SopExecCreate } from '@/types/logistics/manufacturing/sop/execHeader.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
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
const formFields = ["tenantCode","companyCode","cultureCode","productionOrderId","workOrderCode","serialNumber","materialCode","routingLineId","processSegmentType","workstationId","employeeHeaderId","sopDocHeaderId","sopDocRevisionId","revision","startedAt","endedAt","selfCheckResult","execStatus","currentSopDocStepId","extField","remark"]

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'

const childSopArgumentRows = ref<Record<string, unknown>[]>([])
const sopArgumentTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 子表 sopExecArgument 可编辑列 */
const sopArgumentFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'sopExecHeaderId',
    title: t('entity.sopexecargument.execid'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'execStepId',
    title: t('entity.sopexecargument.execstepid'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: t('common.page.form.placeholder.optional', { field: t('entity.sopexecargument.execstepid') }),
  },
  {
    key: 'routingLineArgumentId',
    title: t('entity.sopexecargument.routinglineargumentid'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: t('common.page.form.placeholder.optional', { field: t('entity.sopexecargument.routinglineargumentid') }),
  },
  {
    key: 'paramCode',
    title: t('entity.sopexecargument.paramcode'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'actualValue',
    title: t('entity.sopexecargument.actualvalue'),
    editor: 'inputNumber',
    width: 140,
  },
  {
    key: 'isOutOfRange',
    title: t('entity.sopexecargument.isoutofrange'),
    editor: 'inputNumber',
    width: 140,
  },
  {
    key: 'recordedAt',
    title: t('entity.sopexecargument.recordedat'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'extField',
    title: t('common.page.entity.extfield'),
    editor: 'textarea',
    rows: 2,
    placeholder: t('common.page.form.placeholder.optional', { field: t('common.page.entity.extfield') }),
    width: 140,
  }])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<SopExecCreate & { sopExecHeaderId?: string }> | null | undefined) {
  childSopArgumentRows.value = readUnknownRecordList(copyUnknownRecord(val).arguments)
}

function createDefaultSopArgumentRow(): Record<string, unknown> {
  return {
    sopExecHeaderId: '',
    execStepId: '',
    routingLineArgumentId: '',
    paramCode: '',
    actualValue: 0,
    isOutOfRange: 0,
    recordedAt: '',
    extField: '',
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.sopExecHeaderId ?? ''
  return {
    ...formState,
    arguments: sopArgumentTableRef.value?.getRows?.() ?? childSopArgumentRows.value.map((rest) => ({
      ...rest,
      tenantCode: tenantStore.tenantCode,
      companyCode: tenantStore.companyCode,
      cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
      sopExecHeaderId: masterId,
    })),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<SopExecCreate & { sopExecHeaderId?: string }> | null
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
  processSegmentType: 1,
  selfCheckResult: 1,
  execStatus: 1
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 sopExecHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.sopExecHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.arguments
      applyScopeDefaults(next)
      Object.assign(formState, next)
    syncChildRowsFromFormData(val)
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
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture] as const,
  () => {
    const isCreate = !props.formData?.sopExecHeaderId
    if (isCreate) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  workOrderCode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.workorderCode') }),
      trigger: 'blur'
    }
  ],
  materialCode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.materialcode') }),
      trigger: 'blur'
    }
  ],
  routingLineId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.routingitemid') }),
      trigger: 'blur'
    }
  ],
  processSegmentType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.processsegmenttype') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.processsegmenttype') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  workstationId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.workstationid') }),
      trigger: 'blur'
    }
  ],
  employeeHeaderId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.employeeid') }),
      trigger: 'blur'
    }
  ],
  sopDocHeaderId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.sopid') }),
      trigger: 'blur'
    }
  ],
  sopDocRevisionId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.revisionid') }),
      trigger: 'blur'
    }
  ],
  revision: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.revision') }),
      trigger: 'blur'
    }
  ],
  cultureCode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.culturecode') }),
      trigger: 'blur'
    }
  ],
  startedAt: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.sopexecheader.startedat') }),
      trigger: 'blur'
    }
  ],
  execStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.execstatus') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.sopexecheader.execstatus') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await sopArgumentTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('processSegmentType' in payload) {
    const rawprocessSegmentType = payload.processSegmentType
    payload.processSegmentType = typeof rawprocessSegmentType === 'number' ? rawprocessSegmentType : Number(rawprocessSegmentType)
  }
  if ('selfCheckResult' in payload) {
    const rawselfCheckResult = payload.selfCheckResult
    payload.selfCheckResult = typeof rawselfCheckResult === 'number' ? rawselfCheckResult : Number(rawselfCheckResult)
  }
  if ('execStatus' in payload) {
    const rawexecStatus = payload.execStatus
    payload.execStatus = typeof rawexecStatus === 'number' ? rawexecStatus : Number(rawexecStatus)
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
  applyScopeDefaults(formState, !props.formData?.sopExecHeaderId)
  childSopArgumentRows.value = []
  sopArgumentTableRef.value?.resetRows?.()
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
