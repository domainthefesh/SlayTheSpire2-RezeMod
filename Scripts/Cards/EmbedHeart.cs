using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 嵌入心脏 - 稀有技能牌
// 将三张随机炸弹牌添加到手牌。这三张牌首次打出时费用变为0。消耗，心选。
[RegisterCard(typeof(RezeCardPool))]
public class EmbedHeart : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect) ];

    // 消耗、心选
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust,
        RezeKeywords.HeartSelect
    ];

    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("CardCount", 3m)
    ];

    public EmbedHeart() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;
        int cardCount = (int)DynamicVars["CardCount"].BaseValue;

        // 从角色卡池中筛选带有BombTag的卡牌
        var bombCards = from c in player.Character.CardPool.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
                       where c.Tags.Contains(RezeTags.Bomb)
                       select c;

        // 随机获取指定数量的炸弹牌
        var selectedCards = CardFactory.GetDistinctForCombat(
            player,
            bombCards,
            cardCount,
            player.RunState.Rng.CombatCardGeneration
        ).ToList();

        // 将卡牌添加到手牌，并设置首次打出费用为0
        foreach (var card in selectedCards)
        {
            // 设置本回合费用为0
            card.SetToFreeThisTurn();
            // 添加到手牌
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
        }
    }

    // 升级后：卡牌数量+1
    protected override void OnUpgrade()
    {
        DynamicVars["CardCount"].UpgradeValueBy(1m);
    }
}
