<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise -->
<!-- 命名空间：frontend/src/components/navigation/TaktHeaderFont -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：顶栏字体大小切换；与系统设置 ThemeSettings 共用 AppSetting.fontSize -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-tooltip :title="holidayThemeLocked ? holidayLockTip : undefined">
    <a-dropdown :disabled="holidayThemeLocked">
      <a-button
        type="text"
        class="takt-header-font"
        :disabled="holidayThemeLocked"
      >
        <template #icon>
          <RiFontSize class="takt-remix-icon" />
        </template>
      </a-button>
      <template #overlay>
        <a-menu
          :selected-keys="selectedKeys"
          @click="handleSizeChange"
        >
          <a-menu-item
            v-for="size in fontSizeOptions"
            :key="String(size)"
            :class="{ 'selecmed': fontSize === size }"
          >
            {{ size }}px
          </a-menu-item>
        </a-menu>
      </template>
    </a-dropdown>
  </a-tooltip>
</template>

<script setup lang="ts">
/**
 * 顶栏字号：读写 settingStore.fontSize，与 ThemeSettings 滑块互通；默认选中 15px
 */
import { useI18n } from 'vue-i18n'
import type { MenuInfo } from 'ant-design-vue/es/menu/src/interface'
import { RiFontSize } from '@remixicon/vue'
import { defaultSetting, validateFontSize, useSettingStore } from '@/stores/common/useSettingStore'
import { useUserStore } from '@/stores/identity/useUserStore'
import { applySettings, notifySettingsChanged } from '@/utils/applySettings'
import { isHolidayThemeActive } from '@/utils/theme'

const { t } = useI18n()
const settingStore = useSettingStore()
const userStore = useUserStore()

/** 假日主题生效时字号只读 */
const holidayThemeLocked = computed(() => isHolidayThemeActive(userStore.holidayFromToken))

/** 假日锁定提示 */
const holidayLockTip = computed(() =>
  t('components.navigation.page.systemsetting.holidaythemelocked'),
)

/** 默认字号（15px） */
const DEFAULT_FONT_SIZE = defaultSetting.fontSize

/** 当前字号（与系统设置同源；未设置时默认 15） */
const fontSize = computed(() => validateFontSize(settingStore.setting.fontSize ?? DEFAULT_FONT_SIZE))

/** 菜单选中键（默认勾选 15px） */
const selectedKeys = computed(() => [String(fontSize.value)])

/** 字体大小选项：15–22 */
const fontSizeOptions = computed(() => {
  const options: number[] = []
  for (let i = 15; i <= 22; i++) {
    options.push(i)
  }
  return options
})

/**
 * 菜单选中字号并写入偏好
 * @param info 菜单点击信息
 */
function handleSizeChange(info: MenuInfo): void {
  if (holidayThemeLocked.value) {
    return
  }
  const newSize = validateFontSize(parseInt(String(info.key), 10))
  if (newSize === fontSize.value) {
    return
  }
  settingStore.patchSetting({ fontSize: newSize })
  applySettings()
  notifySettingsChanged()
}
</script>
