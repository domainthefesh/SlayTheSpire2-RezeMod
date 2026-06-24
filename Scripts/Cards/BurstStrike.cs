using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.HoverTips;
using Reze.Scripts.CardTags;
using STS2RitsuLib.CardTags;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Reze.Scripts.Cards;

// 爆裂打击 - 普通攻击牌
// 造成7点伤害。给予4层炸弹。若处于炸弹恶魔化，额外给予2层。
[RegisterCard(typeof(RezeCardPool))]
public class BurstStrike : ModCardTemplate
{
    protected override HashSet<CardTag> CanonicalTags => [ CardTag.Strike, RezeTags.Bomb ];
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [ HoverTipFactory.FromPower<BombPower>(), HoverTipFactory.FromPower<BombDemonPower>() ];
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7, ValueProp.Move),
        new DynamicVar("Bomb", 4m),
        new DynamicVar("BonusBomb", 2m)
    ];

    // 处于炸弹恶魔化时泛黄光
    protected override bool ShouldGlowGoldInternal => Owner.Creature.GetPower<BombDemonPower>() != null;

    public BurstStrike() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 造成伤害
    await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
        .FromCard(this)
        .Targeting(cardPlay.Target!)
        .Execute(choiceContext);

    // 给予炸弹（含轰炸能力加成）
    int bombAmount = (int)DynamicVars["Bomb"].BaseValue;
    var bombardment = Owner.Creature.GetPower<BombardmentPower>();
    if (bombardment != null)
    {
        bombAmount += bombardment.BonusAmount;
    }

    // 若处于炸弹恶魔化，额外给予2层
    var bombDemon = Owner.Creature.GetPower<BombDemonPower>();
    if (bombDemon != null)
    {
        bombAmount += (int)DynamicVars["BonusBomb"].BaseValue;
    }

    await PowerCmd.Apply<BombPower>(choiceContext, cardPlay.Target!, bombAmount, Owner.Creature, this);
    }

    // 升级后：伤害+2，炸弹+2
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Bomb"].UpgradeValueBy(2m);
    }
}
