// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/composables
// 文件名称：useTaktTableViewportScrollY.ts
// 创建时间：2026-06-15
// 创建人：Takt365(Cursor AI)
// 功能描述：视口 fallback scroll.y；按 showTabs 与 chrome 开关扣减（Tab/查询/工具栏/分页有无不同）。整页优先用 measurePageTableBodyScrollY
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import { computed, onBeforeUnmount, onMounted, ref, unref, watch, type MaybeRef } from 'vue';
import { storeToRefs } from 'pinia';
import { defaultSetting, useSettingStore } from '@/stores/common/useSettingStore';
import {
  computeTableScrollYPx,
  type TaktTablePageChromeFlags,
  type TaktTableScrollLayout,
} from '@/utils/tableScroll';

/**
 * 监听视口尺寸，输出 Ant Design Table 可用的 scroll.y 像素高度（fallback）
 * @param scrollLayout 表格布局场景（与 takt-single-table scrollLayout 一致）
 * @param chrome 页面壳开关；hasTabs 默认跟设置 showTabs
 * @returns 响应式 scroll.y（px）
 */
export function useTaktTableViewportScrollY(
  scrollLayout: MaybeRef<TaktTableScrollLayout> = 'page',
  chrome: MaybeRef<TaktTablePageChromeFlags | undefined> = undefined,
) {
  const { setting } = storeToRefs(useSettingStore());
  const settingSafe = computed(() => setting.value ?? defaultSetting);

  /** 合并设置中的 showTabs 与调用方 chrome */
  function resolveChrome(): TaktTablePageChromeFlags {
    const incoming = unref(chrome) ?? {};
    const settingRecord = settingSafe.value as Record<string, unknown>;
    const headerHeight =
      typeof settingRecord.headerHeight === 'number' ? settingRecord.headerHeight : undefined;
    return {
      ...incoming,
      hasTabs: incoming.hasTabs ?? !!settingSafe.value.showTabs,
      fixedHeader: incoming.fixedHeader ?? !!settingSafe.value.fixedHeader,
      headerHeightPx: incoming.headerHeightPx ?? headerHeight,
    };
  }

  /** 当前视口计算得到的 scroll.y（px） */
  const scrollYPx = ref(computeTableScrollYPx(unref(scrollLayout), undefined, resolveChrome()));

  /** 按当前 window.innerHeight 与 chrome 重算 scroll.y */
  function recalcViewportScrollY(): void {
    const vh = typeof window !== 'undefined' ? window.innerHeight : undefined;
    scrollYPx.value = computeTableScrollYPx(unref(scrollLayout), vh, resolveChrome());
  }

  onMounted(() => {
    recalcViewportScrollY();
    window.addEventListener('resize', recalcViewportScrollY);
  });

  onBeforeUnmount(() => {
    window.removeEventListener('resize', recalcViewportScrollY);
  });

  watch(
    () =>
      [
        unref(scrollLayout),
        unref(chrome),
        settingSafe.value.showTabs,
        settingSafe.value.fixedHeader,
      ] as const,
    () => {
      recalcViewportScrollY();
    },
  );

  return scrollYPx;
}
