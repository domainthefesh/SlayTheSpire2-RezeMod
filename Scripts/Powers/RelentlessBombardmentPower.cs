using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 狂轰滥炸能力
// 恶魔化时每回合额外触发一次轰炸连绵。获得能力后每2回合结束时，伪装+1。
[RegisterPower]
public class RelentlessBombardmentPower : ModPowerTemplate
{
    private class Data
    {
        public int turnsSinceApplied;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object InitInternalData()
    {
        return new Data();
    }

    // 获得能力时初始化计数
    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        GetInternalData<Data>().turnsSinceApplied = 0;
        return Task.CompletedTask;
    }

    // 每回合开始时递增计数
    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return Task.CompletedTask;
        GetInternalData<Data>().turnsSinceApplied++;
        return Task.CompletedTask;
    }

    // 每2回合结束时，伪装+1
    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return Task.CompletedTask;

        var data = GetInternalData<Data>();

        // 每2回合触发一次（获得能力后的第2、4、6...回合结束时）
        if (data.turnsSinceApplied > 0 && data.turnsSinceApplied % 2 == 0)
        {
            var disguise = Owner.Player?.GetRelic<CarefulDisguise>();
            if (disguise != null)
            {
                disguise.DisguiseCount += 1;
            }
        }

        return Task.CompletedTask;
    }
}
