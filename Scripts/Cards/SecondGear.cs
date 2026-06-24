using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 二段加速 - 普通技能牌
// 抽1张牌。若处于炸弹恶魔化，额外抽2张牌，并获得5点格挡。
[RegisterCard(typeof(RezeCardPool))]
public class SecondGear : ModCardTemplate
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<BombDemonPower>(), HoverTipFactory.Static(StaticHoverTip.Block) ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Draw", 1m),
        new DynamicVar("BonusDraw", 2m),
        new BlockVar(5m, ValueProp.Move)
    ];

    // 处于炸弹恶魔化时泛黄光
    protected override bool ShouldGlowGoldInternal => Owner.Creature.GetPower<BombDemonPower>() != null;

    public SecondGear() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Creature.Player;
        if (player == null) return;

        // 抽1张牌
        int drawCount = (int)DynamicVars["Draw"].BaseValue;
        await CardPileCmd.Draw(choiceContext, drawCount, player, true);

        // 若处于炸弹恶魔化，额外抽2张牌并获得5点格挡
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            int bonusDraw = (int)DynamicVars["BonusDraw"].BaseValue;
            await CardPileCmd.Draw(choiceContext, bonusDraw, player, true);
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    // 升级后：抽牌+1
    protected override void OnUpgrade()
    {
        DynamicVars["Draw"].UpgradeValueBy(1m);
    }
}
