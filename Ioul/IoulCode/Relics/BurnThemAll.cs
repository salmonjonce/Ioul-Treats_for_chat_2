using System.Collections.ObjectModel;
using BaseLib.Utils;
using Ioul.IoulCode.Powers;
using Ioul.IoulCode.UI;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace Ioul.IoulCode.Relics;

  
[Pool(typeof(SharedRelicPool))]
public class BurnThemAll : IoulRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    private int turn = 0;
    public override string PackedIconPath => "res://Ioul/images/relics/Burnthemall.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => new List<IHoverTip>()
    {
        HoverTipFactory.FromKeyword(IoulKeywords.Overheat)
    };
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        turn++;
        if (turn == 2)
        {
            await PowerCmd.Apply<EchoFormPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, 1, base.Owner.Creature, null);
        }
    }

    public override async Task BeforeCombatStart()
    {
        turn = 0;
        await PowerCmd.Apply<Overheat>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, 1, base.Owner.Creature, null);
    }
}