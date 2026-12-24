using NarutoSaga.NarutoSagaCode.Cards.Genjutsu;
using NarutoSaga.NarutoSagaCode.Cards.Rampage;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using NarutoSaga.NarutoSagaCode.Cards.General;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Powers;

/// <summary>寄坏虫：使一名敌人本回合失去力量 (uses the base game temporary Strength logic).</summary>
public sealed class ParasiticInsectsPower : TemporaryStrengthPower, ICustomPower
{
    public override AbstractModel OriginModel => ModelDb.Card<ParasiticInsects>();
    protected override bool IsPositive => false;

    public string? CustomPackedIconPath =>
        Art.IfExists(Art.PowerIcon(GetType())) ?? Placeholders.PowerIcon("piercing_wail_power");
    public string? CustomBigIconPath =>
        Art.IfExists(Art.BigPowerIcon(GetType())) ?? Placeholders.BigPowerIcon("piercing_wail_power");
    public string? CustomBigBetaIconPath => null;
}

/// <summary>八门遁甲·开门：本回合获得力量 (base game temporary Strength, removed at the end of turn).</summary>
public sealed class FirstGateOpeningPower : TemporaryStrengthPower, ICustomPower
{
    public override AbstractModel OriginModel => ModelDb.Card<FirstGateOpening>();

    public string? CustomPackedIconPath =>
        Art.IfExists(Art.PowerIcon(GetType())) ?? Placeholders.PowerIcon("flex_potion_power");
    public string? CustomBigIconPath =>
        Art.IfExists(Art.BigPowerIcon(GetType())) ?? Placeholders.BigPowerIcon("flex_potion_power");
    public string? CustomBigBetaIconPath => null;
}

/// <summary>影子模仿术：使一名敌人本回合失去力量（原影首缚之术的效果，影首缚之术本版本暂时删除）.</summary>
public sealed class ShadowImitationPower : TemporaryStrengthPower, ICustomPower
{
    public override AbstractModel OriginModel => ModelDb.Card<ShadowImitation>();
    protected override bool IsPositive => false;

    public string? CustomPackedIconPath =>
        Art.IfExists(Art.PowerIcon(GetType())) ?? Placeholders.PowerIcon("piercing_wail_power");
    public string? CustomBigIconPath =>
        Art.IfExists(Art.BigPowerIcon(GetType())) ?? Placeholders.BigPowerIcon("piercing_wail_power");
    public string? CustomBigBetaIconPath => null;
}