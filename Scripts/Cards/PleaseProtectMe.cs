using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using TsukiyukiMiyako.Scripts;
using TsukiyukiMiyako.Scripts.Powers;

namespace TsukiyukiMiyako.Scripts.Cards;

/// <summary>
/// 「请你守护着我哦」——1 能量 / 技能 / 普通 / 自身。
///
/// 获得 9 点格挡，并**立即**获得 1 层羁绊。
///
/// 定位：Common 档的羁绊来源 —— 之前整个 Common 层**一张产出羁绊的牌都没有**
/// （只有「帮大忙了！老师！」「得寸进尺」「像你这样的大人……」这些消耗方），
/// 而前三场抽到的几乎都是 Common，导致羁绊攒不起来、
/// 「那片星空，名为奇迹」「温柔依赖症」这些放大器前期空转。
///
/// 历史：早期版本是「12 格挡 + 到下一回合没掉血才给 2 层羁绊」（带一个延迟结算 power）。
/// 现在改成**即时、小额、稳定**：羁绊当场到账，可以当回合就吃到放大器，
/// 也不用再为它维持一个只服务一次结算的状态。
/// </summary>
[Pool(typeof(MiyakoCardPool))]
public sealed class PleaseProtectMe : CustomCardModel
{
    // 1费 | 技能 | 普通 | 自身
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(9m, ValueProp.Move),
        new PowerVar<SenseiPower>(1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SenseiPower>(),
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    public PleaseProtectMe() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        // 1) 先举盾
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);

        // 2) 立即获得羁绊（不再延迟到下回合，所以不需要额外的 power）
        await PowerCmd.Apply<SenseiPower>(
            choiceContext,
            base.Owner.Creature,
            base.DynamicVars["SenseiPower"].BaseValue,
            base.Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // 格挡 9 → 12（羁绊层数不变）
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}
