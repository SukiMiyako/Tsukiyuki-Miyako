using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Tsukiyuki_Miyako.MiyakoModCode.Cards;

namespace TsukiyukiMiyako.Scripts;

public sealed class MostSpecialTeamPower : CustomPowerModel
{
    private class Data
    {
        public List<CardModel> GeneratedCards { get; set; } = new List<CardModel>();
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string? CustomPackedIconPath => $"res://Tsukiyuki Miyako/images/powers/{Id.Entry.ToLowerInvariant()}.png";
    public override string? CustomBigIconPath => $"res://Tsukiyuki Miyako/images/powers/big/{Id.Entry.ToLowerInvariant()}.png";

    protected override object InitInternalData() => new Data();

    // （）
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != base.Owner.Player)
            return;

        var data = GetInternalData<Data>();
        data.GeneratedCards.Clear();

        // 跨卡池取[小队支援]：别的角色拿到这个 power 时，自己的卡池里一张都没有（见 CrossPoolCards）。
        List<CardModel> support = CrossPoolCards.Support(player);
        if (support.Count == 0)
        {
            return;
        }

        CardModel card = CardFactory.GetDistinctForCombat(player,
            support, 1, player.RunState.Rng.CombatCardGeneration).FirstOrDefault()!;

        if (card != null)
        {
            card.SetToFreeThisTurn();
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, base.Owner.Player);
            data.GeneratedCards.Add(card);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(base.Owner))
        {
            var data = GetInternalData<Data>();
            foreach (var card in data.GeneratedCards)
            {
                if (card != null)
                    await CardPileCmd.RemoveFromCombat(card);
            }
            data.GeneratedCards.Clear();
        }
    }
}