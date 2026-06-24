using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 安全距离 - 普通技能牌
// 获得8点格挡。若任意敌人有炸弹，额外获得4点格挡。
[RegisterCard(typeof(RezeCardPool))]
public class SafeDistance : ModCardTemplate
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.Static(StaticHoverTip.Block) ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 卡图资源
    // public override CardAssetProfile AssetProfile => new(
    //     PortraitPath: $"res://Reze/images/cards/{GetType().Name}.png"
    // );

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8m, ValueProp.Move),
        new DynamicVar("BonusBlock", 4m)
    ];

    // 任意敌人有炸弹时泛黄光
    protected override bool ShouldGlowGoldInternal => Owner.Creature.CombatState?.Enemies.Any(e => e.IsAlive && e.GetPower<BombPower>() != null) ?? false;

    public SafeDistance() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获得基础格挡
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        // 若任意敌人有炸弹，额外获得格挡
        var combatState = Owner.Creature.CombatState;
        bool anyEnemyHasBomb = combatState?.Enemies.Any(e => e.IsAlive && e.GetPower<BombPower>() != null) ?? false;
        if (anyEnemyHasBomb)
        {
            await CreatureCmd.GainBlock(Owner.Creature, new BlockVar(DynamicVars["BonusBlock"].BaseValue, ValueProp.Move), cardPlay);
        }
    }

    // 升级后：格挡和额外格挡提高
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(2m);
        DynamicVars["BonusBlock"].UpgradeValueBy(1m);
    }
}
