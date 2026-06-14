using BaseLib.Abstracts;
using BaseLib.Extensions;
using Ioul.IoulCode.Extensions;
using Godot;

namespace Ioul.IoulCode.Powers;

public abstract class IoulPower : CustomPowerModel
{
    //Loads from Ioul/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}