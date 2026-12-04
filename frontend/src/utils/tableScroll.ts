// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：@/utils/tableScroll
// 文件名称：tableScroll.ts
// 创建时间：2026-06-07
// 创建人：Takt365(Cursor AI)
// 功能描述：Ant Design Vue 表格 scroll / 列呈现 / 单元格溢出省略纯函数；scroll.y 为布局高度（与数据行数无关）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { TableColumnsType } from 'ant-design-vue'
import type { ColumnGroupType, ColumnType } from 'ant-design-vue/es/table/interface'
import { formatCalendarDate } from '@/utils/datetime'
import { TAKT_LARGE_DATA_AUTO_THRESHOLD } from '@/utils/taktLargeData'

/** 表格 / 树：与下拉共用大数据自动阈值 */
export const TAKT_TABLE_AUTO_VIRTUAL_ROW_THRESHOLD = TAKT_LARGE_DATA_AUTO_THRESHOLD

type TableColumnItem = ColumnType<Record<string, unknown>> | ColumnGroupType<Record<string, unknown>>;

/** 行选择列占用宽度（与 Ant Design Table selection 列对齐） */
export const TAKT_TABLE_ROW_SELECTION_WIDTH = 48;

/** 未显式配置 width 时的默认列宽 */
export const TAKT_TABLE_DEFAULT_COLUMN_WIDTH = 120;

/** 单元格溢出省略内层包裹 class（与 table-ellipsis-base.css 对齐） */
export const TAKT_TABLE_CELL_ELLIPSIS_INNER_CLASS = 'takt-table-cell-ellipsis-inner';

/** 表格默认 scroll.y 布局场景（全局唯一配置入口） */
export type TaktTableScrollLayout =
  | 'page'
  | 'pageWithInnerTabs'
  | 'treeRight'
  | 'treeLeft'
  | 'headerLineLr'
  | 'lineTbMaster'
  | 'lineTbDetail'
  | 'editable';

/**
 * 固定顶栏 TaktHeader 默认高度（px），与 layouts/side|top|mix 及 takt-header 默认 height=40 对齐
 */
export const TAKT_LAYOUT_HEADER_HEIGHT_PX = 40;

/**
 * 布局底栏+缝隙（px），与 SideLayout/TopLayout/MixLayout `footerAndGap = 44` 对齐（Footer 40 + margin 2+2）
 */
export const TAKT_LAYOUT_FOOTER_GAP_PX = 44;

/**
 * 多标签 TaktTabs 高度（px）；关闭「显示标签页」时为 0
 */
export const TAKT_LAYOUT_TABS_HEIGHT_PX = 40;

/**
 * 页面 p-4 上下内边距合计（px）
 */
export const TAKT_TABLE_PAGE_PADDING_Y_PX = 32;

/**
 * 页面壳 DOM 选择器（实测高度权威源；常量仅 DOM 未就绪时 fallback）
 * scroll.y = layout-content.clientHeight − PaneTabs 导航 − QueryBar − ToolsBar − Pagination − 页 padding − 表头 − 表 margin
 */
export const TAKT_PAGE_TABLE_CHROME_SELECTOR = {
  paneTabs: '.takt-pane-tabs',
  paneTabsNav: '.takt-pane-tabs .ant-tabs-nav',
  queryBar: '.takt-query-bar',
  toolsBar: '.takt-tools-bar',
  pagination: '.takt-pagination',
  singleTable: '.takt-single-table',
  treeRightTable: '.takt-tree-right-table',
} as const;

/**
 * TaktQueryBar 外高 fallback（margin 4*2 + padding 4*2 + 控件约 32；仅未挂载时）
 */
export const TAKT_TABLE_QUERY_BAR_HEIGHT_PX = 48;

/**
 * TaktToolsBar 外高 fallback（按钮 32 + margin-bottom 4；仅未挂载时）
 */
export const TAKT_TABLE_TOOLS_BAR_HEIGHT_PX = 36;

/**
 * TaktPagination 外高 fallback（small + margin-bottom 4；仅未挂载时）
 */
export const TAKT_TABLE_PAGINATION_CHROME_PX = 36;

/**
 * TaktPaneTabs 导航条外高 fallback（ant-tabs-nav；仅未挂载时）
 */
export const TAKT_TABLE_PANE_TABS_NAV_HEIGHT_PX = 46;

/**
 * TaktSingleTable 自身上下 margin（0 4px 4px 4px → 底 4）
 */
export const TAKT_TABLE_ROOT_MARGIN_Y_PX = 4;

/**
 * @deprecated 仅兼容旧引用；请用 computeTablePageChromeReservePx / measurePageTableBodyScrollY
 */
export const TAKT_TABLE_PAGE_SHELL_BELOW_HEADER_PX =
  TAKT_LAYOUT_TABS_HEIGHT_PX +
  TAKT_TABLE_PAGE_PADDING_Y_PX +
  TAKT_TABLE_QUERY_BAR_HEIGHT_PX +
  TAKT_TABLE_TOOLS_BAR_HEIGHT_PX +
  TAKT_TABLE_PAGINATION_CHROME_PX +
  TAKT_TABLE_ROOT_MARGIN_Y_PX;

/**
 * 内容区内嵌 a-tabs 标签栏额外预留（px）；在 page 预留之上再减（个人中心等）
 */
export const TAKT_TABLE_INNER_TABS_CHROME_PX = 48;

/** Ant Design Table 表头高度回退（size=middle） */
export const TAKT_TABLE_HEADER_FALLBACK_PX = 56;

/**
 * 横向滚动条高度（px，Windows 经典条约 17；限高外壳 measureConstrained 时从容器高度扣出）
 */
export const TAKT_TABLE_HORIZONTAL_SCROLLBAR_PX = 17;

/** 兼容旧名：布局底栏高度，现与 footerAndGap 同为 44 */
export const TAKT_LAYOUT_FOOTER_HEIGHT_PX = TAKT_LAYOUT_FOOTER_GAP_PX;

/**
 * 整页列表 chrome 开关 / 实测高度（有则用实测，无则按有无开关套 fallback）
 */
export type TaktTablePageChromeFlags = {
  /** 布局多标签（路由 TaktTabs）；默认 true */
  hasTabs?: boolean;
  /** 页内 TaktQueryBar；默认 true */
  hasQueryBar?: boolean;
  /** 页内 TaktToolsBar；默认 true */
  hasToolsBar?: boolean;
  /** 外置/内置 TaktPagination；默认 true */
  hasPagination?: boolean;
  /** 页内 TaktPaneTabs；默认 false */
  hasPaneTabs?: boolean;
  /** 内容区内嵌 a-tabs（pageWithInnerTabs 旧路径）；默认 false */
  hasInnerTabs?: boolean;
  /** 固定顶栏；默认 true */
  fixedHeader?: boolean;
  /** 顶栏高度；默认 40 */
  headerHeightPx?: number;
  /** DOM 实测外高（优先于开关 fallback） */
  measured?: Partial<TaktPageTableChromeHeights>;
};

/**
 * 页面壳各块实测外高（含 margin；单位 px）
 */
export type TaktPageTableChromeHeights = {
  /** TaktPaneTabs 导航条（.ant-tabs-nav）外高；无则为 0 */
  paneTabsNavPx: number;
  /** TaktQueryBar 外高；无则为 0 */
  queryBarPx: number;
  /** TaktToolsBar 外高；无则为 0 */
  toolsBarPx: number;
  /** TaktPagination 外高；无则为 0 */
  paginationPx: number;
  /** 页面根（layout-content-inner 首子）上下 padding 合计 */
  pagePaddingYPx: number;
  /** Ant 表头高度 */
  tableHeaderPx: number;
  /** 表格根上下 margin 合计 */
  tableRootMarginYPx: number;
};

/**
 * 按页面壳有无项累计视口预留；有 measured 时用实测高度
 * @param flags 页面壳开关与可选实测
 * @returns 从 innerHeight 扣除的像素合计
 */
export function computeTablePageChromeReservePx(flags: TaktTablePageChromeFlags = {}): number {
  const hasTabs = flags.hasTabs !== false;
  const hasQueryBar = flags.hasQueryBar !== false;
  const hasToolsBar = flags.hasToolsBar !== false;
  const hasPagination = flags.hasPagination !== false;
  const hasPaneTabs = flags.hasPaneTabs === true;
  const hasInnerTabs = flags.hasInnerTabs === true;
  const fixedHeader = flags.fixedHeader !== false;
  const headerPx = flags.headerHeightPx ?? TAKT_LAYOUT_HEADER_HEIGHT_PX;
  const m = flags.measured;
  let reserve = TAKT_LAYOUT_FOOTER_GAP_PX;
  if (fixedHeader) {
    reserve += headerPx;
  }
  if (hasTabs) {
    reserve += TAKT_LAYOUT_TABS_HEIGHT_PX;
  }
  reserve += m?.pagePaddingYPx ?? TAKT_TABLE_PAGE_PADDING_Y_PX;
  if (m?.paneTabsNavPx != null) {
    reserve += m.paneTabsNavPx;
  } else if (hasPaneTabs || hasInnerTabs) {
    reserve += hasPaneTabs ? TAKT_TABLE_PANE_TABS_NAV_HEIGHT_PX : TAKT_TABLE_INNER_TABS_CHROME_PX;
  }
  if (m?.queryBarPx != null) {
    reserve += m.queryBarPx;
  } else if (hasQueryBar) {
    reserve += TAKT_TABLE_QUERY_BAR_HEIGHT_PX;
  }
  if (m?.toolsBarPx != null) {
    reserve += m.toolsBarPx;
  } else if (hasToolsBar) {
    reserve += TAKT_TABLE_TOOLS_BAR_HEIGHT_PX;
  }
  if (m?.paginationPx != null) {
    reserve += m.paginationPx;
  } else if (hasPagination) {
    reserve += TAKT_TABLE_PAGINATION_CHROME_PX;
  }
  reserve += m?.tableRootMarginYPx ?? TAKT_TABLE_ROOT_MARGIN_Y_PX;
  reserve += m?.tableHeaderPx ?? TAKT_TABLE_HEADER_FALLBACK_PX;
  return reserve;
}

/**
 * @deprecated 仅兼容旧引用；请用 computeTablePageChromeReservePx / computeTableScrollYPx
 */
export const TAKT_TABLE_VIEWPORT_CHROME_RESERVE = computeTablePageChromeReservePx();

/**
 * 元素纵向外高（getBoundingClientRect.height + marginTop + marginBottom）
 * @param el 目标元素
 * @returns 外高 px；隐藏或未布局为 0
 */
export function measureElementOuterHeightY(el: HTMLElement | null | undefined): number {
  if (el == null || typeof window === 'undefined') {
    return 0;
  }
  const style = window.getComputedStyle(el);
  if (style.display === 'none' || style.visibility === 'hidden') {
    return 0;
  }
  const h = el.getBoundingClientRect().height;
  if (!(h > 0)) {
    return 0;
  }
  return h + (Number.parseFloat(style.marginTop) || 0) + (Number.parseFloat(style.marginBottom) || 0);
}

/**
 * 收集与当前表相关的壳层 DOM（供 ResizeObserver 订阅）
 * @param tableBodyEl 表体宿主
 * @returns 需观察的元素列表（去重）
 */
export function queryPageTableChromeElements(
  tableBodyEl: HTMLElement | null | undefined,
): HTMLElement[] {
  if (tableBodyEl == null) {
    return [];
  }
  const list: HTMLElement[] = [];
  const push = (el: Element | null | undefined) => {
    if (el instanceof HTMLElement && !list.includes(el)) {
      list.push(el);
    }
  };
  const content = tableBodyEl.closest('.layout-content');
  push(content);
  push(content?.querySelector('.layout-content-inner'));
  const paneTabs = tableBodyEl.closest(TAKT_PAGE_TABLE_CHROME_SELECTOR.paneTabs);
  push(paneTabs);
  push(paneTabs?.querySelector('.ant-tabs-nav'));
  const tableRoot =
    tableBodyEl.closest(TAKT_PAGE_TABLE_CHROME_SELECTOR.singleTable) ??
    tableBodyEl.closest(TAKT_PAGE_TABLE_CHROME_SELECTOR.treeRightTable);
  push(tableRoot);
  const scope = tableRoot?.parentElement ?? content;
  if (scope != null) {
    push(scope.querySelector(TAKT_PAGE_TABLE_CHROME_SELECTOR.queryBar));
    push(scope.querySelector(TAKT_PAGE_TABLE_CHROME_SELECTOR.toolsBar));
    push(scope.querySelector(`:scope > ${TAKT_PAGE_TABLE_CHROME_SELECTOR.pagination}`));
    push(tableRoot?.querySelector(`:scope > ${TAKT_PAGE_TABLE_CHROME_SELECTOR.pagination}`));
  }
  push(tableBodyEl);
  return list;
}

/**
 * 实测当前表关联的 PaneTabs / QueryBar / ToolsBar / Pagination 等外高
 * @param tableBodyEl 表体宿主
 * @returns 各块外高；无法定位 layout-content 时各为 0
 */
export function measurePageTableChromeHeights(
  tableBodyEl: HTMLElement | null | undefined,
): TaktPageTableChromeHeights {
  const empty: TaktPageTableChromeHeights = {
    paneTabsNavPx: 0,
    queryBarPx: 0,
    toolsBarPx: 0,
    paginationPx: 0,
    pagePaddingYPx: 0,
    tableHeaderPx: 0,
    tableRootMarginYPx: 0,
  };
  if (tableBodyEl == null || typeof window === 'undefined') {
    return empty;
  }
  const content = tableBodyEl.closest('.layout-content') as HTMLElement | null;
  if (content == null) {
    return empty;
  }
  const contentInner = content.querySelector('.layout-content-inner') as HTMLElement | null;
  const pageRoot = (contentInner?.firstElementChild as HTMLElement | null) ?? null;
  if (pageRoot != null) {
    const ps = window.getComputedStyle(pageRoot);
    empty.pagePaddingYPx =
      (Number.parseFloat(ps.paddingTop) || 0) + (Number.parseFloat(ps.paddingBottom) || 0);
  }
  const paneTabs = tableBodyEl.closest(TAKT_PAGE_TABLE_CHROME_SELECTOR.paneTabs) as HTMLElement | null;
  if (paneTabs != null) {
    const nav = paneTabs.querySelector('.ant-tabs-nav') as HTMLElement | null;
    empty.paneTabsNavPx = measureElementOuterHeightY(nav);
  }
  const tableRoot =
    (tableBodyEl.closest(TAKT_PAGE_TABLE_CHROME_SELECTOR.singleTable) as HTMLElement | null) ??
    (tableBodyEl.closest(TAKT_PAGE_TABLE_CHROME_SELECTOR.treeRightTable) as HTMLElement | null);
  const scope = (tableRoot?.parentElement as HTMLElement | null) ?? content;
  empty.queryBarPx = measureElementOuterHeightY(
    scope.querySelector(TAKT_PAGE_TABLE_CHROME_SELECTOR.queryBar) as HTMLElement | null,
  );
  empty.toolsBarPx = measureElementOuterHeightY(
    scope.querySelector(TAKT_PAGE_TABLE_CHROME_SELECTOR.toolsBar) as HTMLElement | null,
  );
  const internalPag = tableRoot?.querySelector(
    `:scope > ${TAKT_PAGE_TABLE_CHROME_SELECTOR.pagination}`,
  ) as HTMLElement | null;
  const siblingPag = scope.querySelector(
    `:scope > ${TAKT_PAGE_TABLE_CHROME_SELECTOR.pagination}`,
  ) as HTMLElement | null;
  empty.paginationPx = measureElementOuterHeightY(internalPag ?? siblingPag);
  if (tableRoot != null) {
    const rs = window.getComputedStyle(tableRoot);
    empty.tableRootMarginYPx =
      (Number.parseFloat(rs.marginTop) || 0) + (Number.parseFloat(rs.marginBottom) || 0);
  }
  const headerEl = tableBodyEl.querySelector('.ant-table-header') as HTMLElement | null;
  empty.tableHeaderPx =
    headerEl != null && headerEl.offsetHeight > 0
      ? headerEl.offsetHeight
      : TAKT_TABLE_HEADER_FALLBACK_PX;
  return empty;
}

/**
 * 解析 layout-content 可用高度（SideLayout 定高优先；未定高时用视口 − content 顶 − footer）
 * @param contentEl .layout-content
 * @returns 可用像素高度
 */
function resolveLayoutContentAvailableHeightPx(contentEl: HTMLElement): number {
  const styled = contentEl.clientHeight;
  const fromViewport =
    window.innerHeight - contentEl.getBoundingClientRect().top - TAKT_LAYOUT_FOOTER_GAP_PX;
  // 定高布局：clientHeight 接近视口推算；内容塌缩时 clientHeight 明显偏小 → 用视口推算
  if (styled > 0 && styled >= fromViewport * 0.85) {
    return styled;
  }
  return Math.max(styled, fromViewport);
}

/**
 * 实测整页表 scroll.y（规范：有无数据均撑满视口；横条命中与可视对齐）
 *
 * 公式（不依赖分页「当前位置」，避免表体塌缩时测矮）：
 * layout-content 可用高
 * − 页 padding
 * − TaktPaneTabs 导航外高（无则 0）
 * − TaktQueryBar 外高（无则 0）
 * − TaktToolsBar 外高（无则 0）
 * − TaktPagination 外高（无则 0）
 * − 表根 margin
 * − 表头高度
 *
 * Ant scroll.y = 表体区（横条在体内），故不再另扣横条高度。
 * @param tableBodyEl TaktSingleTable / TreeRight 的表体宿主
 * @returns scroll.y（px）；无法测量时为 0
 */
export function measurePageTableBodyScrollY(tableBodyEl: HTMLElement | null | undefined): number {
  if (tableBodyEl == null || typeof window === 'undefined') {
    return 0;
  }
  const content = tableBodyEl.closest('.layout-content') as HTMLElement | null;
  if (content == null) {
    return 0;
  }
  const available = resolveLayoutContentAvailableHeightPx(content);
  if (!(available > 0)) {
    return 0;
  }
  const chrome = measurePageTableChromeHeights(tableBodyEl);
  const raw =
    available -
    chrome.pagePaddingYPx -
    chrome.paneTabsNavPx -
    chrome.queryBarPx -
    chrome.toolsBarPx -
    chrome.paginationPx -
    chrome.tableRootMarginYPx -
    chrome.tableHeaderPx;
  return Math.max(TAKT_TABLE_SCROLL_Y_MIN, Math.floor(raw));
}

/** 表单内嵌可编辑子表默认纵向滚动高度（px） */
export const TAKT_EDITABLE_TABLE_DEFAULT_SCROLL_Y = 240;

/** scroll.y 像素下限（避免视口过小时表格不可滚动） */
export const TAKT_TABLE_SCROLL_Y_MIN = 200;

/** 无 window 时的视口高度回退（SSR/单测） */
export const TAKT_TABLE_VIEWPORT_HEIGHT_FALLBACK = 800;

/** 左树虚拟滚动测量失败时的回退高度（px） */
export const TAKT_TREE_LEFT_VIRTUAL_HEIGHT_FALLBACK = 400;

/**
 * 是否启用 Ant Design Vue Table / Tree 虚拟滚动（默认开；超大数据强制开；❌ 不截断行数据）
 * @param rowCount 当前绑定行数（表格 dataSource.length 或树节点总数）
 * @param virtualProp 组件 virtual；true 强制开；false 未超阈值时可关；省略则默认开
 * @returns {boolean} 是否开启 virtual
 */
export function shouldUseTableVirtualScroll(
  rowCount: number,
  virtualProp?: boolean,
): boolean {
  const len = Number.isFinite(rowCount) && rowCount > 0 ? Math.floor(rowCount) : 0
  if (virtualProp === true) {
    return true
  }
  // 超大数据强制虚拟化（防呆）；不是「库里只能查这么多条」
  if (len >= TAKT_LARGE_DATA_AUTO_THRESHOLD) {
    return true
  }
  if (virtualProp === false) {
    return false
  }
  return true
}

/**
 * 统计树节点总数（含子孙；达到 stopAt 后提前结束，供虚拟化阈值判断）
 * @param nodes 树根列表
 * @param childrenField 子节点字段名
 * @param stopAt 达到后停止计数（默认阈值 + 1）
 * @returns {number} 节点数（可能截断为 stopAt）
 */
export function countTreeNodesForVirtualScroll(
  nodes: readonly Record<string, unknown>[] | null | undefined,
  childrenField = 'children',
  stopAt: number = TAKT_TABLE_AUTO_VIRTUAL_ROW_THRESHOLD + 1,
): number {
  if (!nodes?.length || stopAt <= 0) {
    return 0;
  }
  let count = 0;
  const stack: Record<string, unknown>[] = [...nodes];
  while (stack.length > 0 && count < stopAt) {
    const node = stack.pop();
    if (!node) {
      continue;
    }
    count += 1;
    const children = node[childrenField];
    if (Array.isArray(children) && children.length > 0) {
      for (let i = 0; i < children.length; i += 1) {
        const child = children[i];
        if (child && typeof child === 'object') {
          stack.push(child as Record<string, unknown>);
        }
      }
    }
  }
  return count;
}

/**
 * 解析用于计算的视口高度
 * @param viewportHeight 调用方传入的视口高度；缺省时读 window.innerHeight
 * @returns 有效视口像素高度
 */
export function resolveTableViewportHeight(viewportHeight?: number): number {
  if (typeof viewportHeight === 'number' && Number.isFinite(viewportHeight) && viewportHeight > 0) {
    return viewportHeight
  }
  if (typeof window !== 'undefined' && typeof window.innerHeight === 'number' && window.innerHeight > 0) {
    return window.innerHeight
  }
  return TAKT_TABLE_VIEWPORT_HEIGHT_FALLBACK
}

/**
 * 解析弹出窗体高度（仅 .ant-modal / .ant-modal-content / .ant-modal-body / host）
 * ❌ 禁止回落 window.innerHeight（浏览器视口 ≠ 弹出窗体）
 * @param hostEl 弹窗内任意宿主元素（如表格外包 div）
 * @returns 弹出窗体像素高度；尚未布局完成时为 0
 */
export function resolveFormHostViewportHeight(hostEl?: HTMLElement | null): number {
  if (hostEl == null) {
    return 0
  }
  const modalContent = hostEl.closest('.ant-modal-content') as HTMLElement | null
  if (modalContent != null && modalContent.clientHeight > 0) {
    return modalContent.clientHeight
  }
  const modal = hostEl.closest('.ant-modal') as HTMLElement | null
  if (modal != null && modal.clientHeight > 0) {
    return modal.clientHeight
  }
  const modalBody = hostEl.closest('.ant-modal-body') as HTMLElement | null
  if (modalBody != null && modalBody.clientHeight > 0) {
    return modalBody.clientHeight
  }
  if (hostEl.clientHeight > 0) {
    return hostEl.clientHeight
  }
  return 0
}

/**
 * 按视口高度 × 分子/分母计算表格 scroll.y（如窗体高 × 5/4）
 * @param numerator 分子（如 5）
 * @param denominator 分母（如 4）
 * @param viewportHeight 视口高度；缺省为 window
 * @returns scroll.y 像素值
 */
export function computeRatioScrollYPx(
  numerator: number,
  denominator: number,
  viewportHeight?: number,
): number {
  const vh = resolveTableViewportHeight(viewportHeight)
  const den = denominator > 0 ? denominator : 1
  const num = Number.isFinite(numerator) ? numerator : 1
  return Math.max(TAKT_TABLE_SCROLL_Y_MIN, Math.floor((vh * num) / den))
}

/**
 * 从弹出窗体实测高度计算 scroll.y = 窗体高度 × 分子/分母（如 5/4）
 * 窗体尚未布局时返回下限，❌ 不改用浏览器视口
 * @param hostEl 弹窗内宿主
 * @param numerator 分子
 * @param denominator 分母
 * @returns scroll.y 像素值
 */
export function computeFormHostRatioScrollYPx(
  hostEl: HTMLElement | null | undefined,
  numerator: number,
  denominator: number,
): number {
  const hostHeight = resolveFormHostViewportHeight(hostEl)
  if (hostHeight <= 0) {
    return TAKT_TABLE_SCROLL_Y_MIN
  }
  const den = denominator > 0 ? denominator : 1
  const num = Number.isFinite(numerator) ? numerator : 1
  return Math.max(TAKT_TABLE_SCROLL_Y_MIN, Math.floor((hostHeight * num) / den))
}

/** 左右主子表明细侧标题/工具栏/外置分页等占用（px，视口 fallback；组件内优先实测 chrome） */
export const TAKT_TABLE_MASTER_DETAIL_LR_DETAIL_CHROME_PX = 152;

/** TaktPagination 默认占用高度（px，与 takt-pagination size=middle 对齐） */
export const TAKT_TABLE_PAGINATION_HEIGHT_PX = 40;

/** Ant Design Table 汇总行高度回退（size=middle，含 fixed summary） */
export const TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX = 48;

/**
 * 按已限高的表格外壳计算 scroll.y，扣掉表头、分页和横向滚动条
 * @param wrapEl 包住 TaktSingleTable 的容器
 * @param options.reservePagination 外壳内有分页但尚未渲染时仍预留分页高度
 * @returns 可放入容器的 scroll.y；容器尚未布局时为 0
 */
export function measureConstrainedTableScrollY(
  wrapEl: HTMLElement | null | undefined,
  options: { reservePagination?: boolean } = {},
): number {
  if (wrapEl == null || wrapEl.clientHeight <= 0) {
    return 0;
  }
  const headerEl = wrapEl.querySelector('.ant-table-header') as HTMLElement | null;
  const paginationEl = wrapEl.querySelector('.takt-pagination') as HTMLElement | null;
  const headerHeight =
    headerEl != null && headerEl.offsetHeight > 0
      ? headerEl.offsetHeight
      : TAKT_TABLE_HEADER_FALLBACK_PX;
  const paginationHeight =
    paginationEl != null && paginationEl.offsetHeight > 0
      ? paginationEl.offsetHeight
      : options.reservePagination
        ? TAKT_TABLE_PAGINATION_HEIGHT_PX
        : 0;
  const raw =
    wrapEl.clientHeight - headerHeight - paginationHeight - TAKT_TABLE_HORIZONTAL_SCROLLBAR_PX;
  return Math.max(1, Math.floor(raw));
}

/**
 * 左右主子表共享 scroll.y（以组件 pane 高度与两侧 chrome 实测为准，保证左右表体默认等高）
 * @param paneHeight 组件根或 pane 可用高度（px）
 * @param options.masterChromePx 左侧 master-toolbar 实测高度
 * @param options.detailChromePx 右侧 detailTitle + detail-toolbar 实测高度
 * @param options.paginationPx 表内分页占用（主表 showPagination 时）
 * @param options.tableHeaderPx 表头高度回退
 * @returns 共享 scroll.y（px）
 */
export function computeHeaderLineLrSharedScrollYPx(
  paneHeight: number,
  options: {
    masterChromePx?: number;
    detailChromePx?: number;
    paginationPx?: number;
    tableHeaderPx?: number;
  } = {},
): number {
  const masterChrome = options.masterChromePx ?? 0;
  const detailChrome = options.detailChromePx ?? 0;
  const chrome = Math.max(masterChrome, detailChrome);
  const pagination = options.paginationPx ?? 0;
  const header = options.tableHeaderPx ?? TAKT_TABLE_HEADER_FALLBACK_PX;
  const raw = paneHeight - chrome - pagination - header;
  return Math.max(TAKT_TABLE_SCROLL_Y_MIN, raw);
}

/**
 * 从已撑满父级的容器实测纵向滚动高度（左树整视口 / 右表扣除表头）
 * @param hostEl 左树 viewport 或右表 __body
 * @param options.subtractTableHeader 为 true 时扣除 .ant-table-header（右表）
 * @returns {number} a-tree.height / a-table scroll.y（px）
 */
export function measureFillHeightScrollYPx(
  hostEl: HTMLElement | null | undefined,
  options: { subtractTableHeader?: boolean } = {},
): number {
  if (hostEl == null || hostEl.clientHeight <= 0) {
    return TAKT_TABLE_SCROLL_Y_MIN;
  }
  let next = hostEl.clientHeight;
  if (options.subtractTableHeader === true) {
    const headerEl = hostEl.querySelector('.ant-table-header') as HTMLElement | null;
    const headerHeight =
      headerEl != null && headerEl.offsetHeight > 0
        ? headerEl.offsetHeight
        : TAKT_TABLE_HEADER_FALLBACK_PX;
    next -= headerHeight;
  }
  return Math.max(TAKT_TABLE_SCROLL_Y_MIN, Math.floor(next));
}

/**
 * 按布局场景与视口高度计算 scroll.y（fallback；整页优先 measurePageTableBodyScrollY）
 * @param layout 表格所在布局场景
 * @param viewportHeight 视口高度；缺省为 window.innerHeight
 * @param chrome 页面壳开关（Tab/查询/工具栏/分页有无 → 扣减不同）
 * @returns scroll.y 像素值
 */
export function computeTableScrollYPx(
  layout: TaktTableScrollLayout = 'page',
  viewportHeight?: number,
  chrome: TaktTablePageChromeFlags = {},
): number {
  const vh = resolveTableViewportHeight(viewportHeight);
  let raw: number;
  switch (layout) {
    case 'lineTbMaster':
      raw = Math.floor(vh * 0.4 - 72);
      break;
    case 'lineTbDetail':
      raw = Math.floor(vh * 0.55 - 96);
      break;
    case 'headerLineLr':
      raw =
        vh -
        computeTablePageChromeReservePx(chrome) -
        TAKT_TABLE_MASTER_DETAIL_LR_DETAIL_CHROME_PX;
      break;
    case 'editable':
      raw = TAKT_EDITABLE_TABLE_DEFAULT_SCROLL_Y;
      break;
    case 'pageWithInnerTabs':
      raw = vh - computeTablePageChromeReservePx({ ...chrome, hasPaneTabs: true, hasInnerTabs: true });
      break;
    default:
      // page / treeRight / treeLeft：视口减对应 chrome（有无 Tab/查询/工具栏不同）
      raw = vh - computeTablePageChromeReservePx(chrome);
      break;
  }
  return Math.max(TAKT_TABLE_SCROLL_Y_MIN, raw);
}

/**
 * 合并页面显式 scroll.y 与视口动态计算结果
 * @param scrollYOverride 页面 :scroll.y 覆盖值
 * @param viewportScrollYPx useTaktTableViewportScrollY 输出
 * @returns 传给 a-table 的 scroll.y
 */
export function resolveVerticalScrollY(
  scrollYOverride: number | string | undefined | null,
  viewportScrollYPx: number,
): number | string {
  if (scrollYOverride != null && scrollYOverride !== '') {
    return scrollYOverride;
  }
  return viewportScrollYPx;
}

/**
 * 按布局场景解析默认 scroll.y（像素）
 * @param layout 表格所在布局场景
 * @returns 默认纵向滚动高度（px）
 */
export function resolveDefaultTableScrollY(layout: TaktTableScrollLayout = 'page'): number {
  return computeTableScrollYPx(layout);
}

/** 表格 scroll 配置 */
export type TaktTableScrollConfig = {
  x?: number | string | true;
  y?: number | string;
};

/**
 * 解析单列数值宽度
 * @param column 列配置
 * @param fallback 无有效 width 时的回退宽度
 * @returns 像素宽度
 */
export function getTableColumnPixelWidth(
  column: { width?: string | number | null | undefined },
  fallback: number = TAKT_TABLE_DEFAULT_COLUMN_WIDTH,
): number {
  const width = column.width;
  if (typeof width === 'number' && width > 0) {
    return width;
  }
  if (typeof width === 'string' && width.trim()) {
    const parsed = Number.parseInt(width, 10);
    if (!Number.isNaN(parsed) && parsed > 0) {
      return parsed;
    }
  }
  return fallback;
}

/**
 * 累计列宽（含分组列 children）
 * @param columns 展示列
 * @param fallbackWidth 叶子列无 width 时的回退宽度
 * @returns 总像素宽度
 */
export function sumTableColumnsPixelWidth(
  columns: TableColumnsType,
  fallbackWidth: number = TAKT_TABLE_DEFAULT_COLUMN_WIDTH,
): number {
  if (!columns?.length) {
    return 0;
  }
  return columns.reduce((sum, column) => {
    const item = column as TableColumnItem;
    if ('children' in item && item.children?.length) {
      return sum + sumTableColumnsPixelWidth(item.children as TableColumnsType, fallbackWidth);
    }
    return sum + getTableColumnPixelWidth(item, fallbackWidth);
  }, 0);
}

/**
 * 列是否启用溢出省略（操作列强制否）
 * @param column 列配置
 * @returns 是否省略
 */
export function isTableColumnEllipsisEnabled(
  column: { key?: unknown; ellipsis?: unknown; className?: unknown } | null | undefined,
): boolean {
  if (column == null) {
    return false;
  }
  const key = column.key != null ? String(column.key) : '';
  if (key === 'action') {
    return false;
  }
  const className = column.className != null ? String(column.className) : '';
  if (className.split(/\s+/).includes('takt-action-column')) {
    return false;
  }
  if (column.ellipsis === false) {
    return false;
  }
  return column.ellipsis != null && column.ellipsis !== false;
}

/**
 * 解析单元格溢出悬停文案（仅标量；复杂 VNode 不设 title）
 * @param text bodyCell / 列文本
 * @returns title 或 undefined
 */
export function resolveTableCellEllipsisTitle(text: unknown): string | undefined {
  if (text == null || text === '') {
    return undefined;
  }
  if (typeof text === 'string' || typeof text === 'number' || typeof text === 'boolean') {
    const title = String(text).trim();
    return title || undefined;
  }
  return undefined;
}

/** a-table #bodyCell 插槽参数（与 Ant Design Vue 对齐的最小形态） */
export type TaktTableBodyCellSlotData = {
  text?: unknown;
  value?: unknown;
  record?: Record<string, unknown>;
  index?: number;
  renderIndex?: number;
  column?: ColumnType<Record<string, unknown>> & {
    customRender?: (data: {
      text: unknown;
      value: unknown;
      record?: Record<string, unknown>;
      index?: number;
      renderIndex?: number;
      column?: unknown;
    }) => unknown;
  };
};

/**
 * 列 key / dataIndex 是否为日历日期列（以 Date 结尾，如发行日期、生产日期）
 * @param column 列配置
 * @returns {boolean} 是否按 yyyy-MM-dd 展示
 */
export function isTableCalendarDateColumn(
  column: { key?: unknown; dataIndex?: unknown } | null | undefined,
): boolean {
  const raw = column?.key ?? column?.dataIndex;
  if (raw == null || Array.isArray(raw)) return false;
  return /date$/i.test(String(raw));
}

/**
 * 日期列单元格文本：取 text，空则回退 record 上的 dataIndex / key，再格式化为 yyyy-MM-dd
 * @param slotData bodyCell 插槽参数
 * @returns {string} yyyy-MM-dd 或空串
 */
export function resolveTableCalendarDateCellText(slotData: TaktTableBodyCellSlotData): string {
  let raw: unknown = slotData.text;
  const column = slotData.column;
  const record = slotData.record;
  if ((raw == null || raw === '') && record && column) {
    const dataIndex = column.dataIndex;
    if (typeof dataIndex === 'string' && dataIndex in record) {
      raw = record[dataIndex];
    } else if (column.key != null) {
      const key = String(column.key);
      if (key in record) raw = record[key];
    }
  }
  return formatCalendarDate(raw as string | number | Date | null | undefined);
}

/**
 * 表格已占用 #bodyCell 时的回退渲染：优先列 customRender，否则标量 text（禁止把对象 JSON 渲进单元格）。
 * 日期列的标量结果一律格式化为 yyyy-MM-dd。
 * @param slotData bodyCell 插槽参数
 * @returns customRender 结果、标量文本或 null
 */
export function resolveTableBodyCellFallback(slotData: TaktTableBodyCellSlotData): unknown {
  const column = slotData.column;
  const customRender = column?.customRender;
  let result: unknown;
  if (typeof customRender === 'function') {
    result = customRender({
      text: slotData.text,
      value: slotData.value ?? slotData.text,
      record: slotData.record,
      index: slotData.index,
      renderIndex: slotData.renderIndex ?? slotData.index,
      column,
    });
  } else {
    const text = slotData.text;
    if (text != null && typeof text === 'object') {
      return null;
    }
    result = text ?? null;
  }
  if (isTableCalendarDateColumn(column) && (typeof result === 'string' || typeof result === 'number')) {
    return formatCalendarDate(result);
  }
  return result;
}

/**
 * 分析/推移表对齐：表头强制居中；表体按 column.align（默认 left）写 inline style，避免被 Ant Design / CSS 特异性覆盖
 * @param columns 列配置
 * @returns 带 customHeaderCell / customCell 的新列
 */
export function applyAnalysisTableColumnAlign(columns: TableColumnsType): TableColumnsType {
  if (!columns?.length) {
    return []
  }
  return columns.map((column) => {
    const group = column as ColumnGroupType<Record<string, unknown>>
    if (Array.isArray(group.children) && group.children.length > 0) {
      return {
        ...group,
        children: applyAnalysisTableColumnAlign(group.children as TableColumnsType),
      }
    }
    const col = column as ColumnType<Record<string, unknown>>
    const bodyAlign = col.align === 'center' || col.align === 'right' ? col.align : 'left'
    const prevHeaderCell = col.customHeaderCell
    const prevCell = col.customCell
    return {
      ...col,
      customHeaderCell: (columnConfig) => {
        const prev =
          typeof prevHeaderCell === 'function'
            ? (prevHeaderCell(columnConfig) as Record<string, unknown> | undefined)
            : ((prevHeaderCell as Record<string, unknown> | undefined) ?? {})
        const prevStyle =
          prev?.style && typeof prev.style === 'object' ? (prev.style as Record<string, unknown>) : {}
        return {
          ...prev,
          style: {
            ...prevStyle,
            textAlign: 'center',
          },
        }
      },
      customCell: (record, rowIndex, columnConfig) => {
        const prev =
          typeof prevCell === 'function'
            ? (prevCell(record, rowIndex, columnConfig) as Record<string, unknown> | undefined)
            : ((prevCell as Record<string, unknown> | undefined) ?? {})
        const prevStyle =
          prev?.style && typeof prev.style === 'object' ? (prev.style as Record<string, unknown>) : {}
        return {
          ...prev,
          style: {
            ...prevStyle,
            textAlign: bodyAlign,
          },
        }
      },
    }
  }) as TableColumnsType
}

/**
 * 为列补充默认 width 与 ellipsis（不修改原对象引用外的共享状态）
 * @param columns 列配置
 * @param defaultEllipsis 是否默认 ellipsis
 * @param defaultWidth 无 width 时的默认列宽
 * @returns 新列数组
 */
export function applyTableColumnPresentation(
  columns: TableColumnsType,
  defaultEllipsis: boolean,
  defaultWidth: number = TAKT_TABLE_DEFAULT_COLUMN_WIDTH,
): TableColumnsType {
  if (!columns?.length) {
    return [];
  }
  return columns.map((column) => {
    const processedColumn = { ...column } as ColumnType<Record<string, unknown>>;
    const key = processedColumn.key != null ? String(processedColumn.key) : '';
    const className = processedColumn.className != null ? String(processedColumn.className) : '';
    const isActionColumn = key === 'action' || className.split(/\s+/).includes('takt-action-column');
    if (!processedColumn.width) {
      processedColumn.width = defaultWidth;
    }
    if (isActionColumn) {
      processedColumn.ellipsis = false;
    } else if (defaultEllipsis && processedColumn.ellipsis === undefined) {
      // showTitle:false：由 TaktSingleTable 统一用 title + 内层 class 控制，避免双层原生 tip
      processedColumn.ellipsis = { showTitle: false };
    } else if (processedColumn.ellipsis === true) {
      processedColumn.ellipsis = { showTitle: false };
    }
    return processedColumn;
  });
}

/**
 * 解析 Ant Design Table 的 scroll 配置（横向必须为数值总和以启用固定列宽 + 横向滚动条）
 * @param options.columns 最终展示列（已含 width）
 * @param options.scroll 页面传入的 scroll 覆盖项
 * @param options.includeRowSelection 是否包含行选择列宽
 * @param options.enableVerticalScroll 是否配置 scroll.y（为 true 时与数据行数无关，空表亦保持固定高度）
 * @param options.scrollLayout 布局场景（未传 verticalScrollHeight 时用于默认 scroll.y）
 * @param options.verticalScrollHeight 显式覆盖默认 scroll.y（优先于 scrollLayout）
 * @returns scroll 对象
 */
export function resolveTableScrollConfig(options: {
  columns: TableColumnsType;
  scroll?: TaktTableScrollConfig;
  includeRowSelection?: boolean;
  enableVerticalScroll?: boolean;
  scrollLayout?: TaktTableScrollLayout;
  verticalScrollHeight?: number | string;
}): TaktTableScrollConfig {
  const {
    columns,
    scroll,
    includeRowSelection = false,
    enableVerticalScroll = false,
    scrollLayout = 'page',
    verticalScrollHeight,
  } = options;
  const resolvedVerticalHeight = verticalScrollHeight ?? resolveDefaultTableScrollY(scrollLayout);
  const config: TaktTableScrollConfig = { ...scroll };
  // max-content 会按单元格内容撑开列宽，破坏列 width/ellipsis；与未传 x 一样按列宽总和锁定横滚
  if (config.x == null || config.x === true || config.x === 'max-content') {
    let totalWidth = sumTableColumnsPixelWidth(columns);
    if (includeRowSelection) {
      totalWidth += TAKT_TABLE_ROW_SELECTION_WIDTH;
    }
    config.x = totalWidth > 0 ? totalWidth : TAKT_TABLE_DEFAULT_COLUMN_WIDTH;
  }
  if (enableVerticalScroll) {
    // 企业级规范：scroll.y 表示布局高度，与 dataSource 行数无关；空数据亦须固定高度避免页面抖动
    // ❌ 勿再减横条：Ant scroll.y 已含体内横条；多减会错，少减（表体偏高）会导致命中区下偏
    if (config.y == null || config.y === '') {
      config.y = resolvedVerticalHeight;
    } else if (typeof config.y === 'string') {
      const trimmed = config.y.trim();
      if (/^\d+(\.\d+)?$/.test(trimmed)) {
        config.y = Number.parseInt(trimmed, 10);
      } else if (/^\d+(\.\d+)?px$/i.test(trimmed)) {
        config.y = Number.parseInt(trimmed, 10);
      }
    }
  }
  return config;
}
