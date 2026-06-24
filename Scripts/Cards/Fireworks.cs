using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 烟花 - 衍生攻击牌
// 对所有敌人造成6点伤害。给予所有敌人6层炸弹。若目标处于虚弱，额外给予1次炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class Fireworks : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<WeakPower>() ];
    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Token;
    private const TargetType targetType = TargetType.AllEnemies;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6, ValueProp.Move),
        new DynamicVar("Bomb", 6m)
    ];

    // 任意敌人处于虚弱时泛黄光
    protected override bool ShouldGlowGoldInternal => Owner.Creature.CombatState?.Enemies.Any(e => e.IsAlive && e.HasPower<WeakPower>()) ?? false;

    public Fireworks() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        // 对所有敌人造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .TargetingAllOpponents(combatState)
            .Execute(choiceContext);

        // 给予所有敌人炸弹
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }

        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            // 基础炸弹
            await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, Owner.Creature, this);

            // 若目标处于虚弱，额外给予1次炸弹
            var weak = enemy.GetPower<WeakPower>();
            if (weak != null)
            {
                await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, Owner.Creature, this);
            }
        }
    }

    // 升级后：伤害+2，炸弹+2
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Bomb"].UpgradeValueBy(2m);
    }
}
