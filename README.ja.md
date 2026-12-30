# ヘルマム

[한국어](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [简体中文](README.zh-CN.md)

母の監視を逃れ、初めて塾を抜け出したドユン。街と学校でそれぞれ5本の鍵を集め、母の視界から逃れる一人称視点の心理ホラーゲームです。

[Windows版をダウンロード](https://github.com/breadhun0814/helmom/releases/latest/download/Helmom-Windows.zip) · [キャラクター生成用プロンプト（韓国語）](PROMPT.md)

## 言語設定

**設定** または **Esc** から字幕と音声を個別に選べます。メニュー・目標・字幕はすぐに、音声は次の台詞から切り替わります。両方の設定が保存されます。物語と位置通知の計129件のうち、英語79件、日本語74件、中国語63件を収録。未収録の台詞と街の看板は韓国語です。

## ゲーム画面

![塾の前](images/academy.jpg)

| 街 | 学校 |
| --- | --- |
| ![美術館の鍵](images/gallery-key.jpg) | ![理科室の鍵](images/science-key.jpg) |
| ![道路を跳び越える母](images/city-jump.jpg) | ![上空の監視](images/school-watch.jpg) |
| ![巨大化した母](images/giants.jpg) | ![ロッカーの中](images/locker.jpg) |

## 2.2 · 監視

母からの電話は4.2秒以内に **V** で消音してください。着信音で居場所が知られることがあります。学校では鍵を集めると教室から生徒が消え、照明が変わります。上空から15秒ごとに位置が送られる前に、ロッカーや掃除用具入れに隠れましょう。

タイトル右下の **章・操作・記録** では本編のセーブを保ったまま街と学校の追跡を練習できます。難易度、演出の強さ、キー割り当ての変更や記録の確認もできます。

## 始め方

ZIPをすべて展開し、Helmomフォルダーの **Sightline.exe** を起動します。Sightline_Dataは同じ場所に置いてください。「続きから」でセーブを読み込みます。**ニューゲームを選ぶと以前の進行状況は消去されます。**

学校で進路シートを受け取るところから始まります。塾では先生がチョークを置いたら振り向く前にCtrlで座りましょう。後ろの扉から受付を通り、出口でEを押します。

- `미술관 앞에서 1차 추격 체험.cmd` は美術館前から開始します。
- `학교 추격전 처음부터.cmd` は本編とは別の練習です。Escで4階の教室から鍵0本で始めます。
- `학교부터.cmd` は学校のセーブを読み込みます。結末から再開する場合もあります。

## 基本操作

| キー | 操作 |
| --- | --- |
| WASD / マウス | 移動・視点 |
| Shift / Space | 走る・ジャンプ |
| Ctrl | 塾で座る・立つ |
| E | 調べる・隠れる・拾う |
| J / I | 手帳・バッグ |
| 1–9 / ホイール | 道具選択 |
| F | 道具使用 |
| 7 → F | 缶を投げる |
| 9 → F | 煙幕で4秒間音と追跡を遮断 |
| V | 着信消音・写真を閉じる |
| Tab | 携帯を見る |
| Esc | 設定・保存・読込・再開 |
| Esc → Home | 練習終了 |

街では秒速6m、学校では秒速6.5mで20秒間走れます。歩くと5秒で全回復し、25%で再び走れます。街ではウナ食堂へ戻り、学校では5本の鍵で1階の職員室を開けてください。

## 韓国語音声

母、担任、塾の先生、受付、食堂の店主、警察官、校内放送、美術館スタッフには役別の合成音声を使用し、他の役は既存音声を維持しています。街では位置送信時のメッセージに合わせて母の声が流れます。

## セダンのプレビュー

Sedan.cmdでは左ドラッグか矢印キーで視点移動、ホイールで拡大縮小、Eで運転席の開閉、Tで昼夕の切り替え、Spaceで自動回転、Rで視点初期化、Escでタイトルへ戻ります。

## Unityプロジェクト

Unity 6000.0.58f2で開き、`Assets/Scenes/Chapter2.unity` を実行します。Windows版は「헬맘」メニューからビルドできます。翻訳ファイルは `Assets/StreamingAssets/Languages.tsv` です。

## モデルと素材

以下の[CC0](https://creativecommons.org/publicdomain/zero/1.0/)素材は追加モデルと表面素材のみです。キャラクターと音声は含みません。セダンは変換後、運転席ドアを分離し、内装を仕上げました。

- [wooden-dining-chair](https://mint.gg/free-3d-models/wooden-dining-chair)
- [oak-dining-table](https://mint.gg/free-3d-models/oak-dining-table)
- [desk-lamp](https://mint.gg/free-3d-models/desk-lamp)
- [school-backpack](https://mint.gg/free-3d-models/school-backpack)
- [wall-air-conditioner](https://mint.gg/free-3d-models/wall-air-conditioner)
- [kitchen-gas-stove](https://mint.gg/free-3d-models/kitchen-gas-stove)
- [laminate_floor_03](https://polyhaven.com/a/laminate_floor_03)
- [beige_wall_001](https://polyhaven.com/a/beige_wall_001)
- [oak_veneer_02](https://polyhaven.com/a/oak_veneer_02)
- [white_maple_veneer](https://polyhaven.com/a/white_maple_veneer)
- [rough_linen](https://polyhaven.com/a/rough_linen)
- [desk-globe](https://mint.gg/free-3d-models/desk-globe)
- [stack-of-books](https://mint.gg/free-3d-models/stack-of-books)
- [desktop-computer-monitor](https://mint.gg/free-3d-models/desktop-computer-monitor)
- [open-laptop-computer](https://mint.gg/free-3d-models/open-laptop-computer)
- [window-curtains](https://mint.gg/free-3d-models/window-curtains)
- [apartment-tower-block](https://mint.gg/free-3d-models/apartment-tower-block)
- [modern-apartment-building](https://mint.gg/free-3d-models/modern-apartment-building)
- [flat-screen-tv](https://mint.gg/free-3d-models/flat-screen-tv)
- [black-sedan-car](https://mint.gg/free-3d-models/black-sedan-car)
- [adjustable-hospital-bed](https://mint.gg/free-3d-models/adjustable-hospital-bed)
- [bedside-table-lamp](https://mint.gg/free-3d-models/bedside-table-lamp)
- [city-commuter-bicycle](https://mint.gg/free-3d-models/city-commuter-bicycle)
- [crusty-bread-loaf](https://mint.gg/free-3d-models/crusty-bread-loaf)
- [double-bed-with-headboard](https://mint.gg/free-3d-models/double-bed-with-headboard)
- [driveway-basketball-hoop](https://mint.gg/free-3d-models/driveway-basketball-hoop)
- [electric-coffee-grinder](https://mint.gg/free-3d-models/electric-coffee-grinder)
- [elm-tree](https://mint.gg/free-3d-models/elm-tree)
- [fire-extinguisher](https://mint.gg/free-3d-models/fire-extinguisher)
- [folded-bath-towel](https://mint.gg/free-3d-models/folded-bath-towel)
- [instant-noodle-cup](https://mint.gg/free-3d-models/instant-noodle-cup)
- [laboratory-microscope](https://mint.gg/free-3d-models/laboratory-microscope)
- [linden-tree](https://mint.gg/free-3d-models/linden-tree)
- [metal-bus-stop-shelter](https://mint.gg/free-3d-models/metal-bus-stop-shelter)
- [metal-medicine-cabinet](https://mint.gg/free-3d-models/metal-medicine-cabinet)
- [metal-school-locker](https://mint.gg/free-3d-models/metal-school-locker)
- [modern-commuter-scooter](https://mint.gg/free-3d-models/modern-commuter-scooter)
- [modern-gray-sofa](https://mint.gg/free-3d-models/modern-gray-sofa)
- [office-desk-chair](https://mint.gg/free-3d-models/office-desk-chair)
- [office-photocopier](https://mint.gg/free-3d-models/office-photocopier)
- [office-water-cooler](https://mint.gg/free-3d-models/office-water-cooler)
- [outdoor-vending-machine](https://mint.gg/free-3d-models/outdoor-vending-machine)
- [pedestrian-crossing-signal](https://mint.gg/free-3d-models/pedestrian-crossing-signal)
- [playground-slide](https://mint.gg/free-3d-models/playground-slide)
- [potted-pilea-plant](https://mint.gg/free-3d-models/potted-pilea-plant)
- [school-desk-and-chair](https://mint.gg/free-3d-models/school-desk-and-chair)
- [shopping-cart](https://mint.gg/free-3d-models/shopping-cart)
- [slatted-park-bench](https://mint.gg/free-3d-models/slatted-park-bench)
- [sliding-door-wardrobe](https://mint.gg/free-3d-models/sliding-door-wardrobe)
- [soccer-goal-net](https://mint.gg/free-3d-models/soccer-goal-net)
- [stadium-bleacher-stand](https://mint.gg/free-3d-models/stadium-bleacher-stand)
- [stainless-steel-kitchen-sink](https://mint.gg/free-3d-models/stainless-steel-kitchen-sink)
- [toaster-oven](https://mint.gg/free-3d-models/toaster-oven)
- [tv-stand-cabinet](https://mint.gg/free-3d-models/tv-stand-cabinet)
- [upright-piano](https://mint.gg/free-3d-models/upright-piano)
- [wheeled-trash-bin](https://mint.gg/free-3d-models/wheeled-trash-bin)
- [white-city-car](https://mint.gg/free-3d-models/white-city-car)
- [white-suv](https://mint.gg/free-3d-models/white-suv)
- [white-top-freezer-refrigerator](https://mint.gg/free-3d-models/white-top-freezer-refrigerator)
- [wooden-shoe-cabinet](https://mint.gg/free-3d-models/wooden-shoe-cabinet)
- [wooden-swing-set](https://mint.gg/free-3d-models/wooden-swing-set)
- [wooden-picnic-table](https://mint.gg/free-3d-models/wooden-picnic-table)
- [playground-climbing-dome](https://mint.gg/free-3d-models/playground-climbing-dome)
- [playground-monkey-bars](https://mint.gg/free-3d-models/playground-monkey-bars)
- [asphalt_01](https://polyhaven.com/a/asphalt_01)
- [concrete_tiles_02](https://polyhaven.com/a/concrete_tiles_02)
- [grass_path_2](https://polyhaven.com/a/grass_path_2)
- [herringbone_pavement_02](https://polyhaven.com/a/herringbone_pavement_02)
- [red_bricks_02](https://polyhaven.com/a/red_bricks_02)
- [terrazzo_tiles](https://polyhaven.com/a/terrazzo_tiles)
- [white_plaster_02](https://polyhaven.com/a/white_plaster_02)
- [Leather White](https://polyhaven.com/a/leather_white)
