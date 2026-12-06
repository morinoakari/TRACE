# TRACE — 空間を、キャンバスに。

VRChatの立体ペンで、空間の線ガイドをなぞって作品を描くための独立Prefab。ガイドを消しても、ペンで描いた作品は残ります。QVペンを含むペン本体は同梱しません。

Produced by Daisy Singula / Ludo Playworks。企画・レビュー：Ludo、実装・検証：Ludo Unity Studio。

開発リポジトリ：[morinoakari/TRACE](https://github.com/morinoakari/TRACE) — **Public**（2026-12-06、所有者の指示により公開）。誰でも閲覧・Cloneできますが、一般閲覧者にこのリポジトリへの編集・Push権限はありません。承認済み8種の保存基準であり、実VRChat検証済みの正式配布版ではありません。

## 現在の範囲

2026-12-06の共有用プレビューを基準とした8種類の開発用プロジェクトです。開発本体の承認済み10種類のうち、許諾未解決のロボット・騎士は元データ・派生物とも含みません。残り20種類の旧試作、他作品、元モデル、開発用全体バックアップも対象外です。30種類完成版や、元開発環境全体の複製ではありません。

## 固定環境

| 項目 | バージョン |
|---|---|
| Unity / Built-in Render Pipeline | 2022.3.22f1 / Windows PC |
| VRChat SDK Base / Worlds | ともに3.10.3 |
| UdonSharp / ClientSim | Worlds 3.10.3同梱版 |
| TextMesh Pro | 3.0.6 |
| VPM Resolver | 0.1.29（独立復元用） |

Unity側の間接依存は `Packages/packages-lock.json`、VPM依存は `Packages/vpm-manifest.json` で固定。SDK本体はGitへ保存しません。復元にはインターネット、同じUnity Editor、Unityの有効な利用環境が必要です。

## Clone後の復元

1. `git clone https://github.com/morinoakari/TRACE.git C:/Projects/TRACE` など短いパスへCloneします。Publicのため読み取り用の認証は不要です。変更を元リポジトリへPushするには所有者からの権限と正規Git認証が必要です。認証ファイル・トークンをプロジェクトにコピーしないでください。
2. Unityを開く前に、Windows PowerShellで `./Tools/Restore-Dependencies.ps1` を実行します。公式配布元からSDK 3.10.3を取得し、SHA-256を照合します。異なる既存バージョンは上書きせず停止します。
3. Unity Hubにこのフォルダを追加し、**2022.3.22f1**で開きます。Package Managerによる依存取得・コンパイルが完了するまで待ちます。Upgradeは選びません。
4. `Assets/TRACE/Generated/TraceStudio.unity` を開き、Play Mode / ClientSimで確認します。Prefabは同じフォルダの `TRACE.prefab` です。
5. ガイドの追加は `Assets/TRACE/Documentation/独自ガイドの追加方法.md` を参照します。承認済みデータの再生成は行いません。

VCCへ既存プロジェクトとして追加し、固定されたVPM依存を復元する方法も利用できます。VPM Resolverも同梱しています。自動復元と明示的なPowerShell復元の検証範囲は `DEVELOPMENT.md` を確認してください。

## 資料の入口

- `DESIGN.md`：体験・造形・設計方針
- `DEVELOPMENT.md`：状態、検証、次回再開
- `CHANGELOG.md`：変更履歴
- `ASSET_LICENSES.md`：素材の条件と除外理由
- `AGENTS.md`：AI制作支援の作業ルール

`main`は確認済みの基準、変更は `feature/…` / `fix/…` などの作業ブランチで行います。GitHub公開は承認済み。BOOTH公開・VRChatアップロードや新たな編集者の追加には別途いぬやまの指示が必要です。素材ごとの条件はASSET_LICENSES.mdを確認してください。
