using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Reze.Scripts.CardTags;
using Reze.Scripts.Keywords;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 爆轰波 - 罕见技能牌
// 给予所有敌人8层炸弹3次。伪装>10:额外造成一次。
[RegisterCard(typeof(RezeCardPool))]
public class BlastWave : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [
        HoverTipFactory.FromPower<BombPower>(),
        HoverTipFactory.FromKeyword(RezeKeywords.Disguise)
    ];
    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Bomb", 8m),
        new DynamicVar("Hits", 3m)
    ];

    public BlastWave() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;

        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
        int hits = (int)DynamicVars["Hits"].BaseValue;

        // 含轰炸能力加成
        var bombardment = Owner.Creature.GetPower<BombardmentPower>();
        if (bombardment != null)
        {
            bombAmount += bombardment.BonusAmount;
        }

        // 伪装>10：额外一次
        var disguise = Owner.GetRelic<CarefulDisguise>();
        int disguiseCount = disguise?.DisguiseCount ?? 0;
        if (disguiseCount > 10)
        {
            hits += 1;
        }

        // 多次给予全体敌人炸弹
        for (int i = 0; i < hits; i++)
        {
            foreach (var enemy in combatState.Enemies.Where(e => e.IsAlive))
            {
                await PowerCmd.Apply<BombPower>(choiceContext, enemy, bombAmount, Owner.Creature, this);
            }
        }
    }

    // 升级后：每hit炸弹+2
    protected override void OnUpgrade()
    {
        DynamicVars["Bomb"].UpgradeValueBy(2m);
    }
}
