using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Reze.Scripts.CardTags;

[RegisterOwnedCardTag(nameof(Bomb))]
public class RezeTags
{
    public static readonly CardTag Bomb = ModContentRegistry.GetQualifiedCardTagId(Entry.ModId, nameof(Bomb)).GetModCardTag();
}
