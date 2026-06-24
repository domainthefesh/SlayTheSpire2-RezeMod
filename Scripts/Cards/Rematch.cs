using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 二番战 - 罕见技能牌
// 若不处于炸弹恶魔化，进入炸弹恶魔化并抽两张牌；若处于炸弹恶魔化，回复6点生命值。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class Rematch : ModCardTemplate
{
    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Heal", 6m),
        new DynamicVar("Draw", 2m)
    ];

    // 非恶魔化时泛紫光（通过 ModCardHandOutlineRegistry 注册）
    // 恶魔化时泛金光
    protected override bool ShouldGlowGoldInternal => Owner.Creature.GetPower<BombDemonPower>() != null;

    public Rematch() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();

        if (bombDemon != null)
        {
            // 已处于炸弹恶魔化，回复生命值
            int healAmount = (int)DynamicVars["Heal"].BaseValue;
            await CreatureCmd.Heal(Owner.Creature, healAmount);
        }
        else
        {
            // 未处于炸弹恶魔化，进入炸弹恶魔化并抽两张牌
            await PowerCmd.Apply<BombDemonPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);

            int drawCount = (int)DynamicVars["Draw"].BaseValue;
            var player = Owner.Creature.Player;
            if (player != null)
            {
                await CardPileCmd.Draw(choiceContext, drawCount, player, true);
            }
        }
    }

    // 升级后：费用降为0
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
