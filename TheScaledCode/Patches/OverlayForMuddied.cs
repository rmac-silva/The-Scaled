using System.Reflection;
using BaseLib.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using TheScaled.TheScaledCode.Modifiers;

[HarmonyPatch(typeof(NCard), "ReloadOverlay")]
public static class OverlayForMuddied
{
    private static readonly FieldInfo? CardOverlayField =
        AccessTools.Field(typeof(NCard), "_cardOverlay");

    [HarmonyPostfix]
    public static void Postfix(NCard __instance)
    {
        CardModel? model = __instance.Model;
        if (model is null)
            return;

        if (!model.TryGetModifier<MuddiedMod>(out var muddiedMod))
            return;

        AfflictionModel? affliction = model!.Affliction;
        if (affliction != null && affliction.HasOverlay)
        {
            return;
        }

        Control? customOverlay = muddiedMod.CreateOverlay();
        if (customOverlay is null)
            return;

        Node overlayContainer = __instance.OverlayContainer;
        if (CardOverlayField?.GetValue(__instance) is Control currentOverlay)
        {
            overlayContainer.RemoveChildSafely(currentOverlay);
            currentOverlay.QueueFreeSafely();
        }

        CardOverlayField?.SetValue(__instance, customOverlay);
        overlayContainer.AddChildSafely(customOverlay);
    }
}