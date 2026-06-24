using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using Reze.Scripts;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.Models;

namespace Reze.Scripts.Singletons;

[RegisterSingleton]
public class DetonateSingleton : HookedSingletonModel
{
    public DetonateSingleton() : base(HookType.Combat) { }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.Card.Keywords.Contains(RezeKeywords.Detonate))
            return;

        var target = cardPlay.Target;
        if (target == null)
            return;

        var bomb = target.GetPower<BombPower>();
        if (bomb == null)
            return;

        int bombAmount = bomb.Amount;
        await DamageCmd.Attack(bombAmount)
            .FromCard(cardPlay.Card)
            .Targeting(target)
            .Execute(choiceContext);

        // 检查惊喜炸弹能力
        var surpriseBomb = cardPlay.Card.Owner.Creature.GetPower<SurpriseBombPower>();
        int modification = surpriseBomb?.GetDetonateModification() ?? 0;

        switch (modification)
        {
            case 1: // 减半
                await PowerCmd.ModifyAmount(choiceContext, bomb, -(bombAmount / 2), null, null);
                break;
            case 2: // 不变
                break;
            default: // 正常移除
                await PowerCmd.Remove(bomb);
                break;
        }
    }
}
