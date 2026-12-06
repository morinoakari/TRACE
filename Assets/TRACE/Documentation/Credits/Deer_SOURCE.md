# 鹿モデルの出典と加工記録

確認日: 2026-12-06

## 採用する元データ
- Red Deer Stag / Mint
- https://mint.gg/free-3d-models/red-deer-stag
- 配布者が CC0 1.0 Universal と明記。生成モデルであり、実物のスキャンではない。
- https://creativecommons.org/publicdomain/zero/1.0/
- 配布GLBのSHA-256: d4132f2ebb3c75053ab4a18a0c90929921bbebb2baec0aa2d43a8ebb019881cb
- 元GLB: 2,386,608 bytes、14,240頂点（UV境界の重複を含む）、19,480三角形。
- DeerCC0.jsonには立体形状だけを変換して収録。元のテクスチャは使用しない。

## TRACEでの加工
- 頭・耳・枝角を一緒にわずかに回し、前脚の位置にも差をつける。
- 元モデルの表面と平面の交線を抽出し、つながった輪郭・断面線として使用。
- 三角形分割線の全表示は行わない。点線・濃さ25%の既存設定を維持する。
- 変換・線抽出はUnityエディター上で行う。実行中は生成済みのガイドメッシュを表示する。

## 実物写真の参照
- Bret Charman, Red Deer Rut in the New Forest (2021)
- https://www.bretcharmanphotography.com/blog/red-deer-rut-in-the-new-forest
- 歩行中の実物のシルエット、胸・首と細い下脚の対比、枝角の方向を目視で参照。
- 写真のデータはTRACEに収録・再配布しない。

解剖学的な教材や計測モデルではない。実物写真と比較した、立体ペン用の造形ガイド。
