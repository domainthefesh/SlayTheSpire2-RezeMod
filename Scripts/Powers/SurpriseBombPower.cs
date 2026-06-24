using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 惊喜炸弹能力
// 每回合第一次引爆时，炸弹层数减半而非去除（升级后不变）。
[RegisterPower]
public class SurpriseBombPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private bool _firstDetonateThisTurn = true;
    private bool _isUpgraded;

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        _isUpgraded = cardSource?.IsUpgraded ?? false;
        _firstDetonateThisTurn = true;
        return Task.CompletedTask;
    }

    // 每回合开始时重置
    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return Task.CompletedTask;
        _firstDetonateThisTurn = true;
        return Task.CompletedTask;
    }

    // 供 DetonateSingleton 查询：是否应修改引爆行为
    // 返回值：0 = 不修改, 1 = 减半, 2 = 不变
    public int GetDetonateModification()
    {
        if (!_firstDetonateThisTurn) return 0;

        _firstDetonateThisTurn = false;
        return _isUpgraded ? 2 : 1;
    }
}
