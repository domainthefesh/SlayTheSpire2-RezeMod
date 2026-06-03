using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

/// <summary>
/// 城市里的老鼠
/// 下次进入炸弹恶魔化时，额外获得等同于层数的身份暴露，然后移除。
/// </summary>
[RegisterPower]
public class MouseInCityPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

/*
    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://Reze/images/powers/mouse_in_city.png",
        BigIconPath: "res://Reze/images/powers/mouse_in_city.png"
    );
*/

    // 由 BombDemonPower.AfterApplied 调用：进入炸弹恶魔化时触发
    public async Task OnBombDevilFormEntered()
    {
        // 额外获得等同于层数的身份暴露
        await PowerCmd.Apply<IdentityExposedPower>(
            new ThrowingPlayerChoiceContext(), Owner, Amount, Owner, null);
        // 触发后移除自身
        await PowerCmd.Remove(this);
    }
}
