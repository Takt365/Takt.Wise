// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/locales/routine/help-desk/mail-ticket
// 文件名称：en-US.ts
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
      confirm: "This will regenerate the passwords of all mailbox accounts according to the password policy and email a password update notice to each address (greeting with department, name and post; the mail contains only a one-time retrieval link, never the password). Accounts whose email fails to send keep their current password. Continue?",
      result: "Reset finished: {total} total, {success} succeeded, {fail} failed",
      failTitle: "The following accounts failed to reset",
      effectiveLabel: "New password effective time",
      effectivePlaceholder: "Select the effective time of the new password",
      effectiveHint: "The email will state that new passwords take effect and are updated in batches from this time (CST).",
      effectiveRequired: "Please select the effective time",
      effectivePast: "The effective time must be later than now",
    },
    form: {
      generate: "Generate",
      passwordNeedEmail: "Enter a valid email address first",
      policyHint: "Type one in, or click Generate to create one by the rules (can be refreshed repeatedly). Password strength rules: ",
      rule: {
        required: "Enter a password",
        length: "{min}-{max} characters long",
        fixedLength: "exactly {min} characters long",
        minLength: "at least {min} characters",
        maxLength: "at most {max} characters",
        maxRepeated: "no character repeated more than {n} times in a row (e.g. PPP is not allowed)",
        minDistinct: "at least {n} distinct characters",
        minLetters: "at least {n} letters",
        minDigits: "at least {n} digits",
        forbiddenChars: "must not contain {chars}",
        requiredChars: "must contain {chars}",
        allowedChars: "may only consist of {chars}",
        startsWith: "must start with {chars}",
        digit: "must contain a digit",
        lowercase: "must contain a lowercase letter",
        uppercase: "must contain an uppercase letter",
        special: "must contain a special character",
        categories: "at least {n} of uppercase, lowercase, digit and special character",
        maxSpecial: "at most {n} special characters",
        sequential: "no run of 3+ ascending or descending letters/digits (e.g. abc, CBA, 123, 321)",
        userName: "must not contain the user name (email account)",
        userId: "must not contain the user ID (email address)",
        dictionary: "must not contain common weak passwords or dictionary words (e.g. password, admin)",
      },
    },
    retrieve: {
      title: "Get your mailbox password",
      tip: "Enter the mailbox address whose password you want to show.",
      tipOnce: "You will see the password only once. Copy it before you leave.",
      emailLabel: "Email address",
      emailPlaceholder: "Enter email address",
      emailRequired: "Enter your email address",
      button: "Show password",
      success: "Password ready",
      passwordLabel: "New password",
      copy: "Copy",
      copyFailed: "Could not copy. Select the password and copy it manually.",
      onceWarning: "This is the only time the password is shown. Leaving or refreshing this page ends access—copy it now.",
      failed: "Could not get the password. Check the email and try again.",
      missingToken: "This link is invalid or incomplete. Open the full link from your email.",
      steps: {
        email: "Enter email",
        password: "Show password",
      },
    },
  },
};
