using System;
using System.Reflection;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Tsukiyuki_Miyako.MiyakoModCode.Compatibility;

/// <summary>
/// <see cref="CardCmd"/> 的双分支兼容层。
///
/// public-beta 把 <c>CardCmd.Exhaust</c> 的返回值从 <c>Task</c> 改成了
/// <c>Task&lt;CardPileAddResult?&gt;</c>。
///
/// 返回值虽然不参与重载解析，但**参与运行期的签名匹配**：在 beta 上编出来的 DLL
/// 引用的是 <c>Task&lt;CardPileAddResult?&gt; Exhaust(...)</c>，跑到 main 上就变成
/// MissingMethodException（反过来也一样）。反方向同理 —— 我们只需要"消耗掉这张牌并等它结束"，
/// 不关心返回值，所以统一走这里包一层 <c>Task</c>。
/// </summary>
public static class CardCmdCompat
{
    private static readonly MethodInfo? ExhaustMethod = typeof(CardCmd).GetMethod(
        nameof(CardCmd.Exhaust),
        BindingFlags.Public | BindingFlags.Static,
        binder: null,
        types: [typeof(PlayerChoiceContext), typeof(CardModel), typeof(bool), typeof(bool)],
        modifiers: null);

    /// <summary>消耗一张牌，两个分支都能跑（返回值差异被吃掉）。</summary>
    public static Task Exhaust(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool causedByEthereal = false,
        bool skipVisuals = false)
    {
        if (ExhaustMethod == null)
        {
            throw new MissingMethodException("Unable to find a compatible CardCmd.Exhaust method.");
        }

        return (Task)ExhaustMethod.Invoke(null, [choiceContext, card, causedByEthereal, skipVisuals])!;
    }
}
