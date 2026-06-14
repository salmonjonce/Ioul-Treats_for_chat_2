using BaseLib.Utils;
using Ioul.IoulCode.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace Ioul.IoulCode.Relics;

  
[Pool(typeof(SharedRelicPool))]
public class PotatoInYourAss : IoulRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>()
    {
        new CardsVar(1)
    };
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player == base.Owner && base.Owner.PlayerCombatState.TurnNumber == 1)
        {
            List<CardModel> list = new List<CardModel>();
            for (int i = 0; i < base.DynamicVars.Cards.IntValue; i++)
            {
                list.Add(base.Owner.Creature.CombatState.CreateCard<Potato>(base.Owner));
            }
            await CardPileCmd.AddGeneratedCardsToCombat(list, PileType.Hand, base.Owner);
        }
    }
}