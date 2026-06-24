using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 魔血炸弹 - 罕见攻击牌
// 造成8点伤害。伪装>15：打出时使自身受到2点伤害，给予16层炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class MagicBloodBomb : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromPower<BombPower>() ];

    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8, ValueProp.Move),
        new DynamicVar("SelfDamage", 2m),
        new DynamicVar("Bomb", 16m),
        new DynamicVar("DisguiseThreshold", 15m)
    ];

    // 伪装>阈值时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            int threshold = (int)DynamicVars["DisguiseThreshold"].BaseValue;
            return disguiseCount > threshold;
        }
    }

    public MagicBloodBomb() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 造成伤害
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(choiceContext);

        // 检查伪装层数
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        int threshold = (int)DynamicVars["DisguiseThreshold"].BaseValue;

        if (disguiseCount > threshold)
        {
            // 自身受到2点伤害
            int selfDamage = (int)DynamicVars["SelfDamage"].BaseValue;
            await CreatureCmd.Damage(choiceContext, Owner.Creature, selfDamage,
                ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this);

            // 给予目标16层炸弹
            int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
            var bombardment = Owner.Creature.GetPower<BombardmentPower>();
            if (bombardment != null)
            {
                bombAmount += bombardment.BonusAmount;
            }
            await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
        }
    }

    // 升级后：伪装阈值从15降为12
    protected override void OnUpgrade()
    {
        DynamicVars["DisguiseThreshold"].UpgradeValueBy(-3m);
    }
}
