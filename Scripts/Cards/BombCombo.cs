using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using Reze.Scripts.Singletons;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 炸弹套餐 - 罕见攻击牌
// 造成5点伤害，给予6层炸弹。本回合每打出一张炸弹牌，额外给予一次炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class BombCombo : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>() ];

    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5, ValueProp.Move),
        new DynamicVar("Bomb", 6m)
    ];

    public BombCombo() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 给予炸弹
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }

        // 基础炸弹
        await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);

        // 本回合每打出一张炸弹牌，额外给予一次炸弹
        int bombCardCount = BombPlayTrackerSingleton.GetBombCardCountThisTurn(Owner);
        for (int i = 0; i < bombCardCount; i++)
        {
            await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
        }
    }

    // 升级后：炸弹+3
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(3m);
    }
}
