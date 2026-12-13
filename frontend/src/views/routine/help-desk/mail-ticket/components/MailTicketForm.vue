<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/routine/help-desk/mail-ticket/components -->
<!-- 文件名称：MailTicketForm.vue -->
<!-- 功能描述：服务台邮件密码实体维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="help-mail-ticket-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/2)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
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
            <a-col :span="24">
              <a-form-item
                :label="pi.label('emailAddr')"
                name="emailAddr"
              >
                <!-- 邮箱仅输入账号部分，域名以 addon-after 固定为 @teac.com.cn -->
                <a-input
                  v-model:value="emailLocalPart"
                  :placeholder="pi.ph('emailAddr')"
                  :maxlength="64"
                  allow-clear
                  :addon-after="MAIL_DOMAIN_SUFFIX"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <!-- 密码双模式：邮箱格式正确后才可输入；可手工输入（按策略校验复杂度），也可点击生成按钮按规则生成并回填，可反复刷新 -->
              <a-form-item
                :label="pi.label('emailPasswordHash')"
                name="emailPassword"
                :extra="policyHint"
              >
                <div class="flex gap-2">
                  <a-input
                    v-model:value="formState.emailPassword"
                    class="flex-1"
                    :type="passwordVisible ? 'text' : 'password'"
                    :placeholder="passwordPlaceholder"
                    :disabled="!emailValid"
                    :maxlength="policy.maxLength"
                    autocomplete="off"
                  >
                    <template #suffix>
                      <span
                        class="cursor-pointer text-text-secondary"
                        @click="passwordVisible = !passwordVisible"
                      >
                        <RiEyeLine
                          v-if="!passwordVisible"
                          class="takt-remix-icon"
                        />
                        <RiEyeOffLine
                          v-else
                          class="takt-remix-icon"
                        />
                      </span>
                    </template>
                  </a-input>
                  <a-button
                    :disabled="!emailValid"
                    :loading="generating"
                    @click="handleGeneratePassword"
                  >
                    <template #icon>
                      <RiRefreshLine class="takt-remix-icon" />
                    </template>
                    {{ t('routine.help-desk.mail-ticket.page.form.generate') }}
                  </a-button>
                </div>
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('emailExpireDays')"
                name="emailExpireDays"
              >
                <a-input-number
                  v-model:value="formState.emailExpireDays"
                  :placeholder="pi.ph('emailExpireDays')"
                  :min="0"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col
              v-if="isEdit"
              :span="24"
            >
              <a-form-item
                :label="pi.label('emailEffectiveAt')"
                name="emailEffectiveAt"
              >
                <a-date-picker
                  v-model:value="formState.emailEffectiveAt"
                  :placeholder="pi.ph('emailEffectiveAt')"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  style="width: 100%"
                  disabled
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
          </a-row>
        </div>
      </a-tab-pane>
    </TaktFormTabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 服务台邮件密码实体维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/routine/help-desk/mail-ticket/components
 */
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'

import { useI18n } from 'vue-i18n'
import type { Rule } from 'ant-design-vue/es/form'
import { useMailTicketI18n } from '../composables/useMailTicketI18n'

/** 实体字段 i18n */
const pi = useMailTicketI18n()
import type { MailTicketCreate } from '@/types/routine/help-desk/mailTicket.types'
import type { MailTicketPolicy } from '@/types/routine/help-desk/mailTicketOps.types'
import { checkMailTicket, generateMailTicket, getMailTicketPolicy } from '@/api/routine/help-desk/mailTicketOps.api'
import { isValidEmail } from '@/utils/regex'
import { RiEyeLine, RiEyeOffLine, RiQuestionLine, RiRefreshLine } from '@remixicon/vue'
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
 * 上下文隔离字段：租户 / 公司 / 区域文化 / 工厂（新增取当前登录，只读；修改不覆盖）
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
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')


/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<MailTicketCreate & { mailTicketId?: string }> | null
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
  if (target.emailExpireDays === undefined || target.emailExpireDays === null) {
    target.emailExpireDays = 180
  }
}

/** 是否编辑态（编辑时密码留空表示不修改） */
const isEdit = computed(() => !!props.formData?.mailTicketId)

/** 邮箱固定域名后缀（addon-after 展示） */
const MAIL_DOMAIN_SUFFIX = '@teac.com.cn'

/** 邮箱账号部分（@ 之前）；读写 formState.emailAddr 完整地址，粘贴完整地址时自动截掉域名 */
const emailLocalPart = computed<string>({
  get: () => {
    const raw = String(formState.emailAddr ?? '')
    const at = raw.indexOf('@')
    return at >= 0 ? raw.slice(0, at) : raw
  },
  set: (val) => {
    const local = String(val ?? '').split('@')[0].trim()
    formState.emailAddr = local ? `${local}${MAIL_DOMAIN_SUFFIX}` : ''
  },
})

/** 邮箱地址是否格式正确（正确后才允许输入/生成密码） */
const emailValid = computed(() => isValidEmail(String(formState.emailAddr ?? '').trim()))

/** 密码复杂度策略（来自后端 PasswordPolicy；加载前使用与后端默认一致的兜底） */
const policy = reactive<MailTicketPolicy>({
  minLength: 8,
  maxLength: 20,
  maxRepeatedCharacters: 2,
  minDistinctCharacters: 6,
  minLetterCharacters: 4,
  minDigitCharacters: 2,
  forbiddenCharacters: '',
  requiredCharacters: '',
  allowedCharacters: '',
  mustStartWith: '',
  requireDigit: true,
  requireLowercase: true,
  requireUppercase: true,
  requireSpecialCharacter: true,
  minCategoryCount: 3,
  maxSpecialCharacters: 2,
  forbidSequentialCharacters: true,
  forbidUserName: true,
  forbidUserId: true,
  forbidInDictionary: true,
})

/** 密码是否明文显示 */
const passwordVisible = ref(false)

/** 密码生成中 */
const generating = ref(false)

/**
 * 规则码对应的说明文案（既用于规则提示，也用于校验失败原因）
 * @param code 后端 TaktPasswordPolicyHelper.Check 返回的规则码
 * @returns {string} 本地化文案
 */
function ruleText(code: string): string {
  const counts: Record<string, number> = {
    maxRepeated: policy.maxRepeatedCharacters,
    minDistinct: policy.minDistinctCharacters,
    minLetters: policy.minLetterCharacters,
    minDigits: policy.minDigitCharacters,
    categories: policy.minCategoryCount,
    maxSpecial: policy.maxSpecialCharacters,
  }
  const chars: Record<string, string> = {
    forbiddenChars: policy.forbiddenCharacters,
    requiredChars: policy.requiredCharacters,
    allowedChars: policy.allowedCharacters,
    startsWith: policy.mustStartWith,
  }
  return t(`routine.help-desk.mail-ticket.page.form.rule.${code}`, {
    min: policy.minLength,
    max: policy.maxLength,
    n: counts[code] ?? '',
    chars: chars[code] ?? '',
  })
}

/** 当前策略生效的规则码（用于规则提示，顺序即展示顺序） */
const activeRuleCodes = computed(() => {
  const codes = [policy.minLength === policy.maxLength ? 'fixedLength' : 'length']
  if (policy.requireUppercase) codes.push('uppercase')
  if (policy.requireLowercase) codes.push('lowercase')
  if (policy.requireDigit) codes.push('digit')
  if (policy.requireSpecialCharacter) codes.push('special')
  if (policy.minCategoryCount > 0) codes.push('categories')
  if (policy.maxSpecialCharacters > 0) codes.push('maxSpecial')
  if (policy.minLetterCharacters > 0) codes.push('minLetters')
  if (policy.minDigitCharacters > 0) codes.push('minDigits')
  if (policy.minDistinctCharacters > 0) codes.push('minDistinct')
  if (policy.maxRepeatedCharacters > 0) codes.push('maxRepeated')
  if (policy.forbidSequentialCharacters) codes.push('sequential')
  if (policy.forbiddenCharacters) codes.push('forbiddenChars')
  if (policy.requiredCharacters) codes.push('requiredChars')
  if (policy.allowedCharacters) codes.push('allowedChars')
  if (policy.mustStartWith) codes.push('startsWith')
  if (policy.forbidUserName) codes.push('userName')
  if (policy.forbidUserId) codes.push('userId')
  if (policy.forbidInDictionary) codes.push('dictionary')
  return codes
})

/** 密码强度规则提示（可手工输入或生成；列出当前生效的全部规则） */
const policyHint = computed(() => {
  return `${t('routine.help-desk.mail-ticket.page.form.policyHint')}${activeRuleCodes.value.map((c) => ruleText(c)).join('；')}`
})

/** 密码输入框占位：邮箱未填对时提示先填邮箱 */
const passwordPlaceholder = computed(() => {
  if (!emailValid.value) return t('routine.help-desk.mail-ticket.page.form.passwordNeedEmail')
  return isEdit.value ? t('common.page.form.placeholder.passwordkeep') : pi.ph('emailPasswordHash')
})

/**
 * 调用后端统一校验密码强度（规则以后端 PasswordPolicy 为准，避免前后端规则漂移）
 * @param value 明文密码
 * @returns {Promise<string[]>} 违反的规则码列表（空表示满足全部规则）
 */
async function checkPasswordViolations(value: string): Promise<string[]> {
  const res = await checkMailTicket(value, String(formState.emailAddr ?? '').trim() || undefined)
  return res.violations ?? []
}

/** 点击生成：按后端密码规则生成并回填输入框（可反复点击刷新），回填后明文显示并触发校验 */
async function handleGeneratePassword() {
  if (!emailValid.value || generating.value) return
  generating.value = true
  try {
    const res = await generateMailTicket(props.formData?.mailTicketId, String(formState.emailAddr ?? '').trim())
    formState.emailPassword = res.password
    passwordVisible.value = true
    await formRef.value?.validateFields(['emailPassword']).catch(() => undefined)
  } finally {
    generating.value = false
  }
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
  void getMailTicketPolicy().then((res) => {
    Object.assign(policy, res)
  })
})



/** 编辑态灌入 formData；新增态恢复默认值（须含 mailTicketId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.mailTicketId) {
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
    if (!props.formData?.mailTicketId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  emailAddr: [
    {
      required: true,
      message: pi.ph('emailAddr'),
      trigger: 'blur'
    },
    {
      // 邮箱格式正则校验（与后端 EmailAddress 对齐；通过后才开放密码输入）
      trigger: ['blur', 'change'],
      validator: async (_rule, value) => {
        const v = String(value ?? '').trim()
        if (!v || isValidEmail(v)) return Promise.resolve()
        return Promise.reject(t('common.validation.invalid', { field: pi.label('emailAddr') }))
      }
    }
  ],
  emailPassword: [
    {
      required: !isEdit.value,
      message: pi.ph('emailPasswordHash'),
      trigger: 'blur'
    },
    {
      // 密码强度：交后端 PasswordPolicy 统一校验，失败时列出未满足的规则
      trigger: 'blur',
      validator: async (_rule, value) => {
        const v = String(value ?? '')
        if (!v) return Promise.resolve()
        const violations = await checkPasswordViolations(v)
        if (violations.length === 0) return Promise.resolve()
        return Promise.reject(`${t('common.validation.too.weak', { field: pi.label('emailPasswordHash') })}：${violations.map((c) => ruleText(c)).join('；')}`)
      }
    }
  ],
  emailExpireDays: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('emailExpireDays'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('emailExpireDays'))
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
  if ('emailExpireDays' in payload) {
    const rawemailExpireDays = payload.emailExpireDays
    if (rawemailExpireDays === undefined || rawemailExpireDays === null || rawemailExpireDays === '') {
      delete payload.emailExpireDays
    } else {
      const numemailExpireDays = typeof rawemailExpireDays === 'number' ? rawemailExpireDays : Number(rawemailExpireDays)
      if (Number.isFinite(numemailExpireDays)) payload.emailExpireDays = numemailExpireDays
      else delete payload.emailExpireDays
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  // 密码修改时间由服务层写入；编辑时密码留空表示不修改
  delete payload.emailEffectiveAt
  if (!payload.emailPassword) delete payload.emailPassword
  if (typeof payload.emailAddr === 'string') payload.emailAddr = payload.emailAddr.trim()
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.mailTicketId) {
    payload.mailTicketId = props.formData.mailTicketId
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
  if (!props.formData?.mailTicketId) {
    applyScopeDefaults(formState, true)
  }

  activeTab.value = 'tab-0'
  passwordVisible.value = false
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
