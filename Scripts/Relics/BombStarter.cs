using System;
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

[RegisterRelic(typeof(RezeRelicPool))]
[RegisterCharacterStarterRelic(typeof(Reze))]
public class BombStarter : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Bomb", 6m)];

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    // 第二个回合开始时，给予随机敌人6层炸弹
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (Owner.PlayerCombatState == null) return;
        if (participants.Contains(base.Owner.Creature) && base.Owner.PlayerCombatState.TurnNumber == 2)
        {
            var aliveEnemies = combatState.HittableEnemies.Where(e => e.IsAlive).ToList();
            if (aliveEnemies.Count > 0)
            {
                Flash();
                var randomEnemy = aliveEnemies[Random.Shared.Next(aliveEnemies.Count)];
                await PowerCmd.Apply<BombPower>(choiceContext, randomEnemy, (int)DynamicVars["Bomb"].BaseValue, base.Owner.Creature, null);
            }
        }
    }
}