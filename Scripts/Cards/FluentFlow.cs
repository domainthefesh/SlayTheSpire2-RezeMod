using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 行云流水 - 普通技能牌
// 获得2点格挡4次。
[RegisterCard(typeof(RezeCardPool))]
public class FluentFlow : ModCardTemplate
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.Static(StaticHoverTip.Block) ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Block", 2m),
        new DynamicVar("Hits", 4m)
    ];

    public FluentFlow() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int blockAmount = (int)DynamicVars["Block"].BaseValue;
        int hits = (int)DynamicVars["Hits"].BaseValue;

        for (int i = 0; i < hits; i++)
        {
            await CreatureCmd.GainBlock(Owner.Creature, blockAmount, ValueProp.Move, cardPlay);
        }
    }

    // 升级：变为6次
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(2m);
    }
}
