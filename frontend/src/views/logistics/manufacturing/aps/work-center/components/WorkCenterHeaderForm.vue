<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/aps/work-center/components -->
<!-- 文件名称：WorkCenterHeaderForm.vue -->
<!-- 功能描述：工作中心维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form work-center-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="work-center-form__master min-h-0 flex-1 overflow-hidden">
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="work-center-form-tabs"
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
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '工作中心' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.workCenterHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('workCenterCode')"
                name="workCenterCode"
              >
                <a-input
                  v-model:value="formState.workCenterCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('workCenterDescription')"
                name="workCenterDescription"
              >
                <a-textarea
                  v-model:value="formState.workCenterDescription"
                  :placeholder="pi.ph('workCenterDescription')"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('workCenterCategory')"
                name="workCenterCategory"
              >
                <TaktSelect
                  v-model:value="formState.workCenterCategory"
                  dict-type="logistics_manufacturing_work_center_category"
                  :placeholder="pi.ph('workCenterCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('usageCategory')"
                name="usageCategory"
              >
                <TaktSelect
                  v-model:value="formState.usageCategory"
                  dict-type="logistics_manufacturing_work_center_usage_category"
                  :placeholder="pi.ph('usageCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('validFrom')"
                name="validFrom"
              >
                <a-date-picker
                  v-model:value="formState.validFrom"
                  :placeholder="pi.ph('validFrom')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('validTo')"
                name="validTo"
              >
                <a-date-picker
                  v-model:value="formState.validTo"
                  :placeholder="pi.ph('validTo')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('workCenterStatus')"
                name="workCenterStatus"
              >
                <TaktSelect
                  v-model:value="formState.workCenterStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('workCenterStatus')"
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
    </div>
    <!-- 下：子表（弹窗视口约 1/2） -->
    <div
      ref="detailHostRef"
      class="work-center-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <TaktEditableTable
      ref="workCenterLineTableRef"
      v-model="childWorkCenterLineRows"
      :columns="workCenterLineFormColumns"
      :title="workCenterLinePi.self()"
      :add-button-entity="workCenterLinePi.self()"
      id-field="workCenterLineId"
      :default-row="createDefaultWorkCenterLineRow"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :virtual="false"
      :scroll="{ y: detailScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-workCenterCode="{ record }">
        <TaktSelect
          v-model:value="record.workCenterCode"
          api-url="TaktWorkCenterHeaders/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="workCenterLinePi.queryPh('workCenterCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-resourceType="{ record }">
        <TaktSelect
          v-model:value="record.resourceType"
          dict-type="work_center_resource_type"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="workCenterLinePi.ph('resourceType')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-resourceStatus="{ record }">
        <TaktSelect
          v-model:value="record.resourceStatus"
          dict-type="sys_normal_disable"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="workCenterLinePi.ph('resourceStatus')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
    </div>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 工作中心维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/aps/work-center/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import dayjs from 'dayjs'
import type { Rule } from 'ant-design-vue/es/form'
import { useWorkCenterHeaderI18n } from '../composables/useWorkCenterI18n'

/** 实体字段 i18n */
const pi = useWorkCenterHeaderI18n()

import type { WorkCenterHeaderCreate } from '@/types/logistics/manufacturing/aps/workCenterHeader.types'
import { RiQuestionLine } from '@remixicon/vue'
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
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["tenantCode","companyCode","cultureCode","plantCode","numberingRuleCode","workCenterCode","workCenterDescription","workCenterCategory","usageCategory","validFrom","validTo","workCenterStatus","extField","remark"]


import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { useWorkCenterLineI18n } from '../composables/useWorkCenterLineI18n'

const workCenterLinePi = useWorkCenterLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childWorkCenterLineRows = ref<Record<string, unknown>[]>([])
const workCenterLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 子表 workCenterLine 可编辑列 */
const workCenterLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'workCenterCode',
    title: workCenterLinePi.label('workCenterCode'),
    width: 140,
  },
  {
    key: 'numberingRuleCode',
    title: workCenterLinePi.label('numberingRuleCode'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'resourceName',
    title: workCenterLinePi.label('resourceName'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'resourceType',
    title: workCenterLinePi.label('resourceType'),
    width: 140,
  },
  {
    key: 'parallelCapacity',
    title: workCenterLinePi.label('parallelCapacity'),
    width: 140,
  },
  {
    key: 'efficiencyRate',
    title: workCenterLinePi.label('efficiencyRate'),
    width: 140,
  },
  {
    key: 'resourceStatus',
    title: workCenterLinePi.label('resourceStatus'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<WorkCenterHeaderCreate & { workCenterHeaderId?: string }> | null | undefined) {
  const rows_workCenterLine = readUnknownRecordList(copyUnknownRecord(val).lines)
  childWorkCenterLineRows.value = rows_workCenterLine
}

function createDefaultWorkCenterLineRow(): Record<string, unknown> {
  return {
    workCenterCode: '',
    numberingRuleCode: '',
    resourceName: '',
    resourceType: 0,
    parallelCapacity: 0,
    efficiencyRate: 0,
    resourceStatus: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.workCenterHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    lines: workCenterLineTableRef.value?.getRows?.() ?? childWorkCenterLineRows.value.map((rest) => ({
      ...rest,
      tenantCode: tenantStore.tenantCode,
      companyCode: tenantStore.companyCode,
      cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
      plantCode: String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || userStore.userInfo?.relatedPlant || '',
      workCenterHeaderId: isUpdate ? masterId : 0,
    })),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<WorkCenterHeaderCreate & { workCenterHeaderId?: string }> | null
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

import {
  TAKT_TABLE_HEADER_FALLBACK_PX,
  TAKT_TABLE_SCROLL_Y_MIN,
  TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
} from '@/utils/tableScroll'

/** 子表半区宿主（弹窗视口约 1/2） */
const detailHostRef = ref<HTMLElement | null>(null)
/** 子表 scroll.y（半区内扣除标题/表头/汇总） */
const detailScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)
let detailHostResizeObserver: ResizeObserver | null = null

/**
 * 按子表半区实测 scroll.y
 */
function recalcDetailScrollYPx(): void {
  const host = detailHostRef.value
  if (host == null || host.clientHeight <= 0) {
    return
  }
  const tableRoot = host.querySelector('.takt-editable-table') as HTMLElement | null
  const toolbar = tableRoot?.querySelector(':scope > .mb-2') as HTMLElement | null
  const toolbarH = toolbar?.offsetHeight ?? 0
  const sectionPad = 12
  const next = Math.floor(
    host.clientHeight
      - toolbarH
      - sectionPad
      - TAKT_TABLE_HEADER_FALLBACK_PX
      - TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
  )
  detailScrollYPx.value = Math.max(TAKT_TABLE_SCROLL_Y_MIN, next)
}

/** 监听弹窗/半区尺寸变化 */
function bindDetailHostResizeObserver(): void {
  detailHostResizeObserver?.disconnect()
  detailHostResizeObserver = null
  const host = detailHostRef.value
  if (host == null || typeof ResizeObserver === 'undefined') {
    return
  }
  const target =
    (host.closest('.ant-modal-content') as HTMLElement | null)
    ?? (host.closest('.ant-modal-body') as HTMLElement | null)
    ?? host
  detailHostResizeObserver = new ResizeObserver(() => {
    recalcDetailScrollYPx()
  })
  detailHostResizeObserver.observe(target)
  detailHostResizeObserver.observe(host)
}

onMounted(() => {
  void nextTick(() => {
    recalcDetailScrollYPx()
    bindDetailHostResizeObserver()
  })
  if (typeof window !== 'undefined') {
    window.addEventListener('resize', recalcDetailScrollYPx)
  }
})

onBeforeUnmount(() => {
  detailHostResizeObserver?.disconnect()
  detailHostResizeObserver = null
  if (typeof window !== 'undefined') {
    window.removeEventListener('resize', recalcDetailScrollYPx)
  }
})

/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData；用途类别默认 009） */
function buildFormFieldDefaults(): Record<string, string | number> {
  return {
    workCenterCategory: '0003',
    usageCategory: '009',
    validFrom: dayjs().format('YYYY-MM-DD'),
    validTo: '9999-12-31',
    workCenterStatus: 1,
  }
}

/** 写入表单默认值（新增 / resetFields / 弹窗再次打开时） */
function applyFormDefaults(target: Record<string, unknown>) {
  Object.assign(target, buildFormFieldDefaults())
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})


/** 是否编辑态（编码规则取号仅新增） */
const isEditMode = computed(() => !!props.formData?.workCenterHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'workCenterCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 workCenterHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.workCenterHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.lines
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

watch(
  () => props.formData,
  () => {
    void nextTick(() => {
      recalcDetailScrollYPx()
      bindDetailHostResizeObserver()
    })
  },
)


/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.workCenterHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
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
  workCenterCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingCodePreview'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  workCenterDescription: [
    {
      required: true,
      message: pi.ph('workCenterDescription'),
      trigger: 'blur'
    }
  ],
  workCenterCategory: [
    {
      required: true,
      message: pi.ph('workCenterCategory'),
      trigger: 'change'
    }
  ],
  usageCategory: [
    {
      required: true,
      message: pi.ph('usageCategory'),
      trigger: 'change'
    }
  ],
  validFrom: [
    {
      required: true,
      message: pi.ph('validFrom'),
      trigger: 'change'
    }
  ],
  validTo: [
    {
      required: true,
      message: pi.ph('validTo'),
      trigger: 'change'
    }
  ],
  workCenterStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('workCenterStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('workCenterStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await workCenterLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('workCenterStatus' in payload) {
    const rawworkCenterStatus = payload.workCenterStatus
    if (rawworkCenterStatus === undefined || rawworkCenterStatus === null || rawworkCenterStatus === '') {
      delete payload.workCenterStatus
    } else {
      const numworkCenterStatus = typeof rawworkCenterStatus === 'number' ? rawworkCenterStatus : Number(rawworkCenterStatus)
      if (Number.isFinite(numworkCenterStatus)) payload.workCenterStatus = numworkCenterStatus
      else delete payload.workCenterStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.workCenterHeaderId) {
    payload.workCenterHeaderId = props.formData.workCenterHeaderId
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
  applyScopeDefaults(formState, !props.formData?.workCenterHeaderId)
  childWorkCenterLineRows.value = []
  workCenterLineTableRef.value?.resetRows?.()
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.work-center-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

/* 无 Tabs 时主表半区直接滚动 */
.work-center-form__master > div {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.work-center-form__master :deep(.work-center-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.work-center-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.work-center-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.work-center-form__master :deep(.ant-tabs-content),
.work-center-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
