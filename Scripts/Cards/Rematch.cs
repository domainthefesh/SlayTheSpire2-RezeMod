using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 二番战 - 罕见技能牌
// 进入炸弹恶魔化。失去4点生命值。
[RegisterCard(typeof(RezeCardPool))]
public class Rematch : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new HpLossVar(4m)
    ];

    public Rematch() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 进入炸弹恶魔化
        await PowerCmd.Apply<BombDemonPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        // 失去4点生命值（不可格挡、不受增益影响）
        await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars.HpLoss.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);
    }

    // 升级后：费用降为0
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
