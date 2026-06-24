using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace Reze.Scripts.Singletons;

// 恶魔之舌单例
// 战斗开始后第一次施加炸弹效果时，给予双倍炸弹。
[RegisterSingleton]
public class DemonsTongueSingleton : HookedSingletonModel
{
    public DemonsTongueSingleton() : base(HookType.Combat) { }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = cardPlay.Card.Owner.Creature;
        var player = creature.Player;
        if (player == null) return;

        var relic = player.GetRelic<DemonsTongue>();
        if (relic == null) return;
        if (relic.HasTriggeredThisCombat) return;

        // 检查是否是炸弹牌
        if (!cardPlay.Card.Tags.Contains(RezeTags.Bomb)) return;

        // 标记已触发
        relic.HasTriggeredThisCombat = true;
        relic.Flash();

        // 对所有被此牌影响的敌人额外施加等量炸弹
        var combatState = creature.CombatState;
        if (combatState == null) return;

        // 获取此牌施加的炸弹能力（通过查询目标身上的BombPower）
        var target = cardPlay.Target;
        if (target != null)
        {
            var bomb = target.GetPower<BombPower>();
            if (bomb != null && bomb.Amount > 0)
            {
                // 额外施加等量炸弹（实现双倍）
                await PowerCmd.Apply<BombPower>(choiceContext, target, bomb.Amount, creature, null);
            }
        }
        else
        {
            // AOE牌：对所有存活敌人施加额外炸弹
            foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
            {
                var bomb = enemy.GetPower<BombPower>();
                if (bomb != null && bomb.Amount > 0)
                {
                    await PowerCmd.Apply<BombPower>(choiceContext, enemy, bomb.Amount, creature, null);
                }
            }
        }
    }
}
