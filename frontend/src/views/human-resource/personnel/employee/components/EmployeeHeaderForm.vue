<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/human-resource/personnel/employee/components -->
<!-- 文件名称：EmployeeHeaderForm.vue -->
<!-- 功能描述：员工实体维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
                :label="t('common.page.entity.plantcode')"
                name="plantCode"
              >
                <TaktSelect
                  v-model:value="formState.plantCode"
                  api-url="TaktPlants/options"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.plantcode') })"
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
                  :api-params="{ documentType: '员工档案' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.employeeHeaderId || loading"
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
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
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
                  :maxlength="EMPLOYEE_NAME_MAX_LENGTH"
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
                :label="t('entity.employeedept.dept')"
                name="employeeDeptIds"
              >
                <TaktSelect
                  v-model:value="formState.employeeDeptIds"
                  api-url="TaktDepts/options"
                  :api-params="{ valueField: 'id' }"
                  multiple
                  :max-tag-count="'responsive'"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.employeedept.dept') })"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('entity.employeepost.post')"
                name="employeePostIds"
              >
                <TaktSelect
                  v-model:value="formState.employeePostIds"
                  api-url="TaktPosts/options"
                  :api-params="{ valueField: 'id' }"
                  multiple
                  :max-tag-count="'responsive'"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.employeepost.post') })"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-avatar"
        :tab="t('common.page.form.tabs.avatar')"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('avatar')"
                name="avatar"
              >
                <TaktUploadFile
                  tabs-type="avatar"
                  v-model:avatar-url="avatarModel"
                  :avatar-size="120"
                  :avatar-crop-size="256"
                  :avatar-canvas-size="512"
                  :avatar-max-size="2"
                  :avatar-custom-request="handleAvatarCustomRequest"
                  @avatar:remove="handleAvatarRemove"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="t('entity.file.accessurl')">
                <a-input
                  :value="String(formState.avatar ?? '')"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.file.accessurl') })"
                  show-count
                  :maxlength="500"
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
                :label="t('common.page.entity.tenantcode')"
                name="tenantCode"
              >
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.tenantcode') })"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('common.page.entity.companycode')"
                name="companyCode"
              >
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
                :label="t('common.page.entity.culturecode')"
                name="cultureCode"
              >
                <TaktSelect
                  v-model:value="formState.cultureCode"
                  dict-type="sys_culture_code"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.culturecode') })"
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
  </a-form>
</template>

<script setup lang="ts">
/**
 * 员工实体维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/human-resource/personnel/employee/components
 */
import { useI18n } from 'vue-i18n'
import { message } from 'ant-design-vue'
import type { UploadProps } from 'ant-design-vue'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useEmployeeHeaderI18n } from '../composables/useEmployeeHeaderI18n'
import { isValidEmployeeName, EMPLOYEE_NAME_MIN_LENGTH, EMPLOYEE_NAME_MAX_LENGTH } from '@/utils/regex'
import type { EmployeeHeaderCreate } from '@/types/human-resource/personnel/employeeHeader.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'
import { getFileById } from '@/api/foundation/file.api'
import { uploadTaktFileSmart } from '@/utils/taktFileChunkUpload'
import { resolveTaktAvatarUrl } from '@/utils/taktAvatarUrl'
import { createLogger } from '@/utils/logger'

/** 实体字段 i18n */
const pi = useEmployeeHeaderI18n()

/** i18n 翻译函数 */
const { t } = useI18n()

/** 员工表单头像上传日志 */
const avatarLogger = createLogger('EmployeeHeaderForm-avatar')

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

/**
 * 从详情 DTO 提取部门 Id 列表（优先 employeeDeptIds；否则从 employeeDepts[].deptId）
 * @param source 详情或表单入参
 * @returns {string[]} 部门 Id
 */
function extractEmployeeDeptIds(source: Record<string, unknown> | null | undefined): string[] {
  if (!source) {
    return []
  }
  if (Array.isArray(source.employeeDeptIds)) {
    return source.employeeDeptIds.map((id) => String(id ?? '')).filter((id) => id.length > 0)
  }
  if (Array.isArray(source.employeeDepts)) {
    return source.employeeDepts
      .map((row) => {
        if (row && typeof row === 'object' && 'deptId' in row) {
          return String((row as { deptId?: unknown }).deptId ?? '')
        }
        return ''
      })
      .filter((id) => id.length > 0)
  }
  return []
}

/**
 * 从详情 DTO 提取岗位 Id 列表（优先 employeePostIds；否则从 employeePosts[].postId）
 * @param source 详情或表单入参
 * @returns {string[]} 岗位 Id
 */
function extractEmployeePostIds(source: Record<string, unknown> | null | undefined): string[] {
  if (!source) {
    return []
  }
  if (Array.isArray(source.employeePostIds)) {
    return source.employeePostIds.map((id) => String(id ?? '')).filter((id) => id.length > 0)
  }
  if (Array.isArray(source.employeePosts)) {
    return source.employeePosts
      .map((row) => {
        if (row && typeof row === 'object' && 'postId' in row) {
          return String((row as { postId?: unknown }).postId ?? '')
        }
        return ''
      })
      .filter((id) => id.length > 0)
  }
  return []
}

/**
 * 写入部门/岗位多选绑定值，并去掉导航对象以免提交脏字段
 * @param target 表单状态
 * @param source 详情或入参
 */
function applyEmployeeDeptPostIds(target: Record<string, unknown>, source: Record<string, unknown> | null | undefined) {
  target.employeeDeptIds = extractEmployeeDeptIds(source)
  target.employeePostIds = extractEmployeePostIds(source)
  delete target.employeeDepts
  delete target.employeePosts
}
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')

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

/**
 * 头像绑定：展示时解析种子相对路径；写入仍为 AccessUrl / 原值
 */
const avatarModel = computed({
  get: () => {
    const raw = String(formState.avatar ?? '')
    return resolveTaktAvatarUrl(raw) ?? raw
  },
  set: (url: string) => {
    formState.avatar = url
  },
})

/**
 * 解析上传结果中的访问 URL
 * @param result 文件上传结果
 * @returns {Promise<string>} AccessUrl
 */
async function resolveUploadedAccessUrl(
  result: Awaited<ReturnType<typeof uploadTaktFileSmart>>,
): Promise<string> {
  let accessUrl = result.accessUrl?.trim() ?? ''
  if (!accessUrl && result.fileId) {
    const detail = await getFileById(result.fileId)
    accessUrl = detail.accessUrl?.trim() ?? ''
  }
  if (!accessUrl) {
    throw new Error('accessUrl empty')
  }
  return accessUrl
}

/**
 * 头像裁剪后上传：TaktFile(categoryPath=avatar) → 回写 formState.avatar
 */
const handleAvatarCustomRequest: UploadProps['customRequest'] = (options) => {
  if (props.loading) {
    options.onError?.(new Error('upload disabled'))
    return
  }
  const originFile = options.file as globalThis.File
  void (async () => {
    try {
      const result = await uploadTaktFileSmart(originFile, { categoryPath: 'avatar' })
      const accessUrl = await resolveUploadedAccessUrl(result)
      formState.avatar = accessUrl
      options.onSuccess?.({ url: accessUrl })
    } catch (error: unknown) {
      avatarLogger.error('员工头像上传失败', { action: 'handleAvatarCustomRequest' }, error)
      const err = error instanceof Error ? error : new Error(String(error))
      message.error(err.message || t('common.feedback.failed'))
      options.onError?.(err)
    }
  })()
}

/** 清除表单头像字段 */
function handleAvatarRemove() {
  formState.avatar = ''
}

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
      Object.assign(formState, next)
      applyEmployeeDeptPostIds(formState, next)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState, true)
      applyEmployeeDeptPostIds(formState, formState)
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

/** 是否编辑态 */
const isEditMode = computed(() => !!props.formData?.employeeHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'employeeCode',
})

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
  employeeCode: [{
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
  employeeName: [
    {
      required: true,
      message: pi.ph('employeeName'),
      trigger: 'blur'
    },
    {
      validator: async (_rule, value) => {
        if (!isValidEmployeeName(String(value ?? ''))) {
          return Promise.reject(
            t('common.validation.length.between', {
              field: pi.label('employeeName'),
              min: EMPLOYEE_NAME_MIN_LENGTH,
              max: EMPLOYEE_NAME_MAX_LENGTH,
            }),
          )
        }
        return Promise.resolve()
      },
      trigger: 'blur',
    },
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
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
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
  delete payload.employeeDepts
  delete payload.employeePosts
  payload.employeeDeptIds = Array.isArray(payload.employeeDeptIds)
    ? payload.employeeDeptIds.map((id) => String(id ?? '')).filter((id) => id.length > 0)
    : []
  payload.employeePostIds = Array.isArray(payload.employeePostIds)
    ? payload.employeePostIds.map((id) => String(id ?? '')).filter((id) => id.length > 0)
    : []
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }
  if (props.formData?.employeeHeaderId) {
    payload.employeeHeaderId = props.formData.employeeHeaderId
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
  if (!props.formData?.employeeHeaderId) {
    applyScopeDefaults(formState, true)
  }
  applyEmployeeDeptPostIds(formState, formState)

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
