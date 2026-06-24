using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 烟火大会 - 稀有能力牌
// 回合开始时，将一张"烟花"放入手牌。
// 退出炸弹恶魔化时，给予敌方全体两层虚弱。
[RegisterCard(typeof(RezeCardPool))]
public class FireworksFestival : ModCardTemplate
{
    private const int energyCost = 2;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Weak", 2m)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromCard<Fireworks>(),
        HoverTipFactory.FromPower<WeakPower>()
    ];

    public FireworksFestival() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int weakAmount = (int)DynamicVars["Weak"].BaseValue;

        // 设置虚弱层数
        FireworksFestivalPower.SetPendingWeakAmount(weakAmount);

        // 施加烟火大会能力
        await PowerCmd.Apply<FireworksFestivalPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级后：-1费用
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
