using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Tsukiyuki_Miyako.MiyakoModCode.Cards;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using TsukiyukiMiyako.Scripts;
using TsukiyukiMiyako.Scripts.Powers;

namespace TsukiyukiMiyako.Scripts.Cards;

/// <summary>
/// 「暂时的距离」——0 费 / 技能 / 普通 / 自身。
///
/// **一张无损的寂寞入口**：把当前所有[师生羁绊]交出去（归零 → 进入寂寞），
/// 下回合开始时原数返还。于是进寂寞的代价不再是"永久失去保护伞"，
/// 而只剩这一回合的 −力量 / −敏捷。
///
/// 为什么需要它：现有入口牌（感谢老师 / 光明正大的偷看 …）都是真的把羁绊花掉，
/// 而寂寞不会自然结束 —— 玩家进去了、又抽不到出口，就卡死在里面。
/// 这张牌把"进"变成一笔可以无损撤销的账，RABBIT 牌才敢抓。
///
/// 返还不是"获得羁绊"：`BondReturnPower` 里 applier / cardSource 都传 null，
/// 所以不会触发星空奇迹（+1）、温柔依赖症（+能量）、与你共赏夜景（+弹夹）。
///
/// 升级：抽 1 张牌。**不增加返还量** —— 那会变成每回合净赚羁绊的引擎。
/// </summary>
[Pool(typeof(MiyakoCardPool))]
public sealed class TemporaryDistance : CustomCardModel
{
    // 0费 | 技能 | 普通 | 自身
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SenseiPower>(),
        HoverTipFactory.FromPower<LonelinessPower>(),
        HoverTipFactory.FromPower<BondReturnPower>()
    ];

    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    public TemporaryDistance() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    /// <summary>
    /// 只在有羁绊可交的时候能打；羁绊已经是 0 或负数时这张牌没有意义。
    ///
    /// 例外：被 <see cref="BondCards"/> 判为"空放"时（别的角色没有羁绊体系）仍允许打出 ——
    /// 作者定的规则是"红字 + 照常吃能量 + 无效果"，不是点不动。
    /// </summary>
    protected override bool IsPlayable =>
        Owner != null
        && (!BondCards.ShouldWork(this) || Owner.Creature.GetPowerAmount<SenseiPower>() > 0);

    /// <summary>满足条件时金光高亮（原版 GrandFinale 的写法）。</summary>
    protected override bool ShouldGlowGoldInternal => IsPlayable;

    /// <summary>
    /// 别的角色没有羁绊体系时整张牌空放（规则见 <see cref="BondCards"/>）：
    /// 红字提示，打出照常吃能量，但什么都不发生。
    /// </summary>
    protected override bool ShouldGlowRedInternal => !BondCards.ShouldWork(this);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 别的角色没有羁绊体系（且卡组里没有 RABBIT 牌）→ 整张牌空放，见 BondCards
        if (!BondCards.ShouldWork(this))
        {
            return;
        }

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        int bond = Owner.Creature.GetPowerAmount<SenseiPower>();
        if (bond > 0)
        {
            // 1) 全部交出去：羁绊归零 → SenseiPower.AfterPowerAmountChanged 挂上寂寞
            await PowerCmd.Apply<SenseiPower>(
                choiceContext,
                Owner.Creature,
                -bond,
                Owner.Creature,
                this);

            // 2) 记账：下回合抽牌前原数返还（BondReturnPower.BeforeHandDraw）
            await PowerCmd.Apply<BondReturnPower>(
                choiceContext,
                Owner.Creature,
                bond,
                Owner.Creature,
                this);
        }

        // 升级：抽 1 张牌 —— 0 费入口不该再让你亏一张手牌
        if (IsUpgraded)
        {
            await CardPileCmd.Draw(choiceContext, 1, Owner);
        }
    }
}
