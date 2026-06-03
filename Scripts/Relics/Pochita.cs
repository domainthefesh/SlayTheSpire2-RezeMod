using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts;

// 波奇塔 - Rare遗物
// 每场战斗开始时，选择任意张手牌消耗。
[RegisterRelic(typeof(RezeRelicPool))]
public class Pochita : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Reze/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"res://Reze/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Reze/images/relics/{GetType().Name}.png"
    );

    // 战斗开始时，选择任意张手牌消耗
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == base.Owner && base.Owner.PlayerCombatState?.TurnNumber <= 1)
        {
            Flash();
            foreach (CardModel card in await CardSelectCmd.FromHand(
                choiceContext,
                base.Owner,
                new CardSelectorPrefs(SelectionScreenPrompt, 0, 999999999),
                null,
                this))
            {
                await CardCmd.Exhaust(choiceContext, card);
            }
        }
    }
}
