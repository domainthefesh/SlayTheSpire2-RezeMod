using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 天使锁定能力
// 回合结束时降低一层。层数归零时，使持有者直接死亡。
[RegisterPower]
public class AngelLockPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // 回合结束时降低一层
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side) return;
        if (!Owner.IsAlive) return;

        // 降低一层
        await PowerCmd.ModifyAmount(choiceContext, this, -1m, null, null);

        // 层数归零时，使持有者直接死亡
        if (Amount <= 0)
        {
            await CreatureCmd.Kill(Owner);
        }
    }
}
