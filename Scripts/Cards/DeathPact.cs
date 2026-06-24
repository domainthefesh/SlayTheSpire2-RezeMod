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

// 死亡契约 - 稀有技能牌
// 消耗。将目标身上所有的炸弹转变为双倍的灾厄。
// 若自身没有灾厄，获得十点灾厄；若有灾厄，自身灾厄层数翻倍。
[RegisterCard(typeof(RezeCardPool))]
public class DeathPact : ModCardTemplate
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<DoomPower>() ];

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
        new DynamicVar("DoomMultiplier", 2m),
        new DynamicVar("BaseDoom", 10m)
    ];

    public DeathPact() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null) return;

        // 将目标身上的所有炸弹转变为双倍的灾厄
        var bomb = target.GetPower<BombPower>();
        if (bomb != null && bomb.Amount > 0)
        {
            int bombAmount = bomb.Amount;
            int doomMultiplier = (int)DynamicVars["DoomMultiplier"].BaseValue;
            int doomAmount = bombAmount * doomMultiplier;

            // 移除炸弹
            await PowerCmd.Remove(bomb);

            // 给予双倍灾厄
            await PowerCmd.Apply<DoomPower>(choiceContext, target, doomAmount, Owner.Creature, this);
        }

        // 自身灾厄处理
        var selfDoom = Owner.Creature.GetPower<DoomPower>();
        if (selfDoom == null)
        {
            // 没有灾厄：获得10点灾厄
            int baseDoom = (int)DynamicVars["BaseDoom"].BaseValue;
            await PowerCmd.Apply<DoomPower>(choiceContext, Owner.Creature, baseDoom, Owner.Creature, this);
        }
        else
        {
            // 有灾厄：层数翻倍（追加当前层数）
            int currentDoom = selfDoom.Amount;
            await PowerCmd.Apply<DoomPower>(choiceContext, Owner.Creature, currentDoom, Owner.Creature, this);
        }
    }

    // 升级后：去除消耗
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}
