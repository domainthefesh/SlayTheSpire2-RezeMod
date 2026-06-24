using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Models;

namespace Reze.Scripts.Singletons;

[RegisterSingleton]
public class HeartSelectSingleton : HookedSingletonModel
{
    public HeartSelectSingleton() : base(HookType.Combat) { }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        foreach (var player in combatState.Players)
        {
            var drawPile = player.PlayerCombatState?.DrawPile;
            if (drawPile == null) continue;
            var heartSelectCards = drawPile.Cards
                .Where(c => c.Keywords.Contains(RezeKeywords.HeartSelect))
                .ToList();

            foreach (var card in heartSelectCards)
            {
                await CardPileCmd.Add(card, PileType.Hand);
            }
        }
    }
}
