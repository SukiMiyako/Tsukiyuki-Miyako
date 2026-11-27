using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using TsukiyukiMiyako.Config;

namespace Tsukiyuki_Miyako.MiyakoModCode.Character;

/// <summary>
/// 【临时 / 开发用】术式熔断的专属卡池 —— 只用于注册「执迷青春版 / 孢子心灵青春版」，
/// 不参与任何奖励/随机生成；只有测试版才挂进共享卡池。
///
/// 注意：这里**不要**重写 GenerateAllCards 去调用 ModelDb.Card&lt;T&gt;()。
/// 卡牌通过 [Pool] 特性由 BaseLib 注册；在 GenerateAllCards 里再查 ModelDb
/// 会在模型/卡池初始化时递归，导致生成卡牌时直接卡死（单人也一样）。
/// </summary>
public class TechniqueFuseCardPool : CustomCardPoolModel
{
    public override string Title => "术式熔断";

    public override Color DeckEntryCardColor => new Color("#73a2ff");
    public override bool IsColorless => false;

    /// <summary>
    /// 全局（共享）卡池，让卡牌进入 ModelDb 的共享池。
    /// 正式版下不挂进共享池：池子对游戏不可见，两张青春版也不会进图鉴。
    /// </summary>
    public override bool IsShared => MiyakoModConfig.IsBeta;

    /// <summary>临时卡池：让两张青春版在图鉴里默认可见（仅测试版）。</summary>
    public override bool SeenByDefault => MiyakoModConfig.IsBeta;

    /// <summary>
    /// 正式版下始终返回空集 —— 即使池子在切版本前已经被构造、缓存过，也不会漏出卡牌。
    /// </summary>
    public override IEnumerable<CardModel> AllCards =>
        MiyakoModConfig.IsBeta ? base.AllCards : Array.Empty<CardModel>();
}
