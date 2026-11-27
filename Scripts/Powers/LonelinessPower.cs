using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Tsukiyuki_Miyako.MiyakoModCode.Powers;

namespace TsukiyukiMiyako.Scripts.Powers;

/// <summary>
/// Debuff applied when SenseiPower drops to 0 or below.
/// Each stack applies -1 Strength and -1 Dexterity.
/// Automatically removed when SenseiPower goes above 0.
///
/// ★ 寂寞自带的"底子续航"（2026-10-22）：
///   · **陷入寂寞时抽 2 张牌**——入口不再只是"变弱"，而是给一手找答案的机会；
///   · **每造成 2 次伤害回复 1 点生命**——比"每次命中回 1"低频，多段/AoE 不会瞬间回满；
///   · 大头吸血仍然在「进攻就是最好的防守」（BestDefensePower，10%）。
/// 这样"抽不到能力就必死"变成"状态本身有底子，能力是放大器"。
///
/// Uses AfterPowerAmountChanged (not BeforeApplied) to manage underlying
/// Strength/Dexterity, because BeforeApplied fires for the full amount and
/// AfterPowerAmountChanged fires for the delta — using both would double-apply.
/// </summary>
public sealed class LonelinessPower : MiyakoModPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    /// <summary>累计命中数：每 2 次造成伤害回复 1 点。</summary>
    private int _damageHits;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (power != this)
            return;

        // `amount` is the CHANGE, not the total. Apply the delta to Strength/Dexterity.
        await PowerCmd.Apply<StrengthPower>(
            choiceContext, base.Owner, -amount, applier, cardSource, silent: true);
        await PowerCmd.Apply<DexterityPower>(
            choiceContext, base.Owner, -amount, applier, cardSource, silent: true);
    }

    /// <summary>
    /// 陷入寂寞：抽 2 张。
    ///
    /// 只在**新建**这个 power 时触发；羁绊继续变负（层数变化）走的是 `ModifyAmount`，
    /// 不会重复抽——所以"第一次掉进 0"能抽，"从 -1 掉到 -2"不抽。
    /// </summary>
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        var player = base.Owner.Player;
        if (player == null)
        {
            return;
        }

        await CardPileCmd.Draw(new BlockingPlayerChoiceContext(), 2m, player);
    }

    /// <summary>
    /// 寂寞的底子续航：自己用牌打出的攻击伤害，每累计 2 次命中回复 1 点生命。
    ///
    /// 只认「自己的卡牌攻击」：荆棘 / 中毒 / 自伤 / 无人机都不算 ——
    /// 一是避免"站着不动也能回血"，二是让这份续航和 RABBIT/SMG 的出牌节奏绑定。
    /// 低频（每 2 次）是为了不让多段/AoE 一回合回满。
    /// </summary>
    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (dealer != base.Owner || target == base.Owner)
        {
            return;
        }
        if (cardSource == null || !props.IsPoweredAttack())
        {
            return;
        }
        if (result.UnblockedDamage <= 0 || base.Owner.IsDead)
        {
            return;
        }

        _damageHits++;
        if (_damageHits < 2)
        {
            return;
        }

        _damageHits = 0;
        await CreatureCmd.Heal(base.Owner, 1m, playAnim: false);
    }
}
