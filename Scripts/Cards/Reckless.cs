using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Keywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 无所顾忌 - 罕见技能牌
// 获得17点格挡。本场战斗中，伪装每提升一层，该牌费用减1。
[RegisterCard(typeof(RezeCardPool))]
public class Reckless : ModCardTemplate
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.Static(StaticHoverTip.Block) ];

    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    // 战斗开始时的伪装层数
    private int _initialDisguise;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(17m, ValueProp.Move)
    ];

    public Reckless() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    // 战斗开始时记录伪装基数
    public override Task BeforeCombatStart()
    {
        var disguise = Owner.GetRelic<CarefulDisguise>();
        _initialDisguise = disguise?.DisguiseCount ?? 0;
        return Task.CompletedTask;
    }

    // 每回合开始时，根据伪装提升量更新费用
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner) return Task.CompletedTask;

        UpdateCost();
        return Task.CompletedTask;
    }

    // 抽到手牌时也更新一次费用
    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card == this)
        {
            UpdateCost();
        }
        return Task.CompletedTask;
    }

    private void UpdateCost()
    {
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int currentDisguise = disguise?.DisguiseCount ?? 0;
        int gained = currentDisguise - _initialDisguise;

        if (gained > 0)
        {
            // 设置绝对费用：基础费用 - 提升的伪装层数
            int targetCost = System.Math.Max(0, energyCost - gained);
            EnergyCost.SetThisCombat(targetCost);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    // 升级：格挡+4
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4m);
    }
}
