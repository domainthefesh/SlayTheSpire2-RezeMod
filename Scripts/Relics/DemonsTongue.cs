using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

// 恶魔之舌 - Uncommon遗物
// 战斗开始时，进入炸弹恶魔化。
[RegisterRelic(typeof(RezeRelicPool))]
public class DemonsTongue : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    public override async Task BeforeCombatStart()
    {
        Flash();
        await PowerCmd.Apply<BombDemonPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, 1, base.Owner.Creature, null);
    }
}
