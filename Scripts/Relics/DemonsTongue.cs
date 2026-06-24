using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

// 恶魔之舌 - Uncommon遗物
// 战斗开始后第一次施加炸弹效果时，给予双倍炸弹。
[RegisterRelic(typeof(RezeRelicPool))]
public class DemonsTongue : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    // 供 DemonsTongueSingleton 查询
    public bool HasTriggeredThisCombat { get; set; }

    // 战斗开始时重置
    public override Task BeforeCombatStart()
    {
        HasTriggeredThisCombat = false;
        return Task.CompletedTask;
    }
}
