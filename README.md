# Unity-CoreCI-Starter

<!-- CI ステータスバッジ差し込み枠（Stage 3: Issue #11, #12 完了後に有効化）
[![EditMode Tests](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/actions/workflows/unity-tests.yml/badge.svg)](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/actions/workflows/unity-tests.yml)
[![Build Verification](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/actions/workflows/unity-build.yml/badge.svg)](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/actions/workflows/unity-build.yml)
-->

> **CI Status**: Stage 3（[#11](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/11)・[#12](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/12)）完了時に GitHub Actions ステータスバッジを配置予定

---

## プロジェクト概要

Unity（C#）によるゲームクライアント開発の基礎体力と実務品質を体系的に検証・実践するためのポートフォリオリポジトリです。
全 3 Stage・12 課題（GitHub Issues 管理）を通じ、以下の 3 つの柱をテスト駆動・検証ベースで自力実装します。

1. **GC・メモリ最適化 & ライフサイクル管理（Stage 1）**
   オブジェクトプールによるアロケーション削減、毎フレームGCの排除、`OnEnable`/`OnDisable` のイベント購読管理、フレームレート非依存な更新分離、Null安全設計、非同期処理のキャンセル安全性を検証します。
2. **疎結合・テスト容易な設計（Stage 2）**
   ScriptableObject によるデータ分離、C# イベントによる UI / ロジック分離、インターフェースによる依存性逆転（DI / 差し替え可能性）、State Pattern による状態管理を実践します。
3. **Unity Test Framework × GitHub Actions による CI 基盤（Stage 3）**
   Assembly Definition で責務と参照方向を厳密に分離し、GameCI を用いた EditMode 自動テスト実行およびコマンドライン自動ビルド検証パイプラインを構築します。

> 運用方針・自力実装ルール・ブランチ戦略については [`REVIEW_RULES.md`](./REVIEW_RULES.md) を参照してください。

---

## 開発環境

| 項目 | バージョン / 採用技術 |
| :--- | :--- |
| **Unity** | Unity 6.7 LTS (`6000.7.0f1`) |
| **Render Pipeline** | Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.7.0`) |
| **言語** | C# |
| **入力システム** | Input System (`com.unity.inputsystem` `6.7.0`) |
| **テスト基盤** | Unity Test Framework (`com.unity.test-framework` `1.9.0` / NUnit) |
| **CI/CD** | GitHub Actions × GameCI（Stage 3 にて構築予定） |

---

## フォルダ構成

```text
Unity-CoreCI-Starter/
├── .github/
│   └── workflows/                              # [Stage 3] GitHub Actions ワークフロー定義（構築予定）
├── Assets/
│   ├── CoreCIStarter/
│   │   ├── Runtime/                            # プロダクト実装コード
│   │   │   ├── CoreCIStarter.Runtime.asmdef
│   │   │   └── AssemblyInfo.cs                 # Test Assembly 向け InternalsVisibleTo 定義
│   │   ├── Editor/                             # Editor 拡張・CLI ビルドスクリプト等（Editor 専用）
│   │   │   └── CoreCIStarter.Editor.asmdef
│   │   └── Tests/
│   │       ├── EditMode/                       # EditMode テスト（Editor 専用）
│   │       │   ├── CoreCIStarter.Tests.EditMode.asmdef
│   │       │   └── SanityCheckTests.cs         # Test Runner 疎通確認用ダミーテスト
│   │       └── PlayMode/                       # PlayMode テスト
│   │           └── CoreCIStarter.Tests.PlayMode.asmdef
│   ├── Scenes/                                 # 検証用シーン
│   └── Settings/                               # URP 設定アセット
├── Packages/
│   ├── manifest.json                           # パッケージ依存定義
│   └── packages-lock.json                      # 解決済みパッケージロック
├── ProjectSettings/                            # Unity プロジェクト設定
├── REVIEW_RULES.md                             # 開発・レビュー・Git 運用ルール
└── README.md
```

### Assembly Definition 参照構成

| Assembly | 対象プラットフォーム | 参照先 | 役割 |
| :--- | :--- | :--- | :--- |
| `CoreCIStarter.Runtime` | All | — | 課題の実行時ロジック本体 |
| `CoreCIStarter.Editor` | Editor のみ | `CoreCIStarter.Runtime` | Editor 拡張・コマンドラインビルド処理 |
| `CoreCIStarter.Tests.EditMode` | Editor のみ（`UNITY_INCLUDE_TESTS`） | `CoreCIStarter.Runtime`, TestRunner, NUnit | 高速なロジック単体テスト（CI 実行対象） |
| `CoreCIStarter.Tests.PlayMode` | All（`UNITY_INCLUDE_TESTS`） | `CoreCIStarter.Runtime`, TestRunner, NUnit | Unity ライフサイクルを伴う結合テスト |

---

## 学習ロードマップ & 進捗チェックリスト（全 12 課題）

各課題は 1 Issue = 1 ブランチ（`feature/issue-<番号>-<内容>`）で実装し、`--no-ff` マージと `Closes #<番号>` で完了管理します。

### Stage 1: パフォーマンス最適化・バグ防止・ライフサイクル管理

- [ ] [#1](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/1) `[Stage1]` オブジェクトプールによるGCアロケーション削減（`stage1-perf`）
- [ ] [#2](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/2) `[Stage1]` OnEnable / OnDisable のイベント購読解除漏れとメモリリーク防止（`stage1-bug`）
- [ ] [#3](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/3) `[Stage1]` Update と FixedUpdate の責務分離（フレームレート非依存）（`stage1-bug`）
- [ ] [#4](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/4) `[Stage1]` 文字列連結・LINQ・Find系による毎フレームGCの排除（`stage1-perf`）
- [ ] [#5](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/5) `[Stage1]` Null安全設計（NullReferenceException の構造的防止）（`stage1-bug`）
- [ ] [#6](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/6) `[Stage1]` 非同期処理（Coroutine / async）のキャンセル漏れ防止（`stage1-bug`）

### Stage 2: 疎結合・テスト容易な設計

- [ ] [#7](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/7) `[Stage2]` ScriptableObject によるパラメータのデータ分離（`stage2-design`）
- [ ] [#8](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/8) `[Stage2]` イベント駆動（C# event / Observer）によるUIとロジックの疎結合化（`stage2-design`）
- [ ] [#9](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/9) `[Stage2]` インターフェースによる依存性の逆転（差し替え可能な設計）（`stage2-design`）
- [ ] [#10](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/10) `[Stage2]` ステートマシン（State Pattern）の最小実装（`stage2-design`）

### Stage 3: 自動テスト・CI/CD 基盤

- [ ] [#11](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/11) `[Stage3]` GitHub Actions（GameCI）による EditMode 自動テスト実行（`stage3-ci`）
- [ ] [#12](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/12) `[Stage3]` コマンドラインビルド＆CIでの自動ビルド検証（`stage3-ci`）

---

## CI/CD 構成（Stage 3 構築予定）

### ステータスバッジ差し込み枠

| ワークフロー | 対象 Issue | ステータス（Stage 3 完了後に実バッジへ差し替え） |
| :--- | :--- | :--- |
| **EditMode Tests** | [#11](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/11) | `<!-- TODO: GitHub Actions EditMode Test Badge -->`（未構築） |
| **Automated Build** | [#12](https://github.com/TsukasaUrakawa/Unity-CoreCI-Starter/issues/12) | `<!-- TODO: GitHub Actions Build Badge -->`（未構築） |

### パイプライン構成図

```mermaid
flowchart LR
    Dev["Feature Branch (feature/issue-XX-*)"] -->|Push / PR| Trigger["GitHub Actions Trigger"]
    Trigger --> TestJob["GameCI: EditMode Tests (#11)"]
    TestJob -->|Pass| BuildJob["GameCI: Automated Build (#12)"]
    TestJob -->|Fail| Report["PR Check Failed"]
    BuildJob -->|Pass| Merge["Merge to main (--no-ff / Closes #XX)"]
    BuildJob -->|Fail| Report
```
