using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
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

// 心绪狂乱 - 罕见技能牌
// 消耗。使弃牌堆中一张牌获得重放1。如果是心选牌，将其放入抽牌堆。
[RegisterCard(typeof(RezeCardPool))]
public class MindFrenzy : ModCardTemplate
{
    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Exhaust
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect), HoverTipFactory.Static(StaticHoverTip.ReplayStatic) ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Replay", 1m)
    ];

    public MindFrenzy() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;
        var discardPile = PileType.Discard.GetPile(player);

        // 选择弃牌堆中的一张牌
        var selectedCard = (await CardSelectCmd.FromCombatPile(
            choiceContext, discardPile, player,
            new CardSelectorPrefs(SelectionScreenPrompt, 1)
        )).FirstOrDefault();

        if (selectedCard == null) return;

        // 给予重放1
        int replayAmount = (int)DynamicVars["Replay"].BaseValue;
        selectedCard.BaseReplayCount += replayAmount;

        // 如果是心选牌，将其放入抽牌堆
        if (selectedCard.Keywords.Contains(RezeKeywords.HeartSelect))
        {
            await CardPileCmd.Add(selectedCard, PileType.Draw, CardPilePosition.Random);
        }
    }

    // 升级：去除消耗
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
