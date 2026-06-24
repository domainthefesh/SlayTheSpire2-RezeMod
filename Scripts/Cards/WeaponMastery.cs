using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 武器理解 - 罕见能力牌
// 给予自身4层炸弹，获得2点敏捷和2点力量。
[RegisterCard(typeof(RezeCardPool))]
public class WeaponMastery : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromPower<BombPower>(),
        HoverTipFactory.FromPower<DexterityPower>(),
        HoverTipFactory.FromPower<StrengthPower>()
    ];
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 4m),
        new DynamicVar("Dex", 2m),
        new DynamicVar("Str", 2m)
    ];

    public WeaponMastery() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 给予自身4层炸弹
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        await PowerCmd.Apply<BombPower>(choiceContext, Owner.Creature, bombAmount, Owner.Creature, this);

        // 获得2点敏捷
        int dexAmount = (int)DynamicVars["Dex"].BaseValue;
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, dexAmount, Owner.Creature, this);

        // 获得2点力量
        int strAmount = (int)DynamicVars["Str"].BaseValue;
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, strAmount, Owner.Creature, this);
    }

    // 升级后：敏捷+1，力量+1
    protected override void OnUpgrade()
    {
        DynamicVars["Dex"].UpgradeValueBy(1m);
        DynamicVars["Str"].UpgradeValueBy(1m);
    }
}
