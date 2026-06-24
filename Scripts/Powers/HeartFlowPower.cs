using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 心流能力
// 下N次打出心选牌时，将其一张0费复制品放入抽牌堆。
[RegisterPower]
public class HeartFlowPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // 打出心选牌后，创建0费复制品放入抽牌堆
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 检查是否是心选牌
        if (!cardPlay.Card.CanonicalKeywords.Contains(RezeKeywords.HeartSelect))
        {
            return;
        }

        // 检查是否是自己的牌
        if (cardPlay.Card.Owner.Creature != Owner)
        {
            return;
        }

        // 创建0费复制品
        CardModel clone = cardPlay.Card.CreateClone();
        clone.EnergyCost.SetThisCombat(0);

        // 放入抽牌堆
        await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Draw, Owner.Player);

        // 减少层数，如果层数为0则移除
        if (Amount <= 1)
        {
            await PowerCmd.Remove(this);
        }
        else
        {
            SetAmount(Amount - 1);
        }
    }
}
