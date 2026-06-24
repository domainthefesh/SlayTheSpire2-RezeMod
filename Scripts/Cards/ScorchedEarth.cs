using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 焦土 - 罕见攻击牌
// 造成12点伤害。若目标没有热浪，给予1层热浪；若目标有热浪，给予10点炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class ScorchedEarth : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<HeatWavePower>(), HoverTipFactory.FromPower<BombPower>() ];

    private const int energyCost = 2;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(12, ValueProp.Move),
        new DynamicVar("HeatWave", 1m),
        new DynamicVar("Bomb", 10m)
    ];

    // 目标有热浪时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var combatState = Owner.Creature.CombatState;
            if (combatState == null) return false;
            foreach (var enemy in combatState.Enemies)
            {
                if (enemy.IsAlive && enemy.GetPower<HeatWavePower>() != null)
                    return true;
            }
            return false;
        }
    }

    public ScorchedEarth() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 检查目标是否有热浪
        var heatWave = target.GetPower<HeatWavePower>();
        if (heatWave != null)
        {
            // 有热浪：给予10点炸弹
            int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
            var bombardment = Owner.Creature.GetPower<BombardmentPower>();
            if (bombardment != null)
            {
                bombAmount += bombardment.BonusAmount;
            }
            await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
        }
        else
        {
            // 没有热浪：给予1层热浪
            int heatWaveAmount = (int)DynamicVars["HeatWave"].BaseValue;
            await PowerCmd.Apply<HeatWavePower>(choiceContext, target, heatWaveAmount, Owner.Creature, this);
        }
    }

    // 升级后：伤害+6
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6);
    }
}
