using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.CardTags;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 多重爆破 - 罕见技能牌
// X费。给予目标10点炸弹X次。
[RegisterCard(typeof(RezeCardPool))]
public class MultiBlast : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>() ];

    // X费
    protected override bool HasEnergyCostX => true;

    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 10m)
    ];

    public MultiBlast() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        int xValue = ResolveEnergyXValue();
        if (xValue <= 0) return;

        int bombPerHit = (int)DynamicVars["Bomb"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        var tempBombardment = Owner.Creature.GetPower<TempBombardmentPower>();

        for (int i = 0; i < xValue; i++)
        {
            int bombAmount = bombPerHit;
            if (bombardment != null)
            {
                bombAmount += bombardment.BonusAmount;
            }
            if (tempBombardment != null)
            {
                bombAmount += tempBombardment.BonusAmount;
            }
            await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
        }
    }

    // 升级：+2炸弹
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(2m);
    }
}
