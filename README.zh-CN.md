# 地狱老妈

[한국어](README.md) · [English](README.en.md) · [日本語](README.ja.md) · [简体中文](README.zh-CN.md)

道允第一次避开妈妈的监视，偷偷跑出补习班。在这款第一人称心理恐怖游戏中，你需要在城市和学校各收集五把钥匙，逃离妈妈的视线。

[下载 Windows 版](https://github.com/breadhun0814/helmom/releases/latest/download/Helmom-Windows.zip) · [角色生成提示词（韩语）](PROMPT.md)

## 语言设置

在**设置**中或按 **Esc** 可分别选择字幕和语音。菜单、目标和字幕立即更新，语音从下一句开始切换。两项设置均会保存。129 条剧情对白及定位消息中，英语配音有 79 条，日语 74 条，普通话 63 条。其余对白和街道招牌保留韩语。

## 游戏画面

![补习班前](images/academy.jpg)

| 城市 | 学校 |
| --- | --- |
| ![美术馆钥匙](images/gallery-key.jpg) | ![实验室钥匙](images/science-key.jpg) |
| ![跃过马路的妈妈](images/city-jump.jpg) | ![空中监视](images/school-watch.jpg) |
| ![巨型追逐者](images/giants.jpg) | ![储物柜内](images/locker.jpg) |

## 2.2 · 监视

妈妈来电时，在4.2秒内按 **V** 静音，否则铃声可能暴露你的位置。在学校，随着钥匙增多，学生逐渐消失，灯光也会变化。空中监视者每15秒发送一次定位，记得提前躲进储物柜或清洁柜。

主菜单右下角的 **章节 · 操作 · 记录** 可以单独练习城市或学校追逐，不会覆盖主线存档。还可以调整难度、减弱演出、修改按键并查看记录。

## 开始游戏

完整解压 ZIP，打开 Helmom 文件夹，运行 **Sightline.exe**。请保留同目录下的 Sightline_Data。选择“继续游戏”读取存档。**新游戏会删除已有进度。**

故事从学校发放生涯规划表开始。在补习班，老师放下粉笔时，赶在他转身前按 Ctrl 坐下。从后门离开，经过前台，在出口按 E。

- `미술관 앞에서 1차 추격 체험.cmd` 从美术馆前开始。
- `학교 추격전 처음부터.cmd` 使用独立存档。按 Esc 从四楼教室开始，初始钥匙为零。
- `학교부터.cmd` 读取学校存档，可能从已保存的结局继续。

## 默认操作

| 按键 | 操作 |
| --- | --- |
| WASD / 鼠标 | 移动与视角 |
| Shift / Space | 奔跑与跳跃 |
| Ctrl | 课堂坐下或站起 |
| E | 互动、躲藏、拾取 |
| J / I | 笔记与背包 |
| 1–9 / 滚轮 | 选择道具 |
| F | 使用所选道具 |
| 7 → F | 扔空罐 |
| 9 → F | 烟雾阻断声音和定位4秒 |
| V | 来电静音或关闭照片 |
| Tab | 查看手机 |
| Esc | 设置、保存、读取、重新开始 |
| Esc → Home | 退出练习 |

城市奔跑速度为每秒6米，学校为每秒6.5米，可以持续20秒。步行5秒可完全恢复体力，达到25%即可再次奔跑。在城市收齐钥匙后返回银河小吃店。在学校用五把钥匙打开一楼教师办公室。

## 韩语配音

妈妈、班主任、补习班老师、前台、小吃店老板、警官、校园广播和美术馆职员使用各自的韩语合成语音，其余角色保留原有语音。城市追逐中发送位置时，会播放与短信对应的妈妈语音。

## 轿车预览

打开 Sedan.cmd，按住鼠标左键拖动或使用方向键转动视角，滚轮缩放，E 开关驾驶座车门，T 切换白天和傍晚，Space 切换自动旋转，R 重置视角，Esc 返回主菜单。

## Unity 项目

使用 Unity 6000.0.58f2 打开项目并运行 `Assets/Scenes/Chapter2.unity`。可通过“헬맘”菜单构建 Windows 版。翻译表位于 `Assets/StreamingAssets/Languages.tsv`。

## 模型与材质

下列 [CC0](https://creativecommons.org/publicdomain/zero/1.0/) 资源仅涵盖新增模型与表面材质，不包括角色和音频。轿车模型经转换后拆分了驾驶座车门并完善了内饰。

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
