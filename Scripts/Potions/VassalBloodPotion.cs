using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Potions;

// 眷属血药 - Uncommon
// 进入炸弹恶魔化，回复10%生命。
[RegisterPotion(typeof(RezePotionPool))]
public class VassalBloodPotion : ModPotionTemplate
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("HealPercent", 10m)
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromPower<BombDemonPower>()
    ];

    public override PotionAssetProfile AssetProfile => new(
        ImagePath: $"res://Reze/images/potions/{GetType().Name}.png",
        OutlinePath: $"res://Reze/images/potions/{GetType().Name}.png"
    );

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        // 进入炸弹恶魔化
        await PowerCmd.Apply<BombDemonPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, null);

        // 回复10%生命
        decimal healAmount = base.Owner.Creature.MaxHp * DynamicVars["HealPercent"].BaseValue / 100m;
        await CreatureCmd.Heal(base.Owner.Creature, healAmount);
    }
}
