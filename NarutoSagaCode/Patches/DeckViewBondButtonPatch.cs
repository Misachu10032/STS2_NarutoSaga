using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens;
using NarutoSaga.NarutoSagaCode.Bonds;
using NarutoSaga.NarutoSagaCode.Character;

namespace NarutoSaga.NarutoSagaCode.Patches;

/// <summary>Deck screen: a fifth button after the four sort buttons that opens the bond list (this character only).</summary>
[HarmonyPatch(typeof(NDeckViewScreen), nameof(NDeckViewScreen._Ready))]
public static class DeckViewBondButtonPatch
{
    [HarmonyPostfix]
    public static void Postfix(NDeckViewScreen __instance)
    {
        try
        {
            var player = __instance._player;
            if (player.Character is not NamelessJinchuriki) return;

            // Another instance of the sort buttons' own scene, so it looks and animates the same.
            var last = __instance._alphabetSorter;
            var row = last.GetParent<BoxContainer>();
            var button = ResourceLoader.Load<PackedScene>(last.SceneFilePath).Instantiate<NCardViewSortButton>();
            button.Name = "NarutoSagaBondListButton";
            button.CustomMinimumSize = last.CustomMinimumSize;
            row.AddThemeConstantOverride("separation", 30); // was 50; keeps five buttons inside the bar
            row.AddChild(button);

            button.SetLabel(BondLoc.List("button"));
            button.SetHue((ShaderMaterial)player.Character.CardPool.FrameMaterial);
            button._sortIcon.Visible = false; // it does not sort
            button.Connect(NClickableControl.SignalName.Released,
                Callable.From<NButton>(_ => BondListPanel.Open(__instance, player, button)));

            last.FocusNeighborRight = button.GetPath();
            button.FocusNeighborLeft = last.GetPath();
            button.FocusNeighborRight = button.GetPath();
            button.FocusNeighborTop = button.GetPath();
            button.FocusNeighborBottom = __instance._grid.DefaultFocusedControl?.GetPath() ?? button.GetPath();
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"Bond list button failed: {e}");
        }
    }
}
