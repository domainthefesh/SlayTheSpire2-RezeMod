using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 心脏爆裂 - 罕见技能牌
// 当前手牌中每有3张牌，获得2点能量。
[RegisterCard(typeof(RezeCardPool))]
public class HeartBurst : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar("PerSet", 2),
        new DynamicVar("Divisor", 3m)
    ];

    public HeartBurst() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Creature.Player;
        if (player == null) return;

        // 获取手牌数量（减去正在打出的这张牌）
        int handCount = PileType.Hand.GetPile(player).Cards.Count - 1;
        int sets = handCount / (int)DynamicVars["Divisor"].BaseValue;

        if (sets > 0)
        {
            int energyPerSet = (int)DynamicVars["PerSet"].BaseValue;
            await PlayerCmd.GainEnergy(sets * energyPerSet, player);
        }
    }

    // 升级：每组获得3点能量
    protected override void OnUpgrade()
    {
        DynamicVars["PerSet"].UpgradeValueBy(1m);
    }
}
