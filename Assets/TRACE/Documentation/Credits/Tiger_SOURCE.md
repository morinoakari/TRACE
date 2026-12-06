# TRACE Tiger source

元モデル: Mint / Siberian Tiger
https://mint.gg/free-3d-models/siberian-tiger

ライセンス: CC0 1.0 Universal。配布ページで加工・再配布可の明記を確認。
https://creativecommons.org/publicdomain/zero/1.0/

取得日: 2026-12-06
GLB SHA-256: 4dfcd6fb84a9368d5dee1c047f09c6eab86ecc3f1213427fd77c4e29d6eb6a94
元データ: 12,081頂点、19,400三角形。Mint Modeler生成モデルであり、実物スキャンではありません。

参考資料: San Diego Zoo Wildlife Alliance / Tiger
https://animals.sandiegozoo.org/animals/tiger
肩・前足・頭部の形、体と尾の比率を照合。参考写真は同梱していません。

加工: 元の閉じた立体表面を維持し、足首の小さな突起を平滑化。頭部を下げて23度振り、左右の前脚と後脚をずらした忍び寄る姿勢。胴の縦横比と、尾の長さ・太さ・曲がりを調整。
ガイド: 加工後のメッシュから輪郭・縦断面・横断面を抽出。三角ポリゴンの対角線は表示しません。EASY/NORMAL/HARD、6パーツに分割。
実行時は生成済みの線メッシュのみを表示し、解析はUnityエディター内で行います。

TigerCC0.json: GLBの頂点と三角形を座標変換した入力データ。
TigerSurface.asset / TigerSource.prefab: ポーズを加工した立体。
TraceTigerSurface.cs: ポーズ調整と線抽出を再現するエディターコード。
