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
public sealed class ArmoryBox : CustomCardModel
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(2)
    };

    public ArmoryBox()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string PortraitPath => $"res://Tsukiyuki Miyako/images/cards/{Id.Entry.ToLowerInvariant()}.png";

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // ★ 生成池必须跨卡池取：配备牌全在 MiyakoCardPool 里，别的角色打出这张牌时
        //   Owner.Character.CardPool 一张都筛不出来 → 生成空集合 →
        //   CardFactory.GetForCombat 里 rng.NextItem(空) 返回 null、CreateCard(null) 抛异常，
        //   表现就是「打出去了却没有任何反应」。详见 CrossPoolCards 的注释。
        List<CardModel> equipment = CrossPoolCards.Equipment(base.Owner);
        if (equipment.Count == 0)
        {
            return;
        }

        IEnumerable<CardModel> forCombat = CardFactory.GetForCombat
        (
            base.Owner,
            equipment,
            base.DynamicVars.Cards.IntValue,
            base.Owner.RunState.Rng.CombatCardGeneration
        );

        foreach (CardModel item in forCombat)
        {
            if (base.IsUpgraded)
            {
                CardCmd.Upgrade(item);
            }
            item.SetToFreeThisTurn();
            // 核心修复：1:1 官方Reave写法，删除
            await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Hand, base.Owner, CardPilePosition.Random);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}