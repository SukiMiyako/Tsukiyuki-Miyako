using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using TsukiyukiMiyako.Config;

namespace TsukiyukiMiyako.Scripts.Cards;

/// <summary>
/// 【临时 / 开发用】执迷青春版（状态牌）—— 模仿「执迷」的效果：
/// 只要这张牌在手牌中，你无法打出其他牌。
///
/// 带「虚无」+「消耗」：0 费可以主动打掉，否则回合结束时虚无消耗。
/// 只由术式熔断生成，不参与奖励/随机生成；只有测试版才注册。
/// </summary>
[Pool(typeof(TechniqueFuseCardPool))]
public sealed class ObsessionLite : CustomCardModel
{
    // 0费 | 状态 | 状态 | 自身
    private const int energyCost = 2;
    private const CardType type = CardType.Status;
    private const CardRarity rarity = CardRarity.Status;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public override int MaxUpgradeLevel => 0;

    public override bool CanBeGeneratedByModifiers => false;

    /// <summary>
    /// 正式版下这张卡不属于任何卡池；万一它已经躺在（切换版本前留下的）存档里，
    /// 也必须有池子才能画出来，所以回落到原版状态牌池。
    /// </summary>
    public override CardPoolModel Pool =>
        MiyakoModConfig.IsBeta ? base.Pool : ModelDb.CardPool<StatusCardPool>();

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Ethereal,
        CardKeyword.Exhaust
    ];

    /// <summary>
    /// 在手牌中时锁住其他牌；自己与自动打出不受影响。
    /// 逻辑照原版「执迷」（Enthralled）。
    /// </summary>
    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card.Owner != base.Owner)
        {
            return true;
        }

        CardPile? pile = base.Pile;
        if (pile == null || pile.Type != PileType.Hand)
        {
            return true;
        }

        if (card is ObsessionLite)
        {
            return true;
        }

        if (autoPlayType != AutoPlayType.None)
        {
            return true;
        }

        return false;
    }

    // 只有测试版才注册进卡池；正式版下这张卡不存在。
    public ObsessionLite() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary,
        autoAdd: MiyakoModConfig.IsBeta)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 打出去只是为了把它消耗掉，本身没有额外效果。
        return Task.CompletedTask;
    }
}
