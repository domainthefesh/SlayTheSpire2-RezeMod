using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts.CardTags;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 城中之鼠 - 稀有能力牌
// 每回合第一次打出技能牌后，获得4点活力；第一次打出攻击牌后，获得4点临时敏捷；第一次打出能力牌时，给予敌方全体6点炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class CityMouse : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromPower<VigorPower>(),
        HoverTipFactory.FromPower<AnticipatePower>(),
        HoverTipFactory.FromPower<BombPower>()
    ];

    private const int energyCost = 2;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Amount", 4m)
    ];

    public CityMouse() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加城中之鼠能力
        int amount = (int)DynamicVars["Amount"].BaseValue;
        await PowerCmd.Apply<CityMousePower>(choiceContext, Owner.Creature, amount, Owner.Creature, this);
    }

    // 升级后：数值+2
    protected override void OnUpgrade()
    {
        DynamicVars["Amount"].UpgradeValueBy(2m);
    }
}
