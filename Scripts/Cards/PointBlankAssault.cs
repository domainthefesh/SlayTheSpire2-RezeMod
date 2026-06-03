using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 近身暴打 - 罕见攻击牌
// 造成6点伤害。额外造成相当于敌人炸弹层数一半的伤害。
[RegisterCard(typeof(RezeCardPool))]
public class PointBlankAssault : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6, ValueProp.Move)
    ];

    public PointBlankAssault() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 基础伤害
        int baseDamage = (int)DynamicVars.Damage.BaseValue;

        // 额外伤害：敌人炸弹层数的一半
        int bonusDamage = 0;
        var bomb = target.GetPower<BombPower>();
        if (bomb != null)
        {
            bonusDamage = bomb.Amount / 2;
        }

        int totalDamage = baseDamage + bonusDamage;

        await DamageCmd.Attack(totalDamage)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);
    }

    // 升级后：基础伤害+3
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
