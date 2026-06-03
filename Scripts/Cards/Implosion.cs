using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 聚爆 - 稀有技能牌
// 将所有敌人身上的炸弹层数翻三倍。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class Implosion : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Multiplier", 3m)
    ];

    public Implosion() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        int multiplier = (int)DynamicVars["Multiplier"].BaseValue;

        // 将所有敌人身上的炸弹层数翻倍（追加当前层数 × (倍率-1)）
        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            var bomb = enemy.GetPower<BombPower>();
            if (bomb != null && bomb.Amount > 0)
            {
                int bonusAmount = bomb.Amount * (multiplier - 1);
                var bombardment = Owner.Creature.GetPower<BombardmentPower>();
                if (bombardment != null)
                {
                    bonusAmount += bombardment.BonusAmount;
                }
                await PowerCmd.Apply<BombPower>(choiceContext, enemy, bonusAmount, Owner.Creature, this);
            }
        }
    }

    // 升级后：翻四倍
    protected override void OnUpgrade()
    {
        DynamicVars["Multiplier"].UpgradeValueBy(1m);
    }
}
