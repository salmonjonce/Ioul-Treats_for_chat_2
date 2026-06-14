using BaseLib.Utils;
using Godot;
using Ioul.IoulCode.Powers;
using Ioul.IoulCode.UI;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Runs.History;
using RandomNumberGenerator = System.Security.Cryptography.RandomNumberGenerator;

namespace Ioul.IoulCode.Relics;

  
[Pool(typeof(SharedRelicPool))]
public class Gamba : IoulRelic //if anyone comes check the code, ignore the disabled lines, just tried a rework idea
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    //protected override IEnumerable<DynamicVar> CanonicalVars => new List<DynamicVar>{
    
    //new EnergyVar(1),
        //new GoldVar(20)
        //};

    //private int _gambling;
    //private int _prize;
    //private bool riskingit;
    //private int extraen;
    //private int luck;
    //List<CardModel> doubleit = new List<CardModel>();
    
    Random rng = new Random();
    private int mult;
    private int goldmulted;
    private int skillissue = 0;
    public override string PackedIconPath => "res://Ioul/images/relics/Gamba.png";
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new List<IHoverTip>()
    {
        HoverTipFactory.FromKeyword(IoulKeywords.Gamble)
    };
    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        mult = rng.Next(21);
        if (mult > 10)
        {
            mult = mult - 10;
            goldmulted = (base.Owner.Gold * mult)/10;
            await PlayerCmd.GainGold(goldmulted, Owner,false);
        }

        if (mult < 10)
        {
            mult = 10 - mult;
            goldmulted = (base.Owner.Gold * mult)/10;
            await PlayerCmd.LoseGold(goldmulted, Owner,GoldLossType.Lost);
            skillissue++;
        }

        if (skillissue > 2 && room is CombatRoom) 
        {
            Flash();
            await PowerCmd.Apply<YousuckPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, 1, base.Owner.Creature, null);
            skillissue = skillissue - 3;
        }
    
        //if (base.Owner.Gold < base.DynamicVars.Gold.IntValue)
        //{
        //    _gambling = base.Owner.Gold;
        //}
        //else _gambling = base.DynamicVars.Gold.IntValue;
        //PlayerCmd.LoseGold(_gambling, base.Owner);
        //_prize = _prize + _gambling;
        //if (_prize > 50)
        // {
        //    riskingit = true;
        //} else riskingit = false;
        return;
    }

    //public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    //{
        //if (riskingit)
        //{
        //    extraen = _prize / 50;
        //    await PlayerCmd.GainEnergy(extraen, base.Owner);
        //}
        
        //}

        //public override async Task AfterCombatVictory(CombatRoom room)
        //{
        //luck = rng.Next(21);
        //_prize = (_prize * luck) / 10;
        //await Choose();
        //await base.AfterCombatVictory(room);
        //}

    //public async Task Choose()
    //{
        //CardSelectCmd.UseSelector()
        //CardModel cardModel = await CardSelectCmd.FromChooseACardScreen( , doubleit, base.Owner, canSkip: true);
        //if (cardModel != null)
        //{
        //    await PlayerCmd.GainGold(_gambling, base.Owner);
        //}
    //}
    
    //public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    //{
    //    if (player != base.Owner)
    //    {
    //        return false;
    //    }
    //    if (room == null)
    //    {
    //        return false;
    //    }
    //    if (!room.RoomType.IsCombatRoom())
    //    {
    //        return false;
    //    }
    //    if (room.RoomType == RoomType.Boss && player.RunState.CurrentActIndex >= player.RunState.Acts.Count - 1)
    //    {
    //        return false;
    //    }
    //    rewards.Add(new GoldReward(_prize, player));
    //    return true;
    //}

    //public override Task AfterObtained()
    //{
    //    doubleit.Add(Strike);
    //    return base.AfterObtained();
    //}
}