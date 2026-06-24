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

    // 第二回合：给予全体敌人6层炸弹，进入炸弹恶魔化。
    // 之后每回合：若不处于炸弹恶魔化，进入炸弹恶魔化。
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(base.Owner.Creature)) return;
        if (Owner.PlayerCombatState == null) return;

        int turnNumber = Owner.PlayerCombatState.TurnNumber;

        if (turnNumber == 2)
        {
            // 第二回合：给予全体敌人炸弹 + 进入恶魔化
            Flash();

            int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
            foreach (var enemy in combatState.HittableEnemies.Where(e => e.IsAlive))
            {
                await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, base.Owner.Creature, null);
            }

            await PowerCmd.Apply<BombDemonPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, null);
        }
        else if (turnNumber > 2)
        {
            // 之后每回合：若不处于恶魔化，进入恶魔化
            var bombDemon = base.Owner.Creature.GetPower<BombDemonPower>();
            if (bombDemon == null)
            {
                Flash();
                await PowerCmd.Apply<BombDemonPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, null);
            }
        }
    }
}
