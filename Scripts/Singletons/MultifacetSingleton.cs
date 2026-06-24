using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace Reze.Scripts.Singletons;

// 多面单例
// 追踪本回合每个玩家打出过的不同卡牌类型数量。
// 当玩家打出卡牌时，记录该卡牌类型；回合开始时重置。
[RegisterSingleton]
public class MultifacetSingleton : HookedSingletonModel
{
    // 每个玩家本回合打出过的卡牌类型集合
    private static readonly Dictionary<Player, HashSet<CardType>> _playedTypes = new();

    public MultifacetSingleton() : base(HookType.Combat) { }

    // 获取玩家本回合打出过的不同卡牌类型数量
    public static int GetPlayedTypeCount(Player player)
    {
        return _playedTypes.TryGetValue(player, out var types) ? types.Count : 0;
    }

    // 回合开始时重置该玩家的记录
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _playedTypes[player] = new HashSet<CardType>();
        return Task.CompletedTask;
    }

    // 打出卡牌后，记录该卡牌类型
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Card.Owner;
        if (player == null) return Task.CompletedTask;

        if (!_playedTypes.ContainsKey(player))
        {
            _playedTypes[player] = new HashSet<CardType>();
        }

        _playedTypes[player].Add(cardPlay.Card.Type);
        return Task.CompletedTask;
    }

    // 战斗结束时清理
    public override Task AfterCombatEnd(CombatRoom room)
    {
        _playedTypes.Clear();
        return Task.CompletedTask;
    }
}
