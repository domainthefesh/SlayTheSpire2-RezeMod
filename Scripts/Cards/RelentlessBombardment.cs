using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 狂轰滥炸 - 罕见能力牌
// 恶魔化每回合额外触发一次轰炸连绵。获得能力后每2回合结束时，伪装+1。
[RegisterCard(typeof(RezeCardPool))]
public class RelentlessBombardment : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<BombDemonPower>(), HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public RelentlessBombardment() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加狂轰滥炸能力
        await PowerCmd.Apply<RelentlessBombardmentPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级后：费用变为0
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
