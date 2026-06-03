using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using Reze.Scripts;
using Reze.Scripts.Keywords;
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
        await PowerCmd.Remove(bomb);
    }
}
