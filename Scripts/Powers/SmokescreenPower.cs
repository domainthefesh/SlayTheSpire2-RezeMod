using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Powers;

// 硝烟屏障能力
// 一回合内，每打出2张炸弹牌，获得格挡。
[RegisterPower]
public class SmokescreenPower : ModPowerTemplate
{
    private const int BaseBlock = 9;
    private const int UpgradedBlock = 13;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private int _bombCardsThisTurn;
    private bool _isUpgraded;

    // 施加时记录来源卡是否升级
    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        _isUpgraded = cardSource?.IsUpgraded ?? false;
        _bombCardsThisTurn = 0;
        return Task.CompletedTask;
    }

    // 每回合开始时重置计数
    public override Task BeforeSideTurnStart(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Combat.CombatSide side, System.Collections.Generic.IReadOnlyList<Creature> participants, MegaCrit.Sts2.Core.Combat.ICombatState combatState)
    {
        if (!participants.Contains(Owner)) return Task.CompletedTask;
        _bombCardsThisTurn = 0;
        return Task.CompletedTask;
    }

    // 打出炸弹牌后计数
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner) return;
        if (!cardPlay.Card.Tags.Contains(RezeTags.Bomb)) return;

        _bombCardsThisTurn++;

        if (_bombCardsThisTurn >= 2)
        {
            _bombCardsThisTurn = 0;
            int block = _isUpgraded ? UpgradedBlock : BaseBlock;
            await CreatureCmd.GainBlock(Owner, new BlockVar(block, ValueProp.Move), cardPlay);
        }
    }
}
