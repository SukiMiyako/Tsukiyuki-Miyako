using BaseLib.Abstracts;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using TsukiyukiMiyako.Config;
using TsukiyukiMiyako.Scripts.Relics;

namespace Tsukiyuki_Miyako.MiyakoModCode.Character;

public class MiyakoRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => MiyakoMod.Color;

    public override string BigEnergyIconPath => "res://Tsukiyuki Miyako/images/charui/big_energy.png";
    public override string TextEnergyIconPath => "res://Tsukiyuki Miyako/images/charui/text_energy.png";

    /// <summary>
    /// 正式版下把测试版专属的「术式熔断」从奖励 / 商店 / 随机遗物里滤掉。
    /// 它本体仍然注册在池子里（老存档读取时才不会因为查不到池子报错），
    /// 图鉴 / 统计那边的隐藏由 <c>HideBetaRelicsPatch</c> 负责。
    /// </summary>
    public override IEnumerable<RelicModel> GetUnlockedRelics(UnlockState unlockState)
    {
        IEnumerable<RelicModel> relics = base.GetUnlockedRelics(unlockState);
        return MiyakoModConfig.IsBeta ? relics : relics.Where(r => r is not TechniqueFuse);
    }
}