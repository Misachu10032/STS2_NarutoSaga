using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.ControllerInput;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens;
using NarutoSaga.NarutoSagaCode.Cards;

namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>
/// The bond list shown on top of the deck screen. Built from plain nodes, no scene needed.
/// Closes with the X button, the back / cancel key or a click outside the list.
/// </summary>
public static class BondListPanel
{
    private const string NodeName = "NarutoSagaBondList";
    private const string Gold = "#efc851";
    private const string Bright = "#fff6e2";
    private const string Dim = "#8b8578";

    private const int BlockMargin = 14;
    private const int CloseSize = 48;
    private const int SquadWidth = 300;
    private const int ShinobiWidth = 200;

    private static readonly string[] CloseHotkeys = [MegaInput.cancel, MegaInput.pauseAndBack, MegaInput.back];

    public static void Open(NDeckViewScreen screen, Player player, Control returnFocus)
    {
        if (screen.HasNode(NodeName)) return;

        var root = new Control { Name = NodeName, MouseFilter = Control.MouseFilterEnum.Stop };
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var shade = new ColorRect { Color = new Color(0, 0, 0, 0.7f), MouseFilter = Control.MouseFilterEnum.Ignore };
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(shade);
        Action close = () => { };
        var firstEntry = BuildContent(root, player, () => close());

        // The newest binding of a key wins, so while the list is open these keys close it and not the deck screen.
        var closing = false;
        Action pressed = () => { };
        close = () =>
        {
            if (closing || !GodotObject.IsInstanceValid(root)) return;
            closing = true;
            screen._grid.FocusBehaviorRecursive = Control.FocusBehaviorRecursiveEnum.Inherited;
            screen._backButton.Enable();
            if (NControllerManager.Instance?.IsUsingDirectionalNavigation == true) returnFocus.GrabFocus();
            root.QueueFreeSafely();
        };
        root.TreeExiting += () =>
        {
            foreach (var key in CloseHotkeys)
            {
                NHotkeyManager.Instance?.RemoveHotkeyPressedBinding(key, pressed);
                NHotkeyManager.Instance?.RemoveHotkeyReleasedBinding(key, close);
            }
        };
        root.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: false, ButtonIndex: MouseButton.Left or MouseButton.Right }) close();
        };

        screen._backButton.Disable();
        screen._grid.FocusBehaviorRecursive = Control.FocusBehaviorRecursiveEnum.Disabled;
        screen.AddChild(root);
        foreach (var key in CloseHotkeys)
        {
            NHotkeyManager.Instance?.PushHotkeyPressedBinding(key, pressed);
            NHotkeyManager.Instance?.PushHotkeyReleasedBinding(key, close);
        }
        if (NControllerManager.Instance?.IsUsingDirectionalNavigation == true) firstEntry?.GrabFocus();
    }

    /// <summary>Adds the window to <paramref name="root"/>; returns the first entry, for controller focus.</summary>
    private static Control? BuildContent(Control root, Player player, Action close)
    {
        var window = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop };
        window.AddThemeStyleboxOverride("panel", Box(new Color("1d1a24"), new Color(Gold), 3, 24));
        window.AnchorLeft = window.AnchorRight = 0.5f;
        window.AnchorBottom = 1f;
        window.OffsetLeft = -760;
        window.OffsetRight = 760;
        window.OffsetTop = 110;
        window.OffsetBottom = -50;
        root.AddChild(window);

        var column = Column(12);
        window.AddChild(column);
        var titleRow = Row();
        column.AddChild(titleRow);
        titleRow.AddChild(new Control { CustomMinimumSize = new Vector2(CloseSize, 0) }); // keeps the title centered
        titleRow.AddChild(Text($"[center][color={Gold}]{BondLoc.List("title")}[/color][/center]", 36));
        titleRow.AddChild(CloseButton(close));
        column.AddChild(Text($"[center][color={Bright}]{BondLoc.List("hint")}[/color][/center]", 20));

        column.AddChild(HeaderRow());

        var scroll = new ScrollContainer
        {
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            FollowFocus = true,
        };
        column.AddChild(scroll);
        var sections = Column(14);
        sections.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        scroll.AddChild(sections);

        Control? first = null;
        var owned = BondRules.DeckCards(player).Select(c => c.Id).ToHashSet();
        foreach (var faction in BondCatalog.All().GroupBy(e => e.Faction).OrderBy(g => g.Key))
        {
            sections.AddChild(Text($"[color={FactionColor(faction.Key)}]{BondLoc.FactionName(faction.Key)}[/color]", 30));
            // The pair and the trio of a squad share one block; each cross-squad pair gets its own.
            foreach (var block in faction.GroupBy(e => e.Squad != Squad.None ? (object)e.Squad : e))
            {
                var node = BlockNode(player, block.ToList(), card => owned.Contains(card.Id));
                sections.AddChild(node);
                first ??= node;
            }
        }
        return first;
    }

    /// <summary>Mouse only: on a controller the back button closes the list.</summary>
    private static Button CloseButton(Action close)
    {
        var button = new Button
        {
            Text = "×",
            CustomMinimumSize = new Vector2(CloseSize, CloseSize),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            FocusMode = Control.FocusModeEnum.None,
        };
        button.AddThemeFontOverride("font", ResourceLoader.Load<Font>("res://themes/kreon_bold_shared.tres"));
        button.AddThemeFontSizeOverride("font_size", 36);
        button.AddThemeColorOverride("font_color", new Color(Gold));
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        button.AddThemeColorOverride("font_pressed_color", Colors.White);
        button.AddThemeStyleboxOverride("normal", Box(new Color("2c2836"), new Color(Gold), 2, 0));
        button.AddThemeStyleboxOverride("hover", Box(new Color("a83a34"), new Color(Gold), 2, 0));
        button.AddThemeStyleboxOverride("pressed", Box(new Color("7a2824"), new Color(Gold), 2, 0));
        button.Pressed += () =>
        {
            SfxCmd.Play("event:/sfx/ui/clicks/ui_click");
            close();
        };
        return button;
    }

    private static Control HeaderRow()
    {
        // Same side margins as the blocks below, so the columns line up.
        var margin = new MarginContainer();
        margin.AddThemeConstantOverride("margin_left", BlockMargin);
        margin.AddThemeConstantOverride("margin_right", BlockMargin);
        var row = Row();
        margin.AddChild(row);
        row.AddChild(Text($"[color={Gold}]{BondLoc.List("columnSquad")}[/color]", 24, SquadWidth));
        row.AddChild(Text($"[color={Gold}]{BondLoc.List("columnShinobi")}[/color]", 24, ShinobiWidth));
        row.AddChild(Text($"[color={Gold}]{BondLoc.List("columnCards")}[/color]", 24));
        return margin;
    }

    /// <summary>One squad (or cross-squad pair): name and status on the left, one line per character on the right.</summary>
    private static Control BlockNode(Player player, IReadOnlyList<BondEntry> entries, Func<NarutoCard, bool> isOwned)
    {
        var normal = Box(new Color("2c2836"), new Color("4a4458"), 2, BlockMargin);
        var focused = Box(new Color("3a3448"), new Color(Gold), 2, BlockMargin);
        var panel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            FocusMode = Control.FocusModeEnum.All,
            MouseFilter = Control.MouseFilterEnum.Pass,
        };
        panel.AddThemeStyleboxOverride("panel", normal);
        panel.FocusEntered += () => panel.AddThemeStyleboxOverride("panel", focused);
        panel.FocusExited += () => panel.AddThemeStyleboxOverride("panel", normal);

        var row = Row();
        panel.AddChild(row);

        var squad = entries[0].Squad;
        var left = new List<string>();
        if (squad != Squad.None) left.Add($"[font_size=26][color={Bright}]{BondLoc.SquadName(squad)}[/color][/font_size]");
        foreach (var entry in entries.OrderBy(e => e.Kind))
        {
            var status = BondCatalog.StatusOf(player, entry);
            var kind = BondLoc.KindName(entry.Kind);
            // Missing cards: no text, the greyed-out cards already show it.
            var text = status == BondStatus.Missing ? "" : $"[color={StatusColor(status)}]{BondLoc.List("status" + status)}[/color]";
            left.Add(squad != Squad.None
                ? $"[color={Gold}]{kind}[/color]  {text}"
                : $"[font_size=26][color={Bright}]{kind}[/color][/font_size]" + (text == "" ? "" : "\n" + text));
        }
        row.AddChild(Text(string.Join("\n", left), 20, SquadWidth));

        var members = Column(8);
        members.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        row.AddChild(members);
        // Trio entries come first and hold every usable card of their members; the pair adds the other characters.
        foreach (var (shinobi, cards) in entries.SelectMany(e => e.Members).DistinctBy(m => m.Shinobi))
        {
            var line = Row();
            members.AddChild(line);
            line.AddChild(Text($"[color={Gold}]{BondLoc.ShinobiName(shinobi)}[/color]", 22, ShinobiWidth));
            line.AddChild(Text(string.Join($"[color={Dim}] / [/color]", cards.Select(c => CardText(c, isOwned(c)))), 22));
        }
        return panel;
    }

    private static string CardText(NarutoCard card, bool owned) => $"[color={(owned ? Bright : Dim)}]{card.Title}[/color]";

    private static string FactionColor(Faction faction) => faction switch
    {
        Faction.Konoha => "#7fd16b",
        Faction.Rogue => "#e8685f",
        _ => "#7cc4ea",
    };

    private static string StatusColor(BondStatus status) => status switch
    {
        BondStatus.Formed => "#7fd16b",
        BondStatus.Ready => "#7cc4ea",
        BondStatus.NeedsPair => "#e6a95a",
        BondStatus.Locked => "#e8685f",
        _ => Dim,
    };

    private static VBoxContainer Column(int separation)
    {
        var box = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        box.AddThemeConstantOverride("separation", separation);
        return box;
    }

    private static HBoxContainer Row()
    {
        var box = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Pass };
        box.AddThemeConstantOverride("separation", 16);
        return box;
    }

    private static StyleBoxFlat Box(Color fill, Color border, int borderWidth, int margin)
    {
        var box = new StyleBoxFlat { BgColor = fill, BorderColor = border };
        box.SetBorderWidthAll(borderWidth);
        box.SetCornerRadiusAll(10);
        box.SetContentMarginAll(margin);
        return box;
    }

    /// <summary>
    /// The game's own text label: it swaps in the right font for Chinese by itself.
    /// With a <paramref name="width"/> it is a fixed column, otherwise it takes the remaining space.
    /// </summary>
    private static MegaRichTextLabel Text(string bbcode, int size, int width = 0)
    {
        var label = new MegaRichTextLabel
        {
            AutoSizeEnabled = false,
            BbcodeEnabled = true,
            FitContent = true,
            ScrollActive = false,
            CustomMinimumSize = new Vector2(width, 0),
            SizeFlagsHorizontal = width > 0 ? Control.SizeFlags.Fill : Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("normal_font", ResourceLoader.Load<Font>("res://themes/kreon_regular_shared.tres"));
        label.AddThemeFontOverride("bold_font", ResourceLoader.Load<Font>("res://themes/kreon_bold_shared.tres"));
        label.AddThemeFontSizeOverride("normal_font_size", size);
        label.Text = bbcode;
        return label;
    }
}
