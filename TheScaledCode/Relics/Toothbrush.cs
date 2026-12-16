using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using TheScaled.TheScaledCode.Powers;

namespace TheScaled.TheScaledCode.Relics;

  


  
public class Toothbrush : TheScaledRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<Ambush>()];

   public override Task AfterRoomEntered(AbstractRoom room)
    {
        if(IsCombatRoom(room))
        {
            EventManager.OnAmbushTriggered += OnAmbushTriggered;
        }
        return base.AfterRoomEntered(room);
    }

    private bool IsCombatRoom(AbstractRoom room)
    {
        throw new NotImplementedException();
    }


    public override Task AfterCombatEnd(CombatRoom room)
    {
        EventManager.OnAmbushTriggered -= OnAmbushTriggered;
        return base.AfterCombatEnd(room);
    }


    private async void OnAmbushTriggered(Player p)
    {
        if(p != Owner.Creature.Player)
        {
            return;
        }

        await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), DynamicVars.Cards.IntValue, p);
    }

}