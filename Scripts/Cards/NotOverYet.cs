using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using TsukiyukiMiyako.Scripts;
using TsukiyukiMiyako.Scripts.Powers;

namespace TsukiyukiMiyako.Scripts.Cards;

/// <summary>
/// 「还没结束」——0 费 / 技能 / 罕见 / 自身。[RABBIT]
///
/// 寂寞里的一次"续命"：获得 3 点能量，抽 2 张牌。
/// 它不是伤害牌，作用是把寂寞那一回合撑开——
/// 让你能在一回合里打出更多 RABBIT 牌（獠牙 / 离我远点 / 还能再打…）。
///
/// 0 费 + 3 能量 + 抽 2 看起来很夸张，但它是 RABBIT：
/// 只在寂寞里能打、带消耗，而且寂寞本身要吃掉 −3 力量 / −3 敏捷。
/// </summary>
[Pool(typeof(MiyakoCardPool))]
public sealed class NotOverYet : CustomCardModel
{
    // 0费 | 技能 | 罕见 | 自身
    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(3),
        new CardsVar(2)
    ];

    /// <summary>消耗 + RABBIT —— 项目规则：只可在寂寞下打出的牌一律带消耗。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust,
        MyKeywords.Rabbit
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<LonelinessPower>()
    ];

    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    public NotOverYet() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    /// <summary>仅在寂寞（羁绊为 0 或负数）状态下可打出。</summary>
    protected override bool IsPlayable =>
        Owner != null
        && Owner.Creature.GetPowerAmount<LonelinessPower>() > 0;

    /// <summary>满足条件时金光高亮。</summary>
    protected override bool ShouldGlowGoldInternal => IsPlayable;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade()
    {
        // 3 → 4 能量（抽牌数不变）
        DynamicVars.Energy.UpgradeValueBy(1m);
    }
}
