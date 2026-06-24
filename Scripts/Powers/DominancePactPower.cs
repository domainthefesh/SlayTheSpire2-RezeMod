using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 支配契约能力
// 使目标保持当前意图不变，持续N回合。
[RegisterPower]
public class DominancePactPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private string? _lockedMoveId;

    // 施加时记录当前意图ID
    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (target.Monster != null)
        {
            _lockedMoveId = target.Monster.NextMove?.Id;
        }
        return Task.CompletedTask;
    }

    // 玩家回合开始时，强制恢复锁定的意图（方便玩家查看）
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        // 强制恢复锁定的意图
        RestoreLockedIntent();

        // 减少层数
        if (Amount <= 1)
        {
            await PowerCmd.Remove(this);
        }
        else
        {
            SetAmount(Amount - 1);
        }
    }

    private void RestoreLockedIntent()
    {
        if (_lockedMoveId == null || Owner.Monster == null) return;

        var stateMachine = Owner.Monster.MoveStateMachine;
        if (stateMachine == null) return;

        // 从状态机中找到锁定的意图状态
        if (stateMachine.States.TryGetValue(_lockedMoveId, out var lockedState) && lockedState is MoveState lockedMove)
        {
            // 强制设置回锁定的意图
            Owner.Monster.SetMoveImmediate(lockedMove, true);
        }
    }
}
