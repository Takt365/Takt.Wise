<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/identity/role/components -->
<!-- 文件名称：RoleForm.vue -->
<!-- 功能描述：角色实体 代表系统角色维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="role-form-tabs"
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
                :label="t('entity.role.code')"
                name="roleCode"
              >
                <a-input
                  v-model:value="formState.roleCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.role.code') })"
                  show-count
                  :maxlength="50"
                  allow-clear
                  :disabled="!!formData?.roleId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.role.name')"
                name="roleName"
              >
                <a-input
                  v-model:value="formState.roleName"
                  :placeholder="t('common.page.form.placeholder.required', { field: t('entity.role.name') })"
                  show-count
                  :maxlength="100"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.role.datascope')"
                name="dataScope"
              >
                <TaktSelect
                  v-model:value="formState.dataScope"
                  dict-type="sys_data_scope"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.datascope') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.role.isbuiltin')"
                name="isBuiltIn"
              >
                <TaktSelect
                  v-model:value="formState.isBuiltIn"
                  dict-type="sys_yes_no"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.isbuiltin') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('entity.role.status')"
                name="roleStatus"
              >
                <TaktSelect
                  v-model:value="formState.roleStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.status') })"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('entity.role.description')"
                name="roleDescription"
              >
                <a-textarea
                  v-model:value="formState.roleDescription"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.role.description') })"
                  :rows="2"
                  show-count
                  :maxlength="500"
                  allow-clear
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
                :label="t('entity.role.menus')"
                name="roleMenuIds"
              >
                <TaktTreeSelect
                  v-model:value="formState.roleMenuIds"
                  api-url="TaktMenus/tree-options"
                  :lazy="true"
                  multiple
                  :max-tag-count="'responsive'"
                  allow-clear
                  :field-names="{ label: 'dictLabel', value: 'dictValue' }"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.menus') })"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('entity.roledept.dept')"
                name="roleDeptIds"
              >
                <TaktSelect
                  v-model:value="formState.roleDeptIds"
                  api-url="TaktDepts/options"
                  :api-params="{ valueField: 'id' }"
                  multiple
                  :max-tag-count="'responsive'"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.roledept.dept') })"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="t('entity.role.companies')"
                name="roleCompanyCodes"
              >
                <TaktSelect
                  v-model:value="formState.roleCompanyCodes"
                  api-url="TaktCompanies/options"
                  multiple
                  :max-tag-count="'responsive'"
                  :placeholder="t('common.page.form.placeholder.select', { field: t('entity.role.companies') })"
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('common.page.entity.tenantcode')"
                name="tenantCode"
              >
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.tenantcode') })"
                  show-count
                  :maxlength="3"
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
 * 角色实体 代表系统角色维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/identity/role/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import type { RoleCreate } from '@/types/identity/role.types'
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
}
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = [
  'tenantCode',
  'roleCode',
  'roleName',
  'dataScope',
  'isBuiltIn',
  'roleStatus',
  'roleDescription',
  'roleMenuIds',
  'roleCompanyCodes',
  'roleDeptIds',
  'extField',
  'remark',
]

/**
 * 将未知值规范为字符串 Id/编码数组（兼容 TreeSelect 严格模式 { value } 对象）
 * @param raw 原始绑定值
 * @returns {string[]}
 */
function normalizeIdList(raw: unknown): string[] {
  if (!Array.isArray(raw)) {
    return []
  }
  return raw
    .map((item) => {
      if (item == null) return ''
      if (typeof item === 'object' && 'value' in item) {
        return String((item as { value?: unknown }).value ?? '')
      }
      return String(item)
    })
    .filter((id) => id.length > 0)
}

/**
 * 从详情导航行提取菜单 Id
 * @param source 详情或表单入参
 * @returns {string[]}
 */
function extractRoleMenuIds(source: Record<string, unknown> | null | undefined): string[] {
  if (!source) return []
  if (Array.isArray(source.roleMenuIds)) {
    return normalizeIdList(source.roleMenuIds)
  }
  if (Array.isArray(source.roleMenus)) {
    return source.roleMenus
      .map((row) => {
        if (row && typeof row === 'object' && 'menuId' in row) {
          return String((row as { menuId?: unknown }).menuId ?? '')
        }
        return ''
      })
      .filter((id) => id.length > 0)
  }
  return []
}

/**
 * 从详情导航行提取部门 Id
 * @param source 详情或表单入参
 * @returns {string[]}
 */
function extractRoleDeptIds(source: Record<string, unknown> | null | undefined): string[] {
  if (!source) return []
  if (Array.isArray(source.roleDeptIds)) {
    return normalizeIdList(source.roleDeptIds)
  }
  if (Array.isArray(source.roleDepts)) {
    return source.roleDepts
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
 * 从详情导航行提取公司编码
 * @param source 详情或表单入参
 * @returns {string[]}
 */
function extractRoleCompanyCodes(source: Record<string, unknown> | null | undefined): string[] {
  if (!source) return []
  if (Array.isArray(source.roleCompanyCodes)) {
    return normalizeIdList(source.roleCompanyCodes)
  }
  if (Array.isArray(source.roleCompanies)) {
    return source.roleCompanies
      .map((row) => {
        if (row && typeof row === 'object' && 'companyCode' in row) {
          return String((row as { companyCode?: unknown }).companyCode ?? '')
        }
        return ''
      })
      .filter((code) => code.length > 0)
  }
  return []
}

/**
 * 写入关联多选绑定值，并去掉导航对象
 * @param target 表单状态
 * @param source 详情或入参
 */
function applyRoleAssociationIds(target: Record<string, unknown>, source: Record<string, unknown> | null | undefined) {
  target.roleMenuIds = extractRoleMenuIds(source)
  target.roleDeptIds = extractRoleDeptIds(source)
  target.roleCompanyCodes = extractRoleCompanyCodes(source)
  delete target.roleMenus
  delete target.roleDepts
  delete target.roleCompanies
  delete target.userRoles
  if ('description' in target && !('roleDescription' in target && target.roleDescription)) {
    target.roleDescription = target.description
    delete target.description
  }
  if ('ExtField' in target) {
    if (target.extField == null || target.extField === '') {
      target.extField = target.ExtField
    }
    delete target.ExtField
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<RoleCreate & { roleId?: string }> | null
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
  dataScope: 1,
  isBuiltIn: 0,
  roleStatus: 1,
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

/** 字典整型字段校验器 */
function dictIntRule(fieldLabelKey: string): Rule {
  return {
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t(fieldLabelKey) }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: t(fieldLabelKey) }))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }
}

/** 编辑态灌入 formData；新增态恢复默认值（须含 roleId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.roleId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
      Object.assign(formState, next)
      applyRoleAssociationIds(formState, next)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState, true)
      applyRoleAssociationIds(formState, formState)
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture] as const,
  () => {
    const isCreate = !props.formData?.roleId
    if (isCreate) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  roleCode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.role.code') }),
      trigger: 'blur',
    }],
  roleName: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: t('entity.role.name') }),
      trigger: 'blur',
    }],
  dataScope: [dictIntRule('entity.role.datascope')],
  isBuiltIn: [dictIntRule('entity.role.isbuiltin')],
  roleStatus: [dictIntRule('entity.role.status')],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  for (const key of ['dataScope', 'isBuiltIn', 'roleStatus'] as const) {
    if (key in payload) {
      const raw = payload[key]
      payload[key] = typeof raw === 'number' ? raw : Number(raw)
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  delete payload.roleMenus
  delete payload.roleDepts
  delete payload.roleCompanies
  delete payload.userRoles
  delete payload.description
  delete payload.ExtField
  payload.roleMenuIds = normalizeIdList(payload.roleMenuIds)
  payload.roleDeptIds = normalizeIdList(payload.roleDeptIds)
  payload.roleCompanyCodes = normalizeIdList(payload.roleCompanyCodes)
  if (props.formData?.roleId) {
    payload.roleId = props.formData.roleId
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
  if (!props.formData?.roleId) {
    applyScopeDefaults(formState, true)
  }
  applyRoleAssociationIds(formState, formState)
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>
