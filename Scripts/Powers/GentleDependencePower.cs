using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace TsukiyukiMiyako.Scripts.Powers;

/// <summary>
/// 「温柔依赖症」——**每回合第一次**获得师生羁绊时给能量（`Amount` = 能量数）。
///
/// 为什么必须限每回合一次：羁绊的来源里有「致命喷嚏」这种 0 费、可重复、只花 2 点血的产羁绊牌，
/// 一旦按"每次获得"无上限触发，就是 0 费换能量的永动机（实测一回合能把整副牌打空还倒赚）。
/// 限次之后它仍然是羁绊流的核心件，但收益变成可预期的每回合 1 次。
///
/// 计数在 `AfterPlayerTurnStart` 清零（不是 `BeforeTurnEnd`，避免回合结束时的羁绊来源被吞掉）。
/// </summary>
public sealed class GentleDependencePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    // 层数 = 每次触发的能量数
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string? CustomPackedIconPath => $"res://Tsukiyuki Miyako/images/powers/{Id.Entry.ToLowerInvariant()}.png";
    public override string? CustomBigIconPath => $"res://Tsukiyuki Miyako/images/powers/big/{Id.Entry.ToLowerInvariant()}.png";

    /// <summary>本回合是否已经触发过。</summary>
    private bool _usedThisTurn;

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == base.Owner.Player)
        {
            _usedThisTurn = false;
        }

        return Task.CompletedTask;
    }

    public override async Task BeforePowerAmountChanged(
        PowerModel power, decimal amount, Creature target, Creature? applier, CardModel? cardSource)
    {
        // 只认「自己给自己加羁绊」，且本回合还没触发过
        if (_usedThisTurn || amount <= 0m)
        {
            return;
        }

        if (target != base.Owner || applier != base.Owner || power is not SenseiPower)
        {
            return;
        }

        _usedThisTurn = true;
        Flash();
        await PlayerCmd.GainEnergy((int)base.Amount, base.Owner.Player!);
    }
}
