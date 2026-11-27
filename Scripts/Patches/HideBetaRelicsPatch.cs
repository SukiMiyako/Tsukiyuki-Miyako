using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using TsukiyukiMiyako.Config;
using TsukiyukiMiyako.Scripts.Relics;

namespace TsukiyukiMiyako.Scripts.Patches;

/// <summary>
/// 正式版下把测试版专属遗物（「术式熔断」）从「所有遗物」里摘掉 ——
/// 遗物图鉴、统计页、控制台都不会再看到它；测试版下不过滤。
///
/// 为什么不干脆不注册这个遗物？<c>RelicModel.Pool</c> 会在 <c>ModelDb.AllRelicPools</c> 里
/// 线性查找「哪个池子包含我」，没进任何池子就直接抛异常，
/// 于是「测试版那局存档 → 切回正式版再读档」会炸在遗物描述上。
/// 这里保留注册、只隐藏展示，老存档才安全。
/// 拿不到它的途径由 <c>MiyakoRelicPool.GetUnlockedRelics</c> 负责。
/// </summary>
[HarmonyPatch]
internal static class HideBetaRelicsPatch
{
    private static MethodInfo? Target => AccessTools.PropertyGetter(typeof(ModelDb), nameof(ModelDb.AllRelics));

    private static bool Prepare()
    {
        return Target != null;
    }

    private static IEnumerable<MethodBase> TargetMethods()
    {
        if (Target != null)
        {
            yield return Target;
        }
    }

    private static void Postfix(ref IEnumerable<RelicModel> __result)
    {
        if (!MiyakoModConfig.IsBeta)
        {
            __result = __result.Where(r => r is not TechniqueFuse);
        }
    }
}
