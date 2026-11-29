using System.Text.RegularExpressions;
using Godot;

namespace NarutoSaga.NarutoSagaCode.Core;

/// <summary>
/// Paths of the mod's own art in NarutoSaga/images/. File names are the class name in snake_case
/// (ChakraCloak -> chakra_cloak.png); card portraits sit in a folder per school (the card's namespace).
/// Every lookup falls back to the old placeholder when the file is missing, so deleting an image never breaks a load.
/// See NarutoSaga/images/ART_LIST.md for the full list with sizes.
/// </summary>
public static partial class Art
{
    public const string Root = $"{MainFile.ResPath}/images";

    private static readonly Dictionary<string, bool> ExistsCache = new();
    private static readonly Dictionary<string, Texture2D?> TextureCache = new();

    /// <summary>The path if the image is packed into the mod, otherwise null.</summary>
    public static string? IfExists(string path)
    {
        if (!ExistsCache.TryGetValue(path, out var exists))
        {
            exists = ResourceLoader.Exists(path);
            ExistsCache[path] = exists;
        }
        return exists ? path : null;
    }

    public static Texture2D? LoadTexture(string path)
    {
        if (TextureCache.TryGetValue(path, out var cached)) return cached;
        var texture = IfExists(path) is { } existing ? ResourceLoader.Load<Texture2D>(existing) : null;
        TextureCache[path] = texture;
        return texture;
    }

    public static string Snake(string pascal) => SnakeRegex().Replace(pascal, "_").ToLowerInvariant();

    public static string CardPortrait(Type cardType)
    {
        var school = (cardType.Namespace ?? "").Split('.').Last().ToLowerInvariant();
        return $"{Root}/card_portraits/{school}/{Snake(cardType.Name)}.png";
    }

    public static string PowerIcon(Type powerType) => $"{Root}/powers/{Snake(powerType.Name)}.png";
    public static string BigPowerIcon(Type powerType) => $"{Root}/powers/big/{Snake(powerType.Name)}.png";

    public static string RelicIcon(Type relicType) => $"{Root}/relics/{Snake(relicType.Name)}.png";
    public static string RelicOutline(Type relicType) => $"{Root}/relics/outline/{Snake(relicType.Name)}.png";
    public static string BigRelicIcon(Type relicType) => $"{Root}/relics/big/{Snake(relicType.Name)}.png";

    public static string Character(string file) => $"{Root}/character/{file}.png";

    /// <summary>Energy orb on card costs (74x74) and in card text (24x24). Null when missing.</summary>
    public static string? BigEnergyIcon => IfExists(Character("energy_big"));
    public static string? TextEnergyIcon => IfExists(Character("energy_text"));

    /// <summary>
    /// For the pools' EnergyColorName: BaseLib's own name (which uses the icons above) when both icons exist,
    /// otherwise the Ironclad's energy.
    /// </summary>
    public static string EnergyColorName(string customName) =>
        BigEnergyIcon != null && TextEnergyIcon != null ? customName : "ironclad";

    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])")]
    private static partial Regex SnakeRegex();
}
