using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Reze.Scripts.Keywords;

[RegisterOwnedCardKeyword(nameof(Detonate), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
[RegisterOwnedCardKeyword(nameof(Disguise), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
[RegisterOwnedCardKeyword(nameof(HeartSelect), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
[RegisterOwnedCardKeyword(nameof(Multifacet), CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.BeforeCardDescription)]
public class RezeKeywords
{
    public static readonly CardKeyword Detonate = ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(Detonate)).GetModCardKeyword();
    public static readonly CardKeyword Disguise = ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(Disguise)).GetModCardKeyword();
    public static readonly CardKeyword HeartSelect = ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(HeartSelect)).GetModCardKeyword();
    public static readonly CardKeyword Multifacet = ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(Multifacet)).GetModCardKeyword();
}
