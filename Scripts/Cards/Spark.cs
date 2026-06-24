using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 闪爆 - 基础攻击牌
// 造成9点伤害。若伪装<=10，引爆。
[RegisterCard(typeof(RezeCardPool))]
[RegisterCharacterStarterCard(typeof(Reze), 1)]
public class Spark : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Detonate), HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromPower<BombPower>() ];
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Basic;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(9, ValueProp.Move)
    ];

    public Spark() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 若伪装<=10，引爆
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount <= 10)
        {
            var bomb = target.GetPower<BombPower>();
            if (bomb != null)
            {
                int bombAmount = bomb.Amount;
                await DamageCmd.Attack(bombAmount)
                    .FromCard(this)
                    .Targeting(target)
                    .Execute(choiceContext);
                await PowerCmd.Remove(bomb);
            }
        }
    }

    // 升级后：+3伤害
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
