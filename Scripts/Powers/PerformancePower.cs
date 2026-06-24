using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Reze.Scripts.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 表演能力
// 回合开始时：伪装<10:获得一张其他角色的随机攻击牌；伪装>10:获得一张炸弹牌。
// 这张牌本回合/本场战斗可以免费打出。
[RegisterPower]
public class PerformancePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private bool _isUpgraded;

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        _isUpgraded = cardSource?.IsUpgraded ?? false;
        return Task.CompletedTask;
    }

    // 回合开始时触发
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner.CombatState == null || Owner.Player == null) return;
        if (!Owner.IsAlive) return;

        // 检查伪装层数
        var disguise = Owner.Player?.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;

        CardModel? generatedCard = null;

        if (disguiseCount > 10)
        {
            // 伪装>10：获得一张炸弹牌
            generatedCard = GetRandomBombCard();
        }
        else
        {
            // 伪装<10：获得一张其他角色的随机攻击牌
            generatedCard = GetRandomOtherCharacterAttackCard();
        }

        if (generatedCard == null) return;

        // 创建卡牌并加入手牌
        var card = Owner.CombatState.CreateCard(generatedCard, Owner.Player!);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, Owner.Player);

        // 设置免费
        if (_isUpgraded)
        {
            card.EnergyCost.SetThisCombat(0);
        }
        else
        {
            card.EnergyCost.SetThisTurn(0);
        }
    }

    // 获取其他角色的随机攻击牌
    private CardModel? GetRandomOtherCharacterAttackCard()
    {
        var currentPlayer = Owner.Player;
        if (currentPlayer == null) return null;

        var allCards = new List<CardModel>();

        // 从所有角色卡池获取攻击牌（排除当前角色）
        foreach (var character in ModelDb.AllCharacters)
        {
            if (character == currentPlayer.Character) continue;

            var poolCards = character.CardPool.AllCards
                .Where(c => c.Type == CardType.Attack && c.Rarity != CardRarity.Token && c.Rarity != CardRarity.Status)
                .ToList();
            allCards.AddRange(poolCards);
        }

        // 从无色卡池获取攻击牌
        var colorlessCards = ModelDb.CardPool<ColorlessCardPool>().AllCards
            .Where(c => c.Type == CardType.Attack && c.Rarity != CardRarity.Token && c.Rarity != CardRarity.Status)
            .ToList();
        allCards.AddRange(colorlessCards);

        if (allCards.Count == 0) return null;

        return allCards[Random.Shared.Next(allCards.Count)];
    }

    // 获取随机炸弹牌
    private CardModel? GetRandomBombCard()
    {
        var currentPlayer = Owner.Player;
        if (currentPlayer == null) return null;

        // 从当前角色卡池获取炸弹牌
        var bombCards = currentPlayer.Character.CardPool.AllCards
            .Where(c => c.Tags.Contains(RezeTags.Bomb) && c.Rarity != CardRarity.Token && c.Rarity != CardRarity.Status)
            .ToList();

        if (bombCards.Count == 0) return null;

        return bombCards[Random.Shared.Next(bombCards.Count)];
    }
}
