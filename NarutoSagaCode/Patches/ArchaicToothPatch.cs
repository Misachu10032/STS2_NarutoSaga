using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using NarutoSaga.NarutoSagaCode.Cards.Basic;

namespace NarutoSaga.NarutoSagaCode.Patches;

/// <summary>
/// Archaic Tooth turns a character's special starter card into its Ancient version (Bash → Break, ...).
/// Add Chakra Refining → Chakra Surge. Being in this table also keeps Chakra Surge out of Dusty Tome,
/// which only offers Ancient cards that are not transcendence upgrades (so it gives Infinite Tsukuyomi).
/// The getter builds a new dictionary on every call, so adding to the result is safe.
/// </summary>
[HarmonyPatch(typeof(ArchaicTooth), "TranscendenceUpgrades", MethodType.Getter)]
public static class ArchaicToothPatch
{
    [HarmonyPostfix]
    public static void Postfix(Dictionary<ModelId, CardModel> __result)
    {
        __result.TryAdd(ModelDb.Card<ChakraRefine>().Id, ModelDb.Card<ChakraSurge>());
    }
}
