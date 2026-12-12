- v3.3.0 行星时代 | Planetary Era
  + 行星主题：20 个主题配置四维倍率（抽水 / 大气采集 / 火电 / 风电）。
  + 有限大气与海洋：每颗行星有有限储量；采集消耗、燃烧排放注回；低于 5% 停产。
  + 熔盐堆：燃烧钍燃料，副产铀燃料。
  + 化工调整：移除氯碱 / 盐酸 / 食盐 / 烧碱与四氢 / JP-10 链；新增萤石 / 氢氟酸链。
  + 配方、物品位置与命名体系对齐。
  + 修复：3.3 引导崩溃、熔盐堆建造与产物、发电钩子、切档泄漏。
  + 许可：代码 GPL-3.0（含 §7 附加条款）；美术资产保留权利。

  + Planetary themes: 20 themes with six multipliers (water pumping / atmospheric collection / thermal power / wind power / organic chemistry / proliferator efficiency); Lava and Ice planets apply ±25% temperature modifiers to smelting/chemistry; 6 themes grant atmospheric byproducts.
  + Finite atmosphere and ocean: each planet has limited reserves; harvesting drains them, combustion emissions feed them back; production stops below 5%.
  + Molten Salt Reactor: burns thorium fuel and produces uranium fuel.
  + Chemistry changes: removed the chlor-alkali / hydrochloric acid / salt / caustic soda and JP-10 chains; added fluorite / hydrofluoric acid.
  + Recipe, item position and naming alignment.
  + Fixes: 3.3 startup crash, Molten Salt Reactor construction/output, power hooks, save-switch leaks.
  + License: code under GPL-3.0 (with §7 additional terms); art assets all rights reserved.

- v3.2.5
  + 适配版本v0.10.35.29642，修复了组装机/传送带预览补丁在 0.10.35 上因局部变量索引变化而失效的问题
  + 重新以 0.10.35.29642 的程序集为编译目标，其余内容与 v3.2.4 一致

  + Adaptation of version v0.10.35.29642, fixed the assembler/belt preview transpiler failing on 0.10.35 because of reindexed locals
  + Rebuilt against the 0.10.35.29642 assemblies, no other content changes compared to v3.2.4

- v3.2.4
  + 适配版本v0.10.35.29088，修复了无法加载的问题
  + 兼容原版新增的水下原油
  + 拾取筛选：适配原版新增的`建筑`分类
  + 射线接收站：适配新的透镜机制

  + Adaptation of version v0.10.35.29088, fixed the mod failing to load
  + Compatible with the new vanilla underwater oil
  + Loot filter: adapted to the new vanilla `Building` category
  + Ray receiver: adapted to the new lens mechanics


- v3.2.3
  + 修复了储液罐输出异常的问题
  + 调整了护盾填充度的显示方案
  + 调整了抽水站的基础速度
  + 溢出机制细化，部分配方溢出判断调整为仅对某个产物进行溢出判断

  + Fixed an issue with abnormal fluid tank output
  + Adjusted the shield fill level display scheme
  + Modified the base speed of the water pumping station
  + Refined the overflow mechanism; overflow checks for certain recipes now apply only to specific products

<details>
  <summary>点击展开日志 | Click to view all </summary>


- v3.2.2
  + 修复了量子储物箱直连发电设施时报错的问题
  + 调整了氦三的堆叠数量
  + 调整了部分文案
  + 调整了部分图标
  + 调整了部分指引

  + Fixed a bug related to Quantum Storage
  + Adjusted the stack count of Helium-3
  + Adjusted some text
  + Adjusted some icons
  + Adjusted some goals


- v3.2.1
  + 降低了`电浆激发器`的制造成本
  + 修复了快速开局模式下初始状态不正常的问题
  + 修复了采集器的统计数据不正确的问题
  + 修复了在图标选择界面无法选择部分配方的问题

  + Reduced the manufacturing cost of Plasma Generator
  + Fixed abnormal initial state in Quick Start mode
  + Fixed incorrect statistics for collectors
  + Fixed inability to select some recipes in the icon selection interface


- v3.2.0 维护协议 | Maintenance Protocols 【不兼容3.1.x旧版本存档、测试版存档】
  + 适配版本v0.10.34.28455
  + 添加了`甲烷海洋` `托林矿` `氯化钠矿`
  + 调整了母星系星球类型，调整地中海的稀有矿物至其他星球
  + 调整了冶炼配方，由三种熔炉进行冶炼，配方不互通
  + 调整了炮弹、导弹组的可用数值
  + 调整了`石墨烯（高效）`、`碳纳米管`、`碳纳米管（高效）` `聚苯硫醚`的配方
  + 调整了`高能石墨`的热值
  + 修复了`黑石岩滩`星球表面石头等资源生成不正常的问题
  + 修复了BepinEx版本不正常时无法正常提示的问题
  + 修复了量子箱的相关bug，并允许其垂直堆叠
  + 移除了`矿物处理`科技及相关配方
  + 移除了空燃料棒及相关功能

  + Adaptation of version v0.10.34.28455
  + Added "Methane Ocean" "Tholin Vein" and "Sodium Chloride Vein"
  + Adjusted the home system planet types; moved rare minerals from the Mediterranean planet to other planets
  + Adjusted Smelting recipes, ores and products are processed by three types of furnaces, with no recipe interconnectivity
  + Adjusted available values for shells and missile groups
  + Adjusted `Graphene (advanced)` `Nanotube` `Nanotube (advanced)` `Polyphenylene Sulfide` recipe
  + Adjusted the heat value of `Energetic Graphite`
  + Fixed the issue of abnormal generation of stones and other resources on the surface of the "Blackstone Beach" planet
  + Fixed BepinEx version mismatch hints not displaying properly when version is abnormal
  + Fixed bugs related to Quantum Storage and allowed vertical stacking
  + Removed the "Mineral Processing" technology and related recipes
  + Removed empty fuel rods and related features


- v3.2.0-alpha1.9 (Experimental 0.3.20009)
  + 修复了创世之书相关教程无法正常显示的问题
  + 调整了炮弹、导弹组的可用数值
  + 固定母星系星球类型，调整地中海的稀有矿物至其他星球
  + 调整了`聚苯硫醚`的配方

  + Fixed an issue where tutorials related to the Genesis Book could not display properly
  + Adjusted available values for shells and missile groups
  + Fixed the home system planet types; moved rare minerals from the Mediterranean planet to other planets
  + Adjusted the recipe for Polyphenylene Sulfide (PPS)


- v3.2.0-alpha1.8 (Experimental 0.3.20008)
  + 修复了机甲继续返回空燃料棒的问题
  + 修复了预建造参数错误导致的各类问题
  + 调整了彩蛋的数值
  + 调整了部分UI遗留问题

  + Fixed mecha continuing to return empty fuel rods
  + Fixed various issues caused by prebuilding parameter errors
  + Adjusted easter egg values
  + Adjusted some remaining UI issues


- v3.2.0-alpha1.7 (Experimental 0.3.20007)
  + 修复了BepinEx版本不正常时无法正常提示的问题
  + 修复了图标选择UI不正常的问题
  + 删除了制造台显示各产物产出/消耗速度的功能
  + 修复了`负熵熔炉`双倍产出效果不生效的问题
  + 修复量子箱的相关bug，并允许其垂直堆叠
  + 调整了`高能石墨`的热值
  + 删除了空燃料棒及相关功能（影响存档）

  + Fixed BepinEx version mismatch hints not displaying properly when version is abnormal
  + Fixed icon selection UI issues
  + Removed function which displays production/consumption speed for each product in the assembler window
  + Fixed `Negative Entropy Smelter` double output effect not working
  + Fixed bugs related to Quantum Storage and allowed vertical stacking
  + Adjusted the heat value of `Energetic Graphite`
  + Removed empty fuel rods and related features (affects save files)


- v3.2.0-alpha1.6 (Experimental 0.3.20006)
  + 调整了`石墨烯（高效）`、`碳纳米管`、`碳纳米管（高效）`配方（影响存档）
  + 修复了研究站工作不正常的问题
  + 整合 `AssemblerUI` mod的制造台显示各产物产出/消耗速度的功能

  + Adjusted `Graphene (advanced)` `Nanotube` `Nanotube (advanced)` recipe (affects save)
  + Fixed issue that research lab work improperly
  + Integrate the feature from `AssemblerUI` mod that displays production/consumption speed for each product in the assembler window


- v3.2.0-alpha1.5 (Experimental 0.3.20005)
  + 调整了`石墨烯（高效）`配方（影响存档）
  + 修复了重新加载存档时配方数据混乱的bug
  + 修复了研究站工作不正常的问题

  + Adjusted `Graphene (advanced)` recipe (affects save)
  + Fixed the issue of recipe data scrambled after loading saves
  + Fixed issue that research lab work improperly


- v3.2.0-alpha1.4 (Experimental 0.3.20004)
  + 适配版本v0.10.34.28281 （感谢萌泪酱）
  + 调整了`甲烷`的热值及相关配方（影响存档）

  + Adaptation of version v0.10.34.28281 (thanks to 萌泪酱's work)
  + Adjusted heat values and recipes about "Methane" (affects save)


- v3.2.0-alpha1.1 (Experimental 0.3.20001)
  + 修复了在物品选择界面无法选择`二氧化碳`的问题
  + 修复了研究速度加成实际不生效的问题

  + Fixed the bug that `Carbon Dioxide` may not be selected in the item selection UI
  + Fixed the bug that research speed bonuses were not actually taking effect


- v3.2.0-alpha1.0 (Experimental 0.3.20000)
  + 资源加载逻辑重做，由ab包调整为读取png图片，便于修改
  + 添加`甲烷海洋` `托林矿` `氯化钠矿`
  + 移除`矿物处理`科技及相关配方
  + 冶炼配方调整，由三种熔炉进行冶炼，配方不互通
  + 调整上述内容相关配方及科技
  + 修复`黑石岩滩`星球表面石头等资源生成不正常的问题

  + Resource loading logic has been redone, changing from asset bundles to reading PNG images, which facilitates modifications.
  + Added "Methane Ocean" "Tholin Vein" and "Sodium Chloride Vein".
  + Removed the "Mineral Processing" technology and related recipes.
  + Smelting recipes have been adjusted to be processed by three types of furnaces, with no recipe interconnectivity.
  + Adjusted the relevant recipes and technologies mentioned above.
  + Fixed the issue of abnormal generation of stones and other resources on the surface of the "Blackstone Beach" planet.


- v3.1.4
  + 修复激光塔攻击时报错
  + 前置mod添加 `AssemblerUI` `ErrorAnalyzer`

  + Fix the error that occurs when the advanced laser tower targeting
  + add pre-required mod `AssemblerUI` `ErrorAnalyzer`


- v3.1.3
  + 修复激光塔拆除时报错
  + 移除前置mod ModFixOne
  + 调整黑雾进攻时的电力影响参数

  + Fix the error that occurs when dismantling the laser tower
  + remove pre-required mod `ModFixOne`
  + Adjusted the power influence parameters during Dark Fog assault


- v3.1.2
  + 修复激光塔拆除时报错
  + 临时添加前置mod ModFixOne

  + Fix the error that occurs when dismantling the laser tower
  + Temporarily added as a pre-required mod `ModFixOne`


- v3.1.1
  + 适配版本v0.10.33.26934

  + Adaptation of version v0.10.33.26934


- v3.1.0 众源创新 | Crowdsourcing Innovation
  + 调整了部分文案
  + 调整了各类弹箱的部分数值
  + 调整了地面黑雾的制造速度
  + 调整了部分科技
  + 调整了部分配方
  + 添加配方`钠盐转化`
  + 调整了气态巨星的基础产出数值
  + 调整了裂变燃料棒的热值
  + 调整了电磁胶囊类武器和干扰塔的数值
  + 调整了部分指引信息
  + 调整了部分物品的位置
  + 调整了地面黑雾的制造速度及数值
  + 调整了戴森球对细胞点数的需求，提高太阳帆及戴森壳的发电量
  + 调整了戴森球对结构点数的需求，提高戴森球框架和节点的发电量
  + 调整了气态行星上的机甲采集效果
  + 修复了协调中心效果`光伏扩容`无法正确生效的问题
  + 修复了母星系可生成特殊海洋的问题
  + 修复了燃烧室自动补充燃料的相关问题
  + 增加了快速移动后的30秒无敌效果
  + 增加了`地中海`星球的`放射性矿物`储量
  + 复制建造量子储物仓时将复制频道信息
  + 启用创世时不再解锁平台成就
  + `电磁轨道弹射器`现在将使用集装科技加成
  + 制造建筑将根据配方和制造速度额外耗电
  + 移除了内置量化计算器


  + Adjusted some text
  + Adjusted some values of various types of bullet boxes
  + Adjusted the creation speed of the ground dark fog
  + Adjusted some technologies
  + Adjusted some recipes
  + Add recipe `Sodium Salt Conversion`
  + Adjusted the base output value of the Gas Giant
  + Adjusted the heat value of fission fuel rods
  + Adjusted the values of EM capsule weapons and jamming towers
  + Adjusted some guideline information
  + Adjusted the position of some items
  + Adjusted the creation speed and value of the ground dark fog
  + Adjusted the Dyson Sphere's requirement for cell points and increase the power generation of solar sails and Dyson shells
  + Adjusted the Dyson Sphere's requirement for structure points and increase the power generation of the Dyson Sphere's frames and nodes
  + Adjusted mecha harvesting effects on gas planets
  + Fixed Coordination Center effect `Photovoltaic Expansion` not working correctly
  + Fixed issue where home system could generate special oceans
  + Fixed an issue with the automatic refueling of combustion chambers
  + Added 30 seconds of invincibility after fast movement
  + Increased the amount of radioactive minerals on the planet Mediterranean
  + Channel information will be copied when building a Quantum Storage Silo
  + Platform achievement no longer unlocked when Genesis is enabled
  + `Electromagnetic Orbital Catapults` will now use the Collective Technology bonus
  + Fabricated buildings will consume additional power based on recipe and fabrication rate
  + Removed Quantization Calculator


- v3.0.15
  + 适配版本v0.10.32.25779

  + Adaptation of version v0.10.32.25779


- v3.0.14
  + 修复了研究站工作不正常的问题
  + 修复了科技`护盾载波调制`的效果在游戏版本V0.10.31无法生效的问题

  + Fixed issue that research lab work improperly
  + Fixed an issue where the effect of the technology `Shield Carrier Modulation` did not work in game version V0.10.31


- v3.0.13
  + 修复了研究站工作不正常的问题

  + Fixed issue that research lab work improperly


- v3.0.12
  + 粗略适配版本V0.10.31.24646

  + Adaptation of version v0.10.31.24646


- v3.0.11
  + 修复了v3.0.9的上传速度调整导致的研究站工作不正常的问题

  + Fixed issue that research lab work improperly due to upload speed adjustments in v3.0.9


- v3.0.10
  + 调整了星球矿脉分布，增加了出生点的矿物类型和数量（仅对新存档生效）
  + 调整了部分物品的位置

  + Adjusted the distribution of planet veins, increasing the type and number of minerals at birth points (only for new save)
  + Adjusted the grid position of some items


- v3.0.9
  + 调整开局赠送`无线输电塔`的科技为`高效电浆控制`
  + 提高了两种研究站的制造速度和上传速度
  + 提高了`批量建造`科技解锁的蓝图建筑数量
  + 提高了快速开局模式的可使用物品数量
  + 提高了`物质重组工厂`的制造成本和时间
  + 添加了量化计算器游戏内提示
  + 添加了`WeaponPlus`mod兼容补丁
  + 修复了`湮灭弹箱`配方开局解锁的问题
  + 量化计算器的默认建筑不再使用`物质重组工厂`

  + Adjusted the technology of the `Wireless Transmission Tower` given at the start to `Efficient Plasma Control`.
  + Increased the manufacturing and uploading speeds of two types of research labs.
  + Increased the number of blueprint buildings unlocked by the `Batch Build` technology.
  + Increased the number of items that can be used in Quick Start mode.
  + Increased the manufacturing cost and time of the Recombination Factory.
  + Added in-game hints for Calculator
  + Added `WeaponPlus` mod compatibility patch.
  + Fixed an issue with the unlocking of the `Obliteration Crates` recipe at the beginning of the game.
  + Fixed an issue with the unlocking of the recipe for the Annihilation Crates.
  + The default building for the Calculator no longer uses the Recombination Factory.

- v3.0.8
  + 调整了部分科技的研究需求、前置科技
  + 复合矩阵不再可被增产
  + 修复了物品拾取UI的错位问题

  + Adjusted research requirements and pre-requisite technologies for some technologies
  + Composite Matrix production can no longer be increased by proliferator
  + Fixed misalignment of item pickup UI


- v3.0.7
  + 调整了制造复合矩阵时的工作颜色（感谢karki）
  + 修复了研究非矩阵科技时的可能出现的报错问题

  + Adjusted working colors when making composite matrices (thanks karki)
  + Fixed a bug that could occur when researching non-matrix technologies


- v3.0.6
  + 移除了黑雾掉落中的`齿轮`
  + 调整了部分科技的研究需求、前置科技

  + Removed the `gear` from the dark fog drop list
  + Adjusted research requirements and pre-requisite technologies for some technologies


- v3.0.5
  + 移除了物品`齿轮`，调整了相关配方
  + 调整了部分科技的研究需求、前置科技

  + Removed item `gear` and adjusted related recipes
  + Adjusted research requirements and pre-requisite technologies for some technologies.


- v3.0.4
  + 调整了配方`齿轮`、`电磁矩阵`、`基础机械组件`、`煤炭干馏`的需求；`合成氨`、`硫酸`的速度
  + 调整了矿物生成时的分布
  + 调整了`冰原冻土`的大气环境
  + 调整了部分科技的研究需求、前置科技和位置

  + Adjusted requirements for recipes `Gears`, `Electromagnetic Matrix`, `Basic Mechanical Components`, `Coal Distillation`; speeds for recipes `Synthesizing Ammonia`, `Sulfuric Acid`
  + Adjusted distribution of minerals as generated
  + Adjusted atmospheric conditions for `Ice Tundra`
  + Adjusted research requirements, pre-requisite technologies and locations for some technologies.


- v3.0.3
  + 调整了能量碎片的堆叠数量
  + 调整了部分文案
  + 调整了部分教程
  + 调整了部分科技的研究需求
  + 调整了化学能燃料棒的热值

  + Adjusted the stack count of Energy Fragment
  + Adjusted some text
  + Adjusted some tutorials
  + Adjusted research requirements for some technologies
  + Adjusted heat value of chemical fuel rods


- v3.0.2
  + 修复了反物质导弹的速度不正确的问题
  + 修复了量子储物箱频道按钮无法正确触发的问题
  + 调整了导弹的对空射程为1AU，并取消了跨星球支援的多卫星限制
  + 调整了机甲燃料舱为只能接受燃料棒、蓄电器及燃料类型为自由能的物品
  + 调整了部分物品的热值和功率提升数值
  + 调整了初始科技赠送的物品
  + 调整了配方`棱镜`、`玻璃`、`氦原子提取`
  + 调整了`无线输电塔`和`信号塔`的充电覆盖范围

  + Fixed incorrect speed for antimatter missiles.
  + Fixed an issue where the Quantum Locker channel button was not triggering correctly.
  + Adjusted range of missiles to 1 AU and removed the multi-satellite limit for cross-planet support
  + Adjusted Mecha Fuel Pods to only accept Fuel Rods, Accumulators, and Free Energy fuel type items.
  + Adjusted the calorific value and power boost value of some items.
  + Adjusted the initial tech bonus items.
  + Adjusted `Prism` and `Glass` recipes.
  + Adjusted the charging coverage of `Radio Transmission Tower` and `Signal Tower`.


- v3.0.1
  + 燃料的`机甲功率提升`属性调整为`发电功率提升`，可作用于发电站
  + 下调了大多数需要燃料的发电设施的基础发电功率

  + `Fuel chamber gen.` attribute changed to `Power Generation Boost` and effects power plants.
  + Downgraded the base power of most fuel-requiring power generation facilities.


- v3.0.0 天机工程 | Enigmatic Martix 【不兼容2.x.x旧版本存档】
  + 调整了配方`硅石筛选`的原料输入比例
  + 恢复配方`有机晶体（原始）`
  + 调整了配方`钢材`的制造时间
  + 降低了所有发电科技的研究速度
  + 调整了飞行舱拆除所获得的资源
  + 修复了`大气采集站`、`轨道采集器`收集速度和行星大气采集速度不匹配的问题
  + 新增与`GigaStationsUpdated`的兼容补丁
  + 新增与`LazyOutposting`的兼容补丁
  + 下调了`地热发电站`的发电基础值
  + 调整了`批量建造-等级1`的研究需求
  + 移除了`批量建造`的元数据要求
  + 允许`电力感应塔`、`原油萃取站`在水上建造
  + 移除了矿物生成时的高度判定，现在矿物可生成在水下
  + 轨道采集器不再消耗采集物品发电
  + 调整了轨道采集器的配方需求
  + 为`黑石岩滩`和`戈壁`星球重新添加硅矿
  + 添加BepinEx版本不匹配提示
  + 调整了太阳帆的制造需求
  + 添加科技`护盾载波调制`
  + 调整了部分科技的研究需求
  + 调整了黑雾研究站的制造配方需求
  + 添加物品`二氧化硫`及相关配方
  + 调整了部分星球的大气环境
  + 调整了配方`增产剂`的原料需求
  + 调整了`硫矿`的生成范围和数量
  + 调整了黑雾制造台`物质重组工厂`的可制造配方类型
  + 简化了初始出生点的地形判断
  + 添加新配方`有机晶体活化`
  + 调整了大多数科研的需求
  + 调整了`戈壁`和`黑石岩滩`星球上的`放射性矿脉`生成参数
  + 调整了所有矩阵的制造需求
  + 从击杀地面黑雾后的掉落物清单中移除了所有燃料棒
  + 修复了传送带两端颜色不正确的问题（感谢starfi5h的工作）
  + 修复了在`高频激光塔`攻击时升降级导致的存档损坏问题
  + 调整了黑雾掉落物`能量碎片`的燃料类型
  + 调整了黑雾制造台`物质重组工厂`的制造速度为8x
  + 调整了黑雾熔炉和制造台的升降级路线
  + 调整了`量子储物箱`的容量为80
  + 为`量子储物箱`添加频道功能，不同频道间的物品不共享

  + Adjusted ingredient input ratio for recipe `Silica Screening`.
  + Restored recipe `Organic Crystals (Primitive)`
  + Adjusted manufacturing time for recipe `Steel`.
  + Reduced research speed for all power generation technologies.
  + Adjusted the resources gained from the dismantling of flight pods.
  + Fixed the issue where the collection speeds of the Atmospheric Collection Station and the Orbital Collector did not match the speed of planetary atmospheric collection.
  + Added compatibility patch for `GigaStationsUpdated`.
  + Added compatibility patch for `LazyOutposting`.
  + Adjusted the base power output value of the `Geothermal Power Plant`.
  + Adjusted the research requirements for `Batch Construction - Level 1`.
  + Removed the metadata requirement for `Batch Construction`.
  + Allowed `Power Tower` and `Oil Extraction Station` to be built on water.
  + Removed the height restriction for mineral generation; now minerals can generate underwater.
  + Orbital collector no longer consumes collected items
  + Adjusted recipe requirements for Orbital collector
  + Re-added silicon ore to the `Blackstone` and `Gobi` planets
  + Adjusted the manufacturing requirements for solar sails
  + Added technology `Shield Carrier Modulation`
  + Adjusted research requirements for some technologies
  + Adjusted recipe requirements for the Dark Fog Research Station
  + Added item `Sulfur Dioxide` and related recipes.
  + Adjusted the atmospheric environments of certain planets (affects save)
  + Modified the material requirements for the accelerator recipe (affects save)
  + Adjusted the spawn range and quantity of `Sulfur Ore`.
  + Modified the types of recipes that can be manufactured at the Re-composing Assembler.
  + Simplified initial spawn point terrain detection
  + Added new recipe `Organic Crystal Activation`
  + Adjusted the research requirements for most technologies.
  + Adjusted the generation parameters for `radioactive veins` on the planets `Gobi` and `Blackstone`.
  + Adjusted the manufacturing requirements for all matrices (affects save).
  + Removed all rods from the drop list after killing ground dark fog.
  + Fixed the issue with incorrect colors at both ends of the conveyor belts (Thanks to starfi5h's work)
  + Fixed the save file corruption caused by leveling up or down during attacks by the High-Frequency Laser Tower (affects save)
  + Adjusted the fuel type of the Energy Shard, a drop from the Dark Fog
  + Set the production speed of Re-composing Assembler to 8x
  + Adjusted the upgrade paths for the Dark Fog Furnace and Re-composing Assembler
  + Adjusted the capacity of the Quantum Storage to 80
  + Added channel functionality to the Quantum Storage, items are not shared between different channels (affects save)


- v2.10.0-beta4.2 (Experimental 0.3.10420)
  + 调整了配方`硅石筛选`的原料输入比例
  + 恢复配方`有机晶体（原始）`
  + 调整了配方`钢材`的制造时间
  + 降低了所有发电科技的研究速度
  + 调整了飞行舱拆除所获得的资源

  + Adjusted ingredient input ratio for recipe `Silica Screening`.
  + Restored recipe `Organic Crystals (Primitive)`
  + Adjusted manufacturing time for recipe `Steel`.
  + Reduced research speed for all power generation technologies.
  + Adjusted the resources gained from the dismantling of flight pods.


- v2.10.0-beta4.1 (Experimental 0.3.10411)
  + 修复了`大气采集站`、`轨道采集器`收集速度和行星大气采集速度不匹配的问题

  + Fixed the issue where the collection speeds of the Atmospheric Collection Station and the Orbital Collector did not match the speed of planetary atmospheric collection.


- v2.10.0-beta4 (Experimental 0.3.10401)
  + 新增与`GigaStationsUpdated`的兼容补丁
  + 新增与`LazyOutposting`的兼容补丁
  + 下调了`地热发电站`的发电基础值
  + 调整了`电磁矩阵`的制造需求
  + 调整了`批量建造-等级1`的研究需求
  + 移除了`批量建造`的元数据要求
  + 允许`电力感应塔`、`原油萃取站`在水上建造
  + 移除了矿物生成时的高度判定，现在矿物可生成在水下
  + 修复了打开普通储物仓时出现量子储物仓UI的bug

  + Added compatibility patch for `GigaStationsUpdated`.
  + Added compatibility patch for `LazyOutposting`.
  + Adjusted the base power output value of the `Geothermal Power Plant`.
  + Adjusted the manufacturing requirements for the `Magnetic Matrix`.
  + Adjusted the research requirements for `Batch Construction - Level 1`.
  + Removed the metadata requirement for `Batch Construction`.
  + Allowed `Power Tower` and `Oil Extraction Station` to be built on water.
  + Removed the height restriction for mineral generation; now minerals can generate underwater.
  + Fixed the bug where the Quantum Storage UI appeared when opening a regular storage.


- v2.10.0-beta3 (Experimental 0.3.10301)
  + 调整了制造复合矩阵时的工作颜色（感谢karki的工作）
  + 调整了`奇点矩阵`的图标
  + 修复了BepinEx版本不匹配的提示
  + 轨道采集器不再消耗采集物品发电
  + 调整了轨道采集器的配方需求（仅影响此版本之后的存档）

  + Adjusted working colors when making composite matrices (thanks to karki's work)
  + Adjusted `singularity matrix` icon
  + Fixed BepinEx version mismatch hints
  + Orbital collector no longer consumes collected items
  + Adjusted recipe requirements for Orbital collector (only affects archives after this version)


- v2.10.0-beta2 (Experimental 0.3.10201)
  + 为`黑石岩滩`和`戈壁`星球重新添加硅矿（仅影响此版本之后的存档）
  + 调整了初级传送带的速度，从18/秒改为12/秒（仅影响此版本之后的存档，已建成的初级传送带可能会出现颜色渲染错误）
  + 添加BepinEx版本不匹配提示
  + 调整了部分星球的大气产出速度（仅影响此版本之后的存档）
  + 调整了太阳帆的制造需求（仅影响此版本之后的存档，已建成的工厂产出不受影响）

  + Re-added silicon ore to the `Blackstone` and `Gobi` planets (affects only save files after this version).
  + Adjusted the speed of the basic conveyor belt from 18/s to 12/s (affects only save files after this version; there may be color rendering errors with already built basic conveyor belts).
  + Added a warning for BepinEx version mismatches.
  + Adjusted the atmospheric production rate of some planets (affects only save files after this version).
  + Adjusted the manufacturing requirements for solar sails (affects only save files after this version; production from already built factories is not affected).


- v2.10.0-beta1 (Experimental 0.3.10101)
  + 添加科技`护盾载波调制`
  + 调整了部分科技的研究需求
  + 调整了黑雾研究站的制造配方需求

  + Added technology `Shield Carrier Modulation`
  + Adjusted research requirements for some technologies
  + Adjusted recipe requirements for the Dark Fog Research Station


- v2.10.0-alpha6 (Experimental 0.3.10007)
  + 添加物品`二氧化硫`及相关配方
  + 调整了部分星球的大气环境（影响存档）
  + 调整了配方`增产剂`的原料需求（影响存档）
  + 调整了`硫矿`的生成范围和数量
  + 调整了黑雾制造台`物质重组工厂`的可制造配方类型

  + Added item `Sulfur Dioxide` and related recipes.
  + Adjusted the atmospheric environments of certain planets (affects save)
  + Modified the material requirements for the accelerator recipe (affects save)
  + Adjusted the spawn range and quantity of `Sulfur Ore`.
  + Modified the types of recipes that can be manufactured at the Re-composing Assembler.


- v2.10.0-alpha5 (Experimental 0.3.10006)
  + 修复了矩阵研究站的bug
  + 简化了初始出生点的地形判断
  + 添加新配方`有机晶体活化`

  + Fixed a bug about the Matrix Lab
  + Simplified initial spawn point terrain detection
  + Added new recipe `Organic Crystal Activation`


- v2.10.0-alpha4 (Experimental 0.3.10004)
  + 修复了矩阵研究站不将电磁矩阵视为矩阵的bug

  + Fixed a bug that the Matrix Lab was not treating electromagnetic matrix as a matrix


- v2.10.0-alpha3 (Experimental 0.3.10003)
  + 调整了大多数科研的需求

  + Adjusted the research requirements for most technologies.


- v2.10.0-alpha2 (Experimental 0.3.10002)
  + 调整了`戈壁`和`黑石岩滩`星球上的`放射性矿脉`生成参数
  + 调整了所有矩阵的制造需求（影响存档）
  + 从击杀地面黑雾后的掉落物清单中移除了所有燃料棒

  + Adjusted the generation parameters for `radioactive veins` on the planets `Gobi` and `Blackstone`.
  + Adjusted the manufacturing requirements for all matrices (affects save).
  + Removed all rods from the drop list after killing ground dark fog.


- v2.10.0-alpha1 量子秘域 | Quantum Enclaves
  + 修复了传送带两端颜色不正确的问题（感谢starfi5h的工作）
  + 修复了在`高频激光塔`攻击时升降级导致的存档损坏问题（影响存档）
  + 调整了黑雾掉落物`能量碎片`的燃料类型
  + 调整了黑雾制造台`物质重组工厂`的制造速度为8x
  + 调整了黑雾熔炉和制造台的升降级路线
  + 调整了`量子储物箱`的容量为80（影响存档）
  + （实验性功能，可能会造成性能问题）为`量子储物箱`添加频道功能，不同频道间的物品不共享（影响存档）

  + Fixed the issue with incorrect colors at both ends of the conveyor belts (Thanks to starfi5h's work)
  + Fixed the save file corruption caused by leveling up or down during attacks by the High-Frequency Laser Tower (affects save)
  + Adjusted the fuel type of the Energy Shard, a drop from the Dark Fog
  + Set the production speed of Re-composing Assembler to 8x
  + Adjusted the upgrade paths for the Dark Fog Furnace and Re-composing Assembler
  + Adjusted the capacity of the Quantum Storage to 80 (affects save)
  + (Experimental feature, may cause performance issues) Added channel functionality to the Quantum Storage, items are not shared between different channels (affects save)


- v2.9.13
  + 适配版本v0.10.30.23292
  + 集装改良科技升级研究完毕后，调整集装分拣器速度为240物品/秒 （感谢萌泪酱的工作）
  + 重新添加配方堆积逻辑配置项
  + 下调建造在地核钻井上的地热发电站的基础产出 (300% -> 200%)

  + Adaptation of version v0.10.30.23292
  + Adjusted the speed of the Pile Sorter to 240/s after the research of the Pile Sorter Upgrade was completed (thanks
    to MengleiFudge for the work)
  + Re-added recipe stacking logic configuration item
  + Downgraded the base energy output of Geothermal Power Station built on Core Driller (300% -> 200%)


- v2.9.12
  + 调整与`深空来敌 v3.0.0`、`更多巨构 v1.3.7` mod的兼容性

  + Adjust compatibility with `TheyComeFromVoid v3.0.0`, `MoreMegaStructures v1.3.7` mod


- v2.9.11
  + 适配NebulaMultiplayerModApi版本2.0.0

+ Adaptation of NebulaMultiplayerModApi-2.0.0


- v2.9.10
  + 修复模型ID迁移导致的存档兼容问题

  + Fix save compatibility issue caused by model ID migration in v2.9.9


- v2.9.9
  + 适配版本v0.10.29.21904

  + Adaptation of version v0.10.29.21904


- v2.9.8
  + 发电厂在燃尽燃料棒后会返回空燃料棒
  + 为`物质回收`配方添加新特性：若背包未满，输入的建筑物品可返还自身的75%制造原料到背包中

  + Power Plants return empty fuel rods when rods are burned out
  + Add new feature to `Matter Recovery` recipes: incoming construction items return 75% of their own manufacturing
    materials to the package (if the package is not full)


- v2.9.7
  + 适配版本v0.10.28.21247

  + Adaptation of version v0.10.28.21247


- v2.9.6
  + 修复与 `GalacticScale` mod的兼容问题
  + 调整了`高频激光塔 MK.I`的伤害和激光特效
  + 调整了部分文案

  + Fixed compatibility issue with `GalacticScale` mod
  + Adjusted the damage and effect of the `Laser Tower MK.I`
  + Adjust some text


- v2.9.5
  + 适配版本v0.10.28.21172
  + 修复了量子储物箱存档后数据丢失的问题（影响存档）
  + 修复了巨型建筑数据读取异常的问题

  + Adaptation of version v0.10.28.21172
  + Fixed Quantum Dopot data lost after archiving (affects save)
  + Fixed mega buildings data reading anomalies


- v2.9.4
  + 修复了炮台UI不能手动填充对应子弹的问题
  + 修复了化工厂特效缺失的问题
  + 调整`钛晶石`的制造需求为3`钛块`+1`聚苯硫醚`，3`钛块`+1`有机晶体`（高效）（影响存档）
  + 调整了mod物品的掉落概率
  + 下调了地面黑雾的等级耐久度加成（3倍->2倍）
  + 取消了`羰基合成`、`氨氧化`、`三氯化铁`、`四氢双环戊二烯`配方的特殊堆积逻辑

  + Fixed turret UI not able to fill corresponding bullets manually
  + Fixed the missing chemical plant effects
  + Adjusted `Titanium Crystals` manufacturing requirements to 3 `Titanium Ingot` + 1 `Polyphenylene Sulfide` or
    3 `Titanium Ingot` + 1 `Organic Crystals` (advenced) (affects save)
  + Adjusted the drop probability of mod items
  + Downgraded durability bonus of Dark Frog ground units (3x -> 2x)
  + Removed special stacking logic
    for `Hydroformylation`, `Ammonia Oxidation`, `Ferric Trichloride`, `Tetrahydrocyclopentadiene` recipes


- v2.9.3
  + 修复了量子储物箱的一系列Bug
  + 修复传送带颜色不正确的问题

  + Fixed a series of bugs about Quantum Dopot
  + Fixed incorrect color of conveyor belt


- v2.9.2
  + 调整了部分科技的需求
  + 调整了`高频激光塔 MK.II`的攻击距离和伤害
  + 移除`高斯机枪塔 MK.II`
  + 添加`聚爆加农炮 MK.II`

  + Adjusted requirements for some teches
  + Adjusted the attack range and damage of the `Laser Tower MK.II`
  + Removed the `Gauss Turret MK.II`
  + Added `Implosion Cannon MK.II`


- v2.9.0 群星之影 | Shadows of the Galaxy
  + 适配版本v0.10.28.21014
  + 为巨型建筑添加单独的快捷建造按钮
  + 移除了`复合矩阵`的解离特性
  + 移除了终极科技线
  + 提高了`地热发电站`的发电量
  + 重新制作了掉落物外观
  + 重新设计了聚合物相关配方（影响存档）
  + 添加了新的光学处理器以及其相关的物品
  + 调整了部分物品的配方（影响存档）
  + 调整了部分建筑的配方（影响存档）
  + 添加新矿物`硫矿`并调整了相应配方（影响存档）
  + 调整了部分配方及物品的图标
  + 下调了`量子芯片`的原料需求
  + 移除了`大气采集站`的建造位置限制
  + 添加`快速开局`模式
  + 调整了部分星球的介绍
  + 调整了物质分解配方的产出
  + 调整了飞行仓拆除产出
  + 调整了`导弹防御塔`与`磁化电浆炮`的攻击距离
  + 调整了制造类巨型建筑的制造速度、耗电、配方时间及原料需求
  + 新增伊卡洛斯燃料舱在燃尽燃料棒后会返回空燃料棒到背包的功能
  + 调整了部分武器和弹药的数值
  + 调整了黑雾地面建筑和单位的耐久度
  + 将科技探索模式调整为默认开启（可在设置中关闭）

  + Adaptation of version v0.10.28.21014
  + Added separate quick build button for mega buildings
  + Removed the dissociation feature of `composite matrixs`
  + Removed Ultimate Technology Line
  + Increased power generation from geothermal
  + Reworked trash appearance
  + Added optical processor and associated items
  + Redesigned polymer related recipes (affects save)
  + Adjusted requirements for some items (affects save)
  + Adjusted some building recipes (affects save)
  + Added new mineral `Sulfur Ore` and adjusted recipe accordingly (affects save)
  + Adjusted some recipe and item icons
  + Downgraded ingredient requirements for `Quantum Chip`
  + Removal of restrictions on the location of `Atmospheric Collect Station`
  + Add `Fast Start` mode
  + Adjusted the description of some planets
  + Adjusted the output of Matter Disintegration Recipe
  + Adjusted the output of the Flight Silo dismantling
  + Adjusted the attack distance of Missile Towers and Magnetized Plasma Cannons
  + Adjusted manufacturing speed, power consumption, recipe time, and raw material requirements for manufacturing
    megastructures.
  + Added the ability for the Icarus Fuel Pod to return empty fuel rods to the backpack after exhausting them
  + Adjusted some weapon and ammo values
  + Adjusted durability of Dark Frog ground structures and units
  + Adjusted tech exploration mode to be on by default (can be turned off in settings)


- v2.9.0 (Experimental 0.2.13)
  + 调整了部分武器和弹药的数值
  + 调整了黑雾地面建筑和单位的耐久度
  + 修复了信号界面图标缺失的问题

  + Adjusted some weapon and ammo values
  + Adjusted durability of Dark Frog ground structures and units.
  + Fixed missing signal icon


- v2.9.0-alpha2 (Experimental 0.2.12)
  + 修复了建造栏建筑位置错误的问题
  + 修复了`动力引擎`科技位置不正确的问题
  + 修复了文本本地化语言读取不正确的问题
  + 修复了`量子储物仓`存读档后数据丢失的问题
  + 修复了`卫星配电站`制造速度不正确的问题
  + 修复了物流塔单条传送带输出被限制在1800/min的问题
  + 修复了机甲自定义钨块强度与密度数据不正确的问题
  + 调整了部分建筑的制造需求
  + 调整了部分物品的介绍
  + 调整了部分星球的介绍
  + 调整了物质分解配方的产出
  + 调整了`负熵熔炉`的耗电
  + 调整了飞行仓拆除产出
  + 调整了快速开局模式的额外物品的种类和数量
  + 调整了`导弹防御塔`与`磁化电浆炮`的攻击距离
  + 调整了制造类巨型建筑的制造速度、耗电、配方时间及原料需求
  + 新增伊卡洛斯燃料舱在燃尽燃料棒后会返回空燃料棒到背包的功能
  + 新增与`FastTravelEnabler`的兼容补丁
  + 将科技探索模式调整为默认开启（可在设置中关闭）

  + Fixed incorrect placement of buildings in the build bar
  + Fixed incorrect placement of engine tech.
  + Fixed incorrectly localization.
  + Fixed an issue where data of Quantum Dopot was lost when load and save.
  + Fixed incorrect manufacturing speed of Satellite Distribution Stations.
  + Fixed an issue where the output of a single conveyor belt in the Logistics Tower was limited to 1800/min.
  + Adjusted the manufacturing requirements of some buildings.
  + Adjusted the description of some items.
  + Adjusted the description of some planets.
  + Adjusted the output of Matter Disintegration Recipe.
  + Adjusted power consumption of Negentropic Furnace.
  + Adjusted the output of the Flight Silo dismantling
  + Adjusted the types and quantities of extra items in Fast Start Mode
  + Adjusted the attack distance of Missile Towers and Magnetized Plasma Cannons.
  + Adjusted manufacturing speed, power consumption, recipe time, and raw material requirements for manufacturing
    megastructures.
  + Added the ability for the Icarus Fuel Pod to return empty fuel rods to the backpack after exhausting them.
  + Added patch for compatibility with `FastTravelEnabler`.
  + Adjusted tech exploration mode to be on by default (can be turned off in settings)


- v2.9.0-alpha1 (Experimental 0.2.7) 群星之影 | Shadows of the Galaxy
  + 适配版本v0.10.28.20959
  + 为巨型建筑添加单独的快捷建造按钮
  + 移除了`复合矩阵`的解离特性
  + 移除了终极科技线
  + 提高了`地热发电站`的发电量
  + 重新制作了掉落物外观
  + 重新设计了聚合物相关配方（影响存档）
  + 添加了新的光学处理器以及其相关的物品
  + 调整了部分物品的配方（影响存档）
  + 调整了部分建筑的配方（影响存档）
  + 添加新矿物`硫矿`并调整了相应配方（影响存档）
  + 调整了部分配方及物品的图标
  + 下调了`量子芯片`的原料需求
  + 移除了`大气采集站`的建造位置限制
  + 添加`快速开局`模式

  + Adaptation of version v0.10.28.20959
  + Added separate quick build button for mega buildings
  + Removed the dissociation feature of `composite matrixs`
  + Removed Ultimate Technology Line
  + Increased power generation from geothermal
  + Reworked trash appearance
  + Added optical processor and associated items
  + Redesigned polymer related recipes (affects save)
  + Adjusted requirements for some items (affects save)
  + Adjusted some building recipes (affects save)
  + Added new mineral `Sulfur Ore` and adjusted recipe accordingly (affects save)
  + Adjusted some recipe and item icons
  + Downgraded ingredient requirements for `Quantum Chip`
  + Removal of restrictions on the location of `Atmospheric Collect Station`
  + Add `Fast Start` mode


- v2.8.0-beta2 (Experimental 0.2.6)
  + 调整了配方`环氧氯丙烷`、`双酚A`的默认堆积逻辑
  + 调整了部分配方及物品的图标
  + 调整了部分矿物的手动挖掘耗时
  + 添加物品`同位素温差发电机`

  + Adjusted default stacking logic for recipes `Epichlorohydrin`, `Bisphenol A`
  + Adjusted icons for some recipes and items
  + Adjusted manual digging time for some minerals
  + Added item `Radioisotope thermoelectric generator`


- v2.8.0-beta1 (Experimental 0.2.5) 轻韧革新 | Lightweight Evolution
  + 加强与 `GalacticScale` mod的兼容，母星稀有矿物资源现在可正常生成
  + 添加了对mod未正确安装的检测和提示
  + 调整了`小型运载火箭`的制造需求

  + Enhanced compatibility with the `GalacticScale` mod, rare mineral resources from the home planet are now generated
    properly
  + Added detection and hints when mod installed incorrectly
  + Adjusted `Small Launch Vehicle` requirements


- v2.8.0-alpha3 (Experimental 0.2.3)
  + 恢复与 `GalacticScale` mod的兼容
  + 为出生点添加了固定生成的铝矿脉
  + 调整了部分物品的热值
  + 移除了`氨`海洋

  + Added patch for compatibility with the `GalacticScale` mod
  + Added a fixed generation of aluminum veins to the birth point
  + Adjusted the heat value for some items
  + Removed the `Ammonia` ocean


- v2.8.0-alpha2 (Experimental 0.2.2)
  + 重新设计了化学能燃料及对应配方（影响存档）
  + 重新设计了`处理器`及对应配方（影响存档）
  + 重新设计了`湿件主机`对应配方（影响存档）
  + 重新设计了`标准制造单元`的制造需求和可制造的配方类型（影响存档）
  + 调整了开局物资的数量
  + 调整了部分科技
  + 调整了部分物品的图标
  + 添加与 `Planet Vein Utilization` mod的兼容补丁
  + 添加与 `GalacticScale` mod的不兼容提示

  + Redesigned chemical energy fuels and their recipes (affect save)
  + Redesigned `Processor` and their recipes (affect save)
  + Redesigned `Biological computer` and their recipes (affect save)
  + Redesigned `Standard Assembler` requirements and the types of recipes that can be made (affect save)
  + Adjusted the amount of supplies at the start of the game
  + Adjusted some teches
  + Adjusted the icons for some items
  + Added patch for compatibility with the `Planet Vein Utilization` mod
  + Added an incompatibility tip for the `GalacticScale` mod


- v2.8.0-alpha1 (Experimental 0.2.1)
  + 恢复矿物`单极磁石`
  + 添加新矿物`钨矿`、`放射性矿物`并调整了相应配方（影响存档）
  + 添加新矿物`铝矿`并修改了大量配方以适应平衡矿物的需求（影响存档）
  + 调整了裂变燃料的能量数值
  + 调整了物品和配方在UI中的排序和位置
  + 修复了部分文本未被正确替换的问题

  + Restored the mineral `Unipolar Magnet`
  + Added new mineral `Tungsten Ore`, `Radioactive ore` and adjusted recipes accordingly (affect save)
  + Added new mineral `Aluminum Ore` and modified a number of recipes to accommodate new mineral (affect save)
  + Adjusted energy value for fission fuel
  + Adjusted the sorting and placement of items and recipes in selection UI.
  + Fixed some text not being replaced correctly


- v2.7.1-beta1 (Experimental 0.1.7)
  + 移除配方`石墨烯（先进）`,`等离子精炼（高效）`,`有机液体离心`（影响存档）
  + 调整了部分星球的海洋类型（影响存档）
  + 具有特殊海洋类型的星球不再在母星系内生成（影响存档）
  + 移除物品`乙烯`, 调整物品`聚乙烯`为`聚丙烯`并修改相应配方（影响存档）
  + 为`石墨烯（高效）`配方调整了特殊堆积逻辑
  + 调整了大抽水机的出口数量
  + 调整了裂变燃料的需求数值（影响存档）
  + 微调了母星的矿物生成算法，现在生成在海岸的矿物不再被掩埋
  + 修复了部分文本未被正确替换的问题

  + Removed recipes `Graphene (advanced-2)`, `Plasma refining (advanced)`, `Toxic liquid centrifugation` (affect save)
  + Adjusted ocean types of some planets (affect save)
  + Planets with special ocean types no longer spawn in the home system (affect save)
  + Removed item `Ethylene`, changed item `Polyethylene` to `Polypropylene` and modified recipe (affect save)
  + Adjusted special stacking logic for `Graphene (advanced)` recipe
  + Adjusted the pose of the mega pumping machine
  + Adjusted fissile fuel synthesis requirements (affect save)
  + Fine-tuned the home planet's mineral generation algorithm so that minerals generated on the coast are no longer
    buried
  + Fixed some text not being replaced correctly


- Experimental 0.1.6
  + 调整了大气采集站的速度
  + 调整了开局科技解锁状态
  + 修复了部分文本未被正确替换的问题

  + Adjusted the base speed of the atmospheric collection station
  + Adjusted tech unlock status of the opening game
  + Fixed the problem that some texts were not replaced correctly


- Experimental 0.1.5
  + 调整了大抽水机的耗电
  + 提高了大气采集站的基础速度
  + 添加了部分教程文本
  + 储液罐将使用科技解锁的最大堆叠层数输出物品
  + 修复了0.1.4测试版本的更新失误

  + Adjusted the power consumption of the mega pumping machine
  + Improved the base speed of the atmospheric collection station
  + Added some tutorial text
  + Tanks will output items using the maximum stacked layers by the tech
  + Fixed Experimental v0.1.4 update bugs


- Experimental 0.1.4
  + 修改设置项的修改堆积逻辑的影响范围为：除黄字标注外的化工/精炼/反应釜配方
  + 修复了虫洞科技不生效的bug
  + 调整了开局科技解锁状态

  + Changed the scope of setting item to modify stacking logic to chemical/refining/reactor recipes except those marked
  + Fixed the bug that the wormhole technology does not work
  + Adjusted tech unlock status of the opening game


- Experimental 0.1.3
  + 修复了位面熔炉无法复制设置的Bug
  + 提高与 `GalacticScale` mod的兼容性

  + Fixed a bug where dimensional smelters were unable to copy settings
  + Improve compatibility with `GalacticScale` mod


- Experimental 0.1.2
  + 移除光刻透镜
  + 添加配方 `粒子容器（高效）`
  + 调整部分配方的制造设备（制造台 -> 高精度装配线）
  + 下调位面熔炉的科技需求

  + Removed Photolithography Lens
  + Added recipe `Particle Container (High Efficiency)`.
  + Adjusted manufacturing equipment for some recipes (Fabrication Bench -> High Precision Assembly Line).
  + Downgraded tech requirements for dimensional furnaces


- v2.7.0-beta6 (Experimental 0.1.1)
  + 简化了`PBI`的合成路线
  + 提高了`合成氨`的速度
  + 提高了大抽水机的工作速度与耗电
  + 调整了部分配方的堆积逻辑

  + Simplified `PBI` synthesis route.
  + Increased the speed of `Ammonia Synthesis`
  + Improved the speed and power consumption of the mega pumping machine.
  + Adjusted stacking logic for some recipes


- v2.7.0-beta5 (Experimental 0.1.0) 森海之灵 | Forest Spirit
  + 重新设计塑料、科研矩阵、化学能燃料、石油化工的配方及对应科技、物品（影响存档）
    + 重新添加了`光子合并器`、`钛晶石`、`粒子容器`物品
    + 删除了`苯酚`、`二甲苯`、`氯苯`物品，转为新物品`苯`
    + 删除了`丙酮`、`甘油`物品，转为新物品`丙烯`
    + 简化了化学能燃料的配方
    + 简化了`先进机械组件`、`尖端机械组件`、`电磁涡轮`、`超级磁场环`的配方
    + 为`量子芯片`配方添加了`位面过滤器`需求
    + 芯片类配方的产物数量翻倍
    + 删除了`海洋排污`、`大气排污`、`化工技术革新`科技
    + 调整了`结构矩阵`、`信息矩阵`、`引力矩阵`的配方
    + 调整了`引力透镜`、`奇异物质`、`混凝土`的配方
    + 调整了`太阳帆`的配方
  + 为部分配方调整了特殊堆积逻辑
  + 调整了部分科技的前置科技需求
  + 下调了终极目标科技的哈希需求
  + 下调了部分建筑的配方原料需求
  + 调整了部分建筑的耗电量和制造速度
  + 修复了复合矩阵增产点数复制的问题
  + 修复了部分文本翻译不正确的问题
  + 修复了部分文本未被正确替换的问题
  + 在设置里添加了部分MOD设置的说明

  + Redesigned the recipes and corresponding technologies and items of plastic, research matrix, chemical energy fuel,
    and petrochemical (affect save)
    + Re-added `Photon Combiner`, `Titanium Crystal`, `Particle Container` items
    + Removed `Phenol`, `Xylene`, `Chlorobenzene` items, converted to new item `Benzene`
    + Removed `Acetone`, `Glycerol` items, converted to new item `Propylene`
    + Simplified the recipe of chemical energy fuel
    + Simplified the recipe of `Advanced Mechanical Components`, `Sophisticated Mechanical Components`, `Electromagnetic
      Turbine`, `Super Magnetic Ring`
    + Added `Dimensional Filter` requirement to the recipe of `Quantum Chip`
    + Doubled the output of chip recipes
    + Removed `Ocean Emission`, `Atmospheric Emission`, `Chemical Technology Innovation` technologies
    + Adjusted the recipe of `Structure Matrix`, `Information Matrix`, `Gravity Matrix`
    + Adjusted the recipe of `Graviton Lens`, `Strange Matter`, `Concrete`
    + Adjusted the recipe of `Ray Receiver`, `Solar Sail`, `Geothermal Power Plant`
  + Adjusted the special stacking logic of some recipes
  + Adjusted the prerequisite technology requirements of some technologies
  + Lowered the hash requirements of the ultimate goal technologies
  + Lowered the material requirements of some buildings
  + Adjusted the power consumption and manufacturing speed of some buildings
  + Fixed the problem of copying the production point of the composite matrix
  + Fixed the problem of incorrect translation of some texts
  + Fixed the problem that some texts were not replaced correctly
  + Added some MOD settings instructions in the settings


- v2.6.0 原子之心 | Atomic Heart
  + 修复与联机MOD的兼容性问题
  + 调整图标选择界面公式部分的显示
  + 裂变能源重做，缩短科技树，添加MOX燃料棒（影响存档）
  + 提高化学能燃料棒的热值
  + 提高巨型建筑的原料与科技需求（影响存档）
  + 调整部分配方的原料需求（影响存档）
  + 添加`裂变增效`、`先进推进`协调效果

  + Fix the compatibility problem with the multiplayer mod
  + Adjust the display of the formula part of the icon selection interface
  + Redo the fusion energy, shorten the technology tree, and add MOX fuel rod (affect the save)
  + Increase the heat value of the chemical energy fuel rod
  + Increase the material and technology requirements of the mega buildings (affect the save)
  + Adjust the material requirements of some recipes (affect the save)
  + Add `Fusion Enhancement` and `Advanced Propulsion` coordination effects


- v2.5.14
  + 修复已拆除的巨构传送带缓存未及时更新导致物品远程传送的问题
  + 修复`资源采掘`协调效果对`大气采集站`无效的问题
  + 修复`资源采掘`协调效果未在大矿机UI中显示的问题

  + Fix the problem of not updating the cache of dismantled mega buildings conveyor belts in time, causing material
    transfer unexpectedly
  + Fix the problem that the `Unlimited Resource Mining` coordination effect is invalid
    for `Atmospheric Collect Station`
  + Fix the problem that the `Unlimited Resource Mining` coordination effect is not displayed in the Mega Miner UI


- v2.5.13
  + 修复`活性纤维重组`配方无法解锁的问题

  + Fix the problem that the `Active biological fiber reassemble` recipe cannot be unlocked


- v2.5.12
  + 调整部分文案
  + `电磁轨道弹射器`和`垂直发射井`的速度减半
  + 新增配方：`活性纤维重组`、`处理器（极效）`
  + 调整`行星物流塔`的物流运输机的最大数量
  + 调整`聚乙烯（高效）`、`钨矿精炼`的原料需求数量
  + 重新加入硝酸海洋（仅影响新存档）
  + 调整气态巨星、冰巨星的大气成分（仅影响新存档）
  + 添加 `PlanetwideMining` mod 兼容补丁

  + Adjust some text
  + The speed of `Electromagnetic Orbit Launcher` and `Vertical Launching Silo` is halved
  + Add recipe: `Active biological fiber reassemble` and `Processor (advanced-2)`
  + Adjust the max drone number of `Planetary Logistics Station`
  + Adjust the material requirements of `Polyethylene (advanced)` and `Tungsten ore refining`
  + Re-add nitric acid ocean (only affect new save)
  + Adjust the atmospheric composition of the gas giant and ice giant (only affect new save)
  + Add `PlanetwideMining` mod compatibility patch


- v2.5.11
  + 调整`大气采集站`的基础速度
  + 优化建造/拆除`广播式能源塔`时的性能
  + 修复`水电解`配方大气排污效果未生效的问题
  + 调整`偏二甲肼燃料棒`的制造需求
  + 移除`火箭燃料`及其相关配方（仅影响新存档）
  + 在mod冲突时加入红字报错

  + Adjust base speed of `Atmospheric Collect Station`
  + Optimize the performance when building / dismantling `Broadcast energy Tower`
  + Fix the problem that the atmospheric emission effect of the `Water Electrolysis` recipe is not effective
  + Adjust the manufacturing requirements of `Methylamine Fuel Rod`
  + Remove `Rocket Fuel` and its related recipes (only affect new save)
  + Add red text error when mod conflict


- v2.5.10
  + 调整部分文案
  + 调整流速计的最大检测速度
  + 提高了飞行舱的拆除奖励
  + 大气排污效果加入`水电解`配方
  + 调整了TNM的配方
  + 修复了巨型建筑无法触发传送带物品选择界面的问题
  + （更多巨构）修复了多功能集成组件可被手动制造的问题

  + Adjust some text
  + Adjust the maximum speed of the Flow Monitor
  + Increase the dismantling reward of the Flyer
  + Atmospheric Emission effect includes the `Water Electrolysis` recipe
  + Adjust the recipe of TNM
  + Fix the problem that the Mega Buildings cannot trigger the conveyor belt item selection UI
  + (MoreMegaStructures) Fix the problem that the Multi-functional Integrated Component can be manually manufactured


- v2.5.9
  + 调整部分文案
  + 为`大气采集站`添加粒子效果
  + 修复了导致建造`广播式能源塔`时游戏报错的问题
  + 在建有`广播式能源塔`的星球上不再渲染电力范围

  + Adjust some text
  + Add particle effect to `Atmospheric Collect Station`
  + Fix the problem that raise errors when building `Broadcast energy Tower`
  + No longer render the power range on the planet with `Broadcast energy Tower`


- v2.5.8
  + 调整部分图标
  + 调整部分文案
  + 修复已拆除的巨构传送带缓存未及时更新的问题
  + 在`设置-杂项`中添加了一个选项，用于控制是否启用`大气排污`科技效果

  + Adjust some icons
  + Adjust some text
  + Fix the problem of not updating the cache of dismantled mega buildings conveyor belts in time
  + Add an option in the `Settings - Miscellaneous` to control whether to enable the `Atmospheric Emission` technology
    effect


- v2.5.7
  + 修复部分图标缺失的问题

  + Fix the problem of missing icons


- v2.5.6
  + 调整部分图标
  + 调整部分文案
  + 下调部分建筑的建造材料需求
  + 调整部分科技树
  + 调整物流塔的仓储上限和充能功率
  + 新增配方：甘油合成

  + Adjust some icons
  + Adjust some text
  + Downgrade the material requirements of some buildings
  + Adjust the some technologies
  + Adjust the storage capacity and charging power of Logistics Station
  + Add recipe: Glycerol Synthesis


- v2.5.5
  + 调整部分图标
  + 调整物品、配方选择界面的排列顺序
  + （更多巨构）调整`星际组装厂火箭`的制造需求
  + 调整大抽水机的制造时间
  + 调整`垂直发射井`的制造需求

  + Adjust some icons
  + Adjust the arrangement order of items and recipes
  + (MoreMegaStructures) Adjust the requirements of `Interstellar Assembly Plant Rocket`
  + Adjust the manufacturing time of the mega pump
  + Adjust the requirements of `Vertical Launching Silo`


- v2.5.4
  + 调整部分文案
  + 调整`矿物处理厂`的制造需求
  + 调整`矿物处理厂`、`人造恒星`、`裂变能源发电站`的制造时间
  + 调整`氦闪约束器`、`尖端机械组件`的图标
  + 添加`行星协调中心`科技

  + Adjust some text
  + Adjust the requirements of `Mineral Processing Plant`
  + Adjust the manufacturing time of `Mineral processor`, `Artificial Star`, `Fusion Power Station`
  + Adjust the icon of `Helium Flash Restrainer`, `Advanced Mechanical Components`
  + Add `Coordination Center` technology


- v2.5.3
  + 调整部分文案
  + 修复部分流体在储液罐中渲染不正确的问题
  + 为部分科技添加解锁奖励物品（高精度加工技术、星际物流系统、人造恒星、戴森球计划系列科技、巨型建筑系列科技、终极目标系列科技）

  + Adjust some text
  + Fix the problem of incorrect rendering of some fluids in tank
  + Add bonus items for some technologies (High Precision Processing Technology, Interstellar Logistics
    Technology, Artificial Star, Dyson Sphere Project series, Mega Building series, Ultimate Goal series)


- v2.5.2
  + 调整 `LDBTool` mod 缓存文件的生成逻辑，大幅提高mod加载速度（约减少50% MOD加载时间）
  + 提高与 `GalacticScale` mod的兼容性
  + `大气采集站`的建造间距与物流塔不再互相影响
  + `矩阵研究站`研究科技时分拣器可输入`通量矩阵`（不需要`信息矩阵`时）、`空间矩阵`（不需要`引力矩阵`时）和`宇宙矩阵粗坯`
    （不需要`宇宙矩阵`时）
  + 优化部分文案
  + 调整终极科技的哈希需求
  + 屏蔽异常提示（仍无法上传至银河系）

  + Adjust `LDBTool` mod cache file generation logic, greatly improve the mod loading performance (about -50% MOD
    loading time)
  + Improve compatibility with `GalacticScale` mod
  + The construction interval of `Atmospheric Collect Station` and the logistics no longer affect each other
  + Research Station can input `Flux Matrix` (when no `Information Matrix` is required), `Space Matrix` (when
    no `Gravity Matrix` is required) and `Universe Matrix roughcast` (when no `Universe Matrix` is required) when
    researching technology
  + Optimize some text
  + Adjust the hash requirement of the ultimate technologies
  + Block abnormal prompts (still cannot be uploaded to the galaxy)


- v2.5.1
  + 修复了`v2.5.0`版本导致的性能问题

  + Fix the performance problem caused by `v2.5.0` version


- v2.5.0 升格凝想 | Elevational Contemplations
  + 添加 `行星协调中心` ：可为星球添加数种增益效果
  + 添加 `DSPMoreRecipes` mod 兼容补丁
  + 修复了大抽水机的介绍不完整的问题
  + 修复了物质分解设施在断电时不会停止工作的问题
  + 修复了机甲自定义界面物品缺失的问题

  + Add `Coordination Center`: Add a variety of bonuses to the planet
  + Compatible with `DSPMoreRecipes` mod
  + Fix the problem that the introduction of Mega pump is incomplete
  + Fix the problem that the Recycling Factory will not stop working when power off
  + Fix the problem that the item is missing in the custom mecha UI


- v2.4.10
  + 修复了火力发电站燃料需求不正确的问题

  + Fix the problem that the fuel demand of the power plant is incorrect


- v2.4.9
  + 添加 `GalacticScale` mod 部分兼容补丁
  + 修复了`v2.4.6`版本导致的建筑工作时耗电量不正确的问题

  + Add compatibility patch for `GalacticScale` mod
  + Fix the problem that the power consumption of working assemblers since `v2.4.6`


- v2.4.8
  + 添加 `Bottleneck` mod 兼容补丁
  + 添加配置文件，允许设置`大气排污`科技是否出现在科技树中
  + 修复了部分文案问题

  + Compatible with `Bottleneck` mod
  + Add config file, allow to set whether Add `Atmospheric Emission` tech in tech tree
  + Fix a typo


- v2.4.7
  + 修复了未安装巨构MOD时的启动红字问题

  + Fix the problem when starting without MoreMegaStructure mod


- v2.4.6
  + 大幅提高了电解水配方的耗电量
  + 完成与巨构MOD的互相兼容，且加入了部分新配方

  + Hugely improved the power consumption when electrolyze water
  + Completed the compatibility with the MoreMegaStructure MOD and added some new recipes


- v2.4.5
  + 添加了MOD冲突提示与加载提示
  + 小幅提高了MOD兼容性

  + Added conflict tips and loading tips
  + Slightly improved compatibility


- v2.4.4
  + 修复文本错误

  + Fix text error


- v2.4.3
  + 修复了`大气采集站`不受`矿物利用`科技影响的Bug
  + 修复了部分情况下可能在物品选择界面无法选择`氮`的问题
  + 调整了`大气采集站`的基础工作速度与建造间隔
  + 调整了火箭的科技需求

  + Fixed the bug that `Atmospheric Collect Station` is not affected by `Mineral Utilization` technology
  + Fixed the bug that `Nitrogen` may not be selected in the item selection UI in some cases
  + Adjusted the base work speed and build interval of `Atmospheric Collecting Station`.
  + Adjusted the technology requirements of the rocket


- v2.4.2
  + 修复了与`BlueprintTweaks` mod的兼容性问题
  + 确定与`TheyComeFromVoid`、`GalacticScale`不兼容且无法修复，在加载上述mod时不会加载本mod

  + Fixed compatibility with `BlueprintTweaks` mod
  + Explicitly incompatible with `TheyComeFromVoid` and `GalacticScale`, will not load this when loading the above mods


- v2.4.1
  + 修复了二氧化碳还原配方需求错误的问题
  + 移除了戈壁星球的硝酸海洋（仅在新存档生效）
  + 修复了大气采集站可输入空间翘曲器的问题

  + Fixed the problem that the carbon dioxide reduction formula requirement was wrong
  + Removed the nitric acid ocean of Gobi planet (only effective in new archives)
  + Fixed the problem that the atmospheric collect station could input the space warper


- v2.4.0 风起天阑更新 | Windy update
  + 为类地星体添加星球大气类型和采集产出
  + 新建筑：大气采集站
  + 新科技：大气排污
  + 调整了部分配方（影响存档）
  + 新增了部分配方
  + 调整了部分物品的介绍文案
  + 调整了部分物品的热值
  + 调整了煤矿的数量和生成逻辑，现在大多数星球不会生成煤矿（仅在新存档生效）
  + 调整火力发电厂逻辑：除燃料棒以外的燃料需要含氧大气层
  + 修复了火力发电厂不正常的转化率

  + Add atmosphere type and output for terrestrial planets
  + New building: Atmosphere Collector
  + Add atmosphere pollution technology
  + Adjust some recipes (affect save)
  + Add some recipes
  + Adjust some item descriptions
  + Adjust some item heat value
  + Adjust the number and generation logic of coal mines. Most planets will not generate coal mines (only effective in
    new saves)
  + Adjust the logic of the power plant: the fuel other than the fuel rod needs the oxygen atmosphere layer
  + Fix the abnormal conversion rate of the power plant


- v2.3.5
  + 修复了旧版本巨型建筑蓝图加载出错的问题
  + 修复了巨型抽水机工作异常的问题

  + Fixed the problem of loading error of old version of Mega Building blueprint
  + Fixed the problem of abnormal operation of Mega Pump


- v2.3.4
  + 修复了巨型建筑加载出错的问题

  + Fixed the problem of loading Mega Buildings


- v2.3.3
  + 修复了新版本模型冲突的问题
  + 修复了合成器物品详情位置不正确的问题
  + 调整了部分科技的介绍文案
  + 调整了物流塔物品选择界面的位置
  + 添加系列物品：开发者日志01~11

  + Fixed the conflict with the new version model
  + Fixed the problem that the synthesis item details position is incorrect
  + Adjusted the introduction of some technologies
  + Adjusted the position of the logistics item selection UI
  + Added a series of items: Developer Log 01~11


- v2.3.2
  + 调整了混凝土的解锁科技

  + Adjusted the unlock technology of concrete


- v2.3.1
  + 修复了巨型建筑工程学不能被研究站研究的问题
  + 修复了载入v2.2.x存档时初始科技未解锁的问题

  + Fixed the problem that the Mega Building Engineering technology cannot be researched by station
  + Fixed the problem that the initial technology is not unlocked when loading the v2.2.x archive


- v2.3.0
  + 修复了复制未建成建筑时偶尔出现的报错
  + 调整了部分科技树

  + Fixed the error that occasionally occurred when copying the uncompleted building
  + Adjust some techs


- v2.2.9
  + 下调了量子芯片的科技需求
  + 调整了蓄电器和能量枢纽的输出功率与蓄电量
  + 调整了大多数星球的硅矿数量（仅在新存档生效）
  + 提高了母星的可燃冰矿物数量（仅在新存档生效）
  + 修复了蓝图中巨型建筑的增产剂效果无法正确复制的问题
  + 修复了选择传送带时显示高亮颜色不正确的问题

  + Adjusted the technology requirements of quantum chips
  + Adjusted the output power and storage capacity of capacitors and energy hubs
  + Adjusted the amount of silicon ore on most planets (only affects new game)
  + Increase the amount of NGH ore on the birth planet (only affects new game)
  + Fixed the problem that the production multiplier effect of the giant building in the blueprint could not be copied
    correctly
  + Fixed the problem that the highlight color was displayed incorrectly when selecting the conveyor belt


- v2.2.8
  + 修改了部分配方的时间和产出(总产出不变)

  + Changed the time and output of some recipes (No change in total output)


- v2.2.7
  + 修复巨型建筑输出原料的传送带速度达不到上限的问题
  + 修复巨型建筑输出的原料增产点数异常的问题

  + Fix the problem that the belt out from Mega Buildings cannot reach the speed limit
  + Fix the problem that the production point of raw materials output from Mega Buildings is abnormal


- v2.2.6
  + 修复巨型建筑在停止工作时接受的产物消失的Bug
  + 修改巨型建筑的原料传送带优先级为优先输出
  + 允许巨型建筑在停止工作时接受/输出物品

  + Fix the bug causes the items received disappears when Mega Buildings stops working
  + Modify the Mega Building's material conveyor belt priority to output first
  + Allow Mega Buildings to receive / output items when they stop working


- v2.2.5
  + 修复巨型建筑输出的原料增产点数消失的Bug

  + Fix a bug that causes the Mega Buildings raw material output point disappear


- v2.2.4
  + 调整了巨型抽水站的耗电与制作类型
  + 调整了氧的热值为900KJ
  + 允许巨型建筑输出原料

  + Adjust the power consumption and production type of the Mega Pump
  + Adjust the heat value of oxygen to 900KJ
  + Allow Mega Buildings to output raw materials


- v2.2.3
  + 添加巨型抽水站
  + 调整部分建筑的手动制造权限
  + 修复了一部分翻译错误

  + Add Mega Pump
  + Adjust some buildings to allow product manually
  + Fix some translation errors


- v2.2.2
  + 修复了巨型建筑与联机MOD的兼容问题
  + 修改了部分与实际不匹配的物品介绍、科技描述
  + 调整了部分科技的需求

  + Fixed the compatibility issues of the giant building with the online mod.
  + Modified some item descriptions and technology descriptions that do not match the actual ones
  + Adjusted the requirements of some technologies


- v2.2.1
  + 修复了图标选择界面不显示详细信息的Bug
  + 修改了部分与实际不匹配的物品介绍、科技描述

  + Fixed the bug that the icon selection interface does not show detailed information
  + Modified some item descriptions and technology descriptions that do not match the actual ones


- v2.2.0
  + `矿物处理厂`的原料需求调整为4`先进机械组件`，6`钛合金`
  + 添加配方：`石矿精炼`、`煤矿精炼`

  + Mineral processor raw material requirements adjusted to 4 advanced mechanical components, 6 titanium alloys
  + New recipe: `Stone refining` and `Coal refining`


- v2.1.9
  + 适配新版本
  + 调整巨型建筑的堆叠限制为30
  + 通量矩阵、空间矩阵和宇宙矩阵粗坯的配方不再可增产

  + Updated to the new version of DSP
  + Adjusted stack size for Mega Buildings to 30
  + Flux Matrix, Space Matrix and Universe matrix roughcast recipes are no longer allowed to be affected by Extra
    Products effect


- v2.1.8
  + 修复了配送运输机相关科技未及时更新的问题
  + 添加新巨型建筑：巨型粒子对撞机

  + Fixed the issue that the technology related to delivery transporters was not updated in time
  + Add Mega Building: Mega Particle Collider


- v2.1.7
  + 修复了有物质分解设施的存档读取时崩溃的问题（特别感谢ckcz提供的帮助）
  + 取消了物质分解设施返回沙土时的显示提示（防止刷屏）

  + Fixed the problem that archives with Recycling Factory could not be read properly (special thanks to ckcz for the
    help)
  + Cancel the display prompt when the Recycling Factory returns to the sand (to prevent screen flashing)


- v2.1.6
  + 修复了有物质分解设施的存档不能正常读取的问题
  + 修改了物质分解设施返回沙土的频率
  + 修改了煤焦油在储液罐内的渲染颜色

  + Fixed the problem that archives with Recycling Factory could not be read properly
  + Modified the frequency of returning sand from working Recycling Factory
  + Modified the rendering color of coal tar in the tank


- v2.1.5
  + 修复了巨型建筑不能正确粘贴配方的问题
  + 修复了巨型建筑的蓝图不能复制配方的问题
  + 修复了在不同星球上的巨型建筑传送带互相干扰的问题（可能需要重新配置巨型建筑传送带后手动存档）
  + 修改了模组保存时的数据格式（可能需要删除原有的.moddsv存档文件）

  + Fixed the problem that the recipes of Mega Buildings cannot be pasted correctly
  + Fixed the problem that the blueprints of Mega Buildings could not copy the recipes
  + Fixed the problem that the conveyor belts connect to Mega Buildings on different planets interfere with each
    other (may need to rebuild the conveyor belts and save game manually)
  + Modified the data format when saving game (may need to delete the original .moddsv file)


- v2.1.4
  + 修复了储液罐液体颜色渲染不正确的问题（特别感谢kremnev8提供的帮助）
  + 修复了传送带颜色不正确的问题（特别感谢kremnev8提供的帮助）
  + 修改了物品在传送带上的显示效果
  + 稳定矩阵和虚空矩阵更名为通量矩阵和空间矩阵

  + Fixed incorrect rendering of reservoir liquid colors (special thanks to kremnev8 for the help)
  + Fixed incorrect color of conveyor belt (special thanks to kremnev8 for the help)
  + Modified the display of items on the conveyor belt
  + Stable Matrix and Void Matrix renamed to Flux Matrix and Space Matrix


- v2.1.3
  + 修复了有机晶体不会出现在物品选择器的问题
  + 为稳定矩阵和虚空矩阵添加发光效果

  + Fixed issue where organic crystals would not appear in the item selector
  + Added glow effects to stable matrix and void matrix


- v2.1.2
  + 为母星添加了少量可燃冰矿（仅影响新存档）
  + 配方调整：
    + 微型粒子对撞机的原料需求调整为10先进机械组件，20钛合金，20超级磁场环，5量子芯片, 时间调整为10s
    + 卡西米尔晶体的原料需求减半并减少了石墨烯的需求
    + 粒子宽带配方的原料需求减半
    + 位面过滤器配方的卡西米尔晶体需求量由2个调整为1个
    + 奇异物质的配方类型由对撞机调整为制造台
    + 奇异物质的原料需求由2卡西米尔晶体、4重氢调整为1卡西米尔晶体、8重氢
    + 奇异物质（高效）的原料需求由1卡西米尔晶体、1超级磁场环调整为1金刚石、4重氢
    + 石油裂化产物调整为3乙烯、2氯苯、1甘油

  + Added a small amount of NGH ore to the birth planet (only affects new game)
  + Recipe adjustment:
    + Miniature Particle Collider raw material requirements adjusted to 10 advanced mechanical components, 20
      titanium alloys, 20 super-magnetic rings, 5 quantum chips, time adjusted to 10s
    + Halved raw material requirements for Casimir crystals and reduced graphene requirements
    + Halved raw material requirements for Particle Broadband recipe
    + The requirement for Casimir crystals in the Plane Filter recipe has been adjusted from 2 to 1.
    + Recipe type of Strange Matter adjusted from Collider to Fabrication Table
    + Adjusted raw material requirement for Strange Matter from 2 Casimir crystals and 4 Deuterium to 1 Casimir
      crystal and 8 Deuterium
    + Raw material requirement for Strange Matter (advanced) adjusted from 1 Casimir crystal and 1 Super Magnetic
      Ring to 1 Diamond and 4 Deuterium
    + Oil Cracking products adjusted to 3 ethylene, 2 chlorobenzene, 1 glycerin


- v2.1.1
  + 修复部分文本错误且翻译缺失的问题
  + 调整了大部分星球的硅石矿含量（仅影响新存档）

  + Fix the problem that some texts are wrong and translations are missing
  + Adjusted silica ore content of most planets (only affects new game)


- v2.1.0
  + 修复物流运输界面部分建筑、物品位置冲突的问题
  + 添加新配方：氯苯水解：氯苯 + 水 -> 苯酚 + 氢氯酸
  + 调整配方：石油裂化现在产出`1`氯苯(而不是`3`)
  + 调整配方：有机液体离心现在产出1`硫酸`(而不是`硝酸`)
  + 特性：戈壁星球添加硝酸海洋；海洋丛林海洋修改为盐水海洋

  + Fixed the problem of conflicting locations of some buildings and items in the Station UI
  + Added new recipe: chlorobenzene hydrolysis: chlorobenzene + water -> phenol + hydrochloric acid
  + Adjusted recipe: oil cracking now produces `1` chlorobenzene (instead of `3`)
  + Adjusted recipe: organic liquid centrifugation now yields 1 `sulfuric acid` (instead of `nitric acid`)
  + Characteristics: Gobi planet added nitric acid ocean; Ocean Jungle modified to salt water ocean

</details>
