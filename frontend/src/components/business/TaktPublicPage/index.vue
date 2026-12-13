<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/components/business/TaktPublicPage -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：匿名公开页外壳（右上角 Logo + 居中内容插槽 + 页脚版权），用于一次性链接取密码等无需登录的页面 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="flex min-h-screen flex-col bg-page">
    <!-- 页头：右上角 Logo -->
    <header class="flex h-16 shrink-0 items-center justify-end px-6">
      <img
        v-if="logoUrl && !logoError"
        :src="logoUrl"
        :alt="t('common.page.app.title')"
        class="h-10 max-w-48 object-contain"
        @error="handleLogoError"
      >
      <span v-else class="text-base font-semibold text-text">{{ t('common.page.app.title') }}</span>
    </header>
    <!-- 内容区 -->
    <main class="flex flex-1 items-center justify-center p-6">
      <slot />
    </main>
    <!-- 页脚：版权信息（取全局偏好 copyright） -->
    <TaktFooter :height="40" />
  </div>
</template>

<script setup lang="ts">
/**
 * 匿名公开页外壳：Logo 取全局偏好（与登录页、布局一致），页脚复用 TaktFooter
 */
import { useI18n } from 'vue-i18n'
import { defaultSetting, useSettingStore } from '@/stores/common/useSettingStore'

/** i18n 翻译函数 */
const { t } = useI18n()
/** 全局偏好 */
const { setting } = storeToRefs(useSettingStore())
/** 安全读取的设置 */
const settingSafe = computed(() => setting.value ?? defaultSetting)
/** Logo 加载失败标记（失败则退回显示应用标题） */
const logoError = ref(false)

/** Logo 图片 URL（showLogo 关闭或未配置时为 null） */
const logoUrl = computed(() => {
  const logoPath = settingSafe.value.logo?.trim()
  if (settingSafe.value.showLogo === false || !logoPath) {
    return null
  }

  if (logoPath.startsWith('@/')) {
    return logoPath.replace('@/', '/src/')
  }

  if (logoPath.startsWith('/')) {
    return logoPath
  }

  return `/src/${logoPath}`
})

/**
 * Logo 加载失败时退回应用标题
 */
function handleLogoError(): void {
  logoError.value = true
}
</script>
