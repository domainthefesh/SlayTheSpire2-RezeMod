using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 定时炸弹能力
// 下回合获得能量，并给予全体敌人炸弹。
[RegisterPower]
public class TimeBombPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _bombAmount;

    public void SetBombAmount(int amount)
    {
        _bombAmount = amount;
    }

    // 下回合开始时触发
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;

        // 获得能量
        var player = Owner.Player;
        if (player != null)
        {
            await PlayerCmd.GainEnergy(Amount, player);
        }

        // 给予全体敌人炸弹
        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<BombPower>(new ThrowingPlayerChoiceContext(), enemy, _bombAmount, Owner, null);
        }

        // 移除自身
        await PowerCmd.Remove(this);
    }
}
