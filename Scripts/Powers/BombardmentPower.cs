using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

[RegisterPower]
public class BombardmentPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

/*
    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://Reze/images/powers/bombardment_power.png",
        BigIconPath: "res://Reze/images/powers/bombardment_power.png"
    );
*/
    // 供卡牌查询：施加 BombPower 时叠加此值
    // 兵器形态：轰炸基于层数增加的炸弹变为2倍
    public int BonusAmount => Amount * ArsenalFormPower.GetBombardmentMultiplier(Owner);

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
