<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/human-resource/personnel/employee-joined/components -->
<!-- 文件名称：EmployeeForm.vue -->
<!-- 功能描述：员工实体维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form employee-form flex flex-col min-h-0 overflow-visible"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <a-tabs
      v-model:active-key="activeTab"
      class="employee-form-tabs"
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
                :label="pi.label('employeeCode')"
                name="employeeCode"
              >
                <a-input
                  v-model:value="formState.employeeCode"
                  :placeholder="pi.ph('employeeCode')"
                  show-count
                  :maxlength="6"
                  allow-clear
                  :disabled="!!formData?.employeeHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('employeeName')"
                name="employeeName"
              >
                <a-input
                  v-model:value="formState.employeeName"
                  :placeholder="pi.ph('employeeName')"
                  show-count
                  :maxlength="80"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('gender')"
                name="gender"
              >
                <TaktSelect
                  v-model:value="formState.gender"
                  dict-type="sys_user_gender"
                  :placeholder="pi.ph('gender')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('birthDate')"
                name="birthDate"
              >
                <a-date-picker
                  v-model:value="formState.birthDate"
                  :placeholder="pi.ph('birthDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('idCardCode')"
                name="idCardCode"
              >
                <a-input
                  v-model:value="formState.idCardCode"
                  :placeholder="pi.ph('idCardCode')"
                  show-count
                  :maxlength="18"
                  allow-clear
                  :disabled="!!formData?.employeeHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('mobile')"
                name="mobile"
              >
                <a-input
                  v-model:value="formState.mobile"
                  :placeholder="pi.ph('mobile')"
                  show-count
                  :maxlength="11"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('email')"
                name="email"
              >
                <a-input
                  v-model:value="formState.email"
                  :placeholder="pi.ph('email')"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('nativePlace')"
                name="nativePlace"
              >
                <TaktSelect
                  v-model:value="formState.nativePlace"
                  dict-type="humanresource_personnel_native_place_code"
                  :placeholder="pi.ph('nativePlace')"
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
                :label="pi.label('ethnicity')"
                name="ethnicity"
              >
                <TaktSelect
                  v-model:value="formState.ethnicity"
                  dict-type="humanresource_personnel_ethnic_code"
                  :placeholder="pi.ph('ethnicity')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('politicalAffiliation')"
                name="politicalAffiliation"
              >
                <TaktSelect
                  v-model:value="formState.politicalAffiliation"
                  dict-type="humanresource_personnel_political_affiliation"
                  :placeholder="pi.ph('politicalAffiliation')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('maritalStatus')"
                name="maritalStatus"
              >
                <TaktSelect
                  v-model:value="formState.maritalStatus"
                  dict-type="humanresource_personnel_marital_status"
                  :placeholder="pi.ph('maritalStatus')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('employeeStatus')"
                name="employeeStatus"
              >
                <TaktSelect
                  v-model:value="formState.employeeStatus"
                  dict-type="humanresource_personnel_employee_status"
                  :placeholder="pi.ph('employeeStatus')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('isBuiltIn')"
                name="isBuiltIn"
              >
                <TaktSelect
                  v-model:value="formState.isBuiltIn"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isBuiltIn')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('avatar')"
                name="avatar"
              >
                <a-input
                  v-model:value="formState.avatar"
                  :placeholder="pi.ph('avatar')"
                  show-count
                  :maxlength="500"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('employeeDeptIds')"
                name="employeeDeptIds"
              >
                <a-input
                  v-model:value="formState.employeeDeptIds"
                  :placeholder="pi.ph('employeeDeptIds')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('employeePostIds')"
                name="employeePostIds"
              >
                <a-input
                  v-model:value="formState.employeePostIds"
                  :placeholder="pi.ph('employeePostIds')"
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
    </a-tabs>
    <!-- 下：子表 employeeJoineds -->
    <TaktEditableTable
      ref="employeeJoinedTableRef"
      v-model="childEmployeeJoinedRows"
      :columns="employeeJoinedFormColumns"
      :title="employeeJoinedPi.self()"
      :add-button-entity="employeeJoinedPi.self()"
      id-field="employeeJoinedId"
      :default-row="createDefaultEmployeeJoinedRow"
      :disabled="loading"
      :enable-vertical-scroll="false"
      section-border
      class="w-full min-w-0"
    >
      <template #cell-onboardingId="{ record }">
        <TaktSelect
          v-model:value="record.onboardingId"
          api-url="TaktEmployeeOnboardings/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="employeeJoinedPi.queryPh('onboardingId', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-deptId="{ record }">
        <TaktSelect
          v-model:value="record.deptId"
          api-url="TaktDepts/tree-options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="employeeJoinedPi.queryPh('deptId', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-postId="{ record }">
        <TaktSelect
          v-model:value="record.postId"
          api-url="TaktPosts/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="employeeJoinedPi.queryPh('postId', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-workNature="{ record }">
        <TaktSelect
          v-model:value="record.workNature"
          dict-type="humanresource_personnel_employee_work_nature"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="employeeJoinedPi.ph('workNature')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-employmentType="{ record }">
        <TaktSelect
          v-model:value="record.employmentType"
          dict-type="humanresource_personnel_employee_employment_type"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="employeeJoinedPi.ph('employmentType')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-directManagerId="{ record }">
        <TaktSelect
          v-model:value="record.directManagerId"
          api-url="TaktEmployeeHeaders/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="employeeJoinedPi.queryPh('directManagerId', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 员工实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/human-resource/personnel/employee-joined/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useEmployeeHeaderI18n } from '../composables/useEmployeeHeaderI18n'

/** 实体字段 i18n */
const pi = useEmployeeHeaderI18n()

import type { EmployeeHeaderCreate } from '@/types/human-resource/personnel/employeeHeader.types'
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
const formFields = ["tenantCode","companyCode","cultureCode","plantCode","employeeCode","employeeName","gender","birthDate","idCardCode","mobile","email","nativePlace","ethnicity","politicalAffiliation","maritalStatus","employeeStatus","isBuiltIn","avatar","employeeDeptIds","employeePostIds","extField","remark"]

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { useEmployeeJoinedI18n } from '../composables/useEmployeeJoinedI18n'

const employeeJoinedPi = useEmployeeJoinedI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childEmployeeJoinedRows = ref<Record<string, unknown>[]>([])
const employeeJoinedTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 子表 employeeJoined 可编辑列 */
const employeeJoinedFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'onboardingId',
    title: employeeJoinedPi.label('onboardingId'),
    width: 140,
  },
  {
    key: 'joinedDate',
    title: employeeJoinedPi.label('joinedDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'probationEndDate',
    title: employeeJoinedPi.label('probationEndDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'regularDate',
    title: employeeJoinedPi.label('regularDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'deptId',
    title: employeeJoinedPi.label('deptId'),
    width: 140,
  },
  {
    key: 'deptName',
    title: employeeJoinedPi.label('deptName'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'postId',
    title: employeeJoinedPi.label('postId'),
    width: 140,
  },
  {
    key: 'postName',
    title: employeeJoinedPi.label('postName'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: employeeJoinedPi.ph('postName'),
  },
  {
    key: 'jobTitle',
    title: employeeJoinedPi.label('jobTitle'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: employeeJoinedPi.ph('jobTitle'),
  },
  {
    key: 'workNature',
    title: employeeJoinedPi.label('workNature'),
    width: 140,
  },
  {
    key: 'employmentType',
    title: employeeJoinedPi.label('employmentType'),
    width: 140,
  },
  {
    key: 'directManagerId',
    title: employeeJoinedPi.label('directManagerId'),
    width: 140,
  },
  {
    key: 'directManagerName',
    title: employeeJoinedPi.label('directManagerName'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: employeeJoinedPi.ph('directManagerName'),
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<EmployeeHeaderCreate & { employeeHeaderId?: string }> | null | undefined) {
  const rows_employeeJoined = readUnknownRecordList(copyUnknownRecord(val).employeeJoineds)
  childEmployeeJoinedRows.value = rows_employeeJoined
}

function createDefaultEmployeeJoinedRow(): Record<string, unknown> {
  return {
    onboardingId: '',
    joinedDate: '',
    probationEndDate: '',
    regularDate: '',
    deptId: '',
    deptName: '',
    postId: '',
    postName: '',
    jobTitle: '',
    workNature: 0,
    employmentType: 0,
    directManagerId: '',
    directManagerName: '',
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.employeeHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    employeeJoineds: employeeJoinedTableRef.value?.getRows?.() ?? childEmployeeJoinedRows.value.map((rest) => ({
      ...rest,
      tenantCode: tenantStore.tenantCode,
      companyCode: tenantStore.companyCode,
      cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
      employeeHeaderId: masterId,
    })),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<EmployeeHeaderCreate & { employeeHeaderId?: string }> | null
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
  isBuiltIn: 0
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 employeeHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.employeeHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.employeeJoineds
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
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.employeeHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  employeeCode: [
    {
      required: true,
      message: pi.ph('employeeCode'),
      trigger: 'blur'
    }
  ],
  employeeName: [
    {
      required: true,
      message: pi.ph('employeeName'),
      trigger: 'blur'
    }
  ],
  gender: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('gender'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('gender'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  birthDate: [
    {
      required: true,
      message: pi.ph('birthDate'),
      trigger: 'change'
    }
  ],
  idCardCode: [
    {
      required: true,
      message: pi.ph('idCardCode'),
      trigger: 'blur'
    }
  ],
  mobile: [
    {
      required: true,
      message: pi.ph('mobile'),
      trigger: 'blur'
    }
  ],
  nativePlace: [
    {
      required: true,
      message: pi.ph('nativePlace'),
      trigger: 'change'
    }
  ],
  ethnicity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('ethnicity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('ethnicity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  politicalAffiliation: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('politicalAffiliation'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('politicalAffiliation'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  maritalStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('maritalStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('maritalStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  employeeStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('employeeStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('employeeStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isBuiltIn: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isBuiltIn'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isBuiltIn'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await employeeJoinedTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('gender' in payload) {
    const rawgender = payload.gender
    if (rawgender === undefined || rawgender === null || rawgender === '') {
      delete payload.gender
    } else {
      const numgender = typeof rawgender === 'number' ? rawgender : Number(rawgender)
      if (Number.isFinite(numgender)) payload.gender = numgender
      else delete payload.gender
    }
  }
  if ('ethnicity' in payload) {
    const rawethnicity = payload.ethnicity
    if (rawethnicity === undefined || rawethnicity === null || rawethnicity === '') {
      delete payload.ethnicity
    } else {
      const numethnicity = typeof rawethnicity === 'number' ? rawethnicity : Number(rawethnicity)
      if (Number.isFinite(numethnicity)) payload.ethnicity = numethnicity
      else delete payload.ethnicity
    }
  }
  if ('politicalAffiliation' in payload) {
    const rawpoliticalAffiliation = payload.politicalAffiliation
    if (rawpoliticalAffiliation === undefined || rawpoliticalAffiliation === null || rawpoliticalAffiliation === '') {
      delete payload.politicalAffiliation
    } else {
      const numpoliticalAffiliation = typeof rawpoliticalAffiliation === 'number' ? rawpoliticalAffiliation : Number(rawpoliticalAffiliation)
      if (Number.isFinite(numpoliticalAffiliation)) payload.politicalAffiliation = numpoliticalAffiliation
      else delete payload.politicalAffiliation
    }
  }
  if ('maritalStatus' in payload) {
    const rawmaritalStatus = payload.maritalStatus
    if (rawmaritalStatus === undefined || rawmaritalStatus === null || rawmaritalStatus === '') {
      delete payload.maritalStatus
    } else {
      const nummaritalStatus = typeof rawmaritalStatus === 'number' ? rawmaritalStatus : Number(rawmaritalStatus)
      if (Number.isFinite(nummaritalStatus)) payload.maritalStatus = nummaritalStatus
      else delete payload.maritalStatus
    }
  }
  if ('employeeStatus' in payload) {
    const rawemployeeStatus = payload.employeeStatus
    if (rawemployeeStatus === undefined || rawemployeeStatus === null || rawemployeeStatus === '') {
      delete payload.employeeStatus
    } else {
      const numemployeeStatus = typeof rawemployeeStatus === 'number' ? rawemployeeStatus : Number(rawemployeeStatus)
      if (Number.isFinite(numemployeeStatus)) payload.employeeStatus = numemployeeStatus
      else delete payload.employeeStatus
    }
  }
  if ('isBuiltIn' in payload) {
    const rawisBuiltIn = payload.isBuiltIn
    if (rawisBuiltIn === undefined || rawisBuiltIn === null || rawisBuiltIn === '') {
      delete payload.isBuiltIn
    } else {
      const numisBuiltIn = typeof rawisBuiltIn === 'number' ? rawisBuiltIn : Number(rawisBuiltIn)
      if (Number.isFinite(numisBuiltIn)) payload.isBuiltIn = numisBuiltIn
      else delete payload.isBuiltIn
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }
  if (props.formData?.employeeHeaderId) {
    payload.employeeHeaderId = props.formData.employeeHeaderId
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
  applyScopeDefaults(formState, !props.formData?.employeeHeaderId)
  childEmployeeJoinedRows.value = []
  employeeJoinedTableRef.value?.resetRows?.()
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
