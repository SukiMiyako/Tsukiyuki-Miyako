#if MIYAKO_DEV
using System;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using Tsukiyuki_Miyako.MiyakoModCode.Relics;

namespace TsukiyukiMiyako.Scripts.Relics;

/// <summary>
/// 【临时 / 开发用】术式节流 —— **不进正式服**，发布前删除。
///
/// 每有 3 点能量上限，减少 1 点能量上限：
///   3 → 2，4 → 3，6 → 4，9 → 6（向下取整）。
/// 通过 ModifyMaxEnergy 在战斗内计算，战斗开始时的起始能量也会按降低后的上限走。
/// </summary>
[Pool(typeof(MiyakoRelicPool))]
public sealed class TechniqueThrottle : MiyakoModRelic
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != base.Owner)
        {
            return amount;
        }

        // 每 3 点上限扣 1 点，向下取整；最低降到 0。
        decimal reduction = Math.Floor(amount / 3m);
        return Math.Max(0m, amount - reduction);
    }
}
#endif
