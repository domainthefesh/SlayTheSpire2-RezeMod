using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 核弹 - 稀有攻击牌
// 对全体敌人造成30点伤害。接下来两个回合开始时，给予对方5层炸弹和5层中毒。退出炸弹恶魔化。
[RegisterCard(typeof(RezeCardPool))]
public class NuclearBomb : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<NuclearBombPower>() ];
    private const int energyCost = 3;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AllEnemies;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(30, ValueProp.Move),
        new DynamicVar("Bomb", 5m),
        new DynamicVar("Poison", 5m),
        new DynamicVar("Turns", 2m)
    ];

    public NuclearBomb() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        // 对全体敌人造成30点伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .TargetingAllOpponents(combatState)
            .Execute(choiceContext);

        // 施加核弹能力到每个敌人（接下来2回合给予炸弹+中毒）
        int turns = (int)DynamicVars["Turns"].BaseValue;
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        int poisonAmount = (int)DynamicVars["Poison"].BaseValue;

        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<NuclearBombPower>(choiceContext, enemy, turns, Owner.Creature, this);
            var power = enemy.GetPower<NuclearBombPower>();
            if (power != null)
            {
                power.SetPoisonAmount(poisonAmount);
            }
        }

        // 退出炸弹恶魔化
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Remove(bombDemon);
        }
    }

    // 升级后：伤害+10
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(10);
    }
}
