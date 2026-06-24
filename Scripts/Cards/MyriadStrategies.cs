using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using Reze.Scripts.Singletons;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 千方百策 - 罕见攻击牌
// 多面2。造成2点伤害3次。
[RegisterCard(typeof(RezeCardPool))]
public class MyriadStrategies : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Multifacet) ];

    // 多面
    public override HashSet<CardKeyword> CanonicalKeywords => [
        RezeKeywords.Multifacet
    ];

    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(2m),
        new ExtraDamageVar(2m),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((CardModel card, Creature? _) =>
                MultifacetSingleton.GetPlayedTypeCount(card.Owner)),
        new DynamicVar("Hits", 3m),
        new DynamicVar("Multifacet", 2m)
    ];

    public MyriadStrategies() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 手动计算伤害
        int baseDamage = (int)DynamicVars.CalculationBase.BaseValue;
        int extraDamage = (int)DynamicVars.ExtraDamage.BaseValue;
        int playedTypes = MultifacetSingleton.GetPlayedTypeCount(Owner);
        int totalDamage = baseDamage + extraDamage * playedTypes;

        int hits = (int)DynamicVars["Hits"].BaseValue;

        for (int i = 0; i < hits; i++)
        {
            await DamageCmd.Attack(totalDamage)
                .FromCard(this)
                .Targeting(target)
                .Execute(choiceContext);
        }
    }

    // 升级后：次数+1
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
