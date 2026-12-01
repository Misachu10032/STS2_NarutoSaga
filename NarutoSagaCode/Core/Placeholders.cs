using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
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

    private static readonly Dictionary<CardType, Texture2D> CardArtCache = new();

    /// <summary>
    /// Generated placeholder card art: a colored gradient per card type
    /// (Attack red, Skill blue, Power gold). Created once per type on first use.
    /// </summary>
    public static Texture2D CardArt(CardType type)
    {
        if (CardArtCache.TryGetValue(type, out var cached)) return cached;

        var baseColor = type switch
        {
            CardType.Attack => new Color("c0392b"),
            CardType.Skill => new Color("2471a3"),
            CardType.Power => new Color("d4ac0d"),
            _ => new Color("7f8c8d"),
        };

        const int width = 500;
        const int height = 380;
        var image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        var light = baseColor.Lightened(0.35f);
        var dark = baseColor.Darkened(0.6f);
        for (var y = 0; y < height; y++)
        {
            var row = light.Lerp(dark, (float)y / height);
            for (var x = 0; x < width; x++)
            {
                // Soft vignette towards the edges.
                var dx = (x - width / 2f) / (width / 2f);
                var dy = (y - height / 2f) / (height / 2f);
                var vignette = Math.Clamp((dx * dx + dy * dy) * 0.35f, 0f, 0.45f);
                var color = row.Darkened(vignette);
                // Faint diagonal stripes so the art does not look like a flat fill.
                if ((x + y) % 40 < 3) color = color.Lightened(0.08f);
                image.SetPixel(x, y, color);
            }
        }

        var texture = ImageTexture.CreateFromImage(image);
        CardArtCache[type] = texture;
        return texture;
    }

    public static string PowerIcon(string vanillaPowerEntry) =>
        ImageHelper.GetImagePath($"atlases/power_atlas.sprites/{vanillaPowerEntry}.tres");

    public static string BigPowerIcon(string vanillaPowerEntry) =>
        ImageHelper.GetImagePath($"powers/{vanillaPowerEntry}.png");

    /// <summary>A beta-only base game power icon (images/powers/beta/), used for both the small and big icon.</summary>
    public static string BetaPowerIcon(string vanillaPowerEntry) =>
        ImageHelper.GetImagePath($"powers/beta/{vanillaPowerEntry}.png");

    public static string RelicIcon(string vanillaRelicEntry) =>
        ImageHelper.GetImagePath($"atlases/relic_atlas.sprites/{vanillaRelicEntry}.tres");

    public static string RelicOutline(string vanillaRelicEntry) =>
        ImageHelper.GetImagePath($"atlases/relic_outline_atlas.sprites/{vanillaRelicEntry}.tres");

    public static string BigRelicIcon(string vanillaRelicEntry) =>
        ImageHelper.GetImagePath($"relics/{vanillaRelicEntry}.png");
}
