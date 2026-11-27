using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Tsukiyuki_Miyako.MiyakoModCode.Powers;

namespace TsukiyukiMiyako.Scripts.Powers;

/// <summary>
/// 「我知道，您一直都在」的持续状态。
///
/// 每回合开始回复 Amount 点生命，持续 <see cref="Duration"/> 回合；
/// 期间封住**所有**师生羁绊的正向变化（负向变化照常）。
///
/// 封锁用的是 `TryModifyPowerAmountReceived` 而不是 `ModifyPowerAmountGiven`：
/// 前者在 `PowerCmd.Apply`（新挂，PowerCmd.cs:127）和 `ModifyAmount`（改现有，PowerCmd.cs:234）
/// 两条路径上都会走，**而且不看 applier** —— 所以能连「暂时的距离」那种
/// null-applier 的返还一起封住。
///
/// Amount = 每回合回复量（升级后 5 → 7）；回合数固定 <see cref="Duration"/>，存在私有字段里。
/// </summary>
public sealed class AlwaysTherePower : MiyakoModPower
{
    /// <summary>持续回合数。</summary>
    public const int Duration = 5;

    public override PowerType Type => PowerType.Buff;

    // 层数 = 每回合回复量
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _turnsLeft = Duration;

    /// <summary>重复打出时把计时重新拉满。</summary>
    public void ResetDuration()
    {
        AssertMutable();
        _turnsLeft = Duration;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player)
        {
            return;
        }

        Flash();
        await CreatureCmd.Heal(base.Owner, base.Amount);

        _turnsLeft--;
        if (_turnsLeft <= 0)
        {
            await PowerCmd.Remove(this);
        }
    }

    public override bool TryModifyPowerAmountReceived(
        PowerModel canonicalPower,
        Creature target,
        decimal amount,
        Creature? applier,
        out decimal modifiedAmount)
    {
        modifiedAmount = amount;

        // 只封"获得羁绊"；失去羁绊（负向变化）照常
        if (canonicalPower is SenseiPower && target == base.Owner && amount > 0m)
        {
            modifiedAmount = 0m;
            return true;
        }

        return false;
    }
}
