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
/// 「进攻就是最好的防守」——1 费 / 能力 / 罕见 / 自身。
///
/// 在[寂寞]中造成攻击伤害时，回复伤害的 10% 生命。
/// 这是寂寞流唯一一条"不靠格挡"的续航轴：不碰敏捷、不碰格挡，
/// 用输出换血 —— 寂寞越深越防不住，但打得越狠回得越多。
///
/// 结算逻辑见 <see cref="BestDefensePower"/>：只认自己的攻击伤害，
/// 小数会累积，多段小伤害不会被逐段四舍五入吃掉。
/// </summary>
[Pool(typeof(MiyakoCardPool))]
public sealed class BestDefense : CustomCardModel
{
    // 1费 | 能力 | 罕见 | 自身
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<BestDefensePower>(10m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BestDefensePower>(),
        HoverTipFactory.FromPower<LonelinessPower>()
    ];

    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    public BestDefense() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        await PowerCmd.Apply<BestDefensePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[nameof(BestDefensePower)].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 10% → 15%
        DynamicVars[nameof(BestDefensePower)].UpgradeValueBy(5m);
    }
}
