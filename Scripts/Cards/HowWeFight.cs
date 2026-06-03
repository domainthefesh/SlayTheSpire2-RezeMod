using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 我们的战斗方式 - 罕见能力牌
// 给予自身5层炸弹，获得3点敏捷。
[RegisterCard(typeof(RezeCardPool))]
public class HowWeFight : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 5m),
        new DynamicVar("Dex", 3m)
    ];

    public HowWeFight() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 给予自身5层炸弹
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        await PowerCmd.Apply<BombPower>(choiceContext, Owner.Creature, bombAmount, Owner.Creature, this);

        // 获得3点敏捷
        int dexAmount = (int)DynamicVars["Dex"].BaseValue;
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, dexAmount, Owner.Creature, this);
    }

    // 升级后：敏捷变为4
    protected override void OnUpgrade()
    {
        DynamicVars["Dex"].UpgradeValueBy(1m);
    }
}
