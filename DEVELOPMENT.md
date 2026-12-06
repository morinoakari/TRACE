# 開発状態・再開手順

基準日：2026-12-06。今回の作業はGit管理基盤の分離・復元であり、ガイド追加や承認済み造形の修正は行わない。

## 完成済みと収録範囲

基本システム、日本語操作パネル、サムネイル選択、難易度、パーツ表示、変形・色・透明度・線幅・実線/点線、表示切替、ランダム、リセット、位置/操作ロック、同期コード、Guide Creatorの曲面抽出・平滑化を実装済み。同期コードの存在とVRChat実通信の動作確認は別。

| 元ID | 承認済み題材 | このリポジトリ |
|---|---|---|
| 00–05 | キツネ、フクロウ、鹿、クジラ、トラ、クジャク | 収録 |
| 06 | 中央塔を拡大した古城 | 収録 |
| 18 | 翼を拡大したドラゴン | 収録 |
| 12 / 24 | スチームパンクロボット / 盾と剣の騎士 | 許諾未解決、元・派生・画像を除外 |

元の開発環境では10種類承認済み。残る20種類は品質改善待ちで、この8種類構成には入れない。GuideDataと焼き込みメッシュ・サムネイルのGUIDは共有版を維持。元GLBや個別のモデル加工工程は含まないため、原モデルから完全再生成する履歴まで復元できるわけではない。

## 確認済みの過去結果

別Unityプロジェクトへ共有用unitypackageをImportし、C#/Udonコンパイル、Prefab/Scene、フォントとシェーダー参照、曲面抽出・平滑化を確認。ClientSim159項目PASS。証跡の要約：`Verification/share-preview-20261206.json`。これは**今回のGitHub Clone検証結果ではない**。

## 今回のGit管理・復元検証

独立プロジェクトで公式ZIPからSDK 3.10.3をハッシュ照合して復元し、Unity 2022.3.22f1 batchmodeでC#/Udonコンパイル、8種カタログ、Prefab/SceneのMissing Scriptゼロ、日本語グリフ、マテリアル、Guide Creatorの球体抽出・平滑化にPASS。`Verification/editor-preflight-20261206.json` に記録。これは独立コピーの事前検証で、GitHub Cloneではない。

GitHub：[morinoakari/TRACE](https://github.com/morinoakari/TRACE)、**Public**。2026-12-06、ルド・ミュルトー等へURLで共有するため、所有者がPrivateからの変更を明示的に許可。誰でも閲覧・コピー可能で、検索等から見つかる可能性もある。第三者の編集権限は追加しない。初回コミットは `d65a828ac98b9b25fb29dbcaea0ae95ae6e74e69`。mainにPush済み。

GitHub上の `d9af784abdbb86fde2efb8e7df876d517e7e19ef` を新しい別フォルダーへHTTPS Cloneし、SDKを公式配布から新規取得。Unity 2022.3.22f1でC#/Udon、Prefab/SceneのMissing Scriptゼロ、8種のガイドとサムネイル、日本語グリフ、マテリアル、Guide Creatorの曲面抽出・平滑化にPASS。全依存バージョン維持、GUID参照切れゼロ、118ファイルの保護ハッシュ一致、検証後のGit差分なし。証跡：`Verification/github-clone-20261206.json`。

その後の完了コミットは文書と検証記録のみの変更で、検査済みの実装・資産は同一。初期保存の区切りは `preview-20261206-github` タグ。完成品・実VRChat検証済みを意味しない。

それ以前にローカルGit bundleからのCloneもPASS（`Verification/local-bundle-clone-20261206.json`）。今回のGitHub Clone検証とは別記録。過去のClientSim159項目は今回再実行していない。VPM Resolverの対話的自動復元は未検証で、検証した復元方法はREADMEのPowerShell手順。

通常のローカルパスCloneは実行環境のMSYS補助プロセス制限で失敗したが、GitHubのHTTPS Cloneは成功した。認証は公式GitHub CLIの正規ログインを利用。ブラウザー単独のログインではGit認証にならず、アプリ内ブラウザーで承認ボタンが無効だったため、ユーザーが普段のChromeで承認して完了した。認証情報はリポジトリ外に置き、コミット・共有しない。

元プロジェクトの承認済み32ファイルのハッシュ不変、開発用チェックポイントと共有ZIPの現存、除外2題材のガイド/メッシュ/サムネイルGUID不在を確認。独立版の118ファイルは共有基準と一致。機密パターン・端末固有パス・メタ/GUIDも機械検査済み（未知の機密を完全検出する保証ではない）。

Unity/TMPはシーン読込・文字検査で `Generated/Japanese.asset` の動的文字キャッシュを書き換えることがある。今回の検証後は既存共有版のバイト列へ戻した。次回差分が出たら文字キャッシュかを確認し、人が行ったフォント編集を無断で戻さない。造形の変更と混同しない。

## 未検証・既知の制約

- 実VRChat複数人通信、途中参加・退出、所有権競合、VRヘッドセット、QVペン等で実際になぞる操作、Quest対応は未検証。
- 有機的な曲面の抽出線には揺れや不要線が残る。平滑化と手動編集で調整する。承認済みガイドへの一括平滑化は禁止。
- 原素材を含む開発用チェックポイントはローカル保管。GitHubへ移さない。ロボット/騎士は許諾確認まで再登録しない。

## 新規セッションからの再開

1. `README.md` と本書、`AGENTS.md`、必要な素材条件を読む。
2. `git status --short` / `git log -5 --oneline` を確認し、未完了の変更を上書きしない。
3. READMEの手順で別Checkoutを復元。Unity/SDKの固定値を確認する。
4. `Tools/audit_repository.py` で保護資産・メタ・混入・機密パターンを検査する（Python 3、標準ライブラリのみ）。
5. 必要に応じてUnity batchmodeで `-executeMethod TraceRepositoryVerify.Run` を実行。結果は無視対象の `Verification/local/` に出る。Unity実機テストを別途計画する。
6. 今回の基盤作業後の候補は、実VRChatで8種プレビューを検証、未改良題材をモデルレビューから順次改善、許諾の確認。優先順位はユーザーと決める。
7. 作業ブランチで小さくコミット。中断時は未完成・検証・再開手順を本書へ更新。配布区切りは `preview-…` タグ等で安定完成版と区別する。

役割：Ludoが企画・仕様設計・レビュー、Ludo Unity Studioが実装・検証、GitHubが開発履歴、BOOTH/itch.ioが作品の公開先。
