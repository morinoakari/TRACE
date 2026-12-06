# 素材・ライセンス台帳

GitHub保存先は `morinoakari/TRACE`（Public、2026-12-06に所有者が公開を許可）。公開範囲だけを素材の許諾根拠にしない。これは法的な権利保証ではなく、個別の出典・表示条件を管理する台帳。無料配布も再配布条件に従う。

| 対象 | 作者 / 条件 | 加工・保存・配布の扱い |
|---|---|---|
| TRACEコード、UI、筐体、キツネ、フクロウ | Daisy Singula / Ludo Unity Studio | 所有者がGitHubへの公開を許可。公開だけで全体をMITやCC0と見なさない。製品配布・独自部分の再利用条件は別途定める。第三者素材の個別ライセンスは引き続き適用 |
| 鹿、クジラ、トラ、ドラゴンの派生ガイド | Mint / Mint Modeler、CC0 1.0 | ポーズ・比率・翼調整、輪郭/断面抽出・整理。派生ガイドをGit保存可、BOOTH同梱可。元GLBは今回保存しない |
| クジャク | Pigcraft、CC BY 4.0 | 身体軽量化、尾の置換、自作の立体尾羽75枚、頭足調整、線化。著作者・出典・条件・変更表示を維持してGit保存/BOOTH同梱可 |
| 古城 | Uğur Yakışık、CC BY 4.0 | 中央塔X/Z約1.357倍・Y約1.38倍、線化。上と同じ表示条件で保存/配布可 |
| Noto Sans CJK JP | Adobe、SIL OFL 1.1 | 無改変フォント、著作権表示・全文ライセンス同梱。Git保存/製品同梱可。フォント単体の販売は不可 |
| TMP Essentials（Shaders/Resources等） | Unity Technologies、Unity Companion License | Unity依存プロジェクトとして必要部分を保存。ThirdParty/TextMeshPro-LICENSE.mdを保持。製品同梱も同条件 |
| Liberation Sans（TMP同梱フォント） | Google / Red Hat、SIL OFL 1.1 | 元の `Fonts/LiberationSans - OFL.txt` を保持。任意のEmojiOneサンプルは未使用のため除外 |
| VPM Resolver 0.1.29 | VRChat | 公式のソース管理手順が同梱を指定。復元補助として保存し、製品unitypackageには含めない |
| SDK Base/Worlds、その他UPM依存 | VRChat / Unity各条件 | 本体をGit保存しない。固定設定から公式配布を取得。BOOTH同梱しない |
| スチームパンクロボット | 原典の権利関係が未解決 | 元・派生ガイド・メッシュ・画像すべてGit/配布対象外。元のローカル環境で保管 |
| 盾と剣の騎士 / モーション | Mixamo/Paladin関連の再配布条件未解決 | 元・派生ガイド・メッシュ・画像すべてGit/配布対象外。元のローカル環境で保管 |
| 参考写真・元GLB・未改良20種・QVペン | 各権利者 | 今回の保存対象外。元GLB加工工程の完全復元は対象範囲外 |

## 出典と表示

作者・URL・加工内容の詳細は `Assets/TRACE/Documentation/素材と出典.md` と `Credits/` が正本。Notoは `Assets/TRACE/Fonts/LICENSE.txt` / `COPYRIGHT.txt` を参照。クジャク・古城は過去の公開ページ・原本メタデータ照合に加え、2026-12-06のSketchfab公開APIでも作者とCC BY 4.0を再確認。Mintの4種も同日公開ページのCC0表示を確認。原作者によるTRACEの推薦は意味しない。

- [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)
- [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)
- [VRChatのソース管理方針](https://vcc.docs.vrchat.com/vpm/source-control/)
- [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license)

## 容量とGit LFS

初期の最大資産はNotoフォント約16.5MB。全ファイルがGitHubの50MiB警告・100MiB禁止の閾値より小さいため、今回は通常Gitを使う。LFSや有料枠は導入しない。メッシュなどの大きな更新が蓄積したら履歴容量を計測して再検討する。

2026-12-06確認：[GitHubの大容量ファイル制限](https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-large-files-on-github)、[LFS容量・課金](https://docs.github.com/en/billing/concepts/product-billing/git-lfs)。LFSはFree/Proでstorage・bandwidth各10GiBを含むが、改版ファイルも容量を消費し、予算設定により追加課金が生じる。将来導入時にはその時点の料金と予算を確認する。
