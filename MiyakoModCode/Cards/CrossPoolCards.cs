using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using TsukiyukiMiyako.Scripts;

namespace Tsukiyuki_Miyako.MiyakoModCode.Cards;

/// <summary>
/// 跨卡池取「宫子的牌」的公用入口（配备 / 小队支援）。
///
/// 背景：这些牌全部注册在宫子自己的 <c>MiyakoCardPool</c> 里。原先的生成器一律写成
/// <c>owner.Character.CardPool.GetUnlockedCards(...)</c> —— 别的角色拿到「军备箱」这类生成牌时，
/// 他/她的卡池里一张都筛不出来，结果就是空集合；而 public-beta 26625880 的
/// <c>CardFactory.GetForCombat</c> 在候选为空时会 <c>rng.NextItem(空)</c> 拿到 null、
/// 再 <c>CreateCard(null)</c> 抛异常，表现就是「牌打出去了，但什么都没发生」。
///
/// 这里改成扫**全部卡池**再按关键词筛：谁打都能拿到；
/// 以后别的 mod 往自己的池子里放同名关键词的牌也会自动算进来。
/// </summary>
public static class CrossPoolCards
{
    /// <summary>
    /// 当前解锁状态下的、带指定关键词的全部牌（canonical 实例，已去重）。
    /// <c>CardFactory</c> 还会再按稀有度 / 联机约束筛一次，这里不用重复做。
    /// </summary>
    public static List<CardModel> WithKeyword(Player owner, CardKeyword keyword)
    {
        return ModelDb.AllCardPools
            .SelectMany(pool => pool.GetUnlockedCards(owner.UnlockState, owner.RunState.CardMultiplayerConstraint))
            .Where(card => card.CanonicalKeywords.Contains(keyword))
            .Distinct()
            .ToList();
    }

    /// <summary>[配备]牌（军备箱 / 掠夺射击 / 重新整备 / 帮大忙了！老师！ / 这可比枪好使多了 / 严以待阵）。</summary>
    public static List<CardModel> Equipment(Player owner) => WithKeyword(owner, MyKeywords.Equipment);

    /// <summary>[小队支援]牌（小队整备 / 最厉害的特种小队）。</summary>
    public static List<CardModel> Support(Player owner) => WithKeyword(owner, MyKeywords.Support);
}
