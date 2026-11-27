using System.Linq;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using TsukiyukiMiyako.Scripts;

namespace Tsukiyuki_Miyako.MiyakoModCode.Cards;

/// <summary>
/// 「消耗羁绊」类卡牌是否应该正常结算。
///
/// 规则（作者定）：
///   · **宫子本人永远生效**（哪怕卡组里一张 RABBIT 牌都没有）；
///   · **别的角色只有身上带任意【RABBIT】牌时才生效**，否则整张牌空放：
///     卡面红字提示，照常消耗能量，但什么都不发生。
///     （"身上"= 战斗中所有牌堆 + 主卡组，见下方 ShouldWork 的注释；控制台现加的牌也算。）
///
/// 为什么要拦：别的角色没有羁绊体系，这类牌会把 <c>SenseiPower</c> 扣成负数 →
/// `SenseiPower.AfterPowerAmountChanged` 直接挂上[寂寞]（每层 −1 力量/−1 敏捷，而且不会自然消退），
/// 代价过大。RABBIT 牌是唯一能从寂寞里兑现收益的一套，所以拿它当
/// "这人是不是真的在玩羁绊流"的判据。
///
/// 只用于**消耗羁绊**的牌（帮大忙了！老师！ / 得寸进尺 / 像你这样的大人…… /
/// 光明正大的偷看 / 浪间牵念 / 与你一起 / 暂时的距离）。
/// 获得羁绊的牌照常生效，不要接这个判断。
/// </summary>
public static class BondCards
{
    /// <summary>这张牌在当前持有者身上是否应该正常结算。</summary>
    public static bool ShouldWork(CardModel card)
    {
        // 图鉴 / 奖励预览 / 变形预览渲染的是 canonical 卡：读 Owner 会抛 CanonicalModelException。
        // canonical 卡不参与判断，按"正常"处理。
        if (!card.IsMutable)
        {
            return true;
        }

        return ShouldWork(card.Owner);
    }

    /// <summary>这个玩家是否应该正常结算羁绊效果。</summary>
    public static bool ShouldWork(Player owner)
    {
        if (owner.Character is MiyakoMod)
        {
            return true;
        }

        // 别的角色：手上/牌堆里带【RABBIT】牌才生效。
        //
        // ★ 必须用 Player.Piles 而不是 Player.Deck：
        //    Deck 是**主卡组**，战斗里打的是克隆牌；控制台 `card ...` 加到手上的牌、
        //    以及战斗中途生成的牌都不会进主卡组 —— 只查 Deck 的话这些情况永远判 false，
        //    表现就是"局内不实时生效"。
        //    Piles = 战斗中的全部牌堆（手牌/抽牌/弃牌/消耗/出牌）+ 主卡组，战斗外只有主卡组。
        return owner.Piles.Any(pile => pile.Cards.Any(IsRabbitCard));
    }

    private static bool IsRabbitCard(CardModel card) =>
        card.CanonicalKeywords.Contains(MyKeywords.Rabbit);
}
