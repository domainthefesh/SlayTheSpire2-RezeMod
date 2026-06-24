using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 倾心 - 罕见能力牌
// 回合结束时，选择弃牌堆中的一张牌，将其放入抽牌堆。
[RegisterCard(typeof(RezeCardPool))]
public class Dedication : ModCardTemplate
{
    // protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ ... ];
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public Dedication() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加倾心能力
        await PowerCmd.Apply<DedicationPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级：费用变为0
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
