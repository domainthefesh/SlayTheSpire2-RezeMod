using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 线控炸弹 - 普通技能牌
// 给予目标8层炸弹2次。保留。
[RegisterCard(typeof(RezeCardPool))]
public class RemoteBomb : ModCardTemplate
{
    // 保留
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Retain
    };

    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>() ];
    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 8m),
        new DynamicVar("Hits", 2m)
    ];

    public RemoteBomb() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        int hits = (int)DynamicVars["Hits"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();

        // 给予炸弹多次（每次单独触发轰炸加成）
        for (int i = 0; i < hits; i++)
        {
            int amount = bombAmount;
            if (bombardment != null)
            {
                amount += bombardment.BonusAmount;
            }
            await PowerCmd.Apply<BombPower>(choiceContext, cardPlay.Target!, amount, Owner.Creature, this);
        }
    }

    // 升级后：次数+1（3次）
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
