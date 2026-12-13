// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/views/routine/help-desk/mail-ticket/retrieve/locales
// 文件名称：ja-JP.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码获取公开页·日语文案（禁止裸 @）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MailTicketRetrieveMessages } from './types'

/** ja-JP */
const jaJP: MailTicketRetrieveMessages = {
  title: '画面の案内に従って、メールパスワードを表示および保管してください。',
  tip: 'パスワードを表示したい本人のメールアドレスを入力してください。',
  tipOnce: 'ご注意：このパスワードリンクは既に使用済みです。パスワードを大切に保管してください。',
  emailPlaceholder: 'メールアドレスを入力',
  emailRequired: 'メールアドレスを入力してください',
  button: 'パスワードを表示',
  success: 'パスワードの準備ができました',
  passwordLabel: '新しいパスワード',
  onceWarning:
    'ご注意：本ページ表示時にパスワードは自動でクリップボードへコピーされ、ローカルファイルへの保存が必須です。保存成功後に本ページを閉じます。',
  copySuccess: 'パスワードをコピーしました。大切に保管してください！',
  copyFailed: '自動コピーに失敗しました。パスワード横のコピーボタンで手動コピーしてください。',
  saveFileSuccess: 'パスワードをローカルのテキストファイルに保存しました。',
  saveFileRequired: 'パスワードをローカルファイルに保存してください（必須）。保存成功後に本ページを閉じます。',
  closeFallback: 'パスワードをコピーしました。このタブを手動で閉じ、パスワードを大切に保管してください。',
  failed: 'パスワードを取得できませんでした。メールアドレスを確認して再試行してください。',
  missingToken: 'リンクが無効または不完全です。メール記載の完全なリンクを開いてください。',
  stepEmail: 'メール入力',
  stepPassword: 'パスワード表示',
  langEn: 'English',
  langZh: '中文',
  langJa: '日本語',
}

export default jaJP
