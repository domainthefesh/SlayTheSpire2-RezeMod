using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 过饱和轰炸能力
// 当你处于炸弹恶魔化时，每回合额外触发1次轰炸显形。
[RegisterPower]
public class OversaturatedBombardmentPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // 由 BombDemonPower 在回合开始时调用
    // 需要在 BombDemonPower.AfterSideTurnStart() 中添加检查：
    // var oversaturated = Owner.GetPower<OversaturatedBombardmentPower>();
    // if (oversaturated != null) await PerformBombardmentReveal();
    public async Task PerformExtraBombardmentReveal(PlayerChoiceContext choiceContext, Creature owner)
    {
        var bombDemon = owner.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Apply<BombardmentPower>(choiceContext, owner, 4, owner, null);
            await PowerCmd.Apply<IdentityExposedPower>(choiceContext, owner, 1, owner, null);
        }
    }
}
