using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Tsukiyuki_Miyako.MiyakoModCode.Compatibility;

/// <summary>
/// Small compatibility layer for APIs whose signatures differ between the public main branch
/// and the public-beta branch.
/// </summary>
public static class CreatureCmdCompat
{
    private static readonly MethodInfo? LoseBlockWithContext = typeof(CreatureCmd).GetMethod(
        nameof(CreatureCmd.LoseBlock),
        BindingFlags.Public | BindingFlags.Static,
        binder: null,
        types: [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(Creature)],
        modifiers: null);

    private static readonly MethodInfo? LoseBlockWithoutContext = typeof(CreatureCmd).GetMethod(
        nameof(CreatureCmd.LoseBlock),
        BindingFlags.Public | BindingFlags.Static,
        binder: null,
        types: [typeof(Creature), typeof(decimal)],
        modifiers: null);

    /// <summary>
    /// Removes block using the CreatureCmd.LoseBlock overload available on the running game branch.
    /// </summary>
    public static Task LoseBlock(PlayerChoiceContext context, Creature target, decimal amount, Creature? remover)
    {
        if (LoseBlockWithContext != null)
        {
            return (Task)LoseBlockWithContext.Invoke(null, [context, target, amount, remover])!;
        }

        if (LoseBlockWithoutContext != null)
        {
            return (Task)LoseBlockWithoutContext.Invoke(null, [target, amount])!;
        }

        throw new MissingMethodException("Unable to find a compatible CreatureCmd.LoseBlock method.");
    }

    private static MethodInfo? FindDamage(params Type[] parameterTypes)
    {
        return typeof(CreatureCmd).GetMethod(
            nameof(CreatureCmd.Damage),
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: parameterTypes,
            modifiers: null);
    }

    // public-beta 给「带 cardSource 的 Damage」全部加了一个 CardPlay? 参数，
    // main 分支没有 —— 两边各存一份，运行期挑。
    private static readonly MethodInfo? DamageSingleWithPlay = FindDamage(
        typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(ValueProp),
        typeof(CardModel), typeof(CardPlay));

    private static readonly MethodInfo? DamageSingleNoPlay = FindDamage(
        typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(ValueProp),
        typeof(CardModel));

    private static readonly MethodInfo? DamageFromWithPlay = FindDamage(
        typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(ValueProp),
        typeof(Creature), typeof(CardModel), typeof(CardPlay));

    private static readonly MethodInfo? DamageFromNoPlay = FindDamage(
        typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(ValueProp),
        typeof(Creature), typeof(CardModel));

    private static readonly MethodInfo? DamageManyWithPlay = FindDamage(
        typeof(PlayerChoiceContext), typeof(IEnumerable<Creature>), typeof(decimal), typeof(ValueProp),
        typeof(Creature), typeof(CardModel), typeof(CardPlay));

    private static readonly MethodInfo? DamageManyNoPlay = FindDamage(
        typeof(PlayerChoiceContext), typeof(IEnumerable<Creature>), typeof(decimal), typeof(ValueProp),
        typeof(Creature), typeof(CardModel));

    /// <summary>
    /// 单体伤害，伤害来源是这张牌本身。
    /// beta: (ctx, Creature, decimal, ValueProp, CardModel?, CardPlay?)；main: 无 CardPlay 版本。
    ///
    /// 不这么写的话，在 main 上编出来的 DLL 跑到 beta 上会抛 MissingMethodException，
    /// 卡牌打出的 Task 永远不完成 —— 表现就是「打出某张牌之后整局卡死」。
    /// </summary>
    public static Task<IEnumerable<DamageResult>> Damage(
        PlayerChoiceContext context,
        Creature target,
        decimal amount,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay = null)
    {
        if (DamageSingleWithPlay != null)
        {
            return (Task<IEnumerable<DamageResult>>)DamageSingleWithPlay.Invoke(
                null, [context, target, amount, props, cardSource, cardPlay])!;
        }

        if (DamageSingleNoPlay != null)
        {
            return (Task<IEnumerable<DamageResult>>)DamageSingleNoPlay.Invoke(
                null, [context, target, amount, props, cardSource])!;
        }

        throw new MissingMethodException("Unable to find a compatible CreatureCmd.Damage (single target, card source) method.");
    }

    /// <summary>单体伤害，显式指定 dealer 与 cardSource（延迟结算的 power 用）。</summary>
    public static Task<IEnumerable<DamageResult>> DamageFrom(
        PlayerChoiceContext context,
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay = null)
    {
        if (DamageFromWithPlay != null)
        {
            return (Task<IEnumerable<DamageResult>>)DamageFromWithPlay.Invoke(
                null, [context, target, amount, props, dealer, cardSource, cardPlay])!;
        }

        if (DamageFromNoPlay != null)
        {
            return (Task<IEnumerable<DamageResult>>)DamageFromNoPlay.Invoke(
                null, [context, target, amount, props, dealer, cardSource])!;
        }

        throw new MissingMethodException("Unable to find a compatible CreatureCmd.Damage (single target, dealer + card source) method.");
    }

    /// <summary>群体伤害，一次结算（相邻溅射 / 蓄势反击用）。</summary>
    public static Task<IEnumerable<DamageResult>> DamageAll(
        PlayerChoiceContext context,
        IEnumerable<Creature> targets,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay = null)
    {
        if (DamageManyWithPlay != null)
        {
            return (Task<IEnumerable<DamageResult>>)DamageManyWithPlay.Invoke(
                null, [context, targets, amount, props, dealer, cardSource, cardPlay])!;
        }

        if (DamageManyNoPlay != null)
        {
            return (Task<IEnumerable<DamageResult>>)DamageManyNoPlay.Invoke(
                null, [context, targets, amount, props, dealer, cardSource])!;
        }

        throw new MissingMethodException("Unable to find a compatible CreatureCmd.Damage (multi target, dealer + card source) method.");
    }
}
