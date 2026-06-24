using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 乱心 - 罕见技能牌
// 心选。抽2张牌。伪装<10：随机消耗手牌中的一张牌。
[RegisterCard(typeof(RezeCardPool))]
public class ChaoticMind : ModCardTemplate
{
    // 心选
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        RezeKeywords.HeartSelect
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect), HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];

    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Draw", 2m)
    ];

    // 伪装<10时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            return disguiseCount < 10;
        }
    }

    public ChaoticMind() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Creature.Player;
        if (player == null) return;

        // 抽牌
        int drawAmount = (int)DynamicVars["Draw"].BaseValue;
        await CardPileCmd.Draw(choiceContext, drawAmount, player, true);

        // 伪装<10：随机消耗手牌中的一张牌
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount < 10)
        {
            var hand = PileType.Hand.GetPile(player);
            var handCards = hand.Cards.Where(c => c != this).ToList();
            if (handCards.Count > 0)
            {
                var random = new Random();
                var randomCard = handCards[random.Next(handCards.Count)];
                await CardCmd.Exhaust(choiceContext, randomCard);
            }
        }
    }

    // 升级：抽3张牌
    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(1m);
    }
}
