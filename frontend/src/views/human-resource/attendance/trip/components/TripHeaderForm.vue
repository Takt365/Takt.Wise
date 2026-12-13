<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/human-resource/attendance/trip/components -->
<!-- 文件名称：TripHeaderForm.vue -->
<!-- 功能描述：出差申请主表维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form trip-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="trip-form__master min-h-0 flex-1 overflow-hidden">
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="trip-form-tabs"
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
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '出差管理' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.tripHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('tripCode')"
                name="tripCode"
              >
                <a-input
                  v-model:value="formState.tripCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('deptId')"
                name="deptId"
              >
                <TaktSelect
                  v-model:value="formState.deptId"
                  api-url="TaktDepts/tree-options"
                  :placeholder="pi.ph('deptId')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('deptName')"
                name="deptName"
              >
                <a-input
                  v-model:value="formState.deptName"
                  :placeholder="pi.ph('deptName')"
                  show-count
                  :maxlength="100"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('tripType')"
                name="tripType"
              >
                <TaktSelect
                  v-model:value="formState.tripType"
                  dict-type="humanresource_attendance_trip_type"
                  :placeholder="pi.ph('tripType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('destination')"
                name="destination"
              >
                <a-input
                  v-model:value="formState.destination"
                  :placeholder="pi.ph('destination')"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('startDate')"
                name="startDate"
              >
                <a-date-picker
                  v-model:value="formState.startDate"
                  :placeholder="pi.ph('startDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('endDate')"
                name="endDate"
              >
                <a-date-picker
                  v-model:value="formState.endDate"
                  :placeholder="pi.ph('endDate')"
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
                :label="pi.label('plannedDays')"
                name="plannedDays"
              >
                <a-input-number
                  v-model:value="formState.plannedDays"
                  :placeholder="pi.ph('plannedDays')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('totalEmployees')"
                name="totalEmployees"
              >
                <a-input-number
                  v-model:value="formState.totalEmployees"
                  :placeholder="pi.ph('totalEmployees')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('reason')"
                name="reason"
              >
                <a-input
                  v-model:value="formState.reason"
                  :placeholder="pi.ph('reason')"
                  show-count
                  :maxlength="500"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('handlingBy')"
                name="handlingBy"
              >
                <TaktSelect
                  v-model:value="formState.handlingBy"
                  api-url="TaktEmployeeHeaders/options"
                  :placeholder="pi.ph('handlingBy')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('handlingByName')"
                name="handlingByName"
              >
                <a-input
                  v-model:value="formState.handlingByName"
                  :placeholder="pi.ph('handlingByName')"
                  show-count
                  :maxlength="80"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('handlingAt')"
                name="handlingAt"
              >
                <a-date-picker
                  v-model:value="formState.handlingAt"
                  :placeholder="pi.ph('handlingAt')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('handlingComment')"
                name="handlingComment"
              >
                <a-input
                  v-model:value="formState.handlingComment"
                  :placeholder="pi.ph('handlingComment')"
                  show-count
                  :maxlength="500"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('tripStatus')"
                name="tripStatus"
              >
                <TaktSelect
                  v-model:value="formState.tripStatus"
                  dict-type="sys_approval_status"
                  :placeholder="pi.ph('tripStatus')"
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
            <a-col :span="24">
              <a-form-item :label="pi.label('approvalStatus')" name="approvalStatus">
                <TaktSelect
                  v-model:value="formState.approvalStatus"
                  dict-type="sys_approval_status"
                  :placeholder="pi.ph('approvalStatus')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('flowInstanceId')" name="flowInstanceId">
                <a-input
                  v-model:value="formState.flowInstanceId"
                  :placeholder="pi.ph('flowInstanceId')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('initiatorId')" name="initiatorId">
                <a-input
                  v-model:value="formState.initiatorId"
                  :placeholder="pi.ph('initiatorId')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('initiatedAt')" name="initiatedAt">
                <a-date-picker
                  v-model:value="formState.initiatedAt"
                  class="w-full"
                  show-time
                  value-format="YYYY-MM-DD HH:mm:ss"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('approvalOpinion')" name="approvalOpinion">
                <a-textarea
                  v-model:value="formState.approvalOpinion"
                  :placeholder="pi.ph('approvalOpinion')"
                  :rows="4"
                  show-count
                  :maxlength="500"
                  allow-clear
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('approvedBy')" name="approvedBy">
                <a-input
                  v-model:value="formState.approvedBy"
                  :placeholder="pi.ph('approvedBy')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('approvedAt')" name="approvedAt">
                <a-date-picker
                  v-model:value="formState.approvedAt"
                  class="w-full"
                  show-time
                  value-format="YYYY-MM-DD HH:mm:ss"
                  disabled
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
      class="trip-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <TaktEditableTable
      ref="tripLineTableRef"
      v-model="childTripLineRows"
      :columns="tripLineFormColumns"
      :title="tripLinePi.self()"
      :add-button-entity="tripLinePi.self()"
      id-field="tripLineId"
      :default-row="createDefaultTripLineRow"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :virtual="false"
      :scroll="{ y: detailScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-employeeHeaderId="{ record }">
        <TaktSelect
          v-model:value="record.employeeHeaderId"
          api-url="TaktEmployeeHeaders/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="tripLinePi.queryPh('employeeHeaderId', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-isObsolete="{ record }">
        <TaktSelect
          v-model:value="record.isObsolete"
          dict-type="sys_yes_no"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="tripLinePi.ph('isObsolete')"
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
 * 出差申请主表维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/human-resource/attendance/trip/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useTripHeaderI18n } from '../composables/useTripI18n'

/** 实体字段 i18n */
const pi = useTripHeaderI18n()

import type { TripHeaderCreate } from '@/types/human-resource/attendance/tripHeader.types'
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
const formFields = ["plantCode","numberingRuleCode","tripCode","deptId","deptName","tripType","destination","startDate","endDate","plannedDays","totalEmployees","reason","handlingBy","handlingByName","handlingAt","handlingComment","tripStatus","tenantCode","companyCode","cultureCode","extField","remark","approvalStatus","flowInstanceId","initiatorId","initiatedAt","approvalOpinion","approvedBy","approvedAt"]


import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { useTripLineI18n } from '../composables/useTripLineI18n'

const tripLinePi = useTripLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childTripLineRows = ref<Record<string, unknown>[]>([])
const tripLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedTripLineRow(row: Record<string, unknown>): boolean {
  const id = row.tripLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextTripLineLineNumber(): number {
  const rows = tripLineTableRef.value?.getRows?.() ?? childTripLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 tripLine 可编辑列 */
const tripLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'lineNumber',
    title: tripLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'employeeHeaderId',
    title: tripLinePi.label('employeeHeaderId'),
    width: 140,
  },
  {
    key: 'isObsolete',
    title: tripLinePi.label('isObsolete'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<TripHeaderCreate & { tripHeaderId?: string }> | null | undefined) {
  const rows_tripLine = readUnknownRecordList(copyUnknownRecord(val).lines)
  childTripLineRows.value = rows_tripLine
}

function createDefaultTripLineRow(): Record<string, unknown> {
  return {
    lineNumber: allocateNextTripLineLineNumber(),
    employeeHeaderId: '',
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.tripHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    lines: tripLineTableRef.value?.getRows?.() ?? childTripLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        plantCode: String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || userStore.userInfo?.relatedPlant || '',
        // 新增态外键须为 0；空串会导致 long 绑定 ModelState 400
        tripHeaderId: isUpdate ? masterId : 0,
      }
      if (isUpdate && isPersistedTripLineRow(row)) {
        normalized.tripLineId = row.tripLineId
      } else {
        delete normalized.tripLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<TripHeaderCreate & { tripHeaderId?: string }> | null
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

/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  tripType: 0,
  tripStatus: 0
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
const isEditMode = computed(() => !!props.formData?.tripHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'tripCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 tripHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.tripHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.lines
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
    if (!props.formData?.tripHeaderId) {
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
  tripCode: [{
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
  deptId: [
    {
      required: true,
      message: pi.ph('deptId'),
      trigger: 'change'
    }
  ],
  tripType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('tripType'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('tripType'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  destination: [
    {
      required: true,
      message: pi.ph('destination'),
      trigger: 'blur'
    }
  ],
  startDate: [
    {
      required: true,
      message: pi.ph('startDate'),
      trigger: 'change'
    }
  ],
  endDate: [
    {
      required: true,
      message: pi.ph('endDate'),
      trigger: 'change'
    }
  ],
  plannedDays: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('plannedDays'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('plannedDays'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalEmployees: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalEmployees'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalEmployees'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  reason: [
    {
      required: true,
      message: pi.ph('reason'),
      trigger: 'blur'
    }
  ],
  handlingBy: [
    {
      required: true,
      message: pi.ph('handlingBy'),
      trigger: 'change'
    }
  ],
  tripStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('tripStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('tripStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await tripLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('tripType' in payload) {
    const rawtripType = payload.tripType
    if (rawtripType === undefined || rawtripType === null || rawtripType === '') {
      delete payload.tripType
    } else {
      const numtripType = typeof rawtripType === 'number' ? rawtripType : Number(rawtripType)
      if (Number.isFinite(numtripType)) payload.tripType = numtripType
      else delete payload.tripType
    }
  }
  if ('plannedDays' in payload) {
    const rawplannedDays = payload.plannedDays
    if (rawplannedDays === undefined || rawplannedDays === null || rawplannedDays === '') {
      delete payload.plannedDays
    } else {
      const numplannedDays = typeof rawplannedDays === 'number' ? rawplannedDays : Number(rawplannedDays)
      if (Number.isFinite(numplannedDays)) payload.plannedDays = numplannedDays
      else delete payload.plannedDays
    }
  }
  if ('totalEmployees' in payload) {
    const rawtotalEmployees = payload.totalEmployees
    if (rawtotalEmployees === undefined || rawtotalEmployees === null || rawtotalEmployees === '') {
      delete payload.totalEmployees
    } else {
      const numtotalEmployees = typeof rawtotalEmployees === 'number' ? rawtotalEmployees : Number(rawtotalEmployees)
      if (Number.isFinite(numtotalEmployees)) payload.totalEmployees = numtotalEmployees
      else delete payload.totalEmployees
    }
  }
  if ('tripStatus' in payload) {
    const rawtripStatus = payload.tripStatus
    if (rawtripStatus === undefined || rawtripStatus === null || rawtripStatus === '') {
      delete payload.tripStatus
    } else {
      const numtripStatus = typeof rawtripStatus === 'number' ? rawtripStatus : Number(rawtripStatus)
      if (Number.isFinite(numtripStatus)) payload.tripStatus = numtripStatus
      else delete payload.tripStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.tripHeaderId) {
    payload.tripHeaderId = props.formData.tripHeaderId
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
  if (!props.formData?.tripHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childTripLineRows.value = []
  tripLineTableRef.value?.resetRows?.()
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.trip-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

/* 无 Tabs 时主表半区直接滚动 */
.trip-form__master > div {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.trip-form__master :deep(.trip-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.trip-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.trip-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.trip-form__master :deep(.ant-tabs-content),
.trip-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
