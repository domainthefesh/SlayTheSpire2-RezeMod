using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 再生血 - 稀有能力牌（联机牌）
// 自身失去3点生命值，使所有队友获得10点生命值和1点能量。
[RegisterCard(typeof(RezeCardPool))]
public class RegenBlood : ModCardTemplate
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("SelfDamage", 3m),
        new DynamicVar("HealAmount", 10m),
        new EnergyVar(1)
    ];

    public RegenBlood() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 自身失去生命值
        int selfDamage = (int)DynamicVars["SelfDamage"].BaseValue;
        await CreatureCmd.Damage(choiceContext, Owner.Creature, selfDamage,
            ValueProp.Unblockable | ValueProp.Unpowered, this);

        // 给所有队友加血和能量
        int healAmount = (int)DynamicVars["HealAmount"].BaseValue;
        int energyAmount = DynamicVars["Energy"].IntValue;

        var combatState = Owner.Creature.CombatState;
        if (combatState != null)
        {
            // 获取所有队友（不包括自己）
            var allies = combatState.Players.Where(p => p != Owner).ToList();

            foreach (var ally in allies)
            {
                // 加血
                await CreatureCmd.Heal(ally.Creature, healAmount);
                // 加能量
                await PlayerCmd.GainEnergy(energyAmount, ally);
            }
        }
    }

    // 升级后：自身失去生命值减少
    protected override void OnUpgrade()
    {
        DynamicVars["SelfDamage"].UpgradeValueBy(-1m);
    }
}
