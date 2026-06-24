using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 无路可退能力
// 回合结束时，对随机敌人打出手牌中的所有炸弹牌。
[RegisterPower]
public class NoRetreatPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // 回合结束时自动打出炸弹牌
    public override async Task AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;

        // 获取手牌中的所有炸弹牌
        var hand = PileType.Hand.GetPile(Owner.Player);
        var bombCards = hand.Cards.Where(c => c.Tags.Contains(RezeTags.Bomb)).ToList();

        // 对随机敌人打出每张炸弹牌
        var combatState = Owner.CombatState;
        if (combatState == null) return;

        var aliveEnemies = combatState.Enemies.Where(e => e.IsAlive).ToList();
        if (aliveEnemies.Count == 0) return;

        foreach (var card in bombCards)
        {
            // 随机选择一个敌人
            var randomTarget = aliveEnemies[Random.Shared.Next(aliveEnemies.Count)];
            await CardCmd.AutoPlay(choiceContext, card, randomTarget);
        }
    }
}
