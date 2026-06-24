using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 沉入水底 - 罕见技能牌
// 获得7点格挡。如果伪装大于15，额外获得2次格挡。
[RegisterCard(typeof(RezeCardPool))]
public class Submerged : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<BombDemonPower>(), HoverTipFactory.Static(StaticHoverTip.Block) ];
    public override bool GainsBlock => true;

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(7m, ValueProp.Move),
        new DynamicVar("BonusTimes", 2m)
    ];

    // 伪装>15时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            return disguise != null && disguise.DisguiseCount > 15;
        }
    }

    public Submerged() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获得基础格挡
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        // 如果伪装大于15，额外获得2次格挡
        var disguise = Owner.GetRelic<CarefulDisguise>();
        if (disguise != null && disguise.DisguiseCount > 15)
        {
            int bonusTimes = (int)DynamicVars["BonusTimes"].BaseValue;
            for (int i = 0; i < bonusTimes; i++)
            {
                await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
            }
        }
    }

    // 升级后：格挡+3
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}
