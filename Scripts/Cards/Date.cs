using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using Reze.Scripts.Singletons;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// "约会" - 稀有攻击牌
// 多面3。造成1点伤害。给予1点炸弹。伪装<8：额外打出1次。
// 本回合每打出过一种不同类型的牌，伤害+3，炸弹+3。
[RegisterCard(typeof(RezeCardPool))]
public class Date : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Multifacet), HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];

    // 多面
    public override HashSet<CardKeyword> CanonicalKeywords => [
        RezeKeywords.Multifacet
    ];

    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(1m),
        new ExtraDamageVar(3m),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((CardModel card, Creature? _) =>
                MultifacetSingleton.GetPlayedTypeCount(card.Owner)),
        new CalculationExtraVar(3m),
        new CalculatedVar("Bomb")
            .WithMultiplier((CardModel card, Creature? _) =>
                MultifacetSingleton.GetPlayedTypeCount(card.Owner)),
        new DynamicVar("Multifacet", 3m)
    ];

    public Date() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 手动计算伤害和炸弹
        int baseDamage = (int)DynamicVars.CalculationBase.BaseValue;
        int extraDamage = (int)DynamicVars.ExtraDamage.BaseValue;
        int baseBomb = (int)DynamicVars.CalculationBase.BaseValue;
        int extraBomb = (int)DynamicVars.CalculationExtra.BaseValue;
        int playedTypes = MultifacetSingleton.GetPlayedTypeCount(Owner);

        int totalDamage = baseDamage + extraDamage * playedTypes;
        int totalBomb = baseBomb + extraBomb * playedTypes;

        // 轰炸加成
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            totalBomb += bombardment.BonusAmount;
        }

        // 执行效果
        await ExecuteHit(choiceContext, target, totalDamage, totalBomb);

        // 伪装<8：额外打出一次
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount < 8)
        {
            await ExecuteHit(choiceContext, target, totalDamage, totalBomb);
        }
    }

    private async Task ExecuteHit(PlayerChoiceContext choiceContext, Creature target, int damage, int bombAmount)
    {
        await DamageCmd.Attack(damage)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
    }

    // 升级后：多面从3变为4
    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
        DynamicVars.CalculationExtra.UpgradeValueBy(1m);
        DynamicVars["Multifacet"].UpgradeValueBy(1m);
    }
}
