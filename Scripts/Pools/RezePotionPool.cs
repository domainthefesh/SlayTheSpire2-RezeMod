using STS2RitsuLib.Scaffolding.Content;

namespace   Reze.Scripts;

public class RezePotionPool : TypeListPotionPoolModel
{
    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Reze/images/icon/energy_reze.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Reze/images/icon/energy_reze_big.png";

    public override string EnergyColorName => "reze";
}