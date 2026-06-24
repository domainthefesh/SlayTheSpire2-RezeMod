using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 超载爆轰 - 稀有攻击牌
// X费。造成9点伤害X次。如果X>=4或伪装>12，额外给予9X层炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class OverloadBlast : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromKeyword(RezeKeywords.Disguise) ];

    // X费
    protected override bool HasEnergyCostX => true;

    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(9, ValueProp.Move),
        new DynamicVar("BombPerX", 9m)
    ];

    // 伪装>12时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            return disguiseCount > 12;
        }
    }

    public OverloadBlast() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        int xValue = ResolveEnergyXValue();
        if (xValue <= 0) return;

        int baseDamage = (int)DynamicVars.Damage.BaseValue;

        // 造成9点伤害X次
        for (int i = 0; i < xValue; i++)
        {
            await DamageCmd.Attack(baseDamage)
                .FromCard(this)
                .Targeting(target)
                .Execute(choiceContext);
        }

        // 检查条件：X>=4 或 伪装>12
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;

        if (xValue >= 4 || disguiseCount > 12)
        {
            int bombPerX = (int)DynamicVars["BombPerX"].BaseValue;
            int bombAmount = bombPerX * xValue;

            // 含轰炸加成
            var bombardment = Owner.Creature.GetPower<BombardmentPower>();
            if (bombardment != null)
            {
                bombAmount += bombardment.BonusAmount;
            }

            await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
        }
    }

    // 升级后：获得保留
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
