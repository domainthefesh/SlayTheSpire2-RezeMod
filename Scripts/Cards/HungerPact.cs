using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Reze.Scripts.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 饥饿契约 - 稀有技能牌
// 消耗。将目标身上的所有炸弹转变为中毒。自身获得5层中毒。
[RegisterCard(typeof(RezeCardPool))]
public class HungerPact : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<PoisonPower>() ];

    // 消耗
    public override HashSet<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("SelfPoison", 5m)
    ];

    public HungerPact() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 将目标身上的所有炸弹转变为中毒
        var bomb = target.GetPower<BombPower>();
        if (bomb != null && bomb.Amount > 0)
        {
            int bombAmount = bomb.Amount;

            // 移除炸弹
            await PowerCmd.Remove(bomb);

            // 给予等量中毒
            await PowerCmd.Apply<PoisonPower>(choiceContext, target, bombAmount, Owner.Creature, this);
        }

        // 自身获得中毒
        int selfPoison = (int)DynamicVars["SelfPoison"].BaseValue;
        await PowerCmd.Apply<PoisonPower>(choiceContext, Owner.Creature, selfPoison, Owner.Creature, this);
    }

    // 升级后：变为0费
    protected override void OnUpgrade()
    {
        EnergyCost.AddThisCombat(-1);
    }
}
