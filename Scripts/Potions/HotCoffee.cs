using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Potions;

// 热咖啡 - Uncommon
// 退出炸弹恶魔化，获得1点能量，6点格挡。
[RegisterPotion(typeof(RezePotionPool))]
public class HotCoffee : ModPotionTemplate
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(1),
        new BlockVar(6m, ValueProp.Unpowered)
    ];

    public override PotionAssetProfile AssetProfile => new(
        ImagePath: $"res://Reze/images/potions/{GetType().Name}.png",
        OutlinePath: $"res://Reze/images/potions/{GetType().Name}.png"
    );

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        // 退出炸弹恶魔化
        var bombDemon = base.Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Remove(bombDemon);
        }

        // 获得能量
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, base.Owner);

        // 获得格挡
        await CreatureCmd.GainBlock(base.Owner.Creature, DynamicVars.Block, null);
    }
}
