// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/locales/routine/help-desk/mail-ticket
// 文件名称：zh-CN.ts
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：routine/help-desk/mail-ticket 页面静态文案；引用键 routine.help-desk.mail-ticket.page.*
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

export default {
  page: {
    resetAll: {
      confirm: "将按密码规则自动更新数据表中所有邮件账号的密码，并按邮件地址发送「邮件密码更新通知」（称呼含部门、姓名、岗位；邮件只含一次性获取链接，不含密码）。邮件发送失败的账号密码保持不变。确认继续？",
      result: "重置完成：共 {total} 条，成功 {success} 条，失败 {fail} 条",
      failTitle: "以下账号重置失败",
      effectiveLabel: "新密码生效时间",
      effectivePlaceholder: "请选择新密码生效时间",
      effectiveHint: "邮件中将提示：新密码生效时间为该时间（CST）起分批更新。",
      effectiveRequired: "请选择新密码生效时间",
      effectivePast: "新密码生效时间必须晚于当前时间",
    },
    form: {
      generate: "生成密码",
      passwordNeedEmail: "请先输入正确的邮箱地址",
      policyHint: "可手工输入，或点击「生成密码」按规则生成（可反复刷新）。密码强度规则：",
      rule: {
        required: "请输入密码",
        length: "长度 {min}-{max} 位",
        fixedLength: "长度固定 {min} 位",
        minLength: "长度不少于 {min} 位",
        maxLength: "长度不超过 {max} 位",
        maxRepeated: "同一字符连续不超过 {n} 个（如不能出现 PPP）",
        minDistinct: "至少包含 {n} 个不同字符",
        minLetters: "至少包含 {n} 个字母",
        minDigits: "至少包含 {n} 个数字",
        forbiddenChars: "不得包含字符 {chars}",
        requiredChars: "必须包含字符 {chars}",
        allowedChars: "只能由字符 {chars} 组成",
        startsWith: "必须以 {chars} 开头",
        digit: "须包含数字",
        lowercase: "须包含小写字母",
        uppercase: "须包含大写字母",
        special: "须包含特殊字符",
        categories: "大写、小写、数字、特殊字符至少包含 {n} 类",
        maxSpecial: "特殊字符最多 {n} 个",
        sequential: "不得出现连续 3 位以上的顺序或倒序字母/数字（如 abc、CBA、123、321）",
        userName: "不得包含用户名（邮箱账号）",
        userId: "不得包含用户标识（邮箱地址）",
        dictionary: "不得包含常见弱口令或字典词（如 password、admin）",
      },
    },
    retrieve: {
      title: "获取邮件密码",
      tip: "请输入您本人要显示密码的邮件地址。",
      tipOnce: "密码只会显示一次，离开页面前请先复制保存。",
      emailLabel: "邮箱地址",
      emailPlaceholder: "请输入邮箱地址",
      emailRequired: "请填写邮箱地址",
      button: "显示密码",
      success: "密码已就绪",
      passwordLabel: "新密码",
      copy: "复制",
      copyFailed: "复制失败，请手动选中密码后复制。",
      onceWarning: "密码仅此一次可见。离开或刷新本页后无法再查看，请立即复制保存。",
      failed: "无法获取密码，请核对邮箱后重试。",
      missingToken: "链接无效或不完整，请打开邮件中的完整链接。",
      steps: {
        email: "输入邮箱",
        password: "显示密码",
      },
    },
  },
};
