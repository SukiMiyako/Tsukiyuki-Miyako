using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Tsukiyuki_Miyako.MiyakoModCode.Powers;

namespace TsukiyukiMiyako.Scripts.Powers;

/// <summary>
/// 「请你守护着我哦」的状态：举盾、等对面打完，再看有没有掉血。
///
/// 逻辑照 <see cref="FightBackPower"/>：
///   1. 卡牌打出时挂上本 power（Amount = 要给的羁绊层数）；
///   2. 期间只要**失去过生命值**（`AfterCurrentHpChanged` 收到负 delta）就记一笔；
///   3. 到你的**下个回合开始**结算：没掉过血 → 获得 Amount 层师生羁绊；掉过血 → 安静地消失。
///
/// 判定的是"生命值变化"，被格挡住的攻击不算掉血 —— 这正是这张牌想要的。
/// `_source` 用来让这份羁绊吃「星空奇迹」的 +1（和原来立即给羁绊时一致）。
/// </summary>
public sealed class PleaseProtectMePower : MiyakoModPower
{
    public override PowerType Type => PowerType.Buff;

    // 层数 = 要给的羁绊
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>这一轮有没有掉过血。</summary>
    private bool _tookHpLoss;

    /// <summary>来源卡牌（结算时当 cardSource 用）。</summary>
    private CardModel? _source;

    public void SetSource(CardModel source)
    {
        AssertMutable();
        _source = source;
    }

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        // 只记"掉血"，回血 / 被格挡都不算
        if (creature == base.Owner && delta < 0m)
        {
            _tookHpLoss = true;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        // 只认挂在自己身上的这一位玩家
        if (player != base.Owner.Player)
        {
            return;
        }

        if (!_tookHpLoss && !base.Owner.IsDead)
        {
            Flash();
            await PowerCmd.Apply<SenseiPower>(
                choiceContext,
                base.Owner,
                base.Amount,
                base.Owner,
                _source);
        }

        await PowerCmd.Remove(this);
    }
}
