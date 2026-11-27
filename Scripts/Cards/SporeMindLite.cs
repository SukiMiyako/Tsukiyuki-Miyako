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
/// 【临时 / 开发用】孢子心灵青春版 —— 模仿「孢子心灵」：
/// 1 费诅咒，本身没有效果，消耗；额外带「虚无」，回合结束时自动消耗。
/// 只由术式熔断生成，不参与奖励/随机生成；只有测试版才注册。
/// </summary>
[Pool(typeof(TechniqueFuseCardPool))]
public sealed class SporeMindLite : CustomCardModel
{
    // 1费 | 状态 | 状态 | 无目标
    private const int energyCost = 1;
    private const CardType type = CardType.Status;
    private const CardRarity rarity = CardRarity.Status;
    private const TargetType targetType = TargetType.None;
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

    // 只有测试版才注册进卡池；正式版下这张卡不存在。
    public SporeMindLite() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary,
        autoAdd: MiyakoModConfig.IsBeta)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 打出去只是为了把它消耗掉，本身没有额外效果。
        return Task.CompletedTask;
    }
}
