using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 核弹 - 稀有攻击牌
// 给予所有敌人50层炸弹。退出炸弹恶魔化。
[RegisterCard(typeof(RezeCardPool))]
public class NuclearBomb : ModCardTemplate
{
    private const int energyCost = 3;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 50m)
    ];

    public NuclearBomb() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        // 给予所有敌人炸弹（含轰炸能力加成）
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }

        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, Owner.Creature, this);
        }

        // 退出炸弹恶魔化
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Remove(bombDemon);
        }
    }

    // 升级后：炸弹+20
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(20m);
    }
}
