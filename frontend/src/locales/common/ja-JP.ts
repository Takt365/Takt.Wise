// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/locales/common
// 文件名称：ja-JP.ts
// 创建时间：2026-06-16
// 创建人：Takt365(Cursor AI)
// 功能描述：common 页面静态文案；引用键 common.page.*
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

export default {
  page: {
    app: {
      title: "TaktWise",
      name: "TaktWise",
      productcode: "mes-local-ent",
      slogan: "お客様のテンポに、ラインを合わせる。",//"タクト駆動のスマート製造",
      tagline: "タクトを計算 · バランスを調整 · ラインを安定",//"実用 · シンプル · 柔軟",
    },
    api: {
      connect: {
        fail: "サーバーに接続できません",
        description: "ネットワークを確認して再試行してください。解決しない場合は管理者にお問い合わせください。",
      },
    },
    signalr: {
      connect: {
        fail: "リアルタイム接続に失敗しました",
      },
      online: {
        notify: "リアルタイム接続が復旧しました",
      },
      new: {
        message: "新着メッセージ",
      },
    },
    theme: {
      switch: {
        label: "テーマを切り替え",
        to: {
          light: "ライトモードに切り替え",
          dark: "ダークモードに切り替え",
        },
      },
      light: "ライト",
      dark: "ダーク",
      system: "システムに従う",
    },
    locale: {
      switch: "言語を切り替え",
    },
    tenant: {
      switch: "テナントを切り替え",
    },
    company: {
      switch: "会社を切り替え",
    },
    color: {
      title: "テーマカラー",
      switch: "テーマカラーを切り替え",
      custom: "カスタム",
      mars: {
        green: "マースグリーン",
      },
      tiffany: {
        blue: "ティファニーブルー",
      },
      chinese: {
        red: "チャイニーズレッド",
      },
      titian: {
        red: "ティツィアンレッド",
      },
      burgundy: {
        red: "バーガンディ",
      },
      bordeaux: {
        red: "ボルドー",
      },
      klein: {
        blue: "クラインズブルー",
      },
      vandyke: {
        brown: "ヴァン・ダイクブラウン",
      },
      prussian: {
        blue: "プルシアンブルー",
      },
      sennelier: {
        yellow: "サネリエール黄",
      },
      memorial: {
        gray: "メモリアルグレー",
      },
    },
    layout: {
      switch: "ログインレイアウトを切り替え",
      position: {
        left: "左寄せ",
        center: "中央",
        right: "右寄せ",
      },
    },
    entity: {
      culturelist: "言語リスト",
      menulist: "メニュー",
      tenantlist: "テナントリスト",
    },
    button: {
      ok: "OK",
      cancel: "キャンセル",
      logout: "ログアウト",
      profile: "プロフィール",
      checkall: "すべて選択",
    },
    icon: {
      picker: {
        title: "アイコン選択",
        placeholder: "アイコンを選択",
        search: "アイコン名で検索（例 grid、user）",
        selecmed: "選択中：",
        clear: "クリア",
        empty: "一致するアイコンがありません",
        total: "全 {total} 件",
        variant: {
          line: "ライン",
          fill: "フィル",
          all: "すべて",
        },
      },
    },
    form: {
      numberingRule: "採番ルール",
      numberingCodePreview: "採番ルール選択後に自動生成",
      numberingRuleRequired: "採番ルールを選択してください",
      periodRange: "期間",
      periodRangeMaxMonths: "照会期間は {max} か月以内にしてください",
    },
  },
};
