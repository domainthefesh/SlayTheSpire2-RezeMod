using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

[RegisterPower]
public class BombDemonPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

/*
    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://Reze/images/powers/bomb_demon_power.png",
        BigIconPath: "res://Reze/images/powers/bomb_demon_power.png"
    );
*/
    // 应用时立即触发一次轰炸显形，并触发烟火大会能力
    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        await PerformBombardmentReveal();

        // 烟火大会能力：进入恶魔化时给予敌人炸弹
        FireworksFestivalPower? fireworks = Owner.GetPower<FireworksFestivalPower>();
        if (fireworks != null)
        {
            await fireworks.OnBombDevilFormEntered();
        }
    }

    // 持有者阵营回合开始时触发一次轰炸显形
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side) return;
        if (!Owner.IsAlive) return;
        await PerformBombardmentReveal();

        // 过饱和轰炸：额外触发一次轰炸显形
        OversaturatedBombardmentPower? oversaturated = Owner.GetPower<OversaturatedBombardmentPower>();
        if (oversaturated != null)
        {
            await PerformBombardmentReveal();
        }
    }

    // 移除时级联清理伴随能力
    // AfterRemoved 传入的是移除前的宿主 oldOwner，不能用 Owner（已失效）
    public override async Task AfterRemoved(Creature oldOwner)
    {
        // 烟火大会能力：离开时抽牌（不移除，整场战斗持续）
        FireworksFestivalPower? fireworks = oldOwner.GetPower<FireworksFestivalPower>();
        if (fireworks != null)
        {
            await fireworks.OnBombDevilFormRemoved(oldOwner);
        }

        BombardmentPower? bombardment = oldOwner.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            await PowerCmd.Remove(bombardment);
        }

        IdentityExposedPower? exposed = oldOwner.GetPower<IdentityExposedPower>();
        if (exposed != null)
        {
            await PowerCmd.Remove(exposed);
        }
    }

    // 轰炸显形：+4 层轰炸 + +1 层身份暴露
    private async Task PerformBombardmentReveal()
    {
        await PowerCmd.Apply<BombardmentPower>(new ThrowingPlayerChoiceContext(),Owner, 4, Owner, null);
        await PowerCmd.Apply<IdentityExposedPower>(new ThrowingPlayerChoiceContext(),Owner, 1, Owner, null);
    }

    // 供打击牌查询：炸弹恶魔化下额外给予的炸弹层数
    public static int GetExtraBombAmountForStrike(Creature dealer)
    {
        return dealer.GetPower<BombDemonPower>() != null ? 1 : 0;
    }
}
