using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 饮血 - 普通技能牌
// 获得2点能量。打出后本卡费用+1。
[RegisterCard(typeof(RezeCardPool))]
public class BloodDrink : ModCardTemplate
{
    // 心选
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        RezeKeywords.HeartSelect
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.HeartSelect) ];

    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(2),
        new EnergyVar("CostIncrease", 1)
    ];

    public BloodDrink() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int energyAmount = (int)DynamicVars["Energy"].BaseValue;

        // 获得能量
        await PlayerCmd.GainEnergy(energyAmount, Owner);

        // 打出后本卡费用+1（永久增加）
        EnergyCost.AddThisCombat(1);
    }

    // 升级：获得3点能量
    protected override void OnUpgrade()
    {
        DynamicVars["Energy"].UpgradeValueBy(1m);
    }
}
