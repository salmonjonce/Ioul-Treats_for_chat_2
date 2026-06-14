using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Ioul.IoulCode.Cards;

[Pool(typeof(EventCardPool))]  
public class Potato : IoulCard
{
    public Potato()
        : base(3, CardType.Curse, CardRarity.Curse, TargetType.None)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>()
    {
        new PowerVar<RollingBoulderPower>(5m),
        new DynamicVar("IncrementAmount", 5m),
        new HpLossVar(3m+HpCost),
        new IntVar("HpRetain",1m+HpRetain),
        new IntVar("Boulders",1m),
    };
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>()
    {
        CardKeyword.Exhaust
    };
    public override bool CanBeGeneratedByModifiers => false;
    public override int MaxUpgradeLevel => 0;
    public override bool HasTurnEndInHandEffect => true;
    public int HpCost = 0;
    public int Boulders = 1;
    public int HpRetain = 0;
    public bool Onhand = false;
    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        await Cmd.Wait(0.25f);
        await CreatureCmd.Damage(choiceContext, base.Owner.Creature,((CardModel)(object)this).DynamicVars["HpRetain"].IntValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);
        base.DynamicVars["HpRetain"].UpgradeValueBy(1);
        base.DynamicVars["Boulders"].UpgradeValueBy(1);
        base.DynamicVars.HpLoss.UpgradeValueBy(1);
        Boulders++;
        Onhand = true;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        VfxCmd.PlayOnCreatureCenter(base.Owner.Creature, "vfx/vfx_bloody_impact");
        await CreatureCmd.Damage(choiceContext, base.Owner.Creature, base.DynamicVars.HpLoss.IntValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        for (int i = 0; i < Boulders; i++)
        {
            await PowerCmd.Apply<RollingBoulderPower>(choiceContext, base.Owner.Creature, base.DynamicVars["RollingBoulderPower"].IntValue, base.Owner.Creature, this);
        }
        Onhand = false;
    }
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (Onhand)
        {
            CardPile? pile = base.Pile;
            if (pile == null || pile.Type == PileType.Hand || pile.Type == PileType.Exhaust)
            {
            }
            else await CardPileCmd.Add(this, PileType.Hand);
        }
    }
}