using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Reze.Scripts.CardTags;
using Reze.Scripts.Powers;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 定时炸弹 - 普通技能牌
// 下回合获得2点能量，并给予全体敌人8点炸弹。退出炸弹恶魔化。
[RegisterCard(typeof(RezeCardPool))]
public class TimeBomb : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<BombDemonPower>() ];
    protected override HashSet<CardTag> CanonicalTags => [ RezeTags.Bomb ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(2),
        new DynamicVar("Bomb", 8m)
    ];

    public TimeBomb() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int energyAmount = (int)DynamicVars["Energy"].BaseValue;
        int bombAmount = (int)DynamicVars["Bomb"].BaseValue;

        // 施加定时炸弹能力（下回合触发能量+炸弹）
        await PowerCmd.Apply<TimeBombPower>(choiceContext, Owner.Creature, energyAmount, Owner.Creature, this);
        var power = Owner.Creature.GetPower<TimeBombPower>();
        if (power != null)
        {
            power.SetBombAmount(bombAmount);
        }

        // 退出炸弹恶魔化（立即）
        var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
        if (bombDemon != null)
        {
            await PowerCmd.Remove(bombDemon);
        }
    }

    // 升级：能量+1，炸弹+2
    protected override void OnUpgrade()
    {
        DynamicVars["Energy"].UpgradeValueBy(1m);
        DynamicVars["Bomb"].UpgradeValueBy(2m);
    }
}
