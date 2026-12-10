using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TheScaled.TheScaledCode.Cards;

namespace TheScaled.TheScaledCode.Modifiers;

public class MuddiedMod : CardModifier
{
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if( card.Id == base.Id)
        {
            CardCmd.ApplySingleTurnRetain(card);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if(card.Id == base.Id)
        {
            CardCmd.ApplySingleTurnRetain(card);
        }
        return Task.CompletedTask;
    }
    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if(card.Id == base.Id && card.Pile.Type == PileType.Hand)
        {
            CardCmd.ApplySingleTurnRetain(card);
        }
        return Task.CompletedTask;
    }

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
            await Mud.AddMudCard(PileType.Discard, 1, cardPlay.Card.Owner);
            await Mud.AddMudCard(PileType.Draw, 1, cardPlay.Card.Owner);
    }


}