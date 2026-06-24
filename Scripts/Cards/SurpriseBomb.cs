using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 惊喜炸弹 - 罕见能力牌
// 虚无。每回合第一次引爆时，炸弹层数减半而非去除。
[RegisterCard(typeof(RezeCardPool))]
public class SurpriseBomb : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<SurpriseBombPower>() ];
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 虚无
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Ethereal
    ];

    public SurpriseBomb() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加惊喜炸弹能力
        await PowerCmd.Apply<SurpriseBombPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级：改为炸弹层数不变
    protected override void OnUpgrade()
    {
        // 升级效果在 SurpriseBombPower 中通过 IsUpgraded 判断
    }
}
