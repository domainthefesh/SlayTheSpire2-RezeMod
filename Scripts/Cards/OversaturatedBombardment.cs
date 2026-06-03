using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 过饱和轰炸 - 罕见能力牌
// 当你处于炸弹恶魔化时，每回合额外触发1次轰炸显形。打出时，使自身获得一层易伤。
[RegisterCard(typeof(RezeCardPool))]
public class OversaturatedBombardment : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 易伤层数（升级后变为0）
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Vulnerable", 1m)
    ];

    public OversaturatedBombardment() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施放过饱和轰炸能力
        await PowerCmd.Apply<OversaturatedBombardmentPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        // 使自身获得易伤（升级后为0层则跳过）
        int vulnAmount = (int)DynamicVars["Vulnerable"].BaseValue;
        if (vulnAmount > 0)
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, Owner.Creature, vulnAmount, Owner.Creature, this);
        }
    }

    // 升级后：移除负面效果（易伤变为0）
    protected override void OnUpgrade()
    {
        DynamicVars["Vulnerable"].UpgradeValueBy(-1m);
    }
}
