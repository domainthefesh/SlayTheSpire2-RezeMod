using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 混烟 - 普通技能牌
// 获得10点格挡。若本回合打出过打击以外的炸弹牌：此牌变为0费。
[RegisterCard(typeof(RezeCardPool))]
public class SmokeMix : ModCardTemplate
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.Static(StaticHoverTip.Block) ];

    // 本回合是否打出过打击以外的炸弹牌
    private bool HasNonStrikeBombBeenPlayedThisTurn =>
        CombatManager.Instance.History.CardPlaysFinished.Any(e =>
            e.HappenedThisTurn(CombatState) &&
            e.CardPlay.Card.Tags.Contains(RezeTags.Bomb) &&
            !e.CardPlay.Card.Tags.Contains(CardTag.Strike));

    // 条件满足时黄光
    protected override bool ShouldGlowGoldInternal => HasNonStrikeBombBeenPlayedThisTurn;

    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Block", 10m)
    ];

    public SmokeMix() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    // 卡牌进入战斗时检查（抽到手牌时）
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this) return Task.CompletedTask;
        if (HasNonStrikeBombBeenPlayedThisTurn)
        {
            EnergyCost.SetThisTurn(0);
        }
        return Task.CompletedTask;
    }

    // 任意卡牌打出后检查（实时更新费用）
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (HasNonStrikeBombBeenPlayedThisTurn)
        {
            EnergyCost.SetThisTurn(0);
        }
        return Task.CompletedTask;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int blockAmount = (int)DynamicVars["Block"].BaseValue;
        await CreatureCmd.GainBlock(Owner.Creature, blockAmount, ValueProp.Move, cardPlay);
    }

    // 升级：格挡15
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(5m);
    }
}
