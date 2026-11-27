using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Tsukiyuki_Miyako.MiyakoModCode.Powers;

namespace TsukiyukiMiyako.Scripts.Powers;

/// <summary>
/// 「进攻就是最好的防守」——在[寂寞]中造成攻击伤害时，回复伤害的 Amount% 生命。
///
/// 为什么给这条轴：寂寞越深越起不了防（−敏捷让格挡牌归零），
/// 而 STS 的敌人每回合都在收防御税。纯玻璃大炮活不下来，
/// 所以寂寞流的续航不放在格挡上，放在输出上 —— 打得越狠回得越多。
///
/// 只认自己的[gold]攻击伤害[/gold]（<c>ValueProp.IsPoweredAttack</c>）：
/// 荆棘 / 中毒 / 自伤之类不算，避免"站着不动也能回血"。
///
/// 小数会累积（<c>_pending</c>）：多段小伤害（SMG 5×5）如果逐段四舍五入，
/// 每段 0.5 点会被吃成 0；攒够 1 点再结算才准确。
///
/// Amount = 回复百分比（普通 10，升级 15）。
/// </summary>
public sealed class BestDefensePower : MiyakoModPower
{
    public override PowerType Type => PowerType.Buff;

    // 层数 = 回复百分比
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>不足 1 点的回复量先攒着，攒够 1 点再结算。</summary>
    private decimal _pending;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<LonelinessPower>()
    ];

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        // 只认自己（或自己的宠物）打出的攻击伤害
        if (dealer == null
            || (dealer != base.Owner && dealer.PetOwner?.Creature != base.Owner))
        {
            return;
        }
        if (!props.IsPoweredAttack())
        {
            return;
        }
        if (target == base.Owner || base.Owner.IsDead)
        {
            return;
        }
        if (result.UnblockedDamage <= 0)
        {
            return;
        }

        // 只在寂寞中生效
        if (base.Owner.GetPowerAmount<LonelinessPower>() <= 0)
        {
            return;
        }

        _pending += result.UnblockedDamage * base.Amount / 100m;
        int heal = (int)_pending;
        if (heal <= 0)
        {
            return;
        }

        _pending -= heal;
        Flash();
        await CreatureCmd.Heal(base.Owner, heal);
    }
}
