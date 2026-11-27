using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;

namespace NarutoSaga.NarutoSagaCode.Core;

/// <summary>
/// The first version ships without custom art. Every visual points at an existing base-game asset so nothing
/// fails to load. Replace these with mod images (res://NarutoSaga/images/...) once the UI pass happens.
/// </summary>
public static class Placeholders
{
    public static string CardPortrait => CardModel.MissingPortraitPath;

    public static string PowerIcon(string vanillaPowerEntry) =>
        ImageHelper.GetImagePath($"atlases/power_atlas.sprites/{vanillaPowerEntry}.tres");

    public static string BigPowerIcon(string vanillaPowerEntry) =>
        ImageHelper.GetImagePath($"powers/{vanillaPowerEntry}.png");

    public static string RelicIcon(string vanillaRelicEntry) =>
        ImageHelper.GetImagePath($"atlases/relic_atlas.sprites/{vanillaRelicEntry}.tres");

    public static string RelicOutline(string vanillaRelicEntry) =>
        ImageHelper.GetImagePath($"atlases/relic_outline_atlas.sprites/{vanillaRelicEntry}.tres");

    public static string BigRelicIcon(string vanillaRelicEntry) =>
        ImageHelper.GetImagePath($"relics/{vanillaRelicEntry}.png");
}
