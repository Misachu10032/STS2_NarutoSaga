using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.RelicCollection;
using NarutoSaga.NarutoSagaCode.Character;

namespace NarutoSaga.NarutoSagaCode.Patches;

/// <summary>
/// Relic collection: take every Nameless Jinchuriki relic out of the per-rarity sections and show them
/// together in one extra "Jinchuriki Relics" section after the Event section.
/// </summary>
[HarmonyPatch(typeof(NRelicCollectionCategory), nameof(NRelicCollectionCategory.LoadRelics))]
public static class RelicCollectionPatch
{
    private const string SectionNodeName = "NarutoSagaJinchurikiRelics";

    private static readonly RelicRarity[] RarityOrder =
        [RelicRarity.Starter, RelicRarity.Common, RelicRarity.Uncommon, RelicRarity.Rare, RelicRarity.Shop, RelicRarity.Ancient, RelicRarity.Event];

    [HarmonyPostfix]
    public static void Postfix(NRelicCollectionCategory __instance, RelicRarity relicRarity, NRelicCollection collection,
        HashSet<RelicModel> seenRelics, HashSet<RelicModel> allUnlockedRelics)
    {
        try
        {
            var ours = OurRelics();
            var ourIds = ours.Select(r => r.Id).ToHashSet();

            HideEntries(__instance, ourIds);
            foreach (var sub in __instance._subCategories) HideEntries(sub, ourIds);
            collection._relics.RemoveAll(r => ourIds.Contains(r.Id));

            if (relicRarity == RelicRarity.Event) AddSection(__instance, collection, ours, seenRelics, allUnlockedRelics);
        }
        catch (Exception e)
        {
            MainFile.Logger.Error($"Relic collection patch failed: {e}");
        }
    }

    private static List<RelicModel> OurRelics() =>
        ModelDb.RelicPool<NarutoRelicPool>().AllRelics
            .OrderBy(r => Array.IndexOf(RarityOrder, r.Rarity))
            .ThenBy(r => r.Title.GetFormattedText(), LocManager.Instance.StringComparer)
            .ToList();

    private static void HideEntries(NRelicCollectionCategory category, HashSet<ModelId> ids)
    {
        foreach (var entry in category._relicsContainer.GetChildren().OfType<NRelicCollectionEntry>())
        {
            if (ids.Contains(entry.relic.Id)) entry.QueueFreeSafely();
        }
    }

    private static void AddSection(NRelicCollectionCategory eventCategory, NRelicCollection collection,
        List<RelicModel> relics, HashSet<RelicModel> seenRelics, HashSet<RelicModel> allUnlockedRelics)
    {
        if (relics.Count == 0 || eventCategory.GetParent() is not { } parent) return;

        // The collection screen only clears its own seven sections, so drop our section(s) from earlier visits.
        // Detach them right away: a queued free keeps the old node (and its name) alive until the end of the
        // frame, and Godot would then rename the new section so it is not found next time.
        foreach (var old in parent.GetChildren().Where(c => c.Name.ToString().Contains(SectionNodeName)).ToList())
        {
            parent.RemoveChild(old);
            old.QueueFreeSafely();
        }

        var section = eventCategory.CreateForSubcategory();
        section.Name = SectionNodeName;
        parent.AddChildSafely(section);
        parent.MoveChildSafely(section, eventCategory.GetIndex() + 1);
        section.LoadSubcategory(collection, new LocString("relic_collection", "NARUTOSAGA-JINCHURIKI_RELICS"),
            relics, seenRelics, allUnlockedRelics);
    }
}
