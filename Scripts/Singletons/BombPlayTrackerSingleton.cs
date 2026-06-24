using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;
using Reze.Scripts.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace Reze.Scripts.Singletons;

// 炸弹牌打出追踪单例
// 追踪本回合每个玩家打出的炸弹牌数量。
[RegisterSingleton]
public class BombPlayTrackerSingleton : HookedSingletonModel
{
    private static readonly Dictionary<Player, int> _bombCardCount = new();

    public BombPlayTrackerSingleton() : base(HookType.Combat) { }

    // 获取玩家本回合打出的炸弹牌数量
    public static int GetBombCardCountThisTurn(Player player)
    {
        return _bombCardCount.TryGetValue(player, out var count) ? count : 0;
    }

    // 回合开始时重置
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _bombCardCount[player] = 0;
        return Task.CompletedTask;
    }

    // 打出卡牌后，如果是炸弹牌则计数+1
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Card.Owner;
        if (player == null) return Task.CompletedTask;

        if (cardPlay.Card.Tags.Contains(RezeTags.Bomb))
        {
            if (!_bombCardCount.ContainsKey(player))
            {
                _bombCardCount[player] = 0;
            }
            _bombCardCount[player]++;
        }
        return Task.CompletedTask;
    }

    // 战斗结束时清理
    public override Task AfterCombatEnd(CombatRoom room)
    {
        _bombCardCount.Clear();
        return Task.CompletedTask;
    }
}
