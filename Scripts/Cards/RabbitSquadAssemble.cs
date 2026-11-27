using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Tsukiyuki_Miyako.MiyakoModCode.Cards;
using Tsukiyuki_Miyako.MiyakoModCode.Character;
using TsukiyukiMiyako.Scripts;

namespace TsukiyukiMiyako.Scripts.Cards;

[Pool(typeof(MiyakoCardPool))]
public sealed class RabbitSquadAssemble : CustomCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(1)
    };

    public RabbitSquadAssemble()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[]
    {
        CardKeyword.Exhaust
    };
    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        SfxCmd.Play("res://Audio/Miyako_ExSkill_3.ogg");

        // 跨卡池取[小队支援]：别的角色打出这张牌时，他/她自己的卡池里一张都没有（见 CrossPoolCards）。
        List<CardModel> support = CrossPoolCards.Support(base.Owner);
        if (support.Count == 0)
        {
            return;
        }

        IEnumerable<CardModel> forCombat = CardFactory.GetForCombat
        (base.Owner,
         support,
         base.DynamicVars.Cards.IntValue,
         base.Owner.RunState.Rng.CombatCardGeneration);

        foreach (CardModel item in forCombat)
        {
            if (base.IsUpgraded)
            {
                CardCmd.Upgrade(item);
            }
            item.SetToFreeThisTurn();
            // 仅修复此处：替换为参数
            await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Hand, Owner, CardPilePosition.Random);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}