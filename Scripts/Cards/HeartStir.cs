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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 动心 - 罕见技能牌
// 在本场战斗中，给予1张手牌"心选"关键词。
// 将所有未消耗的卡牌洗入抽牌堆。伪装<10：获得6点格挡。
[RegisterCard(typeof(RezeCardPool))]
public class HeartStir : ModCardTemplate
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect), HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.Static(StaticHoverTip.Block) ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("SelectCount", 1m),
        new DynamicVar("Block", 6m)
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

    public HeartStir() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Creature.Player;
        if (player == null) return;

        // 选择手牌给予心选关键词
        int selectCount = (int)DynamicVars["SelectCount"].BaseValue;
        var selectedCards = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, selectCount),
            null,
            this
        );

        // 给予选中的卡牌心选关键词
        foreach (var card in selectedCards)
        {
            CardCmd.ApplyKeyword(card, RezeKeywords.HeartSelect);
        }

        // 将剩余手牌洗入抽牌堆
        var hand = PileType.Hand.GetPile(player);
        var remainingCards = hand.Cards.Where(c => c != this).ToList();
        foreach (var card in remainingCards)
        {
            await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Random);
        }

        // 洗牌
        await CardPileCmd.Shuffle(choiceContext, player);

        // 伪装<10：获得格挡
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount < 10)
        {
            int blockAmount = (int)DynamicVars["Block"].BaseValue;
            await CreatureCmd.GainBlock(Owner.Creature, blockAmount, ValueProp.Move, cardPlay);
        }
    }

    // 升级：选择2张牌
    protected override void OnUpgrade()
    {
        DynamicVars["SelectCount"].UpgradeValueBy(1m);
    }
}
