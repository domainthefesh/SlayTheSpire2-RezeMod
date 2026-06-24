using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 准备就绪 - 罕见技能牌
// 抽三张牌。每抽到一张技能牌，对随机敌人给予4层炸弹。
[RegisterCard(typeof(RezeCardPool))]
public class ReadyStance : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>() ];
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 6m)
    ];

    public ReadyStance() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();

        // 抽三张牌，每抽到一张技能牌给予随机敌人炸弹
        for (int i = 0; i < 3; i++)
        {
            List<CardModel> drawn = (await CardPileCmd.Draw(choiceContext, 1m, Owner)).ToList();
            CardModel? drawnCard = drawn.FirstOrDefault();

            if (drawnCard != null && drawnCard.Type == CardType.Skill)
            {
                // 对随机敌人给予炸弹
                var aliveEnemies = combatState.Enemies.Where(e => e.IsAlive).ToList();
                if (aliveEnemies.Count > 0)
                {
                    var randomEnemy = aliveEnemies[Random.Shared.Next(aliveEnemies.Count)];
                    int amount = bombAmount;
                    if (bombardment != null) amount += bombardment.BonusAmount;
                    await PowerCmd.Apply<BombPower>(choiceContext, randomEnemy, amount, Owner.Creature, this);
                }
            }
        }
    }

    // 升级后：炸弹+1
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(1m);
    }
}
