# 临时改动交接（2026-11-09）

> 给下一个对话：下面这些是**临时 / 开发用**内容，**不要擅自删除**。
> 用户会明确说哪些要删；删之前先确认。
>
> 正式版 v2.1.0 已经上传创意工坊（ID `3758867944`），
> 这些临时遗物/卡牌/卡池是**发布之后**在本地开发版追加的，
> **不在** 2.1.0 的 Workshop 构建里。
>
> **2026-11-13**：临时内容已恢复到本地工作区（未提交）；「术式节流」已删除，不再恢复。
>
> **2026-11-24 更新**：临时内容不再靠 `MIYAKO_DEV` 编译开关（flag 已移除），
> 改由游戏内 BaseLib 配置页「版本设置 → 模组版本 = 测试版」控制，
> 见 `MiyakoModCode/Config/MiyakoModConfig.cs`。同一个 DLL 正式版 / 测试版都能用。
> 下面的文件清单、玩法规则仍然有效。

---

## 1. 临时遗物：术式熔断

- 文件：[`Scripts/Relics/TechniqueFuse.cs`](../Scripts/Relics/TechniqueFuse.cs)
- 本地化：`relics.json` 里的
  `TSUKIYUKIMIYAKO-TECHNIQUE_FUSE.title / .description / .flavor`
- 注册：`[Pool(typeof(MiyakoRelicPool))]`，`RelicRarity.Common`
- 行为（2026-11-13 改）：
  - 每回合内，按「连续不同的牌」计数（连续同名不计数）；
  - 由其他牌 / 效果**自动打出**的牌不计数（只算玩家手动打出的那一张）；
  - 前 15 张不触发；
  - 超过 15 张后：每 4 张 → 孢子心灵青春版；每 7 张 → 笨拙；每 11 张 → 执迷青春版；
  - 生成方式照「永世沙漏 · 凋萎存在」：优先用 `CardPileCmd.AddToCombatAndPreview` 塞手牌；
  - 同时到多张时优先执迷 > 笨拙 > 孢子；手牌满 / 多出来的牌塞抽牌堆顶（不再自动进弃牌堆）；
  - 超过 50 张后：每 5 张用 `RunState.Rng.CombatCardSelection` 随机弃 1 张手牌（状态、诅咒除外）；
  - 遗物图标旁显示计数器（`ShowCounter` / `DisplayAmount`，同「钢笔尖」），显示本回合累计计数；
  - 可反复触发；**不**强制结束回合。
- 依赖：`SporeMindLite`、`ObsessionLite`、`TechniqueFuseCardPool`、基础游戏 `Clumsy`。

## 2. 临时卡：孢子心灵青春版

- 文件：[`Scripts/Cards/SporeMindLite.cs`](../Scripts/Cards/SporeMindLite.cs)
- 本地化：`cards.json` 里的 `TSUKIYUKIMIYAKO-SPORE_MIND_LITE.title / .description`
- 1 费 / **Status** / Status；关键词 **虚无 + 消耗**；本身无效果。
- `shouldShowInCardLibrary = true`；`[Pool(typeof(TechniqueFuseCardPool))]`
- 删除时注意：它和 `TechniqueFuse` 的生成逻辑绑定。

## 3. 临时卡：执迷青春版

- 文件：[`Scripts/Cards/ObsessionLite.cs`](../Scripts/Cards/ObsessionLite.cs)
- 本地化：`cards.json` 里的 `TSUKIYUKIMIYAKO-OBSESSION_LITE.title / .description / .flavor`
- 0 费 / **Status** / Status；关键词 **虚无 + 消耗**。
- 效果：只要这张牌在手牌中，你无法打出其他牌（`ShouldPlay` 逻辑照原版 `Enthralled`）；
  可以 0 费主动打掉（消耗），不打则回合结束时虚无消耗。
- `shouldShowInCardLibrary = true`；`[Pool(typeof(TechniqueFuseCardPool))]`

## 4. 临时卡池

- 文件：[`MiyakoModCode/Character/TechniqueFuseCardPool.cs`](../MiyakoModCode/Character/TechniqueFuseCardPool.cs)
- `IsShared = true`、`SeenByDefault = true`、`DeckEntryCardColor`、`IsColorless = false`
- **重要：不要重写 `GenerateAllCards` 去调用 `ModelDb.Card<T>()`。**
  上一版这样写会在模型/卡池初始化时无限递归，导致**生成卡牌时直接卡死**（单人也卡，控制台也生成不了）。
  `[Pool]` 特性已经负责注册卡牌，和所有 Miyako 卡牌一致。
- 卡池删除时，两张临时卡的 `[Pool]` 也要一起处理（或把卡改到别的池）。

---

## 5. 本次已知问题 / 待验证

1. **生成卡牌卡死**：根因是 `GenerateAllCards` 递归，已删除该重写。
   - 需要 rebuild 后验证：术式熔断生成、控制台 `card` 生成是否都正常。
   - 如果还卡，下一个嫌疑是遗物在 `AfterCardPlayed` 里加牌的时序；
     可把生成挪到卡牌结算完成之后（例如延迟到下一次出牌/回合开始）。
2. **百科大全看不到青春版**：
   - 已设 `shouldShowInCardLibrary = true`、卡池 `IsShared = true`、`SeenByDefault = true`。
   - 如果 rebuild 后仍不显示，可把两张卡的 `[Pool]` 改到基础游戏的 `StatusCardPool`，
     **不要**恢复 `GenerateAllCards`。
3. **联机不同步**（未确认是 Miyako 代码问题）：
   - 最近两份 RitsuLib 报告都是 `loadedMods.count: local=7; remote=9`；
   - 主机多 `DpsMeterMod`（3822860194）+ `BloodCheck`（3821512656）；
   - 两边 Miyako 都标 `2.1.0`，但可能是**不同 DLL**（版本号没变）；
   - 卡牌结算落点分叉：`速燃` / `束缚-蓄力` 在主机留在 `Play`，客户端进了 `Discard`；
   - 先让两边 Mod 集合、BaseLib 来源、Miyako DLL 完全一致，再判断是不是 Mod 代码问题。
4. **控制台生成**：用户试过控制台生成卡住；先验证第 1 条修复后的 rebuild。

---

## 6. 未提交改动一览（git status）

**修改（M）**

- `Scripts/Cards/ImFine.cs`（+3/+3 → +4/+4）
- `Scripts/Cards/PleaseProtectMe.cs`（12 格挡/2 羁绊 → 9/1）
- `Scripts/Cards/RabbitFang.cs`（失血 10 → 6）
- `Scripts/Cards/StayAway.cs`（2 费 → 1 费；升级去掉消耗）
- `Scripts/Powers/LonelinessPower.cs`（进寂寞抽 2；每 2 次伤害回 1）
- `Scripts/Powers/SenseiPower.cs`（注释用词）
- `Tsukiyuki Miyako.json`（2.0.0 → 2.1.0）
- `localization/zhs/cards.json`、`powers.json`、`relics.json`
- `docs/HANDOFF.md`、`docs/design-notes.md`

**新增（??，正式内容）**

- `Scripts/Cards/AlwaysThere.cs`、`BestDefense.cs`、`RegainSpirit.cs`、`NotOverYet.cs`、`TemporaryDistance.cs`
- `Scripts/Powers/AlwaysTherePower.cs`、`BestDefensePower.cs`、`BondReturnPower.cs`、`PleaseProtectMePower.cs`
- `CHANGELOG_v2.1.0.md`
- 5 张卡图 + 3 组能力图标（`images/cards/*`、`images/powers/*`、`images/powers/big/*`）

**新增（??，临时内容）**

- `Scripts/Relics/TechniqueFuse.cs`（`TechniqueThrottle` 已删除，不再恢复）
- `Scripts/Cards/SporeMindLite.cs`、`Scripts/Cards/ObsessionLite.cs`
- `MiyakoModCode/Character/TechniqueFuseCardPool.cs`

**杂项 / 可清理**

- `Scripts/Cards/CanStillFight.cs.uid`（旧卡改名为 `RegainSpirit` 的残留 .uid）
- `ritsulib_state_divergence_*`（联机排错报告，可删/忽略）
- `tmp/`（本地临时日志）
- `SpineGodotExtension4.5.1/windows/~libspine_godot.windows.editor.x86_64.dll`（构建产物）

---

## 7. 删除清单（等用户确认后再执行）

要删临时内容时，按这个清单：

1. 文件：
   - `Scripts/Relics/TechniqueFuse.cs`
   - `Scripts/Cards/SporeMindLite.cs`
   - `Scripts/Cards/ObsessionLite.cs`
   - `MiyakoModCode/Character/TechniqueFuseCardPool.cs`
2. 本地化：
   - `relics.json`：`TSUKIYUKIMIYAKO-TECHNIQUE_FUSE.*`
   - `cards.json`：`TSUKIYUKIMIYAKO-SPORE_MIND_LITE.*`、`TSUKIYUKIMIYAKO-OBSESSION_LITE.*`
3. 检查残留：
   - `grep -r "TechniqueFuse|SporeMindLite|ObsessionLite"` 应无结果
4. **不要动 v2.1.0 的正式内容**（五张新卡、寂寞改动、平衡调整、卡图/图标）。
