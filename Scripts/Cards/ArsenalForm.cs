using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 兵器形态 - 稀有能力牌
// 进入炸弹恶魔化。恶魔化下不再叠加伪装。每回合第一张炸弹牌免费打出。
[RegisterCard(typeof(RezeCardPool))]
public class ArsenalForm : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<BombDemonPower>(), HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];
    private const int energyCost = 3;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 虚无
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Ethereal
    ];

    public ArsenalForm() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 进入炸弹恶魔化
        await PowerCmd.Apply<BombDemonPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

        // 施加兵器形态能力
        await PowerCmd.Apply<ArsenalFormPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级后：费用变为2
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
