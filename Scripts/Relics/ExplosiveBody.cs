using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

// 爆亡吾身 - Ancient遗物
// 每场战斗第2、3、4个回合，每回合给予全体单位8点炸弹。
[RegisterRelic(typeof(RezeRelicPool))]
public class ExplosiveBody : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 8m)
    ];

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    // 在第2、3、4回合的玩家回合开始时，给予全体敌人炸弹
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (Owner.PlayerCombatState == null) return;
        if (!participants.Contains(base.Owner.Creature)) return;

        int turnNumber = base.Owner.PlayerCombatState.TurnNumber;
        if (turnNumber >= 2 && turnNumber <= 4)
        {
            var aliveEnemies = combatState.HittableEnemies.Where(e => e.IsAlive).ToList();
            if (aliveEnemies.Count > 0)
            {
                Flash();
                int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
                foreach (var enemy in aliveEnemies)
                {
                    await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, base.Owner.Creature, null);
                }
            }
        }
    }
}
