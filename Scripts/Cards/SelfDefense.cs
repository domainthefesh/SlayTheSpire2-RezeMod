using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 防身术 - 罕见攻击牌
// 伪装层数小于12时可以打出。对敌人造成18点伤害。
[RegisterCard(typeof(RezeCardPool))]
public class SelfDefense : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];
    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(18, ValueProp.Move)
    ];

    // 伪装>=12时不可打出
    protected override bool IsPlayable
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            if (disguise == null) return true;
            return disguise.DisguiseCount < 12;
        }
    }

    // 伪装>=12时泛红光
    protected override bool ShouldGlowRedInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            if (disguise == null) return false;
            return disguise.DisguiseCount >= 12;
        }
    }

    public SelfDefense() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target!)
            .Execute(choiceContext);
    }

    // 升级后：获得心选
    protected override void OnUpgrade()
    {
        AddKeyword(RezeKeywords.HeartSelect);
    }
}
