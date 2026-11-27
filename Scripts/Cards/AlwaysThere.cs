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
/// 「我知道，您一直都在」——1 费 / 技能 / 稀有 / 自身。[RABBIT]
///
/// 接下来 5 回合，每回合开始回复 5 点生命；期间无法获得师生羁绊。
///
/// 设计定位：血条是资源。这张是"用 5 回合的羁绊封锁换 25 点持续回血"——
/// 不是一口拉满，而是把血条变成一条会回弹的线：短战斗吃不满，长战斗才回本。
/// 因为封了羁绊，5 回合内也退不出寂寞，这 5 回合真的没有格挡。
///
/// 升级：每回合回复 5 → 7（总 25 → 35）。
/// </summary>
[Pool(typeof(MiyakoCardPool))]
public sealed class AlwaysThere : CustomCardModel
{
    // 1费 | 技能 | 稀有 | 自身
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new HealVar(5m)
    ];

    /// <summary>消耗 + RABBIT —— 项目规则：只可在寂寞下打出的牌一律带消耗。</summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust,
        MyKeywords.Rabbit
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<AlwaysTherePower>(),
        HoverTipFactory.FromPower<LonelinessPower>(),
        HoverTipFactory.FromPower<SenseiPower>()
    ];

    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    public AlwaysThere() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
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

        // 挂上持续状态：Amount = 每回合回复量，内部计时 5 回合、期间封住羁绊获取
        var power = await PowerCmd.Apply<AlwaysTherePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars.Heal.BaseValue,
            Owner.Creature,
            this);

        power?.ResetDuration();
    }

    protected override void OnUpgrade()
    {
        // 每回合回血 5 → 7（总 25 → 35）
        DynamicVars.Heal.UpgradeValueBy(2m);
    }
}
