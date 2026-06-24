using Godot;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Utils;

namespace Reze.Scripts;

public class RezeCardPool : TypeListCardPoolModel, IModColorfulPhilosophersCardPool
{
    // 卡池的ID。必须唯一防撞车。
    public override string Title => "Reze";
    public override string EnergyColorName => "Reze";

    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Reze/images/icon/energy_reze.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Reze/images/icon/energy_reze_big.png";

    // 卡池的主题色。
    public override Color DeckEntryCardColor => new(0.2431f, 0.1412f, 0.2784f);
    // 能量表盘文字轮廓颜色
    public override Color EnergyOutlineColor => new(0.2431f, 0.1412f, 0.2784f);
    // 如果你想用原版卡框换色，加这两行
    private static readonly Material? _poolFrameMaterial = MaterialUtils.CreateReplaceHueShaderMaterial(0.2431f, 0.1412f, 0.2784f);
    public override Material? PoolFrameMaterial => _poolFrameMaterial;

    // 卡池是否是无色。例如事件、状态等卡池就是无色的。
    public override bool IsColorless => false;
}