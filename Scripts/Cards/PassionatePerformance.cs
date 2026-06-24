using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 热烈演出 - 罕见技能牌
// 本回合获得6点临时轰炸。伪装<10：将1张灼伤加入弃牌堆。
[RegisterCard(typeof(RezeCardPool))]
public class PassionatePerformance : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<TempBombardmentPower>(), HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromCard<Burn>() ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bombardment", 6m)
    ];

    // 伪装<10时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            return disguiseCount < 10;
        }
    }

    public PassionatePerformance() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获得临时轰炸
        int bombardmentAmount = (int)DynamicVars["Bombardment"].BaseValue;
        await PowerCmd.Apply<TempBombardmentPower>(choiceContext, Owner.Creature, bombardmentAmount, Owner.Creature, this);

        // 伪装<10：将1张灼伤加入弃牌堆
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount < 10)
        {
            var combatState = Owner.Creature.CombatState;
            if (combatState != null)
            {
                var burn = combatState.CreateCard<Burn>(Owner);
                await CardPileCmd.AddGeneratedCardToCombat(burn, PileType.Discard, Owner);
            }
        }
    }

    // 升级：+2临时轰炸
    protected override void OnUpgrade()
    {
        DynamicVars["Bombardment"].UpgradeValueBy(2m);
    }
}
