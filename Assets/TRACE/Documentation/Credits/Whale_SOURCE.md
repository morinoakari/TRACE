# ザトウクジラの出典と加工記録

確認日：2026-12-06

## 採用する元データ
- Humpback Whale / Mint
- https://mint.gg/free-3d-models/humpback-whale
- 配布者がCC0 1.0 Universalと明記。加工・商用利用・再配布を許可。
- https://creativecommons.org/publicdomain/zero/1.0/
- 生成モデルであり、実物スキャンや科学計測データではない。
- 元GLB SHA-256：15371e6bf962790eb06713664655f40f49f628273e8f7a3aa93671193fa3b193
- 元GLB：1,388,156 bytes、11,840頂点（UV境界を含む）、19,634三角形。
- WhaleCC0.jsonに形状のみ変換。元テクスチャは使用しない。

## 参照資料
- NOAA PMEL, Humpback Whale
- https://www.pmel.noaa.gov/acoustics/whales/whale-biology-hump.html
- 幅広い頭、厚い胴体、長い胸びれ、後方の背びれ、尾びれの形状を参照。掲載図と尾びれ写真を目視確認。
- NOAA Fisheries, Humpback Whale
- https://www.fisheries.noaa.gov/species/humpback-whale
- 参照先の写真・図をTRACEへ同梱しない。

## 加工
- 体軸に沿った軽いひねりと、尾柄の反りを加える。
- 片側の胸びれを付け根からなめらかに持ち上げ、左右差を付ける。
- 胴体と胸びれの比率を参照資料に近づけるため、頭尾方向を12%伸ばしてから全体サイズをそろえる。
- 元の表面から輪郭・断面線を抽出。三角形分割線は全表示しない。
- 腹側のひだをなぞる補助線は、下側のメッシュ表面へ投影して作成。実個体のひだの本数を再現するものではない。
- 線抽出用の法線を平滑化して細かなノイズを抑え、難易度と6パーツに分ける。
- 共通表示は濃さ25%、点線、直径4mm。実行時は生成済みメッシュを使用。

立体ペン用の造形ガイドとして加工しており、解剖学的な教材ではない。
