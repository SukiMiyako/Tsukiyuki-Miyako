using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Tsukiyuki_Miyako.MiyakoModCode.Powers;

namespace TsukiyukiMiyako.Scripts.Powers;

/// <summary>
/// 「暂时的距离」留下的欠条：下回合开始时，把这次交出去的羁绊原数还回来。
///
/// 为什么用 <c>BeforeHandDraw</c> 而不是 <c>AfterPlayerTurnStart</c>：
/// 回合开始的顺序是「能量重置 → BeforeHandDraw → 抽牌 → AfterPlayerTurnStart」
/// （CombatManager.cs:641-675）。返还发生在看到手牌之前，
/// 所以抽牌类判定（因你而存在的正义 / 雨中的坚守）读到的已经是恢复后的羁绊。
///
/// 返还故意传 <c>applier = null</c>：
/// 这是"还债"不是"获得羁绊"，不该触发星空奇迹（+1 层）、
/// 温柔依赖症（+能量）、与你共赏夜景（+弹夹）。
///
/// Amount = 这次要返还的羁绊层数；多张「暂时的距离」会累加。
/// </summary>
public sealed class BondReturnPower : MiyakoModPower
{
    public override PowerType Type => PowerType.Buff;

    // 层数 = 下回合要返还的羁绊
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeHandDraw(
        Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        // 只在拥有者自己的回合结算
        if (player != base.Owner.Player)
        {
            return;
        }

        decimal refund = base.Amount;
        if (refund <= 0m)
        {
            return;
        }

        Flash();

        // 原数返还（applier / cardSource 传 null，理由见类注释）
        await PowerCmd.Apply<SenseiPower>(
            choiceContext, base.Owner, refund, null, null, silent: true);

        // 还完即走
        await PowerCmd.Remove(this);
    }
}
