using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 交错视线 - 普通技能牌
// 选择弃牌堆中的一张牌放入抽牌堆，再选择抽牌堆的一张牌放入弃牌堆。退出炸弹恶魔化。
[RegisterCard(typeof(RezeCardPool))]
public class CrossVision : ModCardTemplate
{
    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Exhaust
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect), HoverTipFactory.FromPower<BombDemonPower>() ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public CrossVision() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;
        var discardPile = PileType.Discard.GetPile(player);
        var drawPile = PileType.Draw.GetPile(player);

        // 选择弃牌堆中的一张牌放入抽牌堆
        var fromDiscard = (await CardSelectCmd.FromCombatPile(
            choiceContext, discardPile, player,
            new CardSelectorPrefs(SelectionScreenPrompt, 1)
        )).FirstOrDefault();

        if (fromDiscard != null)
        {
            await CardPileCmd.Add(fromDiscard, PileType.Draw, CardPilePosition.Top);
        }

        // 选择抽牌堆的一张牌放入弃牌堆
        var fromDraw = (await CardSelectCmd.FromCombatPile(
            choiceContext, drawPile, player,
            new CardSelectorPrefs(SelectionScreenPrompt, 1)
        )).FirstOrDefault();

        if (fromDraw != null)
        {
            await CardPileCmd.Add(fromDraw, PileType.Discard);
        }

        // 退出炸弹恶魔化
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Remove(bombDemon);
        }
    }

    // 升级：去除消耗
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
