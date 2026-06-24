using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 轰鸣不止 - 罕见技能牌
// 若目标有炸弹，给予15层炸弹。引爆。
[RegisterCard(typeof(RezeCardPool))]
public class RoaringBlast : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromPower<BombPower>(),
        HoverTipFactory.FromKeyword(RezeKeywords.Detonate)
    ];
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    // 引爆关键词
    public override HashSet<CardKeyword> CanonicalKeywords => [
        RezeKeywords.Detonate
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 15m)
    ];

    public RoaringBlast() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 若目标有炸弹，额外给予炸弹
        var existingBomb = target.GetPower<BombPower>();
        if (existingBomb != null)
        {
            int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
            var bombardment = Owner.Creature.GetPower<BombardmentPower>();
            if (bombardment != null)
            {
                bombAmount += bombardment.BonusAmount;
            }
            await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
        }

        // 引爆由 DetonateSingleton 处理
    }

    // 升级后：炸弹+5
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(5m);
    }
}
