using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Ioul.IoulCode.Powers;

  
public class Overheat : IoulPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override int DisplayAmount => Heat;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new List<IHoverTip>()
    {
        
    };
    
    public int Heat = 0;
    private int miniheat = 0;
    public bool toohot = false;
    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.EnergyCost.CostsX)
        {
            Heat = Heat + cardPlay.Card.EnergyCost.CapturedXValue;
        }else
        {
            int cost = cardPlay.Card.EnergyCost.GetWithModifiers(CostModifiers.Local);
            GD.Print(cost.ToString());
            if (cost == 0)
            {
                miniheat++;
                if (miniheat > 1)
                {
                    Heat++;
                    miniheat = 0;
                }
            }
            else Heat = Heat + cost;
        }

        if (Heat >= 3)
        {
            toohot = true;
        }
        InvokeDisplayAmountChanged();
        return;
    }
    public override (PileType, CardPilePosition) ModifyCardPlayResultPileTypeAndPosition(CardModel card, bool isAutoPlay, ResourceInfo resources, PileType pileType, CardPilePosition position)
    {
        if (card.Owner.Creature != base.Owner)
        {
            return (pileType, position);
        }
        if (toohot)
        {
            itburns(base.Owner.Player);
            return (PileType.Exhaust, position);
        }
        return (pileType, position);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (CombatSide.Player == side)
        {
            Heat = 0;
            miniheat = 0;
            toohot = false;
            InvokeDisplayAmountChanged();
        }
    }

    public async Task itburns(Player player)
    {
        CardModel card = base.CombatState.CreateCard<Burn>(player);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, player));
        Heat = 0;
        miniheat = 0;
        toohot = false;
        InvokeDisplayAmountChanged();
    }
}
