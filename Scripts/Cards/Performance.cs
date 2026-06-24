using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 表演 - 罕见能力牌
// 回合开始时：伪装<10:获得一张其他角色的随机攻击牌；伪装>10:获得一张炸弹牌。
// 这张牌本回合可以免费打出。
[RegisterCard(typeof(RezeCardPool))]
public class Performance : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public Performance() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加表演能力
        await PowerCmd.Apply<PerformancePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级：改为本场战斗可以免费打出
    protected override void OnUpgrade()
    {
        // 升级效果在 PerformancePower 中通过 IsUpgraded 判断
    }
}
