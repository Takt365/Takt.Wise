// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/locales/routine/help-desk/mail-ticket
// 文件名称：zh-HK.ts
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
      confirm: "將按密碼規則自動更新資料表中所有郵件賬號的密碼，並按郵件地址發送「郵件密碼更新通知」（稱呼含部門、姓名、崗位；郵件只含一次性獲取連結，不含密碼）。郵件發送失敗的賬號密碼保持不變。確認繼續？",
      result: "重置完成：共 {total} 條，成功 {success} 條，失敗 {fail} 條",
      failTitle: "以下賬號重置失敗",
      effectiveLabel: "新密碼生效時間",
      effectivePlaceholder: "請選擇新密碼生效時間",
      effectiveHint: "郵件中將提示：新密碼生效時間為該時間（CST）起分批更新。",
      effectiveRequired: "請選擇新密碼生效時間",
      effectivePast: "新密碼生效時間必須晚於當前時間",
    },
    form: {
      generate: "生成密碼",
      passwordNeedEmail: "請先輸入正確的郵箱地址",
      policyHint: "可手動輸入，或點擊「生成密碼」按規則生成（可反覆刷新）。密碼強度規則：",
      rule: {
        required: "請輸入密碼",
        length: "長度 {min}-{max} 位",
        fixedLength: "長度固定 {min} 位",
        minLength: "長度不少於 {min} 位",
        maxLength: "長度不超過 {max} 位",
        maxRepeated: "同一字符連續不超過 {n} 個（如不能出現 PPP）",
        minDistinct: "至少包含 {n} 個不同字符",
        minLetters: "至少包含 {n} 個字母",
        minDigits: "至少包含 {n} 個數字",
        forbiddenChars: "不得包含字符 {chars}",
        requiredChars: "必須包含字符 {chars}",
        allowedChars: "只能由字符 {chars} 組成",
        startsWith: "必須以 {chars} 開頭",
        digit: "須包含數字",
        lowercase: "須包含小寫字母",
        uppercase: "須包含大寫字母",
        special: "須包含特殊字符",
        categories: "大寫、小寫、數字、特殊字符至少包含 {n} 類",
        maxSpecial: "特殊字符最多 {n} 個",
        sequential: "不得出現連續 3 位以上的順序或倒序字母/數字（如 abc、CBA、123、321）",
        userName: "不得包含用戶名（郵箱賬號）",
        userId: "不得包含用戶標識（郵箱地址）",
        dictionary: "不得包含常見弱口令或字典詞（如 password、admin）",
      },
    },
    retrieve: {
      title: "獲取郵件密碼",
      tip: "請輸入您本人要顯示密碼的郵件地址。",
      tipOnce: "密碼只會顯示一次，離開頁面前請先複製保存。",
      emailLabel: "郵箱地址",
      emailPlaceholder: "請輸入電郵地址",
      emailRequired: "請填寫郵箱地址",
      button: "顯示密碼",
      success: "密碼已就緒",
      passwordLabel: "新密碼",
      copy: "複製",
      copyFailed: "複製失敗，請手動選取密碼後複製。",
      onceWarning: "密碼僅此一次可見。離開或刷新本頁後無法再查看，請立即複製保存。",
      failed: "無法獲取密碼，請核對郵箱後重試。",
      missingToken: "連結無效或不完整，請打開郵件中的完整連結。",
      steps: {
        email: "輸入電郵",
        password: "顯示密碼",
      },
    },
  },
};
