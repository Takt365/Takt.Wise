<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/identity/password-temporary -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：用户密码一次性链接页（匿名；query token/tenant），用户自设新密码或一次性获取系统生成的密码 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <TaktPublicPage>
    <div class="w-full max-w-lg rounded-lg border border-border bg-container p-8 shadow-sm">
      <a-spin :spinning="loading">
        <h1 class="mb-4 text-center text-xl font-semibold text-text">
          {{ t('identity.password-temporary.page.title') }}
        </h1>
        <!-- 待选择：须用户主动操作，避免邮件安全网关预取链接导致提前失效 -->
        <template v-if="status === 'idle'">
          <p class="mb-4 text-text-secondary">
            {{ t('identity.password-temporary.page.tip') }}
          </p>
          <a-form layout="vertical" :model="formState">
            <!-- 身份验证：须输入收到此邮件的账号登录名，设置密码与获取密码均需要 -->
            <a-form-item :label="t('identity.password-temporary.page.userName')">
              <a-input
                v-model:value="formState.userName"
                autocomplete="username"
                :placeholder="t('identity.password-temporary.page.userNamePlaceholder')"
              />
            </a-form-item>
            <a-form-item :label="t('identity.password-temporary.page.newPassword')">
              <a-input-password
                v-model:value="formState.newPassword"
                autocomplete="new-password"
                :placeholder="t('identity.password-temporary.page.newPasswordPlaceholder')"
              />
            </a-form-item>
            <a-form-item :label="t('identity.password-temporary.page.confirmPassword')">
              <a-input-password
                v-model:value="formState.confirmPassword"
                autocomplete="new-password"
                :placeholder="t('identity.password-temporary.page.confirmPasswordPlaceholder')"
              />
            </a-form-item>
            <a-alert
              v-if="errorMessage"
              class="mb-4"
              type="error"
              show-icon
              :message="errorMessage"
            />
            <a-button type="primary" block :loading="loading" @click="handleSetPassword">
              {{ t('identity.password-temporary.page.setButton') }}
            </a-button>
          </a-form>
          <a-divider>{{ t('identity.password-temporary.page.or') }}</a-divider>
          <a-button block :loading="loading" @click="handleRetrieve">
            {{ t('identity.password-temporary.page.retrieveButton') }}
          </a-button>
        </template>
        <!-- 自设密码成功 -->
        <template v-else-if="status === 'setSuccess'">
          <a-result status="success" :title="t('identity.password-temporary.page.setSuccess')">
            <template #subTitle>
              <div class="text-text-secondary">{{ userName }}</div>
            </template>
          </a-result>
        </template>
        <!-- 获取系统生成密码成功：仅显示一次 -->
        <template v-else-if="status === 'retrieveSuccess'">
          <a-result status="success" :title="t('identity.password-temporary.page.retrieveSuccess')">
            <template #subTitle>
              <div class="text-text-secondary">{{ userName }}</div>
            </template>
            <template #extra>
              <a-typography-paragraph class="mb-4 break-all font-mono text-3xl! font-semibold tracking-wider" :copyable="{ text: password }">
                {{ password }}
              </a-typography-paragraph>
              <a-alert type="warning" show-icon :message="t('identity.password-temporary.page.onceWarning')" />
            </template>
          </a-result>
        </template>
        <template v-else>
          <a-result status="warning" :title="t('identity.password-temporary.page.missingToken')" />
        </template>
      </a-spin>
    </div>
  </TaktPublicPage>
</template>

<script setup lang="ts">
/**
 * 用户密码一次性链接页（公开页）
 */
import { useRoute } from 'vue-router'
import { useI18n } from 'vue-i18n'
import { retrieveUserPasswordTemporary, setUserPasswordByTemporary } from '@/api/identity/user.api'

/** i18n 翻译函数 */
const { t } = useI18n()
/** 当前路由（读取 token / tenant） */
const route = useRoute()

/** 请求 loading */
const loading = ref(false)
/** idle 待选择 | setSuccess 已自设密码 | retrieveSuccess 已显示密码 | missing 参数缺失 */
const status = ref<'idle' | 'setSuccess' | 'retrieveSuccess' | 'missing'>('idle')
/** 错误文案（idle 态保留表单可重试，如登录名不符、密码不符合策略、链接失效） */
const errorMessage = ref('')
/** 结果展示用登录名 */
const userName = ref('')
/** 系统生成的密码（仅本次显示，离开页面即丢失） */
const password = ref('')
/** 表单（userName 为身份验证输入，设置/获取密码共用） */
const formState = reactive({ userName: '', newPassword: '', confirmPassword: '' })

/**
 * 读取链接 query 参数
 * @param {string} key 参数名
 * @returns {string} 去空白后的值；缺失为空串
 */
function readQuery(key: string): string {
  const raw = route.query[key]
  return typeof raw === 'string' ? raw.trim() : ''
}

/**
 * 提交自设新密码；服务端校验失败（策略/重复/确认不一致）时保留表单可重试，链接成功后才失效
 */
async function handleSetPassword(): Promise<void> {
  errorMessage.value = ''
  if (!formState.userName.trim()) {
    errorMessage.value = t('identity.password-temporary.page.userNameRequired')
    return
  }
  if (!formState.newPassword || formState.newPassword !== formState.confirmPassword) {
    errorMessage.value = t('identity.password-temporary.page.confirmMismatch')
    return
  }
  loading.value = true
  try {
    const result = await setUserPasswordByTemporary({
      token: readQuery('token'),
      tenantCode: readQuery('tenant'),
      userName: formState.userName.trim(),
      newPassword: formState.newPassword,
      confirmPassword: formState.confirmPassword,
    })
    userName.value = result.userName
    status.value = 'setSuccess'
  } catch (error: unknown) {
    const err = error as { message?: string }
    errorMessage.value = err?.message ?? t('identity.password-temporary.page.failed')
  } finally {
    loading.value = false
  }
}

/**
 * 点击后获取系统生成的密码；成功后链接立即失效
 */
async function handleRetrieve(): Promise<void> {
  errorMessage.value = ''
  if (!formState.userName.trim()) {
    errorMessage.value = t('identity.password-temporary.page.userNameRequired')
    return
  }
  loading.value = true
  try {
    const result = await retrieveUserPasswordTemporary(readQuery('token'), readQuery('tenant'), formState.userName.trim())
    userName.value = result.userName
    password.value = result.password
    status.value = 'retrieveSuccess'
  } catch (error: unknown) {
    const err = error as { message?: string }
    errorMessage.value = err?.message ?? t('identity.password-temporary.page.failed')
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  if (!readQuery('token') || !readQuery('tenant')) {
    status.value = 'missing'
  }
})
</script>
