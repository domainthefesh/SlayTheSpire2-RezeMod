using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

/// <summary>
/// 烟火大会能力 - 由烟火大会卡牌施加。
/// 整场战斗持续：每次进入炸弹恶魔化时，给予所有敌人炸弹和虚弱。
/// 每次离开炸弹恶魔化时，抽两张牌。
/// </summary>
[RegisterPower]
public class FireworksFestivalPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

/*
    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://Reze/images/powers/fireworks_festival_power.png",
        BigIconPath: "res://Reze/images/powers/fireworks_festival_power.png"
    );
*/

    // 给予敌人的炸弹和虚弱层数（通过 DynamicVar 暴露给本地化系统）
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 12m),
        new DynamicVar("Weak", 1m)
    ];

    // 通过静态字段在 Apply 前传递，因为 AfterApplied 在 Apply 期间触发
    private static int _pendingBombAmount = 12;
    private static int _pendingWeakAmount = 1;

    // 卡牌在 Apply 前调用，设置即将施加的层数
    public static void SetPendingBombAmount(int amount) => _pendingBombAmount = amount;
    public static void SetPendingWeakAmount(int amount) => _pendingWeakAmount = amount;

    // 施加时记录层数到 DynamicVars
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        DynamicVars["Bomb"].BaseValue = _pendingBombAmount;
        DynamicVars["Weak"].BaseValue = _pendingWeakAmount;
        await Task.CompletedTask;
    }

    // 进入炸弹恶魔化时调用：给予所有敌人炸弹和虚弱
    public async Task OnBombDevilFormEntered()
    {
        await ApplyBombAndWeakToAllEnemies();
    }

    // 离开炸弹恶魔化时调用：抽两张牌
    public async Task OnBombDevilFormRemoved(Creature oldOwner)
    {
        if (!oldOwner.IsAlive) return;
        var player = oldOwner.Player;
        if (player == null) return;
        await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), 2, player, true);
    }

    // 给予所有敌人炸弹和虚弱
    private async Task ApplyBombAndWeakToAllEnemies()
    {
        var combatState = Owner.CombatState;
        if (combatState == null) return;

        int bombAmount = DynamicVars["Bomb"].IntValue;
        int weakAmount = DynamicVars["Weak"].IntValue;

        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<BombPower>(
                new ThrowingPlayerChoiceContext(), enemy, bombAmount, Owner, null);
            await PowerCmd.Apply<WeakPower>(
                new ThrowingPlayerChoiceContext(), enemy, weakAmount, Owner, null);
        }
    }
}
