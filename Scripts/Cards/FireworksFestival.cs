using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 烟火大会 - 稀有能力牌
// 进入炸弹恶魔化时，给予所有敌人12层炸弹和1层虚弱。每当你离开炸弹恶魔化，抽两张牌。
[RegisterCard(typeof(RezeCardPool))]
public class FireworksFestival : ModCardTemplate
{
    private const int energyCost = 2;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 卡图资源
    // public override CardAssetProfile AssetProfile => new(
    //     PortraitPath: $"res://Reze/images/cards/{GetType().Name}.png"
    // );

    // 给予的炸弹层数和虚弱层数
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 12m),
        new DynamicVar("Weak", 1m)
    ];

    public FireworksFestival() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        int weakAmount = (int)DynamicVars["Weak"].BaseValue;

        // 在施加能力前设置层数（AfterApplied 在 Apply 期间触发）
        FireworksFestivalPower.SetPendingBombAmount(bombAmount);
        FireworksFestivalPower.SetPendingWeakAmount(weakAmount);

        // 施加烟火大会能力（整场战斗持续：每次进入恶魔化给予炸弹和虚弱，离开时抽牌）
        await PowerCmd.Apply<FireworksFestivalPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级后：减1费用
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
