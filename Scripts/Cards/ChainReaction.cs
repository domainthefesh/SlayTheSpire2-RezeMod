using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 连锁反应 - 普通攻击牌
// 造成2点伤害3次。每次给予目标5层炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class ChainReaction : ModCardTemplate
{
    private const int energyCost = 2;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(2, ValueProp.Move),
        new DynamicVar("Hits", 3m),
        new DynamicVar("Bomb", 5m)
    ];

    public ChainReaction() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int hits = (int)DynamicVars["Hits"].BaseValue;
        int bombPerHit = (int)DynamicVars["Bomb"].BaseValue;

        var bombardment = Owner.Creature.GetPower<BombardmentPower>();

        for (int i = 0; i < hits; i++)
        {
            // 造成伤害
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(cardPlay.Target!)
                .Execute(choiceContext);

            // 给予炸弹（含轰炸能力加成）
            int bombAmount = bombPerHit;
            if (bombardment != null)
            {
                bombAmount += bombardment.BonusAmount;
            }
            await PowerCmd.Apply<BombPower>(choiceContext, cardPlay.Target!, bombAmount, Owner.Creature, this);
        }
    }

    // 升级后：攻击次数+1
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(1m);
    }
}
