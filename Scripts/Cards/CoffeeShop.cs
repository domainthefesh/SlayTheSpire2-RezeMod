using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 咖啡店 - 罕见技能牌
// 消耗。降低2层伪装。
[RegisterCard(typeof(RezeCardPool))]
public class CoffeeShop : ModCardTemplate
{
    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Exhaust
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("DisguiseDown", 2m)
    ];

    public CoffeeShop() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var disguise = Owner.GetRelic<CarefulDisguise>();
        if (disguise != null)
        {
            int disguiseDown = (int)DynamicVars["DisguiseDown"].BaseValue;
            disguise.DisguiseCount -= disguiseDown;
        }
        await Task.CompletedTask;
    }

    // 升级：变为0费
    protected override void OnUpgrade()
    {
        EnergyCost.AddThisCombat(-1);
    }
}
