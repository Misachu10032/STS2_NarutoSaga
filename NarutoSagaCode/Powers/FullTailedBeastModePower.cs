using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>完全尾兽化：尾兽化结束时，查克拉降到 5 层而不是 0，失去的生命减半。</summary>
public sealed class FullTailedBeastModePower : NarutoPower, IChakraListener
{
    public const int ChakraAfterMode = 5;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override string PlaceholderIcon => "demon_form_power";

    public void ModifyJinchurikiModeEnd(Player player, JinchurikiModeEndInfo info)
    {
        if (player.Creature != Owner) return;
        info.ChakraAfter = Math.Max(info.ChakraAfter, ChakraAfterMode);
        info.HpLoss /= 2;
    }
}