using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Reze.Scripts.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

/// <summary>
/// 烟火大会能力 - 由烟火大会卡牌施加。
/// 回合开始时将一张"烟花"放入手牌。
/// 退出炸弹恶魔化时，给予敌方全体虚弱。
/// </summary>
[RegisterPower]
public class FireworksFestivalPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Weak", 2m)
    ];

    private static int _pendingWeakAmount = 2;

    public static void SetPendingWeakAmount(int amount) => _pendingWeakAmount = amount;

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        DynamicVars["Weak"].BaseValue = _pendingWeakAmount;
        await Task.CompletedTask;
    }

    // 回合开始时将一张"烟花"放入手牌
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner.CombatState == null || Owner.Player == null) return;

        var fireworksCard = Owner.CombatState.CreateCard<Fireworks>(Owner.Player);
        await CardPileCmd.AddGeneratedCardToCombat(fireworksCard, PileType.Hand, Owner.Player);
    }

    // 退出炸弹恶魔化时：给予敌方全体虚弱
    public async Task OnBombDevilFormRemoved(Creature oldOwner)
    {
        if (!oldOwner.IsAlive) return;

        var combatState = oldOwner.CombatState;
        if (combatState == null) return;

        int weakAmount = (int)DynamicVars["Weak"].BaseValue;

        foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
        {
            await PowerCmd.Apply<WeakPower>(
                new ThrowingPlayerChoiceContext(), enemy, weakAmount, oldOwner, null);
        }
    }
}
