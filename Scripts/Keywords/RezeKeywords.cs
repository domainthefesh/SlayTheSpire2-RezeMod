using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Reze.Scripts.Keywords;

[RegisterOwnedCardKeyword(nameof(Detonate), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
public class RezeKeywords
{
    public static readonly CardKeyword Detonate = ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(Detonate)).GetModCardKeyword();
}
