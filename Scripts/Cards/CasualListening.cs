using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 随心一听 - 稀有能力牌
// 回合开始时，将两张随机心选牌加入抽牌堆，加入的牌获得虚无。
[RegisterCard(typeof(RezeCardPool))]
public class CasualListening : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect), HoverTipFactory.FromPower<CasualListeningPower>() ];

    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("CardCount", 2m)
    ];

    public CasualListening() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加随心听能力
        int cardCount = (int)DynamicVars["CardCount"].BaseValue;
        await PowerCmd.Apply<CasualListeningPower>(choiceContext, Owner.Creature, cardCount, Owner.Creature, this);
    }

    // 升级后：获得固有
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
