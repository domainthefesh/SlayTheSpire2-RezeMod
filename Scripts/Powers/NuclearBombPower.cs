using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 核弹能力（Debuff）
// 每回合开始时给予自身炸弹和中毒，持续N回合。
[RegisterPower]
public class NuclearBombPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _poisonAmount;

    public void SetPoisonAmount(int amount)
    {
        _poisonAmount = amount;
    }

    // 玩家回合开始时触发（敌人身上的debuff在玩家回合开始时触发）
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!Owner.IsAlive) return;

        int bombAmount = Amount;

        // 给予自身炸弹和中毒
        await PowerCmd.Apply<BombPower>(new ThrowingPlayerChoiceContext(), Owner, bombAmount, Owner, null);
        await PowerCmd.Apply<PoisonPower>(new ThrowingPlayerChoiceContext(), Owner, _poisonAmount, Owner, null);

        // 减少持续回合
        await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, -1m, null, null);

        // 回合数归零时移除
        if (Amount <= 0)
        {
            await PowerCmd.Remove(this);
        }
    }
}
