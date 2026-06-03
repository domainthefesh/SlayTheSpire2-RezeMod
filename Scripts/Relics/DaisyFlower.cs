using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

// 雏菊花 - Common遗物
// 自带计数器，初始为3层。每场战斗结束后减少1层。
// 携带进行三场战斗后获得一件uncommon遗物，此遗物失效。
[RegisterRelic(typeof(RezeRelicPool))]
public class DaisyFlower : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override bool ShowCounter => true;

    public override int DisplayAmount => BattleCount;

    private int _battleCount = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("BattleCount", 3m)
    ];

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    [SavedProperty]
    public int BattleCount
    {
        get => _battleCount;
        set
        {
            AssertMutable();
            _battleCount = value;
            InvokeDisplayAmountChanged();
            if (_battleCount <= 0)
            {
                Status = RelicStatus.Disabled;
            }
        }
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        BattleCount--;
        if (BattleCount <= 0)
        {
            Flash();
            await RewardsCmd.OfferCustom(base.Owner, new List<Reward>
            {
                new RelicReward(RelicRarity.Uncommon, base.Owner)
            });
        }
    }
}
