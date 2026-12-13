using System.Reflection;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using TheScaled.TheScaledCode.Afflictions;
using TheScaled.TheScaledCode.Cards;

namespace TheScaled.TheScaledCode.Modifiers;

public class MuddiedMod : CardModifier
{
    public string OverlayPath => "res://TheScaled/scenes/cards/overlays/modifiers/thescaled-muddied.tscn";

    public bool HasOverlay => ResourceLoader.Exists(OverlayPath);

    private static readonly MethodInfo? ReloadOverlayMethod =
        AccessTools.Method(typeof(NCard), "ReloadOverlay");

    public static void RefreshCardOverlay(CardModel? card)
    {
        if (card is null)
            return;

        NCard? nCard = NCard.FindOnTable(card);
        if (nCard is not null)
        {
            ReloadOverlayMethod?.Invoke(nCard, null);
        }
    }

    public Control? CreateOverlay()
    {
        if (!HasOverlay)
            return null;

        PackedScene? scene = PreloadManager.Cache.GetScene(OverlayPath);
        return scene?.Instantiate<Control>(PackedScene.GenEditState.Disabled);
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.Id == base.Id)
        {
            CardCmd.ApplySingleTurnRetain(Owner!);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card.Id == base.Id)
        {
            CardCmd.ApplySingleTurnRetain(Owner!);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.Id == base.Id && card.Pile.Type == PileType.Hand)
        {
            CardCmd.ApplySingleTurnRetain(Owner!);
        }
        return Task.CompletedTask;
    }

    public override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await Mud.AddMudCard(PileType.Discard, 1, cardPlay.Card.Owner);
        await Mud.AddMudCard(PileType.Draw, 1, cardPlay.Card.Owner);
    }

    public override void OnInitialApplication()
    {
        CardCmd.ApplySingleTurnRetain(Owner!);
        RefreshCardOverlay(Owner);
    }

    public override void ModifyDescription(Creature? target, ref string description)
    {
        description = description + "\n[purple]Muddied[/purple]";
    }

    public override void AddTips(List<IHoverTip> tips)
    {
        tips.Add(HoverTipFactory.FromAffliction<Muddied>().First());
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner!.Pile!.Type == PileType.Hand)
        {
            CardCmd.ApplySingleTurnRetain(Owner!);
        }
        return Task.CompletedTask;
    }

    public static bool CanAfflictMuddied(CardModel card)
    {
        if (card.Keywords.Contains(CardKeyword.Unplayable))
        {
            return false;
        }
        // Can't muddy muddied cards
        if (card.GetModifiers().Any(m => m is MuddiedMod))
        {
            return false;
        }

        if (card is Mud)
        {
            return false;
        }

        return true;
    }
}