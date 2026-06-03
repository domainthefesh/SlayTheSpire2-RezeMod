using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 炸弹恶魔的心脏 - 先古能力牌
// 每出一张牌，给予敌方全体（2+能力层数）层炸弹。回合结束时增加一层。
// 升级：获得关键词"固有"。
[RegisterCard(typeof(RezeCardPool))]
public class HeartOfBombDemon : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public HeartOfBombDemon() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 播放施法动画
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);

        // 施加炸弹恶魔的心脏能力
        await PowerCmd.Apply<HeartOfBombDemonPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    // 升级后：获得关键词"固有"
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
