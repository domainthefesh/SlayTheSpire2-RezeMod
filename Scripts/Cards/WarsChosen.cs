using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 战争眷属 - 稀有技能牌
// 选中一名目标，若目标意图为攻击，将一张"战争兵器"加入手牌。消耗。
[RegisterCard(typeof(RezeCardPool))]
public class WarsChosen : ModCardTemplate
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromCard<WarWeapon>()
    ];

    public WarsChosen() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target?.Monster == null) return;

        // 检查目标意图为攻击
        bool intendsToAttack = target.Monster.IntendsToAttack;
        if (intendsToAttack)
        {
            // 创建一张"战争兵器"并加入手牌
            var combatState = Owner.Creature.CombatState;
            if (combatState == null) return;

            var warWeapon = combatState.CreateCard<WarWeapon>(Owner);
            if (IsUpgraded)
            {
                CardCmd.Upgrade(warWeapon);
            }
            await CardPileCmd.AddGeneratedCardToCombat(warWeapon, PileType.Hand, Owner);
        }
    }

    // 升级后：去除消耗
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
