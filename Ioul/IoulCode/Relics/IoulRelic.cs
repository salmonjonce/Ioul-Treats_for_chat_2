using BaseLib.Abstracts;
using BaseLib.Extensions;
using Ioul.IoulCode.Extensions;
using Godot;

namespace Ioul.IoulCode.Relics;

public abstract class IoulRelic : CustomRelicModel
{
    //Ioul/images/relics
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}