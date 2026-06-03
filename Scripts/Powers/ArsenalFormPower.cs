using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 兵器形态能力
// 在恶魔化状态下，身份暴露不再使你受到额外伤害。轰炸基于层数增加的炸弹变为2倍。
[RegisterPower]
public class ArsenalFormPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // 供 IdentityExposedPower 查询：是否忽略额外伤害
    public static bool ShouldIgnoreExtraDamage(Creature owner)
    {
        return owner.GetPower<ArsenalFormPower>() != null;
    }

    // 供 BombardmentPower 查询：获取轰炸加成倍率
    public static int GetBombardmentMultiplier(Creature owner)
    {
        return owner.GetPower<ArsenalFormPower>() != null ? 2 : 1;
    }
}
