using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using NarutoSaga.NarutoSagaCode.Character;
using NarutoSaga.NarutoSagaCode.Core;

namespace NarutoSaga.NarutoSagaCode.Cards;

/// <summary>
/// Base class for every card of the Nameless Jinchuriki.
/// Art is a placeholder for now (see <see cref="Placeholders"/>).
/// </summary>
[Pool(typeof(NarutoCardPool))]
public abstract class NarutoCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
    public override string PortraitPath => Placeholders.CardPortrait;
    public override string BetaPortraitPath => Placeholders.CardPortrait;
}
