using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 蓦然回首 - 稀有技能牌
// 将弃牌堆所有牌洗入抽牌堆。获得2点能量。抽2张牌。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class LookBack : ModCardTemplate
{
    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(2),
        new DynamicVar("Draw", 2m)
    ];

    public LookBack() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 播放动画
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        // 将弃牌堆所有牌洗入抽牌堆
        var player = Owner;
        var discardPile = PileType.Discard.GetPile(player);
        foreach (var card in discardPile.Cards.ToList())
        {
            await CardPileCmd.Add(card, PileType.Draw);
        }

        // 洗牌
        await CardPileCmd.Shuffle(choiceContext, player);

        // 获得能量
        int energyAmount = (int)DynamicVars["Energy"].BaseValue;
        await PlayerCmd.GainEnergy(energyAmount, player);

        // 抽牌
        int drawAmount = (int)DynamicVars["Draw"].BaseValue;
        await CardPileCmd.Draw(choiceContext, drawAmount, player, true);
    }

    // 升级后：能量+1
    protected override void OnUpgrade()
    {
        DynamicVars["Energy"].UpgradeValueBy(1m);
    }
}
