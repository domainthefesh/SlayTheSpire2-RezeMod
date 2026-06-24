using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 炸弹艺术 - 罕见技能牌
// 消耗。将一张随机炸弹牌加入你的手牌。此牌在本回合打出的费用变为0。
// 伪装>10：额外加入一张随机无色牌。
[RegisterCard(typeof(RezeCardPool))]
public class BombArt : ModCardTemplate
{
    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Exhaust
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    // 伪装>10时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            return disguiseCount > 10;
        }
    }

    public BombArt() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        var random = new Random();

        // 获取所有炸弹牌（排除自身）
        var bombPool = ModelDb.CardPool<RezeCardPool>();
        var bombCards = bombPool.AllCards
            .Where(c => c.Tags.Contains(RezeTags.Bomb) && c.GetType() != GetType())
            .ToList();

        if (bombCards.Count > 0)
        {
            // 创建一张随机炸弹牌并加入手牌
            var randomBombCard = bombCards[random.Next(bombCards.Count)];
            var newCard = combatState.CreateCard(randomBombCard, Owner);
            newCard.EnergyCost.SetThisTurnOrUntilPlayed(0);
            await CardPileCmd.AddGeneratedCardToCombat(newCard, PileType.Hand, Owner);
        }

        // 伪装>10：额外加入一张随机无色牌
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount > 10)
        {
            var colorlessPool = ModelDb.CardPool<ColorlessCardPool>();
            var colorlessCards = colorlessPool.AllCards.ToList();

            if (colorlessCards.Count > 0)
            {
                var randomColorlessCard = colorlessCards[random.Next(colorlessCards.Count)];
                var newColorlessCard = combatState.CreateCard(randomColorlessCard, Owner);
                newColorlessCard.EnergyCost.SetThisTurnOrUntilPlayed(0);
                await CardPileCmd.AddGeneratedCardToCombat(newColorlessCard, PileType.Hand, Owner);
            }
        }
    }

    // 升级：变为0费
    protected override void OnUpgrade()
    {
        EnergyCost.AddThisCombat(-1);
    }
}
