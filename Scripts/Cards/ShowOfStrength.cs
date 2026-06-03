using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 展示实力 - 普通攻击牌
// 对所有敌人造成5点伤害。给予所有敌人3层炸弹。若其中某个敌人处于虚弱状态，单独额外给予该敌人7层炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class ShowOfStrength : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5, ValueProp.Move),
        new DynamicVar("Bomb", 3m),
        new DynamicVar("BonusBomb", 7m)
    ];

    public ShowOfStrength() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        // 对所有敌人造成伤害
        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(enemy)
                .Execute(choiceContext);
        }

        // 给予所有敌人炸弹
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        int bonusBomb = (int)DynamicVars["BonusBomb"].BaseValue;

        // 含轰炸能力加成
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }

        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            int amount = bombAmount;

            // 如果该敌人处于虚弱状态，额外给予7层炸弹
            var weak = enemy.GetPower<WeakPower>();
            if (weak != null)
            {
                amount += bonusBomb;
            }

            await PowerCmd.Apply<BombPower>(choiceContext, enemy, amount, Owner.Creature, this);
        }
    }

    // 升级后：伤害+2，炸弹+2
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Bomb"].UpgradeValueBy(2m);
    }
}
