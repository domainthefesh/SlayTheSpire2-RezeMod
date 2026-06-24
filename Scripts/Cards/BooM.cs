using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 嘭！ - 普通攻击牌（引爆）
// 引爆目标的炸弹。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class BooM : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Detonate) ];
    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    // 消耗 + 引爆
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust,
        RezeKeywords.Detonate
    ];

    public BooM() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    // 引爆效果由 DetonateSingleton 处理
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        return Task.CompletedTask;
    }

    // 升级后：去除消耗
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
