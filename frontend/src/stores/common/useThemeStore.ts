// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/stores/common
// 文件名称：useThemeStore.ts
// 创建时间：2026-05-25
// 创建人：Takt365(Cursor AI)
// 功能描述：主题状态管理（Ant Design Vue ConfigProvider 算法 + Tailwind CSS 变量联动）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import { defineStore } from 'pinia';
import { ref, computed, watch } from 'vue';
import { usePreferredDark } from '@vueuse/core';
import type { AppSetting } from '@/types/setting.types';
import { readSettingFromStorage } from '@/setting';
import { useSettingStore } from '@/stores/common/useSettingStore';
import { useUserStore } from '@/stores/identity/useUserStore';
import { EventBus } from '@/utils/eventBus';
import { TAKT_THEME_STORAGE_KEY } from '@/utils/common';
import {
  applyThemeDom,
  isHolidayThemeActive,
  readStoredThemeMode,
  systemDefaultThemeMode,
  type TaktResolvedTheme,
  type TaktThemeMode,
} from '@/utils/theme';

/** setThemeMode 选项 */
export interface TaktSetThemeModeOptions {
  /** 是否为用户主动切换（false 时仅同步状态，不锁定系统默认） */
  userInitiated?: boolean;
  /** 为 true 时不广播 theme:change（applySettings 同步用） */
  silent?: boolean;
}

/**
 * 规范化主题模式；非法值回落默认深色
 * @param value 原始模式
 * @returns 合法模式
 */
function normalizeThemeMode(value: string | null | undefined): TaktThemeMode {
  if (value === 'light' || value === 'dark' || value === 'system') {
    return value;
  }
  return systemDefaultThemeMode;
}

/**
 * 主题状态管理（登录页 / 顶栏 / ThemeSettings 共用；默认深色）
 */
export const useThemeStore = defineStore('theme', () => {
  const initialSetting = readSettingFromStorage();
  /** 未手动选外观：defaultSetting.theme（深色）；已选手动：TAKT_THEME / app-setting */
  const mode = ref<TaktThemeMode>(
    normalizeThemeMode(
      initialSetting.appearanceUserOverride
        ? readStoredThemeMode()
        : initialSetting.theme,
    ),
  );
  /** 系统是否偏好深色（跟随 OS） */
  const prefersDark = usePreferredDark();

  /**
   * 实际生效的主题（light / dark）
   */
  const resolvedTheme = computed<TaktResolvedTheme>(() => {
    if (mode.value === 'system') {
      return prefersDark.value ? 'dark' : 'light';
    }
    return mode.value;
  });

  watch(
    resolvedTheme,
    (resolved) => {
      applyThemeDom(resolved);
    },
    { immediate: true },
  );

  /**
   * 设置主题模式
   * @param {TaktThemeMode} next 目标模式
   * @param {TaktSetThemeModeOptions} options 是否用户主动切换
   * @returns {void}
   */
  function setThemeMode(next: TaktThemeMode, options?: TaktSetThemeModeOptions): void {
    const userInitiated = options?.userInitiated !== false;
    const silent = options?.silent === true;
    // 假日主题生效时禁止用户改明暗（静默同步仍允许）
    if (userInitiated && isHolidayThemeActive(useUserStore().holidayFromToken)) {
      return;
    }
    const settingStore = useSettingStore();
    const normalized = normalizeThemeMode(next);

    if (mode.value === normalized) {
      if (userInitiated) {
        const patch: Partial<AppSetting> = {};
        if (!settingStore.setting.appearanceUserOverride) {
          patch.appearanceUserOverride = true;
        }
        if (
          (normalized === 'light' || normalized === 'dark')
          && settingStore.setting.theme !== normalized
        ) {
          patch.theme = normalized;
        }
        if (Object.keys(patch).length > 0) {
          settingStore.patchSetting(patch);
        }
      }
      return;
    }

    mode.value = normalized;
    localStorage.setItem(TAKT_THEME_STORAGE_KEY, normalized);

    if (userInitiated) {
      const patch: Partial<AppSetting> = {
        appearanceUserOverride: true,
      };
      if (normalized === 'light' || normalized === 'dark') {
        patch.theme = normalized;
      }
      settingStore.patchSetting(patch);
    } else if (normalized === 'light' || normalized === 'dark') {
      if (settingStore.setting.appearanceUserOverride && settingStore.setting.theme !== normalized) {
        settingStore.patchSetting({ theme: normalized });
      }
    }

    if (!silent) {
      EventBus.emit('theme:change', { theme: resolvedTheme.value });
    }
  }

  /**
   * 在浅色与深色之间切换（不经过 system）
   * @returns {void}
   */
  function toggleThemeMode(): void {
    setThemeMode(resolvedTheme.value === 'dark' ? 'light' : 'dark');
  }

  return {
    mode,
    resolvedTheme,
    setThemeMode,
    toggleThemeMode,
  };
});
