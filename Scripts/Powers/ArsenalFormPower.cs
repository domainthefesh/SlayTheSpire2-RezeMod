using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 兵器形态能力
// 处于炸弹恶魔化状态下，不再叠加伪装层数。每回合第一张炸弹牌可以免费打出。
[RegisterPower]
public class ArsenalFormPower : ModPowerTemplate
{
    private class Data
    {
        public int bombCardsPlayedThisTurn;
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
        GetInternalData<Data>().bombCardsPlayedThisTurn = 0;
        return Task.CompletedTask;
    }

    // 供 CarefulDisguise 查询：是否应跳过伪装叠加
    public static bool ShouldSkipDisguiseStacking(Creature owner)
    {
        // 仅在恶魔化状态下跳过伪装叠加
        return owner.GetPower<ArsenalFormPower>() != null && owner.GetPower<BombDemonPower>() != null;
    }

    // 修改炸弹牌的费用：每回合第一张炸弹牌免费
    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (ShouldSkip(card))
        {
            return false;
        }
        modifiedCost = default(decimal);
        return true;
    }

    // 卡牌打出后计数
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature == Owner && cardPlay != null && !cardPlay.IsAutoPlay && cardPlay.IsLastInSeries)
        {
            if (IsBombCard(cardPlay.Card))
            {
                GetInternalData<Data>().bombCardsPlayedThisTurn++;
            }
        }
        return Task.CompletedTask;
    }

    private bool ShouldSkip(CardModel card)
    {
        // 不是自己的牌
        if (card.Owner.Creature != Owner) return true;

        // 不在手牌或出牌堆
        switch (card.Pile?.Type)
        {
            case PileType.Hand:
            case PileType.Play:
                break;
            default:
                return true;
        }

        // 不是炸弹牌
        if (!IsBombCard(card)) return true;

        // 已经打出过炸弹牌
        return GetInternalData<Data>().bombCardsPlayedThisTurn >= 1;
    }

    // 判断是否为炸弹牌：通过Bomb Tag判定
    private static bool IsBombCard(CardModel card)
    {
        return card.Tags.Contains(RezeTags.Bomb);
    }
}
