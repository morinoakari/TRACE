# 変更履歴

## 2026-12-06 — 閲覧共有のためPublicへ変更

- 所有者がルド・ミュルトー等への共有のためGitHub公開を明示許可。Publicへ変更し、一般閲覧者への編集権限は追加しない。
- 現行の公開範囲・Clone手順・作業ルール・権利表示を更新。過去のPrivate検証記録は当時の事実として保持。
- 実装、承認済み資産、Unity/SDK、BOOTH/VRChatの公開状態は変更しない。

## 2026-12-06 — Private GitHub保存・復元検証完了

- mainをPrivateのmorinoakari/TRACEへPush。GitHubから新しい別フォルダーへCloneしてSDK3.10.3を公式配布から復元。
- Unity2022.3.22f1のC#/Udon、Prefab/Scene、8種カタログ、日本語、Guide Creator検査PASS。依存バージョン変更・GUID参照切れゼロ、保護118ファイル一致。
- 元開発の32保護ファイルとバックアップは維持。実VRChat/多人数/VRペン/Questは未検証。
- preview-20261206-githubで初期保存の区切りを記録。機能追加・承認済み造形の変更はなし。

## 2026-12-06 — GitHub側の受け皿作成

- ブラウザーで所有者morinoakari・名前の利用可否・Private設定を確認してTRACEを新規作成。originを登録。
- GitHub CLIの認証待ち。まだPushしておらず、GitHubからのClone検証も未実施。

## 2026-12-06 — Git管理用基準の準備（未公開）

- 共有用8種プレビューから独立Unityプロジェクトを分離。
- 元ガイド、Prefab/Scene、GUIDを維持。別製品の名前と古いXR設定参照だけを独立ProjectSettingsで整理。
- Unity 2022.3.22f1 / SDK Base・Worlds 3.10.3を固定。SDK除外、公式配布からのハッシュ照合付き復元、VPM Resolver 0.1.29を追加。
- 日本語フォント・出典・ライセンス、開発文書、Git除外設定、資産監査とEditor検証の入口を整備。
- 過去のImport/ClientSim159項目PASSを保存。今回のClone・実VRChatは別途記録する。
- 独立コピーの公式SDK復元、Unity/Udonコンパイル、8種参照・日本語文字・Guide Creator検査PASS。元開発の承認済み32ファイルは不変。GitHub接続は認証待ち。
- 初回コミットをローカルGit bundleから別Cloneし、資産ハッシュ、公式SDK再取得、Unity/Udon・参照・フォント・Creatorの検査にPASS。GitHubからのCloneは未実施。

## 2026-12-06 — 元開発の到達点

10題材の形状をユーザーが承認。曲面抽出・曲線平滑化を改善。許諾未解決の2題材を外した8種プレビューを別UnityへImportして検証。これは本リポジトリ作成前の作業であり、当時の逐次コミット履歴は存在しない。
