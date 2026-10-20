using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using TsukiyukiMiyako.Scripts.Resources;

namespace TsukiyukiMiyako.Scripts.Powers;

/// <summary>
/// 「与你共赏夜景」——每获得 1 层师生羁绊，就装填 1 发弹夹（等量换算）。
///
/// 为什么从"抽牌"改成"装填弹夹"：抽牌会和羁绊牌互相供给（抽到产羁绊的牌 → 又抽牌），
/// 而弹夹是**不回馈手牌也不支付费用**的资源，循环天然断在这里。
/// 同时它给了羁绊流一条新的兑现口：羁绊 → 弹药 → SMG 卡的输出。
/// </summary>
public sealed class NightViewWithYouPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    // 单层标记，不参与数值
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string? CustomPackedIconPath => $"res://Tsukiyuki Miyako/images/powers/{Id.Entry.ToLowerInvariant()}.png";
    public override string? CustomBigIconPath => $"res://Tsukiyuki Miyako/images/powers/big/{Id.Entry.ToLowerInvariant()}.png";

    public override Task BeforePowerAmountChanged(
        PowerModel power, decimal amount, Creature target, Creature? applier, CardModel? cardSource)
    {
        // 只认「自己给自己加羁绊」
        if (amount <= 0m || target != base.Owner || applier != base.Owner || power is not SenseiPower)
        {
            return Task.CompletedTask;
        }

        int magazine = (int)amount;
        if (magazine <= 0 || base.Owner.Player?.PlayerCombatState == null)
        {
            return Task.CompletedTask;
        }

        Flash();
        CustomResources<MagazineResource>.Get(base.Owner.Player.PlayerCombatState).ModifyAmount(magazine);
        return Task.CompletedTask;
    }
}
