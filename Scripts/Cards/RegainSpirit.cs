using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using TsukiyukiMiyako.Scripts;
using TsukiyukiMiyako.Scripts.Powers;

namespace TsukiyukiMiyako.Scripts.Cards;

/// <summary>
/// 「重振精神」——1 费 / 技能 / 罕见 / 自身。[RABBIT]
///
/// 本回合获得 5 点力量。走现成的 <see cref="TemporaryStrengthUpPower"/>：
/// 给的是真力量（参与伤害结算），回合结束时自动归还，不留后遗症。
///
/// 和獠牙的区别：
///   獠牙 = 0 费、+10 力量，但失 6 血、−5 敏捷、永久脆弱，还送一张清扫；
///   这张 = 1 费、+5 力量、只给本回合，基础带消耗、升级去掉消耗。
/// 所以它是"没有獠牙时"的普通档爆发，不会抢獠牙的位置。
///
/// 升级：去掉消耗（不加力量）—— 进寂寞总得有一张能反复打的输出件。
/// </summary>
[Pool(typeof(MiyakoCardPool))]
public sealed class RegainSpirit : CustomCardModel
{
    // 1费 | 技能 | 罕见 | 自身
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>(5m)
    ];

    /// <summary>基础带消耗；升级由 <see cref="OnUpgrade"/> 去掉（不加力量）。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust,
        MyKeywords.Rabbit
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TemporaryStrengthUpPower>(),
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<LonelinessPower>()
    ];

    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    public RegainSpirit() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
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

        await PowerCmd.Apply<TemporaryStrengthUpPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StrengthPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 去掉消耗，不加力量 —— 让寂寞里有一张能反复打的输出件
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
