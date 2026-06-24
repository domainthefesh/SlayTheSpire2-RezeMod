using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 戏谑 - 罕见攻击牌
// 造成24点伤害。若敌人意图为攻击，造成双倍伤害。
[RegisterCard(typeof(RezeCardPool))]
public class Mockery : ModCardTemplate
{
    private const int energyCost = 3;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(24m),
        new ExtraDamageVar(24m),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((CardModel _, Creature? target) =>
                target?.Monster?.IntendsToAttack == true ? 1m : 0m)
    ];

    // 意图为攻击时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var combatState = Owner.Creature.CombatState;
            if (combatState == null) return false;
            foreach (var enemy in combatState.Enemies)
            {
                if (enemy.IsAlive && enemy.Monster?.IntendsToAttack == true)
                    return true;
            }
            return false;
        }
    }

    public Mockery() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 目标相关乘数，手动计算
        int baseDamage = (int)DynamicVars.CalculationBase.BaseValue;
        int extraDamage = (int)DynamicVars.ExtraDamage.BaseValue;
        int multiplier = target.Monster?.IntendsToAttack == true ? 1 : 0;
        int totalDamage = baseDamage + extraDamage * multiplier;

        await DamageCmd.Attack(totalDamage)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);
    }

    // 升级后：伤害+3
    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
        DynamicVars.ExtraDamage.UpgradeValueBy(3m);
    }
}
