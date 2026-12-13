<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/routine/help-desk/mail-ticket/retrieve/components -->
<!-- 文件名称：RetrievePageThemeSync.vue -->
<!-- 功能描述：将嵌套 ConfigProvider 的 Ant token 写入本页根节点 CSS 变量（不碰全局 :root / 项目主题） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <span class="hidden" aria-hidden="true" />
</template>

<script setup lang="ts">
/**
 * 须挂在本页 a-config-provider 之内：useToken 读浏览器明暗算法，同步到 target 元素
 */
import type { GlobalToken } from 'ant-design-vue/es/theme/interface'
import { theme } from 'ant-design-vue'

const props = defineProps<{
  /** 本页根节点（变量写在此元素上，供 bg-page / text-text 等继承） */
  target?: HTMLElement | null
}>()

const { token } = theme.useToken()

/**
 * 驼峰转 kebab
 * @param {string} value 属性名
 * @returns {string}
 */
function camelToKebab(value: string): string {
  return value.replace(/([a-z])([A-Z])/g, '$1-$2').toLowerCase()
}

/**
 * 将 token 中 color* 写入目标元素（不写 document.documentElement，避免与项目主题互抢）
 * @param {GlobalToken} designToken Ant Design token
 * @param {HTMLElement} el 目标元素
 */
function syncTokenToElement(designToken: GlobalToken, el: HTMLElement): void {
  ;(Object.keys(designToken) as Array<keyof GlobalToken>).forEach((key) => {
    const keyName = String(key)
    if (!keyName.startsWith('color')) {
      return
    }
    const value = designToken[key]
    if (typeof value !== 'string') {
      return
    }
    el.style.setProperty(`--ant-${camelToKebab(keyName)}`, value)
  })
}

watch(
  () =>
    [
      props.target,
      token.value.colorPrimary,
      token.value.colorBgLayout,
      token.value.colorBgContainer,
      token.value.colorText,
      token.value.colorTextSecondary,
      token.value.colorBorder,
      token.value.colorSuccess,
    ] as const,
  () => {
    if (!props.target) {
      return
    }
    syncTokenToElement(token.value, props.target)
  },
  { immediate: true, flush: 'post' }
)
</script>
