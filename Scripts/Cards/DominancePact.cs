using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 支配契约 - 稀有技能牌
// 使目标保持当前意图不变，持续2回合。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class DominancePact : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<DominancePactPower>() ];

    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Duration", 2m)
    ];

    public DominancePact() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 施加支配契约能力
        int duration = (int)DynamicVars["Duration"].BaseValue;
        await PowerCmd.Apply<DominancePactPower>(choiceContext, target, duration, Owner.Creature, this);
    }

    // 升级后：持续时间+1
    protected override void OnUpgrade()
    {
        DynamicVars["Duration"].UpgradeValueBy(1m);
    }
}
