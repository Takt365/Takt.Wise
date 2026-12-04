<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise -->
<!-- 命名空间：frontend/src/components/navigation/TaktHeaderSetting/tabs -->
<!-- 文件名称：ThemeSettings.vue -->
<!-- 功能描述：系统设置-主题；原色板样式；主色与 TaktColorToggle 共用 Store 互通 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="theme-settings">
    <a-alert
      v-if="holidayThemeLocked"
      type="info"
      show-icon
      class="mb-3"
      :message="$t('components.navigation.page.systemsetting.holidaythemelocked')"
    />
    <a-space
      direction="vertical"
      class="theme-settings-space"
      style="width: 100%"
    >
      <a-form-item :label="$t('components.navigation.page.systemsetting.thememode')">
        <a-radio-group
          :value="themeMode"
          :disabled="holidayThemeLocked"
          @update:value="onThemeMode"
        >
          <a-radio-button value="light">
            {{ $t('common.page.theme.light') }}
          </a-radio-button>
          <a-radio-button value="dark">
            {{ $t('common.page.theme.dark') }}
          </a-radio-button>
          <a-radio-button value="system">
            {{ $t('common.page.theme.system') }}
          </a-radio-button>
        </a-radio-group>
      </a-form-item>

      <a-form-item :label="$t('components.navigation.page.systemsetting.themecolor')">
        <div
          class="theme-color-picker"
          :class="{ 'is-readonly': holidayThemeLocked }"
        >
          <a-tooltip
            v-for="(color, key) in themeColorMap"
            :key="key"
            :title="$t(`common.page.color.${themeColorI18nKeyMap[key as Exclude<ThemeColor, 'custom'>]}`)"
            placement="top"
          >
            <div
              class="color-item"
              :class="{ active: activeThemeColorType === key }"
              :style="{ backgroundColor: color }"
              @click="handleColorSelect(key as ThemeColor)"
            >
              <RiCheckLine
                v-if="activeThemeColorType === key"
                class="color-item-check takt-remix-icon"
              />
            </div>
          </a-tooltip>
          <a-tooltip
            :title="$t('common.page.color.custom')"
            placement="top"
          >
            <div
              class="color-item custom"
              :class="{ active: activeThemeColorType === 'custom' }"
              @click="handleColorSelect('custom')"
            >
              <RiCheckLine
                v-if="activeThemeColorType === 'custom'"
                class="color-item-check custom-check takt-remix-icon"
              />
            </div>
          </a-tooltip>
        </div>
        <div
          v-if="activeThemeColorType === 'custom'"
          style="margin-top: 8px; display: flex; align-items: center; gap: 8px;"
        >
          <input
            type="color"
            :value="customColorValue"
            :disabled="holidayThemeLocked"
            style="width: 40px; height: 32px; border: 1px solid #d9d9d9; border-radius: 4px; cursor: pointer;"
            @input="handleCustomColorPickerInput"
          >
          <a-input
            v-model:value="customColorValue"
            placeholder="#1890ff"
            style="flex: 1"
            :disabled="holidayThemeLocked"
          />
        </div>
      </a-form-item>

      <a-form-item :label="$t('components.navigation.page.systemsetting.borderradius')">
        <a-radio-group
          :value="setting.borderRadius"
          :disabled="holidayThemeLocked"
          @update:value="onBorderRadius"
        >
          <a-radio-button :value="0">
            0
          </a-radio-button>
          <a-radio-button :value="5">
            5
          </a-radio-button>
          <a-radio-button :value="10">
            10
          </a-radio-button>
          <a-radio-button :value="15">
            15
          </a-radio-button>
          <a-radio-button :value="20">
            20
          </a-radio-button>
        </a-radio-group>
      </a-form-item>

      <a-form-item :label="$t('components.navigation.page.systemsetting.fontsize')">
        <a-slider
          :value="fontSize"
          :min="15"
          :max="22"
          :step="1"
          :disabled="holidayThemeLocked"
          @update:value="onFontSize"
        />
        <span style="margin-left: 8px">{{ fontSize }}px</span>
      </a-form-item>

      <a-form-item :label="$t('components.navigation.page.systemsetting.colorweak')">
        <a-switch
          v-model:checked="setting.colorWeak"
          :disabled="holidayThemeLocked"
          @change="handleChange"
        />
      </a-form-item>

      <a-form-item :label="$t('components.navigation.page.systemsetting.graymode')">
        <a-switch
          v-model:checked="setting.grayscale"
          :disabled="holidayThemeLocked"
          @change="handleChange"
        />
      </a-form-item>
    </a-space>
  </div>
</template>

<script setup lang="ts">
/**
 * 主题设置：保留原方块色板样式；选色走 themeColorStore，与登录页 TaktColorToggle 互通
 */
import { RiCheckLine } from '@remixicon/vue'
import type { AppSetting, ThemeColor } from '@/stores/common/useSettingStore'
import {
  themeColorMap,
  themeColorI18nKeyMap,
  themeColorToPreset,
  validateFontSize,
  useSettingStore,
} from '@/stores/common/useSettingStore'
import { useThemeStore } from '@/stores/common/useThemeStore'
import { useThemeColorStore } from '@/stores/common/useThemeColorStore'
import { useUserStore } from '@/stores/identity/useUserStore'
import { applySettings, notifySettingsChanged } from '@/utils/applySettings'
import { EventBus } from '@/utils/eventBus'
import { defaultSetting } from '@/setting'
import { isHolidayThemeActive, type TaktThemeMode } from '@/utils/theme'

const settingStore = useSettingStore()
const themeStore = useThemeStore()
const themeColorStore = useThemeColorStore()
const userStore = useUserStore()
const injectedSetting = inject<AppSetting>('setting')
if (!injectedSetting) {
  throw new Error('AppSetting is not provided')
}
const draftSetting = injectedSetting
/** 抽屉快照与 Pinia 互通；改外观时先写 Store 再回填快照 */
const setting = draftSetting

/** 假日主题生效：整页主题配置只读 */
const holidayThemeLocked = computed(() => isHolidayThemeActive(userStore.holidayFromToken))

const emit = defineEmits<{
  'change': []
}>()

/**
 * 通知父级提交快照（非外观字段或需整包落库时）
 */
function handleChange(): void {
  if (holidayThemeLocked.value) {
    return
  }
  emit('change')
}

/** 允许的圆角档位 */
const BORDER_RADIUS_OPTIONS = [0, 5, 10, 15, 20] as const

/** 主题模式（与登录页 / 顶栏 TaktThemeToggle 同源；默认深色） */
const themeMode = computed<TaktThemeMode>(() => {
  const mode = themeStore.mode
  if (mode === 'light' || mode === 'dark' || mode === 'system') {
    return mode
  }
  return defaultSetting.theme
})

/** 当前主题色短键（与 TaktColorToggle / AppSetting 同源，驱动原色板选中态） */
const activeThemeColorType = computed(() => settingStore.setting.themeColor.type)

/** 当前字号（与 TaktHeaderFont / AppSetting 同源） */
const fontSize = computed(() => validateFontSize(settingStore.setting.fontSize))

/**
 * 用 Pinia 当前外观回填抽屉快照，保证与登录 / 顶栏主题与色板选中态一致
 */
function syncDraftAppearanceFromStore(): void {
  const latest = settingStore.setting
  setting.theme = latest.theme === 'light' || latest.theme === 'dark'
    ? latest.theme
    : defaultSetting.theme
  setting.themeColor = { ...latest.themeColor }
  setting.appearanceUserOverride = latest.appearanceUserOverride === true
  setting.fontSize = validateFontSize(latest.fontSize)
}

/**
 * 写入圆角并同步 Store / ConfigProvider token
 * @param value 圆角 px
 */
function onBorderRadius(value: number | string): void {
  if (holidayThemeLocked.value) {
    return
  }
  const n = typeof value === 'number' ? value : Number(value)
  const borderRadius = (BORDER_RADIUS_OPTIONS as readonly number[]).includes(n)
    ? n
    : 5
  setting.borderRadius = borderRadius
  settingStore.patchSetting({ borderRadius })
  applySettings()
  notifySettingsChanged()
  emit('change')
}

/**
 * 主题模式切换：走 theme Store（与登录页 / 顶栏 TaktThemeToggle 同源）
 * @param value 浅色 / 深色 / 跟随系统
 */
function onThemeMode(value: string | number): void {
  if (holidayThemeLocked.value) {
    return
  }
  const next = String(value)
  if (next !== 'light' && next !== 'dark' && next !== 'system') {
    return
  }
  themeStore.setThemeMode(next)
  syncDraftAppearanceFromStore()
  applySettings()
  notifySettingsChanged()
  emit('change')
}

const customColorValue = computed({
  get: () => settingStore.setting.themeColor.customColor || '#1890ff',
  set: (v) => {
    if (holidayThemeLocked.value) {
      return
    }
    const val = (v && String(v).trim()) || '#1890ff'
    settingStore.patchSetting({
      themeColor: { type: 'custom', customColor: val },
      appearanceUserOverride: true,
    })
    syncDraftAppearanceFromStore()
    applySettings()
    notifySettingsChanged()
    emit('change')
  },
})

/**
 * 主题色短键选择：走 theme-color Store（与登录页色板同源），UI 仍为原方块色板
 * @param color 主题色短键或 custom
 */
function handleColorSelect(color: ThemeColor): void {
  if (holidayThemeLocked.value) {
    return
  }
  if (color === 'custom') {
    settingStore.patchSetting({
      themeColor: { type: 'custom', customColor: customColorValue.value },
      appearanceUserOverride: true,
    })
  } else {
    const preset = themeColorToPreset[color]
    if (preset) {
      themeColorStore.setColorPreset(preset)
    } else {
      settingStore.patchSetting({
        themeColor: { type: color },
        appearanceUserOverride: true,
      })
    }
  }
  syncDraftAppearanceFromStore()
  applySettings()
  notifySettingsChanged()
  emit('change')
}

/**
 * 自定义色取色器 input
 * @param e 原生事件
 */
function handleCustomColorPickerInput(e: Event): void {
  if (holidayThemeLocked.value) {
    return
  }
  const target = e.target
  if (!(target instanceof HTMLInputElement)) {
    return
  }
  customColorValue.value = target.value
}

/**
 * 字号滑块变更：走 settingStore（与 TaktHeaderFont 同源）
 * @param value 字号 px
 */
function onFontSize(value: number): void {
  if (holidayThemeLocked.value) {
    return
  }
  const next = validateFontSize(typeof value === 'number' ? value : Number(value))
  setting.fontSize = next
  settingStore.patchSetting({ fontSize: next })
  applySettings()
  notifySettingsChanged()
  emit('change')
}

/** 登录页 / 顶栏主题与色板、字号切换后回填抽屉选中态 */
watch(
  () =>
    [
      themeStore.mode,
      settingStore.setting.theme,
      settingStore.setting.themeColor.type,
      settingStore.setting.themeColor.customColor,
      settingStore.setting.appearanceUserOverride,
      settingStore.setting.fontSize,
    ] as const,
  () => {
    syncDraftAppearanceFromStore()
  },
)

/**
 * TaktColorToggle 广播后同步快照
 * @param _payload 主题色变更载荷
 */
function onThemeColorChange(_payload: { preset: string; color: string }): void {
  syncDraftAppearanceFromStore()
  emit('change')
}

/**
 * TaktThemeToggle 广播后同步快照
 * @param _payload 主题变更载荷
 */
function onThemeChange(_payload: { theme: string }): void {
  syncDraftAppearanceFromStore()
  emit('change')
}

onMounted(() => {
  EventBus.on('theme-color:change', onThemeColorChange)
  EventBus.on('theme:change', onThemeChange)
})

onUnmounted(() => {
  EventBus.off('theme-color:change', onThemeColorChange)
  EventBus.off('theme:change', onThemeChange)
})
</script>

<style scoped>
.theme-settings-space :deep(.ant-space-item) {
  margin-bottom: 4px;
}
.theme-settings-space :deep(.ant-space-item:last-child) {
  margin-bottom: 0;
}

.setting-label-tip {
  margin-left: 4px;
  color: var(--ant-color-text-tertiary);
  cursor: help;
  font-size: 14px;
}

.theme-color-picker {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;

  &.is-readonly {
    opacity: 0.55;
    pointer-events: none;
  }

  :deep(.ant-tooltip-trigger) {
    display: block;
  }

  .color-item {
    width: 32px;
    height: 32px;
    border-radius: 4px;
    cursor: pointer;
    border: 2px solid transparent;
    transition: all 0.2s;
    display: flex;
    align-items: center;
    justify-content: center;

    .color-item-check {
      color: white;
    }

    &.active {
      border-color: transparent;
      box-shadow: none;
    }

    &.custom {
      background: #f0f0f0;
      border: 1px dashed #d9d9d9;

      span {
        font-size: 12px;
        color: #666;
      }

      .color-item-check.custom-check {
        color: var(--ant-color-primary);
      }

      &.active {
        border-color: #d9d9d9;
        box-shadow: none;
      }
    }
  }
}
</style>
