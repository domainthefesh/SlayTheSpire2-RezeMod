using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 炸弹恶魔的心脏能力
// 每出一张牌，给予敌方全体（2+能力层数）层炸弹。回合结束时增加一层。
[RegisterPower]
public class HeartOfBombDemonPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // 每出一张牌时触发
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.CombatState;
        if (combatState == null) return;

        // 给予敌方全体（2+能力层数）层炸弹
        int bombAmount = 2 + Amount;
        var bombardment = Owner.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }

        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, Owner, cardPlay.Card);
        }
    }

    // 回合结束时增加一层
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side) return;
        if (!Owner.IsAlive) return;

        await PowerCmd.ModifyAmount(choiceContext, this, 1m, null, null);
    }
}
