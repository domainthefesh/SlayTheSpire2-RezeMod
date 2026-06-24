using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

[RegisterPower]
public class BombDemonPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // 应用时（不触发轰炸连绵，轰炸连绵仅在回合开始时触发）
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        return Task.CompletedTask;
    }

    // 持有者阵营回合开始时触发轰炸连绵
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side) return;
        if (!Owner.IsAlive) return;

        // 轰炸连绵：+4 层轰炸
        await PerformBombardmentContinuous();

        // 狂轰滥炸：额外触发一次轰炸连绵
        RelentlessBombardmentPower? relentless = Owner.GetPower<RelentlessBombardmentPower>();
        if (relentless != null)
        {
            await PerformBombardmentContinuous();
        }
    }

    // 移除时级联清理伴随能力
    public override async Task AfterRemoved(Creature oldOwner)
    {
        // 烟火大会能力：离开时给予虚弱
        FireworksFestivalPower? fireworks = oldOwner.GetPower<FireworksFestivalPower>();
        if (fireworks != null)
        {
            await fireworks.OnBombDevilFormRemoved(oldOwner);
        }

        BombardmentPower? bombardment = oldOwner.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            await PowerCmd.Remove(bombardment);
        }
    }

    // 轰炸连绵：+4 层轰炸
    private async Task PerformBombardmentContinuous()
    {
        await PowerCmd.Apply<BombardmentPower>(new ThrowingPlayerChoiceContext(), Owner, 4, Owner, null);
    }

    // 供打击牌查询：炸弹恶魔化下额外给予的炸弹层数
    public static int GetExtraBombAmountForStrike(Creature dealer)
    {
        return dealer.GetPower<BombDemonPower>() != null ? 1 : 0;
    }
}
