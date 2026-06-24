using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 东京热能力
// 回合开始时，使全体敌人获得热浪。
[RegisterPower]
public class TokyoHeatPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // 持有者阵营回合开始时触发
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side) return;
        if (!participants.Contains(Owner)) return;
        if (!Owner.IsAlive) return;

        // 给予全体敌人热浪
        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<HeatWavePower>(new ThrowingPlayerChoiceContext(), enemy, Amount, Owner, null);
        }
    }
}
