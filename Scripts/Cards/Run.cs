using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 快跑！ - 状态牌
// 获得一层天使锁定。
[RegisterCard(typeof(RezeCardPool))]
public class Run : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<AngelLockPower>() ];
    private const int energyCost = 1;
    private const CardType type = CardType.Status;
    private const CardRarity rarity = CardRarity.Status;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("StatusCount", 1m)
    ];

    public Run() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获得天使锁定
        int statusCount = (int)DynamicVars["StatusCount"].BaseValue;
        await PowerCmd.Apply<AngelLockPower>(choiceContext, Owner.Creature, statusCount, Owner.Creature, this);
    }

    // 升级后：获得两层天使锁定
    protected override void OnUpgrade()
    {
        DynamicVars["StatusCount"].UpgradeValueBy(1m);
    }
}
