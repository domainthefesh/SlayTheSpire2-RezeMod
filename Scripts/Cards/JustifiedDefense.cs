using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 正当防卫 - 稀有技能牌
// 获得相当于当前伪装层数3倍的格挡值。给予全体敌方单位相当于自身格挡值的炸弹层数。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class JustifiedDefense : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.Static(StaticHoverTip.Block) ];
    public override bool GainsBlock => true;

    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("DisguiseMultiplier", 3m)
    ];

    // 伪装>0时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            return disguiseCount > 0;
        }
    }

    public JustifiedDefense() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取伪装层数
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;

        // 计算格挡值：伪装层数 * 3
        int multiplier = (int)DynamicVars["DisguiseMultiplier"].BaseValue;
        int blockAmount = disguiseCount * multiplier;

        // 获得格挡
        await CreatureCmd.GainBlock(Owner.Creature, new BlockVar(blockAmount, ValueProp.Move), cardPlay);

        // 给予全体敌方炸弹层数=格挡值
        var combatState = Owner.Creature.CombatState;
        if (combatState != null && blockAmount > 0)
        {
            var bombardment = Owner.Creature.GetPower<BombardmentPower>();
            foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
            {
                int bombAmount = blockAmount;
                if (bombardment != null)
                {
                    bombAmount += bombardment.BonusAmount;
                }
                await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, Owner.Creature, this);
            }
        }
    }

    // 升级后：去除消耗
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
