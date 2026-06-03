using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 风雨为仆 - 稀有技能牌
// 本回合技能牌的能耗-1，且每打出一张技能牌，获得3点格挡。
[RegisterCard(typeof(RezeCardPool))]
public class WindAndRainObey : ModCardTemplate
{
    public override bool GainsBlock => true;

    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Block", 3m)
    ];

    public WindAndRainObey() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int blockAmount = (int)DynamicVars["Block"].BaseValue;

        // 施加风雨为仆能力（本回合技能牌能耗-1，且每打出一张技能牌获得格挡）
        await PowerCmd.Apply<WindAndRainObeyPower>(choiceContext, Owner.Creature, blockAmount, Owner.Creature, this);
    }

    // 升级后：格挡变为5
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
    }
}
