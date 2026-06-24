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

// 专心 - 稀有攻击牌
// 心选。造成8点伤害。选择抽牌堆中2张牌，放入弃牌堆中。
[RegisterCard(typeof(RezeCardPool))]
public class Focus : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect) ];

    // 心选
    public override HashSet<CardKeyword> CanonicalKeywords => [
        RezeKeywords.HeartSelect
    ];

    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8, ValueProp.Move),
        new DynamicVar("SelectCount", 2m)
    ];

    public Focus() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 从抽牌堆中选择2张牌放入弃牌堆
        var player = Owner;
        var drawPile = PileType.Draw.GetPile(player);

        int selectCount = (int)DynamicVars["SelectCount"].BaseValue;
        var selectedCards = await CardSelectCmd.FromCombatPile(
            choiceContext, drawPile, player,
            new CardSelectorPrefs(SelectionScreenPrompt, selectCount)
        );

        foreach (var card in selectedCards)
        {
            await CardPileCmd.Add(card, PileType.Discard);
        }
    }

    // 升级后：伤害+3
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
