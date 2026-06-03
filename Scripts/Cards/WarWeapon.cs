using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 战争兵器 - 衍生攻击牌
// 造成X点伤害，X的数值取决于选中单位的攻击意图数值。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class WarWeapon : ModCardTemplate
{
    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Token;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = false;

    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    // 基础伤害（实际伤害由意图决定）
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(0, ValueProp.Move)
    ];

    public WarWeapon() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target?.Monster == null) return;

        // 获取目标攻击意图的伤害数值
        int intentDamage = 0;
        var attackIntents = target.Monster.NextMove.Intents
            .OfType<AttackIntent>()
            .ToList();

        if (attackIntents.Count > 0)
        {
            // 使用第一个攻击意图的伤害
            intentDamage = attackIntents[0].GetTotalDamage([target], target);
        }

        // 造成等同于意图伤害的伤害
        if (intentDamage > 0)
        {
            await DamageCmd.Attack(intentDamage)
                .FromCard(this)
                .Targeting(target)
                .Execute(choiceContext);
        }
    }

    // 升级后：伤害+5
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5);
    }
}
