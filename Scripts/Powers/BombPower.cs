using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Combat.HealthBars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

[RegisterPower]
public class BombPower : ModPowerTemplate, IHealthBarForecastSource
{
    // 类型，Buff或Debuff
    public override PowerType Type => PowerType.Debuff;
    // 叠加类型，Counter表示可叠加，Single表示不可叠加
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Color AmountLabelColor => _normalAmountLabelColor;

    // 血条覆盖
    public IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        return HealthBarForecasts.Single(
            context.Creature.GetPowerAmount<BombPower>(),
            new Color(0.2f, 0.2f, 0.2f), // 纹理不加载先变灰色吧
            HealthBarForecastGrowthDirection.FromLeft,
            0,
            PreloadManager.Cache.GetMaterial("res://Reze/images/materials/bomb_pattern_material.tres")
        );
    }

    // 图标路径
    /*
    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://Reze/images/powers/bomb.png",
        BigIconPath: "res://Reze/images/powers/bomb.png"
    );
    */

    //  核心触发 

    /// <summary>
    /// 在某一阵营回合开始后触发。
    /// 炸弹挂在敌人身上，应在"非持有者阵营"（即玩家方）的回合开始时爆炸。
    /// </summary>
  public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // 只在对手（玩家）回合开始时触发
        if (side == base.Owner.Side)
        {
            return;
        }

        // 持有者（敌人）必须仍然存活
        if (!base.Owner.IsAlive)
        {
            return;
        }

        // 造成 X 点生命流失：Unblockable 不可格挡 + Unpowered 不受增益影响
        // 与毒的伤害标记一致，模拟"生命流失"语义
        await CreatureCmd.Damage(
            new ThrowingPlayerChoiceContext(),
            base.Owner,
            base.Amount,
            ValueProp.Unblockable | ValueProp.Unpowered,
            null,
            null
        );

        // 无论持有者是否存活，炸弹触发后立即移除（一次性效果）
        await PowerCmd.Remove(this);
    }
}
   