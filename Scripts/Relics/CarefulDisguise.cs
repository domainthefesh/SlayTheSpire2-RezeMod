using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

// 精心伪装 - 起始遗物
// 回合结束时，若处于炸弹恶魔化，伪装层数+1。
// 每回合开始时检查阈值：>16 获得低血，>=19 预警debuff，>=20 死亡。
// 可在营火清空所有伪装层数。
[RegisterRelic(typeof(RezeRelicPool))]
[RegisterCharacterStarterRelic(typeof(Reze))]
public class CarefulDisguise : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];

    public override bool ShowCounter => true;

    public override int DisplayAmount => DisguiseCount;

    private int _disguiseCount;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    // 持久化伪装层数（跨战斗保留）
    [SavedProperty]
    public int DisguiseCount
    {
        get => _disguiseCount;
        set
        {
            AssertMutable();
            _disguiseCount = value;
            InvokeDisplayAmountChanged();
        }
    }

    // 回合结束时，若处于炸弹恶魔化，伪装+1
    // 兵器形态：恶魔化状态下不再叠加伪装
    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(base.Owner.Creature)) return Task.CompletedTask;
        if (base.Owner.Creature.GetPower<BombDemonPower>() == null) return Task.CompletedTask;

        // 兵器形态：恶魔化下跳过伪装叠加
        if (Powers.ArsenalFormPower.ShouldSkipDisguiseStacking(base.Owner.Creature)) return Task.CompletedTask;

        DisguiseCount++;
        Flash();
        return Task.CompletedTask;
    }

    // 每回合开始时检查伪装阈值
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(base.Owner.Creature)) return;

        await CheckThresholds(choiceContext);
    }

    // 统一的阈值检查逻辑
    private async Task CheckThresholds(PlayerChoiceContext choiceContext)
    {
        if (DisguiseCount >= 20)
        {
            // 伪装过高：直接死亡
            Flash();
            await CreatureCmd.Kill(base.Owner.Creature, force: true);
        }
        else if (DisguiseCount >= 19)
        {
            // 伪装临界：获得预警debuff（白色血条覆盖）
            var warning = base.Owner.Creature.GetPower<DisguiseWarningPower>();
            if (warning == null)
            {
                Flash();
                await PowerCmd.Apply<DisguiseWarningPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, null);
            }
        }

        // 伪装>16：获得低血（持续检查，每回合施加）
        if (DisguiseCount > 16 && DisguiseCount < 20)
        {
            var lowHealth = base.Owner.Creature.GetPower<LowHealthPower>();
            if (lowHealth == null)
            {
                Flash();
                await PowerCmd.Apply<LowHealthPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, null);
            }
        }
    }

    // 营火选项：清空所有伪装层数
    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != base.Owner) return false;
        if (DisguiseCount <= 0) return false;
        options.Add(new ReduceDisguiseRestSiteOption(player));
        return true;
    }

    // 清空伪装层数
    public void ClearDisguise()
    {
        DisguiseCount = 0;
        Flash();
    }
}
