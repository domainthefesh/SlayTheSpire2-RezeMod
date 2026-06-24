using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 炸弹护腕 - 普通攻击牌
// 造成3点伤害。你每拥有一张打击牌之外的炸弹牌，额外造成3点伤害。
[RegisterCard(typeof(RezeCardPool))]
public class BombBracers : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>() ];
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(3m),
        new ExtraDamageVar(3m),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((CardModel card, Creature? _) =>
                card.Owner.PlayerCombatState?.AllCards.Count(
                    (CardModel c) => c.Tags.Contains(RezeTags.Bomb) && !c.Tags.Contains(CardTag.Strike)) ?? 0)
    ];

    public BombBracers() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 手动计算：CalculationBase + ExtraDamage * multiplier
        int baseDamage = (int)DynamicVars.CalculationBase.BaseValue;
        int extraDamage = (int)DynamicVars.ExtraDamage.BaseValue;
        int bombCardCount = Owner.PlayerCombatState?.AllCards.Count(
            c => c.Tags.Contains(RezeTags.Bomb) && !c.Tags.Contains(CardTag.Strike)) ?? 0;
        int totalDamage = baseDamage + extraDamage * bombCardCount;

        await DamageCmd.Attack(totalDamage)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);
    }

    // 升级后：额外伤害+2
    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
    }
}
