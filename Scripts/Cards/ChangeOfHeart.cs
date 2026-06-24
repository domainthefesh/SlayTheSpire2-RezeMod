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
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 回心转意 - 罕见攻击牌
// 心选。造成7点伤害，将弃牌堆中2张牌放入抽牌堆。
[RegisterCard(typeof(RezeCardPool))]
public class ChangeOfHeart : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect) ];

    // 心选
    public override HashSet<CardKeyword> CanonicalKeywords => [
        RezeKeywords.HeartSelect
    ];

    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7, ValueProp.Move),
        new DynamicVar("RetrieveCount", 2m)
    ];

    public ChangeOfHeart() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 从弃牌堆选择2张牌放入抽牌堆
        var player = Owner;
        var discardPile = PileType.Discard.GetPile(player);

        int retrieveCount = (int)DynamicVars["RetrieveCount"].BaseValue;
        var selectedCards = await CardSelectCmd.FromCombatPile(
            choiceContext, discardPile, player,
            new CardSelectorPrefs(SelectionScreenPrompt, retrieveCount)
        );

        foreach (var card in selectedCards)
        {
            await CardPileCmd.Add(card, PileType.Draw, CardPilePosition.Top);
        }
    }

    // 升级后：伤害+3
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
