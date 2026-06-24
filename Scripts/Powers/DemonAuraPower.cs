using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 恶魔之气能力
// 回合开始时额外获得1点能量，抽一张牌。
[RegisterPower]
public class DemonAuraPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // 回合开始时获得能量和抽牌
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return;

        // 获得能量和抽牌
        var player = Owner.Player;
        if (player != null)
        {
            await PlayerCmd.GainEnergy(Amount, player);
            await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), 1, player, true);
        }
    }
}
