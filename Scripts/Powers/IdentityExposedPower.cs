using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

[RegisterPower]
public class IdentityExposedPower : ModPowerTemplate
{
    private const string _damageIncreasePerStack = "DamageIncreasePerStack";

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

/*
    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://Reze/images/powers/identity_exposed_power.png",
        BigIconPath: "res://Reze/images/powers/identity_exposed_power.png"
    );
*/
    // 每层 50% 的攻击伤害提升
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        new[] { new DynamicVar(_damageIncreasePerStack, 0.5m) };

    // 核心：每层 +50% 攻击伤害
    public override decimal ModifyDamageMultiplicative(
        Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner) return 1m;
        if (!props.IsPoweredAttack()) return 1m;

        // 兵器形态：身份暴露不再使你受到额外伤害
        if (Powers.ArsenalFormPower.ShouldIgnoreExtraDamage(Owner)) return 1m;

        decimal perStack = DynamicVars[_damageIncreasePerStack].BaseValue;
        return 1m + perStack * Amount;
    }

    // 防御性自检：宿主已无 BombDemonPower 时自动移除
   public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side) return;
        if (Owner.GetPower<BombDemonPower>() == null)
        {
            await PowerCmd.Remove(this);
        }
    }
}
