using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 东京热 - 罕见能力牌
// 回合开始时，使全体敌人获得1层热浪。
[RegisterCard(typeof(RezeCardPool))]
public class TokyoHeat : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<HeatWavePower>() ];
    private const int energyCost = 2;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("HeatWave", 1m)
    ];

    public TokyoHeat() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加东京热能力
        int heatWaveAmount = (int)DynamicVars["HeatWave"].BaseValue;
        await PowerCmd.Apply<TokyoHeatPower>(choiceContext, Owner.Creature, heatWaveAmount, Owner.Creature, this);
    }

    // 升级：获得2层（即每回合给予2层热浪）
    protected override void OnUpgrade()
    {
        DynamicVars["HeatWave"].UpgradeValueBy(1m);
    }
}
