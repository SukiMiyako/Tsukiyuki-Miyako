using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using Tsukiyuki_Miyako.MiyakoModCode.Relics;
using TsukiyukiMiyako.Scripts.Cards;

namespace TsukiyukiMiyako.Scripts.Relics;

/// <summary>
/// 【临时 / 开发用】术式熔断 —— 只在测试版出现（BaseLib 配置页「模组版本 = 测试版」）。
///
/// 规则：
///   · 每回合内，前 15 张牌不触发；
///   · 超过 15 张后，每 4 张：孢子心灵青春版；每 7 张：笨拙；每 11 张：执迷青春版；
///   · 生成方式照「永世沙漏 · 凋萎存在」：用 AddToCombatAndPreview 建牌并直接塞手牌；
///   · 一次触发同时到多张时，按「执迷 &gt; 笨拙 &gt; 孢子」优先占手牌位；
///   · 手牌已满 / 多出来的牌改塞抽牌堆顶，避免被 CardPileCmd.Add 自动丢进弃牌堆；
///   · 超过 50 张后，每 5 张随机弃 1 张非状态 / 非诅咒手牌；
///   · 由其他牌 / 效果自动打出的牌不计数（只算玩家手动打出的那一张）；
///   · 连续打出相同的牌不计数。
///
/// 计数器只记"打出了多少张牌"（按 CardModel.Id.Entry 判断是否同一张牌），
/// 每回合开始清零；多人下各自只统计自己打出的牌。
/// </summary>
[Pool(typeof(MiyakoRelicPool))]
public sealed class TechniqueFuse : MiyakoModRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    /// <summary>在遗物图标旁显示计数器（同「钢笔尖」）。</summary>
    public override bool ShowCounter => true;

    /// <summary>计数器显示本回合累计计数（含 15 / 50 两个阈值）。</summary>
    public override int DisplayAmount => _count;

    /// <summary>本回合已计数的出牌数。</summary>
    private int _count;

    /// <summary>上一张被计数的牌的 entry，用来跳过连续同名牌。</summary>
    private string? _lastCardEntry;

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == base.Owner)
        {
            _count = 0;
            _lastCardEntry = null;
            InvokeDisplayAmountChanged();
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 只统计遗物拥有者自己打出的牌
        if (cardPlay.Card.Owner != base.Owner)
        {
            return;
        }

        // 由其他牌 / 效果自动打出的牌不计数：
        // 例：打出一张"打出抽牌堆顶一张牌"的牌，只算手动打出的那一张。
        if (cardPlay.IsAutoPlay)
        {
            return;
        }

        string entry = cardPlay.Card.Id.Entry;

        // 连续打出相同的牌 → 不计数
        if (_lastCardEntry == entry)
        {
            return;
        }

        _lastCardEntry = entry;
        _count++;
        InvokeDisplayAmountChanged();

        // 超过 15 张后进入"熔断计数"：
        // 每 4 张 → 孢子心灵青春版；每 7 张 → 笨拙；每 11 张 → 执迷青春版。
        if (_count > 15)
        {
            int extra = _count - 15;

            // 按优先级依次塞：执迷 > 笨拙 > 孢子。
            // 手牌只剩一个空位时，优先让最强的执迷进手牌，剩下的进抽牌堆。
            if (extra % 11 == 0)
            {
                await AddStatusCard<ObsessionLite>();
            }

            if (extra % 7 == 0)
            {
                await AddStatusCard<Clumsy>();
            }

            if (extra % 4 == 0)
            {
                await AddStatusCard<SporeMindLite>();
            }
        }

        // 第二层：超过 50 张后，每 5 张随机弃掉 1 张非状态 / 非诅咒手牌。
        // 随机数必须走同步的 RunState.Rng.CombatCardSelection，不能用 System.Random。
        if (_count > 50 && (_count - 50) % 5 == 0)
        {
            IEnumerable<CardModel> candidates = PileType.Hand.GetPile(base.Owner).Cards
                .Where(c => c.Type != CardType.Status && c.Type != CardType.Curse);
            CardModel? discarded = base.Owner.RunState.Rng.CombatCardSelection.NextItem(candidates);

            if (discarded != null)
            {
                Flash();
                await CardCmd.Discard(choiceContext, discarded);
            }
        }
    }

    /// <summary>
    /// 按「永世沙漏 · 凋萎存在」的写法生成一张状态牌：
    /// 优先塞手牌（AddToCombatAndPreview 负责建牌、入堆和预览）；
    /// 手牌已满时改塞抽牌堆顶，避免被 CardPileCmd.Add 自动改投弃牌堆。
    /// </summary>
    private async Task AddStatusCard<T>() where T : CardModel
    {
        Flash();

        // 手牌位必须逐张判断：一次触发可能同时到多张（例如 28 = 4×7）。
        bool handHasRoom = PileType.Hand.GetPile(base.Owner).Cards.Count < CardPile.MaxCardsInHand;
        PileType pile = handHasRoom ? PileType.Hand : PileType.Draw;

        // 手牌内的位置无所谓；抽牌堆用堆顶，保证下一抽就能见到。
        CardPilePosition position = handHasRoom ? CardPilePosition.Bottom : CardPilePosition.Top;

        await CardPileCmd.AddToCombatAndPreview<T>(base.Owner.Creature, pile, 1, base.Owner, position);
    }
}
