<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/maintenance/history/components -->
<!-- 文件名称：HistoryForm.vue -->
<!-- 功能描述：设备维护履历实体维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="history-form-tabs"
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
                :label="t('entity.maintenancehistory.maintenanceworkorderid')"
                name="maintenanceTicketHeaderId"
              >
                <a-input
                  v-model:value="formState.maintenanceTicketHeaderId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenanceworkorderid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.workordercode')"
                name="ticketCode"
              >
                <a-input
                  v-model:value="formState.ticketCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.workordercode') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                  :disabled="!!formData?.maintenanceHistoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.equipmentid')"
                name="equipmentId"
              >
                <a-input
                  v-model:value="formState.equipmentId"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.equipmentid') })"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.EquipCode')"
                name="EquipCode"
              >
                <a-input
                  v-model:value="formState.EquipCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.EquipCode') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                  :disabled="!!formData?.maintenanceHistoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancetype')"
                name="maintenanceType"
              >
                <TaktSelect
                  v-model:value="formState.maintenanceType"
                  dict-type="logistics_maintenance_type"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancetype') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancecategory')"
                name="maintenanceCategory"
              >
                <TaktSelect
                  v-model:value="formState.maintenanceCategory"
                  dict-type="logistics_maintenance_category"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancecategory') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancecompany')"
                name="maintenanceCompany"
              >
                <a-input
                  v-model:value="formState.maintenanceCompany"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenancecompany') })"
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
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/4)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancetechnician')"
                name="maintenanceTechnician"
              >
                <a-input
                  v-model:value="formState.maintenanceTechnician"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenancetechnician') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancedate')"
                name="maintenanceDate"
              >
                <a-date-picker
                  v-model:value="formState.maintenanceDate"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancedate') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancestarttime')"
                name="maintenanceStartTime"
              >
                <a-date-picker
                  v-model:value="formState.maintenanceStartTime"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancestarttime') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenanceendtime')"
                name="maintenanceEndTime"
              >
                <a-date-picker
                  v-model:value="formState.maintenanceEndTime"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenanceendtime') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancecontent')"
                name="maintenanceContent"
              >
                <a-textarea
                  v-model:value="formState.maintenanceContent"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.maintenancehistory.maintenancecontent') })"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('entity.maintenancehistory.faultdescription')"
                name="faultDescription"
              >
                <a-textarea
                  v-model:value="formState.faultDescription"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.maintenancehistory.faultdescription') })"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.solution')"
                name="solution"
              >
                <a-input
                  v-model:value="formState.solution"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.solution') })"
                  show-count
                  :maxlength="2000"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.usedparts')"
                name="usedParts"
              >
                <a-input
                  v-model:value="formState.usedParts"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.usedparts') })"
                  show-count
                  :maxlength="4000"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancecost')"
                name="maintenanceCost"
              >
                <a-input-number
                  v-model:value="formState.maintenanceCost"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenancecost') })"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenanceresult')"
                name="maintenanceResult"
              >
                <a-input-number
                  v-model:value="formState.maintenanceResult"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenanceresult') })"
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
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancestatus')"
                name="maintenanceStatus"
              >
                <a-input-number
                  v-model:value="formState.maintenanceStatus"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenancestatus') })"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.nextmaintenancedate')"
                name="nextMaintenanceDate"
              >
                <a-date-picker
                  v-model:value="formState.nextMaintenanceDate"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.nextmaintenancedate') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancecycledays')"
                name="maintenanceCycleDays"
              >
                <a-input-number
                  v-model:value="formState.maintenanceCycleDays"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenancecycledays') })"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenancedocuments')"
                name="maintenanceDocuments"
              >
                <a-input
                  v-model:value="formState.maintenanceDocuments"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenancedocuments') })"
                  show-count
                  :maxlength="2000"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.maintenanceimages')"
                name="maintenanceImages"
              >
                <a-input
                  v-model:value="formState.maintenanceImages"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenanceimages') })"
                  show-count
                  :maxlength="2000"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.acceptedsummary')"
                name="acceptedSummary"
              >
                <a-input
                  v-model:value="formState.acceptedSummary"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.acceptedsummary') })"
                  show-count
                  :maxlength="500"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.acceptedby')"
                name="acceptedBy"
              >
                <a-input
                  v-model:value="formState.acceptedBy"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.acceptedby') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.acceptedat')"
                name="acceptedAt"
              >
                <a-date-picker
                  v-model:value="formState.acceptedAt"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.acceptedat') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.maintenancehistory.archivedat')"
                name="archivedAt"
              >
                <a-date-picker
                  v-model:value="formState.archivedAt"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.archivedat') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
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
        key="tab-3"
        :tab="t('common.page.form.tabs.basicinfo') + ' (4/4)'"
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
 * 设备维护履历实体维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/maintenance/history/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import type { MaintenanceHistoryCreate } from '@/types/logistics/maintenance/history.types'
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
}
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["tenantCode","companyCode","cultureCode","maintenanceTicketHeaderId","ticketCode","equipmentId","EquipCode","maintenanceType","maintenanceCategory","maintenanceCompany","maintenanceTechnician","maintenanceDate","maintenanceStartTime","maintenanceEndTime","maintenanceContent","faultDescription","solution","usedParts","maintenanceCost","maintenanceResult","maintenanceStatus","nextMaintenanceDate","maintenanceCycleDays","maintenanceDocuments","maintenanceImages","acceptedSummary","acceptedBy","acceptedAt","archivedAt","extField","remark"]

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<MaintenanceHistoryCreate & { maintenanceHistoryId?: string }> | null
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
  void target
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 maintenanceHistoryId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.maintenanceHistoryId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      applyScopeDefaults(next)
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
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture] as const,
  () => {
    const isCreate = !props.formData?.maintenanceHistoryId
    if (isCreate) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  maintenanceTicketHeaderId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.maintenanceworkorderid') }),
      trigger: 'blur'
    }
  ],
  ticketCode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.workordercode') }),
      trigger: 'blur'
    }
  ],
  equipmentId: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.equipmentid') }),
      trigger: 'blur'
    }
  ],
  EquipCode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.maintenancehistory.EquipCode') }),
      trigger: 'blur'
    }
  ],
  maintenanceType: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancetype') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancetype') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maintenanceCategory: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancecategory') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancecategory') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maintenanceDate: [
    {
      required: true,
      message: t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancedate') }),
      trigger: 'change'
    }
  ],
  maintenanceCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancecost') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancecost') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maintenanceResult: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenanceresult') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenanceresult') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maintenanceStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancestatus') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancestatus') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maintenanceCycleDays: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancecycledays') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.maintenancecycledays') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  archivedAt: [
    {
      required: true,
      message: t('common.page.form.placeholder.select', { field: t('entity.maintenancehistory.archivedat') }),
      trigger: 'change'
    }
  ],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('maintenanceType' in payload) {
    const rawmaintenanceType = payload.maintenanceType
    payload.maintenanceType = typeof rawmaintenanceType === 'number' ? rawmaintenanceType : Number(rawmaintenanceType)
  }
  if ('maintenanceCategory' in payload) {
    const rawmaintenanceCategory = payload.maintenanceCategory
    payload.maintenanceCategory = typeof rawmaintenanceCategory === 'number' ? rawmaintenanceCategory : Number(rawmaintenanceCategory)
  }
  if ('maintenanceCost' in payload) {
    const rawmaintenanceCost = payload.maintenanceCost
    payload.maintenanceCost = typeof rawmaintenanceCost === 'number' ? rawmaintenanceCost : Number(rawmaintenanceCost)
  }
  if ('maintenanceResult' in payload) {
    const rawmaintenanceResult = payload.maintenanceResult
    payload.maintenanceResult = typeof rawmaintenanceResult === 'number' ? rawmaintenanceResult : Number(rawmaintenanceResult)
  }
  if ('maintenanceStatus' in payload) {
    const rawmaintenanceStatus = payload.maintenanceStatus
    payload.maintenanceStatus = typeof rawmaintenanceStatus === 'number' ? rawmaintenanceStatus : Number(rawmaintenanceStatus)
  }
  if ('maintenanceCycleDays' in payload) {
    const rawmaintenanceCycleDays = payload.maintenanceCycleDays
    payload.maintenanceCycleDays = typeof rawmaintenanceCycleDays === 'number' ? rawmaintenanceCycleDays : Number(rawmaintenanceCycleDays)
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
  applyScopeDefaults(formState, !props.formData?.maintenanceHistoryId)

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
