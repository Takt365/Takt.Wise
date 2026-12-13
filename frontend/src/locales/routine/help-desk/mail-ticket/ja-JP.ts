// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/locales/routine/help-desk/mail-ticket
// 文件名称：ja-JP.ts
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
      confirm: "パスワードポリシーに従い、すべてのメールアカウントのパスワードを自動更新し、各メールアドレス宛に「メールパスワード更新通知」を送信します（宛名は部門・氏名・役職。メールにはワンタイム取得リンクのみを記載し、パスワードは含みません）。メール送信に失敗したアカウントのパスワードは変更されません。続行しますか？",
      result: "リセット完了：合計 {total} 件、成功 {success} 件、失敗 {fail} 件",
      failTitle: "次のアカウントのリセットに失敗しました",
      effectiveLabel: "新パスワード有効開始日時",
      effectivePlaceholder: "新パスワードの有効開始日時を選択してください",
      effectiveHint: "メールに「新パスワードはこの日時（CST）より順次更新されます」と記載されます。",
      effectiveRequired: "有効開始日時を選択してください",
      effectivePast: "有効開始日時は現在より後にしてください",
    },
    form: {
      generate: "パスワード生成",
      passwordNeedEmail: "先に正しいメールアドレスを入力してください",
      policyHint: "手入力するか「パスワード生成」でルールに従い生成できます（何度でも再生成可）。パスワード強度ルール：",
      rule: {
        required: "パスワードを入力してください",
        length: "長さ {min}〜{max} 文字",
        fixedLength: "長さは {min} 文字固定",
        minLength: "{min} 文字以上",
        maxLength: "{max} 文字以下",
        maxRepeated: "同じ文字の連続は {n} 個まで（例：PPP は不可）",
        minDistinct: "異なる文字を {n} 種類以上",
        minLetters: "英字を {n} 文字以上",
        minDigits: "数字を {n} 文字以上",
        forbiddenChars: "{chars} は使用不可",
        requiredChars: "{chars} を含むこと",
        allowedChars: "{chars} のみ使用可",
        startsWith: "{chars} で始めること",
        digit: "数字を含むこと",
        lowercase: "小文字を含むこと",
        uppercase: "大文字を含むこと",
        special: "特殊文字を含むこと",
        categories: "大文字・小文字・数字・特殊文字のうち {n} 種類以上",
        maxSpecial: "特殊文字は最大 {n} 個",
        sequential: "3 文字以上の昇順・降順の英数字は不可（例：abc、CBA、123、321）",
        userName: "ユーザー名（メールアカウント）を含まないこと",
        userId: "ユーザー ID（メールアドレス）を含まないこと",
        dictionary: "よくある弱いパスワードや辞書語（password、admin など）を含まないこと",
      },
    },
    retrieve: {
      title: "メールパスワードの取得",
      tip: "パスワードを表示したい本人のメールアドレスを入力してください。",
      tipOnce: "パスワードは一度しか表示されません。ページを離れる前にコピーしてください。",
      emailLabel: "メールアドレス",
      emailPlaceholder: "メールアドレスを入力",
      emailRequired: "メールアドレスを入力してください",
      button: "パスワードを表示",
      success: "パスワードの準備ができました",
      passwordLabel: "新しいパスワード",
      copy: "コピー",
      copyFailed: "コピーできませんでした。パスワードを選択して手動でコピーしてください。",
      onceWarning: "このパスワードは今回のみ表示されます。ページを離れるか再読み込みすると再表示できません。今すぐコピーしてください。",
      failed: "パスワードを取得できませんでした。メールアドレスを確認して再試行してください。",
      missingToken: "リンクが無効または不完全です。メール記載の完全なリンクを開いてください。",
      steps: {
        email: "メール入力",
        password: "パスワード表示",
      },
    },
  },
};
