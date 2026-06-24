using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 随心听能力
// 回合开始时，将两张随机心选牌加入抽牌堆，加入的牌获得虚无。
[RegisterPower]
public class CasualListeningPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // 回合开始时添加心选牌
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner.CombatState == null || Owner.Player == null) return;

        // 从角色卡池中筛选带有HeartSelect关键词的卡牌
        var heartSelectCards = from c in Owner.Player.Character.CardPool.GetUnlockedCards(Owner.Player.UnlockState, Owner.Player.RunState.CardMultiplayerConstraint)
                              where c.CanonicalKeywords.Contains(RezeKeywords.HeartSelect)
                              select c;

        // 随机获取2张心选牌
        var selectedCards = CardFactory.GetDistinctForCombat(
            Owner.Player,
            heartSelectCards,
            Amount,
            Owner.Player.RunState.Rng.CombatCardGeneration
        ).ToList();

        // 将卡牌添加到抽牌堆，并设置虚无
        foreach (var card in selectedCards)
        {
            // 设置虚无
            CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
            // 添加到抽牌堆
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner.Player);
        }
    }
}
