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
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 极速布雷 - 普通攻击牌
// 保留，消耗。
// 造成1点伤害6次。伪装>10：每次攻击给予目标2层炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class RapidMining : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromKeyword(RezeKeywords.Disguise), HoverTipFactory.FromPower<BombPower>() ];
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    // 保留、消耗
    public override HashSet<CardKeyword> CanonicalKeywords => new()
    {
        CardKeyword.Retain,
        CardKeyword.Exhaust
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(1, ValueProp.Move),
        new DynamicVar("Hits", 6m),
        new DynamicVar("Bomb", 2m)
    ];

    // 伪装>10时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var disguise = Owner.GetRelic<CarefulDisguise>();
            int disguiseCount = disguise?.DisguiseCount ?? 0;
            return disguiseCount > 10;
        }
    }

    public RapidMining() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        int hits = (int)DynamicVars["Hits"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        var tempBombardment = Owner.Creature.GetPower<TempBombardmentPower>();

        // 检查伪装层数
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        bool applyBomb = disguiseCount > 10;
        int bombPerHit = (int)DynamicVars["Bomb"].BaseValue;

        for (int i = 0; i < hits; i++)
        {
            // 造成伤害
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(target)
                .Execute(choiceContext);

            // 伪装>10：每次攻击给予目标2层炸弹
            if (applyBomb)
            {
                int bombAmount = bombPerHit;
                if (bombardment != null)
                {
                    bombAmount += bombardment.BonusAmount;
                }
                if (tempBombardment != null)
                {
                    bombAmount += tempBombardment.BonusAmount;
                }
                await PowerCmd.Apply<BombPower>(choiceContext, target, bombAmount, Owner.Creature, this);
            }
        }
    }

    // 升级后：次数+2，去除消耗
    protected override void OnUpgrade()
    {
        DynamicVars["Hits"].UpgradeValueBy(2m);
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
