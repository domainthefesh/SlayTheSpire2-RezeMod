using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 贫血借口 - 稀有能力牌
// 仅在生命值低于上限50%时可打出。获得3点力量和3点敏捷。生命上限-3。
[RegisterCard(typeof(RezeCardPool))]
public class AnemicExcuse : ModCardTemplate
{
    // 虚无
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Ethereal
    ];

    private const int energyCost = 0;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Strength", 3m),
        new DynamicVar("Dexterity", 3m),
        new DynamicVar("MaxHPLoss", 3m),
        new DynamicVar("HealthThreshold", 0.5m)
    ];

    // 生命值低于上限50%时可打出
    protected override bool IsPlayable
    {
        get
        {
            var creature = Owner.Creature;
            int currentHp = creature.CurrentHp;
            int maxHp = creature.MaxHp;
            return currentHp < maxHp * DynamicVars["HealthThreshold"].BaseValue;
        }
    }

    // 生命值低于上限50%时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var creature = Owner.Creature;
            int currentHp = creature.CurrentHp;
            int maxHp = creature.MaxHp;
            return currentHp < maxHp * DynamicVars["HealthThreshold"].BaseValue;
        }
    }

    public AnemicExcuse() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获得力量和敏捷
        int strength = (int)DynamicVars["Strength"].BaseValue;
        int dexterity = (int)DynamicVars["Dexterity"].BaseValue;
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, strength, Owner.Creature, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, dexterity, Owner.Creature, this);

        // 失去生命上限
        int maxHpLoss = (int)DynamicVars["MaxHPLoss"].BaseValue;
        await CreatureCmd.LoseMaxHp(choiceContext, Owner.Creature, maxHpLoss, true);
    }

    // 升级后：生命阈值改为75%
    protected override void OnUpgrade()
    {
        DynamicVars["HealthThreshold"].UpgradeValueBy(0.25m);
    }
}
