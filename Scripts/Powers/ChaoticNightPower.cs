using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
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

// 混乱夜晚能力
// 回合开始时消耗一张牌。若消耗的牌为炸弹牌，将其先打出后消耗。
[RegisterPower]
public class ChaoticNightPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // 回合开始时消耗一张牌
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;

        // 选择一张手牌
        var selectedCards = await CardSelectCmd.FromHand(
            choiceContext,
            player,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
            null,
            this
        );

        var card = selectedCards.FirstOrDefault();
        if (card == null) return;

        // 如果是炸弹牌，先打出
        if (card.Tags.Contains(RezeTags.Bomb))
        {
            // 随机选择一个敌人作为目标
            var combatState = Owner.CombatState;
            if (combatState != null)
            {
                var aliveEnemies = combatState.Enemies.Where(e => e.IsAlive).ToList();
                if (aliveEnemies.Count > 0)
                {
                    var randomTarget = aliveEnemies[Random.Shared.Next(aliveEnemies.Count)];
                    await CardCmd.AutoPlay(choiceContext, card, randomTarget);
                }
            }
        }

        // 消耗
        await CardCmd.Exhaust(choiceContext, card);
    }
}
