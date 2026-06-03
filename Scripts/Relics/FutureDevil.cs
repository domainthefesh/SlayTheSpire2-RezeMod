using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

// 未来恶魔 - Uncommon遗物
// 获得时，失去5点生命上限。
// 每场战斗开始时，如果没有打出任何牌，额外获得一个回合。
[RegisterRelic(typeof(RezeRelicPool))]
public class FutureDevil : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    private bool _usedThisCombat;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("MaxHPLoss", 5m)
    ];

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    // 获得时失去5点生命上限
    public override async Task AfterObtained()
    {
        await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), base.Owner.Creature, DynamicVars["MaxHPLoss"].BaseValue, false);
    }

    // 战斗开始时重置
    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }

    // 如果没有打出任何牌，额外获得一个回合
    public override bool ShouldTakeExtraTurn(Player player)
    {
        if (!_usedThisCombat && !AnyCardsPlayedThisTurn())
        {
            return player == base.Owner;
        }
        return false;
    }

    public override Task AfterTakingExtraTurn(Player player)
    {
        if (player != base.Owner)
        {
            return Task.CompletedTask;
        }
        Flash();
        _usedThisCombat = true;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }

    private bool AnyCardsPlayedThisTurn()
    {
        return CombatManager.Instance.History.CardPlaysFinished.Any(
            (CardPlayFinishedEntry e) => e.Actor == base.Owner.Creature
                && e.HappenedThisTurn(base.Owner.Creature.CombatState)
                && !e.CardPlay.IsAutoPlay);
    }
}
