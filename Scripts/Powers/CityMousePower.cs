using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts.CardTags;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 城中之鼠能力
// 每回合第一次打出技能牌后，获得4点活力；第一次打出攻击牌后，获得4点临时敏捷；第一次打出能力牌时，给予敌方全体6点炸弹。
[RegisterPower]
public class CityMousePower : ModPowerTemplate
{
    private class Data
    {
        public bool skillPlayedThisTurn;
        public bool attackPlayedThisTurn;
        public bool powerPlayedThisTurn;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override object InitInternalData()
    {
        return new Data();
    }

    // 每回合开始时重置计数
    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return Task.CompletedTask;
        GetInternalData<Data>().skillPlayedThisTurn = false;
        GetInternalData<Data>().attackPlayedThisTurn = false;
        GetInternalData<Data>().powerPlayedThisTurn = false;
        return Task.CompletedTask;
    }

    // 打出卡牌后触发效果
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 检查是否是自己的牌
        if (cardPlay.Card.Owner.Creature != Owner) return;

        var data = GetInternalData<Data>();

        // 技能牌：获得活力
        if (cardPlay.Card.Type == CardType.Skill && !data.skillPlayedThisTurn)
        {
            data.skillPlayedThisTurn = true;
            await PowerCmd.Apply<VigorPower>(choiceContext, Owner, Amount, Owner, null);
        }
        // 攻击牌：获得临时敏捷
        else if (cardPlay.Card.Type == CardType.Attack && !data.attackPlayedThisTurn)
        {
            data.attackPlayedThisTurn = true;
            await PowerCmd.Apply<AnticipatePower>(choiceContext, Owner, Amount, Owner, null);
        }
        // 能力牌：给予敌方全体炸弹
        else if (cardPlay.Card.Type == CardType.Power && !data.powerPlayedThisTurn)
        {
            data.powerPlayedThisTurn = true;
            var combatState = Owner.CombatState;
            if (combatState != null)
            {
                foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
                {
                    await PowerCmd.Apply<BombPower>(choiceContext, enemy, Amount, Owner, null);
                }
            }
        }
    }
}
