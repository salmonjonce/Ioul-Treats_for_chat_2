using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Ioul.IoulCode.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Ioul.IoulCode;

  
public class IoulAncient : CustomAncientModel
{
    protected override OptionPools MakeOptionPools => new OptionPools(
    [
        AncientOption<Gamba>(),
        AncientOption<BurnThemAll>(),
        AncientOption<PotatoInYourAss>()
    ]
    );
    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 2;
    }

    public override string CustomMapIconOutlinePath =>
        "res://Ioul/images/packed/map/ancients/ancient_node_Ioul_IoulAncient_outline.png";

    public override string CustomMapIconPath =>
        "res://Ioul/images/packed/map/ancients/ancient_node_Ioul_IoulAncient.png";

    public override string CustomRunHistoryIconOutlinePath =>
        "res://Ioul/images/ui/Ioul_Ioul_outline.png";

    public override string CustomRunHistoryIconPath =>
        "res://Ioul/images/ui/Ioul_Ioul.png";

    public override string? CustomScenePath =>
        "res://Ioul/scenes/events/background_scenes/Ioul-IoulAncient.tscn";
    //dialogues i might save for later
    //"IOUL-IOUL_ANCIENT.talk.SILENT.10-0r.next": "Oh Silent, im sorry little one, it seems im too good at doing relics that kill you.",
}