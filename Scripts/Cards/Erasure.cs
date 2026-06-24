using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 灭迹 - 稀有攻击牌
// 造成11点伤害。斩杀时，伪装层数-2。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class Erasure : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];

    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(11, ValueProp.Move),
        new DynamicVar("DisguiseDown", 2m)
    ];

    public Erasure() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 检查是否可以触发斩杀（排除被灾厄等特殊死亡的情况）
        bool shouldTriggerFatal = target.Powers.All((PowerModel p) => p.ShouldOwnerDeathTriggerFatal());

        // 造成伤害
        var attackResult = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 斩杀：减少伪装层数
        if (shouldTriggerFatal && attackResult.Results.SelectMany(r => r).Any(r => r.WasTargetKilled))
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            if (disguise != null)
            {
                int disguiseDown = (int)DynamicVars["DisguiseDown"].BaseValue;
                disguise.DisguiseCount = System.Math.Max(0, disguise.DisguiseCount - disguiseDown);
            }
        }
    }

    // 升级后：伤害+4，伪装减少量+1
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
        DynamicVars["DisguiseDown"].UpgradeValueBy(1m);
    }
}
