using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 乡下鼠击 - 罕见攻击牌
// 造成14点伤害。当且仅当手牌数大于等于8时可打出。虚无。
[RegisterCard(typeof(RezeCardPool))]
public class CountryMouseAttack : ModCardTemplate
{
    private const int energyCost = 0;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    // 虚无
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Ethereal
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(14, ValueProp.Move)
    ];

    // 手牌>=8时可打出
    protected override bool IsPlayable
    {
        get
        {
            var player = Owner.Creature.Player;
            if (player == null) return false;
            return PileType.Hand.GetPile(player).Cards.Count >= 8;
        }
    }

    // 手牌>=8时泛黄光
    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            var player = Owner.Creature.Player;
            if (player == null) return false;
            return PileType.Hand.GetPile(player).Cards.Count >= 8;
        }
    }

    public CountryMouseAttack() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target!)
            .Execute(choiceContext);
    }

    // 升级后：伤害+3
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}
