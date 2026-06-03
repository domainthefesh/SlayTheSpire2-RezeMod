using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 夜逐 - 罕见技能牌
// 给予所有敌人8层炸弹。下回合获得1点能量。
[RegisterCard(typeof(RezeCardPool))]
public class NightCrash : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 卡图资源
    // public override CardAssetProfile AssetProfile => new(
    //     PortraitPath: $"res://Reze/images/cards/{GetType().Name}.png"
    // );

    // 炸弹层数
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 8m)
    ];

    public NightCrash() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 给予所有敌人炸弹（含轰炸能力加成）
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;
        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, Owner.Creature, this);
        }

        // 下回合获得1点能量
        // ⚠️ EnergyNextTurnPower 的使用方式需要确认
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级后：炸弹层数提高
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(3m);
    }
}
