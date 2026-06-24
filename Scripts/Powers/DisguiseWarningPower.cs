using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Combat.HealthBars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 伪装临界 - Debuff
// 伪装层数达到19时获得。血条变为白色作为预警。不可叠加。
// 达到20层时即死。
[RegisterPower]
public class DisguiseWarningPower : ModPowerTemplate, IHealthBarForecastSource
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    // 白色血条覆盖满整条
    public IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
    {
        return HealthBarForecasts.Single(
            999,                        // 999层确保覆盖满整条血条
            new Color(1f, 1f, 1f, 0.8f), // 白色
            HealthBarForecastGrowthDirection.FromLeft
        );
    }
}
